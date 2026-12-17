using System.Linq;
using CafeTime.Cafe;
using CafeTime.Core;
using CafeTime.UI;
using TMPro;
using UnityEditor;
using UnityEngine;
using UnityEngine.EventSystems;
using UnityEngine.InputSystem.UI;
using UnityEngine.UI;
using static CafeTime.EditorTools.BuilderUtil;

namespace CafeTime.EditorTools
{
    // Cafe 씬의 UI: 상시 HUD(SFR-013), 주문 내역·레시피북, 양손 칸(SFR-021), 안내 문구, 기기 화면 팝업들. CafeSceneBuilder 가 호출한다
    // 모든 창·버튼·고정 문구는 디자인 에셋 (docs/ART_STYLE.md 4장). 좌표는 1920x1080 기준, 부모 왼쪽 위 기준
    public static class CafeUiBuilder
    {
        const string Hud = "Assets/_Project/Art/UI/CafeHud";
        const string Pos = "Assets/_Project/Art/UI/Pos";
        // 메뉴 그림 (포스기 카드 = 손 칸·픽업대의 완성 음료): 음료는 판정 결과 완성품 그림 재사용.
        // hot = HOT 그림, ice = ICE 또는 온도 없는 메뉴 그림 (한쪽만 있으면 null). 포스기에서 HOT/ICE 를 바꾸면 카드 그림도 바뀐다.
        // 표에 없는 메뉴(신규 베이커리 등)는 ItemIcons 기본 아이콘
        const string Result = "Assets/_Project/Art/UI/DrinkResult";
        internal static readonly (string id, string hot, string ice)[] MenuPictures =
        {
            ("americano", $"{Result}/AmericanoHot", $"{Result}/AmericanoIce"),
            ("cafe_latte", $"{Result}/LatteHot", $"{Result}/LatteIce"),
            ("vanilla_latte", $"{Result}/VanillaLatteHot", $"{Result}/VanillaLatteIce"),
            ("hazelnut_latte", $"{Result}/HazelnutLatteHot", $"{Result}/HazelnutLatteIce"),
            ("caramel_macchiato", $"{Result}/CaramelHot", $"{Result}/CaramelIce"),
            ("cafe_mocha", $"{Result}/MochaHot", $"{Result}/MochaIce"),
            ("cappuccino", $"{Result}/CappuccinoHot", $"{Result}/CappuccinoIce"),
            ("cold_brew", $"{Result}/ColdBrewHot", $"{Result}/ColdBrewIce"),
            ("cold_brew_latte", $"{Result}/ColdBrewLatteHot", $"{Result}/ColdBrewLatteIce"),
            ("strawberry_latte", null, $"{Result}/StrawberryLatteIce"), ("chocolate_latte", null, $"{Result}/ChocoLatteIce"),
            ("matcha_latte", null, $"{Result}/MatchaLatteIce"),
            ("grapefruit_ade", null, $"{Result}/AdeGrapefruit"), ("blue_lemon_ade", null, $"{Result}/AdeBlueLemon"),
            ("yuja_tea", $"{Result}/YujaTeaHot", null), ("grapefruit_tea", $"{Result}/GrapefruitTeaHot", null),
            ("chamomile", $"{Result}/TeaHot", null), ("earl_grey", $"{Result}/TeaHot", null),
            ("strawberry_smoothie", null, $"{Result}/SmoothieStrawberry"), ("mango_smoothie", null, $"{Result}/SmoothieMango"),
            ("hallabong_smoothie", null, $"{Result}/SmoothieHallabong"), ("melon_smoothie", null, $"{Result}/SmoothieMelon"),
            ("cookie_shake", null, $"{Result}/CookieShake"), ("milk_shake", null, $"{Result}/MilkShake"),
            // 구간 테마 메뉴 (ADR-0078)
            ("night_boost_latte", null, $"{Result}/NightBoostLatteIce"), ("meeting_cinnamon_mocha", $"{Result}/MeetingCinnamonMochaHot", null),
            ("potion_ade", null, $"{Result}/PotionAde"), ("gunpowder_tonic", null, $"{Result}/GunpowderTonicIce"),
            // 베이커리는 따로 그림을 두지 않고 재료 아이콘(다른 빵과 같은 화풍, 접시 없음)을 쓴다 (2026-11-17 사용자 요청)
        };

        // 메뉴 그림 한 장 불러오기. 표에서 비운 칸(null)은 경고 없이 null
        internal static Sprite LoadMenuPicture(string path) => path == null ? null : LoadSprite($"{path}.png");

        const string Stations = "Assets/_Project/Art/UI/Stations";
        const string OpenPrep = "Assets/_Project/Art/UI/OpenPrep";
        const string Settlement = "Assets/_Project/Art/UI/Settlement";
        const string CloseIcon = "Assets/_Project/Art/UI/Settings/Close.png"; // 모든 창 공용 닫기 (크림 도트 X, 2026-12-07 사용자 요청으로 통일)
        const string EventArt = "Assets/_Project/Art/UI/EventDialog"; // 이벤트 대화창 틀·리본·초상화 배경
        const string GroupOrderArt = "Assets/_Project/Art/UI/GroupOrder"; // 단체 주문 이벤트 (ADR-0042)
        const string ComplaintArt = "Assets/_Project/Art/UI/Complaint"; // 진상 손님 대응 버튼 (ADR-0058)

        public class Screens
        {
            public PosScreen Pos;
            public PickupScreen Pickup;
            public CupShelfScreen CupShelf;
            public CafeTime.UI.Popup Espresso;
            public IceMakerScreen IceMaker;
            public WaterScreen Water;
            public DrinkRoomScreen DrinkRoom;
            public ShakeRoomScreen ShakeRoom;
            public TrayReturnScreen TrayReturn;
            public DishwashScreen Dishwash;
            public PauseMenu Pause;
            public EventDialog Dialog;
            public StaffDrinkHud StaffDrinks;
        }

        public static Screens Build(CafeSceneBuilder.Managers managers)
        {
            if (CafeSceneBuilder.Theme != "") PrepareSprites(Hud + CafeSceneBuilder.Theme); // 구간 테마 HUD (ADR-0083)
            foreach (var folder in new[] { Hud, OpenPrep, Settlement, GroupOrderArt, ComplaintArt, EventArt }) PrepareSprites(folder);
            // 기기 작업 창은 도트가 아닌 일러스트라 부드럽게 표시한다 (docs/ART_STYLE.md 1장)
            foreach (var folder in new[] { Pos, Stations }) PrepareSprites(folder, FilterMode.Bilinear);
            foreach (var file in new[] { "OptionNormal", "OptionSelected" }) // 너비가 다른 요청사항 버튼의 둥근 모서리 유지
                if (AssetImporter.GetAtPath($"{Pos}/{file}.png") is TextureImporter optionImporter)
                {
                    optionImporter.spriteBorder = new Vector4(28, 28, 28, 28);
                    optionImporter.SaveAndReimport();
                }
            StationUiBuilder.PrepareAll();
            PrepareBook(); // 주문 내역·레시피북 그림 (픽업대도 '주문이 없습니다' 라벨을 같이 씀)
            new GameObject("EventSystem", typeof(EventSystem), typeof(InputSystemUIInputModule));

            // 기기 화면 아래, HUD(주문 내역 버튼·양손 칸·안내)는 기기 화면 위에 그린다 → 픽업대 화면에서 손 칸을 끌고 주문 내역을 열 수 있음
            var main = NewCanvas("Canvas", 0);
            var overlay = NewCanvas("HudCanvas", 10);

            var hud = BuildStatus(main);
            var screens = new Screens
            {
                CupShelf = StationUiBuilder.BuildCupShelf(main),
                Espresso = StationUiBuilder.BuildEspresso(main, managers.Business.GetComponent<CafeTime.EspressoShot.EspressoMachine>()),
                IceMaker = StationUiBuilder.BuildIceMaker(main),
                Water = StationUiBuilder.BuildWater(main),
                DrinkRoom = StationUiBuilder.BuildDrinkRoom(main),
                ShakeRoom = StationUiBuilder.BuildShakeRoom(main),
                TrayReturn = StationUiBuilder.BuildTrayReturn(main, GameBalance.Instance.MaxTrayReturnSlots),
                Dishwash = StationUiBuilder.BuildDishwash(main),
                Pickup = BuildPickup(main),
            };
            var receipt = BuildReceipt(main);
            screens.Pos = BuildPos(main, receipt);
            receipt.transform.SetAsLastSibling();
            screens.StaffDrinks = BuildStaffDrinks(main);

            var hands = BuildHands(overlay);
            var posSo = new SerializedObject(screens.Pos);
            SetArray(posSo, "hideWhileOpen", new Object[] { hands.gameObject }); // 주문 채팅이 양손 칸 자리를 쓴다
            posSo.ApplyModifiedPropertiesWithoutUndo();
            BuildOrderBook(overlay, hud, screens.Pickup); // 모달 창이 양손 칸 위에 뜨도록 그 뒤에 만든다
            BuildToast(overlay);
            var banner = Centered("ClosedBanner", overlay, 0, 100, 900, 220);
            AddImage(banner, LoadSprite($"{Hud}/BannerClosed.png"), Cream);
            screens.Dialog = BuildEventDialog(overlay); // 영업 중 이벤트 대화창은 기기 화면·HUD 위 (SFR-008)
            screens.Pause = StationUiBuilder.BuildPause(overlay); // HUD 위
            TutorialOverlayBuilder.Create(overlay); // 연습 튜토리얼 안내 패널, HUD 아래 (ADR-0067)

            var day = new SerializedObject(managers.Day);
            Set(day, "clock", managers.Clock);
            Set(day, "customers", managers.Customers);
            Set(day, "closedBanner", banner.gameObject);
            day.ApplyModifiedPropertiesWithoutUndo();
            return screens;
        }

