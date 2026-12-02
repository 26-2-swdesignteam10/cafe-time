using System.Collections.Generic;
using CafeTime.Core;
using CafeTime.UI;
using TMPro;
using UnityEngine;
using UnityEngine.EventSystems;
using UnityEngine.UI;

namespace CafeTime.Cafe
{
    // 시럽 아트 창 (ADR-0059): 우유가 든 잔에 카라멜·초코 시럽 펌프를 누르면 재료 작업 창 대신 열린다.
    // 위에서 본 잔 위에 점선 안내(카라멜 = 격자, 초코 = 지그재그)가 나오고, 소스 병을 끌어 따라 뿌린다.
    // '완성'을 누르면 안내를 얼마나 따라 그렸는지(정확도)가 잔에 기록되고, 판정 때 기준 미만이면 등급이 한 단계 내려간다
    public class SyrupArtScreen : Popup
    {
        [Header("잔 (위에서 본 그림, 그림 영역 = 액체 원)")]
        [SerializeField] Image cupTopImage;
        [SerializeField] Sprite cupTopCeramic;
        [SerializeField] Sprite cupTopPlastic;
        [Tooltip("잔 그림 안 액체 원 (정규화 중심, 반지름 = 그림 너비 비율)")]
        [SerializeField] Vector2 liquidCenter = new Vector2(0.5f, 0.5f);
        [SerializeField] float liquidRadius = 170f / 440f;
        [SerializeField] RawImage drawImage;       // 잔 그림과 같은 자리. 뿌린 시럽을 그리는 텍스처
        [SerializeField] PointerDragRelay drawArea;
        [SerializeField] int textureSize = 256;
        [Tooltip("시럽 선 굵기 (텍스처 px 반지름)")]
        [SerializeField] float brushRadius = 4f;

        [Header("점선 안내")]
        [SerializeField] RectTransform guideRoot;  // 잔 그림과 같은 자리
        [SerializeField] Image guideDot;           // 복제해 쓰는 점 (꺼 둠)
        [Tooltip("점 간격, 따라 그렸다고 보는 거리 (액체 원 반지름 = 1 기준)")]
        [SerializeField] float dotSpacing = 0.09f;
        [SerializeField] float tolerance = 0.08f;

        [Header("소스 병 (노즐 끝 = 피벗)")]
        [SerializeField] Image bottle;
        [SerializeField] Sprite caramelBottle;
        [SerializeField] Sprite chocolateBottle;
        [SerializeField] Color caramelColor = new Color32(0xB8, 0x6A, 0x22, 0xFF);
        [SerializeField] Color chocolateColor = new Color32(0x3E, 0x22, 0x1A, 0xFF);

        [Header("글자·버튼")]
        [SerializeField] Image hint;
        [SerializeField] Sprite hintCaramel;
        [SerializeField] Sprite hintChocolate;
        [SerializeField] Image title;
        [SerializeField] Sprite titleCaramel;
        [SerializeField] Sprite titleChocolate;
        [SerializeField] TMP_Text accuracyText;
        [SerializeField] Button doneButton;
        [SerializeField] Button resetButton;

        static DrinkStation Station => DrinkStation.Instance;

        string syrupId;
        Texture2D texture;
        Color32[] pixels;
        readonly List<Vector2> guide = new List<Vector2>(); // 안내 점 (액체 원 반지름 = 1 좌표)
        readonly List<Image> dots = new List<Image>();
        Vector2 bottleHome;
        Vector2? lastPoint;
        bool drawing;
        int painted;

        protected override void Awake()
        {
            base.Awake();
            bottleHome = bottle.rectTransform.anchoredPosition;
            guideDot.gameObject.SetActive(false);
            drawArea.Began += BeginDraw;
            drawArea.Dragging += Draw;
            drawArea.Ended += EndDraw;
            doneButton.onClick.AddListener(Done);
            resetButton.onClick.AddListener(ClearDrawing);
            texture = new Texture2D(textureSize, textureSize, TextureFormat.RGBA32, false) { filterMode = FilterMode.Bilinear, wrapMode = TextureWrapMode.Clamp };
            pixels = new Color32[textureSize * textureSize];
            drawImage.texture = texture;
        }

