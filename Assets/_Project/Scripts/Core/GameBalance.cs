using System.Collections.Generic;
using System.Linq;
using UnityEngine;
using UnityEngine.Serialization;

namespace CafeTime.Core
{
    // 여러 씬이 함께 쓰는 밸런스 수치 (ADR-0009). 값은 docs/GAME_DATA.md 와 함께 관리한다.
    // 에셋 위치: Assets/_Project/Resources/GameBalance.asset (CafeTime > Create Game Balance 로 생성)
    [CreateAssetMenu(fileName = "GameBalance", menuName = "CafeTime/Game Balance")]
    public class GameBalance : ScriptableObject
    {
        public const int TotalDays = 15; // SFR-005

        [Header("진행")]
        [Tooltip("시작 보유금 (2026-12-09 사용자 결정 0원, ADR-0074)")]
        [SerializeField] int startingMoney = 0;
        [Tooltip("DAY 1 ~ 15 임대료 (SFR-071)")]
        [SerializeField] int[] rentByDay = DefaultRent();
        [Range(1f, 5f)]
        [SerializeField] float initialReputation = 3f;

        [Header("재료 (SFR-010)")]
        [SerializeField] List<IngredientDefinition> ingredients = DefaultIngredients();

        [Header("메뉴 (SFR-026, 판매가 임시)")]
        [SerializeField] List<MenuDefinition> menus = DefaultMenus();

        [Header("영업 시간 (SFR-014)")]
        [Tooltip("게임 시간 1시간이 실제 몇 초인지 (명세 2분 → ADR-0021 35초, 하루 약 7분)")]
        [SerializeField] float secondsPerGameHour = 35f;
        [SerializeField] int openHour = 9;
        [Tooltip("손님 입장 마감 시각 (17.5 = 17:30). 이후 새 손님은 오지 않고, 남은 손님을 다 보내면 하루가 끝난다")]
        [SerializeField] float entryCloseHour = 20f; // ADR-0055
        [Tooltip("마감 시각. 이때까지 손님을 다 보내지 못하면 넘긴 시간만큼 감점 (영업은 계속된다)")]
        [SerializeField] int closeHour = 21;         // ADR-0055
        [Tooltip("이 시각이 되면 손님이 남아 있어도 영업을 끝낸다")]
        [SerializeField] int forceCloseHour = 22;    // ADR-0082

        [Header("손님 (SFR-024, 025, 057, 058) — 임시값, 시간은 실제 초")]
        [Tooltip("DAY 1 ~ 15 손님 난이도: 입장 간격, 일행 인원 가중치, 인내심 (ADR-0020)")]
        [SerializeField] List<DayDifficulty> difficultyByDay = DefaultDifficulty();
        [Tooltip("일행이 디저트를 같이 주문할 확률")]
        [Range(0f, 1f)] [SerializeField] float dessertChance = 0.35f;
        [Tooltip("음료를 받은 뒤 테이블에 머무는 시간")]
        [SerializeField] float stayDuration = 20f;
        [Tooltip("만족도 100일 때 팁을 줄 확률 (만족도에 비례)")]
        [Range(0f, 1f)] [SerializeField] float maxTipChance = 0.6f;
        [Tooltip("팁 금액 (일행 1명당)")]
        [SerializeField] int tipPerPerson = 500;
        [Tooltip("이 만족도 평균일 때 평판 변동 0 (SFR-072)")]
        [SerializeField] float neutralSatisfaction = 60f;
        [Tooltip("하루 평판 변동 최대치 (+/-)")]
        [SerializeField] float maxReputationChange = 0.5f;
        [Tooltip("평판 ★3 기준, 별 1개당 손님 입장 빈도 변화 (0.1 = ±10%). 점심 러시에는 적용하지 않음 (ADR-0075)")]
        [SerializeField] float reputationVisitorRatePerStar = 0.1f;
        [Tooltip("평판 ★3 기준, 별 1개당 팁 금액(1명당) 변화. 10원 단위 반올림 (ADR-0075)")]
        [SerializeField] int reputationTipPerStar = 100;

        [Header("단골손님 (SFR-009 DAY 9, ADR-0049) — 임시값")]
        [Tooltip("이름 있는 단골. firstDay 부터 매일 한 번 혼자 방문해 늘 마시는 메뉴를 주문한다")]
        [SerializeField] List<RegularCustomer> regulars = DefaultRegulars();
        [Tooltip("이 횟수만큼 주문한 뒤부터는 메뉴를 말하지 않고 '늘 마시던 걸로' 주문한다")]
        [SerializeField] int regularVisitsToRemember = 2;
        [Tooltip("단골이 이 만족도 이상이면 반드시 주는 팁")]
        [SerializeField] int regularTip = 2000;
        [Range(0f, 100f)] [SerializeField] float regularTipMinSatisfaction = 70f;
        [Tooltip("단골 방문 게임 시각 범위 (시). 매일 이 사이에서 무작위")]
        [SerializeField] Vector2 regularVisitHours = new Vector2(9.5f, 16.5f);

        [Header("단체 주문 이벤트 (SFR-009, ADR-0042) — 임시값")]
        [Tooltip("단체 주문이 나온 날의 설정. 그 DAY 이하에서 가장 늦은 줄을 쓴다 (DAY 순서로)")]
        [SerializeField] List<GroupOrderEvent> groupOrders = DefaultGroupOrders();

        [Header("인플루언서 방문 이벤트 (SFR-009, ADR-0048) — 임시값")]
        [Tooltip("인플루언서가 나온 날의 설정. 그 DAY 이하에서 가장 늦은 줄을 쓴다 (DAY 순서로)")]
        [SerializeField] List<InfluencerEvent> influencerEvents = DefaultInfluencerEvents();

        [Header("점심시간 러시 이벤트 (SFR-009, ADR-0050) — 임시값")]
        [Tooltip("점심 러시가 나온 날의 설정. 그 DAY 이하에서 가장 늦은 줄을 쓴다 (DAY 순서로)")]
        [SerializeField] List<LunchRushEvent> lunchRushes = DefaultLunchRushes();

        [Header("진상 손님 이벤트 (SFR-009, ADR-0058) — 임시값")]
        [Tooltip("진상 손님이 나온 날의 설정. 그 DAY 이하에서 가장 늦은 줄을 쓴다 (DAY 순서로)")]
        [SerializeField] List<ComplaintEvent> complaintEvents = DefaultComplaintEvents();

        [Header("까다로운 단골 이벤트 (SFR-009, ADR-0080) — 임시값")]
        [SerializeField] RegularBossEvent regularBoss = new RegularBossEvent();

        [Header("구간 보스 (SFR-009, ADR-0081) — 임시값")]
        [SerializeField] List<BossEvent> bosses = DefaultBosses();

        [Header("주문 옵션 (ADR-0078) — 임시값")]
        [Tooltip("이 DAY부터 손님이 옵션을 붙인다 (음료 1잔에 최대 1개)")]
        [SerializeField] int drinkOptionStartDay = 6;
        [Tooltip("이 DAY부터 음료 1잔에 옵션 최대 2개")]
        [SerializeField] int drinkOptionTwoDay = 11;
        [Tooltip("음료 1잔에 옵션이 붙을 확률")]
        [Range(0f, 1f)] [SerializeField] float drinkOptionChance = 0.4f;
        [Tooltip("옵션 최대 2개인 DAY에, 옵션이 붙은 잔이 2개가 될 확률")]
        [Range(0f, 1f)] [SerializeField] float secondDrinkOptionChance = 0.4f;

