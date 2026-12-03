using CafeTime.Title;
using UnityEditor;
using UnityEngine;
using UnityEngine.UI;
using static CafeTime.EditorTools.BuilderUtil;

namespace CafeTime.EditorTools
{
    // 시작 화면 배경 애니메이션 배치 (SFR-001, 2026-12-03 사용자 요청). TitleSceneBuilder 가 배경 바로 위에 넣는다.
    // 좌표는 Art/Title/Fx/Layout.json (CafeInterior.png 1672x941 픽셀, 왼쪽 위 원점)을 옮겨 적은 값
    public static class TitleBackgroundFxBuilder
    {
        const string Fx = "Assets/_Project/Art/Title/Fx";
        const float ImageW = 1672, ImageH = 941;

        static readonly Vector2[] SteamSources = { new Vector2(61, 668), new Vector2(409, 537) };
        static readonly Vector2[] Lamps = { new Vector2(660, 128), new Vector2(1320, 180), new Vector2(1508, 139) };
        static readonly Rect Sunbeam = new Rect(455, 235, 678, 660);
        static readonly Rect PetalSpawn = new Rect(76, 532, 131, 104);
        static readonly (string file, Rect rect, Vector2 pivot)[] Vines =
        {
            ("Vine1", new Rect(550, 35, 48, 173), new Vector2(573, 35)),
            ("Vine2", new Rect(916, 35, 51, 106), new Vector2(950, 35)),
            ("Vine3", new Rect(1119, 35, 45, 91), new Vector2(1142, 35)),
        };

        public static void Add(Transform canvas)
        {
            PrepareImports();
            // 배경 그림(preserveAspect)이 실제로 보이는 영역과 같은 비율의 틀
            var area = NewUI("BackgroundFx", canvas);
            Stretch(area);
            var fitter = area.gameObject.AddComponent<AspectRatioFitter>();
            fitter.aspectMode = AspectRatioFitter.AspectMode.FitInParent;
            fitter.aspectRatio = ImageW / ImageH;

            // 덩굴 조각: 원본 자리에 그대로 겹치고 매달린 지점을 축으로 흔든다
            var vines = new RectTransform[Vines.Length];
            for (int i = 0; i < Vines.Length; i++)
            {
                var (file, r, pivot) = Vines[i];
                var vine = NewUI(file, area);
                vine.anchorMin = new Vector2(r.xMin / ImageW, 1 - r.yMax / ImageH);
                vine.anchorMax = new Vector2(r.xMax / ImageW, 1 - r.yMin / ImageH);
                vine.pivot = new Vector2((pivot.x - r.xMin) / r.width, 1 - (pivot.y - r.yMin) / r.height);
                vine.offsetMin = vine.offsetMax = Vector2.zero;
                AddImage(vine, LoadSprite($"{Fx}/{file}.png"), Color.clear);
                vines[i] = vine;
            }

            var glows = new Image[Lamps.Length];
            for (int i = 0; i < Lamps.Length; i++)
            {
                var glow = NewUI($"LampGlow{i + 1}", area);
                glow.anchorMin = glow.anchorMax = Uv(Lamps[i], flipY: true);
                glow.sizeDelta = new Vector2(150, 150);
                glows[i] = AddImage(glow, LoadSprite($"{Fx}/LampGlow.png"), Color.clear);
            }

            var so = new SerializedObject(area.gameObject.AddComponent<TitleBackgroundFx>());
            Set(so, "area", area);
            Set(so, "steam", LoadSprite($"{Fx}/Steam.png"));
            Set(so, "dust", LoadSprite($"{Fx}/Dust.png"));
            Set(so, "petal", LoadSprite($"{Fx}/Petal.png"));
            var sources = so.FindProperty("steamSources");
            sources.arraySize = SteamSources.Length;
            for (int i = 0; i < SteamSources.Length; i++) sources.GetArrayElementAtIndex(i).vector2Value = Uv(SteamSources[i], flipY: false);
            so.FindProperty("sunbeam").rectValue = UvRect(Sunbeam);
            so.FindProperty("petalSpawn").rectValue = UvRect(PetalSpawn);
            SetArray(so, "lampGlows", glows);
            SetArray(so, "vines", vines);
            so.ApplyModifiedPropertiesWithoutUndo();
        }

        // 덩굴은 배경과 같은 도트(Point) 그대로, 빛·김·먼지·꽃잎은 부드럽게
        static void PrepareImports()
        {
            PrepareSprites(Fx, FilterMode.Bilinear);
            foreach (var (file, _, _) in Vines)
                if (AssetImporter.GetAtPath($"{Fx}/{file}.png") is TextureImporter importer)
                {
                    importer.filterMode = FilterMode.Point;
                    importer.SaveAndReimport();
                }
        }

        // 픽셀 → 0~1. flipY 면 앵커용(아래 원점), 아니면 TitleBackgroundFx 좌표(왼쪽 위 원점)
        static Vector2 Uv(Vector2 px, bool flipY) => new Vector2(px.x / ImageW, flipY ? 1 - px.y / ImageH : px.y / ImageH);

        static Rect UvRect(Rect px) => new Rect(px.x / ImageW, px.y / ImageH, px.width / ImageW, px.height / ImageH);
    }
}
