using CafeTime.Core;
using CafeTime.UI;
using TMPro;
using UnityEngine;
using UnityEngine.EventSystems;
using UnityEngine.UI;

namespace CafeTime.Cafe
{
    // 음료 제조실 재료 작업 창 (SFR-046, 047, ADR-0024·0028): 선반 재료를 누르면 열린다. 재료 종류에 따라 도구 그림이 바뀐다.
    // 시럽·연유 = 펌프 머리를 아래로 끌어 누르기 (ADR-0035), 청·말차·시나몬 = 숟가락을 컵까지 끌기, 티백 = 상자에서 끌어 물 담긴 컵에 담그기 (1회 투입),
    // 우유·탄산수·콜드브루 = 누르고 있는 동안 붓기. 오른쪽에는 저울 위 잔과 무게를 크게 보여 준다.
    // 그림은 재료마다 전용 그림(IngredientToolArt)이 있으면 그것, 없으면 도구 공용 그림 (ADR-0038)
    // 컵 옆의 롱 스푼을 끌어 컵 안에서 빙글빙글 돌리면 젓기 (차 마지막 단계, ADR-0059)
    public class IngredientToolScreen : Popup
    {
        enum Tool { Pump, Spoon, TeaBag, Milk, Soda, ColdBrew }

        [SerializeField] HoldButton toolHold;
        [SerializeField] Image toolImage;
        [SerializeField] TMP_Text nameText;
        [SerializeField] TMP_Text weightText;
        [SerializeField] Image cupImage;
        [Tooltip("큰 컵 그림: HOT 빈 잔·물·만드는 중, ICE 빈 잔·물·만드는 중")]
        [SerializeField] Sprite[] cupSprites = new Sprite[6];
        [SerializeField] CupContentsView cupContents;
        [Tooltip("잔에 티백이 들어 있을 때 겹치는 그림: 도자기 잔, 플라스틱 컵")]
        [SerializeField] Image teaBagImage;
        [SerializeField] Sprite[] teaBagSprites = new Sprite[2];

        [Header("도구 공용 그림: Pump, Spoon, TeaBag, Milk, Soda, ColdBrew 순서")]
        [SerializeField] Sprite[] idleSprites = new Sprite[6];
        [SerializeField] Sprite[] activeSprites = new Sprite[6]; // 펌프 눌림 / 숟가락 빠진 병 / - / 붓는 중
        [SerializeField] GameObject[] streams = new GameObject[6]; // 도구별 줄기 (티백은 비워 둬도 됨)
        [Tooltip("숟가락형 가루 재료의 낙하 (위치는 숟가락 줄기와 같음)")]
        [SerializeField] GameObject powderStream;
        [Tooltip("줄기 길이(표시 px): 출구에서 잔 안까지. 도자기 잔과 플라스틱 컵은 입구 높이가 달라 따로 (Art/UI/DrinkTools/Generation.md)")]
        [SerializeField] float[] ceramicStreamHeights = { 160, 106, 0, 86, 106, 106 };
        [SerializeField] float[] plasticStreamHeights = { 121, 67, 0, 47, 67, 67 };

        [Header("재료 전용 그림 (없으면 공용 그림)")]
        [SerializeField] IngredientToolArt[] arts;

        [Tooltip("펌프 방울을 보여 주는 시간(초)")]
        [SerializeField] float pressShowSeconds = 0.35f;

        [Header("펌프: 머리를 아래로 끌어 누르기 (ADR-0035)")]
        [SerializeField] PointerDragRelay pumpGrab;   // 펌프 머리 잡는 영역
        [Tooltip("끝까지 눌렀다고 보는 아래 방향 끌기 거리 (창 좌표 px). 그림의 머리 이동 거리 25px")]
        [SerializeField] float pumpPressDistance = 25f;

