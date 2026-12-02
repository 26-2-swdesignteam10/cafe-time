using CafeTime.Core;
using CafeTime.UI;
using TMPro;
using UnityEngine;
using UnityEngine.EventSystems;
using UnityEngine.UI;

namespace CafeTime.Cafe
{
    // 우유 스티밍 창 (ADR-0046, ADR-0062, ADR-0063, ADR-0064): 음료 제조실에서 연다.
    //  1) 우유팩을 끌어 피처에 조금이라도 겹치면 피처 입구 위에서 기울어져 붓는다
    //  2) 스팀을 켜고, 비스듬히 내려다본 피처를 끈다 (어디든 끌 수 있음). 노즐 아래에서 가로 = 노즐이 표면 가운데에서 비켜나는 정도,
    //     위로 = 피처를 들어 노즐을 깊이 담금. 노즐 근처에서 놓으면 그 자리, 멀리서 놓으면 노즐 아래 쉬는 자리로 돌아간다.
    //     표면 위로 보이는 노즐이 짧아지는 것으로 깊이를 본다. 노즐이 잠겨 있는 동안 데워진다 (판정은 온도만, ADR-0064).
    //     노즐을 가운데에서 살짝 비키면 우유 표면 전체가 돈다. 가장자리면 튄다 (연출)
    //  3) 피처를 잔 위로 끌고 있는 동안 기울여 붓는다. 첫 스팀 우유를 샷 위에 부으려 하면 라떼아트 창이 열린다 (ADR-0060)
    // 피처 상태는 DrinkStation.Pitcher 에 있어 창을 닫아도 유지된다. 좌표는 Art/UI/SteamRoom/Generation.md "V3 버전" 배치표
    // 창 좌표 = 창 왼쪽 위 원점, 아래가 +y (배치표와 같음)
    public class SteamScreen : Popup
    {
        [Header("스팀 켜고 끄기 · 비우기")]
        [SerializeField] Button steamButton;
        [SerializeField] Sprite steamOffSprite;    // "스팀 켜기"
        [SerializeField] Sprite steamOnSprite;     // "스팀 끄기"
        [SerializeField] Button emptyButton;

        [Header("피처 (끌기)")]
        [SerializeField] RectTransform pitcherGroup;   // 피처 뒤쪽 + 우유 표면. 피벗 = 쉬는 자리 기준점
        [SerializeField] CanvasGroup pitcherGroupAlpha; // 붓는 동안 숨김 (끌기는 계속 받음)
        [SerializeField] PointerDragRelay pitcherGrab;
        [SerializeField] RectTransform pitcherFront;   // 앞벽·앞 테두리. 완드보다 앞이라 따로 두고 묶음을 따라 움직인다
        [Tooltip("노즐 근처에서 놓을 때 남는 좌우 비켜남 최대 = 지금 표면 가로 반지름 × 이 값 (1 = 노즐이 표면 가장자리)")]
        [SerializeField] float maxOffsetFraction = 0.95f;
        [Tooltip("노즐이 입구 안에 있을 때 피처를 위로 들 수 있는 최대 높이 (px)")]
        [SerializeField] float maxRaise = 110f;
        [Tooltip("이만큼(px) 안에서 놓으면 노즐 근처로 보고 그 자리를 유지한다")]
        [SerializeField] float keepSlack = 40f;

        [Header("우유 표면 (피처 묶음 기준점에서의 위치, 위가 +y)")]
        [SerializeField] RectTransform surface;        // 세로로 눌린 정사각 (타원). 우유 양에 따라 위치·크기
        [SerializeField] RectTransform surfaceSpin;    // 통째로 도는 표면 그림들
        [SerializeField] Image whirlShade;             // 가운데 팸·가장자리 부풂 (알파 = 소용돌이)
        // 비스듬한 시점이라 실제 바닥에 두면 앞벽에 가려 안 보인다. 우유가 조금만 있어도 입구 근처에 보이도록 범위를 좁혔다
        [SerializeField] Vector2 surfaceBottom = new Vector2(105, -114.5f); // 우유가 거의 없을 때 표면 중심
        [SerializeField] Vector2 surfaceTop = new Vector2(105, -59.5f);     // 입구까지 찼을 때
        [Tooltip("표면 가로 반지름: 바닥, 입구")]
        [SerializeField] Vector2 surfaceRadius = new Vector2(82.9f, 91);
        [Tooltip("표면 세로/가로 비율 (비스듬히 내려다본 각도)")]
        [SerializeField] float surfaceSquash = 0.54f;
        [Tooltip("소용돌이가 가득일 때 초당 회전 각도")]
        [SerializeField] float swirlDegreesPerSecond = 300f;