        [Header("레시피 (SFR-051) — 정량 임시값")]
        [SerializeField] List<RecipeDefinition> recipes = DefaultRecipes();
        [Tooltip("재료별 오차 비율이 이 값 이하면 '완벽'")]
        [SerializeField] float perfectTolerance = 0.1f;
        [Tooltip("이 값 이하면 '좋음', 넘으면 '나쁨'")]
        [SerializeField] float goodTolerance = 0.25f;

        [Header("커피잔·접시 (SFR-028, 064) — 임시값. 매일 영업 시작 때 모두 선반에 있다")]
        [SerializeField] int ceramicCups = 16; // 2026-11-18 사용자 요청 8 → 16
        [SerializeField] int plasticCups = 20; // 2026-11-18 사용자 요청 10 → 20 (10개씩 두 더미)
        [SerializeField] int plates = 6;

        [Header("에스프레소 머신 (SFR-031, 032, 035)")]
        [SerializeField] float grindSeconds = 7f;
        [Tooltip("탬퍼를 가루에 대고 누르고 있어야 하는 시간 (SFR-032)")]
        [SerializeField] float tampSeconds = 1f;
        [SerializeField] float extractSeconds = 7f;

        [Header("제빙기 (SFR-038, 039) — 임시값")]
        [SerializeField] int iceMax = 24;
        [Tooltip("얼음 1개를 만드는 시간 (실제 초)")]
        [SerializeField] float iceSecondsPerCube = 3f;
        [Tooltip("스쿱 1회에 담는 얼음 개수")]
        [SerializeField] int icePerScoop = 4;

        [Header("정수기 (SFR-043) — 임시값")]
        [Tooltip("물 받는 시간 (2026-11-17 사용자 요청 3초 → 6초, 2026-11-24 → 7초)")]
        [SerializeField] float waterSeconds = 7f;
        [SerializeField] float waterAmount = 200f;

        [Header("음료·쉐이크 제조실 (SFR-046, 047, 053, 054) — 임시값")]
        [Tooltip("시럽·청·연유 클릭 1회 투입량 (g)")]
        [SerializeField] float syrupPerClick = 10f;
        [Tooltip("스무디 원액 클릭 1회 투입량 (g)")]
        [SerializeField] float smoothiePerClick = 50f;
        [Tooltip("우유·탄산수를 누르고 있을 때 1초에 부어지는 양 (g)")]
        [SerializeField] float pourPerSecond = 50f;

        [Header("우유 스티밍 (ADR-0046) — 임시값")]
        [SerializeField] float pitcherCapacity = 400f;       // 피처에 담을 수 있는 우유 (g)
        [SerializeField] float coldMilkTemperature = 5f;     // 냉장 우유 온도 (℃)
        [SerializeField] float steamDegreesPerSecond = 15f;  // 스팀 중 초당 오르는 온도
        [SerializeField] float maxMilkTemperature = 90f;
        [SerializeField] float steamMinTemperature = 60f;    // 적정 구간. 벗어난 우유를 넣은 잔은 등급 한 단계 하락
        [SerializeField] float steamMaxTemperature = 70f;
        [Tooltip("저울에 표시되는 샷 1개 무게 (g)")]
        [SerializeField] float shotWeight = 30f;
        [Tooltip("저울에 표시되는 얼음 스쿱 1회 무게 (g)")]
        [SerializeField] float iceScoopWeight = 100f;
        [SerializeField] float teabagWeight = 2f;
        [SerializeField] float blendSeconds = 5f;

        [Header("스팀 소용돌이 연출 (ADR-0062, ADR-0064: 판정에는 쓰지 않음) — 임시값")]
        [Tooltip("노즐이 피처 가운데에서 비켜난 정도(0 = 가운데, 1 = 가장자리)가 이 범위면 소용돌이가 잘 돈다")]
        [SerializeField] Vector2 whirlSweetSpot = new Vector2(0.25f, 0.65f);
        [Tooltip("이보다 가장자리면 우유가 튄다 (소용돌이 없음)")]
        [SerializeField] float splashOffset = 0.85f;
        [Tooltip("소용돌이 세기(0~1)가 목표값으로 따라가는 초당 속도")]
        [SerializeField] float whirlBuildPerSecond = 1.5f;

        [Header("라떼아트·시럽 아트·젓기 (ADR-0059) — 임시값")]
        [Tooltip("로제타가 되려면 붓는 동안 좌우로 흔들어야 하는 횟수")]
        [SerializeField] int rosettaWiggles = 4;
        [Tooltip("라떼아트 만족도 보너스: 하트, 로제타 (음료 1잔 기준, 주문 잔 수로 나눔)")]
        [SerializeField] float heartBonus = 10f;
        [SerializeField] float rosettaBonus = 20f;
        [Tooltip("시럽 아트 정확도가 이 값 이상이어야 감점 없음 (0~1)")]
        [SerializeField] float syrupArtPass = 0.6f;
        [Tooltip("젓기 완료에 필요한 바퀴 수 (한 방향으로 돌린 만큼만 셈)")]
        [SerializeField] float stirTurns = 5f; // 2026-12-14 사용자 요청 (예전 3)

        [Header("퇴식구·설거지 (SFR-060, 064, 065) — 임시값")]
        [SerializeField] int trayReturnSlots = 4;
        [Range(0f, 1f)] [SerializeField] float napkinChance = 0.5f;
        [Tooltip("얼룩을 다 지우는 데 필요한 수세미 이동 거리 (화면 px)")]
        [SerializeField] float scrubDistance = 1200f;
        [SerializeField] float dryingSeconds = 15f;

        [Header("청소 요청 (SFR-066) — 임시값")]
        [SerializeField] float cleaningTimeLimit = 90f;
        [Tooltip("DAY 1 무작위 청소 요청 간격 (실제 초)")]
        [SerializeField] float cleaningInterval = 300f;
        [Tooltip("DAY가 지날 때마다 간격에 곱하는 값")]
        [SerializeField] float cleaningIntervalPerDay = 0.92f;

        [Header("점수 (SFR-068) — 임시값")]
        [SerializeField] int pointsPerOrder = 100;
        [Tooltip("손님 만족도(0~100) 1점당 점수")]
        [SerializeField] float pointsPerSatisfaction = 1f;
        [SerializeField] int penaltyLost = 100;
        [SerializeField] int penaltyDiscarded = 20;
        [SerializeField] int penaltyTrayLeft = 50;
        [SerializeField] int penaltyCleaning = 50;
        [Tooltip("마감 시각을 넘긴 게임 시간 10분마다 감점 (ADR-0055)")]
        [SerializeField] int penaltyOvertimePer10Min = 30;