        static Transform NewCanvas(string name, int order)
        {
            var go = new GameObject(name, typeof(Canvas), typeof(CanvasScaler), typeof(GraphicRaycaster));
            var canvas = go.GetComponent<Canvas>();
            canvas.renderMode = RenderMode.ScreenSpaceOverlay;
            canvas.sortingOrder = order;
            var scaler = go.GetComponent<CanvasScaler>();
            scaler.uiScaleMode = CanvasScaler.ScaleMode.ScaleWithScreenSize;
            scaler.referenceResolution = new Vector2(1920, 1080);
            scaler.screenMatchMode = CanvasScaler.ScreenMatchMode.Expand; // 16:10 등에서도 UI 전체가 화면 안에 (2026-12-10)
            return go.transform;
        }

        // ───────── 상시 HUD (SFR-013) ─────────

        static CafeHud BuildStatus(Transform canvas)
        {
            var hud = canvas.gameObject.AddComponent<CafeHud>();
            var so = new SerializedObject(hud);

            // SFR-013: 첫 줄은 DAY·시각·소지금, 둘째 줄은 평판. 두 줄을 프레임 안쪽으로 모은다.
            var statusBar = CafeSceneBuilder.Themed(Hud, "StatusBar"); // 구간 테마 색 (ADR-0083)
            // 위 PrepareSprites 가 원래 그림까지 도트 설정으로 되돌리므로, 테마 씬에서도 원래 그림을 함께 맞춘다
            foreach (var path in new[] { $"{Hud}/StatusBar.png", statusBar })
            {
                if (!(AssetImporter.GetAtPath(path) is TextureImporter statusImporter)) continue;
                statusImporter.spriteBorder = new Vector4(80, 64, 80, 64);
                statusImporter.filterMode = FilterMode.Bilinear; // 부드러운 일러스트 (2026-12-09, docs/ART_STYLE.md 1장)
                statusImporter.SaveAndReimport();
            }
            var bar = TopLeft("StatusBar", canvas, 20, 20, 640, 120);
            var frame = AddImage(bar, LoadSprite(statusBar), new Color32(0x90, 0x47, 0x1B, 0xFF));
            frame.type = Image.Type.Sliced;
            frame.pixelsPerUnitMultiplier = 2f;
            var dayImage = AddImage(TopLeft("Day", bar, 36, 16, 144, 52), null, Color.clear);
            dayImage.preserveAspect = true;
            Set(so, "dayImage", dayImage);
            SetArray(so, "daySprites", Enumerable.Range(1, GameBalance.TotalDays).Select(d => (Object)LoadSprite($"{Hud}/Day{d}.png")).ToArray());
            Set(so, "dayText", AddText(TopLeft("DayText", bar, 40, 16, 140, 52), "DAY 1", 26, Cream, TextAlignmentOptions.Left));
            Set(so, "clockText", AddText(TopLeft("Clock", bar, 190, 16, 130, 52), "09:00", 25, Cream, TextAlignmentOptions.Left));
            AddImage(TopLeft("Coin", bar, 318, 18, 48, 48), LoadSprite($"{Hud}/Coin.png"), Cream).preserveAspect = true;
            Set(so, "moneyText", AddText(TopLeft("Money", bar, 374, 16, 230, 52), "0원", 28, Cream, TextAlignmentOptions.Left));
            Label(bar, "ReputationLabel", LoadSprite($"{Hud}/LabelReputation.png"), 36, 78, PivotLeft, 0.4f);
            var starFull = LoadSprite($"{Settlement}/Star.png");
            var stars = new Object[5];
            for (int i = 0; i < stars.Length; i++)
                stars[i] = AddImage(TopLeft($"Star {i + 1}", bar, 110 + i * 29, 63, 30, 30), starFull, Cream); // 별 간격 34 → 29
            SetArray(so, "stars", stars);
            Set(so, "reputationText", AddText(TopLeft("Reputation", bar, 110 + 5 * 29 + 8, 54, 80, 48), "3.0", 26, Cream, TextAlignmentOptions.Left));
            Set(so, "starFull", starFull);
            Set(so, "starEmpty", LoadSprite($"{Settlement}/StarEmpty.png"));

            // 주요 재료 재고(원두, 우유)는 HUD 에 표시하지 않는다 (ADR-0023)
            so.ApplyModifiedPropertiesWithoutUndo();
            return hud;
        }

        // 음료 담당 알바생의 제작 현황: 화면 왼쪽 위 상태 바 아래 (2026-12-17 사용자 요청). 틀은 상태 바와 같은 그림
        static StaffDrinkHud BuildStaffDrinks(Transform canvas)
        {
            var root = NewUI("StaffDrinkHud", canvas);
            Stretch(root);
            root.SetAsFirstSibling(); // 기기 화면보다 아래
            var hud = root.gameObject.AddComponent<StaffDrinkHud>();
            var panel = NewUI("Panel", root);
            panel.anchorMin = panel.anchorMax = panel.pivot = new Vector2(0, 1); // 왼쪽 위, 상태 바(y 20~140) 바로 아래
            panel.anchoredPosition = new Vector2(20, -150);
            panel.sizeDelta = new Vector2(380, 166);
            var frame = AddImage(panel, LoadSprite(CafeSceneBuilder.Themed(Hud, "StatusBar")), new Color32(0x90, 0x47, 0x1B, 0xFF));
            frame.type = Image.Type.Sliced;
            frame.pixelsPerUnitMultiplier = 2f;
            var so = new SerializedObject(hud);
            Set(so, "panel", panel.gameObject);
            Set(so, "staffText", AddText(TopLeft("Staff", panel, 116, 25, 232, 28), "", 19, Cream, TextAlignmentOptions.Left));
            var drink = AddText(TopLeft("Drink", panel, 116, 53, 232, 30), "", 24, Cream, TextAlignmentOptions.Left);
            drink.enableAutoSizing = true; // 긴 메뉴 이름은 줄여서 한 줄에
            drink.fontSizeMin = 15;
            drink.fontSizeMax = 24;
            Set(so, "drinkText", drink);
            Set(so, "detailText", AddText(TopLeft("Detail", panel, 116, 83, 232, 24), "", 18, Cream, TextAlignmentOptions.Left));
            var icon = AddImage(TopLeft("Icon", panel, 32, 34, 74, 98), null, Color.clear);
            icon.preserveAspect = true;
            icon.raycastTarget = false;
            Set(so, "icon", icon);
            Set(so, "fill", StationUiBuilder.Progress(panel, "Gauge", 116, 115, 226));
            so.ApplyModifiedPropertiesWithoutUndo();
            panel.gameObject.SetActive(false); // 고용한 날에만 켠다
            return hud;
        }

        // ───────── 주문 내역·레시피북 (SFR-013, SFR-051, SFR-056) ─────────
        // HUD 오른쪽 위 버튼 2개 + 각각 여는 모달 창. 그림은 Art/UI/OrderBook (도트, Generation.md)

        const string Book = "Assets/_Project/Art/UI/OrderBook";
        const string ItemIconFolder = "Assets/_Project/Art/Icons/Items";

        // 9-slice 테두리 (원본 px, 왼·아래·오른·위). 크기가 바뀌는 그림만
        static readonly (string file, Vector4 border)[] BookBorders =
        {
            ("Receipt", new Vector4(16, 60, 16, 90)),
            ("MenuItem", new Vector4(64, 0, 64, 0)), // 양 끝 둥근 모서리 전체
            ("MenuItemSelected", new Vector4(64, 0, 64, 0)),
            ("TabOn", new Vector4(40, 40, 40, 40)),
            ("TabOff", new Vector4(40, 40, 40, 40)),
            ("RecipeCard", new Vector4(64, 64, 64, 64)),
        };

        static Sprite B(string name) => LoadSprite($"{Book}/{name}.png");

        static void PrepareBook()
        {
            PrepareSprites(Book);
            // 주문 내역·레시피 버튼과 배지는 현대적인 부드러운 일러스트라 Bilinear (2026-11-17 사용자 요청, docs/ART_STYLE.md 1장)
            // 창·메뉴 항목·탭도 부드러운 일러스트로 바뀌었다 (2026-12-09)
            foreach (var file in new[] { "OrdersButton", "RecipeButton", "Badge", "ModalPanel", "MenuItem", "MenuItemSelected", "TabOn", "TabOff" })
            {
                if (!(AssetImporter.GetAtPath($"{Book}/{file}.png") is TextureImporter importer) || importer.filterMode == FilterMode.Bilinear) continue;
                importer.filterMode = FilterMode.Bilinear;
                importer.SaveAndReimport();
            }
            foreach (var (file, border) in BookBorders)
            {
                if (!(AssetImporter.GetAtPath($"{Book}/{file}.png") is TextureImporter importer)) continue;
                importer.spriteBorder = border;
                importer.SaveAndReimport();
            }
        }