        [Header("완드 (고정). 표면 아래 부분은 마스크로 숨긴다")]
        [SerializeField] RectTransform wandMask;       // 피벗 왼쪽 위, 높이 = 표면 y 까지 (RectMask2D)
        [SerializeField] Image wandImage;
        [SerializeField] Sprite wandOff;
        [SerializeField] Sprite wandOn;
        [SerializeField] Vector2 tip = new Vector2(500, 314); // 노즐 끝 창 좌표
        [Tooltip("노즐이 표면에서 이 깊이(피처 안쪽 높이 비율) 안이면 '치익' 공기 주입 연출")]
        [SerializeField] float stretchDepth = 0.25f;

        [Header("노즐 효과")]
        [SerializeField] RectTransform entryFx;    // 표면에 들어간 자리 파문 (깊이 담금)
        [SerializeField] RectTransform stretchFx;  // 공기 주입
        [SerializeField] RectTransform splashFx;   // 가장자리에서 튐
        [SerializeField] GameObject steamFx;       // 노즐이 우유 밖일 때 김 (노즐 끝 고정)

        [Header("우유팩 (끌어 붓기)")]
        [SerializeField] RectTransform carton;     // 세워 둔 우유팩 (끌기)
        [SerializeField] PointerDragRelay cartonGrab;
        [SerializeField] RectTransform cartonPour; // 피처 위에서 기울인 우유팩 (피벗 = 주둥이)
        [Tooltip("붓는 동안 주둥이 자리 = 피처 묶음 위치 + 이 값 (피처를 따라감)")]
        [SerializeField] Vector2 pourSpout = new Vector2(68.8f, -21.7f);
        [SerializeField] RectTransform milkStream; // 주둥이 → 표면 (피벗 위 가운데)

        [Header("잔에 붓기")]
        [SerializeField] RectTransform pitcherPour; // 잔 위로 들어 붓는 피처
        [SerializeField] RectTransform pitcherStream; // 피처 → 잔 (위끝 고정, 잔 종류별 길이)
        [Tooltip("피처→잔 줄기 길이: 도자기 잔, 플라스틱 컵")]
        [SerializeField] float[] pitcherStreamHeights = { 120, 80 };
        [SerializeField] RectTransform cupArea;    // 피처를 이 위로 끌면 붓는다

        [Header("라떼아트 창 (ADR-0060)")]
        [SerializeField] LatteArtScreen latteArtScreen;

        [Header("게이지")]
        [SerializeField] Image thermoFill;
        [SerializeField] RectTransform thermoBand; // 적정 온도 구간 (가로 온도계 안쪽 기준 앵커 x)

        [Header("글자")]
        [SerializeField] TMP_Text pitcherText;
        [SerializeField] TMP_Text temperatureText;
        [SerializeField] TMP_Text weightText;
        [SerializeField] TMP_Text statusText;      // 지금 노즐 상태 (공기 주입 / 데우는 중 ...)
        [SerializeField] Color rightTemperatureColor = new Color32(0x3E, 0x8E, 0x41, 0xFF);
        [SerializeField] Color wrongTemperatureColor = new Color32(0xB0, 0x3A, 0x2E, 0xFF);

        [Header("잔")]
        [SerializeField] Image cupImage;
        [Tooltip("큰 컵 그림: HOT 빈 잔·물·만드는 중, ICE 빈 잔·물·만드는 중")]
        [SerializeField] Sprite[] cupSprites = new Sprite[6];
        [SerializeField] CupContentsView cupContents;

        static DrinkStation Station => DrinkStation.Instance;

        Image cartonImage;         // 붓는 동안 그림만 숨긴다 (오브젝트를 끄면 끌기가 끊김)
        Vector2 restPosition;      // 피처 묶음 쉬는 자리 (anchoredPosition)
        Vector2 cartonRest;
        Vector2 grabOffset, cartonGrabOffset;
        float wandMaskTop;         // 마스크 위끝 창 y
        bool dragging, cartonDragging;
        bool steamOn;
        bool pouringMilk;          // 우유팩 → 피처
        bool pouring;              // 피처 → 잔
        bool steamingDeep, stretching, splashing;
        float whirl;               // 소용돌이 세기 0~1