        void OnDestroy()
        {
            if (texture != null) Destroy(texture);
        }

        // 카라멜마키아또·카페모카 마지막 단계 (DrinkRoomScreen 이 연다)
        public static bool Handles(IngredientDefinition ingredient, Cup cup) =>
            cup != null && cup.HasMilk && (ingredient.Id == "syrup_caramel" || ingredient.Id == "syrup_chocolate");

        public void Open(IngredientDefinition syrup)
        {
            syrupId = syrup.Id;
            bool caramel = syrupId == "syrup_caramel";
            Open(); // 처음 열 때 Awake 가 돌아야 하므로 먼저 켠다
            var cup = Station.OnScale;
            cupTopImage.sprite = cup != null && cup.Type == CupType.Plastic ? cupTopPlastic : cupTopCeramic;
            bottle.sprite = caramel ? caramelBottle : chocolateBottle;
            hint.sprite = caramel ? hintCaramel : hintChocolate;
            title.sprite = caramel ? titleCaramel : titleChocolate;
            BuildGuide(caramel);
            ClearDrawing();
        }

        // ── 안내 점선 ──

        void BuildGuide(bool caramel)
        {
            guide.Clear();
            if (caramel)
            {
                // 격자: 가로·세로 3줄씩
                foreach (float k in new[] { -0.5f, 0f, 0.5f })
                {
                    AddLine(new Vector2(k, -0.85f), new Vector2(k, 0.85f));
                    AddLine(new Vector2(-0.85f, k), new Vector2(0.85f, k));
                }
            }
            else
            {
                // 지그재그: 위에서 아래로 7번 꺾임
                var points = new List<Vector2>();
                for (int i = 0; i <= 7; i++) points.Add(new Vector2(i % 2 == 0 ? -0.6f : 0.6f, Mathf.Lerp(0.7f, -0.7f, i / 7f)));
                for (int i = 0; i + 1 < points.Count; i++) AddLine(points[i], points[i + 1]);
            }

            while (dots.Count < guide.Count) dots.Add(Instantiate(guideDot, guideRoot));
            for (int i = 0; i < dots.Count; i++)
            {
                bool on = i < guide.Count;
                dots[i].gameObject.SetActive(on);
                if (!on) continue;
                var n = ToNormalized(guide[i]);
                var rt = dots[i].rectTransform;
                rt.anchorMin = rt.anchorMax = n;
                rt.anchoredPosition = Vector2.zero;
            }
        }

        void AddLine(Vector2 a, Vector2 b)
        {
            int count = Mathf.Max(1, Mathf.RoundToInt(Vector2.Distance(a, b) / dotSpacing));
            for (int i = 0; i <= count; i++)
            {
                var p = Vector2.Lerp(a, b, i / (float)count);
                if (p.magnitude <= 0.92f && !guide.Exists(g => (g - p).sqrMagnitude < dotSpacing * dotSpacing * 0.25f)) guide.Add(p);
            }
        }

        // 액체 원 좌표(반지름 1) ↔ 잔 그림 정규화 좌표
        Vector2 ToNormalized(Vector2 circle) => liquidCenter + circle * liquidRadius;
        Vector2 ToCircle(Vector2 normalized) => (normalized - liquidCenter) / liquidRadius;

        // ── 뿌리기 ──

        bool CirclePoint(PointerEventData e, out Vector2 circle)
        {
            circle = default;
            var rt = drawImage.rectTransform;
            if (!RectTransformUtility.ScreenPointToLocalPointInRectangle(rt, e.position, e.pressEventCamera, out var local)) return false;
            var r = rt.rect;
            circle = ToCircle(new Vector2((local.x - r.xMin) / r.width, (local.y - r.yMin) / r.height));
            return true;
        }

        void BeginDraw(PointerEventData e)
        {
            drawing = true;
            lastPoint = null;
            Draw(e);
        }

        void Draw(PointerEventData e)
        {
            if (!drawing) return;
            MoveBottle(e);
            if (!CirclePoint(e, out var p)) return;
            if (p.magnitude > 1f) { lastPoint = null; return; } // 잔 밖
            if (lastPoint is { } from)
            {
                int steps = Mathf.Max(1, Mathf.CeilToInt(Vector2.Distance(from, p) * textureSize * liquidRadius / brushRadius));
                for (int i = 1; i <= steps; i++) Paint(Vector2.Lerp(from, p, i / (float)steps));
            }
            else Paint(p);
            lastPoint = p;
            texture.SetPixels32(pixels);
            texture.Apply();
        }

