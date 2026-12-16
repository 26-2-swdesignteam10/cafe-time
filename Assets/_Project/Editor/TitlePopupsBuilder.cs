using System.Collections.Generic;
using CafeTime.Title;
using CafeTime.UI;
using TMPro;
using UnityEditor;
using UnityEngine;
using UnityEngine.UI;
using static CafeTime.EditorTools.BuilderUtil;

namespace CafeTime.EditorTools
{
    // 시작 화면의 닉네임 입력(SFR-003) · 게임 설명(SFR-005) · 랭킹(SFR-070) 팝업을 디자인 에셋으로 구성 (ADR-0006)
    // CafeTime > Build Title Popups : 이미 있는 프리팹의 내용만 다시 만든다 (Title 씬은 그대로)
    public static class TitlePopupsBuilder
    {
        const string ArtRoot = "Assets/_Project/Art/UI";
        const string PrefabDir = "Assets/_Project/Prefabs/Title";

        [MenuItem("CafeTime/Build Title Popups")]
        public static void RebuildAll()
        {
            Rebuild("NicknamePopup", PopulateNickname);
            Rebuild("HowToPopup", PopulateHowTo);
            Rebuild("RankingPopup", PopulateRanking);
            Debug.Log("닉네임 · 게임 설명 · 랭킹 팝업 프리팹을 다시 만들었습니다.");
        }

        public static GameObject CreateNickname(Transform canvas) => Create<NicknamePopup>(canvas, "NicknamePopup", PopulateNickname);
        public static GameObject CreateHowTo(Transform canvas) => Create<Popup>(canvas, "HowToPopup", PopulateHowTo);
        public static GameObject CreateRanking(Transform canvas) => Create<Popup>(canvas, "RankingPopup", PopulateRanking);

        static void Rebuild(string name, System.Action<GameObject> populate)
        {
            string path = $"{PrefabDir}/{name}.prefab";
            if (AssetDatabase.LoadAssetAtPath<GameObject>(path) == null)
            {
                Debug.LogWarning($"프리팹이 없습니다 (CafeTime > Build Title Scene 으로 생성): {path}");
                return;
            }
            var root = PrefabUtility.LoadPrefabContents(path);
            try
            {
                while (root.transform.childCount > 0)
                    Object.DestroyImmediate(root.transform.GetChild(0).gameObject);
                populate(root);
                PrefabUtility.SaveAsPrefabAsset(root, path);
            }
            finally
            {
                PrefabUtility.UnloadPrefabContents(root);
            }
        }

        static GameObject Create<T>(Transform canvas, string name, System.Action<GameObject> populate) where T : Popup
        {
            var root = new GameObject(name, typeof(RectTransform), typeof(Image), typeof(T));
            root.transform.SetParent(canvas, false);
            Stretch((RectTransform)root.transform);
            populate(root);
            return root;
        }

        // 반투명 배경(뒤쪽 메뉴 클릭 차단) + 가운데 패널 이미지
        static RectTransform Window(GameObject root, string folder, float width, float height)
        {
            PrepareSprites($"{ArtRoot}/{folder}");
            var dim = root.GetComponent<Image>();
            dim.sprite = null;
            dim.color = new Color(0, 0, 0, 0.5f);
            var window = Centered("Window", root.transform, 0, 0, width, height);
            AddImage(window, LoadSprite($"{ArtRoot}/{folder}/Panel.png"), Cream, true);
            return window;
        }

        // 닉네임 입력 820x580. Panel.png 제목 영역은 y 164까지, 안쪽 종이는 x 31~788, y ~540
        static void PopulateNickname(GameObject root)
        {
            const string Art = ArtRoot + "/Nickname";
            var window = Window(root, "Nickname", 820, 580);
            var so = new SerializedObject(root.GetComponent<NicknamePopup>());

            Set(so, "overwriteWarning", Label(window, "OverwriteWarning", LoadSprite($"{Art}/Warning.png"), 410, 205, PivotCenter).gameObject);
            Label(window, "Info", LoadSprite($"{Art}/Info.png"), 410, 255, PivotCenter);
            Set(so, "nicknameInput", InputField(window, LoadSprite($"{Art}/InputField.png"), LoadSprite($"{Art}/Placeholder.png")));
            // 버튼 580x156 그림을 절반 크기로 (입력 칸 아래 ~ 패널 안쪽 바닥 520 사이)
            Set(so, "confirmButton", AddButton(TopLeft("StartButton", window, 110, 432, 290, 78), LoadSprite($"{Art}/StartButton.png"), Cream));
            Set(so, "cancelButton", AddButton(TopLeft("CancelButton", window, 420, 432, 290, 78), LoadSprite($"{Art}/CancelButton.png"), Cream));
            so.ApplyModifiedPropertiesWithoutUndo();
        }