        [Header("장비 업그레이드 (ADR-0057) — 가격·효과 임시값")]
        [SerializeField] List<EquipmentDefinition> equipment = DefaultEquipment();
        [Tooltip("식기세척기 1단계: 얼룩을 다 지우는 수세미 거리 배율")]
        [SerializeField] float upgradedScrubFactor = 0.5f;
        [Tooltip("식기세척기 2단계: 한 번 다 닦으면 함께 깨끗해지는 잔·접시 수")]
        [SerializeField] int upgradedDishesPerWash = 3;
        [Tooltip("에스프레소 머신 1단계 분쇄 시간 (초)")]
        [SerializeField] float upgradedGrindSeconds = 4f;
        [Tooltip("에스프레소 머신 2단계 추출 시간 (초)")]
        [SerializeField] float upgradedExtractSeconds = 4f;
        [Tooltip("포스기 1단계마다 줄 선 손님 인내심 증가 비율 (2단계까지)")]
        [SerializeField] float posPatiencePerLevel = 0.3f;
        [Tooltip("포스기 3단계 키오스크: 줄 맨 앞 손님이 스스로 주문을 마치는 시간 (실제 초)")]
        [SerializeField] float kioskSeconds = 2f;
        [Tooltip("퇴식구 1단계 쟁반 칸 수")]
        [SerializeField] int trayReturnSlotsLevel1 = 6;
        [Tooltip("퇴식구 2단계 쟁반 칸 수")]
        [FormerlySerializedAs("trayReturnSlotsLevel3")]
        [SerializeField] int trayReturnSlotsLevel2 = 8;
        [Tooltip("정수기 1단계 물 받는 시간 (초)")]
        [SerializeField] float waterSecondsLevel1 = 6f;
        [Tooltip("정수기 2단계 물 받는 시간 (초)")]
        [SerializeField] float waterSecondsLevel2 = 5f;
        [Tooltip("정수기 3단계 물 받는 시간 (초)")]
        [SerializeField] float waterSecondsLevel3 = 4f;

        [Header("알바생 (ADR-0057) — 일당·속도 임시값")]
        [SerializeField] List<StaffDefinition> staff = DefaultStaff();
        [Tooltip("하루에 고용할 수 있는 최대 인원")]
        [SerializeField] int maxStaffPerDay = 2;
        [Tooltip("테이블 하나 닦기, 쟁반 하나 치우기에 걸리는 시간 (실제 초)")]
        [SerializeField] float staffCleanSeconds = 3f;
        [Tooltip("알바생이 잔·접시 하나를 설거지하는 시간 (실제 초)")]
        [SerializeField] float staffWashSeconds = 5f;
        [Tooltip("음료를 맡은 알바생이 음료 한 잔을 만드는 시간 (실제 초, ADR-0074)")]
        [SerializeField] float staffDrinkSeconds = 30f;
        [Tooltip("테이블 청소 알바생이 테이블 하나를 치운 뒤 다음 청소까지 홀에서 쉬는 시간 (실제 초, ADR-0077)")]
        [SerializeField] float staffCleanInterval = 30f;
        [Tooltip("서빙 알바생이 쟁반 하나를 가져다준 뒤 다음 서빙까지 쉬는 시간 (실제 초, ADR-0077)")]
        [SerializeField] float staffServeInterval = 25f;
        [Tooltip("DAY 1 일당 = 기준 일당 × 이 값. DAY 15 까지 고르게 올라 wageScaleLastDay 가 된다 (ADR-0073)")]
        [SerializeField] float wageScaleFirstDay = 0.5f;
        [Tooltip("DAY 15 일당 = 기준 일당 × 이 값")]
        [SerializeField] float wageScaleLastDay = 1.5f;

        [Header("엔딩 (SFR-073) — 임시값. 최종 수익 = 최종 보유금 - 시작 자금 + 장비 가치 (ADR-0075)")]
        [SerializeField] int ending03Profit = 300000; // ADR-0075
        [SerializeField] float ending03Reputation = 3f;
        [SerializeField] int ending04Profit = 600000; // ADR-0075
        [SerializeField] float ending04Reputation = 4f;

        [Header("랭킹 서버 (SFR-069, 070, ADR-0068)")]
        [Tooltip("server/ 폴더의 랭킹 서버 주소. 다른 PC 에서 돌리면 그 PC 의 IP (예: http://192.168.0.10:3000)")]
        [SerializeField] string rankingServerUrl = "https://cafetime-ranking.onrender.com"; // 내 PC 서버로 시험할 때는 http://localhost:3000 (ADR-0069)

        static GameBalance instance;

        public static GameBalance Instance
        {
            get
            {
                if (instance == null)
                {
                    instance = Resources.Load<GameBalance>("GameBalance");
                    if (instance == null)
                        Debug.LogError("Resources/GameBalance 에셋이 없습니다. CafeTime > Create Game Balance 를 실행하세요.");
                }
                return instance;
            }
        }

        void OnEnable() => EnsureCatalog();

        // 기존 밸런스 에셋을 코드의 메뉴 구성에 맞춘다 (ADR-0038). 기존 가격·레시피 정량·재료 아이콘·재고 설정은 보존하고,
        // 없어진 메뉴·온도의 레시피는 지우고, 새 메뉴·레시피·재료·시작 재고만 추가한다. 메뉴 순서와 HOT/ICE 가능 여부는 코드 기준 (SFR-010, 026, 051)
        public void EnsureCatalog()
        {
            var merged = new List<MenuDefinition>();
            foreach (var menu in DefaultMenus())
            {
                var old = menus.Find(m => m.Id == menu.Id);
                merged.Add(old != null ? menu.WithPrice(old.Price) : menu);
            }
            menus = merged;

            recipes.RemoveAll(r => FindMenu(r.MenuId) is not { } m || !m.Allows(r.Temperature));
            foreach (var recipe in DefaultRecipes())
            {
                int index = recipes.FindIndex(r => r.MenuId == recipe.MenuId && r.Temperature == recipe.Temperature);
                if (index < 0) recipes.Add(recipe);
                // 재료 구성이 코드와 다르면(재료가 바뀌었거나 에셋이 깨진 경우) 코드 기본값으로. 샷 누락 복구(ADR-0043)도 여기에 포함된다.
                // 같은 구성이면 정량만 보존하고, 넣는 순서·마무리는 늘 코드 값 (ADR-0059)
                else recipes[index] = SameKeys(recipes[index], recipe) ? recipe.WithAmountsFrom(recipes[index]) : recipe;
            }
            // 카푸치노 시나몬은 토핑까지 두 번 넣어 10g → 20g (ADR-0059)
            MigrateRecipeAmount("cappuccino", Temperature.Hot, "cinnamon", 10f, 20f);
            // 콜드브루 물은 정수기 한 번 양(200g)에 맞춘다. 150g 이면 정확히 만들어도 '나쁨'이었다 (2026-12-17 사용자 요청)
            MigrateRecipeAmount("cold_brew", Temperature.Hot, RecipeKeys.HotWater, 150f, 200f);
            MigrateRecipeAmount("cold_brew", Temperature.Ice, RecipeKeys.ColdWater, 150f, 200f);

            var orderedIngredients = new List<IngredientDefinition>();
            foreach (var ingredient in DefaultIngredients())
                orderedIngredients.Add(ingredients.Find(i => i.Id == ingredient.Id) ?? ingredient);
            ingredients = orderedIngredients; // 코드에서 뺀 재료(예: 2026-11-18 일반 시럽)는 지운다

            // DAY 가 정해져 있던 예전 이벤트 설정은 랜덤 이벤트용 기본값으로 바꾼다 (ADR-0080)
            if (groupOrders == null || groupOrders.Exists(e => e.choiceId == "day4_group_order")) groupOrders = DefaultGroupOrders();
            if (influencerEvents == null || influencerEvents.Exists(e => e.choiceId == "day6_influencer")) influencerEvents = DefaultInfluencerEvents();
            if (complaintEvents == null || complaintEvents.Exists(e => e.choiceId == "day8_complaint")) complaintEvents = DefaultComplaintEvents();
            if (lunchRushes == null || !lunchRushes.Exists(e => e.day < 11)) lunchRushes = DefaultLunchRushes();
        }

