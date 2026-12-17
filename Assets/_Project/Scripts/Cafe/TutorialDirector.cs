using System;
using System.Collections.Generic;
using System.Linq;
using CafeTime.Core;
using CafeTime.UI;
using TMPro;
using UnityEngine;
using UnityEngine.InputSystem;
using UnityEngine.UI;

namespace CafeTime.Cafe
{
    // 연습 튜토리얼 진행 (SFR-005, ADR-0067). 영업 씬 HudCanvas 의 안내 패널에 붙어 있고, 튜토리얼이 아니면 꺼진다.
    // 단계마다 안내 글과 맵의 목표 기기 위 화살표를 보여 주고, 플레이어가 실제로 해내면(게임 상태로 판정) 다음 단계로 넘어간다.
    // 흐름: 손님 1 ICE 아메리카노 (주문 → 샷 → 컵 → 얼음 → 물 → 완성 → 픽업대 → 테이블 서빙) → 손님 2 베이커리 계산 → 퇴식구 → 설거지 → 테이블 청소
    public class TutorialDirector : MonoBehaviour
    {
        [SerializeField] RectTransform panel;
        [SerializeField] TMP_Text progressText;   // "3 / 16"
        [SerializeField] TMP_Text bodyText;
        [SerializeField] Button nextButton;        // 읽기만 하는 단계
        [SerializeField] Button finishButton;      // 마지막 단계
        [SerializeField] Button quitButton;        // 언제든 그만하기
        [SerializeField] GameObject checkMark;     // 단계를 해냈을 때 잠깐
        [SerializeField] RectTransform pointer;    // 목표 기기 위 화살표
        [SerializeField] Key toggleKey = Key.H;    // 안내 접기/펴기
        [SerializeField] float doneDelay = 0.9f;   // 체크 표시 후 다음 단계까지 (실제 초)
        [SerializeField] float pointerHeight = 0.4f; // 목표 오브젝트 위쪽 끝에서 화살표까지 (맵 칸)
        [SerializeField] float pointerBob = 12f;   // 화살표 위아래 흔들림 (px)
        [SerializeField] float cleaningTimeLimit = 9999f; // 튜토리얼 청소 요청은 사실상 제한 없음

        class Step
        {
            public string Text;
            public Func<Vector3?> Target;  // 화살표를 띄울 맵 위치. null 이면 화살표 없음
            public Func<bool> Done;        // null 이면 '다음' 버튼으로 넘김
            public Action Enter;
        }

        readonly List<Step> steps = new List<Step>();
        int index = -1;
        float advanceAt = -1f;
        RectTransform canvasRect;
        PickupScreen pickup;
        CustomerParty drinkCustomer;
        CustomerParty bakeryCustomer;
        CafeTable cleaningTable;
        GameBalance balance;
        MenuDefinition drinkMenu;
        MenuDefinition bakeryMenu;

        void Awake()
        {
            if (!TutorialSession.Active)
            {
                gameObject.SetActive(false);
                return;
            }
            canvasRect = (RectTransform)GetComponentInParent<Canvas>().transform;
            nextButton.onClick.AddListener(Advance);
            finishButton.onClick.AddListener(Quit);
            quitButton.onClick.AddListener(Quit);
        }

        void Start()
        {
            balance = GameBalance.Instance;
            pickup = FindAnyObjectByType<PickupScreen>(FindObjectsInactive.Include);
            drinkMenu = balance.FindMenu("americano") ?? balance.Menus.First(m => !m.IsDessert);
            bakeryMenu = balance.FindMenu("croissant") ?? balance.Menus.First(m => m.IsDessert);
            BuildSteps();
            Advance();
        }