        // 입력 칸 600x88. 입력한 닉네임은 바뀌는 값이라 폰트, 안내 문구(placeholder)는 글자 이미지
        static TMP_InputField InputField(RectTransform window, Sprite background, Sprite placeholder)
        {
            var go = TMP_DefaultControls.CreateInputField(new TMP_DefaultControls.Resources());
            go.name = "NicknameInput";
            var rt = (RectTransform)go.transform;
            rt.SetParent(window, false);
            rt.anchorMin = rt.anchorMax = rt.pivot = new Vector2(0, 1);
            rt.anchoredPosition = new Vector2(110, -295);
            rt.sizeDelta = new Vector2(600, 88);
            var image = go.GetComponent<Image>();
            image.sprite = background;
            image.type = Image.Type.Simple;
            image.color = Color.white;

            var input = go.GetComponent<TMP_InputField>();
            input.fontAsset = GameFont;
            input.pointSize = 38;
            input.textComponent.color = DarkCoffee;
            input.textComponent.alignment = TextAlignmentOptions.Center;

            // 기본 TMP placeholder 를 글자 이미지로 교체 (TMP_InputField.placeholder 는 Graphic 이면 됨)
            var old = input.placeholder.gameObject;
            var area = old.transform.parent;
            Object.DestroyImmediate(old);
            var ph = CenterLabel(area, "Placeholder", placeholder);
            input.placeholder = ph;
            return input;
        }

        // 게임 설명 가이드북 1400x900 (SFR-005, ADR-0067). Panel.png 제목 장식은 y 262까지, 안쪽 종이는 x 45~1354, y ~820.
        // 여러 장을 ◀ ▶ 로 넘긴다 (GuideBook). 장마다 소제목 이미지 + 왼쪽 본문(폰트) + 오른쪽 그림.
        // 오른쪽 그림은 HowTo/Screens/<이름>.png 스크린샷이 있으면 그것을, 없으면 대신할 그림을 쓴다 (스크린샷은 사용자가 찍어 넣는다)
        const string HowToArt = ArtRoot + "/HowTo";
        const string ScreenshotDir = HowToArt + "/Screens";
        const string StationArt = "Assets/_Project/Art/Sprites/Cafe";

