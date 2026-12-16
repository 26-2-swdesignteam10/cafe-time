using CafeTime.Core;
using CafeTime.UI;
using TMPro;
using UnityEngine;
using UnityEngine.EventSystems;
using UnityEngine.UI;

namespace CafeTime.Cafe
{
    // 라떼아트 창 (ADR-0060, ADR-0065): 스팀 창에서 샷이 든 HOT 잔에 첫 스팀 우유를 부으려 하면 열린다.
    // 위에서 본 잔 하나만 있다. 피처를 끌어 주둥이 아래(낙하 지점)가 잔 안에 있는 동안 붓는다.
    // 가만히 부으면 하트, 붓는 동안 좌우로 흔들면 로제타. 잔이 차거나 피처가 비거나 '완성'·닫기로 끝난다.
    // 무늬는 붓는 자리를 따라가며 자란다: 흰 점이 커지다 하트로 번지고, 흔들 때마다 로제타 잎이 쌓이며 좌우로 일렁인다.
    // 오른쪽 가이드는 무늬 예시 그림뿐이다 (코드 없음).
    // 좌표는 Art/UI/LatteArt/Generation.md "단순화 배치표" (창 좌표 px, 왼쪽 위 원점, 아래가 +y)
    public class LatteArtScreen : Popup
    {
        [Header("피처 (끌기, 피벗 = 주둥이)")]
        [SerializeField] RectTransform pitcher;
        [SerializeField] PointerDragRelay pitcherGrab;
        [Tooltip("쉬는 자리 (주둥이의 창 좌표)")]
        [SerializeField] Vector2 pitcherRest = new Vector2(220, 300);
        [Tooltip("주둥이에서 낙하 지점까지 (px, 아래로)")]
        [SerializeField] float streamLength = 70f;
        [SerializeField] RectTransform stream;         // 피벗 위 가운데. 주둥이 → 낙하 지점
        [SerializeField] RectTransform splash;         // 피벗 가운데. 낙하 지점

        [Header("위에서 본 잔 표면 (모두 같은 크기로 겹침)")]
        [SerializeField] RectTransform surface;        // 피벗 가운데
        [Tooltip("표면 캔버스 한 변 대비 액면 원 반지름")]
        [SerializeField] float liquidRadius = 0.3977f;
        [SerializeField] Image milkTint;               // 우유가 섞여 밝아지는 바탕 (알파)
        [SerializeField] RectTransform pattern;        // 무늬 묶음 (표면과 같은 크기). 붓는 자리를 따라 움직인다
        [SerializeField] Image dot;                    // 흰 점 (크기를 키움)
        [SerializeField] Image heart;
        [SerializeField] Image rosettaLeaves;          // Filled Vertical, 아래 잎부터
        [SerializeField] Image rosettaStem;            // Filled Vertical, 위에서부터 (끝날 때 가르는 줄)
        [Tooltip("무늬가 잔 가운데에서 벗어날 수 있는 최대 거리 (px)")]
        [SerializeField] float maxPatternOffset = 60f;
        [Tooltip("무늬가 붓는 자리를 따라가는 빠르기 (클수록 빠름)")]
        [SerializeField] float followSpeed = 5f;
        [Tooltip("흔들 때 무늬가 기우는 각도")]
        [SerializeField] float swayDegrees = 7f;
        [Tooltip("흰 점이 이만큼 자라면(0~1) 하트로 번지기 시작")]
        [SerializeField] float heartBlendStart = 0.55f;
        [Tooltip("끝날 때 가르는 줄이 그어지는 시간 (초)")]
        [SerializeField] float stemSeconds = 0.35f;

        [Header("결과")]
        [SerializeField] GameObject heartLabel;
        [SerializeField] GameObject rosettaLabel;
        [SerializeField] Button completeButton;
        [Tooltip("지금까지 부은 스팀 우유 양 (2026-12-17 사용자 요청)")]
        [SerializeField] TMP_Text gramsText;

        [Header("판정 (임시값, docs/GAME_DATA.md)")]
        [Tooltip("잔이 가득 찼다고 보는 스팀 우유 양 (레시피 정량)")]
        [SerializeField] float fullGrams = 200f;
        [Tooltip("스팀 창보다 천천히 붓는 비율")]
        [SerializeField] float pourSpeed = 0.6f;
        [Tooltip("무늬가 남는 최소 붓는 양 (g)")]
        [SerializeField] float minGrams = 60f;
        [Tooltip("흔들기 1번으로 치는 최소 좌우 이동 (px)")]
        [SerializeField] float wiggleMinMove = 18f;
        [SerializeField] float resultSeconds = 1.5f;