        void BuildSteps()
        {
            string drinkName = $"ICE {drinkMenu.DisplayName}";
            steps.Add(new Step
            {
                Text = "카페타임 연습 튜토리얼에 오신 걸 환영해요!\n" +
                       "연습 중에는 시간이 흐르지 않고 손님도 떠나지 않으니 천천히 따라 해 보세요.\n\n" +
                       "<b>WASD</b> 또는 <b>방향키</b>로 움직이고, 기기 가까이에서 <b>E</b>를 누르면 기기 화면이 열려요. " +
                       "기기 화면은 X 버튼이나 <b>ESC</b>로 닫아요.",
            });
            steps.Add(new Step
            {
                Text = "첫 손님이 들어왔어요. 손님이 포스기 앞에 서면 포스기로 가서 <b>E</b>를 누르세요.\n\n" +
                       $"손님이 말하는 메뉴를 보고 <b>커피</b> 탭에서 <b>ICE</b>를 고른 뒤 <b>{drinkMenu.DisplayName}</b>를 눌러 담고, 결제 버튼(또는 Enter)을 누르세요.",
                Enter = () => drinkCustomer = Spawn(new OrderLine(drinkMenu, Temperature.Ice, 1)),
                Target = () => Station("포스기"),
                Done = () => drinkCustomer != null && drinkCustomer.Order != null,
            });
            steps.Add(new Step
            {
                Text = "주문이 들어왔어요! 화면 오른쪽 위 <b>주문 내역</b> 버튼으로 기다리는 주문을, " +
                       "<b>레시피</b> 버튼으로 메뉴별 재료와 넣는 순서를 언제든 볼 수 있어요.\n\n" +
                       $"{drinkName}는 <b>얼음 1스쿱 > 차가운 물 200g > 샷 1</b> 순서로 넣어요. 순서가 틀려도 완성은 되지만 등급이 내려가요.",
            });
            steps.Add(new Step
            {
                Text = "먼저 에스프레소 샷을 내려요. 에스프레소 머신에서\n" +
                       "1. 포터필터를 <b>그라인더</b>에 끌어 놓고 분쇄 버튼\n" +
                       "2. <b>탬핑</b> 자리로 옮겨 탬퍼를 아래로 끌어 누르고 있기\n" +
                       "3. <b>그룹헤드</b>에 끼우고 추출 버튼\n" +
                       "4. 샷이 담긴 샷 컵을 눌러 손 칸으로 가져오기",
                Target = () => Station("에스프레소 머신"),
                Done = () => HandHolds<ShotGlass>(g => g.HasShot) || AnyCup(c => c.Contents.Get(RecipeKeys.Shot) > 0),
            });
            steps.Add(new Step
            {
                Text = "샷이 준비됐어요. 화면 아래 손 칸에는 물건을 4개까지 들 수 있어요.\n\n" +
                       "이제 <b>커피잔 선반</b>에서 쌓여 있는 <b>ICE 컵</b>을 눌러 빈 컵을 손에 드세요. HOT 메뉴는 HOT 컵을 써요.",
                Target = () => Station("커피잔 선반"),
                Done = () => AnyCup(c => c.Type == CupType.Plastic),
            });
            steps.Add(new Step
            {
                Text = "<b>제빙기</b>에서 스쿱을 얼음통으로 끌어 얼음을 담으세요. 빈 손 칸이 있으면 스쿱이 바로 손으로 들어와요.",
                Target = () => Station("제빙기"),
                Done = () => HandHolds<IceScoop>(s => s.HasIce) || AnyCup(c => c.Contents.Get(RecipeKeys.Ice) > 0),
            });
            steps.Add(new Step
            {
                Text = "<b>음료 제조실</b>에서 손 칸의 ICE 컵을 가운데 <b>저울</b> 위로 끌어 올리고, 얼음 스쿱을 컵으로 끌어 부으세요.\n\n" +
                       "빈 스쿱은 저절로 제빙기로 돌아가요.",
                Target = () => Station("음료 제조실"),
                Done = () => AnyCup(c => c.Contents.Get(RecipeKeys.Ice) > 0),
            });
            steps.Add(new Step
            {
                Text = "다음은 물이에요. 저울 위 컵을 눌러 손에 든 뒤 <b>정수기</b>로 가세요.\n\n" +
                       "컵을 <b>차가운 물</b> 구역에 끌어 놓고 물 받기 버튼을 누르세요. 다 받으면 큰 컵 그림을 눌러 다시 손에 드세요.",
                Target = () => Station("정수기"),
                Done = () => HandHolds<Cup>(c => c.Contents.Get(RecipeKeys.ColdWater) > 0),
            });
            steps.Add(new Step
            {
                Text = "마지막으로 <b>음료 제조실</b> 저울에 컵을 다시 올리고, 손 칸의 샷 컵을 컵으로 끌어 부으세요.\n\n" +
                       "그다음 <b>완성</b> 버튼을 누르면 등급 도장이 찍히고 완성된 음료가 손에 들려요.",
                Target = () => Station("음료 제조실"),
                Done = () => AnyCup(c => c.IsFinished),
            });
            steps.Add(new Step
            {
                Text = "음료 완성! 이제 <b>픽업대</b>에서 <b>E</b>를 누르고, 손 칸의 완성 음료를 주문 번호가 적힌 <b>트레이</b>로 끌어 놓으세요.",
                Target = () => Station("픽업대"),
                Done = () => DrinkOrder != null && pickup != null && pickup.PlacedCount(DrinkOrder) > 0,
            });
            steps.Add(new Step
            {
                Text = "트레이 아래 <b>쟁반 들기</b>를 눌러 쟁반째 손에 드세요. 손 칸에 주문 번호가 보여요.\n\n" +
                       "테이블 위 <b>번호표</b>가 같은 번호인 손님에게 가서 <b>E</b>를 누르면 전달돼요.",
                Target = () => drinkCustomer != null ? Pos(drinkCustomer.Table) : null,
                Done = () => drinkCustomer != null && drinkCustomer.Current >= CustomerParty.State.Drinking,
            });
            steps.Add(new Step
            {
                Text = "두 번째 손님은 아래쪽 <b>빵 진열대</b>에서 빵을 직접 골라 와요.\n\n" +
                       "손님이 포스기 앞에 서면 <b>E</b>를 누르고, 손님이 말하는 빵 이름과 개수를 <b>베이커리</b> 탭에서 입력해 결제하세요. " +
                       "베이커리는 만들거나 픽업대에 올릴 필요가 없어요.",
                Enter = () => bakeryCustomer = Spawn(new OrderLine(bakeryMenu, Temperature.None, 1)),
                Target = () => Station("포스기"),
                Done = () => bakeryCustomer != null && bakeryCustomer.Current > CustomerParty.State.Queued,
            });
            steps.Add(new Step
            {
                Text = "손님은 다 마시면 쟁반을 <b>퇴식구</b>에 두고 떠나요. 첫 손님이 떠날 때까지 조금 기다려 주세요.\n\n" +
                       "퇴식구에서 <b>E</b>를 누르고 빨대 같은 쓰레기는 쓰레기통으로 끌어 버리고, 컵은 눌러 손 칸으로 가져오세요.",
                Target = () => Station("퇴식구"),
                Done = () => HandHolds<DirtyDish>(_ => true) || DishStarted,
            });
            steps.Add(new Step
            {
                Text = "<b>설거지실</b>에서 손 칸의 컵을 <b>설거지 대기</b> 바구니로 끌어 넣고, 싱크대의 컵을 <b>수세미로 좌우로 문질러</b> 얼룩을 지우세요.\n\n" +
                       "다 닦은 컵은 건조대에서 마른 뒤 커피잔 선반으로 돌아가요. 컵이 모자라지 않게 틈틈이 설거지하세요.",
                Target = () => Station("설거지실"),
                Done = () => DishStation.Instance != null && DishStation.Instance.Rack.Count > 0,
            });
            steps.Add(new Step
            {
                Text = "테이블에 <b>청소 요청</b> 표시가 떴어요. <b>행주 걸이</b>에서 <b>E</b>로 행주를 든 뒤, 표시가 뜬 테이블 가까이에서 <b>E</b>를 눌러 닦으세요.\n\n" +
                       "실제 영업에서는 제한 시간 안에 닦지 않으면 감점이에요.",
                Enter = RequestCleaning,
                Target = () => HandHolds<Towel>(_ => true) ? Pos(cleaningTable) : Station("행주 걸이"),
                Done = () => cleaningTable == null || !cleaningTable.CleaningRequested,
            });
            steps.Add(new Step
            {
                Text = "잘하셨어요! 실제 영업에서는\n" +
                       "- 시간이 흘러 <b>20:00</b>에 입장이 마감되고, 남은 손님을 모두 보내면 하루가 끝나요.\n" +
                       "- 손님 머리 위 게이지가 다 줄면 손님이 떠나요 (환불, 감점).\n" +
                       "- 하루가 끝나면 점수와 정산을 보고 매일 오르는 임대료를 내요. 둘째 날부터는 영업 준비에서 장비 업그레이드와 알바생 고용을 할 수 있어요.",
            });
        }