        // 2배 크기로 그린 9-slice 그림을 화면에 절반 크기 테두리로 표시
        static Image Sliced(RectTransform rt, Sprite sprite, bool raycast = false)
        {
            var image = AddImage(rt, sprite, Cream, raycast);
            image.type = Image.Type.Sliced;
            if (sprite != null) image.pixelsPerUnitMultiplier = 2f;
            return image;
        }

        static void BuildOrderBook(Transform overlay, CafeHud hud, PickupScreen pickup)
        {
            var so = new SerializedObject(hud);

            // 큰 아이콘 + 글자 그림 버튼 (460x248 그림을 절반 크기로, 2026-11-17 사용자 요청)
            var ordersButton = AddButton(TopLeft("OrdersButton", overlay, 1428, 16, 230, 124), B("OrdersButton"), Cream);
            var recipeButton = AddButton(TopLeft("RecipeButton", overlay, 1672, 16, 230, 124), B("RecipeButton"), Cream);
            KeyTag(ordersButton.transform, "{Orders}"); // 단축키 (ADR-0085)
            KeyTag(recipeButton.transform, "{Recipe}");
            var badge = TopLeft("Badge", ordersButton.transform, 190, -8, 48, 48);
            AddImage(badge, B("Badge"), DarkCoffee);
            Set(so, "orderCountText", StretchText(badge, "Count", "0", 24, Cream));
            Set(so, "orderBadge", badge.gameObject);
            Set(so, "ordersButton", ordersButton);
            Set(so, "recipeButton", recipeButton);
            Set(so, "ordersScreen", BuildOrdersScreen(overlay, pickup));
            Set(so, "recipeScreen", BuildRecipeBook(overlay));
            so.ApplyModifiedPropertiesWithoutUndo();
        }

        // HUD 버튼 왼쪽 위의 작은 키캡
        static void KeyTag(Transform button, string key)
        {
            var tag = TopLeft("KeyTag", button, 10, 10, 58, 34);
            var cap = AddImage(tag, SettingsPopupBuilder.KeyCapSprite(), Cream);
            cap.type = Image.Type.Sliced;
            cap.pixelsPerUnitMultiplier = 1.6f;
            var text = AddText(TopLeft("Key", tag, 5, 0, 48, 30), "", 20, DarkCoffee);
            text.enableAutoSizing = true;
            text.fontSizeMin = 10;
            text.fontSizeMax = 20;
            AddKeyHint(text, key);
        }

        static Button BookClose(RectTransform window) =>
            AddButton(TopLeft("CloseButton", window, 1400 - 100, 36, 64, 64), LoadSprite(CloseIcon), Cream);

        static OrdersScreen BuildOrdersScreen(Transform overlay, PickupScreen pickup)
        {
            var (popup, window) = Window<OrdersScreen>(overlay, "OrdersScreen", B("ModalPanel"), 1400, 800);
            SetClose(popup, BookClose(window));
            Label(window, "Title", B("TitleOrders"), 700, 72, PivotCenter, 0.7f);
            var empty = Label(window, "Empty", B("EmptyOrders"), 700, 420, PivotCenter, 0.6f);

            // 영수증은 가로로 나란히 배치하고, 긴 주문은 두 축으로 끌어 확인한다
            var scroll = TopLeft("Receipts", window, 60, 130, 1280, 620);
            scroll.gameObject.AddComponent<Image>().color = Color.clear; // 빈 곳에서도 휠이 먹도록
            scroll.gameObject.AddComponent<RectMask2D>();
            var content = NewUI("Content", scroll);
            content.anchorMin = content.anchorMax = content.pivot = new Vector2(0, 1);
            content.anchoredPosition = Vector2.zero;
            content.sizeDelta = new Vector2(0, 620);
            var row = content.gameObject.AddComponent<HorizontalLayoutGroup>();
            row.spacing = 28;
            row.padding = new RectOffset(0, 0, 8, 0);
            row.childAlignment = TextAnchor.UpperLeft;
            row.childControlWidth = true;
            row.childControlHeight = false; // 각 영수증의 ContentSizeFitter가 높이를 결정한다
            row.childForceExpandWidth = row.childForceExpandHeight = false;
            var fitter = content.gameObject.AddComponent<ContentSizeFitter>();
            fitter.horizontalFit = ContentSizeFitter.FitMode.PreferredSize;
            fitter.verticalFit = ContentSizeFitter.FitMode.PreferredSize;
            var scrollRect = scroll.gameObject.AddComponent<ScrollRect>();
            scrollRect.content = content;
            scrollRect.viewport = scroll;
            scrollRect.horizontal = true;
            scrollRect.vertical = true; // 긴 주문은 세로로도 끌어 모든 품목을 확인한다
            scrollRect.movementType = ScrollRect.MovementType.Clamped;
            scrollRect.inertia = false;
            scrollRect.scrollSensitivity = 40;

            var so = new SerializedObject(popup);
            Set(so, "ticketContainer", content);
            Set(so, "ticketTemplate", ReceiptTemplate(content));
            Set(so, "emptyLabel", empty.gameObject);
            Set(so, "pickup", pickup);
            so.ApplyModifiedPropertiesWithoutUndo();
            return popup;
        }

        // 흰 감열지 영수증: 결제 품목 전체를 표시하고 높이는 메뉴 줄 수에 맞춰 늘어난다 (SFR-013)
        static TicketView ReceiptTemplate(Transform parent)
        {
            // 위아래 톱니는 고정하고 가운데 종이만 늘린다 (SFR-013)
            var paperPath = $"{Book}/ThermalReceipt.png";
            if (AssetImporter.GetAtPath(paperPath) is TextureImporter importer)
            {
                importer.spriteBorder = new Vector4(32, 40, 32, 40);
                importer.SaveAndReimport();
            }
            var rt = NewUI("Ticket", parent);
            rt.pivot = new Vector2(0.5f, 1);
            rt.sizeDelta = new Vector2(360, 0);
            var paper = AddImage(rt, B("ThermalReceipt"), Cream);
            paper.type = Image.Type.Sliced;
            paper.pixelsPerUnitMultiplier = paper.sprite != null ? paper.sprite.rect.width / 360f : 1;
            rt.gameObject.AddComponent<LayoutElement>().preferredWidth = 360;
            rt.gameObject.AddComponent<ContentSizeFitter>().verticalFit = ContentSizeFitter.FitMode.PreferredSize;
            var column = rt.gameObject.AddComponent<VerticalLayoutGroup>();
            column.padding = new RectOffset(28, 28, 30, 30);
            column.spacing = 12;
            column.childControlWidth = column.childControlHeight = true;
            column.childForceExpandWidth = true;
            column.childForceExpandHeight = false;

            var view = rt.gameObject.AddComponent<TicketView>();
            var so = new SerializedObject(view);
            // 보스 주문은 버건디 머리띠가 있는 전용 종이로 바꾼다 (ADR-0081)
            Set(so, "paper", paper);
            Set(so, "normalPaper", paper.sprite);
            Set(so, "bossPaper", BossUiBuilder.ReceiptPaper());
            var boss = AddText(NewUI("BossOrder", rt), "", 24, Cream);
            boss.gameObject.AddComponent<LayoutElement>().preferredHeight = 40; // 종이 머리띠(y 20~74) 안
            boss.gameObject.SetActive(false);
            Set(so, "bossText", boss);
            var shop = NewUI("ShopName", rt);
            AddImage(shop, B("ReceiptShopName"), Cream).preserveAspect = true;
            shop.gameObject.AddComponent<LayoutElement>().preferredHeight = 38;
            Set(so, "numberText", AddText(NewUI("Number", rt), "#1", 26, DarkCoffee));
            GroupRow(so, rt);
            var header = NewUI("Columns", rt);
            AddImage(header, B("ReceiptColumns"), Cream).preserveAspect = true;
            header.gameObject.AddComponent<LayoutElement>().preferredHeight = 26;
            var topDivider = NewUI("TopDivider", rt);
            AddImage(topDivider, B("ReceiptDivider"), TextBrown);
            topDivider.gameObject.AddComponent<LayoutElement>().preferredHeight = 3;
            var lines = AddText(NewUI("Lines", rt), "", 20, TextBrown, TextAlignmentOptions.TopLeft);
            lines.textWrappingMode = TextWrappingModes.Normal;
            lines.richText = true;
            Set(so, "linesText", lines);
            var divider = NewUI("Divider", rt);
            AddImage(divider, B("ReceiptDivider"), TextBrown);
            divider.gameObject.AddComponent<LayoutElement>().preferredHeight = 3;
            Set(so, "totalText", ReceiptRow(rt, "Total", B("LabelTotal")));
            Set(so, "pickupText", ReceiptRow(rt, "Pickup", B("LabelPickup")));
            Set(so, "statusText", AddText(NewUI("Status", rt), "", 20, TextBrown));
            so.ApplyModifiedPropertiesWithoutUndo();
            rt.gameObject.SetActive(false);
            return view;
        }

