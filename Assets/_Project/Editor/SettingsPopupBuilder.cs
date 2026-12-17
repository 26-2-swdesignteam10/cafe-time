using System.Collections.Generic;
using System.IO;
using System.Linq;
using CafeTime.Core;
using CafeTime.UI;
using TMPro;
using UnityEditor;
using UnityEditor.U2D.Sprites;
using UnityEngine;
using UnityEngine.UI;

namespace CafeTime.EditorTools
{
    public static class SettingsPopupBuilder
    {
        const string Art = "Assets/_Project/Art/UI/Settings/";
        const string PrefabPath = "Assets/_Project/Prefabs/UI/SettingsPopup.prefab";
        static readonly Vector2 WindowSize = new Vector2(1448, 1086);
        static Dictionary<string, Sprite> sprites;

        [MenuItem("CafeTime/Build Settings Popup")]
        public static void Rebuild()
        {
            ImportAssets();
            var root = PrefabUtility.LoadPrefabContents(PrefabPath);
            try
            {
                while (root.transform.childCount > 0)
                    Object.DestroyImmediate(root.transform.GetChild(0).gameObject);
                Populate(root);
                PrefabUtility.SaveAsPrefabAsset(root, PrefabPath);
            }
            finally
            {
                PrefabUtility.UnloadPrefabContents(root);
            }
            Debug.Log("Settings popup rebuilt with sprite assets.");
        }

        public static GameObject Create(Transform canvas)
        {
            ImportAssets();
            var root = new GameObject("SettingsPopup", typeof(RectTransform), typeof(Image), typeof(SettingsPopup));
            root.transform.SetParent(canvas, false);
            var rect = (RectTransform)root.transform;
            rect.anchorMin = Vector2.zero;
            rect.anchorMax = Vector2.one;
            rect.offsetMin = rect.offsetMax = Vector2.zero;
            Populate(root);
            return root;
        }

        static void Populate(GameObject root)
        {
            root.GetComponent<Image>().color = new Color(0, 0, 0, 0.55f);
            var window = At(root.transform, "Window", 0, 0, WindowSize.x, WindowSize.y);
            window.anchorMin = window.anchorMax = window.pivot = new Vector2(0.5f, 0.5f);
            window.anchoredPosition = Vector2.zero;
            window.localScale = new Vector3(0.8f, 0.8f, 1);
            window.gameObject.AddComponent<Image>().sprite = sprites["Panel"];
            var so = new SerializedObject(root.GetComponent<SettingsPopup>());
            Set(so, "soundTabButton", Button(window, "SoundTabButton", "SoundSelected", 108, 294, 294, 151));
            Set(so, "keyTabButton", Button(window, "KeyTabButton", "KeyNormal", 108, 449, 294, 148));
            Set(so, "soundNormalSprite", sprites["SoundNormal"]);
            Set(so, "soundSelectedSprite", sprites["SoundSelected"]);
            Set(so, "keyNormalSprite", sprites["KeyNormal"]);
            Set(so, "keySelectedSprite", sprites["KeySelected"]);

            var sound = At(window, "SoundTab", 0, 0, WindowSize.x, WindowSize.y);
            Picture(sound, "MasterLabel", 440, 332, 295, 83);
            Picture(sound, "BgmLabel", 440, 474, 270, 82);
            Picture(sound, "SfxLabel", 440, 615, 240, 82);
            Set(so, "soundTab", sound.gameObject);
            Set(so, "masterSlider", VolumeSlider(sound, "MasterSlider", 350));
            Set(so, "bgmSlider", VolumeSlider(sound, "BgmSlider", 484));
            Set(so, "sfxSlider", VolumeSlider(sound, "SfxSlider", 626));

            BuildKeyTab(window, so);
            BuildGraphicsTab(window, so);
            Set(so, "confirmButton", Button(window, "ConfirmButton", "Confirm", 486, 786, 335, 139));
            Set(so, "cancelButton", Button(window, "CancelButton", "Cancel", 832, 786, 310, 139));
            Set(so, "closeButton", Button(window, "CloseButton", "Close", 1252, 128, 130, 130));
            so.ApplyModifiedPropertiesWithoutUndo();
        }

        // 단축키 탭 (ADR-0085): 왼쪽 이동 4줄, 오른쪽 영업 4줄. 키캡을 누르면 새 키를 기다린다. 순서 = GameAction
        static readonly string[] KeyLabels = { "위로", "아래로", "왼쪽으로", "오른쪽으로", "상호작용", "주문 내역", "레시피북", "연습 안내 접기" };
        static readonly string[] KeySprites = { "KeyRow", "KeyCap", "KeyCapListening", "KeyHeadingMove", "KeyHeadingWork", "ResetKeys" };