        static bool SameKeys(RecipeDefinition a, RecipeDefinition b) =>
            a.Amounts.Count == b.Amounts.Count && a.Amounts.All(x => b.Amounts.Any(y => y.Key == x.Key));

        public int StartingMoney => startingMoney;
        public float InitialReputation => initialReputation;
        public IReadOnlyList<IngredientDefinition> Ingredients => ingredients;
        public IReadOnlyList<MenuDefinition> Menus => menus;

        public float SecondsPerGameHour => secondsPerGameHour;
        public int OpenHour => openHour;
        public float EntryCloseHour => entryCloseHour;
        public int CloseHour => closeHour;
        public int ForceCloseHour => forceCloseHour;
        public DayDifficulty Difficulty(int day) => difficultyByDay[Mathf.Clamp(day - 1, 0, difficultyByDay.Count - 1)];
        public float DessertChance => dessertChance;
        public float StayDuration => stayDuration;
        public float MaxTipChance => maxTipChance;
        public float NeutralSatisfaction => neutralSatisfaction;
        public float MaxReputationChange => maxReputationChange;
        public float ReputationBaseline => 3f;
        // 평판에 따른 손님 입장 빈도 배율: ★3 = 1배, 별 1개당 ± (소수 평판 그대로 비례, ADR-0075)
        public float ReputationVisitorRate(float reputation) => Mathf.Max(0.1f, 1f + reputationVisitorRatePerStar * (reputation - ReputationBaseline));
        // 평판에 따른 1명당 팁 금액, 10원 단위 반올림 (ADR-0075)
        public int TipPerPersonAt(float reputation) => Mathf.Max(0, Mathf.RoundToInt((tipPerPerson + reputationTipPerStar * (reputation - ReputationBaseline)) / 10f) * 10);
        // 이벤트 설정: 그 DAY 이하에서 가장 늦은 줄. 오늘 어떤 이벤트가 일어나는지는 DailyEvents 가 정한다 (SFR-009, ADR-0080)
        public GroupOrderEvent GroupOrderFor(int day) => groupOrders?.FindLast(e => e.day <= day);
        public IReadOnlyList<RegularCustomer> Regulars => regulars;
        public int RegularVisitsToRemember => regularVisitsToRemember;
        public int RegularTip => regularTip;
        public float RegularTipMinSatisfaction => regularTipMinSatisfaction;
        public Vector2 RegularVisitHours => regularVisitHours;
        public InfluencerEvent InfluencerFor(int day) => influencerEvents?.FindLast(e => e.day <= day);
        public LunchRushEvent LunchRushFor(int day) => lunchRushes?.FindLast(e => e.day <= day);
        public ComplaintEvent ComplaintFor(int day) => complaintEvents?.FindLast(e => e.day <= day);
        public RegularBossEvent RegularBoss => regularBoss;
        public BossEvent BossFor(int day) => bosses?.Find(b => b.day == day);

        public IReadOnlyList<RecipeDefinition> Recipes => recipes;
        public RecipeDefinition FindRecipe(string menuId, Temperature temperature) =>
            recipes.Find(r => r.MenuId == menuId && r.Temperature == temperature);
        // 그 DAY에 손님이 음료 1잔에 붙이는 옵션 최대 개수 (ADR-0078)
        public int MaxDrinkOptions(int day) => day >= drinkOptionTwoDay ? 2 : day >= drinkOptionStartDay ? 1 : 0;
        public float DrinkOptionChance => drinkOptionChance;
        public float SecondDrinkOptionChance => secondDrinkOptionChance;
        public float PerfectTolerance => perfectTolerance;
        public float GoodTolerance => goodTolerance;
        public int CeramicCups => ceramicCups;
        public int PlasticCups => plasticCups;
        public int Plates => plates;
        // 장비 단계가 반영된 값 (ADR-0057)
        public float GrindSeconds => Upgrades.Has(Equipment.Espresso, 1) ? Mathf.Min(grindSeconds, upgradedGrindSeconds) : grindSeconds;
        public float TampSeconds => tampSeconds;
        public float ExtractSeconds => Upgrades.Has(Equipment.Espresso, 2) ? Mathf.Min(extractSeconds, upgradedExtractSeconds) : extractSeconds;
        public bool AutoKnock => Upgrades.Has(Equipment.Espresso, 3); // 3단계: 추출이 끝나면 찌꺼기가 저절로 빠져 빈 필터가 됨 (ADR-0073, ADR-0074)
        // 제빙기는 업그레이드 대상에서 뺐다 (ADR-0074). 예전 저장 파일의 제빙기 단계는 무시한다
        public int IceMax => iceMax;
        public float IceSecondsPerCube => iceSecondsPerCube;
        public int IcePerScoop => icePerScoop;
        public float WaterSeconds => Upgrades.Has(Equipment.Water, 3) ? Mathf.Min(waterSeconds, waterSecondsLevel3)
            : Upgrades.Has(Equipment.Water, 2) ? Mathf.Min(waterSeconds, waterSecondsLevel2)
            : Upgrades.Has(Equipment.Water, 1) ? Mathf.Min(waterSeconds, waterSecondsLevel1) : waterSeconds;
        public float WaterAmount => waterAmount;
        public float SyrupPerClick => syrupPerClick;
        public float SmoothiePerClick => smoothiePerClick;
        public float PourPerSecond => pourPerSecond;
        public float PitcherCapacity => pitcherCapacity;
        public float ColdMilkTemperature => coldMilkTemperature;
        public float SteamDegreesPerSecond => steamDegreesPerSecond;
        public float MaxMilkTemperature => maxMilkTemperature;
        public float SteamMinTemperature => steamMinTemperature;
        public float SteamMaxTemperature => steamMaxTemperature;
        public float ShotWeight => shotWeight;
        public float IceScoopWeight => iceScoopWeight;
        public float TeabagWeight => teabagWeight;
        public float BlendSeconds => blendSeconds;
        public Vector2 WhirlSweetSpot => whirlSweetSpot;
        public float SplashOffset => splashOffset;
        public float WhirlBuildPerSecond => whirlBuildPerSecond;
        public int RosettaWiggles => rosettaWiggles;
        public float LatteArtBonus(LatteArt art) => art == LatteArt.Rosetta ? rosettaBonus : art == LatteArt.Heart ? heartBonus : 0f;
        public float SyrupArtPass => syrupArtPass;
        public float StirTurns => stirTurns;
        public int TrayReturnSlots => Upgrades.Has(Equipment.TrayReturn, 2) ? Mathf.Max(trayReturnSlots, trayReturnSlotsLevel2)
            : Upgrades.Has(Equipment.TrayReturn, 1) ? Mathf.Max(trayReturnSlots, trayReturnSlotsLevel1) : trayReturnSlots;
        public int MaxTrayReturnSlots => Mathf.Max(trayReturnSlots, trayReturnSlotsLevel1, trayReturnSlotsLevel2); // 퇴식구 화면이 미리 만들어 두는 칸 수
        public float NapkinChance => napkinChance;
        public bool AutoTrash => Upgrades.Has(Equipment.TrayReturn, 3); // 퇴식구 3단계: 쟁반에 쓰레기가 남지 않음 (ADR-0074)
        public float ScrubDistance => scrubDistance * (Upgrades.Has(Equipment.Dishwasher, 1) ? upgradedScrubFactor : 1f);
        public int DishesPerWash => Upgrades.Has(Equipment.Dishwasher, 2) ? upgradedDishesPerWash : 1;
        // 포스기: 줄 선 손님 인내심 배율, 3단계 키오스크
        public float OrderPatienceMultiplier => 1f + posPatiencePerLevel * Mathf.Min(2, Upgrades.Level(Equipment.Pos));
        public bool Kiosk => Upgrades.Has(Equipment.Pos, 3);
        public float KioskSeconds => kioskSeconds;