        void Update()
        {
            if (Keyboard.current != null && Keyboard.current[toggleKey].wasPressedThisFrame)
                panel.gameObject.SetActive(!panel.gameObject.activeSelf);

            if (index < 0 || index >= steps.Count) return;
            var step = steps[index];
            if (advanceAt >= 0f)
            {
                if (Time.unscaledTime >= advanceAt) Advance();
            }
            else if (step.Done != null && step.Done())
            {
                checkMark.SetActive(true);
                advanceAt = Time.unscaledTime + doneDelay;
            }
            UpdatePointer(step);
        }

        void Advance()
        {
            advanceAt = -1f;
            if (index + 1 >= steps.Count) return;
            index++;
            var step = steps[index];
            step.Enter?.Invoke();
            bool last = index == steps.Count - 1;
            progressText.text = $"{index + 1} / {steps.Count}";
            bodyText.text = step.Text;
            checkMark.SetActive(false);
            nextButton.gameObject.SetActive(step.Done == null && !last);
            finishButton.gameObject.SetActive(last);
            panel.gameObject.SetActive(true); // 새 단계는 접혀 있어도 펼쳐 보여 준다
        }

        // 기기 화면이 열려 있으면 화살표를 숨긴다 (맵이 가려져 있음)
        void UpdatePointer(Step step)
        {
            var world = Popup.AnyOpen || step.Target == null ? null : step.Target();
            var cam = Camera.main;
            if (world == null || cam == null)
            {
                pointer.gameObject.SetActive(false);
                return;
            }
            var screen = cam.WorldToScreenPoint(world.Value);
            Vector2 local = default;
            bool visible = screen.z > 0 && RectTransformUtility.ScreenPointToLocalPointInRectangle(canvasRect, screen, null, out local);
            pointer.gameObject.SetActive(visible);
            if (!visible) return;
            pointer.position = canvasRect.TransformPoint(local + Vector2.up * (Mathf.Sin(Time.unscaledTime * 5f) * pointerBob));
        }