        void EndDraw(PointerEventData e)
        {
            drawing = false;
            lastPoint = null;
            bottle.rectTransform.anchoredPosition = bottleHome;
            accuracyText.text = $"{Mathf.RoundToInt(Score() * 100)}%";
        }

        void MoveBottle(PointerEventData e)
        {
            var parent = (RectTransform)bottle.rectTransform.parent;
            if (RectTransformUtility.ScreenPointToLocalPointInRectangle(parent, e.position, e.pressEventCamera, out var local))
            {
                // 피벗(노즐 끝)이 TopLeft 앵커 기준이라, 부모 로컬 좌표를 앵커 기준으로 바꾼다
                var r = parent.rect;
                bottle.rectTransform.anchoredPosition = new Vector2(local.x - r.xMin, local.y - r.yMax);
            }
        }

        void Paint(Vector2 circle)
        {
            var n = ToNormalized(circle);
            float cx = n.x * textureSize, cy = n.y * textureSize;
            int r = Mathf.CeilToInt(brushRadius);
            Color32 color = syrupId == "syrup_caramel" ? caramelColor : chocolateColor;
            for (int y = Mathf.Max(0, (int)cy - r); y <= Mathf.Min(textureSize - 1, (int)cy + r); y++)
            for (int x = Mathf.Max(0, (int)cx - r); x <= Mathf.Min(textureSize - 1, (int)cx + r); x++)
            {
                float d = Mathf.Sqrt((x - cx) * (x - cx) + (y - cy) * (y - cy));
                if (d > brushRadius) continue;
                int i = y * textureSize + x;
                byte alpha = (byte)(255 * Mathf.Clamp01(brushRadius - d + 0.5f)); // 가장자리만 부드럽게
                if (pixels[i].a == 0 && alpha > 0) painted++;
                if (alpha > pixels[i].a) pixels[i] = new Color32(color.r, color.g, color.b, alpha);
            }
        }

        void ClearDrawing()
        {
            for (int i = 0; i < pixels.Length; i++) pixels[i] = new Color32(0, 0, 0, 0);
            painted = 0;
            texture.SetPixels32(pixels);
            texture.Apply();
            accuracyText.text = "0%";
        }

        // 정확도 0~1: 안내 점 중 근처에 시럽이 있는 비율 − 안내에서 먼 곳에 뿌린 비율
        float Score()
        {
            if (guide.Count == 0 || painted == 0) return 0f;
            int tol = Mathf.CeilToInt(tolerance * liquidRadius * textureSize);
            int covered = 0;
            foreach (var g in guide)
            {
                var n = ToNormalized(g);
                if (AnyPainted((int)(n.x * textureSize), (int)(n.y * textureSize), tol)) covered++;
            }
            int stray = 0;
            float far = tolerance * 1.5f;
            for (int y = 0; y < textureSize; y += 2)
            for (int x = 0; x < textureSize; x += 2)
            {
                if (pixels[y * textureSize + x].a < 128) continue;
                var p = ToCircle(new Vector2((x + 0.5f) / textureSize, (y + 0.5f) / textureSize));
                bool near = false;
                foreach (var g in guide)
                    if ((g - p).sqrMagnitude <= far * far) { near = true; break; }
                if (!near) stray++;
            }
            float strayRatio = stray / Mathf.Max(1f, painted / 4f); // 2칸 간격으로 셌으므로 1/4
            return Mathf.Clamp01(covered / (float)guide.Count - strayRatio * 0.5f);
        }

        bool AnyPainted(int cx, int cy, int r)
        {
            for (int y = Mathf.Max(0, cy - r); y <= Mathf.Min(textureSize - 1, cy + r); y++)
            for (int x = Mathf.Max(0, cx - r); x <= Mathf.Min(textureSize - 1, cx + r); x++)
                if (pixels[y * textureSize + x].a >= 128) return true;
            return false;
        }

        void Done()
        {
            Station.SetSyrupArt(syrupId, Score());
            Close();
        }
    }
}