        // 그날 일당: 기준 일당에 DAY 비례 배율을 곱해 500원 단위로 반올림 (ADR-0073)
        public int WageOf(StaffDefinition staff, int day)
        {
            if (staff == null) return 0;
            float t = Mathf.Clamp01((day - 1) / (float)(TotalDays - 1));
            float wage = staff.BaseWage * Mathf.Lerp(wageScaleFirstDay, wageScaleLastDay, t);
            return Mathf.RoundToInt(wage / 500f) * 500;
        }

        public IReadOnlyList<EquipmentDefinition> EquipmentList => equipment;
        public EquipmentDefinition FindEquipment(Equipment id) => equipment.Find(e => e.Id == id);
        // 장비 가치 = 지금 단계까지 올리는 데 낸 가격의 합. 엔딩·랭킹 최종 수익에 더한다 (ADR-0075)
        public int EquipmentValue(SaveData save)
        {
            int total = 0;
            foreach (var e in equipment)
                for (int level = 1; level <= save.GetLevel(e.Id); level++) total += e.PriceOf(level);
            return total;
        }
        // 엔딩·랭킹 최종 수익 (SFR-073, ADR-0075)
        public int FinalProfit(SaveData save) => save.money - startingMoney + EquipmentValue(save);
        public IReadOnlyList<StaffDefinition> Staff => staff;
        public StaffDefinition FindStaff(string id) => staff.Find(s => s.Id == id);
        public int MaxStaffPerDay => maxStaffPerDay;
        public float StaffCleanSeconds => staffCleanSeconds;
        public float StaffWashSeconds => staffWashSeconds;
        public float StaffDrinkSeconds => staffDrinkSeconds;
        public float StaffCleanInterval => staffCleanInterval;
        public float StaffServeInterval => staffServeInterval;
        public float DryingSeconds => Upgrades.Has(Equipment.Dishwasher, 3) ? 0f : dryingSeconds; // 식기세척기 3단계: 건조 없이 바로 선반으로 (ADR-0073)
        public float CleaningTimeLimit => cleaningTimeLimit;
        public float CleaningInterval => cleaningInterval;
        public float CleaningIntervalPerDay => cleaningIntervalPerDay;
        public int PointsPerOrder => pointsPerOrder;
        public float PointsPerSatisfaction => pointsPerSatisfaction;
        public int PenaltyLost => penaltyLost;
        public int PenaltyDiscarded => penaltyDiscarded;
        public int PenaltyTrayLeft => penaltyTrayLeft;
        public int PenaltyCleaning => penaltyCleaning;
        public int PenaltyOvertimePer10Min => penaltyOvertimePer10Min;
        public int Ending03Profit => ending03Profit;
        public float Ending03Reputation => ending03Reputation;
        public int Ending04Profit => ending04Profit;
        public float Ending04Reputation => ending04Reputation;
        public string RankingServerUrl => rankingServerUrl.TrimEnd('/');

        // 재료 클릭 1회 투입량 (SFR-046, 053). 티백은 1개
        public float AmountPerClick(IngredientDefinition ingredient) =>
            ingredient.Category == IngredientCategory.Smoothie ? smoothiePerClick :
            ingredient.Category == IngredientCategory.Tea ? 1f : syrupPerClick;

        public int GetRent(int day) => rentByDay[Mathf.Clamp(day - 1, 0, rentByDay.Length - 1)];

        public IngredientDefinition FindIngredient(string id) => ingredients.Find(i => i.Id == id);

        public MenuDefinition FindMenu(string id) => menus.Find(m => m.Id == id);

        // ───────── 에셋을 처음 만들 때의 기본값 (docs/GAME_DATA.md 의 임시 값) ─────────

        // 초반은 1~2명 일행이 드문드문, 후반은 큰 일행이 자주 오고 덜 기다린다 (2026-11-12 사용자 요청, docs/GAME_DATA.md 7장)
        static List<DayDifficulty> DefaultDifficulty() => new List<DayDifficulty>
        {
            new DayDifficulty(45, 75, new[] { 7, 3, 0, 0 }, 30, 360), // DAY 1
            new DayDifficulty(42, 72, new[] { 6, 4, 0, 0 }, 30, 350),
            new DayDifficulty(40, 68, new[] { 5, 4, 1, 0 }, 28, 340),
            new DayDifficulty(38, 64, new[] { 5, 4, 1, 0 }, 28, 330),
            new DayDifficulty(54, 90, new[] { 7, 3, 0, 0 }, 39, 480), // DAY 5. 보스 날(5·10·15)은 손님이 1~2명씩 덜 오고 더 오래 기다린다 (2026-12-17 사용자 요청)
            new DayDifficulty(34, 57, new[] { 4, 4, 2, 0 }, 26, 300),
            new DayDifficulty(32, 54, new[] { 4, 3, 2, 1 }, 25, 290),
            new DayDifficulty(30, 51, new[] { 4, 3, 2, 1 }, 24, 280),
            new DayDifficulty(28, 48, new[] { 3, 3, 2, 1 }, 23, 270),
            new DayDifficulty(40, 68, new[] { 7, 3, 0, 0 }, 33, 390), // DAY 10
            new DayDifficulty(25, 42, new[] { 3, 3, 2, 2 }, 21, 250),
            new DayDifficulty(24, 40, new[] { 3, 3, 2, 2 }, 20, 240),
            new DayDifficulty(22, 37, new[] { 2, 3, 3, 2 }, 19, 230),
            new DayDifficulty(21, 35, new[] { 2, 3, 3, 2 }, 18, 220),
            new DayDifficulty(30, 48, new[] { 7, 3, 0, 0 }, 27, 315), // DAY 15
        };

        // 단체 주문 (SFR-009, docs/GAME_DATA.md 9장). DAY 6 부터: 11:00 요청, 16:00 마감, ICE 6잔 ₩26,000 + 정확히 맞추면 30% 보너스
        static List<GroupOrderEvent> DefaultGroupOrders() => new List<GroupOrderEvent>
        {
            new GroupOrderEvent(6, 11f, 16f, 0.3f, "group_order", new List<GroupOrderEntry>
            {
                new GroupOrderEntry("americano", Temperature.Ice, 3),
                new GroupOrderEntry("cafe_latte", Temperature.Ice, 2),
                new GroupOrderEntry("vanilla_latte", Temperature.Ice, 1),
            }),
            // DAY 11 부터: 10:00 요청, 15:00 마감, ICE 10잔 ₩44,500 + 정확히 맞추면 40% 보너스
            new GroupOrderEvent(11, 10f, 15f, 0.4f, "group_order", new List<GroupOrderEntry>
            {
                new GroupOrderEntry("americano", Temperature.Ice, 4),
                new GroupOrderEntry("cafe_latte", Temperature.Ice, 3),
                new GroupOrderEntry("vanilla_latte", Temperature.Ice, 3),
            }),
        };

