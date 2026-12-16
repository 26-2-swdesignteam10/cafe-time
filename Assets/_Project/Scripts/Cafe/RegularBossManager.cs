using System.Collections.Generic;
using System.Linq;
using CafeTime.Core;
using UnityEngine;

namespace CafeTime.Cafe
{
    // 까다로운 단골(중간보스) 이벤트 (SFR-009, ADR-0080)
    //  1. 단골 한 명이 평소 방문 대신 보스로 온다. 들어올 때 대화창으로 규칙을 알린다
    //  2. 첫 잔은 옵션이 붙은 늘 마시던 음료 (포스기 주문). 받으면 등급·속도·옵션에 따라 HP 가 줄어든다
    //  3. 둘째 잔은 옵션이 많은 다른 음료. 포스기 없이 바로 주문되고 자리에서 기다린다
    //  4. 2잔 안에 HP 를 0 으로 만들면 큰 팁과 평판, 아니면 평판이 조금 내린다
    // CustomerManager 가 오늘 이벤트일 때 붙인다 (씬 오브젝트가 필요 없음)
    public class RegularBossManager : MonoBehaviour
    {
        const string ChoiceId = "regular_boss"; // SaveData.choices: win / lose (SFR-071)

        RegularBossEvent ev;
        RegularCustomer regular;
        Sprite portrait;
        CustomerManager customers;
        EventDialog dialog;
        GameBalance balance;
        float hp;
        bool secondCup;
        bool finished;

        public void Init(RegularBossEvent boss, RegularCustomer who, Sprite face, CustomerManager owner)
        {
            ev = boss;
            regular = who;
            portrait = face;
            customers = owner;
            balance = GameBalance.Instance;
            hp = ev.hp;
            dialog = FindAnyObjectByType<EventDialog>(FindObjectsInactive.Include);
        }

        // 첫 잔: 늘 마시던 음료에 붙일 수 있는 옵션을 최대한
        public List<OrderLine> FirstWants(MenuDefinition menu, Temperature temperature) =>
            new List<OrderLine> { new OrderLine(menu, temperature, 1, RandomOptions(menu, temperature)) };

        // 들어올 때 규칙을 알린다
        public void Announce() => Say(
            "사장님, 오늘은 손님이 아니라 심사위원으로 왔어요. 제 입맛, 꽤 까다로운 거 아시죠?",
            $"딱 두 잔 마셔 볼게요. 빠르고 맛있게 주실수록 제 HP {ev.hp}이 많이 깎일 거예요.",
            "두 잔 안에 HP를 0으로 만들면 팁은 두둑하게 드릴게요!");

        // 음료를 받을 때마다 (CustomerManager.Serve). 첫 잔이면 둘째 잔을 주문하고 다시 기다린다
        public void Served(CustomerParty party, IReadOnlyList<HeldItem> items)
        {
            if (finished) return;
            int damage = Mathf.RoundToInt(Damage(party, items));
            hp = Mathf.Max(0f, hp - damage);
            party.BossGauge.Set(hp / ev.hp);
            if (hp > 0f && !secondCup)
            {
                OrderSecond(party, damage);
                return;
            }
            bool win = hp <= 0f;
            Finish(win);
            if (win)
            {
                SaveSystem.Current.money += ev.winTip;
                DayResult.Today.tips += ev.winTip;
                Say($"(데미지 {damage}! HP 0)", "졌다, 졌어! 이 동네에서 사장님 커피가 제일이에요.", $"약속한 팁 ₩{ev.winTip:N0}이에요. 앞으로도 매일 올게요!");
            }
            else Say($"(데미지 {damage}, 남은 HP {hp:0})", "음... 나쁘진 않은데, 제 기대에는 조금 못 미쳤어요.", "다음엔 더 빠르고 맛있게 부탁드려요!");
        }

        // 음료를 못 받고 떠남 (인내심이 다함, 영업 종료)
        public void Left()
        {
            if (!finished) Finish(false);
        }

        void Finish(bool win)
        {
            finished = true;
            DayResult.Today.eventReputationChange += win ? ev.winReputation : ev.loseReputation; // 오늘 정산 평판에 더함 (SFR-072)
            SaveSystem.Current.SetChoice(ChoiceId, win ? "win" : "lose");
        }

        float Damage(CustomerParty party, IReadOnlyList<HeldItem> items)
        {
            var want = party.Wanted.First(l => !l.Menu.IsDessert);
            var drink = items.FirstOrDefault(i => want.Matches(i.Menu, i.Temperature));
            if (drink == null) return 0f;
            float damage = drink.Grade switch
            {
                DrinkGrade.Perfect => ev.perfectDamage,
                DrinkGrade.Good => ev.goodDamage,
                DrinkGrade.Bad => ev.badDamage,
                _ => 0f,
            };
            float waited = party.WaitedSeconds / Mathf.Max(1f, balance.Difficulty(SaveSystem.Current.day).servePatience);
            damage *= Mathf.Lerp(1f, ev.slowestRate, waited);
            return Mathf.Max(0f, damage - ev.optionMissDamage * DrinkOptions.Mismatches(want.Options, drink.Options));
        }

        void OrderSecond(CustomerParty party, int damage)
        {
            secondCup = true;
            var line = SecondDrink(party.Wanted[0].Menu);
            party.Wanted = new List<OrderLine> { line };
            party.WaitedSeconds = 0f;
            SaveSystem.Current.money += line.Price;
            DayResult.Today.revenue += line.Price;
            party.Order = OrderBoard.Instance.Register(new List<OrderLine> { line.Copy() }, line.Price, party);
            customers.WaitForRemake(party, balance.Difficulty(SaveSystem.Current.day).servePatience);
            Say($"(데미지 {damage}, 남은 HP {hp:0})", "흠, 이제 한 잔 남았어요. 마지막은 좀 어려울걸요?",
                $"{OrderText.Sentences(party.Wanted)[0]} 값은 여기 두고, 자리에서 기다릴게요.");
        }

        // 둘째 잔: 첫 잔과 다른 해금 음료 중 옵션 묶음을 2개 이상 붙일 수 있는 것
        OrderLine SecondDrink(MenuDefinition first)
        {
            int day = SaveSystem.Current.day;
            var candidates = balance.Recipes
                .Select(r => (menu: balance.FindMenu(r.MenuId), r.Temperature, options: DrinkOptions.Applicable(r, balance)))
                .Where(c => c.menu != null && !c.menu.IsDessert && c.menu != first && c.menu.IsUnlocked(day)
                            && DrinkOptions.Groups.Count(g => (c.options & g) != 0) >= 2)
                .ToList();
            var pick = candidates[Random.Range(0, candidates.Count)];
            return new OrderLine(pick.menu, pick.Temperature, 1, DrinkOptions.Random(pick.options, ev.maxOptions));
        }

        DrinkOption RandomOptions(MenuDefinition menu, Temperature temperature) =>
            DrinkOptions.Random(DrinkOptions.Applicable(balance.FindRecipe(menu.Id, temperature), balance), ev.maxOptions);

        void Say(params string[] lines)
        {
            if (dialog != null) dialog.Show(regular.displayName, portrait, lines, null);
        }
    }
}
