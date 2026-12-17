using System.Linq;
using CafeTime.Cafe;
using TMPro;
using UnityEditor;
using UnityEditor.SceneManagement;
using UnityEngine;
using UnityEngine.UI;
using static CafeTime.EditorTools.BuilderUtil;

namespace CafeTime.EditorTools
{
    // 연습 튜토리얼 안내 패널 (SFR-005, ADR-0067). 영업 씬 HudCanvas 맨 뒤(다른 HUD 아래)에 프리팹으로 둔다.
    // 패널은 클릭을 막지 않고(버튼만 받음) 화면 오른쪽 아래에 뜬다 (2026-12-03 사용자 요청). 튜토리얼이 아니면 TutorialDirector 가 끈다.
    // CafeTime > Add Tutorial Overlay : Cafe 씬을 다시 만들지 않고 패널만 다시 만들어 넣는다
    public static class TutorialOverlayBuilder
    {
        const string Art = "Assets/_Project/Art/UI/Tutorial";
        const string PrefabDir = "Assets/_Project/Prefabs/Cafe";
        const string PrefabPath = PrefabDir + "/TutorialOverlay.prefab";
        const string CafeScenePath = "Assets/_Project/Scenes/Cafe.unity";
        const string Name = "TutorialOverlay";
        const float PanelW = 640, PanelH = 377, Margin = 20; // 화면 오른쪽 아래. 양손 칸(아래 가운데)과 겹치지 않는다

        [MenuItem("CafeTime/Add Tutorial Overlay")]
        public static void AddToOpenScene()
        {
            var scene = UnityEngine.SceneManagement.SceneManager.GetActiveScene();
            if (EditorApplication.isPlaying || scene.path != CafeScenePath)
            {
                Debug.LogWarning("Play를 멈추고 Cafe 씬을 연 뒤 실행하세요.");
                return;
            }
            var hud = scene.GetRootGameObjects().FirstOrDefault(r => r.name == "HudCanvas");
            if (hud == null)
            {
                Debug.LogWarning("Cafe 씬에 HudCanvas 가 없습니다. 변경하지 않았습니다.");
                return;
            }
            var old = hud.transform.Find(Name);
            if (old != null) Object.DestroyImmediate(old.gameObject);
            Create(hud.transform);
            EditorSceneManager.MarkSceneDirty(scene);
            Debug.Log("연습 튜토리얼 안내 패널을 HudCanvas 에 넣었습니다. 씬을 저장하세요.");
        }

        // 프리팹을 새로 만들고 canvas 아래에 연결된 인스턴스를 둔다 (CafeUiBuilder 도 호출)
        public static GameObject Create(Transform canvas)
        {
            PrepareSprites(Art);
            var root = NewUI(Name, canvas);
            Stretch(root);
            root.SetAsFirstSibling(); // 양손 칸·주문 내역·토스트·일시정지가 위에 그려지도록

            var pointer = NewUI("Pointer", root);
            pointer.anchorMin = pointer.anchorMax = new Vector2(0.5f, 0.5f);
            pointer.pivot = new Vector2(0.5f, 0f); // 화살표 끝이 목표를 가리킨다
            pointer.sizeDelta = new Vector2(72, 72);
            AddImage(pointer, LoadSprite($"{Art}/PointerArrow.png"), Warning);

            var panel = NewUI("Panel", root);
            panel.anchorMin = panel.anchorMax = panel.pivot = new Vector2(1, 0);
            panel.anchoredPosition = new Vector2(-Margin, Margin);
            panel.sizeDelta = new Vector2(PanelW, PanelH);
            AddImage(panel, LoadSprite($"{Art}/GuidePanel.png"), Cream); // 패널은 클릭을 막지 않는다

            var progress = AddText(TopLeft("Progress", panel, 470, 22, 140, 40), "1 / 16", 24, TextBrown, TextAlignmentOptions.Right);
            var check = TopLeft("CheckMark", panel, 414, 18, 48, 48);
            AddImage(check, LoadSprite($"{Art}/CheckMark.png"), Color.green);
            var body = AddText(TopLeft("Body", panel, 32, 80, 576, 222), "", 22, TextBrown, TextAlignmentOptions.TopLeft);
            body.textWrappingMode = TextWrappingModes.Normal;
            body.enableAutoSizing = true;
            body.fontSizeMin = 15;
            body.fontSizeMax = 22;
            body.lineSpacing = 6;
            var quit = AddButton(TopLeft("QuitButton", panel, 32, 312, 140, 48), LoadSprite($"{Art}/QuitButton.png"), Cream);
            var next = AddButton(TopLeft("NextButton", panel, 448, 308, 160, 56), LoadSprite($"{Art}/NextButton.png"), Cream);
            var finish = AddButton(TopLeft("FinishButton", panel, 348, 308, 260, 56), LoadSprite($"{Art}/FinishButton.png"), Cream);

            // 접기 안내는 패널 밖 위에 둬서 패널을 접어도 보인다
            var hint = NewUI("HideHint", root);
            hint.anchorMin = hint.anchorMax = hint.pivot = new Vector2(1, 0);
            hint.anchoredPosition = new Vector2(-Margin, Margin + PanelH + 6);
            hint.sizeDelta = new Vector2(290, 36);
            AddImage(hint, null, new Color(0.15f, 0.08f, 0.04f, 0.8f));
            var hintText = NewUI("Text", hint);
            Stretch(hintText);
            AddKeyHint(AddText(hintText, "", 22, Cream), "{ToggleHelp} 키: 안내 접기/펴기"); // 키를 바꿀 수 있어 그림 대신 글자 (ADR-0085)

            var director = new SerializedObject(root.gameObject.AddComponent<TutorialDirector>());
            Set(director, "panel", panel);
            Set(director, "progressText", progress);
            Set(director, "bodyText", body);
            Set(director, "nextButton", next);
            Set(director, "finishButton", finish);
            Set(director, "quitButton", quit);
            Set(director, "checkMark", check.gameObject);
            Set(director, "pointer", pointer);
            director.ApplyModifiedPropertiesWithoutUndo();

            if (!AssetDatabase.IsValidFolder(PrefabDir)) AssetDatabase.CreateFolder("Assets/_Project/Prefabs", "Cafe");
            return PrefabUtility.SaveAsPrefabAssetAndConnect(root.gameObject, PrefabPath, InteractionMode.AutomatedAction);
        }
    }
}