        // 단골손님 (SFR-009, docs/GAME_DATA.md 9장): DAY 7 부터 매일 방문 → 3번째 방문(DAY 9)부터 '늘 마시던 걸로'
        // 외형 번호: 0 회사원, 1 학생(인플루언서와 같은 그림이라 쓰지 않음), 2 할머니, 3 안경 쓴 청년
        static List<RegularCustomer> DefaultRegulars() => new List<RegularCustomer>
        {
            new RegularCustomer("kim", "김 과장", 0, "americano", Temperature.Hot, 7),
            new RegularCustomer("sunja", "순자 할머니", 2, "chamomile", Temperature.Hot, 7),
            new RegularCustomer("junho", "준호", 3, "vanilla_latte", Temperature.Ice, 7), // DAY 9 스토리의 아이스 바닐라라떼 단골
        };

        // 점심시간 러시 (SFR-009, docs/GAME_DATA.md 9장): 11:30~13:30 손님이 몰려와 대부분 ICE 아메리카노를 주문
        static List<LunchRushEvent> DefaultLunchRushes() => new List<LunchRushEvent>
        {
            new LunchRushEvent(6, 11.5f, 13.5f, 9f, 14f, new[] { 5, 4, 1, 0 }, "americano", Temperature.Ice, 1f, 0.5f),
            new LunchRushEvent(11, 11.5f, 13.5f, 6f, 10f, new[] { 5, 4, 1, 0 }, "americano", Temperature.Ice, 1f, 0.5f),
        };

        // 진상 손님 (SFR-009, docs/GAME_DATA.md 9장): 11:00~15:00 사이에 혼자 와서 음료를 받은 뒤 불만을 말한다
        static List<ComplaintEvent> DefaultComplaintEvents() => new List<ComplaintEvent>
        {
            new ComplaintEvent(3, new Vector2(11f, 15f), 1, "complaint"),
        };

        // 구간 보스 (SFR-009, ADR-0081, docs/GAME_DATA.md 9장). 외형은 테마 아트 전까지 기존 손님 그림
        static List<BossEvent> DefaultBosses() => new List<BossEvent>
        {
            new BossEvent
            {
                day = 5, displayName = "진상 손님", startHour = 13f,
                orders = 5, patience = 100f, hp = 100, winTip = 20000,
            },
            new BossEvent
            {
                day = 10, displayName = "사장님", startHour = 13f,
                tables = 3, partySize = 3, orders = 1, maxOptions = 1, patience = 260f, hp = 65,
                perfectDamage = 55f, goodDamage = 44f, badDamage = 18f, optionMissDamage = 12f, slowestRate = 0.7f, winTip = 40000,
            },
            new BossEvent
            {
                day = 15, displayName = "사령관", startHour = 12f,
                orders = 7, maxOptions = 2, patience = 150f, hp = 100, breakInterval = 60f, winTip = 60000,
            },
        };

        // 인플루언서 방문 (SFR-009, docs/GAME_DATA.md 9장): 13:00 방문, 15:00 마감, 대표 메뉴 ICE 바닐라라떼 1잔
        static List<InfluencerEvent> DefaultInfluencerEvents() => new List<InfluencerEvent>
        {
            new InfluencerEvent(3, 13f, 15f, "vanilla_latte", Temperature.Ice, "influencer")
            {
                greatReputation = 0.3f, greatVisitorRate = 1.15f,
                goodReputation = 0.1f, goodVisitorRate = 1.05f,
                badReputation = -0.3f, badVisitorRate = 0.9f,
            },
        };

        // DAY 1 ₩25,000 에서 하루마다 ₩5,000 씩 올라 DAY 15 ₩95,000 (ADR-0056 → ADR-0074)
        public static int[] DefaultRent()
        {
            var rent = new int[TotalDays];
            for (int i = 0; i < rent.Length; i++) rent[i] = 25000 + 5000 * i; // 시작 자금 0원이라 초반을 낮춤 (ADR-0074)
            return rent;
        }

        // 장비 5종 × 3단계 (2026-11-26 초안, 2026-12-09 밸런스 패치 ADR-0073, 제빙기 제외·효과 조정 ADR-0074, docs/GAME_DATA.md 10장)
        public static List<EquipmentDefinition> DefaultEquipment() => new List<EquipmentDefinition>
        {
            new EquipmentDefinition(Equipment.Dishwasher, "식기세척기", "설거지가 귀찮다면? 단계가 오를수록 손이 덜 가요.",
                new[] { 15000, 40000, 100000 }, new[] { "문지르기 절반", "한 번에 3개", "건조 없이 바로" }),
            new EquipmentDefinition(Equipment.Espresso, "에스프레소 머신", "샷이 빨라지면 커피 주문이 두렵지 않아요.",
                new[] { 20000, 50000, 120000 }, new[] { "분쇄 4초", "추출 4초", "찌꺼기 자동 제거" }),
            new EquipmentDefinition(Equipment.Pos, "포스기", "주문이 빨라지면 줄 선 손님이 덜 지쳐요.",
                new[] { 15000, 40000, 120000 }, new[] { "줄 인내심 +30%", "줄 인내심 +60%", "키오스크 자동 주문" }),
            new EquipmentDefinition(Equipment.TrayReturn, "퇴식구", "쟁반이 쌓여도 여유 있게.",
                new[] { 8000, 25000, 60000 }, new[] { "쟁반 6칸", "쟁반 8칸", "쓰레기 자동 처리" }),
            new EquipmentDefinition(Equipment.Water, "정수기", "물 받는 시간을 줄여 보세요.",
                new[] { 10000, 30000, 70000 }, new[] { "물 받기 6초", "물 받기 5초", "물 받기 4초" }),
        };

        // 알바생 3명 (2026-11-26 사용자와 정한 초안, 2026-12-09 맡는 일 조정 ADR-0074)
        static List<StaffDefinition> DefaultStaff() => new List<StaffDefinition>
        {
            new StaffDefinition("Minji", "성실한 민지", StaffTask.Tables, "테이블 청소", 15000, 1),
            // 2026-12-16 사용자 결정 (ADR-0077): 도윤은 DAY 6 부터 서빙, 영자 씨는 이름만 혜선으로 바꾸고 DAY 11 부터
            new StaffDefinition("Doyun", "손 빠른 도윤", StaffTask.Serve, "서빙", 22000, 6),
            new StaffDefinition("Youngja", "베테랑 혜선", StaffTask.Drinks, "음료 제작", 30000, 11),
        };