        // 단체 주문 줄 (ADR-0042): '단체 주문' 글자 이미지 + 마감 시각. 단체 주문일 때만 켜진다
        static void GroupRow(SerializedObject so, Transform parent)
        {
            var deadline = ReceiptRow(parent, "GroupOrder", LoadSprite($"{GroupOrderArt}/LabelGroupOrder.png"));
            var row = deadline.transform.parent.gameObject;
            row.SetActive(false);
            Set(so, "groupRow", row);
            Set(so, "deadlineText", deadline);
        }

        // ───────── 영업 중 이벤트 대화창 (SFR-008, 009, ADR-0042) ─────────
        // 이벤트 종류마다 제목 리본·초상화 배경이 다르고, 마지막 대사 뒤 수락/거절 버튼 (Art/UI/GroupOrder)
        // 또는 진상 손님 대응 버튼 셋 (Art/UI/Complaint, ADR-0058). 좌표는 Art/UI/EventDialog/Generation.md 와 같다

        static EventDialog BuildEventDialog(Transform overlay)
        {
            Sprite Art(string name) => LoadSprite($"{EventArt}/{name}.png");
            var (popup, window) = Window<EventDialog>(overlay, "EventDialog", Art("Panel"), 1200, 560, 0, 1f, 0.55f);
            var so = new SerializedObject(popup);
            Set(so, "window", window);
            var ribbon = TopLeft("Ribbon", window, 280, -40, 640, 112);
            Set(so, "ribbon", AddImage(ribbon, Art("RibbonGroupOrder"), Cream));
            Set(so, "titleText", AddText(TopLeft("Title", ribbon, 160, 16, 430, 72), "", 44, Cream));
            Set(so, "card", AddImage(TopLeft("Card", window, 56, 84, 320, 400), Art("CardGroupOrder"), Cream));
            // 초상화마다 옷 아래 끝이 달라 카드 테두리(14px) 안쪽에서 잘라 보여 준다
            var frame = TopLeft("PortraitFrame", window, 70, 98, 292, 372);
            frame.gameObject.AddComponent<RectMask2D>();
            var portrait = AddImage(TopLeft("Portrait", frame, -14, 65, 320, 320), null, Color.clear);
            portrait.preserveAspect = true;
            Set(so, "portrait", portrait);
            var nameTag = TopLeft("NameTag", window, 408, 92, 300, 56);
            AddImage(nameTag, Art("NameTag"), DarkCoffee);
            Set(so, "speakerText", AddText(TopLeft("Speaker", nameTag, 16, 6, 268, 44), "", 28, Cream));
            AddImage(TopLeft("SpeechBubble", window, 408, 160, 728, 200), Art("SpeechBubble"), Cream);
            var dialogue = AddText(TopLeft("Dialogue", window, 440, 184, 664, 152), "", 28, TextBrown, TextAlignmentOptions.TopLeft);
            dialogue.textWrappingMode = TextWrappingModes.Normal;
            dialogue.enableAutoSizing = true; // 단체 주문은 메뉴가 많으면 대사가 길어진다
            dialogue.fontSizeMin = 20;
            dialogue.fontSizeMax = 28;
            Set(so, "dialogueText", dialogue);
            var arrow = TopLeft("NextArrow", window, 1076, 322, 32, 24);
            AddImage(arrow, Art("NextArrow"), TextBrown);
            Set(so, "nextArrow", arrow);
            foreach (var (field, prefix) in new[] { ("ribbons", "Ribbon"), ("cards", "Card") }) // DailyEvent 순서. None 은 비움
                SetArray(so, field, System.Enum.GetNames(typeof(DailyEvent))
                    .Select(n => n == nameof(DailyEvent.None) ? null : (Object)Art(prefix + n)).ToArray());

            var choices = TopLeft("Choices", window, 408, 384, 728, 118);
            Set(so, "choicePanel", choices.gameObject);
            Set(so, "acceptButton", AddButton(TopLeft("AcceptButton", choices, 32, 0, 320, 118), LoadSprite($"{GroupOrderArt}/AcceptButton.png"), Cream));
            Set(so, "declineButton", AddButton(TopLeft("DeclineButton", choices, 376, 0, 320, 118), LoadSprite($"{GroupOrderArt}/DeclineButton.png"), Cream));
            choices.gameObject.SetActive(false);

            // 진상 손님 대응 선택지 셋: 다시 만들기 / 사과하기 / 거절하기 (ADR-0058). 수락/거절과 같은 자리에 겹쳐 두고 대화마다 하나만 켠다
            var three = TopLeft("ThreeChoices", window, 408, 398, 728, 89);
            Set(so, "threeChoicePanel", three.gameObject);
            var names = new[] { "Remake", "Apologize", "Refuse" };
            SetArray(so, "threeChoiceButtons", names.Select((n, i) =>
                (Object)AddButton(TopLeft($"{n}Button", three, 4 + i * 240, 0, 240, 89), LoadSprite($"{ComplaintArt}/{n}Button.png"), Cream)).ToArray());
            three.gameObject.SetActive(false);
            so.ApplyModifiedPropertiesWithoutUndo();
            return popup;
        }

        // 영수증 아래 줄: 왼쪽 글자 이미지(합계·픽업대) + 오른쪽 값
        static TextMeshProUGUI ReceiptRow(Transform receipt, string name, Sprite label)
        {
            var row = NewUI(name, receipt);
            row.gameObject.AddComponent<LayoutElement>().preferredHeight = 30;
            var layout = row.gameObject.AddComponent<HorizontalLayoutGroup>();
            layout.childAlignment = TextAnchor.MiddleLeft;
            layout.childControlWidth = layout.childControlHeight = true;
            layout.childForceExpandWidth = layout.childForceExpandHeight = false;

            var labelRt = NewUI("Label", row);
            var image = labelRt.gameObject.AddComponent<Image>();
            image.sprite = label;
            image.preserveAspect = true;
            image.raycastTarget = false;
            var size = labelRt.gameObject.AddComponent<LayoutElement>();
            size.preferredHeight = 26;
            size.preferredWidth = label != null ? label.rect.width * 26 / label.rect.height : 60;

            var value = AddText(NewUI("Value", row), "", 22, DarkCoffee, TextAlignmentOptions.Right);
            value.gameObject.AddComponent<LayoutElement>().flexibleWidth = 1;
            return value;
        }