        static void PopulateHowTo(GameObject root)
        {
            var window = Window(root, "HowTo", 1400, 900);
            PrepareSprites(ScreenshotDir, FilterMode.Bilinear); // 게임 화면 캡처는 도트가 아니라 부드럽게
            var so = new SerializedObject(root.GetComponent<Popup>());

            var pages = new List<GameObject>
            {
                StoryPage(window),
                FlowPage(window),
                Page(window, "Controls", "HeadingControls", null, $"{HowToArt}/ControlsIllustration.png",
                    "<b>이동</b>  WASD 또는 방향키\n" +
                    "<b>상호작용</b>  기기 가까이 가면 테두리와 E 표시가 떠요. <b>E</b>를 누르면 기기 화면이 열려요.\n" +
                    "<b>기기 화면</b>  마우스로 누르거나 끌어서 조작하고, X 버튼이나 <b>ESC</b>로 닫아요.\n" +
                    "<b>손 칸</b>  화면 아래 4칸에 컵·샷 컵·얼음 스쿱 같은 물건을 들어요. 끌어서 기기에 놓고, 오른쪽 클릭으로 버려요.\n" +
                    "<b>일시정지</b>  기기 화면이 없을 때 ESC"),
                Page(window, "Order", "HeadingOrder", "Order", $"{StationArt}/StationPos.png",
                    "• 손님은 들어와서 <b>포스기</b> 앞에 줄을 서요. 맨 앞 손님 머리 위 게이지가 다 줄면 주문하지 않고 떠나요.\n" +
                    "• 포스기에서 E를 누르고 손님 말을 보며 메뉴를 직접 골라 담아요. 커피는 <b>HOT/ICE</b>도 골라요.\n" +
                    "• 베이커리 손님은 빵 진열대에서 빵을 직접 집어 와요. 말하는 빵과 개수를 <b>베이커리</b> 탭에 입력하세요.\n" +
                    "• 잘못 입력해도 그대로 주문이 들어가요. 결제하면 주문 번호가 생기고 손님은 자리에 앉아요."),
                Page(window, "Drink", "HeadingDrink", "Espresso", $"{StationArt}/StationEspresso.png",
                    "• <b>커피잔 선반</b>  HOT 메뉴는 HOT 컵, ICE 메뉴는 ICE 컵을 들어요.\n" +
                    "• <b>에스프레소 머신</b>  포터필터 분쇄 → 탬핑 → 그룹헤드에 끼워 추출 → 샷 컵을 손으로. 다 쓴 포터필터는 넉박스에서 털어요.\n" +
                    "• <b>제빙기</b>  스쿱으로 얼음을 떠요.\n" +
                    "• <b>정수기</b>  뜨거운 물·차가운 물 구역에 컵을 놓고 물을 받아요.\n" +
                    "• 분쇄·추출·물 받기는 화면을 닫아도 계속돼요. 기다리는 동안 다른 일을 하세요."),
                Page(window, "DrinkRoom", "HeadingDrinkRoom", "DrinkRoom", $"{StationArt}/StationDrinkBar.png",
                    "• 컵을 <b>저울</b>에 올리고 재료를 넣어요. 선반의 재료를 누르면 시럽 펌프·청·우유 붓기 같은 작업 창이 열려요.\n" +
                    "• 샷 컵과 얼음 스쿱은 손 칸에서 저울 위 컵으로 끌어 부어요.\n" +
                    "• <b>레시피</b>의 양과 넣는 순서를 지킬수록 등급이 높아요. HOT 라떼는 스팀 피처로 우유를 알맞게 데우고 라떼아트를 해요.\n" +
                    "• 스무디·쉐이크는 <b>쉐이크 제조실</b> 믹서기로 갈아요.\n" +
                    "• 다 넣었으면 <b>완성</b>! 잘못 넣었으면 비우기로 다시 시작해요."),
                Page(window, "Serve", "HeadingServe", "Pickup", $"{StationArt}/StationPickup.png",
                    "• 완성한 음료를 <b>픽업대</b>의 주문 번호 트레이에 올려요.\n" +
                    "• <b>쟁반 들기</b>로 쟁반째 손에 들고, 같은 번호표가 선 테이블에서 <b>E</b>를 눌러 가져다줘요. 쟁반 여러 개를 한 번에 들 수 있어요.\n" +
                    "• 단체·인플루언서 주문은 픽업대 앞에서 기다리니 <b>전달하기</b>로 바로 건네요.\n" +
                    "• 앉아서 기다리는 손님의 게이지가 다 줄면 환불받고 떠나요. 빨리 낼수록 만족도가 높고 팁을 받기도 해요."),
                Page(window, "Cleanup", "HeadingCleanup", "Dishwash", $"{StationArt}/StationDishwash.png",
                    "• 다 마신 손님은 <b>퇴식구</b>에 쟁반을 반납해요. 쓰레기는 쓰레기통에 버리고 컵·접시는 손으로 가져가요.\n" +
                    "• <b>설거지실</b> 바구니에 넣고 수세미로 문질러 닦으면 마른 뒤 선반으로 돌아가요. 컵이 떨어지면 음료를 못 만들어요!\n" +
                    "• 퇴식구가 가득 차면 손님이 테이블에 쟁반을 두고 가요. 청소 요청이 뜬 테이블은 <b>행주 걸이</b>에서 행주를 들고 닦으세요.\n" +
                    "• 못 씻은 설거지는 다음 날로 넘어가요."),
                Page(window, "Score", "HeadingScore", "Settlement", "Assets/_Project/Art/Title/CafeInterior.png",
                    "• 손님 만족도는 음료 등급, 기다린 시간, 주문대로 받았는지로 정해지고, 하루 평균으로 <b>평판(★)</b>이 오르내려요.\n" +
                    "• 평판이 높을수록 손님이 더 자주 찾아오고 팁도 조금 더 받아요.\n" +
                    "• 손님 이탈, 청소 미처리, 재료 버리기, 마감 시각 초과는 감점이에요.\n" +
                    "• 정산에서 매출과 팁으로 <b>임대료</b>와 알바생 일당을 내요. 낼 돈이 없으면 카페는 문을 닫아요.\n" +
                    "• 남은 돈으로 영업 준비에서 장비를 업그레이드하고 알바생을 고용하세요."),
            };
            var practice = Page(window, "Practice", "HeadingPractice", null, $"{HowToArt}/PracticeIllustration.png",
                "처음이라면 연습 튜토리얼로 직접 해 보세요!\n\n" +
                "• 손님 두 명을 맞으며 주문 → 음료 제조 → 서빙 → 베이커리 계산 → 정리까지 한 바퀴 해 봐요.\n" +
                "• 시간이 흐르지 않고 손님도 떠나지 않아요. 저장 데이터에는 영향이 없어요.\n" +
                "• 안내 패널은 H 키로 접을 수 있고, 그만하기로 언제든 나올 수 있어요.", bodyHeight: 300);
            var practiceButton = AddButton(TopLeft("PracticeButton", practice.transform, 260, 650, 290, 78), LoadSprite($"{HowToArt}/PracticeButton.png"), Cream);
            pages.Add(practice);

            // 아래쪽 가운데: ◀ 점 점 점 ▶
            const float navY = 740, dotSize = 24, dotGap = 14, arrowSize = 72;
            float dotsWidth = pages.Count * dotSize + (pages.Count - 1) * dotGap;
            float dotsX = (1400 - dotsWidth) / 2;
            var dots = new Image[pages.Count];
            for (int i = 0; i < pages.Count; i++)
                dots[i] = AddImage(TopLeft($"Dot{i + 1}", window, dotsX + i * (dotSize + dotGap), navY + (arrowSize - dotSize) / 2, dotSize, dotSize),
                    LoadSprite($"{HowToArt}/PageDot.png"), TextBrown);
            var prev = AddButton(TopLeft("PrevButton", window, dotsX - 30 - arrowSize, navY, arrowSize, arrowSize), LoadSprite($"{HowToArt}/PrevArrow.png"), Cream);
            var next = AddButton(TopLeft("NextButton", window, dotsX + dotsWidth + 30, navY, arrowSize, arrowSize), LoadSprite($"{HowToArt}/NextArrow.png"), Cream);

            var book = new SerializedObject(window.gameObject.AddComponent<GuideBook>());
            SetArray(book, "pages", pages.ToArray());
            Set(book, "prevButton", prev);
            Set(book, "nextButton", next);
            SetArray(book, "dots", dots);
            Set(book, "dot", LoadSprite($"{HowToArt}/PageDot.png"));
            Set(book, "dotActive", LoadSprite($"{HowToArt}/PageDotActive.png"));
            Set(book, "practiceButton", practiceButton);
            book.ApplyModifiedPropertiesWithoutUndo();

            Set(so, "closeButton", AddButton(TopLeft("CloseButton", window, 1262, 48, 70, 70), LoadSprite($"{ArtRoot}/Settings/Close.png"), Cream));
            so.ApplyModifiedPropertiesWithoutUndo();
        }

