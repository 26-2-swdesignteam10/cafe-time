using System.Collections.Generic;
using System.Linq;
using CafeTime.Core;
using CafeTime.UI;
using UnityEngine;

namespace CafeTime.Cafe
{
    // 구간 마지막 날(DAY 5·10·15) 보스전 (SFR-009, ADR-0081). 세 보스는 BossEvent 설정만 다르다
    //  1. 정해진 시각이 되면 자리가 날 때까지 새 손님을 막고, 보스 일행이 줄을 서지 않고 바로 테이블에 앉아 주문한다
    //  2. 쟁반을 받을 때마다 등급·속도·옵션에 따라 HP 가 줄고, 남은 주문이 있으면 이어서 주문한다
    //  3. HP 가 0 이면 승리(팁·평판), 주문을 다 받고도 남으면 패배 화면 → 그 DAY 오픈 준비부터 다시
    //  4. breakInterval 이 있으면 기기가 한 대씩 고장 나고, 기기 앞에서 수리해야 다시 쓸 수 있다 (DAY 15)
    public class BossManager : MonoBehaviour
    {
        enum Phase { None, Waiting, Entering, Fighting, Won, Lost }

        // 고장 날 수 있는 기기 (CafeSceneBuilder.Stations 의 이름)
        static readonly string[] BreakableStations = { "에스프레소 머신", "음료 제조실", "정수기", "제빙기", "쉐이크 제조실" };
        static readonly Color BrokenTint = new Color32(0xA8, 0x5A, 0x50, 0xFF);

        [Tooltip("보스별 전용 그림 (day 로 찾음)")]
        [SerializeField] BossLook[] looks;
        [SerializeField] BossCutscene cutscene;
        [SerializeField] BossHud hud;
        [SerializeField] BossDefeatPopup defeat;
        [SerializeField] RepairScreen repair;
        [Tooltip("보스가 앉은 뒤 첫 고장까지 (실제 초)")]
        [SerializeField] float firstBreakDelay = 20f;

        public static BossManager Instance { get; private set; }

        readonly Dictionary<CustomerParty, int> ordersLeft = new Dictionary<CustomerParty, int>(); // 테이블별 남은 주문 수 (지금 주문 포함)
        readonly List<MenuDefinition> usedMenus = new List<MenuDefinition>(); // 같은 메뉴가 거듭 나오지 않게
        GameBalance balance;
        BossEvent ev;
        Phase phase;
        BossLook look;
        BossScript script;
        readonly Dictionary<string[], int> spoken = new Dictionary<string[], int>(); // 대사 묶음별로 나온 횟수
        bool brokeOnce;
        float hp;
        float breakLeft;
        Interactable broken, lastBroken;

        // 보스가 들어올 자리를 비우는 동안 다른 손님을 받지 않는다
        public bool BlocksGuests => phase == Phase.Waiting && GameClock.Instance.Minutes >= ev.startHour * 60f;
        // 보스전 동안 일반 손님이 드물게 오게 하는 입장 간격 배율
        public float ArrivalMultiplier => phase == Phase.Entering || phase == Phase.Fighting ? ev.quietMultiplier : 1f;

        void Awake() => Instance = this;

        void OnDestroy()
        {
            if (Instance == this) Instance = null;
        }

        void Start()
        {
            balance = GameBalance.Instance;
            if (!TutorialSession.Active) ev = balance.BossFor(SaveSystem.Current.day);
            if (ev == null) return;
            look = looks.First(l => l.day == ev.day);
            script = BossScript.For(ev.day);
            phase = Phase.Waiting;
        }

        void Update()
        {
            if (BlocksGuests && !EventDialog.IsShowing) TryEnter();
            else if (phase == Phase.Fighting)
            {
                RefreshStatus();
                UpdateBreakdown();
            }
            else if (phase == Phase.Lost && !EventDialog.IsShowing && !defeat.isActiveAndEnabled)
                defeat.Open(ev.displayName, Mathf.CeilToInt(hp), SaveSystem.Current.day);
        }

        // ───────── 입장·주문 ─────────