        static RecipeBookScreen BuildRecipeBook(Transform overlay)
        {
            var (popup, window) = Window<RecipeBookScreen>(overlay, "RecipeBookScreen", B("ModalPanel"), 1400, 800);
            SetClose(popup, BookClose(window));
            Label(window, "Title", B("TitleRecipe"), 700, 72, PivotCenter, 0.7f);
            var so = new SerializedObject(popup);

            // 왼쪽 분류 탭: 긴 스무디·쉐이크 이름에 폭을 더 배정한다 (SFR-051)
            var labels = new[] { "LabelCoffee", "LabelBeverage", "LabelSmoothieShake" };
            var widths = new[] { 82f, 82f, 176f }; // 간격 8px 두 개와 합쳐 목록 폭 356px
            var tabs = new Object[labels.Length];
            float tabX = 60;
            for (int i = 0; i < labels.Length; i++)
            {
                var tab = AddButton(TopLeft($"Tab {labels[i]}", window, tabX, 140, widths[i], 52), B("TabOff"), Cream);
                // 폭이 다른 탭에서도 둥근 모서리가 찌그러지지 않게 9-slice (그림 높이 124px → 화면 52px)
                var tabImage = tab.GetComponent<Image>();
                tabImage.type = Image.Type.Sliced;
                tabImage.pixelsPerUnitMultiplier = 124f / 52f;
                CenterLabel(tab.transform, "Label", B(labels[i]));
                tabs[i] = tab;
                tabX += widths[i] + 8;
            }
            SetArray(so, "tabs", tabs);
            Set(so, "tabOn", B("TabOn"));
            Set(so, "tabOff", B("TabOff"));

            // 왼쪽 메뉴 목록: 커피 12개도 창 안에 모두 표시한다 (ADR-0078)
            var list = TopLeft("Menus", window, 60, 212, 356, 536);
            var column = list.gameObject.AddComponent<VerticalLayoutGroup>();
            column.spacing = 4;
            column.childControlWidth = column.childControlHeight = true;
            column.childForceExpandWidth = true;
            column.childForceExpandHeight = false;
            var item = NewUI("Menu", list);
            // 둥근 끝이 높이에 맞는 비율로 보이게 (그림 높이 128px → 화면 49px)
            Sliced(item, B("MenuItem"), true).pixelsPerUnitMultiplier = 128f / 40f;
            item.gameObject.AddComponent<LayoutElement>().preferredHeight = 40;
            var itemButton = item.gameObject.AddComponent<Button>();
            var itemText = NewUI("Name", item);
            Stretch(itemText);
            itemText.offsetMin = new Vector2(44, 0); // 선택 화살표 자리
            itemText.offsetMax = new Vector2(-12, 0);
            AddText(itemText, "", 22, DarkCoffee, TextAlignmentOptions.Left);
            // 잠긴 메뉴 자물쇠 (RecipeBookScreen 이 "Lock" 이름으로 찾음, ADR-0078)
            var itemLock = AddImage(NewUI("Lock", item), LoadSprite($"{Pos}/LockIcon.png"), Color.white);
            var lockRect = itemLock.rectTransform;
            lockRect.anchorMin = lockRect.anchorMax = lockRect.pivot = new Vector2(1, 0.5f);
            lockRect.anchoredPosition = new Vector2(-10, 0);
            lockRect.sizeDelta = new Vector2(32, 32);
            itemLock.preserveAspect = true;
            itemLock.raycastTarget = false;
            itemLock.gameObject.SetActive(false);
            item.gameObject.SetActive(false);
            Set(so, "menuContainer", list);
            Set(so, "menuTemplate", itemButton);
            Set(so, "menuItem", B("MenuItem"));
            Set(so, "menuItemSelected", B("MenuItemSelected"));

            // 오른쪽: 메뉴 이름·온도 선택, 큰 완성품 그림, 재료·정량 목록 (SFR-051)
            Set(so, "menuNameText", AddText(TopLeft("MenuName", window, 470, 148, 570, 60), "", 36, DarkCoffee, TextAlignmentOptions.Left));
            // HOT/ICE 는 포스기와 같은 불꽃·얼음 아이콘 버튼 그림 (2026-11-18 사용자 요청, 240x112 → 120x56)
            Set(so, "hotToggle", AddButton(TopLeft("HotToggle", window, 1070, 148, 120, 56), LoadSprite($"{Pos}/HotNormal.png"), Cream));
            Set(so, "iceToggle", AddButton(TopLeft("IceToggle", window, 1200, 148, 120, 56), LoadSprite($"{Pos}/IceNormal.png"), Cream));
            Set(so, "hotOn", LoadSprite($"{Pos}/HotSelected.png"));
            Set(so, "hotOff", LoadSprite($"{Pos}/HotNormal.png"));
            Set(so, "iceOn", LoadSprite($"{Pos}/IceSelected.png"));
            Set(so, "iceOff", LoadSprite($"{Pos}/IceNormal.png"));
            Set(so, "card", RecipeCard(window));
            var picture = AddImage(TopLeft("FinishedDrink", window, 470, 260, 350, 410), null, Color.clear);
            picture.preserveAspect = true;
            Set(so, "finishedPicture", picture);
            Set(so, "detailText", AddText(TopLeft("Detail", window, 470, 684, 350, 44), "", 22, TextBrown));
            Set(so, "noRecipe", Label(window, "NoRecipe", B("DessertHint"), 1090, 430, PivotCenter, 0.5f).gameObject);
            // 기존 완성품 표를 재사용하되 양쪽 온도가 있는 커피는 ICE 그림을 따로 연결한다 (디저트 탭은 없음)
            var pictures = MenuPictures;
            var pictureIds = so.FindProperty("pictureIds");
            pictureIds.arraySize = pictures.Length;
            for (int i = 0; i < pictures.Length; i++) pictureIds.GetArrayElementAtIndex(i).stringValue = pictures[i].id;
            // 한쪽 온도 그림만 있는 메뉴는 양쪽에 같은 그림
            SetArray(so, "hotPictures", pictures.Select(p => (Object)LoadMenuPicture(p.hot ?? p.ice)).ToArray());
            SetArray(so, "icePictures", pictures.Select(p => (Object)LoadMenuPicture(p.ice ?? p.hot)).ToArray());

            Set(so, "shotIcon", LoadSprite($"{ItemIconFolder}/ShotGlassFull.png"));
            Set(so, "iceIcon", LoadSprite($"{ItemIconFolder}/ScoopIce.png"));
            Set(so, "hotWaterIcon", LoadSprite($"{ItemIconFolder}/WaterHot.png"));
            Set(so, "coldWaterIcon", LoadSprite($"{ItemIconFolder}/WaterCold.png"));
            so.ApplyModifiedPropertiesWithoutUndo();
            return popup;
        }

        // 레시피 카드 1장: 재료 줄 5개 (레시피 재료는 최대 4개). HOT/ICE 는 위쪽 선택 버튼이 보여 준다
        static RecipeCardView RecipeCard(RectTransform window)
        {
            const int Rows = 5;
            var card = TopLeft("RecipeCard", window, 850, 258, 470, 450);
            Label(card, "Ingredients", B("LabelIngredients"), 20, 16, PivotLeft, 0.5f);

            var icons = new Object[Rows];
            var names = new Object[Rows];
            var amounts = new Object[Rows];
            for (int i = 0; i < Rows; i++)
            {
                float y = 62 + i * 74;
                var icon = AddImage(TopLeft($"Icon {i}", card, 16, y, 48, 48), null, Color.clear);
                icon.preserveAspect = true;
                icons[i] = icon;
                names[i] = AddText(TopLeft($"Name {i}", card, 80, y, 254, 48), "", 24, DarkCoffee, TextAlignmentOptions.Left);
                amounts[i] = AddText(TopLeft($"Amount {i}", card, 344, y, 110, 48), "", 24, TextBrown, TextAlignmentOptions.Right);
            }
            var view = card.gameObject.AddComponent<RecipeCardView>();
            var so = new SerializedObject(view);
            SetArray(so, "icons", icons);
            SetArray(so, "names", names);
            SetArray(so, "amounts", amounts);
            so.ApplyModifiedPropertiesWithoutUndo();
            return view;
        }

        // 화면 아래 가운데 손 칸 4개 + 우클릭 메뉴 (SFR-021, ADR-0038)
        static RectTransform BuildHands(Transform overlay)
        {
            var root = NewUI("Hands", overlay);
            root.anchorMin = root.anchorMax = root.pivot = new Vector2(0.5f, 0f); // 화면 비율이 달라도 아래 가운데
            root.anchoredPosition = new Vector2(0, 15);
            const float slotSize = 110, gap = 12, iconSize = 76; // 화면을 덜 가리도록 작게 (기존 150·15·104)
            const int count = HandInventory.SlotCount;
            root.sizeDelta = new Vector2(slotSize * count + gap * (count - 1), slotSize);
            var view = root.gameObject.AddComponent<HandInventoryView>();
            var so = new SerializedObject(view);
            var slots = new Object[count];
            for (int i = 0; i < count; i++)
            {
                var slot = TopLeft($"HandSlot{i + 1}", root, i * (slotSize + gap), 0, slotSize, slotSize);
                var frame = AddImage(slot, LoadSprite(CafeSceneBuilder.Themed(Hud, "HandSlotLeft")), Cream, true); // 칸 그림은 왼·오른 구분 없는 같은 액자
                var icon = AddImage(Centered("Icon", slot, 0, 0, iconSize, iconSize), null, Color.clear);
                icon.preserveAspect = true;
                var slotView = slot.gameObject.AddComponent<HandSlotView>();
                var sso = new SerializedObject(slotView);
                sso.FindProperty("hand").intValue = i;
                Set(sso, "frame", frame);
                Set(sso, "icon", icon);
                // 서빙 쟁반의 주문 번호 (ADR-0077). 아이콘 오른쪽 아래
                var badge = AddText(TopLeft("Badge", slot, 50, 70, 54, 32), "", 24, DarkCoffee, TextAlignmentOptions.Right);
                Set(sso, "badge", badge);
                Set(sso, "owner", view);
                sso.ApplyModifiedPropertiesWithoutUndo();
                slots[i] = slotView;
            }
            SetArray(so, "slots", slots);

            var menu = NewUI("ContextMenu", overlay);
            menu.pivot = new Vector2(0, 0);
            menu.sizeDelta = new Vector2(220, 90);
            AddImage(menu, LoadSprite($"{Hud}/ContextMenu.png"), Cream, true);
            Set(so, "contextMenu", menu);
            Set(so, "discardButton", AddButton(Centered("DiscardButton", menu, 0, 0, 190, 62), LoadSprite($"{Hud}/DiscardButton.png"), Cream));

            var dragLayer = NewUI("DragLayer", overlay);
            Stretch(dragLayer);
            Set(so, "dragLayer", dragLayer);
            so.ApplyModifiedPropertiesWithoutUndo();
            return root;
        }

        static void BuildToast(Transform overlay)
        {
            var root = new GameObject("Toast", typeof(RectTransform)).transform;
            root.SetParent(overlay, false);
            var toast = root.gameObject.AddComponent<Toast>();
            var panel = Centered("Panel", root, 0, 330, 760, 96);
            AddImage(panel, LoadSprite($"{Hud}/Toast.png"), Cream);
            var label = CenterLabel(panel, "Label", null);
            var so = new SerializedObject(toast);
            Set(so, "panel", panel.gameObject);
            Set(so, "label", label);
            // ToastMessage 순서. 파일 이름 = "Toast" + 값 이름
            SetArray(so, "messages", System.Enum.GetNames(typeof(ToastMessage))
                .Select(n => (Object)LoadSprite($"{Hud}/Toast{n}.png")).ToArray());
            so.ApplyModifiedPropertiesWithoutUndo();
        }

