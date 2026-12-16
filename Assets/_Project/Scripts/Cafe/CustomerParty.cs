using System.Collections.Generic;
using System.Linq;
using CafeTime.Core;
using UnityEngine;

namespace CafeTime.Cafe
{
    // 손님 일행 (1~4명). 입장 → 베이커리 직접 픽업 → 줄 서기 → 주문 → 테이블에서 대기 → 테이블로 가져다준 음료 받고 마시기 → 퇴장 (ADR-0077) (SFR-024, 025, 057)
    public class CustomerParty : MonoBehaviour
    {
        public enum State { ToShowcase, ToQueue, Queued, ToTable, Waiting, Drinking, Leaving }

        public State Current { get; set; }
        public List<Customer> Members { get; } = new List<Customer>();
        public List<OrderLine> Wanted { get; set; }   // 손님이 실제로 원하는 메뉴
        public CafeTable Table { get; set; }
        public Order Order { get; set; }
        public int QueueIndex { get; set; } = -1;
        public float Patience { get; set; }           // 남은 인내심 (실제 초)
        public float MaxPatience { get; set; }
        public float KioskLeft { get; set; }          // 키오스크 자동 주문까지 남은 시간 (포스기 3단계, ADR-0057)
        public float WaitedSeconds { get; set; }      // 주문 후 서빙까지 걸린 시간 (만족도)
        public float StayLeft { get; set; }
        public float StayTotal { get; set; }          // 서빙받은 뒤 머무는 전체 시간 (먹는 진행률, ADR-0053)
        public List<HeldItem> Served { get; set; }    // 받은 음료·디저트 (퇴식구 쟁반 내용, SFR-060)
        public WorldGauge Gauge { get; set; }

        public List<OrderLine> CollectedBakery { get; } = new List<OrderLine>(); // 직접 집은 베이커리 (SFR-026, 056)
        public List<OrderLine> EatenBakery { get; set; }  // 서빙 때 받은 베이커리. 테이블에 놓고 먹는다 (ADR-0053)
        public bool MealShown { get; set; }               // 받은 음식을 테이블에 놓았는지

        // 단골손님 (ADR-0049). null 이면 일반 손님. Visits = 오늘 전까지 주문한 횟수
        public RegularCustomer Regular { get; set; }
        public int RegularVisits { get; set; }
        public bool RegularRemembered { get; set; } // true 면 메뉴를 말하지 않고 '늘 마시던 걸로' 주문

        public bool IsBoss { get; set; }          // 까다로운 단골: 중간보스 (ADR-0080)
        public WorldGauge BossGauge { get; set; } // 보스 HP. 보스가 아니면 null

        public bool IsChapterBoss { get; set; } // 구간 보스 일행 (ADR-0081). HP 는 BossManager 가 맡는다

        public bool LunchRush { get; set; } // 점심시간 러시에 들어온 손님 (ADR-0050). 음료를 받고 금방 떠난다

        // 진상 손님 (SFR-009 DAY 8, ADR-0058). null 이면 일반 손님
        public ComplaintEvent Complaint { get; set; }
        public bool ComplaintRaised { get; set; } // 불만을 이미 말했는지 (하루 한 번)
        public bool Remaking { get; set; }        // '다시 만들기'를 골라 다시 만든 음료를 기다리는 중
        public int Paid { get; set; }             // 포스기에서 결제한 금액 ('사과하기' 환불 금액)

        public Customer Leader => Members[0];
        public bool Arrived => Members.All(m => !m.IsMoving);

        public List<string> Sentences
        {
            get
            {
                if (Regular != null) return RegularSentences();
                var sentences = OrderText.Sentences(Wanted.Where(l => !l.Menu.IsDessert).ToList());
                // 집어 온 베이커리 품목·수량을 대사로 알려 주고 플레이어가 직접 포스기에 입력한다 (SFR-026).
                foreach (var sentence in OrderText.Sentences(CollectedBakery))
                    sentences.Add(sentence.Replace(" 주세요.", " 결제해 주세요."));
                if (Complaint != null) sentences.Insert(0, "(팔짱을 끼며) 빨리 좀 해 주세요. 바쁘거든요."); // 진상 손님 (ADR-0058)
                return sentences;
            }
        }

        // 단골 주문 대사: 이름을 밝히고, 기억해 줄 때가 되면 메뉴 없이 '늘 마시던 걸로' (SFR-009 DAY 9, ADR-0049)
        List<string> RegularSentences()
        {
            string name = Regular.displayName;
            if (RegularRemembered)
            {
                string options = DrinkOptions.Describe(Wanted[0].Options); // 보스만 옵션이 붙는다 (ADR-0080)
                return new List<string>
                {
                    $"{name}{Copula(name)}! 사장님, 또 왔어요.",
                    options.Length == 0 ? "늘 마시던 걸로 주세요." : $"늘 마시던 걸로, ({options}) 주세요.",
                };
            }
            string greeting = RegularVisits == 0
                ? $"안녕하세요, 근처에 사는 {name}{Copula(name)}."
                : $"{name}{Copula(name)}! 오늘도 들렀어요.";
            var sentences = new List<string> { greeting };
            sentences.AddRange(OrderText.Sentences(Wanted));
            return sentences;
        }

        // 받침이 있으면 "이에요", 없으면 "예요"
        static string Copula(string word)
        {
            if (string.IsNullOrEmpty(word)) return "예요";
            char last = word[word.Length - 1];
            bool batchim = last >= 0xAC00 && last <= 0xD7A3 && (last - 0xAC00) % 28 != 0;
            return batchim ? "이에요" : "예요";
        }