        protected override void Awake()
        {
            base.Awake();
            restPosition = pitcherGroup.anchoredPosition;
            cartonRest = carton.anchoredPosition;
            cartonImage = carton.GetComponent<Image>();
            wandMaskTop = -wandMask.anchoredPosition.y;
            steamButton.onClick.AddListener(() => SetSteam(!steamOn));
            emptyButton.onClick.AddListener(Station.EmptyPitcher);
            pitcherGrab.Began += BeginPitcher;
            pitcherGrab.Dragging += DragPitcher;
            pitcherGrab.Ended += _ => EndPitcher();
            cartonGrab.Began += BeginCarton;
            cartonGrab.Dragging += DragCarton;
            cartonGrab.Ended += _ => EndCarton();
            Station.Changed += Refresh;
        }

        void OnDestroy()
        {
            if (Station != null) Station.Changed -= Refresh;
        }

        public override void Open()
        {
            base.Open();
            Refresh();
            ShowActions();
        }

        void SetSteam(bool on)
        {
            steamOn = on;
            steamButton.image.sprite = on ? steamOnSprite : steamOffSprite;
        }

        bool LocalPoint(PointerEventData e, out Vector2 local) =>
            RectTransformUtility.ScreenPointToLocalPointInRectangle((RectTransform)pitcherGroup.parent, e.position, e.pressEventCamera, out local);

        // ───────── 피처 끌기 ─────────

        void BeginPitcher(PointerEventData e)
        {
            if (cartonDragging || !LocalPoint(e, out var local)) return;
            dragging = true;
            grabOffset = pitcherGroup.anchoredPosition - local;
        }

        void DragPitcher(PointerEventData e)
        {
            if (!dragging || !LocalPoint(e, out var local)) return;
            bool overCup = Station.OnScale != null && RectTransformUtility.RectangleContainsScreenPoint(cupArea, e.position, e.pressEventCamera);
            if (overCup && !Station.Pitcher.IsEmpty)
            {
                if (!pouring) BeginPour();
            }
            else pouring = false;
            // 창 안 어디든 끌 수 있다. 노즐이 입구 안에 있으면 노즐이 바닥을 뚫지 않게 위로 드는 높이만 제한
            var window = ((RectTransform)pitcherGroup.parent).rect;
            var size = pitcherGroup.rect.size;
            var p = local + grabOffset;
            p.x = Mathf.Clamp(p.x, 0f, window.width - size.x);
            p.y = Mathf.Clamp(p.y, -window.height + size.y, 0f);
            if (Mathf.Abs(p.x - restPosition.x) <= SurfaceRadius(GameBalance.Instance)) p.y = Mathf.Min(p.y, restPosition.y + maxRaise);
            pitcherGroup.anchoredPosition = p;
        }

        // 노즐 근처에서 놓으면 그 자리(비켜남·높이)를 유지하고, 멀리서 놓으면 노즐 아래 쉬는 자리로 돌아간다
        void EndPitcher()
        {
            dragging = false;
            pouring = false;
            var d = pitcherGroup.anchoredPosition - restPosition;
            float range = SurfaceRadius(GameBalance.Instance) * maxOffsetFraction;
            bool nearWand = Mathf.Abs(d.x) <= range + keepSlack && d.y >= -keepSlack && d.y <= maxRaise + keepSlack;
            pitcherGroup.anchoredPosition = nearWand
                ? restPosition + new Vector2(Mathf.Clamp(d.x, -range, range), Mathf.Clamp(d.y, 0f, maxRaise))
                : restPosition;
        }

        // 노즐이 피처 입구(표면 원) 안에 있음
        bool NozzleInside(GameBalance balance) =>
            !pouring && Mathf.Abs(pitcherGroup.anchoredPosition.x - restPosition.x) <= SurfaceRadius(balance);

        // 지금 우유 양의 표면 가로 반지름
        float SurfaceRadius(GameBalance balance) =>
            Mathf.Lerp(surfaceRadius.x, surfaceRadius.y, Mathf.Clamp01(Station.Pitcher.Level(balance)));

        // 노즐이 표면 가운데에서 비켜난 정도 (0 = 가운데, 1 = 표면 가장자리)
        float Offset(GameBalance balance) => Mathf.Abs(pitcherGroup.anchoredPosition.x - restPosition.x) / SurfaceRadius(balance);

        // 피처 묶음 기준점에서 local 만큼 떨어진 곳의 창 y (아래가 +y)
        float WindowY(float localY) => -(pitcherGroup.anchoredPosition.y + localY);

        // 노즐 끝 높이 (피처 안쪽 바닥 0 ~ 입구 1). 표면이 바닥·입구일 때의 창 y 사이에서 노즐 끝 위치
        float TipHeight()
        {
            float bottom = WindowY(surfaceBottom.y), top = WindowY(surfaceTop.y);
            return (bottom - tip.y) / (bottom - top);
        }

        // ───────── 우유팩 끌어 붓기 ─────────