        static RectTransform NewPage(RectTransform window, string name)
        {
            var page = NewUI($"Page{name}", window);
            Stretch(page);
            return page;
        }

        // 1장: 스토리 + 진행 규칙
        static GameObject StoryPage(RectTransform window)
        {
            var page = NewPage(window, "Story");
            Label(page, "HeadingStory", LoadSprite($"{HowToArt}/HeadingStory.png"), 100, 292, PivotLeft);
            Body(page, "StoryText", 130, 330, 1160, 170,
                "퇴직금으로 작은 베이커리 카페를 연 주인공.\n" +
                "하지만 해외 전쟁으로 주식이 폭락하면서 자금이 바닥나 버렸습니다.\n" +
                "주식을 팔지 않고 버티려면, 카페 매출만으로 매일 임대료를 내야 합니다.");
            Label(page, "HeadingRules", LoadSprite($"{HowToArt}/HeadingRules.png"), 100, 530, PivotLeft);
            Body(page, "RulesText", 130, 568, 1160, 150,
                "15일 동안 매일 임대료를 내며 카페를 운영하세요. 임대료는 날이 갈수록 올라요.\n" +
                "임대료를 내지 못하면 카페는 문을 닫게 됩니다. 15일을 버티면 엔딩을 볼 수 있어요.");
            return page.gameObject;
        }

