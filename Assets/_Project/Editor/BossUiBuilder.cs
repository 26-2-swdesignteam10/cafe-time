using CafeTime.Cafe;
using UnityEditor;
using UnityEngine;
using static CafeTime.EditorTools.BuilderUtil;

namespace CafeTime.EditorTools
{
    // 구간 보스 UI (ADR-0081): 등장·대사 연출, 보스 HP 표시, 패배 화면, 기기 수리 창. CafeSceneBuilder 가 호출한다
    // 패배 화면과 수리 창의 전용 그림은 테마 아트 단계에서 만든다. 그전까지 기존 창 그림과 글자(TMP)로 표시한다
    public static class BossUiBuilder
    {
        const string Panel = "Assets/_Project/Art/UI/Quit/PanelBlank.png"; // 이벤트 대화창과 같은 칠판 간판 패널
        const string MainMenuButton = "Assets/_Project/Art/UI/Pause/MainMenuButton.png";
        const string Art = "Assets/_Project/Art/UI/Boss";
        internal const string SpriteDir = "Assets/_Project/Art/Sprites/Bosses";
        static readonly int[] Days = { 5, 10, 15 }; // 그림 파일 이름 = Boss{DAY}...
        static readonly Color Gold = new Color32(0xFF, 0xD5, 0x6B, 0xFF);
        const float W = 1100, H = 710;

        // 주문 내역 창의 보스 주문 영수증 종이. 위쪽 머리띠와 테두리는 고정하고 가운데만 늘린다
        internal static Sprite ReceiptPaper()
        {
            PrepareSprites(Art); // 먼저 Single 스프라이트로 바꿔야 한다. 나중에 바꾸면 씬에 저장한 참조가 끊어진다
            var path = $"{Art}/BossReceipt.png";
            if (AssetImporter.GetAtPath(path) is TextureImporter importer)
            {
                importer.spriteBorder = new Vector4(48, 64, 48, 164);
                importer.SaveAndReimport();
            }
            return LoadSprite(path);
        }

        public static void Build(GameObject business)
        {
            PrepareSprites(Art);
            var main = GameObject.Find("Canvas").transform;       // 기기 화면이 있는 캔버스
            var overlay = GameObject.Find("HudCanvas").transform; // 그 위
            var so = new SerializedObject(business.AddComponent<BossManager>());
            var looks = so.FindProperty("looks");
            looks.arraySize = Days.Length;
            for (int i = 0; i < Days.Length; i++)
            {
                var look = looks.GetArrayElementAtIndex(i);
                look.FindPropertyRelative("day").intValue = Days[i];
                CafeSceneBuilder.FillLook(look.FindPropertyRelative("look"), $"{SpriteDir}/Boss{Days[i]}");
                look.FindPropertyRelative("cutIn").objectReferenceValue = LoadSprite($"{Art}/Boss{Days[i]}CutIn.png");
                look.FindPropertyRelative("hit").objectReferenceValue = LoadSprite($"{Art}/Boss{Days[i]}Hit.png");
                look.FindPropertyRelative("band").objectReferenceValue = LoadSprite($"{Art}/Boss{Days[i]}Band.png");
            }
            Set(so, "cutscene", BuildCutscene(overlay));
            Set(so, "hud", BuildHud(main));
            Set(so, "repair", BuildRepair(main));
            Set(so, "defeat", BuildDefeat(overlay));
            so.ApplyModifiedPropertiesWithoutUndo();
        }

        // 화면 오른쪽 아래, 양손 칸 오른쪽 (2026-12-17 사용자 요청)
        static BossHud BuildHud(Transform canvas)
        {
            var root = NewUI("BossHud", canvas);
            Stretch(root);
            root.SetAsFirstSibling(); // 기기 화면보다 아래
            var hud = root.gameObject.AddComponent<BossHud>();
            var panel = NewUI("Panel", root);
            panel.anchorMin = panel.anchorMax = panel.pivot = new Vector2(1, 0); // 화면 비율이 달라도 오른쪽 아래
            panel.anchoredPosition = new Vector2(-20, 20);
            panel.sizeDelta = new Vector2(620, 150);
            AddImage(panel, LoadSprite($"{Art}/HudFrame.png"), new Color32(0x3A, 0x10, 0x18, 0xFF));
            var so = new SerializedObject(hud);
            Set(so, "panel", panel.gameObject);
            Set(so, "nameText", AddText(TopLeft("Name", panel, 36, 14, 260, 40), "", 28, Cream, TMPro.TextAlignmentOptions.Left));
            Set(so, "hpText", AddText(TopLeft("HpText", panel, 324, 14, 260, 40), "", 26, Cream, TMPro.TextAlignmentOptions.Right));
            var fill = StationUiBuilder.Progress(panel, "HpGauge", 36, 60, 548);
            fill.color = Warning;
            Set(so, "hpFill", fill);
            var lag = Object.Instantiate(fill, fill.transform.parent); // 빨간 막대 뒤에 깔리는 밝은 막대
            lag.name = "Lag";
            lag.color = Gold;
            lag.transform.SetAsFirstSibling();
            Set(so, "hpLag", lag);
            Set(so, "statusText", AddText(TopLeft("Status", panel, 36, 84, 548, 28), "", 20, Cream, TMPro.TextAlignmentOptions.Left));
            Set(so, "warningText", AddText(TopLeft("Warning", panel, 36, 110, 548, 28), "", 20, Gold, TMPro.TextAlignmentOptions.Left));
            so.ApplyModifiedPropertiesWithoutUndo();
            return hud;
        }