        // ───────── 팝업 공통 ─────────

        // 반투명 배경 + 가운데 창. 창 크기는 그림 기준 좌표계, scale 로 화면 크기 조절
        internal static (T popup, RectTransform window) Window<T>(Transform canvas, string name, Sprite panel, float width, float height,
            float y = 0, float scale = 1f, float dim = 0.45f) where T : Popup
        {
            var root = NewUI(name, canvas);
            Stretch(root);
            var dimImage = root.gameObject.AddComponent<Image>();
            dimImage.color = new Color(0, 0, 0, dim); // 뒤쪽 클릭 차단
            var popup = root.gameObject.AddComponent<T>();
            var window = Centered("Window", root, 0, y, width, height);
            window.localScale = Vector3.one * scale;
            AddImage(window, panel, Cream, true);
            root.gameObject.SetActive(false);
            return (popup, window);
        }

        internal static Button CloseButton(RectTransform window, float x, float y, float size = 64)
        {
            return AddButton(TopLeft("CloseButton", window, x, y, size, size), LoadSprite(CloseIcon), Cream);
        }

        internal static void SetClose(Popup popup, Button close)
        {
            var so = new SerializedObject(popup);
            Set(so, "closeButton", close);
            so.ApplyModifiedPropertiesWithoutUndo();
        }

        // 메뉴 카드 견본 (디저트 진열장: 아이콘 + 이름 + 재고). 화면이 메뉴 수만큼 복제한다
        static MenuButtonView MenuTemplate(Transform parent, Sprite frame, Vector2 size)
        {
            var rt = NewUI("MenuButton", parent);
            rt.sizeDelta = size;
            var button = AddButton(rt, frame, Cream);
            var view = rt.gameObject.AddComponent<MenuButtonView>();
            var so = new SerializedObject(view);
            Set(so, "button", button);
            // OpenPrep/CardFrame.png 와 같은 배치
            var icon = AddImage(TopLeft("Icon", rt, 56, 24, 88, 86), null, Color.clear);
            icon.preserveAspect = true;
            Set(so, "icon", icon);
            Set(so, "nameText", AddText(TopLeft("Name", rt, 10, 118, 180, 28), "", 22, DarkCoffee));
            Set(so, "detailText", AddText(TopLeft("Detail", rt, 102, 157, 95, 22), "", 17, TextBrown, TextAlignmentOptions.Left));
            so.ApplyModifiedPropertiesWithoutUndo();
            return view;
        }

        // 포스기 메뉴 카드 (ADR-0029): 왼쪽 완성품 그림 + 오른쪽 이름·가격. 좌표는 Art/UI/Pos/Generation.md 카드 안 상대 좌표
        static MenuButtonView PosMenuCard(Transform parent)
        {
            var rt = NewUI("MenuButton", parent);
            rt.sizeDelta = new Vector2(280, 150);
            var button = AddButton(rt, LoadSprite($"{Pos}/MenuCard.png"), Cream);
            var view = rt.gameObject.AddComponent<MenuButtonView>();
            var so = new SerializedObject(view);
            Set(so, "button", button);
            var icon = AddImage(TopLeft("Icon", rt, 14, 12, 100, 125), null, Color.clear);
            icon.preserveAspect = true;
            icon.raycastTarget = false;
            Set(so, "icon", icon);
            var name = AddText(TopLeft("Name", rt, 124, 32, 146, 54), "", 22, DarkCoffee, TextAlignmentOptions.Left);
            name.textWrappingMode = TextWrappingModes.Normal;
            name.enableAutoSizing = true; // 긴 이름은 2줄·작게
            name.fontSizeMin = 16;
            name.fontSizeMax = 22;
            Set(so, "nameText", name);
            Set(so, "detailText", AddText(TopLeft("Price", rt, 124, 94, 146, 30), "", 22, TextBrown, TextAlignmentOptions.Left));
            // 잠긴 메뉴: 어두운 덮개 + 자물쇠 (ADR-0078)
            var lockMark = NewUI("Lock", rt);
            Stretch(lockMark);
            var shade = AddImage(lockMark, null, new Color(0.1f, 0.06f, 0.03f, 0.55f));
            shade.raycastTarget = false;
            var lockIcon = AddImage(TopLeft("LockIcon", lockMark, 226, 6, 48, 48), LoadSprite($"{Pos}/LockIcon.png"), Color.white);
            lockIcon.preserveAspect = true;
            lockIcon.raycastTarget = false;
            lockMark.gameObject.SetActive(false);
            Set(so, "lockMark", lockMark.gameObject);
            so.ApplyModifiedPropertiesWithoutUndo();
            return view;
        }

        static RectTransform Grid(RectTransform window, string name, float x, float y, float w, float h, Vector2 cell, int columns)
        {
            var grid = TopLeft(name, window, x, y, w, h);
            var layout = grid.gameObject.AddComponent<GridLayoutGroup>();
            layout.cellSize = cell;
            layout.spacing = new Vector2(14, 14);
            layout.constraint = GridLayoutGroup.Constraint.FixedColumnCount;
            layout.constraintCount = columns;
            return grid;
        }

        static TemperatureSelector TemperatureButtons(RectTransform window, float x, float y)
        {
            var root = TopLeft("Temperature", window, x, y, 260, 56);
            var selector = root.gameObject.AddComponent<TemperatureSelector>();
            var so = new SerializedObject(selector);
            Set(so, "hotButton", AddButton(TopLeft("Hot", root, 0, 0, 120, 56), LoadSprite($"{Pos}/HotNormal.png"), Cream));
            Set(so, "iceButton", AddButton(TopLeft("Ice", root, 136, 0, 120, 56), LoadSprite($"{Pos}/IceNormal.png"), Cream));
            Set(so, "hotNormal", LoadSprite($"{Pos}/HotNormal.png"));
            Set(so, "hotSelected", LoadSprite($"{Pos}/HotSelected.png"));
            Set(so, "iceNormal", LoadSprite($"{Pos}/IceNormal.png"));
            Set(so, "iceSelected", LoadSprite($"{Pos}/IceSelected.png"));
            so.ApplyModifiedPropertiesWithoutUndo();
            return selector;
        }

        // ───────── 기기 화면 ─────────