        [Header("끌기: 숟가락, 티백")]
        [SerializeField] PointerDragRelay cheongGrab;
        [SerializeField] PointerDragRelay teaGrab;
        [SerializeField] Image dragImage;          // 마우스를 따라오는 숟가락·티백 (피벗 = 잡는 점)
        [SerializeField] Sprite spoonFull;
        [SerializeField] Vector2 spoonSize;
        [SerializeField] Vector2 spoonPivot;
        [Tooltip("숟가락 그림에서 청이 담긴 머리 위치 (정규화). 마우스나 머리가 컵 위에 있으면 넣는다")]
        [SerializeField] Vector2 spoonHead = new Vector2(0.85f, 0.5f);
        [SerializeField] Sprite teaBag;
        [SerializeField] Vector2 teaBagSize;
        [SerializeField] Vector2 teaBagPivot;

        [Header("숟가락: 컵 위에서 기울여 붓기")]
        [SerializeField] Image spoonPourImage;
        [SerializeField] Sprite spoonPour;
        [Tooltip("숟가락 붓기 줄기 위치 (창 왼쪽 위 기준 x, y, w, h): 도자기 잔, 플라스틱 컵")]
        [SerializeField] Rect[] cheongStreamRects = new Rect[2];
        [SerializeField] float spoonPourSeconds = 0.5f;

        [Header("티백 담그기 (1회 재생)")]
        [SerializeField] Image steepImage;
        [SerializeField] Sprite[] steepCeramic;
        [SerializeField] Sprite[] steepPlastic;
        [SerializeField] float steepFramesPerSecond = 8f;

        [Header("젓기 스푼 (ADR-0059): 끌면 스르륵 세워져 컵 안 음료 면에 갇힌 채 커서를 뒤따라 돈다 (2026-12-13 사용자 요청)")]
        [SerializeField] PointerDragRelay stirGrab;
        [SerializeField] RectTransform stirSpoon;
        [Tooltip("스푼을 담은 창 전체 크기 마스크. 음료 면 아래로 잠긴 부분을 padding 으로 잘라 보이지 않게 한다 (2026-12-14 사용자 요청)")]
        [SerializeField] RectMask2D stirClip;
        [Tooltip("스푼이 음료 면에 들어간 자리의 물결 고리")]
        [SerializeField] Image stirRipple;
        [Tooltip("젓는 동안 기울기. 그림은 머리가 왼쪽으로 누워 있어 90도면 똑바로 서고, 그보다 작으면 손잡이가 오른쪽 위로 기운다")]
        [SerializeField] float stirDragAngle = 65f;
        [Tooltip("스푼을 미는 속도에 따라 더 기우는 최대 각도 (액체 저항)")]
        [SerializeField] float stirLeanMax = 8f;
        [SerializeField] float stirLeanPerSpeed = 0.012f; // 도/(px/초)
        [Tooltip("스푼 머리 끝, 음료 면에 닿는 자리, 커서가 잡는 손잡이 (스푼 중심 기준, 눕힌 그림)")]
        [SerializeField] Vector2 stirTip = new Vector2(-135, 0);
        [SerializeField] Vector2 stirDip = new Vector2(-80, 0);
        [SerializeField] Vector2 stirGrip = new Vector2(60, 0);
        [Tooltip("컵 그림 안의 음료 면 타원 (컵 그림 기준 정규화 x·y 최소, 크기): 도자기 잔, 플라스틱 컵. 스푼이 이 안에 갇힌다")]
        [SerializeField] Rect[] stirLiquidAreas = { new Rect(0.219f, 0.377f, 0.49f, 0.153f), new Rect(0.209f, 0.523f, 0.545f, 0.089f) };
        [Tooltip("음료 면 테두리에서 안쪽으로 띄우는 비율 (스푼이 잔 벽에 닿지 않게)")]
        [SerializeField] float stirLiquidMargin = 0.04f; // 잔 벽에 거의 닿게 크게 돈다 (2026-12-14 사용자 요청)
        [Tooltip("커서를 뒤따라가는 시간(초): 컵 밖에서 옮길 때, 음료 안에서 저을 때, 세우기·눕히기 회전")]
        [SerializeField] float stirFollowSeconds = 0.05f;
        [SerializeField] float stirFollowInLiquidSeconds = 0.09f;
        [SerializeField] float stirTurnSeconds = 0.12f;
        [Tooltip("음료에 담그는/빼는 데 걸리는 시간(초)")]
        [SerializeField] float stirDipSeconds = 0.15f;
        [SerializeField] Image stirProgress;
        [SerializeField] GameObject stirHint;
        [Tooltip("음료 면 소용돌이 덧그림 (시계 반대 방향 한 바퀴를 나눈 루프): 도자기 잔, 플라스틱 컵")]
        [SerializeField] Image stirSwirlImage;
        [SerializeField] Sprite[] stirSwirlCeramic;
        [SerializeField] Sprite[] stirSwirlPlastic;
        [Tooltip("소용돌이가 가장 진해지는 젓기 속도(바퀴/초)와, 멈춘 뒤 잦아드는 시간(초)")]
        [SerializeField] float stirSwirlFullTurnsPerSecond = 1.2f;
        [SerializeField] float stirSwirlFadeSeconds = 0.6f;