        static void BuildKeyTab(RectTransform window, SerializedObject so)
        {
            const float left = 450, right = 880, top = 352, step = 80;
            var tab = At(window, "KeyTab", 0, 0, WindowSize.x, WindowSize.y);
            Set(so, "keyTab", tab.gameObject);
            Heading(tab, "KeyHeadingMove", left + 6);
            Heading(tab, "KeyHeadingWork", right + 6);
            var buttons = new Object[KeyLabels.Length];
            var texts = new Object[KeyLabels.Length];
            for (int i = 0; i < KeyLabels.Length; i++)
            {
                var row = Picture(tab, "KeyRow", i < 4 ? left : right, top + i % 4 * step, 410, 72);
                row.name = $"Key{(GameAction)i}";
                row.type = Image.Type.Sliced;
                Text(row.transform, "Label", 24, 0, 220, 72, KeyLabels[i], 28, TextAlignmentOptions.Left);
                var button = Button(row.transform, "KeyButton", "KeyCap", 252, 8, 144, 56);
                button.image.type = Image.Type.Sliced;
                var text = Text(button.transform, "Key", 8, 0, 128, 50, KeyBindings.Label(KeyBindings.Defaults[i]), 26, TextAlignmentOptions.Center);
                text.enableAutoSizing = true; // "오른쪽 Shift" 처럼 긴 이름
                text.fontSizeMin = 14;
                text.fontSizeMax = 26;
                buttons[i] = button;
                texts[i] = text;
            }
            SetArray(so, "keyButtons", buttons);
            SetArray(so, "keyTexts", texts);
            Set(so, "keyCap", sprites["KeyCap"]);
            Set(so, "keyCapListening", sprites["KeyCapListening"]);
            Text(tab, "Fixed", left, 676, 840, 34, "고정 키   방향키: 이동   ESC: 닫기, 일시정지   Enter: 결제   손 칸 오른쪽 클릭: 버리기", 22, TextAlignmentOptions.Left);
            Set(so, "keyHint", Text(tab, "Hint", left, 716, 550, 56, "", 24, TextAlignmentOptions.Left));
            Set(so, "resetKeysButton", Button(tab, "ResetKeysButton", "ResetKeys", 1020, 712, 270, 64));
            tab.gameObject.SetActive(false);
        }

        static void Heading(Transform tab, string sprite, float x)
        {
            var size = sprites[sprite].rect.size;
            Picture(tab, sprite, x, 300, size.x, size.y);
        }

        static TextMeshProUGUI Text(Transform parent, string name, float x, float y, float width, float height, string value, float size, TextAlignmentOptions align)
        {
            var text = At(parent, name, x, y, width, height).gameObject.AddComponent<TextMeshProUGUI>();
            text.font = BuilderUtil.GameFont;
            text.text = value;
            text.fontSize = size;
            text.alignment = align;
            text.textWrappingMode = TextWrappingModes.NoWrap;
            text.color = new Color32(0x3E, 0x27, 0x1A, 0xFF);
            text.raycastTarget = false;
            return text;
        }

        // HUD 버튼 위 단축키 표시에도 쓰는 키캡 그림 (CafeUiBuilder)
        internal static Sprite KeyCapSprite()
        {
            sprites ??= new Dictionary<string, Sprite>();
            Import("KeyCap", null);
            return sprites["KeyCap"];
        }

        static void SetArray(SerializedObject so, string name, Object[] values) => BuilderUtil.SetArray(so, name, values);

        static readonly string[] GraphicsSprites = { "GraphicsNormal", "GraphicsSelected", "ScreenModeLabel", "ResolutionLabel", "VSyncLabel", "ArrowLeft", "ArrowRight", "ValueBox" };