        void BeginCarton(PointerEventData e)
        {
            if (dragging || !LocalPoint(e, out var local)) return;
            cartonDragging = true;
            cartonGrabOffset = carton.anchoredPosition - local;
        }

        void DragCarton(PointerEventData e)
        {
            if (!cartonDragging || !LocalPoint(e, out var local)) return;
            carton.anchoredPosition = local + cartonGrabOffset;
            pouringMilk = !pouring && WorldRect(carton).Overlaps(WorldRect(pitcherFront)); // 팩이 피처에 조금이라도 겹치면 붓기
        }

        static Rect WorldRect(RectTransform rt)
        {
            var c = new Vector3[4];
            rt.GetWorldCorners(c);
            return Rect.MinMaxRect(c[0].x, c[0].y, c[2].x, c[2].y);
        }

        void EndCarton()
        {
            cartonDragging = pouringMilk = false;
            carton.anchoredPosition = cartonRest;
        }

        // ───────── 잔에 붓기 ─────────

        void BeginPour()
        {
            // 첫 스팀 우유를 샷 위에 부을 때는 라떼아트 창에서 붓는다 (ADR-0060)
            if (latteArtScreen != null && LatteArtScreen.Eligible(Station.OnScale))
            {
                EndPitcher();
                latteArtScreen.Open();
                return;
            }
            pouring = true;
        }

        // ───────── 매 프레임 ─────────

        void Update()
        {
            var balance = GameBalance.Instance;
            var pitcher = Station.Pitcher;
            float dt = Time.deltaTime;

            if (pouringMilk && !Station.PourMilkToPitcher(dt)) pouringMilk = false; // 피처가 가득 참

            // 스팀: 켜져 있고 노즐이 우유에 잠겨 있으면 데우기. 표면 근처 '치익'·소용돌이·튐은 연출
            steamingDeep = stretching = splashing = false;
            float whirlTarget = 0f;
            if (steamOn && !pitcher.IsEmpty && NozzleInside(balance))
            {
                float depth = pitcher.Level(balance) - TipHeight();
                if (depth >= 0f)
                {
                    stretching = depth < stretchDepth;
                    steamingDeep = !stretching;
                    float offset = Offset(balance);
                    whirlTarget = WhirlTarget(offset, balance);
                    splashing = offset > balance.SplashOffset;
                }
            }
            whirl = Mathf.MoveTowards(whirl, whirlTarget, balance.WhirlBuildPerSecond * dt);
            if (steamingDeep || stretching) Station.Steam(dt);

            if (pouring)
            {
                if (pitcher.IsEmpty || Station.OnScale == null) pouring = false;
                else Station.PourPitcher(dt);
            }

            ShowActions();
            ShowPitcher(balance, dt);
        }

        // 노즐 비켜남에 따른 소용돌이 목표 세기: 알맞은 범위면 1, 가운데로 갈수록 약하고, 가장자리로 가면 0 (ADR-0062)
        static float WhirlTarget(float offset, GameBalance balance)
        {
            var sweet = balance.WhirlSweetSpot;
            if (offset < sweet.x) return offset / sweet.x * 0.3f;
            if (offset <= sweet.y) return 1f;
            return Mathf.Clamp01(1f - (offset - sweet.y) / Mathf.Max(0.01f, balance.SplashOffset - sweet.y));
        }

        void LateUpdate()
        {
            if (AudioManager.Instance != null)
            {
                AudioManager.Instance.SetWaterPouring(pouringMilk || pouring, this); // 우유팩 → 피처, 피처 → 컵
                AudioManager.Instance.SetSteaming(steamOn); // 스팀을 켜 두는 동안 반복 재생
            }
        }

        void ShowActions()
        {
            cartonImage.enabled = !pouringMilk;
            SetActive(cartonPour.gameObject, pouringMilk);
            pitcherGroupAlpha.alpha = pouring ? 0f : 1f; // 붓는 동안 숨기되 끌기는 계속 받는다
            SetActive(pitcherFront.gameObject, !pouring);
            SetActive(pitcherPour.gameObject, pouring);
            SetActive(pitcherStream.gameObject, pouring);
            wandImage.sprite = steamOn ? wandOn : wandOff;
            SetActive(steamFx, steamOn && !steamingDeep && !stretching);
            statusText.text = !steamOn ? "" : Station.Pitcher.IsEmpty ? "우유를 부으세요"
                : splashing ? "튀어요! 노즐을 안쪽으로"
                : stretching ? "치익 — 데우는 중"
                : steamingDeep ? (whirl > 0.6f ? "소용돌이 — 데우는 중" : "데우는 중")
                : "피처를 들어 노즐을 담그세요";
        }