        // 2장: 하루의 흐름 (흐름도 + 설명)
        static GameObject FlowPage(RectTransform window)
        {
            var page = NewPage(window, "Flow");
            Label(page, "HeadingFlow", LoadSprite($"{HowToArt}/HeadingFlow.png"), 100, 292, PivotLeft);
            AddImage(TopLeft("FlowDiagram", page, 110, 330, 1180, 110), LoadSprite($"{HowToArt}/FlowDiagram.png"), Cream).preserveAspect = true;
            Body(page, "FlowText", 130, 465, 1160, 260,
                "• <b>영업 준비</b>  장비를 업그레이드하고 그날 일할 알바생을 고용해요. 첫날은 바로 영업을 시작해요.\n" +
                "• <b>영업</b>  게임 시간 09:00에 문을 열고 20:00에 손님 입장이 마감돼요. 남은 손님을 모두 보내면 영업이 끝나요. 21:00을 넘기면 넘긴 만큼 감점이에요.\n" +
                "• <b>하루 정산</b>  점수와 매출을 확인하고 임대료를 내요. 정산이 끝나면 자동으로 저장돼요.\n" +
                "• 어떤 날에는 단체 주문, 인플루언서, 진상 손님 같은 특별한 손님이 찾아와요.");
            return page.gameObject;
        }

        // 소제목 + 왼쪽 본문 + 오른쪽 그림(액자). screenshot 은 Screens 폴더의 파일 이름(확장자 없이), 없으면 fallback 그림
        static GameObject Page(RectTransform window, string name, string heading, string screenshot, string fallbackPath,
            string body, float bodyHeight = 400)
        {
            var page = NewPage(window, name);
            Label(page, "Heading", LoadSprite($"{HowToArt}/{heading}.png"), 100, 292, PivotLeft);
            Body(page, "Body", 110, 330, 590, bodyHeight, body);

            const float frameX = 730, frameY = 330, frameW = 580, frameH = 343, inset = 18; // ScreenFrame.png 1280x756 의 테두리 40px 비율
            var shot = screenshot == null ? null : AssetDatabase.LoadAssetAtPath<Sprite>($"{ScreenshotDir}/{screenshot}.png");
            var picture = AddImage(TopLeft("Picture", page, frameX + inset, frameY + inset, frameW - inset * 2, frameH - inset * 2),
                shot != null ? shot : LoadSprite(fallbackPath), Cream);
            picture.preserveAspect = true;
            var frame = screenshot == null ? null : LoadSprite($"{HowToArt}/ScreenFrame.png");
            if (frame != null) AddImage(TopLeft("Frame", page, frameX, frameY, frameW, frameH), frame, Cream);
            return page.gameObject;
        }

        static void Body(RectTransform parent, string name, float x, float y, float width, float height, string text)
        {
            var t = AddText(TopLeft(name, parent, x, y, width, height), text, 26, TextBrown, TextAlignmentOptions.TopLeft);
            t.textWrappingMode = TextWrappingModes.Normal;
            t.enableAutoSizing = true; // 문구가 길어도 칸 안에 들어가게
            t.fontSizeMin = 18;
            t.fontSizeMax = 26;
            t.lineSpacing = 12;
            t.paragraphSpacing = 10;
        }

        // 랭킹 1080x840 (SFR-070, ADR-0068). Panel.png 제목 배지는 y ~170까지, 오른쪽 위 X, 안쪽 종이 x 45~1035, y ~790
        // 시상대(2·1·3위 카드) → 머리줄 → 4위부터 스크롤 목록(44px 줄 5개 보임) → 내 기록
        const float RowX = 70, RowW = 940, RowH = 44, ListY = 452, ListH = 220;
        const float ColRank = 50, ColName = 100, ColProfit = 620, ColEnding = 650; // 줄 안의 x
        const float PodiumBottom = 410;