        IngredientDefinition ingredient;
        IngredientToolArt art; // 이 재료의 전용 그림 (없으면 null)
        Tool tool;
        float activeTimer;   // 펌프 눌림 / 숟가락 붓기 남은 시간
        bool pouring;        // 붓기형: 이번 프레임에 붓는 중
        bool dragging;
        bool steeping;
        float steepTime;
        bool pumpHeld;       // 펌프 머리를 잡고 있음
        float pumpStartY;    // 잡은 지점 (창 좌표)
        float pumpProgress;  // 0 = 올라옴, 1 = 끝까지 눌림
        bool pumped;         // 이번 누르기에서 이미 1펌프 넣음 (놓고 다시 눌러야 다음 펌프)
        bool stirring;       // 스푼을 잡고 있음
        bool stirReturning;  // 놓아서 받침으로 돌아가는 중
        bool stirInLiquid;   // 음료 면에 담겼음 (놓을 때까지 음료 면 안에 갇힘)
        Vector3 stirHome;    // 받침 위 스푼 위치 (스푼 부모 기준)
        Vector2 stirPointer; // 커서 (스푼 부모 기준)
        Vector2 stirDipPos;  // 스푼의 음료 면 닿는 자리 (스푼 부모 기준)
        Vector2 stirDipVel;
        float stirRot;       // 지금 회전 각도
        float stirRotVel;
        float stirDepth;     // 0 = 음료 밖, 1 = 담김
        float stirAngle;     // 이번에 한 방향으로 돌린 각도 (라디안). 게이지·완료 판정에 쓴다
        float stirNet;       // 방향을 살린 각도 합 (라디안). 앞뒤로 흔들면 상쇄된다
        Transform stirMaskCanvas; // RectMask2D 의 padding 이 쓰는 좌표계 (캔버스)
        float lastStirAngle = float.NaN;
        float stirSpin;      // 이번 프레임에 스푼이 음료 면을 돈 속도 (라디안/초, 부호 = 방향)
        float swirlSpeed;    // 음료가 도는 속도 (라디안/초, 부호 = 방향)
        float swirlPhase;    // 소용돌이 프레임 위치 (바퀴)

        static DrinkStation Station => DrinkStation.Instance;
        bool IsPour => tool == Tool.Milk || tool == Tool.Soda || tool == Tool.ColdBrew;
        bool IsPowder => art != null && art.powder;

        protected override void Awake()
        {
            base.Awake();
            toolHold.Holding = Pour;
            pumpGrab.Began += BeginPump;
            pumpGrab.Dragging += DragPump;
            pumpGrab.Ended += EndPump;
            foreach (var grab in new[] { cheongGrab, teaGrab })
            {
                grab.Began += BeginDrag;
                grab.Dragging += Drag;
                grab.Ended += EndDrag;
            }
            stirHome = stirSpoon.localPosition;
            stirGrab.Began += BeginStir;
            stirGrab.Dragging += DragStir;
            stirGrab.Ended += EndStir;
            ResetStirSpoon();
            Station.Changed += Refresh;
        }

        void OnDestroy()
        {
            if (Station != null) Station.Changed -= Refresh;
        }

        protected override void OnDisable()
        {
            base.OnDisable();
            if (AudioManager.Instance != null)
                AudioManager.Instance.SetWaterPouring(false, this);
            dragging = false;
            steeping = false;
            pumpHeld = false;
            stirring = false;
            ResetStirSpoon();
            swirlSpeed = 0f;
            dragImage.enabled = false;
            steepImage.enabled = false;
        }