        void TryEnter()
        {
            var parties = CustomerManager.Instance.SpawnBoss(ev, look.look);
            if (parties == null) return; // 빈 테이블이 모자람
            foreach (var party in parties) ordersLeft[party] = ev.orders;
            hp = ev.hp;
            phase = Phase.Entering; // 앉기 전에 또 들어오지 않게
            if (AudioManager.Instance != null) AudioManager.Instance.SetBossMood(true);
            cutscene.PlayIntro(ev.day, ev.displayName, look, script.Intro);
        }

        // 일행이 테이블에 앉음 (CustomerManager). 처음 앉을 때 전투가 시작되고, 테이블마다 첫 주문을 한다
        public void Seated(CustomerParty party)
        {
            if (phase == Phase.Entering)
            {
                phase = Phase.Fighting;
                breakLeft = firstBreakDelay;
                hud.Show(ev.displayName, ev.hp);
            }
            Order(party);
        }

        OrderLine Order(CustomerParty party)
        {
            var line = NextDrink();
            CustomerManager.Instance.OrderFromSeat(party, line, ev.patience);
            return line;
        }

        OrderLine NextDrink()
        {
            int day = SaveSystem.Current.day;
            var candidates = balance.Recipes
                .Select(r => (menu: balance.FindMenu(r.MenuId), recipe: r))
                .Where(c => c.menu != null && !c.menu.IsDessert && c.menu.IsUnlocked(day) && !usedMenus.Contains(c.menu))
                .ToList();
            var pick = candidates[Random.Range(0, candidates.Count)];
            usedMenus.Add(pick.menu);
            return new OrderLine(pick.menu, pick.recipe.Temperature, ev.partySize,
                DrinkOptions.Random(DrinkOptions.Applicable(pick.recipe, balance), ev.maxOptions));
        }

        // ───────── HP ─────────

        // 쟁반을 받음 (CustomerManager.Serve)
        public void Served(CustomerParty party, IReadOnlyList<HeldItem> items)
        {
            if (phase == Phase.Fighting) Resolve(party, Mathf.RoundToInt(Damage(party, items)), missed: false);
        }

        // 시간 안에 못 받음. 환불과 이탈 감점은 CustomerManager 가 이미 처리했다
        public void Missed(CustomerParty party)
        {
            if (phase == Phase.Fighting) Resolve(party, 0, missed: true);
        }

        float Damage(CustomerParty party, IReadOnlyList<HeldItem> items)
        {
            var want = party.Wanted[0];
            float sum = 0f;
            foreach (var item in items.Where(i => want.Matches(i.Menu, i.Temperature)).Take(want.Quantity))
            {
                float grade = item.Grade switch
                {
                    DrinkGrade.Perfect => ev.perfectDamage,
                    DrinkGrade.Good => ev.goodDamage,
                    DrinkGrade.Bad => ev.badDamage,
                    _ => 0f,
                };
                sum += Mathf.Max(0f, grade - ev.optionMissDamage * DrinkOptions.Mismatches(want.Options, item.Options));
            }
            return sum / want.Quantity * Mathf.Lerp(1f, ev.slowestRate, party.WaitedSeconds / ev.patience);
        }

        void Resolve(CustomerParty party, int damage, bool missed)
        {
            ordersLeft[party]--;
            hp = Mathf.Max(0f, hp - damage);
            hud.SetHp(hp);
            if (hp <= 0f)
            {
                Win(damage);
                return;
            }
            string result = missed ? "(시간 초과! 데미지 0)" : $"(데미지 {damage}, 남은 HP {hp:0})";
            if (ordersLeft[party] > 0)
            {
                var line = Order(party);
                string order = OrderText.Sentences(new List<OrderLine> { line })[0].Replace(" 주세요.", script.OrderEnd);
                Say(damage, $"{result} {Reaction(damage, missed)}", order);
                return;
            }
            if (missed) CustomerManager.Instance.DismissBoss(party);
            if (ordersLeft.Values.All(left => left <= 0)) Lose(damage, $"{result} {Reaction(damage, missed)}");
            else if (missed) hud.Notice(result); // 여러 테이블이 거의 동시에 시간을 넘기므로 대사 없이 알린다
            else Say(damage, $"{result} {Reaction(damage, missed)}");
        }