        static void PopulateRanking(GameObject root)
        {
            const string Art = ArtRoot + "/Ranking";
            var window = Window(root, "Ranking", 1080, 840);
            SetSliceBorder($"{Art}/RowBg.png", new Vector4(24, 0, 24, 0));
            SetSliceBorder($"{Art}/RowMine.png", new Vector4(24, 0, 24, 0));
            SetSliceBorder($"{Art}/ScrollTrack.png", new Vector4(0, 12, 0, 12));
            SetSliceBorder($"{Art}/ScrollHandle.png", new Vector4(0, 12, 0, 12));
            var so = new SerializedObject(root.GetComponent<Popup>());
            var board = window.gameObject.AddComponent<RankingBoard>();
            var bo = new SerializedObject(board);
            Set(so, "closeButton", AddButton(TopLeft("CloseButton", window, 988, 28, 64, 64), LoadSprite($"{ArtRoot}/Settings/Close.png"), Cream));

            // 순위표: 시상대 + 머리줄 + 목록 (기록이 있을 때만 보임)
            var table = NewUI("Table", window);
            Stretch(table);

            var podium = new[]
            {
                // 카드 안 크림 칸의 세로 범위(그림 높이 비율): 1위는 위에 왕관이 있어 칸이 아래로 내려가 있다
                Podium(table, "Podium1", LoadSprite($"{Art}/PodiumFirst.png"), 540, 250, 220, 0.16f, 0.67f),
                Podium(table, "Podium2", LoadSprite($"{Art}/PodiumSecond.png"), 285, 230, 190, 0.05f, 0.59f),
                Podium(table, "Podium3", LoadSprite($"{Art}/PodiumThird.png"), 795, 230, 170, 0.05f, 0.55f),
            };

            const float headY = 432, headScale = 0.4f;
            Label(table, "HeaderRank", LoadSprite($"{Art}/HeaderRank.png"), RowX + ColRank, headY, PivotCenter, headScale);
            Label(table, "HeaderName", LoadSprite($"{Art}/HeaderName.png"), RowX + ColName - 6, headY, PivotLeft, headScale);
            Label(table, "HeaderProfit", LoadSprite($"{Art}/HeaderProfit.png"), RowX + ColProfit + 6, headY, PivotRight, headScale);
            Label(table, "HeaderEnding", LoadSprite($"{Art}/HeaderEnding.png"), RowX + ColEnding - 6, headY, PivotLeft, headScale);

            var list = TopLeft("List", table, RowX, ListY, RowW + 24, ListH);
            var scroll = list.gameObject.AddComponent<ScrollRect>();
            var viewport = TopLeft("Viewport", list, 0, 0, RowW, ListH);
            viewport.gameObject.AddComponent<RectMask2D>();
            AddImage(viewport, null, Color.clear, true).color = Color.clear; // 줄 사이 빈 곳에서도 휠·드래그가 먹도록
            var content = NewUI("Content", viewport);
            content.anchorMin = new Vector2(0, 1);
            content.anchorMax = Vector2.one;
            content.pivot = new Vector2(0.5f, 1);
            content.sizeDelta = Vector2.zero;
            var layout = content.gameObject.AddComponent<VerticalLayoutGroup>();
            layout.spacing = 0;
            layout.childControlWidth = true;
            layout.childForceExpandWidth = true;
            layout.childControlHeight = false;
            layout.childForceExpandHeight = false;
            content.gameObject.AddComponent<ContentSizeFitter>().verticalFit = ContentSizeFitter.FitMode.PreferredSize;

            var template = Row(content, "RowTemplate", LoadSprite($"{Art}/RowBg.png"));
            template.gameObject.SetActive(false);

            var bar = TopLeft("Scrollbar", list, RowW + 8, 0, 12, ListH);
            AddImage(bar, LoadSprite($"{Art}/ScrollTrack.png"), Cream).type = Image.Type.Sliced;
            var handleArea = NewUI("SlidingArea", bar);
            Stretch(handleArea);
            var handle = NewUI("Handle", handleArea);
            Stretch(handle);
            var handleImage = AddImage(handle, LoadSprite($"{Art}/ScrollHandle.png"), TextBrown, true);
            handleImage.type = Image.Type.Sliced;
            var scrollbar = bar.gameObject.AddComponent<Scrollbar>();
            scrollbar.direction = Scrollbar.Direction.BottomToTop;
            scrollbar.handleRect = handle;
            scrollbar.targetGraphic = handleImage;

            scroll.content = content;
            scroll.viewport = viewport;
            scroll.horizontal = false;
            scroll.vertical = true;
            scroll.movementType = ScrollRect.MovementType.Clamped;
            scroll.scrollSensitivity = 30;
            scroll.verticalScrollbar = scrollbar;
            scroll.verticalScrollbarVisibility = ScrollRect.ScrollbarVisibility.AutoHide;

            // 상태 안내 (순위표 자리 가운데)
            const float messageY = 400;
            Set(bo, "loading", Label(window, "Loading", LoadSprite($"{Art}/Loading.png"), 540, messageY, PivotCenter).gameObject);
            Set(bo, "empty", Label(window, "Empty", LoadSprite($"{Art}/Empty.png"), 540, messageY, PivotCenter).gameObject);
            Set(bo, "serverError", Label(window, "ServerError", LoadSprite($"{Art}/ServerError.png"), 540, messageY, PivotCenter).gameObject);

            // 내 기록
            const float myY = ListY + ListH + 36;
            Label(window, "MyRecordLabel", LoadSprite($"{Art}/MyRecord.png"), RowX + 4, myY - 18, PivotLeft, headScale);
            var myRow = Row(window, "MyRow", LoadSprite($"{Art}/RowMine.png"));
            var myRect = (RectTransform)myRow.transform;
            myRect.anchorMin = myRect.anchorMax = myRect.pivot = new Vector2(0, 1);
            myRect.anchoredPosition = new Vector2(RowX, -myY);
            myRect.sizeDelta = new Vector2(RowW, RowH);
            Set(bo, "noMyRecord", Label(window, "NoMyRecord", LoadSprite($"{Art}/NoMyRecord.png"), 540, myY + RowH / 2, PivotCenter, headScale).gameObject);

            // 처음 상태는 '불러오는 중' (RankingBoard.OnEnable 이 다시 정한다)
            foreach (var hidden in new[] { "Empty", "ServerError", "NoMyRecord" }) window.Find(hidden).gameObject.SetActive(false);
            table.gameObject.SetActive(false);
            myRow.gameObject.SetActive(false);

            Set(bo, "list", table.gameObject);
            Set(bo, "content", content);
            Set(bo, "rowTemplate", template);
            Set(bo, "myRow", myRow);
            SetArray(bo, "podium", podium);
            SetArray(bo, "medals", new Object[]
            {
                LoadSprite($"{Art}/MedalGold.png"), LoadSprite($"{Art}/MedalSilver.png"), LoadSprite($"{Art}/MedalBronze.png"),
            });
            SetArray(bo, "endingIcons", new Object[]
            {
                LoadSprite($"{Art}/EndingBarelyKept.png"), LoadSprite($"{Art}/EndingSettled.png"), LoadSprite($"{Art}/EndingBelovedCafe.png"),
            });
            bo.ApplyModifiedPropertiesWithoutUndo();
            so.ApplyModifiedPropertiesWithoutUndo();
        }