        // 포스기 (SFR-026). 패널 그림 1600x900 기준 좌표, 화면에는 0.78배로 위쪽(상태 바·주문 내역 버튼 바로 아래)에 두고
        // 그 아래에 손님 주문 채팅을 함께 띄운다
        static PosScreen BuildPos(Transform canvas, ReceiptPopup receipt)
        {
            const float Scale = 0.78f, Top = 172; // 상태 바(y 20~140)·주문 내역 버튼(y 22~132) 아래
            float w = 1600 * Scale, h = 900 * Scale;
            var (popup, window) = Window<PosScreen>(canvas, "PosScreen", LoadSprite($"{Pos}/Panel.png"), 1600, 900, 540 - Top - h / 2, Scale);
            var so = new SerializedObject(popup);
            // 주문 채팅 줄: 왼쪽에 손님 초상화(정사각형), 오른쪽에 말풍선 (2026-11-19 사용자 요청)
            float chatX = (1920 - w) / 2, chatY = Top + h + 10, chatH = 1080 - Top - h - 20;
            var portrait = AddImage(TopLeft("CustomerPortrait", popup.transform, chatX, chatY, chatH, chatH), null, Color.white);
            portrait.preserveAspect = true;
            portrait.raycastTarget = false;
            Set(so, "portrait", portrait);
            Set(so, "chat", OrderChat(popup.transform, chatX + chatH + 12, chatY, w - chatH - 12, chatH));

            // 좌표는 Art/UI/Pos/Generation.md "배치 (2026-11-12)" 표 (ADR-0029)
            var tabNormal = LoadSprite($"{Pos}/TabNormal.png");
            string[] tabLabels = { "TabCoffee", "TabDrink", "TabSmoothie", "TabDessert" };
            var tabs = new Object[tabLabels.Length];
            for (int i = 0; i < tabLabels.Length; i++)
            {
                var tab = TopLeft(tabLabels[i], window, 90 + i * 215, 172, 205, 62);
                tabs[i] = AddButton(tab, tabNormal, Cream);
                CenterLabel(tab, "Label", LoadSprite($"{Pos}/{tabLabels[i]}.png"));
            }
            SetArray(so, "categoryTabs", tabs);
            Set(so, "tabNormal", tabNormal);
            Set(so, "tabSelected", LoadSprite($"{Pos}/TabSelected.png"));
            // 요청사항 = 주문 옵션 (ADR-0078, 2026-12-17 사용자 요청으로 분류 탭 바로 아래 한 줄). 버튼 너비는 라벨 길이에 맞춘다
            var optionNormal = LoadSprite($"{Pos}/OptionNormal.png");
            var optionSelected = LoadSprite($"{Pos}/OptionSelected.png");
            AddText(TopLeft("OptionTitle", window, 90, 242, 82, 44), "요청사항", 21, DarkCoffee, TextAlignmentOptions.Left);
            string[] optionLabels = { "OptionLessSweet", "OptionExtraSyrup", "OptionExtraShot", "OptionMild", "OptionHeartArt", "OptionRosettaArt", "OptionNoCinnamon" };
            var options = new Object[optionLabels.Length];
            float optionX = 174;
            for (int i = 0; i < optionLabels.Length; i++)
            {
                var label = LoadSprite($"{Pos}/{optionLabels[i]}.png");
                float optionW = label.rect.width / 2 + 14;
                var option = TopLeft(optionLabels[i], window, optionX, 242, optionW, 44);
                optionX += optionW + 5;
                var button = AddButton(option, optionNormal, Cream);
                button.image.type = Image.Type.Sliced;
                button.image.pixelsPerUnitMultiplier = 2f;
                option.gameObject.AddComponent<CanvasGroup>(); // 붙일 수 없는 옵션을 라벨까지 흐리게
                options[i] = button;
                CenterLabel(option, "Label", label);
            }
            SetArray(so, "optionButtons", options);
            Set(so, "optionNormal", optionNormal);
            Set(so, "optionSelected", optionSelected);

            Set(so, "temperature", TemperatureButtons(window, 90, 294));

            // 메뉴가 3줄(9개)을 넘으면 세로 스크롤 (2026-12-16 사용자 요청, ADR-0078 신메뉴)
            var scroll = TopLeft("MenuScroll", window, 90, 358, 870, 468);
            scroll.gameObject.AddComponent<RectMask2D>();
            AddImage(scroll, null, Color.clear, true).color = Color.clear; // 빈 곳에서도 휠·끌기가 먹도록
            var grid = NewUI("Menus", scroll);
            grid.anchorMin = new Vector2(0, 1);
            grid.anchorMax = new Vector2(1, 1);
            grid.pivot = new Vector2(0.5f, 1);
            grid.anchoredPosition = Vector2.zero;
            grid.sizeDelta = new Vector2(0, 468);
            var gridLayout = grid.gameObject.AddComponent<GridLayoutGroup>();
            gridLayout.cellSize = new Vector2(280, 150);
            gridLayout.spacing = new Vector2(15, 12);
            gridLayout.constraint = GridLayoutGroup.Constraint.FixedColumnCount;
            gridLayout.constraintCount = 3;
            grid.gameObject.AddComponent<ContentSizeFitter>().verticalFit = ContentSizeFitter.FitMode.PreferredSize;
            var menuScroll = scroll.gameObject.AddComponent<ScrollRect>();
            menuScroll.content = grid;
            menuScroll.viewport = scroll;
            menuScroll.horizontal = false;
            menuScroll.vertical = true;
            menuScroll.movementType = ScrollRect.MovementType.Clamped;
            menuScroll.inertia = false;
            menuScroll.scrollSensitivity = 40;
            Set(so, "menuContainer", grid);
            Set(so, "menuTemplate", PosMenuCard(grid));
            // 메뉴 카드 그림은 MenuPictures 표를 ItemIcons 에 넣어 손 칸 아이콘과 함께 쓴다 (CafeSceneBuilder)

            // 오른쪽 주문 목록
            var rows = TopLeft("Rows", window, 1015, 180, 520, 354);
            var layout = rows.gameObject.AddComponent<VerticalLayoutGroup>();
            layout.spacing = 4;
            layout.childControlWidth = true;
            layout.childControlHeight = false;
            layout.childForceExpandHeight = false;
            Set(so, "rowContainer", rows);
            Set(so, "rowTemplate", RowTemplate(rows));

            Set(so, "minusButton", AddButton(TopLeft("Minus", window, 1015, 556, 56, 56), LoadSprite($"{Pos}/MinusButton.png"), Cream));
            Set(so, "plusButton", AddButton(TopLeft("Plus", window, 1081, 556, 56, 56), LoadSprite($"{Pos}/PlusButton.png"), Cream));
            Set(so, "deleteButton", AddButton(TopLeft("DeleteButton", window, 1155, 550, 180, 63), LoadSprite($"{Pos}/DeleteButton.png"), Cream));
            Set(so, "cancelButton", AddButton(TopLeft("CancelButton", window, 1345, 550, 180, 63), LoadSprite($"{Pos}/CancelButton.png"), Cream));
            Label(window, "TotalLabel", LoadSprite($"{Pos}/LabelTotal.png"), 1020, 660, PivotLeft);
            Set(so, "totalText", AddText(TopLeft("Total", window, 1140, 634, 390, 52), "0원", 36, DarkCoffee, TextAlignmentOptions.Right));
            Set(so, "payButton", AddButton(TopLeft("PayButton", window, 1075, 705, 400, 90), LoadSprite($"{Pos}/PayButton.png"), Cream));
            Set(so, "receipt", receipt);
            so.ApplyModifiedPropertiesWithoutUndo();
            SetClose(popup, CloseButton(window, 1452, 86));
            return popup;
        }

        // 손님 주문 채팅: 메뉴 한 줄마다 말풍선 하나, 왼쪽 위부터 4개씩 채운다 (SFR-026)
        static OrderChatView OrderChat(Transform parent, float x, float y, float width, float height)
        {
            var root = TopLeft("OrderChat", parent, x, y, width, height);
            const int Columns = 4;
            const float Gap = 12, BubbleH = 86;
            float bubbleW = (width - Gap * (Columns - 1)) / Columns;
            var layout = root.gameObject.AddComponent<GridLayoutGroup>();
            layout.cellSize = new Vector2(bubbleW, BubbleH);
            layout.spacing = new Vector2(Gap, 10);
            layout.constraint = GridLayoutGroup.Constraint.FixedColumnCount;
            layout.constraintCount = Columns;

            // SpeechPanel.png(2400x400)는 아래 왼쪽에 꼬리가 있어 글자는 위쪽 80% 안에 둔다
            var bubble = NewUI("Bubble", root);
            bubble.sizeDelta = new Vector2(bubbleW, BubbleH);
            AddImage(bubble, LoadSprite($"{Hud}/SpeechPanel.png"), Cream);
            var text = AddText(TopLeft("Sentence", bubble, 22, 8, bubbleW - 40, 60), "", 22, DarkCoffee, TextAlignmentOptions.Left);
            text.textWrappingMode = TextWrappingModes.Normal;
            text.enableAutoSizing = true; // 긴 메뉴 이름은 줄여서 한 말풍선 안에
            text.fontSizeMin = 16;
            text.fontSizeMax = 22;

            var view = root.gameObject.AddComponent<OrderChatView>();
            var so = new SerializedObject(view);
            Set(so, "container", root);
            Set(so, "bubbleTemplate", text);
            so.ApplyModifiedPropertiesWithoutUndo();
            return view;
        }

        static OrderRowView RowTemplate(Transform parent)
        {
            var rt = NewUI("Row", parent);
            rt.sizeDelta = new Vector2(520, 52);
            var button = rt.gameObject.AddComponent<Button>();
            var hit = rt.gameObject.AddComponent<Image>();
            hit.color = Color.clear; // 투명한 클릭 영역
            button.targetGraphic = hit;
            var highlight = NewUI("Selected", rt);
            Stretch(highlight);
            AddImage(highlight, LoadSprite($"{Pos}/RowSelected.png"), Cream);
            var text = AddText(TopLeft("Text", rt, 12, 0, 500, 52), "", 24, TextBrown, TextAlignmentOptions.Left);
            var view = rt.gameObject.AddComponent<OrderRowView>();
            var so = new SerializedObject(view);
            Set(so, "button", button);
            Set(so, "text", text);
            Set(so, "selectedHighlight", highlight.gameObject);
            so.ApplyModifiedPropertiesWithoutUndo();
            return view;
        }

        // 주문 내역 (SFR-027): 실제 감열지 영수증 그림 (고정 문구는 그림에 인쇄, 배치는 Art/UI/Pos/Generation.md 2026-11-17)
        static ReceiptPopup BuildReceipt(Transform canvas)
        {
            var (popup, window) = Window<ReceiptPopup>(canvas, "ReceiptPopup", LoadSprite($"{Pos}/ReceiptPanel.png"), 640, 860, scale: 0.88f);
            var so = new SerializedObject(popup);
            var ink = new Color32(0x61, 0x62, 0x5D, 0xFF); // 감열 잉크색
            Set(so, "numberText", AddText(TopLeft("Number", window, 300, 206, 245, 48), "#1", 30, ink, TextAlignmentOptions.Right));
            // 메뉴 6줄 (행 간격 48): 이름 왼쪽 x95, 수량 가운데 x420, 금액 오른쪽 x545
            Set(so, "linesText", Column("Lines", 95, 300, TextAlignmentOptions.TopLeft));
            Set(so, "quantityText", Column("Quantities", 380, 80, TextAlignmentOptions.Top));
            Set(so, "priceText", Column("Prices", 445, 100, TextAlignmentOptions.TopRight));
            Set(so, "sumText", AddText(TopLeft("Sum", window, 245, 624, 300, 52), "0원", 32, ink, TextAlignmentOptions.Right));
            so.ApplyModifiedPropertiesWithoutUndo();
            var confirm = LoadSprite($"{Pos}/ReceiptConfirmButton.png");
            SetClose(popup, AddButton(TopLeft("ConfirmButton", window, 170, 710, 300, 84), confirm, Cream));
            return popup;

            TextMeshProUGUI Column(string name, float x, float w, TextAlignmentOptions align)
            {
                var text = AddText(TopLeft(name, window, x, 315, w, 288), "", 22, ink, align);
                text.lineSpacing = 100; // 22px 글자 + 줄 사이 → 행 간격 약 48px
                text.overflowMode = TextOverflowModes.Ellipsis;
                return text;
            }
        }