        // 그래픽 탭: 화면 모드 / 해상도 / 수직 동기화를 좌우 화살표로 고른다 (2026-12-10). 그림이 없으면 탭을 만들지 않는다
        static void BuildGraphicsTab(RectTransform window, SerializedObject so)
        {
            if (GraphicsSprites.Any(n => !sprites.ContainsKey(n))) return;
            Set(so, "graphicsTabButton", Button(window, "GraphicsTabButton", "GraphicsNormal", 108, 603, 294, 150));
            Set(so, "graphicsNormalSprite", sprites["GraphicsNormal"]);
            Set(so, "graphicsSelectedSprite", sprites["GraphicsSelected"]);
            var tab = At(window, "GraphicsTab", 0, 0, WindowSize.x, WindowSize.y);
            Set(so, "graphicsTab", tab.gameObject);
            var rows = new[] { ("ScreenMode", "ScreenModeLabel", 350f), ("Resolution", "ResolutionLabel", 484f), ("VSync", "VSyncLabel", 626f) };
            foreach (var (key, label, y) in rows)
            {
                var labelImage = Picture(tab, label, 440, y - 10, 300, 82);
                labelImage.preserveAspect = true;
                labelImage.rectTransform.pivot = new Vector2(0, 1);
                Set(so, char.ToLower(key[0]) + key.Substring(1) + "Prev", Button(tab, key + "Prev", "ArrowLeft", 766, y, 72, 72));
                var box = Picture(tab, "ValueBox", 850, y, 364, 72);
                box.name = key + "Value";
                var text = new GameObject("Text", typeof(RectTransform)).AddComponent<TextMeshProUGUI>();
                text.transform.SetParent(box.transform, false);
                var rt = text.rectTransform;
                rt.anchorMin = Vector2.zero; rt.anchorMax = Vector2.one; rt.offsetMin = rt.offsetMax = Vector2.zero;
                text.font = AssetDatabase.LoadAssetAtPath<TMP_FontAsset>("Assets/_Project/Art/Fonts/Jua SDF.asset");
                text.fontSize = 32;
                text.alignment = TextAlignmentOptions.Center;
                text.color = new Color32(0x3E, 0x27, 0x1A, 0xFF);
                text.raycastTarget = false;
                Set(so, char.ToLower(key[0]) + key.Substring(1) + "Text", text);
                Set(so, char.ToLower(key[0]) + key.Substring(1) + "Next", Button(tab, key + "Next", "ArrowRight", 1226, y, 72, 72));
            }
            tab.gameObject.SetActive(false);
        }

        static Slider VolumeSlider(Transform parent, string name, float y)
        {
            var root = At(parent, name, 766, y, 532, 72);
            var track = Picture(root, "Track", 0, 16, 532, 40);
            var fill = Picture(root, "Fill", 0, 16, 532, 40);
            fill.type = Image.Type.Filled;
            fill.fillMethod = Image.FillMethod.Horizontal;
            fill.fillOrigin = 0;
            fill.rectTransform.anchorMin = Vector2.zero;
            fill.rectTransform.anchorMax = Vector2.one;
            fill.rectTransform.pivot = new Vector2(0.5f, 0.5f);
            fill.rectTransform.offsetMin = new Vector2(0, 16);
            fill.rectTransform.offsetMax = new Vector2(0, -16);
            var handleArea = At(root, "HandleArea", 24, 0, 484, 72);
            var handle = Picture(handleArea, "Handle", 0, 3, 58, 66);
            handle.preserveAspect = true;
            handle.raycastTarget = true;
            var handleRect = handle.rectTransform;
            handleRect.pivot = new Vector2(0.5f, 0.5f);
            handleRect.anchorMin = Vector2.zero;
            handleRect.anchorMax = new Vector2(0, 1);
            handleRect.sizeDelta = new Vector2(58, -6);
            handleRect.anchoredPosition = Vector2.zero;
            track.raycastTarget = true;
            var slider = root.gameObject.AddComponent<Slider>();
            slider.targetGraphic = handle;
            slider.fillRect = fill.rectTransform;
            slider.handleRect = handleRect;
            slider.direction = Slider.Direction.LeftToRight;
            slider.value = 1;
            return slider;
        }

        static RectTransform At(Transform parent, string name, float x, float y, float width, float height)
        {
            var go = new GameObject(name, typeof(RectTransform));
            var rect = (RectTransform)go.transform;
            rect.SetParent(parent, false);
            rect.anchorMin = rect.anchorMax = rect.pivot = new Vector2(0, 1);
            rect.anchoredPosition = new Vector2(x, -y);
            rect.sizeDelta = new Vector2(width, height);
            return rect;
        }

        static Image Picture(Transform parent, string sprite, float x, float y, float width, float height)
        {
            var image = At(parent, sprite, x, y, width, height).gameObject.AddComponent<Image>();
            image.sprite = sprites[sprite];
            image.raycastTarget = false;
            return image;
        }

        static Button Button(Transform parent, string name, string sprite, float x, float y, float width, float height)
        {
            var image = Picture(parent, sprite, x, y, width, height);
            image.name = name;
            image.raycastTarget = true;
            var button = image.gameObject.AddComponent<Button>();
            var colors = button.colors;
            colors.highlightedColor = new Color32(255, 241, 215, 255);
            colors.pressedColor = new Color32(216, 178, 133, 255);
            colors.selectedColor = Color.white;
            button.colors = colors;
            return button;
        }