        public void Open(IngredientDefinition target)
        {
            ingredient = target;
            art = System.Array.Find(arts ?? new IngredientToolArt[0], a => a.ingredientId == target.Id);
            tool = ToolOf(target);
            nameText.text = target.DisplayName;
            activeTimer = 0;
            pouring = false;
            Open(); // 처음 열 때 Awake 가 돌아야 하므로 먼저 켠다
            toolHold.enabled = IsPour;
            pumpGrab.gameObject.SetActive(tool == Tool.Pump);
            cheongGrab.gameObject.SetActive(tool == Tool.Spoon);
            spoonPourImage.sprite = art != null && art.spoonPour != null ? art.spoonPour : spoonPour;
            foreach (var stream in streams) TintStream(stream);
            TintStream(powderStream);
            teaGrab.gameObject.SetActive(tool == Tool.TeaBag);
            ShowTool();
            Refresh();
        }

        Tool ToolOf(IngredientDefinition i)
        {
            if (i.Id == "milk") return Tool.Milk;
            if (i.Id == "soda") return Tool.Soda;
            if (i.Id == "cold_brew") return Tool.ColdBrew;
            if (i.Category == IngredientCategory.Tea) return Tool.TeaBag;
            if (i.Id.StartsWith("cheong_") || IsPowder) return Tool.Spoon;
            return Tool.Pump; // 시럽, 연유
        }

        // 펌프 방울·숟가락 낙하는 중립색 그림에 재료 색을 곱한다. 우유·탄산수 줄기는 원래 색
        void TintStream(GameObject stream)
        {
            if (stream == null) return;
            bool tinted = stream == powderStream || stream == streams[(int)Tool.Pump] || stream == streams[(int)Tool.Spoon];
            stream.GetComponent<Image>().color = tinted && art != null ? art.streamColor : Color.white;
        }

        // ── 펌프: 머리를 아래로 끝까지 끌면 1펌프 투입 (SFR-046, ADR-0035) ──

        void BeginPump(PointerEventData e)
        {
            if (!PumpLocalY(e, out pumpStartY)) return;
            pumpHeld = true;
            pumped = false;
            pumpProgress = 0;
        }

        void DragPump(PointerEventData e)
        {
            if (!pumpHeld || !PumpLocalY(e, out float y)) return;
            pumpProgress = Mathf.Clamp01((pumpStartY - y) / pumpPressDistance); // 창 좌표는 위가 +, 아래로 끌수록 커짐
            if (pumpProgress >= 1f && !pumped)
            {
                pumped = true;
                if (TryAdd()) activeTimer = pressShowSeconds;
            }
        }

        void EndPump(PointerEventData e) => pumpHeld = false; // 놓으면 머리가 올라온다

        bool PumpLocalY(PointerEventData e, out float y)
        {
            bool ok = RectTransformUtility.ScreenPointToLocalPointInRectangle(
                (RectTransform)toolImage.rectTransform.parent, e.position, e.pressEventCamera, out var local);
            y = local.y;
            return ok;
        }

        bool TryAdd()
        {
            float before = Count();
            Station.AddIngredient(ingredient);

            bool added = Count() > before;

            // SFR-046: 재료가 실제로 들어간 경우에만 효과음 재생
            if (added && AudioManager.Instance != null)
            {
                if (tool == Tool.Pump)
                {
                    AudioManager.Instance.PlayPump();
                }
                else if (ingredient.Id.StartsWith("cheong_"))
                {
                    AudioManager.Instance.PlayCheong();
                }
            }

            return added;
        }

        // 누르고 있는 동안 붓기 (SFR-047)
        bool Pour(float seconds)
        {
            if (!IsPour) return false;
            pouring = Station.Pour(ingredient, seconds);
            return pouring;
        }

        float Count() => Station.OnScale != null ? Station.OnScale.Contents.Get(ingredient.Id) : 0f;

        // ── 끌기 (청 숟가락, 티백) ──