        // 등장·대사 연출. 화면 비율이 달라도 띠와 검은 막대는 좌우 끝까지 닿게 늘린다. 흔들려도 가장자리가 비지 않게 80px 여유
        static BossCutscene BuildCutscene(Transform canvas)
        {
            var root = NewUI("BossCutscene", canvas);
            Stretch(root);
            var dim = root.gameObject.AddComponent<UnityEngine.UI.Image>(); // 뒤쪽 클릭 차단
            dim.color = Color.black;
            var cutscene = root.gameObject.AddComponent<BossCutscene>();
            var so = new SerializedObject(cutscene);
            Set(so, "dim", dim);
            var stage = NewUI("Stage", root);
            Stretch(stage);
            Set(so, "stage", stage);

            var band = AddImage(Strip("Band", stage, 0.5f, 60, 520), null, Color.clear);
            Set(so, "band", band);
            var vignette = AddImage(NewUI("Vignette", stage), LoadSprite($"{Art}/Vignette.png"), Color.clear);
            Stretch(vignette.rectTransform);
            vignette.rectTransform.offsetMin = Vector2.one * -40;
            vignette.rectTransform.offsetMax = Vector2.one * 40;
            vignette.color = new Color32(0xC8, 0x10, 0x18, 0xFF);
            Set(so, "vignette", vignette);

            // 보스 일러스트: 오른쪽 아래에 붙인다 (그림 900x1000)
            var boss = NewUI("Boss", stage);
            boss.anchorMin = boss.anchorMax = boss.pivot = new Vector2(1, 0);
            boss.anchoredPosition = new Vector2(-40, 0);
            boss.sizeDelta = new Vector2(900, 1000);
            Set(so, "boss", AddImage(boss, null, Color.clear));

            var title = NewUI("Title", stage);
            title.anchorMin = title.anchorMax = title.pivot = new Vector2(0, 0.5f);
            title.anchoredPosition = new Vector2(130, 60);
            title.sizeDelta = new Vector2(900, 260);
            Set(so, "title", title);
            Set(so, "dayText", AddText(TopLeft("Day", title, 0, 20, 900, 60), "", 46, Gold, TMPro.TextAlignmentOptions.Left));
            Set(so, "nameText", AddText(TopLeft("Name", title, 0, 80, 900, 170), "", 140, Cream, TMPro.TextAlignmentOptions.Left));

            // 경고: 줄무늬 두 줄 사이에 글자
            var warning = NewUI("Warning", stage);
            Stretch(warning);
            AddPlain(Strip("Back", warning, 0.5f, 0, 260), new Color32(0x18, 0x05, 0x08, 0xE6));
            var stripes = new RectTransform[2];
            for (int i = 0; i < 2; i++)
            {
                stripes[i] = Strip($"Stripe{i}", warning, 0.5f, i == 0 ? 150 : -150, 96, 560); // 한 칸(240px)만큼 흘러도 끝이 안 보이게
                AddImage(stripes[i], LoadSprite($"{Art}/HazardStripe.png"), Gold).type = UnityEngine.UI.Image.Type.Tiled;
            }
            SetArray(so, "stripes", stripes);
            Set(so, "warning", warning.gameObject);
            Set(so, "warningText", AddText(Strip("Text", warning, 0.5f, 0, 200), "보스 등장", 130, new Color32(0xFF, 0x5A, 0x4A, 0xFF)));

            var barTop = Strip("BarTop", stage, 1f, 40, 130);
            barTop.pivot = new Vector2(0.5f, 1f);
            AddPlain(barTop, Color.black);
            Set(so, "barTop", barTop);
            var barBottom = Strip("BarBottom", stage, 0f, -40, 130);
            barBottom.pivot = new Vector2(0.5f, 0f);
            AddPlain(barBottom, Color.black);
            Set(so, "barBottom", barBottom);

            Set(so, "damageText", AddText(Centered("Damage", stage, 60, 220, 500, 220), "", 190, new Color32(0xFF, 0xE0, 0x7A, 0xFF)));

            var panel = NewUI("Panel", stage);
            panel.anchorMin = panel.anchorMax = panel.pivot = new Vector2(0.5f, 0f);
            panel.anchoredPosition = new Vector2(0, 40);
            panel.sizeDelta = new Vector2(1500, 300);
            AddImage(panel, LoadSprite($"{Art}/TalkPanel.png"), new Color32(0x3A, 0x10, 0x18, 0xFF));
            Set(so, "panel", panel);
            Set(so, "speakerText", AddText(TopLeft("Speaker", panel, 80, 46, 900, 50), "", 38, Gold, TMPro.TextAlignmentOptions.Left));
            var dialogue = AddText(TopLeft("Dialogue", panel, 80, 104, 1340, 130), "", 36, Cream, TMPro.TextAlignmentOptions.TopLeft);
            dialogue.textWrappingMode = TMPro.TextWrappingModes.Normal;
            Set(so, "dialogueText", dialogue);

            var flash = NewUI("Flash", root);
            Stretch(flash);
            Set(so, "flash", AddPlain(flash, Color.white));
            so.ApplyModifiedPropertiesWithoutUndo();
            root.gameObject.SetActive(false);
            return cutscene;
        }