        static DrinkStation Station => DrinkStation.Instance;

        bool dragging, pouring, done;
        Vector2 grabOffset;
        float poured;
        int wiggles, wiggleDir;
        float extremeX;
        LatteArt result;
        float closeAt, doneAt;
        float sway;

        // 첫 스팀 우유를 샷(또는 콜드브루)이 든 HOT 잔에 부을 때만 라떼아트를 한다 (ADR-0059)
        public static bool Eligible(Cup cup) =>
            cup != null && cup.Type == CupType.Ceramic && cup.Contents.Get(RecipeKeys.SteamedMilk) <= 0
            && (cup.Contents.Get(RecipeKeys.Shot) > 0 || cup.Contents.Get("cold_brew") > 0);

        protected override void Awake()
        {
            base.Awake();
            pitcherGrab.Began += BeginPitcher;
            pitcherGrab.Dragging += DragPitcher;
            pitcherGrab.Ended += _ => dragging = false;
            completeButton.onClick.AddListener(Finish);
        }

        public override void Open()
        {
            base.Open();
            dragging = pouring = done = false;
            poured = 0;
            wiggles = wiggleDir = 0;
            result = LatteArt.None;
            closeAt = doneAt = 0;
            sway = 0;
            pattern.anchoredPosition = Vector2.zero;
            pattern.localEulerAngles = Vector3.zero;
            pitcher.anchoredPosition = new Vector2(pitcherRest.x, -pitcherRest.y);
            completeButton.interactable = true;
            Show();
        }

        // ───────── 피처 끌기 ─────────

        bool LocalPoint(PointerEventData e, out Vector2 local) =>
            RectTransformUtility.ScreenPointToLocalPointInRectangle((RectTransform)pitcher.parent, e.position, e.pressEventCamera, out local);

        void BeginPitcher(PointerEventData e)
        {
            if (done || !LocalPoint(e, out var local)) return;
            dragging = true;
            grabOffset = pitcher.anchoredPosition - local;
            extremeX = DropPoint.x;
            wiggleDir = 0;
        }

        void DragPitcher(PointerEventData e)
        {
            if (!dragging || !LocalPoint(e, out var local)) return;
            var parent = ((RectTransform)pitcher.parent).rect;
            var p = local + grabOffset;
            pitcher.anchoredPosition = new Vector2(Mathf.Clamp(p.x, 0, parent.width), Mathf.Clamp(p.y, -parent.height + streamLength, 0));
        }

        // 낙하 지점 (창 anchoredPosition, 위가 +y)
        Vector2 DropPoint => pitcher.anchoredPosition - new Vector2(0, streamLength);

        bool OverLiquid(Vector2 point) =>
            (point - surface.anchoredPosition).magnitude <= surface.rect.width * liquidRadius;

        float Fill => poured / fullGrams;

        // ───────── 매 프레임 ─────────

        void Update()
        {
            if (done)
            {
                rosettaStem.fillAmount = Mathf.Clamp01((Time.unscaledTime - doneAt) / stemSeconds);
                sway = Mathf.MoveTowards(sway, 0f, swayDegrees * 4f * Time.unscaledDeltaTime);
                pattern.localEulerAngles = new Vector3(0, 0, sway);
                if (Time.unscaledTime >= closeAt) Close();
                return;
            }

            var drop = DropPoint;
            var pitcherState = Station.Pitcher;
            pouring = dragging && !pitcherState.IsEmpty && Station.OnScale != null && OverLiquid(drop);
            if (pouring)
            {
                float before = pitcherState.Milk;
                Station.PourPitcher(Time.deltaTime * pourSpeed);
                bool first = poured <= 0f;
                poured += before - pitcherState.Milk;
                Wiggle(drop.x);
                FollowPour(drop, first);
            }
            // 흔드는 방향으로 무늬가 살짝 기울었다가 돌아온다
            float swayTarget = pouring ? wiggleDir * swayDegrees * Mathf.Min(1f, wiggles) : 0f;
            sway = Mathf.Lerp(sway, swayTarget, 1f - Mathf.Exp(-8f * Time.deltaTime));
            pattern.localEulerAngles = new Vector3(0, 0, sway);
            if (poured > 0 && (pitcherState.IsEmpty || Fill >= 1f)) Finish();
            else Show();
        }