        void BeginDrag(PointerEventData e)
        {
            if (activeTimer > 0 || steeping) return; // 앞 동작이 끝난 뒤에
            dragging = true;
            bool spoon = tool == Tool.Spoon;
            dragImage.sprite = spoon ? art != null && art.spoon != null ? art.spoon : spoonFull : teaBag;
            dragImage.rectTransform.sizeDelta = spoon ? spoonSize : teaBagSize;
            dragImage.rectTransform.pivot = spoon ? spoonPivot : teaBagPivot;
            dragImage.rectTransform.SetAsLastSibling();
            dragImage.enabled = true;
            Drag(e);
        }

        void Drag(PointerEventData e)
        {
            if (!dragging) return;
            var parent = (RectTransform)dragImage.rectTransform.parent;
            if (RectTransformUtility.ScreenPointToLocalPointInRectangle(parent, e.position, e.pressEventCamera, out var local))
                dragImage.rectTransform.anchoredPosition = local;
        }

        void EndDrag(PointerEventData e)
        {
            if (!dragging) return;
            dragging = false;
            dragImage.enabled = false;
            bool overCup = tool == Tool.Spoon
                ? PointerDragRelay.Over(cupImage.rectTransform, e, dragImage.rectTransform, spoonHead) // 손잡이 끝(마우스) 또는 숟가락 머리
                : RectTransformUtility.RectangleContainsScreenPoint(cupImage.rectTransform, e.position, e.pressEventCamera);
            if (!overCup) return; // 컵 밖: 그냥 돌아감

            if (tool == Tool.Spoon)
            {
                if (TryAdd()) activeTimer = spoonPourSeconds;
                return;
            }
            // 티백은 물이 담긴 컵에만 담근다
            var cup = Station.OnScale;
            if (cup.Contents.Get(RecipeKeys.HotWater) + cup.Contents.Get(RecipeKeys.ColdWater) <= 0)
            {
                Toast.Show(ToastMessage.WaterFirst);
                return;
            }
            steeping = true; // TryAdd 가 부르는 Refresh 에서 컵을 맑은 물 그림으로 두도록 먼저 켠다
            steepTime = 0;
            if (!TryAdd()) steeping = false;
            Refresh();
        }

        // ── 젓기 (ADR-0059) ──

        void BeginStir(PointerEventData e)
        {
            if (dragging || steeping || activeTimer > 0 || Station.OnScale == null || Station.OnScale.IsEmpty) return;
            stirring = true;
            stirReturning = false;
            stirAngle = stirNet = 0f;
            lastStirAngle = float.NaN;
            SetStirPointer(e);
        }

        void DragStir(PointerEventData e)
        {
            if (stirring) SetStirPointer(e);
        }

        void EndStir(PointerEventData e)
        {
            if (!stirring) return;
            stirring = false;
            stirReturning = true; // 음료에서 빼며 받침으로 부드럽게 돌아간다
            stirInLiquid = false;
        }

        void SetStirPointer(PointerEventData e)
        {
            if (RectTransformUtility.ScreenPointToLocalPointInRectangle((RectTransform)stirSpoon.parent, e.position, e.pressEventCamera, out var pointer))
                stirPointer = pointer;
        }

        // 받침 위에 눕힌 상태로 바로 되돌린다
        void ResetStirSpoon()
        {
            stirReturning = false;
            stirInLiquid = false;
            stirDepth = 0f;
            stirRot = stirRotVel = 0f;
            stirDipVel = Vector2.zero;
            stirDipPos = (Vector2)stirHome + stirDip;
            PlaceStirSpoon();
        }

        // 음료 면 타원 (스푼 부모 기준 중심, 반지름). 잔이 없으면 false
        bool StirLiquid(out Vector2 center, out Vector2 radius)
        {
            center = radius = Vector2.zero;
            var cup = Station.OnScale;
            if (cup == null) return false;
            var area = stirLiquidAreas[cup.Type == CupType.Plastic ? 1 : 0];
            var cupRt = cupImage.rectTransform;
            var layer = (RectTransform)stirSpoon.parent;
            var r = cupRt.rect;
            Vector2 min = layer.InverseTransformPoint(cupRt.TransformPoint(new Vector2(r.xMin + area.xMin * r.width, r.yMin + area.yMin * r.height)));
            Vector2 max = layer.InverseTransformPoint(cupRt.TransformPoint(new Vector2(r.xMin + area.xMax * r.width, r.yMin + area.yMax * r.height)));
            center = (min + max) / 2f;
            radius = (max - min) / 2f;
            return true;
        }