        // 받은 물건으로 만족도 계산 (0~100, SFR-068 계산식은 추후 결정 → 임시)
        //  - 원한 메뉴(메뉴+HOT/ICE)와 다른 물건 1개마다 크게 하락
        //  - 음료 등급: 좋음 -10, 나쁨 -30, 실패 -60
        //  - 주문 옵션이 다른 묶음 1개마다 -20 (ADR-0078)
        //  - 대기 시간: 인내심을 다 쓸수록 최대 -30
        public float Satisfaction(IReadOnlyList<HeldItem> received, float servePatience)
        {
            float score = MatchScore(Wanted, received);
            score += LatteArtBonus(Wanted, received);
            score -= 30f * Mathf.Clamp01(WaitedSeconds / servePatience);
            return Mathf.Clamp(score, 0f, 100f);
        }

        // 라떼아트(하트·로제타) 만족도 보너스. 주문한 음료 잔 수로 나눈다 (ADR-0059). 기다리게 한 감점을 메워 준다
        static float LatteArtBonus(IEnumerable<OrderLine> wanted, IReadOnlyList<HeldItem> received)
        {
            int total = Mathf.Max(1, wanted.Where(l => !l.Menu.IsDessert).Sum(l => l.Quantity));
            var balance = GameBalance.Instance;
            return received.Sum(item => balance.LatteArtBonus(item.LatteArt)) / total;
        }

        // 원한 음료와 받은 물건을 비교한 점수 (0~100, 대기 시간 제외). 단체 주문도 같은 기준을 쓴다 (ADR-0042)
        public static float MatchScore(IEnumerable<OrderLine> wanted, IReadOnlyList<HeldItem> received)
        {
            var remaining = wanted.Where(l => !l.Menu.IsDessert).SelectMany(l => Enumerable.Repeat((l.Menu, l.Temperature, l.Options), l.Quantity)).ToList();
            int total = Mathf.Max(1, remaining.Count);
            float score = 100f;
            int wrong = 0;
            foreach (var item in received)
            {
                // 같은 메뉴가 옵션만 다르게 여러 잔이면 옵션이 가장 잘 맞는 자리에 넣는다
                int index = -1, best = int.MaxValue;
                for (int i = 0; i < remaining.Count; i++)
                {
                    var w = remaining[i];
                    if (w.Menu != item.Menu || w.Temperature != item.Temperature) continue;
                    int miss = DrinkOptions.Mismatches(w.Options, item.Options);
                    if (miss < best) { best = miss; index = i; }
                }
                if (index >= 0)
                {
                    remaining.RemoveAt(index);
                    score -= OptionPenalty * best / total;
                }
                else wrong++; // 주문과 다른 음료
                if (item.Grade == DrinkGrade.Good) score -= 10f / total;
                else if (item.Grade == DrinkGrade.Bad) score -= 30f / total;
                else if (item.Grade == DrinkGrade.Failed) score -= 60f / total;
            }
            // 다른 음료·못 받은 음료 1개당 −100/주문 개수. 다른 음료가 못 받은 자리를 대신하면 한 번만 깎는다 (ADR-0018 덜 채운 서빙)
            score -= 100f / total * Mathf.Max(wrong, remaining.Count);
            return Mathf.Clamp(score, 0f, 100f);
        }

        // 옵션 묶음 1개가 다를 때 깎는 만족도 (음료 1잔 기준, 주문 잔 수로 나눔, ADR-0078)
        const float OptionPenalty = 20f;

        // 일행 인원수만큼 원하는 음료(+가끔 디저트)를 정한다. 그 DAY에 해금된 메뉴만, 옵션은 DAY에 따라 (ADR-0078)
        public static List<OrderLine> RandomWants(int size, GameBalance balance)
        {
            int day = SaveSystem.Current != null ? SaveSystem.Current.day : 1;
            var drinks = balance.Menus.Where(m => !m.IsDessert && m.IsUnlocked(day)).ToList();
            var desserts = balance.Menus.Where(m => m.IsDessert && m.IsUnlocked(day)).ToList();
            var lines = new List<OrderLine>();

            void Add(MenuDefinition menu, Temperature temperature, DrinkOption options)
            {
                var line = lines.Find(l => l.Matches(menu, temperature, options));
                if (line != null) line.Quantity++;
                else lines.Add(new OrderLine(menu, temperature, 1, options));
            }

            for (int i = 0; i < size; i++)
            {
                var menu = drinks[Random.Range(0, drinks.Count)];
                var temperature = menu.OnlyTemperature != Temperature.None ? menu.OnlyTemperature
                    : Random.value < 0.5f ? Temperature.Hot : Temperature.Ice;
                Add(menu, temperature, RandomOptions(menu, temperature, day, balance));
            }
            if (desserts.Count > 0 && Random.value < balance.DessertChance)
            {
                int count = Random.Range(1, size + 1);
                for (int i = 0; i < count; i++) Add(desserts[Random.Range(0, desserts.Count)], Temperature.None, DrinkOption.None);
            }
            // 음료 먼저, 디저트 나중 (대사 순서)
            return lines.OrderBy(l => l.Menu.IsDessert).ToList();
        }

        // 한 잔의 옵션: DAY에 따른 최대 개수 안에서 확률로 (GameBalance, ADR-0078)
        static DrinkOption RandomOptions(MenuDefinition menu, Temperature temperature, int day, GameBalance balance)
        {
            int max = balance.MaxDrinkOptions(day);
            if (max <= 0 || Random.value >= balance.DrinkOptionChance) return DrinkOption.None;
            if (max > 1 && Random.value >= balance.SecondDrinkOptionChance) max = 1;
            var applicable = DrinkOptions.Applicable(balance.FindRecipe(menu.Id, temperature), balance);
            return DrinkOptions.Random(applicable, max);
        }
    }
}
