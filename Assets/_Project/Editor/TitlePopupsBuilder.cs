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

        // 게임 설명과 설정 창만 다시 만든다 (닉네임·랭킹 프리팹은 그대로)
        [MenuItem("CafeTime/Build Guide And Settings")]
        public static void RebuildGuideAndSettings()
        {
            Rebuild("HowToPopup", PopulateHowTo);
            SettingsPopupBuilder.Rebuild();
            Debug.Log("게임 설명 · 설정 팝업 프리팹을 다시 만들었습니다.");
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

        // 게임 설명 만화책 1620x900 (SFR-005, ADR-0086). ComicPanel.png 제목 간판은 y 92까지, 안쪽 종이는 x 60~1560, y 100~850.
        // 장마다 소제목 이미지 + 네 컷(그림 + 한두 줄 설명). ◀ ▶ 로 넘긴다 (GuideBook). 키 이름은 {Interact} 처럼 적으면 지금 단축키로 바뀐다
        const string HowToArt = ArtRoot + "/HowTo";
        const string ComicArt = HowToArt + "/Comic";

        static readonly (string name, string[] captions)[] ComicPages =
        {
            ("Story", new[]
            {
                "퇴직금으로 작은 베이커리 카페를 열었어요.",
                "그런데 해외 전쟁으로 주식이 폭락!",
                "이제 카페 매출만으로 매일 임대료를 내야 해요.",
                "<b>15일</b>을 버티면 엔딩! 임대료는 날마다 올라요.",
            }),
            ("Flow", new[]
            {
                "<b>영업 준비</b>\n장비를 올리고 알바생을 고용해요. 첫날은 바로 영업!",
                "<b>09:00 영업 시작</b>\n손님을 맞아요.",
                "<b>20:00 입장 마감</b>\n21:00을 넘기면 감점, 22:00에는 강제 종료돼요.",
                "<b>하루 정산</b>\n임대료를 내면 자동으로 저장돼요.",
            }),
            ("Controls", new[]
            {
                "<b>{Move}</b> 또는 방향키로 움직여요.",
                "기기 앞에서 <b>{Interact}</b> 키를 누르면 화면이 열려요. 닫기는 <b>ESC</b>",
                "기기 화면에서는 마우스로 누르거나 끌어요.",
                "물건은 손 칸 4개에 들어요. 오른쪽 클릭으로 버려요.",
            }),
            ("Order", new[]
            {
                "맨 앞 손님의 게이지가 다 줄기 전에 <b>포스기</b>로 가요.",
                "손님이 말하는 메뉴를 잘 봐요.",
                "포스기에서 똑같이 골라 결제해요. 커피는 <b>HOT/ICE</b>도 골라요.",
                "손님이 자리에 앉아요. 주문은 <b>{Orders}</b> 키로 다시 봐요.",
            }),
            ("Request", new[]
            {
                "DAY 6부터 손님이 특별한 부탁을 해요.",
                "메뉴를 담은 뒤 <b>요청사항</b> 줄에서 버튼을 켜요.",
                "덜 달게는 시럽 절반, 시럽 추가는 1.5배. 연하게는 물 2배, 우유 1.5배!",
                "샷 추가는 샷을 하나 더. 하트와 로제타는 라떼아트로 그려요.",
            }),
            ("Coffee", new[]
            {
                "포터필터를 끼우고 원두를 갈아요.",
                "탬퍼로 꾹 눌러요.",
                "머신에 끼워 샷 컵에 추출해요.",
                "얼음은 제빙기, 물은 정수기! 받는 동안 다른 일을 해도 돼요.",
            }),
            ("DrinkRoom", new[]
            {
                "HOT 컵이나 ICE 컵을 저울에 올려요.",
                "재료를 눌러 정해진 양만큼 넣어요. 샷과 얼음은 손 칸에서 끌어요.",
                "양과 순서는 <b>{Recipe}</b> 키로 레시피에서 확인해요.",
                "<b>완성!</b> 양과 순서가 맞을수록 등급이 높아요.",
            }),
            ("Serve", new[]
            {
                "완성한 음료를 <b>픽업대</b>의 주문 번호 쟁반에 올려요.",
                "쟁반째 들어요. 여러 개도 한 번에!",
                "같은 번호표가 선 테이블에서 <b>{Interact}</b> 키로 전달해요.",
                "빨리 낼수록 만족도가 높고, 팁을 받기도 해요.",
            }),
            ("Cleanup", new[]
            {
                "<b>퇴식구</b> 쟁반의 쓰레기는 버리고 컵은 손으로 가져가요.",
                "<b>설거지실</b>에서 수세미로 문질러요.",
                "마르면 선반으로 돌아가요. 컵이 없으면 음료를 못 만들어요!",
                "청소 요청이 뜬 테이블은 행주를 들고 가서 닦아요.",
            }),
            ("Events", new[]
            {
                "DAY 3부터 거의 매일 이벤트가 하나씩! <b>인플루언서</b>에게 대표 메뉴를 내요.",
                "<b>진상 손님</b>이 불만을 말하면 어떻게 할지 골라요.",
                "DAY 6부터 <b>단체 주문</b>과 <b>점심 러시</b>가 몰려와요.",
                "DAY 11부터 <b>까다로운 단골</b>! 음료 2잔으로 만족시켜요.",
            }),
            ("Boss", new[]
            {
                "<b>DAY 5, 10, 15</b>에는 보스가 찾아와요.",
                "DAY 10은 테이블이 3개! 시간 안에 쟁반을 내요.",
                "DAY 15에는 기기가 고장 나요. 기기 앞에서 <b>{Interact}</b> 키로 수리해요.",
                "빠르고 완벽할수록 HP가 많이 줄어요. 지면 그날을 다시 해요.",
            }),
            ("Staff", new[]
            {
                "<b>민지</b>\n어질러진 테이블을 닦아요.",
                "<b>도윤</b> (DAY 6부터)\n다 채운 쟁반을 서빙해요.",
                "<b>혜선</b> (DAY 11부터)\n음료를 완벽하게 만들어요.",
                "알바생은 하루 2명까지, 장비는 3단계까지 올릴 수 있어요.",
            }),
            ("Score", new[]
            {
                "음료 등급, 속도, 주문 정확도로 만족도가 정해져요.",
                "평판이 높으면 손님이 더 자주 오고 팁도 늘어요.",
                "손님 이탈, 청소 미처리, 재료 버리기는 감점이에요.",
                "임대료와 일당을 못 내면 카페는 문을 닫아요.",
            }),
        };

        static void PopulateHowTo(GameObject root)
        {
            PrepareSprites(HowToArt);
            PrepareSprites(ComicArt, FilterMode.Bilinear); // 640x640 일러스트를 절반 크기로 보여 주므로 부드럽게
            var dim = root.GetComponent<Image>();
            dim.sprite = null;
            dim.color = new Color(0, 0, 0, 0.5f);
            const float windowW = 1620;
            var window = Centered("Window", root.transform, 0, 0, windowW, 900);
            AddImage(window, LoadSprite($"{HowToArt}/ComicPanel.png"), Cream, true);
            var so = new SerializedObject(root.GetComponent<Popup>());

            var pages = new List<GameObject>();
            foreach (var (name, captions) in ComicPages) pages.Add(ComicPage(window, name, captions));
            var practice = PracticePage(window);
            pages.Add(practice.gameObject);
            var practiceButton = AddButton(TopLeft("PracticeButton", practice, 1080, 560, 372, 100), LoadSprite($"{HowToArt}/PracticeButton.png"), Cream);

            // 아래쪽 가운데: ◀ 점 점 점 ▶
            const float navY = 730, dotSize = 24, dotGap = 14, arrowSize = 80;
            float dotsWidth = pages.Count * dotSize + (pages.Count - 1) * dotGap;
            float dotsX = (windowW - dotsWidth) / 2;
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

            Set(so, "closeButton", AddButton(TopLeft("CloseButton", window, 1478, 62, 70, 70), LoadSprite($"{ArtRoot}/Settings/Close.png"), Cream));
            so.ApplyModifiedPropertiesWithoutUndo();
        }

        static RectTransform NewPage(RectTransform window, string name)
        {
            var page = NewUI($"Page{name}", window);
            Stretch(page);
            Label(page, "Heading", LoadSprite($"{HowToArt}/Heading{name}.png"), 92, 136, PivotLeft, 0.6f);
            return page;
        }

        // 네 컷 한 장. 카드 345x500: 위 321x321 그림 자리, 아래 설명
        static GameObject ComicPage(RectTransform window, string name, string[] captions)
        {
            const float cardW = 345, cardH = 500, gap = 20, cardX = 90, cardY = 185, pictureSize = 321, inset = 12;
            var page = NewPage(window, name);
            for (int i = 0; i < captions.Length; i++)
            {
                var card = TopLeft($"Card{i + 1}", page, cardX + i * (cardW + gap), cardY, cardW, cardH);
                AddImage(card, LoadSprite($"{HowToArt}/ComicCard.png"), Cream);
                AddImage(TopLeft("Picture", card, inset, inset, pictureSize, pictureSize), LoadSprite($"{ComicArt}/{name}{i + 1}.png"), TextBrown);
                AddImage(TopLeft("Number", card, -14, -14, 60, 60), LoadSprite($"{HowToArt}/ComicNumber{i + 1}.png"), Warning);
                var text = Body(card, "Caption", 20, 345, cardW - 40, 138, 28);
                text.alignment = TextAlignmentOptions.Center;
                AddKeyHint(text, captions[i]);
            }
            return page.gameObject;
        }

        // 마지막 장: 큰 그림 + 연습 튜토리얼 안내와 시작 버튼
        static RectTransform PracticePage(RectTransform window)
        {
            var page = NewPage(window, "Practice");
            AddImage(TopLeft("Picture", page, 90, 190, 880, 496), LoadSprite($"{HowToArt}/PracticeIllustration.png"), Cream);
            AddKeyHint(Body(page, "Body", 1010, 200, 510, 340, 28),
                "<b>처음이라면 직접 해 보세요!</b>\n\n" +
                "주문부터 서빙, 정리까지 한 바퀴 해 봐요.\n" +
                "시간이 흐르지 않고 손님도 떠나지 않아요.\n" +
                "저장한 게임에는 영향이 없어요.\n" +
                "안내는 <b>{ToggleHelp}</b> 키로 접을 수 있어요.");
            return page;
        }

        static TextMeshProUGUI Body(RectTransform parent, string name, float x, float y, float width, float height, float size)
        {
            var t = AddText(TopLeft(name, parent, x, y, width, height), "", size, DarkCoffee, TextAlignmentOptions.TopLeft);
            t.textWrappingMode = TextWrappingModes.Normal;
            t.enableAutoSizing = true; // 문구가 길어도 칸 안에 들어가게
            t.fontSizeMin = 17;
            t.fontSizeMax = size;
            t.lineSpacing = 4;
            return t;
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