        // 시상대 카드: 카드 그림(아래 단 포함)의 크림 칸에 메달 · 닉네임 · 수익, 칸 오른쪽 위에 엔딩 배지. 카드 아래끝을 PodiumBottom 에 맞춘다
        static RankingRowView Podium(Transform parent, string name, Sprite card, float centerX, float width, float height,
            float creamTop, float creamBottom)
        {
            var rt = TopLeft(name, parent, centerX - width / 2, PodiumBottom - height, width, height);
            AddImage(rt, card, Cream);
            var view = rt.gameObject.AddComponent<RankingRowView>();
            var so = new SerializedObject(view);

            float top = height * creamTop, span = height * (creamBottom - creamTop);
            Set(so, "medal", CardImage(rt, "Medal", width / 2, top + span * 0.27f, span * 0.48f));
            Set(so, "endingIcon", CardImage(rt, "EndingIcon", width - 36, top + 22, 30));
            Set(so, "nicknameText", CardText(rt, "Nickname", top + span * 0.64f, width - 32, 24));
            Set(so, "profitText", CardText(rt, "Profit", top + span * 0.86f, width - 32, 20));
            so.ApplyModifiedPropertiesWithoutUndo();
            return view;
        }

        static Image CardImage(RectTransform card, string name, float x, float y, float size)
        {
            var image = AddImage(Centered(name, card, 0, 0, size, size), null, Color.clear);
            var rt = image.rectTransform;
            rt.anchorMin = rt.anchorMax = new Vector2(0, 1);
            rt.anchoredPosition = new Vector2(x, -y);
            image.preserveAspect = true;
            return image;
        }