        // 받은 쟁반에 대한 보스의 한마디
        string Reaction(int damage, bool missed) => NextLine(
            missed ? script.Late
            : damage <= 0 ? script.Fail
            : damage >= ev.goodDamage ? script.Great
            : damage > ev.badDamage ? script.Fine
            : script.Bad);

        string NextLine(string[] lines)
        {
            spoken.TryGetValue(lines, out int count);
            spoken[lines] = count + 1;
            return lines[count % lines.Length];
        }

        void Win(int damage)
        {
            phase = Phase.Won;
            hud.Hide();
            Repaired();
            if (repair.isActiveAndEnabled) repair.Close();
            // 아직 음료를 기다리던 다른 테이블도 함께 일어난다
            foreach (var party in ordersLeft.Where(p => p.Value > 0 && p.Key.Current == CustomerParty.State.Waiting).Select(p => p.Key).ToList())
                CustomerManager.Instance.DismissBoss(party);
            SaveSystem.Current.money += ev.winTip;
            DayResult.Today.tips += ev.winTip;
            DayResult.Today.eventReputationChange += ev.winReputation; // 오늘 정산 평판에 더함 (SFR-072)
            if (AudioManager.Instance != null) AudioManager.Instance.SetBossMood(false);
            var lines = script.Win.Select(l => l.Replace("{0}", $"{ev.winTip:N0}")).ToArray();
            lines[0] = $"(데미지 {damage}! HP 0) {lines[0]}";
            Say(damage, lines);
        }

        void Lose(int damage, string result)
        {
            phase = Phase.Lost;
            hud.Hide();
            if (AudioManager.Instance != null) AudioManager.Instance.SetBossMood(false);
            Say(damage, script.Lose.Prepend(result).ToArray());
        }

        // 강제 종료 시각(22:00)이 됨 (BusinessDay). 보스전 중이면 패배로 끝내고 true
        public bool TimeUp()
        {
            if (phase == Phase.Entering || phase == Phase.Fighting) Lose(0, $"(영업 시간 끝! 남은 HP {hp:0})");
            return phase == Phase.Lost;
        }

        void Say(int damage, params string[] lines) => cutscene.Say(ev.displayName, look, damage, lines);

        // 남은 주문 수와 가장 급한 주문의 남은 시간
        void RefreshStatus()
        {
            float seconds = float.MaxValue;
            foreach (var party in ordersLeft.Keys)
                if (party != null && party.Order != null) seconds = Mathf.Min(seconds, party.Patience);
            hud.SetStatus(ordersLeft.Values.Sum(), seconds < float.MaxValue ? Mathf.CeilToInt(seconds) : -1);
        }

        // ───────── 기기 고장 (DAY 15) ─────────

        // 한 번에 한 대만. 기기 화면을 보는 중에는 고장 내지 않고 닫을 때까지 미룬다
        void UpdateBreakdown()
        {
            if (ev.breakInterval <= 0f || broken != null) return;
            breakLeft -= GameClock.Delta;
            if (breakLeft > 0f || Popup.AnyOpen) return;
            var candidates = Interactable.All.Where(i => i != lastBroken && BreakableStations.Contains(i.name)).ToList();
            broken = lastBroken = candidates[Random.Range(0, candidates.Count)];
            broken.Override = () => repair.Open(Repaired);
            Tint(BrokenTint);
            hud.SetWarning($"{broken.name} 고장! 기기 앞에서 {KeyBindings.Label(GameAction.Interact)} 키로 수리하세요");
            if (AudioManager.Instance != null) AudioManager.Instance.PlayWarning();
            if (brokeOnce || script.FirstBreak == null) return;
            brokeOnce = true;
            Say(0, string.Format(script.FirstBreak, broken.name));
        }

        void Repaired()
        {
            if (broken == null) return;
            broken.Override = null;
            Tint(Color.white);
            broken = null;
            breakLeft = ev.breakInterval;
            hud.SetWarning(null);
        }

        void Tint(Color color)
        {
            if (broken.TryGetComponent<SpriteRenderer>(out var sr)) sr.color = color;
        }
    }
}