        static List<MenuDefinition> DefaultMenus()
        {
            const MenuCategory coffee = MenuCategory.Coffee;
            const MenuCategory beverage = MenuCategory.Beverage;
            const MenuCategory smoothie = MenuCategory.Smoothie;
            const MenuCategory dessert = MenuCategory.Dessert;
            return new List<MenuDefinition>
            {
                // 커피 (2026-11-17 사용자 요청 순서, ADR-0038)
                new("americano", "아메리카노", coffee, 4000, true, true),
                new("cafe_latte", "카페라떼", coffee, 4500, true, true),
                new("vanilla_latte", "바닐라라떼", coffee, 5000, true, true),
                new("hazelnut_latte", "헤이즐넛라떼", coffee, 5000, true, true),
                new("caramel_macchiato", "카라멜마키아또", coffee, 5500, true, true),
                new("cafe_mocha", "카페모카", coffee, 5500, true, true),
                new("cappuccino", "카푸치노", coffee, 4500, true, false), // ICE 삭제 (2026-12-01 사용자 요청, ADR-0059)
                new("cold_brew", "콜드브루", coffee, 4500, true, true),
                new("cold_brew_latte", "콜드브루라떼", coffee, 5000, true, true),
                // 음료: 온도 고정 (차 HOT, 라떼·에이드 ICE)
                new("strawberry_latte", "딸기라떼", beverage, 5500, false, true),
                new("chocolate_latte", "초콜릿라떼", beverage, 5000, false, true),
                new("matcha_latte", "말차라떼", beverage, 5500, false, true),
                new("grapefruit_ade", "자몽에이드", beverage, 5500, false, true),
                new("blue_lemon_ade", "블루레몬에이드", beverage, 5500, false, true),
                new("yuja_tea", "유자차", beverage, 5000, true, false),
                new("grapefruit_tea", "자몽차", beverage, 5000, true, false),
                new("chamomile", "캐모마일", beverage, 4500, true, false),
                new("earl_grey", "얼그레이", beverage, 4500, true, false),
                new("strawberry_smoothie", "딸기 스무디", smoothie, 6000, false, true),
                new("mango_smoothie", "망고 스무디", smoothie, 6000, false, true),
                new("hallabong_smoothie", "한라봉 스무디", smoothie, 6000, false, true),
                new("melon_smoothie", "멜론 스무디", smoothie, 6000, false, true),
                new("cookie_shake", "쿠키앤크림 쉐이크", smoothie, 6000, false, true),
                new("milk_shake", "밀크쉐이크", smoothie, 6000, false, true),
                // 구간 테마 메뉴 (ADR-0078, 가격 임시). 해금 전에는 포스기·레시피북에 보이지 않음
                new("night_boost_latte", "야근 부스터 라떼", coffee, 6000, false, true, unlockDay: 6, hiddenUntilUnlocked: true),
                new("meeting_cinnamon_mocha", "회의실 시나몬 모카", coffee, 6000, true, false, unlockDay: 6, hiddenUntilUnlocked: true),
                new("potion_ade", "포션 에이드", beverage, 6500, false, true, unlockDay: 11, hiddenUntilUnlocked: true),
                new("gunpowder_tonic", "화약 에스프레소 토닉", coffee, 6500, false, true, unlockDay: 11, hiddenUntilUnlocked: true),
                new("strawberry_cake", "딸기 케이크", dessert, 6500, false, false, "dessert_strawberry_cake"),
                new("croissant", "크루아상", dessert, 4000, false, false, "dessert_croissant"),
                new("cookie", "쿠키", dessert, 3000, false, false, "dessert_cookie"),
                new("sandwich", "샌드위치", dessert, 6000, false, false, "dessert_sandwich"),
                new("bagel", "베이글", dessert, 4000, false, false, "dessert_bagel"),
                new("waffle", "와플", dessert, 5000, false, false, "dessert_waffle"),
                new("honey_bread", "허니브레드", dessert, 6500, false, false, "dessert_honey_bread"),
                new("croque_monsieur", "크로크무슈", dessert, 6500, false, false, "dessert_croque_monsieur"),
            };
        }

        // 메뉴별 레시피 (SFR-051, 정량 임시). HOT = HOT 컵, ICE = ICE 컵 + 얼음 1스쿱
        // 넣는 순서는 2026-12-01 사용자 지정 (ADR-0059). A(..., 단계): 같은 단계끼리는 순서 상관없음
        static List<RecipeDefinition> DefaultRecipes()
        {
            const Temperature hot = Temperature.Hot;
            const Temperature ice = Temperature.Ice;
            static RecipeAmount A(string key, float amount, int step) => new RecipeAmount(key, amount, step);
            static RecipeAmount Shot(int step) => A(RecipeKeys.Shot, 1, step);
            static RecipeAmount Cube(int step) => A(RecipeKeys.Ice, 1, step);
            static RecipeAmount Milk(int step) => A("milk", 200, step);
            static RecipeAmount Steamed(int step, float grams = 200) => A(RecipeKeys.SteamedMilk, grams, step); // HOT 우유 메뉴는 스팀 우유 (ADR-0046)
            static RecipeAmount HotWater(int step) => A(RecipeKeys.HotWater, 200, step);
            static RecipeAmount ColdWater(int step) => A(RecipeKeys.ColdWater, 200, step);
            static RecipeAmount Soda(int step) => A("soda", 200, step);

            var list = new List<RecipeDefinition>
            {
                // 아메리카노: HOT 뜨거운 물 → 샷, ICE 얼음 → 차가운 물 → 샷
                new("americano", hot, HotWater(0), Shot(1)),
                new("americano", ice, Cube(0), ColdWater(1), Shot(2)),
                // 카페라떼: HOT 샷 → 스팀 우유, ICE 얼음 → 우유 → 샷
                new("cafe_latte", hot, Shot(0), Steamed(1)),
                new("cafe_latte", ice, Cube(0), Milk(1), Shot(2)),
            };
            // 시럽 라떼: 시럽 + 샷(순서 상관없음) → HOT 스팀 우유 / ICE 얼음 → 우유. 카라멜마키아또·카페모카는 마지막에 시럽 아트
            foreach (var (id, syrup, grams, art) in new[]
                     {
                         ("vanilla_latte", "syrup_vanilla", 20f, false), ("hazelnut_latte", "syrup_hazelnut", 20f, false),
                         ("caramel_macchiato", "syrup_caramel", 20f, true), ("cafe_mocha", "syrup_chocolate", 30f, true),
                     })
            {
                var hotRecipe = new RecipeDefinition(id, hot, A(syrup, grams, 0), Shot(0), Steamed(1));
                var iceRecipe = new RecipeDefinition(id, ice, A(syrup, grams, 0), Shot(0), Cube(1), Milk(2));
                if (art)
                {
                    hotRecipe.WithSyrupArt(syrup);
                    iceRecipe.WithSyrupArt(syrup);
                }
                list.Add(hotRecipe);
                list.Add(iceRecipe);
            }
            // 카푸치노 (HOT 만, 2026-12-01 사용자 요청으로 ICE 삭제): 샷 + 시나몬(순서 상관없음) → 스팀 우유 → 시나몬 토핑. 스팀 우유는 라떼와 같다 (ADR-0064)
            // 시나몬은 숟가락 1번(10g)씩 두 번 = 20g
            list.Add(new RecipeDefinition("cappuccino", hot, Shot(0), A("cinnamon", 20, 0), Steamed(1, 150)).WithTopping("cinnamon"));
            // 콜드브루: HOT 뜨거운 물 → 원액, ICE 얼음 → 차가운 물 → 원액. 물은 정수기가 한 번에 받는 양(200g)과 같아야 한다
            list.Add(new("cold_brew", hot, HotWater(0), A("cold_brew", 100, 1)));
            list.Add(new("cold_brew", ice, Cube(0), ColdWater(1), A("cold_brew", 100, 2)));
            // 콜드브루라떼: HOT 원액 → 스팀 우유, ICE 얼음 → 우유 → 원액
            list.Add(new("cold_brew_latte", hot, A("cold_brew", 100, 0), Steamed(1, 150)));
            list.Add(new("cold_brew_latte", ice, Cube(0), A("milk", 150, 1), A("cold_brew", 100, 2)));
            // 음료
            list.Add(new("strawberry_latte", ice, Cube(0), Milk(1), A("cheong_strawberry", 40, 2)));
            list.Add(new("chocolate_latte", ice, A("syrup_chocolate", 30, 0), Milk(1), Cube(2)));
            list.Add(new("matcha_latte", ice, A("matcha", 20, 0), Milk(1), Cube(2)));
            list.Add(new("grapefruit_ade", ice, A("cheong_grapefruit", 40, 0), Cube(1), Soda(2)));
            list.Add(new("blue_lemon_ade", ice, A("cheong_lemon", 30, 0), A("syrup_blue", 20, 0), Cube(1), Soda(2))); // 2026-11-18 사용자 요청으로 레몬청
            // 차: 뜨거운 물 → 청·티백 → 젓기
            list.Add(new RecipeDefinition("yuja_tea", hot, HotWater(0), A("cheong_yuja", 40, 1)).WithStir());
            list.Add(new RecipeDefinition("grapefruit_tea", hot, HotWater(0), A("cheong_grapefruit", 40, 1)).WithStir());
            foreach (var (id, bag) in new[] { ("chamomile", "tea_chamomile"), ("earl_grey", "tea_earlgrey") })
                list.Add(new RecipeDefinition(id, hot, HotWater(0), A(bag, 1, 1)).WithStir());
            // 스무디·쉐이크 (믹서기에서 섞으므로 순서 없음): 원액 + 우유 + 얼음 1스쿱
            foreach (var (id, fruit) in new[]
                     {
                         ("strawberry_smoothie", "smoothie_strawberry"), ("mango_smoothie", "smoothie_mango"),
                         ("hallabong_smoothie", "smoothie_hallabong"), ("melon_smoothie", "smoothie_melon"),
                     })
                list.Add(new RecipeDefinition(id, ice, A(fruit, 150, 0), A("milk", 100, 0), Cube(0)));
            list.Add(new("cookie_shake", ice, A("smoothie_cookie", 150, 0), A("milk", 150, 0), Cube(0)));
            list.Add(new("milk_shake", ice, A("vanilla_ice_cream", 150, 0), A("milk", 150, 0), Cube(0)));
            // 구간 테마 메뉴 (ADR-0078)
            // 야근 부스터 라떼: 연유 + 샷 2 → 얼음 → 우유
            list.Add(new("night_boost_latte", ice, A("condensed_milk", 30, 0), A(RecipeKeys.Shot, 2, 0), Cube(1), A("milk", 150, 2)));
            // 회의실 시나몬 모카: 초코시럽 + 샷 → 스팀 우유 → 시나몬 토핑 (숟가락 1번)
            list.Add(new RecipeDefinition("meeting_cinnamon_mocha", hot, A("syrup_chocolate", 30, 0), Shot(0), Steamed(1), A("cinnamon", 10, 1))
                .WithTopping("cinnamon"));
            // 포션 에이드: 블루시럽 + 자몽청 → 얼음 → 탄산수
            list.Add(new("potion_ade", ice, A("syrup_blue", 20, 0), A("cheong_grapefruit", 30, 0), Cube(1), Soda(2)));
            // 화약 에스프레소 토닉: 레몬청 → 얼음 → 탄산수 → 샷 (위에 띄움)
            list.Add(new("gunpowder_tonic", ice, A("cheong_lemon", 20, 0), Cube(1), A("soda", 150, 2), Shot(3)));
            return list;
        }