        void UpdateStir(float dt)
        {
            stirSpin = 0f;
            bool hasLiquid = StirLiquid(out var center, out var radius);
            var inner = radius * (1f - stirLiquidMargin);
            Vector2 target;
            float targetRot;
            if (stirring)
            {
                // 손잡이(stirGrip)가 커서에 오도록. 음료 면에 한 번 담기면 놓을 때까지 그 안에 갇힌다
                target = stirPointer + (Vector2)(Quaternion.Euler(0, 0, stirDragAngle) * (stirDip - stirGrip));
                var q = hasLiquid ? new Vector2((target.x - center.x) / inner.x, (target.y - center.y) / inner.y) : Vector2.positiveInfinity;
                if (!stirInLiquid && hasLiquid && q.sqrMagnitude <= 1f) stirInLiquid = true;
                if (stirInLiquid && q.sqrMagnitude > 1f)
                {
                    q.Normalize();
                    target = center + new Vector2(q.x * inner.x, q.y * inner.y);
                }
                // 미는 방향으로 손잡이가 조금 더 기운다 (머리는 음료 저항으로 뒤처짐)
                float lean = stirInLiquid ? Mathf.Clamp(-stirDipVel.x * stirLeanPerSpeed, -stirLeanMax, stirLeanMax) : 0f;
                targetRot = stirDragAngle + lean;
            }
            else if (stirReturning)
            {
                target = (Vector2)stirHome + stirDip;
                targetRot = 0f;
            }
            else return;

            stirDipPos = Vector2.SmoothDamp(stirDipPos, target, ref stirDipVel, stirInLiquid ? stirFollowInLiquidSeconds : stirFollowSeconds, Mathf.Infinity, dt);
            stirRot = Mathf.SmoothDampAngle(stirRot, targetRot, ref stirRotVel, stirTurnSeconds, Mathf.Infinity, dt);
            stirDepth = Mathf.MoveTowards(stirDepth, stirInLiquid ? 1f : 0f, dt / Mathf.Max(0.01f, stirDipSeconds));
            if (stirReturning && (stirDipPos - target).sqrMagnitude < 0.25f && Mathf.Abs(Mathf.DeltaAngle(stirRot, 0f)) < 0.5f)
            {
                ResetStirSpoon();
                return;
            }
            PlaceStirSpoon();

            // 음료 면 가운데를 도는 각도를 더한다 (가운데 근처는 각도가 튀므로 세지 않음)
            float turned = 0f;
            if (stirring && stirInLiquid && hasLiquid)
            {
                var n = new Vector2((stirDipPos.x - center.x) / inner.x, (stirDipPos.y - center.y) / inner.y); // 납작한 타원을 원으로 보정
                if (n.sqrMagnitude < 0.0625f) lastStirAngle = float.NaN;
                else
                {
                    float angle = Mathf.Atan2(n.y, n.x);
                    if (!float.IsNaN(lastStirAngle)) turned = Mathf.DeltaAngle(lastStirAngle * Mathf.Rad2Deg, angle * Mathf.Rad2Deg) * Mathf.Deg2Rad;
                    lastStirAngle = angle;
                    // 한 방향으로 돈 만큼만 센다: 앞뒤로 흔들면 상쇄되고, 반대로 돌면 그쪽으로 지금까지보다 더 돌아야 늘어난다 (2026-12-14 사용자 요청)
                    stirNet += turned;
                    stirAngle = Mathf.Max(stirAngle, Mathf.Abs(stirNet));
                }
                if (stirAngle >= GameBalance.Instance.StirTurns * Mathf.PI * 2f && !Station.OnScale.Stirred) Station.Stir();
            }
            else lastStirAngle = float.NaN;
            if (dt > 0f) stirSpin = turned / dt;
        }

