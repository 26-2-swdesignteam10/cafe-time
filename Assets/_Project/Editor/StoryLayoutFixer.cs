using CafeTime.Story;
using UnityEditor;
using UnityEditor.SceneManagement;
using UnityEngine;
using UnityEngine.UI;

namespace CafeTime.EditorTools
{
    // CafeTime > Fix Story Layout : 손으로 만든 Story 씬의 대화창 폭과 DAY 배지를 고친다 (2026-12-10 사용자 요청, 씬 작성자 동의)
    //  - 대화창이 2000px 이라 1920 화면에서 옆이 잘려 1800px 로 줄인다
    //  - DAY 글자 뒤에 배지 그림(Art/Story/DayBadge.png)을 깐다
    public static class StoryLayoutFixer
    {
        const string ScenePath = "Assets/_Project/Scenes/Story.unity";
        const string BadgePath = "Assets/_Project/Art/Story/DayBadge.png";
        const float DialogueWidth = 1800f;

        [MenuItem("CafeTime/Fix Story Layout")]
        public static void Fix()
        {
            if (!EditorSceneManager.SaveCurrentModifiedScenesIfUserWantsTo()) return;
            var scene = EditorSceneManager.OpenScene(ScenePath, OpenSceneMode.Single);
            var manager = Object.FindFirstObjectByType<StoryManager>();
            var so = new SerializedObject(manager);

            foreach (var rt in Object.FindObjectsByType<RectTransform>(FindObjectsInactive.Include, FindObjectsSortMode.None))
                if (rt.name == "DialoguePanel" && rt.sizeDelta.x > DialogueWidth)
                    rt.sizeDelta = new Vector2(DialogueWidth, rt.sizeDelta.y);

            var dayText = so.FindProperty("dayText").objectReferenceValue as TMPro.TMP_Text;
            if (dayText != null && so.FindProperty("dayBadge").objectReferenceValue == null)
            {
                BuilderUtil.PrepareSprites("Assets/_Project/Art/Story", FilterMode.Bilinear);
                var sprite = AssetDatabase.LoadAssetAtPath<Sprite>(BadgePath);
                var textRt = dayText.rectTransform;
                var badge = new GameObject("DayBadge", typeof(RectTransform), typeof(Image));
                var badgeRt = (RectTransform)badge.transform;
                badgeRt.SetParent(textRt.parent, false);
                badgeRt.SetSiblingIndex(textRt.GetSiblingIndex()); // 글자보다 뒤에 그린다
                badgeRt.anchorMin = textRt.anchorMin;
                badgeRt.anchorMax = textRt.anchorMax;
                badgeRt.pivot = textRt.pivot;
                badgeRt.anchoredPosition = textRt.anchoredPosition;
                badgeRt.sizeDelta = new Vector2(460, 144);
                var image = badge.GetComponent<Image>();
                image.sprite = sprite;
                image.preserveAspect = true;
                image.raycastTarget = false;
                if (sprite == null) image.color = new Color32(0x3E, 0x27, 0x1A, 0xF0);
                dayText.color = BuilderUtil.Cream;
                dayText.fontSize = 56;
                dayText.alignment = TMPro.TextAlignmentOptions.Center;
                so.FindProperty("dayBadge").objectReferenceValue = badge;
                so.ApplyModifiedPropertiesWithoutUndo();
            }

            EditorSceneManager.MarkSceneDirty(scene);
            EditorSceneManager.SaveScene(scene);
            Debug.Log("Story 씬 대화창 폭·DAY 배지 수정 완료");
        }
    }
}