        void ShowPitcher(GameBalance balance, float dt)
        {
            var pitcher = Station.Pitcher;
            pitcherFront.anchoredPosition = pitcherGroup.anchoredPosition;

            // 표면: 우유 양에 따라 바닥 ~ 입구로 오르내리고 크기가 바뀐다
            float level = Mathf.Clamp01(pitcher.Level(balance));
            SetActive(surface.gameObject, !pitcher.IsEmpty);
            surface.anchoredPosition = Vector2.Lerp(surfaceBottom, surfaceTop, level);
            float r = SurfaceRadius(balance);
            surface.sizeDelta = new Vector2(r * 2f, r * 2f);
            surface.localScale = new Vector3(1f, surfaceSquash, 1f);
            surfaceSpin.localEulerAngles = new Vector3(0, 0, surfaceSpin.localEulerAngles.z - whirl * swirlDegreesPerSecond * dt); // 시계 방향
            whirlShade.color = new Color(1, 1, 1, whirl);

            // 완드는 표면 아래를 숨긴다 (노즐이 잠길수록 짧아 보임). 우유가 없으면 다 보인다
            float surfaceY = pitcher.IsEmpty || !NozzleInside(balance) ? float.MaxValue : WindowY(surface.anchoredPosition.y);
            wandMask.sizeDelta = new Vector2(wandMask.sizeDelta.x, Mathf.Clamp(surfaceY, wandMaskTop, tip.y + 6f) - wandMaskTop);

            // 노즐이 표면에 들어간 자리 효과
            var entry = new Vector2(tip.x, -Mathf.Min(surfaceY, tip.y));
            PlaceFx(entryFx, steamingDeep, entry);
            PlaceFx(stretchFx, stretching, entry);
            PlaceFx(splashFx, splashing, entry);

            // 우유팩: 피처 입구 위 정해진 자리에서 기울여 붓고, 줄기는 주둥이에서 표면(빈 피처면 바닥)까지
            SetActive(milkStream.gameObject, pouringMilk);
            if (pouringMilk)
            {
                var spout = pitcherGroup.anchoredPosition + pourSpout;
                cartonPour.anchoredPosition = spout;
                float bottom = WindowY(pitcher.IsEmpty ? surfaceBottom.y : surface.anchoredPosition.y);
                milkStream.anchoredPosition = spout;
                milkStream.sizeDelta = new Vector2(milkStream.sizeDelta.x, Mathf.Max(0f, bottom + spout.y));
            }
        }

        static void PlaceFx(RectTransform fx, bool on, Vector2 at)
        {
            SetActive(fx.gameObject, on);
            if (on) fx.anchoredPosition = at;
        }

        static void SetActive(GameObject go, bool on)
        {
            if (go != null && go.activeSelf != on) go.SetActive(on);
        }

        void Refresh()
        {
            if (!gameObject.activeSelf) return;
            var balance = GameBalance.Instance;
            var pitcher = Station.Pitcher;
            pitcherText.text = $"{pitcher.Milk:0}g";
            temperatureText.text = pitcher.IsEmpty ? "-" : $"{pitcher.Temperature:0}°C";
            temperatureText.color = pitcher.RightTemperature(balance) ? rightTemperatureColor : wrongTemperatureColor;
            thermoFill.fillAmount = pitcher.IsEmpty ? 0f : pitcher.Temperature / balance.MaxMilkTemperature;
            PlaceBand(thermoBand, new Vector2(balance.SteamMinTemperature, balance.SteamMaxTemperature) / balance.MaxMilkTemperature);

            var cup = Station.OnScale;
            StationScreen.ShowCup(cupImage, cupContents, cup, cupSprites);
            weightText.text = $"{Station.Weight:0}g";
            if (cup != null)
                pitcherStream.sizeDelta = new Vector2(pitcherStream.sizeDelta.x, pitcherStreamHeights[cup.Type == CupType.Ceramic ? 0 : 1]); // 위끝(피처 입구) 고정
        }

        static void PlaceBand(RectTransform band, Vector2 range)
        {
            band.anchorMin = new Vector2(range.x, 0);
            band.anchorMax = new Vector2(range.y, 1);
            band.offsetMin = band.offsetMax = Vector2.zero;
        }

        protected override void OnDisable()
        {
            base.OnDisable();
            dragging = pouring = false;
            EndCarton();
            whirl = 0f;
            SetSteam(false);
            if (AudioManager.Instance != null)
            {
                AudioManager.Instance.SetWaterPouring(false, this);
                AudioManager.Instance.SetSteaming(false);
            }
        }
    }
}