        static void Quit()
        {
            TutorialSession.End();
            Time.timeScale = 1f;
            SceneLoader.Load(SceneNames.Title);
        }

        // ───────── 손님·테이블 ─────────

        CustomerParty Spawn(OrderLine line)
        {
            var party = CustomerManager.Instance.SpawnTutorial(new List<OrderLine> { line });
            if (party == null) Debug.LogWarning("연습 튜토리얼 손님이 앉을 자리가 없습니다.");
            return party;
        }

        Order DrinkOrder => drinkCustomer != null ? drinkCustomer.Order : null;

        // 손님이 없는 테이블 하나에 청소 요청
        void RequestCleaning()
        {
            cleaningTable = FindObjectsByType<CafeTable>(FindObjectsSortMode.None).FirstOrDefault(t => t.IsFree);
            if (cleaningTable == null) Debug.LogWarning("청소를 요청할 빈 테이블이 없습니다.");
            else cleaningTable.RequestCleaning(cleaningTimeLimit);
        }

        // ───────── 상태 판정 ─────────

        static bool HandHolds<T>(Func<T, bool> match) where T : HeldItem
        {
            var hands = HandInventory.Instance;
            return hands != null && hands.Find(h => h is T item && match(item)) >= 0;
        }

        // 손 칸·저울·정수기·픽업대 트레이에 있는 커피잔 중 조건에 맞는 것이 있는지
        bool AnyCup(Func<Cup, bool> match)
        {
            var cups = new List<Cup>();
            var hands = HandInventory.Instance;
            if (hands != null)
                for (int i = 0; i < HandInventory.SlotCount; i++)
                    if (hands[i] is Cup cup) cups.Add(cup);
            if (DrinkStation.Instance != null && DrinkStation.Instance.OnScale != null) cups.Add(DrinkStation.Instance.OnScale);
            if (WaterDispenser.Instance != null) cups.AddRange(WaterDispenser.Instance.Cups.Where(c => c != null));
            if (pickup != null && DrinkOrder != null) cups.AddRange(pickup.Placed(DrinkOrder).OfType<Cup>());
            return cups.Any(match);
        }

        static bool DishStarted
        {
            get
            {
                var dishes = DishStation.Instance;
                return dishes != null && (dishes.Waiting.Count > 0 || dishes.InSink != null || dishes.Rack.Count > 0);
            }
        }

        // ───────── 화살표 위치 ─────────

        static Vector3? Station(string name)
        {
            var station = Interactable.All.FirstOrDefault(i => i.name == name);
            if (station == null) return null;
            return station.PromptPosition + Vector3.up * 0.5f;
        }

        Vector3? Pos(Component target)
        {
            if (target == null) return null;
            var bounds = target.GetComponentsInChildren<Renderer>().Select(r => r.bounds).DefaultIfEmpty(new Bounds(target.transform.position, Vector3.zero))
                .Aggregate((a, b) => { a.Encapsulate(b); return a; });
            return new Vector3(bounds.center.x, bounds.max.y + pointerHeight, 0f);
        }
    }
}