        // 좌우 끝까지 닿는 가로 띠. anchorY: 0 아래, 0.5 가운데, 1 위
        static RectTransform Strip(string name, Transform parent, float anchorY, float y, float height, float extraWidth = 80)
        {
            var rt = NewUI(name, parent);
            rt.anchorMin = new Vector2(0, anchorY);
            rt.anchorMax = new Vector2(1, anchorY);
            rt.anchoredPosition = new Vector2(0, y);
            rt.sizeDelta = new Vector2(extraWidth, height);
            return rt;
        }

        // 그림 없는 단색 면
        static UnityEngine.UI.Image AddPlain(RectTransform rt, Color color)
        {
            var image = rt.gameObject.AddComponent<UnityEngine.UI.Image>();
            image.color = color;
            image.raycastTarget = false;
            return image;
        }

        static RepairScreen BuildRepair(Transform canvas)
        {
            var (popup, window) = CafeUiBuilder.Window<RepairScreen>(canvas, "RepairScreen", LoadSprite(Panel), W, H);
            var so = new SerializedObject(popup);
            AddImage(TopLeft("Wrench", window, 130, 160, 128, 128), LoadSprite($"{Art}/RepairWrench.png"), Color.clear);
            AddText(TopLeft("Title", window, 100, 258, 900, 54), "기기 수리", 40, DarkCoffee);
            AddText(TopLeft("Hint", window, 100, 316, 900, 36), "바늘이 초록 구간에 올 때 스페이스 또는 클릭!", 26, TextBrown);
            var track = TopLeft("Track", window, 200, 385, 700, 60);
            AddImage(track, LoadSprite($"{Art}/RepairTrack.png"), DarkCoffee);
            if (AssetImporter.GetAtPath($"{Art}/RepairZone.png") is TextureImporter importer)
            {
                importer.spriteBorder = new Vector4(8, 0, 8, 0); // 구간 너비에 맞춰 가운데만 늘림
                importer.SaveAndReimport();
            }
            var zone = Part("Zone", track, 0f, LoadSprite($"{Art}/RepairZone.png"), -16f);
            zone.GetComponent<UnityEngine.UI.Image>().type = UnityEngine.UI.Image.Type.Sliced;
            Set(so, "zone", zone);
            Set(so, "needle", Part("Needle", track, 24f, LoadSprite($"{Art}/RepairNeedle.png"), 0f));
            Set(so, "countText", AddText(TopLeft("Count", window, 100, 470, 900, 50), "0 / 3", 34, DarkCoffee));
            so.ApplyModifiedPropertiesWithoutUndo();
            CafeUiBuilder.SetClose(popup, CafeUiBuilder.CloseButton(window, 945, 150));
            return popup;
        }

        // 막대 안 조각. 가로 위치는 RepairScreen 이 앵커로 정한다. height = 막대 높이에서 더하는 값
        static RectTransform Part(string name, Transform track, float width, Sprite sprite, float height)
        {
            var rt = NewUI(name, track);
            rt.anchorMin = Vector2.zero;
            rt.anchorMax = new Vector2(0, 1);
            rt.anchoredPosition = Vector2.zero;
            rt.sizeDelta = new Vector2(width, height);
            AddImage(rt, sprite, Cream);
            return rt;
        }

        static BossDefeatPopup BuildDefeat(Transform canvas)
        {
            var (popup, window) = CafeUiBuilder.Window<BossDefeatPopup>(canvas, "BossDefeatPopup", LoadSprite(Panel), W, H, dim: 0.7f);
            var so = new SerializedObject(popup);
            AddImage(TopLeft("Cup", window, 130, 155, 160, 160), LoadSprite($"{Art}/DefeatCup.png"), Color.clear);
            Set(so, "titleText", AddText(TopLeft("Title", window, 100, 252, 900, 60), "", 44, Warning));
            Set(so, "messageText", AddText(TopLeft("Message", window, 100, 322, 900, 90), "", 27, TextBrown));
            var retry = AddButton(TopLeft("RetryButton", window, 130, 440, 400, 92), LoadSprite($"{Art}/RetryButton.png"), new Color32(0xC4, 0x78, 0x16, 0xFF));
            Set(so, "retryButton", retry);
            Set(so, "retryText", StretchText(retry.transform, "Text", "", 32, Cream));
            Set(so, "mainMenuButton", AddButton(TopLeft("MainMenuButton", window, 570, 440, 400, 92), LoadSprite(MainMenuButton), Cream));
            so.ApplyModifiedPropertiesWithoutUndo();
            return popup;
        }
    }
}