        // 픽업대 (SFR-056, ADR-0018): 대기 주문마다 트레이 1개를 가로로 나열 (넘치면 가로 스크롤) + 안내
        const float PickupWidth = 1240, PickupHeight = 720;
        static readonly Vector4 PickupTrayBorder = new Vector4(48, 64, 48, 64); // PickupTray.png 9-slice (원본 px, 왼·아래·오른·위)
        static readonly Vector4 PickupTicketBorder = new Vector4(32, 32, 32, 64); // PickupTicket.png 9-slice (원본 px, 왼·아래·오른·위)
        static readonly RectOffset PickupTicketPadding = new RectOffset(16, 16, 32, 16); // 주문지 안 글자 여백 (화면 px: 왼·오른·위·아래)

        static PickupScreen BuildPickup(Transform canvas)
        {
            if (AssetImporter.GetAtPath($"{Stations}/PickupTray.png") is TextureImporter trayImporter)
            {
                trayImporter.spriteBorder = PickupTrayBorder;
                trayImporter.SaveAndReimport();
            }
            if (AssetImporter.GetAtPath($"{Stations}/PickupTicket.png") is TextureImporter ticketImporter)
            {
                ticketImporter.spriteBorder = PickupTicketBorder;
                ticketImporter.SaveAndReimport();
            }
            var (popup, window) = Window<PickupScreen>(canvas, "PickupScreen", LoadSprite($"{Stations}/PickupPanel.png"), PickupWidth, PickupHeight, 50);
            var empty = Label(window, "Empty", B("EmptyOrders"), PickupWidth / 2, 370, PivotCenter, 0.6f);

            var scroll = TopLeft("Trays", window, 64, 160, PickupWidth - 128, 496);
            scroll.gameObject.AddComponent<Image>().color = Color.clear; // 빈 곳에서도 휠이 먹도록
            scroll.gameObject.AddComponent<RectMask2D>();
            var content = NewUI("Content", scroll);
            content.anchorMin = content.anchorMax = content.pivot = new Vector2(0, 1);
            content.anchoredPosition = Vector2.zero;
            content.sizeDelta = new Vector2(0, 496);
            var row = content.gameObject.AddComponent<HorizontalLayoutGroup>();
            row.spacing = 20;
            row.childAlignment = TextAnchor.UpperLeft;
            row.childControlWidth = row.childControlHeight = true;
            row.childForceExpandWidth = row.childForceExpandHeight = false;
            content.gameObject.AddComponent<ContentSizeFitter>().horizontalFit = ContentSizeFitter.FitMode.PreferredSize;
            var scrollRect = scroll.gameObject.AddComponent<ScrollRect>();
            scrollRect.content = content;
            scrollRect.viewport = scroll;
            scrollRect.horizontal = true;
            scrollRect.vertical = false;
            scrollRect.movementType = ScrollRect.MovementType.Clamped;
            scrollRect.inertia = false;
            scrollRect.scrollSensitivity = 40;

            var so = new SerializedObject(popup);
            Set(so, "trayContainer", content);
            Set(so, "trayTemplate", TrayTemplate(content, popup));
            Set(so, "emptyLabel", empty.gameObject);
            so.ApplyModifiedPropertiesWithoutUndo();
            SetClose(popup, CloseButton(window, PickupWidth - 150, 74));
            return popup;
        }

        // 트레이 1개: 주문 번호·서빙 중 표시, 메뉴 줄, 음료 자리 격자(2열), 쟁반 들기 버튼 (ADR-0077). 내용 높이에 맞춘다.
        static PickupTrayView TrayTemplate(Transform parent, PickupScreen owner)
        {
            var rt = NewUI("Tray", parent);
            var tray = AddImage(rt, LoadSprite($"{Stations}/PickupTray.png"), Cream, true);
            tray.type = Image.Type.Sliced;
            tray.pixelsPerUnitMultiplier = 2f;
            rt.gameObject.AddComponent<LayoutElement>().preferredWidth = 304;
            var column = rt.gameObject.AddComponent<VerticalLayoutGroup>();
            column.padding = new RectOffset(22, 22, 20, 20);
            column.spacing = 8;
            column.childAlignment = TextAnchor.UpperCenter;
            column.childControlWidth = column.childControlHeight = true;
            column.childForceExpandWidth = true;
            column.childForceExpandHeight = false;

            var view = rt.gameObject.AddComponent<PickupTrayView>();
            var so = new SerializedObject(view);
            Set(so, "owner", owner);
            // 주문 번호·메뉴 줄은 트레이 위 주문지 종이에 쓴다 (트레이 위 글자가 어두워 안 보이던 문제, 2026-11-18 사용자 요청)
            var ticket = NewUI("Ticket", rt);
            var paper = AddImage(ticket, LoadSprite($"{Stations}/PickupTicket.png"), Cream);
            paper.type = Image.Type.Sliced;
            paper.pixelsPerUnitMultiplier = 2f;
            paper.raycastTarget = false;
            var ticketColumn = ticket.gameObject.AddComponent<VerticalLayoutGroup>();
            ticketColumn.padding = PickupTicketPadding;
            ticketColumn.spacing = 4;
            ticketColumn.childControlWidth = ticketColumn.childControlHeight = true;
            ticketColumn.childForceExpandWidth = true;
            ticketColumn.childForceExpandHeight = false;
            var header = NewUI("Header", ticket);
            header.gameObject.AddComponent<LayoutElement>().preferredHeight = 40;
            Set(so, "numberText", AddText(TopLeft("Number", header, 0, 0, 112, 40), "#1", 28, DarkCoffee, TextAlignmentOptions.Left));
            var serving = AddImage(TopLeft("ServingMark", header, 100, 2, 120, 36), LoadSprite($"{Stations}/ServingBadge.png"), Cream);
            serving.preserveAspect = true;
            serving.raycastTarget = false;
            Set(so, "servingMark", serving.gameObject);
            serving.gameObject.SetActive(false);
            GroupRow(so, ticket);
            // 알바생 제조 중 표시 (ADR-0074). 이름이 데이터라 TMP 글자
            var maker = AddText(NewUI("Maker", ticket), "", 18, new Color32(0x4E, 0x7A, 0x4F, 0xFF), TextAlignmentOptions.Left);
            maker.gameObject.AddComponent<LayoutElement>().preferredHeight = 24;
            maker.gameObject.SetActive(false);
            Set(so, "makerText", maker);
            var lines = AddText(NewUI("Lines", ticket), "", 18, TextBrown, TextAlignmentOptions.TopLeft);
            lines.textWrappingMode = TextWrappingModes.Normal;
            Set(so, "linesText", lines);

            var slots = NewUI("Slots", rt);
            var grid = slots.gameObject.AddComponent<GridLayoutGroup>();
            grid.cellSize = new Vector2(116, 124);
            grid.spacing = new Vector2(12, 4);
            grid.constraint = GridLayoutGroup.Constraint.FixedColumnCount;
            grid.constraintCount = 2;
            grid.childAlignment = TextAnchor.UpperCenter;
            Set(so, "slotContainer", slots);
            var slot = NewUI("Slot", slots);
            var slotButton = AddButton(slot, LoadSprite($"{Stations}/PickupCoaster.png"), Cream); // 컵받침. 음료가 그 위에 서 있다 (2026-12-17 사용자 요청)
            var icon = AddImage(Centered("Icon", slot, 0, 8, 96, 120), null, Color.clear);
            icon.preserveAspect = true;
            Set(so, "slotTemplate", slotButton);

            // 쟁반 들기 / 전달하기 (ADR-0077). 놓인 음료가 있을 때만 보인다
            var lift = NewUI("LiftButton", rt);
            lift.gameObject.AddComponent<LayoutElement>().preferredHeight = 65;
            var liftButton = AddButton(lift, LoadSprite($"{Stations}/TrayLiftButton.png"), Cream);
            liftButton.image.preserveAspect = true;
            Set(so, "liftButton", liftButton);
            Set(so, "liftSprite", LoadSprite($"{Stations}/TrayLiftButton.png"));
            Set(so, "handOverSprite", LoadSprite($"{Stations}/TrayHandOverButton.png"));
            lift.gameObject.SetActive(false);

            so.ApplyModifiedPropertiesWithoutUndo();
            rt.gameObject.SetActive(false);
            return view;
        }
    }
}