        // 무늬가 붓는 자리를 따라간다. 처음 붓는 순간에는 그 자리에서 생긴다. 잔 밖으로는 나가지 않는다
        void FollowPour(Vector2 drop, bool first)
        {
            var target = Vector2.ClampMagnitude(drop - surface.anchoredPosition, maxPatternOffset);
            pattern.anchoredPosition = first ? target
                : Vector2.Lerp(pattern.anchoredPosition, target, 1f - Mathf.Exp(-followSpeed * Time.deltaTime));
        }

        // 붓는 동안 좌우 방향을 바꾼 횟수
        void Wiggle(float x)
        {
            float dx = x - extremeX;
            if (wiggleDir == 0)
            {
                if (Mathf.Abs(dx) >= wiggleMinMove) { wiggleDir = (int)Mathf.Sign(dx); extremeX = x; }
            }
            else if (Mathf.Sign(dx) == wiggleDir) extremeX = x;   // 같은 방향으로 더 감
            else if (Mathf.Abs(dx) >= wiggleMinMove)                // 방향을 바꿈 = 흔들기 1번
            {
                wiggles++;
                wiggleDir = -wiggleDir;
                extremeX = x;
            }
        }

        bool Rosetta => wiggles >= GameBalance.Instance.RosettaWiggles;

        // '완성' 버튼, 잔이 참, 피처가 빔, 창 닫기
        void Finish()
        {
            if (done) return;
            done = true;
            dragging = pouring = false;
            result = poured < minGrams ? LatteArt.None : Rosetta ? LatteArt.Rosetta : LatteArt.Heart;
            if (Station.OnScale != null && poured > 0) Station.OnScale.SetLatteArt(result);
            completeButton.interactable = false;
            rosettaStem.fillAmount = 0f;
            doneAt = Time.unscaledTime;
            closeAt = doneAt + resultSeconds;
            Show();
        }

        // ───────── 화면 ─────────

        void Show()
        {
            var drop = DropPoint;
            SetActive(stream.gameObject, pouring);
            SetActive(splash.gameObject, pouring);
            if (pouring)
            {
                stream.anchoredPosition = pitcher.anchoredPosition;
                stream.sizeDelta = new Vector2(stream.sizeDelta.x, streamLength);
                splash.anchoredPosition = drop;
            }

            gramsText.text = $"우유 {poured:0}g";
            float fill = Mathf.Clamp01(Fill);
            milkTint.color = new Color(1, 1, 1, fill * 0.5f);
            // 흰 점이 커지다가 하트로 번지고(가만히), 흔들면 잎이 한 장씩 쌓인다
            float growth = Mathf.Clamp01(poured / Mathf.Max(1f, minGrams));
            bool showRosetta = done ? result == LatteArt.Rosetta : poured > 0 && wiggles >= 2;
            float heartBlend = done ? (result == LatteArt.Heart ? 1f : 0f)
                : showRosetta ? 0f : Mathf.Clamp01((growth - heartBlendStart) / (1f - heartBlendStart));
            SetActive(dot.gameObject, !done && poured > 0 && !showRosetta && heartBlend < 1f);
            dot.rectTransform.localScale = Vector3.one * Mathf.Lerp(0.25f, 1f, growth);
            dot.color = new Color(1, 1, 1, 1f - heartBlend);
            SetActive(heart.gameObject, heartBlend > 0f);
            heart.color = new Color(1, 1, 1, heartBlend);
            heart.rectTransform.localScale = Vector3.one * Mathf.Lerp(0.6f, 1f, done ? 1f : growth);
            SetActive(rosettaLeaves.gameObject, showRosetta);
            rosettaLeaves.fillAmount = done ? 1f : Mathf.Clamp01((float)wiggles / GameBalance.Instance.RosettaWiggles) * growth;
            SetActive(rosettaStem.gameObject, done && result == LatteArt.Rosetta);
            SetActive(heartLabel, done && result == LatteArt.Heart);
            SetActive(rosettaLabel, done && result == LatteArt.Rosetta);
        }

        static void SetActive(GameObject go, bool on)
        {
            if (go != null && go.activeSelf != on) go.SetActive(on);
        }

        protected override void OnDisable()
        {
            base.OnDisable();
            if (!done && poured > 0) Finish(); // 붓다가 닫으면 거기까지로 판정
            dragging = pouring = false;
            if (AudioManager.Instance != null) AudioManager.Instance.SetWaterPouring(false, this);
        }

        void LateUpdate()
        {
            if (AudioManager.Instance != null) AudioManager.Instance.SetWaterPouring(pouring, this);
        }
    }
}
