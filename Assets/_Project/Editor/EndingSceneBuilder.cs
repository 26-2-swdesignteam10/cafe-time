using CafeTime.Ending;
using TMPro;
using UnityEditor;
using UnityEngine;
using UnityEngine.UI;
using static CafeTime.EditorTools.BuilderUtil;

namespace CafeTime.EditorTools
{
    // CafeTime > Build Ending Scene : 엔딩 씬(SFR-073) 생성 (ADR-0006)
    // 전체 화면 그림 + 아래쪽 글상자(제목, 멘트) + 메인 메뉴로 버튼
    public static class EndingSceneBuilder
    {
        const string ScenePath = "Assets/_Project/Scenes/Ending.unity";
        const string Art = "Assets/_Project/Art/UI/Ending";

        static Sprite S(string name) => LoadSprite($"{Art}/{name}.png");

        [MenuItem("CafeTime/Build Ending Scene")]
        public static void Build()
        {
            if (GameFont == null) { Debug.LogError("폰트 에셋이 없습니다. CafeTime > Setup Fonts 를 먼저 실행하세요."); return; }
            if (!ConfirmOverwrite(ScenePath, "Ending 씬")) return;

            PrepareSprites(Art);
            var canvas = NewSceneWithCanvas(Color.black);
            var screen = canvas.gameObject.AddComponent<EndingScreen>();
            var so = new SerializedObject(screen);

            var background = NewUI("Background", canvas);
            Stretch(background);
            var image = background.gameObject.AddComponent<Image>();
            image.sprite = S("Ending01");
            image.raycastTarget = false;
            Set(so, "background", image);

            var box = Centered("TextBox", canvas, 0, -330, 1500, 300);
            AddImage(box, S("TextBox"), new Color32(0x3E, 0x27, 0x1A, 0xF0));
            Set(so, "title", Label(box, "Title", S("Title01"), 750, 100, PivotCenter));
            Set(so, "line", Label(box, "Line", S("Line01"), 750, 195, PivotCenter));

            var names = new[] { "01", "02", "03", "04" };
            SetArray(so, "backgrounds", System.Array.ConvertAll(names, n => (Object)S($"Ending{n}")));
            SetArray(so, "titles", System.Array.ConvertAll(names, n => (Object)S($"Title{n}")));
            SetArray(so, "lines", System.Array.ConvertAll(names, n => (Object)S($"Line{n}")));
            // 오른쪽 위 수익 내역 (ADR-0075): 아래 글상자와 같은 그림·색
            // 넓은 글상자 그림을 9-slice 로 늘려 테두리가 찌그러지지 않게 한다 (테두리는 원본 약 120px)
            if (AssetImporter.GetAtPath($"{Art}/TextBox.png") is TextureImporter importer && importer.spriteBorder == Vector4.zero)
            {
                importer.spriteBorder = new Vector4(150, 150, 150, 150);
                importer.SaveAndReimport();
            }
            var summary = TopLeft("SummaryBox", canvas, 1360, 40, 520, 300);
            var summaryImage = AddImage(summary, S("TextBox"), new Color32(0x3E, 0x27, 0x1A, 0xF0));
            summaryImage.type = Image.Type.Sliced;
            summaryImage.pixelsPerUnitMultiplier = 5f; // 테두리를 얇게 (원본 150px → 30px) 해 글자 칸을 넓힌다
            var labels = TopLeft("Labels", summary, 52, 52, 416, 196);
            var values = TopLeft("Values", summary, 52, 52, 416, 196);
            Set(so, "summaryBox", summary.gameObject);
            Set(so, "summaryLabels", AddText(labels, "보유금\n장비 가치\n<b>최종 수익</b>\n최종 평판", 32, Cream, TextAlignmentOptions.Left));
            Set(so, "summaryValues", AddText(values, "0원\n+0원\n<b>0원</b>\n★3.0", 32, Cream, TextAlignmentOptions.Right));
            Set(so, "mainMenuButton", AddButton(TopLeft("MainMenuButton", canvas, 1440, 590, 420, 96), S("MainMenuButton"), Cream));
            so.ApplyModifiedPropertiesWithoutUndo();

            SaveSceneAndAddToBuild(ScenePath);
            Debug.Log("Ending 씬 생성 완료: " + ScenePath);
        }
    }
}