        // 기존 에셋의 레시피 정량이 예전 기본값이면 새 기본값으로 (GameBalanceAssetBuilder). 따로 고친 값은 그대로
        public void MigrateRecipeAmount(string menuId, Temperature temperature, string key, float from, float to)
        {
            int index = recipes.FindIndex(r => r.MenuId == menuId && r.Temperature == temperature);
            if (index < 0) return;
            var amounts = recipes[index].Amounts;
            for (int i = 0; i < amounts.Count; i++)
                if (amounts[i].Key == key && Mathf.Approximately(amounts[i].Amount, from))
                    recipes[index] = recipes[index].WithAmount(key, to);
        }

        static List<IngredientDefinition> DefaultIngredients()
        {
            const IngredientCategory coffee = IngredientCategory.Coffee;
            const IngredientCategory liquid = IngredientCategory.MilkLiquid;
            const IngredientCategory syrup = IngredientCategory.SyrupCheong;
            const IngredientCategory tea = IngredientCategory.Tea;
            const IngredientCategory smoothie = IngredientCategory.Smoothie;
            const IngredientCategory dessert = IngredientCategory.Dessert;
            return new List<IngredientDefinition>
            {
                new("bean", "원두", coffee, "봉", 20, "회", 12000),
                new("cold_brew", "콜드브루 원액", coffee, "병", 1000, "g", 12000),
                new("matcha", "말차 파우더", coffee, "봉", 500, "g", 15000),
                new("cinnamon", "시나몬 파우더", coffee, "통", 200, "g", 6000),
                new("milk", "우유", liquid, "팩", 1000, "g", 2500),
                new("soda", "탄산수", liquid, "병", 1000, "g", 1500),
                new("condensed_milk", "연유", liquid, "통", 500, "g", 4000),
                new("syrup_vanilla", "바닐라 시럽", syrup, "병", 1000, "g", 8000),
                new("syrup_caramel", "카라멜 시럽", syrup, "병", 1000, "g", 8000),
                new("syrup_hazelnut", "헤이즐넛 시럽", syrup, "병", 1000, "g", 8000),
                new("syrup_chocolate", "초코 시럽", syrup, "병", 1000, "g", 8000),
                new("syrup_blue", "블루 시럽", syrup, "병", 1000, "g", 8000),
                new("cheong_strawberry", "딸기청", syrup, "병", 1000, "g", 10000),
                new("cheong_grapefruit", "자몽청", syrup, "병", 1000, "g", 10000),
                new("cheong_yuja", "유자청", syrup, "병", 1000, "g", 10000),
                new("cheong_lemon", "레몬청", syrup, "병", 1000, "g", 10000), // 블루레몬에이드 (2026-11-18 사용자 요청, 일반 시럽 대신)
                new("tea_chamomile", "캐모마일 티백", tea, "박스", 10, "개", 5000),
                new("tea_earlgrey", "얼그레이 티백", tea, "박스", 10, "개", 5000),
                new("smoothie_strawberry", "딸기 스무디", smoothie, "팩", 1000, "g", 9000),
                new("smoothie_mango", "망고 스무디", smoothie, "팩", 1000, "g", 9000),
                new("smoothie_hallabong", "한라봉 스무디", smoothie, "팩", 1000, "g", 9000),
                new("smoothie_melon", "멜론 스무디", smoothie, "팩", 1000, "g", 9000),
                new("smoothie_cookie", "쿠키앤크림", smoothie, "팩", 1000, "g", 9000),
                new("vanilla_ice_cream", "바닐라 아이스크림", smoothie, "통", 1000, "g", 10000),
                new("dessert_strawberry_cake", "딸기 케이크", dessert, "개", 1, "개", 2500),
                new("dessert_croissant", "크루아상", dessert, "개", 1, "개", 1500),
                new("dessert_cookie", "쿠키", dessert, "개", 1, "개", 800),
                new("dessert_sandwich", "샌드위치", dessert, "개", 1, "개", 3000),
                new("dessert_bagel", "베이글", dessert, "개", 1, "개", 1800),
                new("dessert_waffle", "와플", dessert, "개", 1, "개", 2200),
                new("dessert_honey_bread", "허니브레드", dessert, "개", 1, "개", 2800),
                new("dessert_croque_monsieur", "크로크무슈", dessert, "개", 1, "개", 3200),
            };
        }
    }
}