        static TextMeshProUGUI CardText(RectTransform card, string name, float y, float width, float size)
        {
            var rt = TopLeft(name, card, (card.sizeDelta.x - width) / 2, y - size * 0.7f, width, size * 1.4f);
            var t = AddText(rt, "", size, TextBrown);
            t.enableAutoSizing = true; // 긴 닉네임·큰 금액도 카드 안에
            t.fontSizeMin = size * 0.6f;
            t.fontSizeMax = size;
            return t;
        }

        // 목록 한 줄: 바탕 + 순위(숫자 또는 메달) · 닉네임 · 최종 수익 · 엔딩 배지와 이름
        static RankingRowView Row(Transform parent, string name, Sprite background)
        {
            var row = NewUI(name, parent);
            row.sizeDelta = new Vector2(RowW, RowH);
            var bg = AddImage(row, background, Cream);
            bg.type = Image.Type.Sliced;
            var view = row.gameObject.AddComponent<RankingRowView>();
            var so = new SerializedObject(view);

            Set(so, "rankText", AddText(RowCell(row, "Rank", ColRank - 40, 80), "4", 24, TextBrown));
            Set(so, "medal", RowIcon(row, "Medal", ColRank, 36));
            Set(so, "nicknameText", AddText(RowCell(row, "Nickname", ColName, 340), "닉네임", 24, TextBrown, TextAlignmentOptions.Left));
            Set(so, "profitText", AddText(RowCell(row, "Profit", ColProfit - 200, 200), "0원", 24, TextBrown, TextAlignmentOptions.Right));
            Set(so, "endingIcon", RowIcon(row, "EndingIcon", ColEnding + 16, 30));
            var ending = AddText(RowCell(row, "Ending", ColEnding + 40, RowW - ColEnding - 56), "엔딩", 20, TextBrown, TextAlignmentOptions.Left);
            ending.enableAutoSizing = true;
            ending.fontSizeMin = 14;
            ending.fontSizeMax = 20;
            Set(so, "endingText", ending);
            so.ApplyModifiedPropertiesWithoutUndo();
            return view;
        }

        static Image RowIcon(RectTransform row, string name, float centerX, float size)
        {
            var rt = NewUI(name, row);
            rt.anchorMin = rt.anchorMax = new Vector2(0, 0.5f);
            rt.anchoredPosition = new Vector2(centerX, 0);
            rt.sizeDelta = new Vector2(size, size);
            var image = AddImage(rt, null, Color.clear);
            image.preserveAspect = true;
            return image;
        }

        static RectTransform RowCell(RectTransform row, string name, float x, float width)
        {
            var rt = NewUI(name, row);
            rt.anchorMin = new Vector2(0, 0);
            rt.anchorMax = new Vector2(0, 1);
            rt.pivot = new Vector2(0, 0.5f);
            rt.anchoredPosition = new Vector2(x, 0);
            rt.sizeDelta = new Vector2(width, 0);
            return rt;
        }

        // 늘려 쓰는 바탕 그림의 9-slice 테두리(px, 왼·아래·오른·위)
        static void SetSliceBorder(string path, Vector4 border)
        {
            if (!(AssetImporter.GetAtPath(path) is TextureImporter importer) || importer.spriteBorder == border) return;
            importer.spriteBorder = border;
            importer.SaveAndReimport();
        }
    }
}