        // 스푼을 지금 자세로 놓고, 음료 면 아래로 잠긴 부분을 잘라 낸다
        void PlaceStirSpoon()
        {
            var rot = Quaternion.Euler(0, 0, stirRot);
            Vector2 pos = stirDipPos - (Vector2)(rot * stirDip);
            stirSpoon.localRotation = rot;
            stirSpoon.localPosition = new Vector3(pos.x, pos.y, stirHome.z);

            var layer = (RectTransform)stirSpoon.parent;
            bool show = stirDepth > 0f;
            stirClip.padding = Vector4.zero;
            if (show)
            {
                // 담긴 깊이만큼 머리 끝에서 음료 면 닿는 자리까지 잘라 낸다.
                // RectMask2D 의 padding 은 창(1.3배 확대)이 아니라 캔버스 좌표 단위라 캔버스 기준으로 잰다
                var canvas = MaskCanvas();
                float cutY = canvas.InverseTransformPoint(stirSpoon.TransformPoint(Vector2.Lerp(stirTip, stirDip, stirDepth))).y;
                float bottomY = canvas.InverseTransformPoint(layer.TransformPoint(new Vector2(0f, layer.rect.yMin))).y;
                stirClip.padding = new Vector4(0, Mathf.Max(0f, cutY - bottomY), 0, 0);
            }
            if (stirRipple == null) return;
            stirRipple.enabled = show && stirRipple.sprite != null;
            if (!stirRipple.enabled) return;
            stirRipple.rectTransform.position = layer.TransformPoint(stirDipPos);
            stirRipple.color = new Color(1f, 1f, 1f, stirDepth);
        }

        // RectMask2D 가 자르는 영역을 계산하는 캔버스 (부모 중 맨 위 캔버스)
        Transform MaskCanvas()
        {
            if (stirMaskCanvas != null) return stirMaskCanvas;
            var canvases = stirClip.GetComponentsInParent<Canvas>(false);
            stirMaskCanvas = canvases.Length > 0 ? canvases[canvases.Length - 1].transform : stirClip.transform.root;
            return stirMaskCanvas;
        }

        // 음료 면 소용돌이: 젓는 속도만큼 진해지고 같은 방향으로 돈다
        void ShowSwirl(float dt)
        {
            // 빨라질 땐 금방 따라 돌고, 멈추면 천천히 잦아든다
            float follow = Mathf.Abs(stirSpin) > Mathf.Abs(swirlSpeed) ? 0.15f : stirSwirlFadeSeconds / 3f;
            swirlSpeed = Mathf.Lerp(swirlSpeed, stirSpin, 1f - Mathf.Exp(-dt / follow));
            var cup = Station.OnScale;
            var frames = cup != null && cup.Type == CupType.Plastic ? stirSwirlPlastic : stirSwirlCeramic;
            float alpha = Mathf.Clamp01(Mathf.Abs(swirlSpeed) / (stirSwirlFullTurnsPerSecond * Mathf.PI * 2f));
            bool show = cup != null && frames != null && frames.Length > 0 && alpha > 0.02f;
            stirSwirlImage.enabled = show;
            if (!show) return;
            swirlPhase = Mathf.Repeat(swirlPhase + swirlSpeed / (Mathf.PI * 2f) * dt, 1f); // 프레임 한 바퀴 = 음료 한 바퀴 (시계 반대 방향이 +)
            stirSwirlImage.sprite = frames[Mathf.Min(frames.Length - 1, (int)(swirlPhase * frames.Length))];
            stirSwirlImage.color = new Color(1f, 1f, 1f, alpha);
        }

        // 숟가락 붓기 줄기 위치 (도자기 잔, 플라스틱 컵)
        void PlaceSpoonStream(RectTransform rt, int type)
        {
            var r = cheongStreamRects[type];
            rt.anchoredPosition = new Vector2(r.x, -r.y);
            rt.sizeDelta = new Vector2(r.width, r.height);
        }