        static void Set(SerializedObject so, string name, Object value)
        {
            so.FindProperty(name).objectReferenceValue = value;
        }

        static void ImportAssets()
        {
            sprites = new Dictionary<string, Sprite>();
            Import("Reference", new[]
            {
                Slice("MasterLabel", 440, 332, 295, 83),
                Slice("BgmLabel", 440, 474, 270, 82),
                Slice("SfxLabel", 440, 615, 240, 82)
            });
            foreach (var name in new[] { "Panel", "SoundNormal", "SoundSelected", "KeyNormal", "KeySelected", "Confirm", "Cancel", "Track", "Fill", "Handle", "Close" }.Concat(KeySprites))
                Import(name, null);
            foreach (var name in GraphicsSprites)
                if (File.Exists(Art + name + ".png")) Import(name, null);
        }

        static SpriteRect Slice(string name, float x, float y, float width, float height)
        {
            // Source rectangles use top-left coordinates; Unity uses bottom-left coordinates.
            return new SpriteRect { name = name, rect = new Rect(x, WindowSize.y - y - height, width, height) };
        }

        static void Import(string file, SpriteRect[] rects)
        {
            var path = Art + file + ".png";
            var texture = new Texture2D(2, 2);
            texture.LoadImage(File.ReadAllBytes(path));
            if (rects == null)
            {
                var bounds = new Rect(0, 0, texture.width, texture.height);
                if (file != "Panel")
                {
                    var pixels = texture.GetPixels32();
                    int left = texture.width, bottom = texture.height, right = 0, top = 0;
                    for (int y = 0; y < texture.height; y++)
                    for (int x = 0; x < texture.width; x++)
                    {
                        if (pixels[y * texture.width + x].a < 16) continue;
                        left = Mathf.Min(left, x); right = Mathf.Max(right, x);
                        bottom = Mathf.Min(bottom, y); top = Mathf.Max(top, y);
                    }
                    left = Mathf.Max(0, left - 4); bottom = Mathf.Max(0, bottom - 4);
                    right = Mathf.Min(texture.width - 1, right + 4); top = Mathf.Min(texture.height - 1, top + 4);
                    bounds = new Rect(left, bottom, right - left + 1, top - bottom + 1);
                }
                rects = new[] { new SpriteRect { name = file, rect = bounds } };
                if (file == "KeyRow") rects[0].border = new Vector4(24, 24, 24, 24);
                else if (file.StartsWith("KeyCap")) rects[0].border = new Vector4(20, 0, 20, 0);
            }
            Object.DestroyImmediate(texture);
            AssetDatabase.ImportAsset(path);
            var importer = (TextureImporter)AssetImporter.GetAtPath(path);
            importer.textureType = TextureImporterType.Sprite;
            importer.spriteImportMode = SpriteImportMode.Multiple;
            var settings = new TextureImporterSettings();
            importer.ReadTextureSettings(settings);
            settings.spriteMeshType = SpriteMeshType.FullRect;
            importer.SetTextureSettings(settings);
            importer.filterMode = FilterMode.Point;
            importer.textureCompression = TextureImporterCompression.Uncompressed;
            importer.mipmapEnabled = false;
            importer.alphaIsTransparency = true;
            importer.npotScale = TextureImporterNPOTScale.None;
            importer.maxTextureSize = 2048;
            var factories = new SpriteDataProviderFactories();
            factories.Init();
            var provider = factories.GetSpriteEditorDataProviderFromObject(importer);
            provider.InitSpriteEditorDataProvider();
            var previous = provider.GetSpriteRects();
            foreach (var rect in rects)
            {
                rect.spriteID = previous.FirstOrDefault(r => r.name == rect.name)?.spriteID ?? GUID.Generate();
                rect.alignment = SpriteAlignment.Center;
                rect.pivot = new Vector2(0.5f, 0.5f);
            }
            provider.SetSpriteRects(rects);
            provider.GetDataProvider<ISpriteNameFileIdDataProvider>().SetNameFileIdPairs(
                rects.Select(r => new SpriteNameFileIdPair(r.name, r.spriteID)));
            provider.Apply();
            importer.SaveAndReimport();
            foreach (var sprite in AssetDatabase.LoadAllAssetsAtPath(path).OfType<Sprite>())
                sprites[sprite.name] = sprite;
        }
    }
}