        void Update()
        {
            activeTimer -= Time.deltaTime;
            if (steeping)
            {
                var frames = Station.OnScale != null && Station.OnScale.Type == CupType.Plastic ? steepPlastic : steepCeramic;
                steepTime += Time.deltaTime;
                int frame = (int)(steepTime * steepFramesPerSecond);
                if (frame >= frames.Length)
                {
                    steeping = false;
                    Refresh(); // 우러난 컵 + 티백 덧그림으로
                }
                else steepImage.sprite = frames[frame];
            }
            steepImage.enabled = steeping;
            ShowTool();
            UpdateStir(Time.deltaTime);
            ShowSwirl(Time.deltaTime);
            ShowStir();

            if (AudioManager.Instance != null)
                AudioManager.Instance.SetWaterPouring(
                    IsPour && pouring,
                    this
                );

            pouring = false; // HoldButton 이 매 프레임 다시 켠다
        }

        void ShowStir()
        {
            var cup = Station.OnScale;
            float progress = cup == null ? -1f : stirring && !cup.Stirred ? Mathf.Clamp01(stirAngle / (GameBalance.Instance.StirTurns * Mathf.PI * 2f)) : cup.Stirred ? 1f : -1f;
            GaugeBar.Show(stirProgress, progress);
            if (stirHint != null && stirHint.activeSelf != stirring) stirHint.SetActive(stirring);
        }

        void ShowTool()
        {
            int t = (int)tool;
            bool timed = activeTimer > 0;
            // 도구 그림: 펌프 눌림, 숟가락이 빠진 병(끄는 중·붓는 중), 기울인 우유·탄산수·콜드브루
            bool active = tool switch
            {
                Tool.Pump => pumpHeld && pumpProgress >= 0.5f, // 절반 넘게 끌면 눌린 그림
                Tool.Spoon => dragging || timed,
                Tool.Milk or Tool.Soda or Tool.ColdBrew => pouring,
                _ => false,
            };
            var idle = art != null && art.idle != null ? art.idle : idleSprites[t];
            var pressed = art != null && art.active != null ? art.active : activeSprites[t];
            var sprite = active && pressed != null ? pressed : idle;
            if (toolImage.sprite != sprite) toolImage.sprite = sprite;
            bool stream = IsPour ? pouring : timed;
            bool powderFalls = stream && IsPowder;
            for (int i = 0; i < streams.Length; i++)
            {
                bool on = stream && !powderFalls && i == t;
                if (streams[i] != null && streams[i].activeSelf != on) streams[i].SetActive(on);
            }
            if (powderStream != null && powderStream.activeSelf != powderFalls) powderStream.SetActive(powderFalls);
            spoonPourImage.enabled = tool == Tool.Spoon && timed;
        }

        void Refresh()
        {
            if (!gameObject.activeSelf) return;
            var cup = Station.OnScale;
            if (cup == null) { Close(); return; } // 잔이 없으면 작업할 수 없음
            int type = cup.Type == CupType.Ceramic ? 0 : 1;
            // 담그는 동안은 맑은 물 그림 위에 담그기 덧그림을 보여 주고, 끝나면 우러난 컵 + 티백 덧그림
            if (cupContents != null) StationScreen.ShowCup(cupImage, cupContents, cup, cupSprites, steeping);
            else cupImage.sprite = steeping ? cupSprites[type * 3 + 1] : StationScreen.BigCupSprite(cup, cupSprites);
            bool hasTeaBag = cup.Contents.HasTeabag(GameBalance.Instance) && !steeping && cupContents == null; // 내용물 층이 있으면 그쪽이 티백을 그린다
            teaBagImage.enabled = hasTeaBag;
            if (hasTeaBag) teaBagImage.sprite = teaBagSprites[type];
            weightText.text = $"{Station.Weight:0}g";
            var heights = type == 0 ? ceramicStreamHeights : plasticStreamHeights;
            for (int i = 0; i < streams.Length; i++)
            {
                if (streams[i] == null) continue;
                var rt = (RectTransform)streams[i].transform;
                if (i == (int)Tool.Spoon) PlaceSpoonStream(rt, type);
                else rt.sizeDelta = new Vector2(rt.sizeDelta.x, heights[i]); // 위끝(출구) 고정
            }
            if (powderStream != null) PlaceSpoonStream((RectTransform)powderStream.transform, type);
        }
    }
}
