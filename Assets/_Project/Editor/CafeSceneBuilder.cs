using System.Collections.Generic;
using System.IO;
using System.Linq;
using CafeTime.Cafe;
using CafeTime.Player;
using TMPro;
using UnityEditor;
using UnityEditor.Events;
using UnityEditor.SceneManagement;
using UnityEngine;
using UnityEngine.Events;
using UnityEngine.Rendering;
using UnityEngine.Rendering.Universal;
using UnityEngine.Tilemaps;
using static CafeTime.EditorTools.BuilderUtil;

namespace CafeTime.EditorTools
{
    // 영업 씬(카페 맵) 생성 도구 (ADR-0006). CafeTime > Build Cafe Scene
    //   - 타일맵 맵 + 테이블 + 기기 배치 (SFR-012), 플레이어 (SFR-015~021), 카메라 (SFR-019)
    //   - 영업 루프: 시계, 손님, 주문 내역, 포스기, 픽업대, 손님용 베이커리 진열대 (ADR-0013)
    //   - 기기: 커피잔 선반, 에스프레소, 제빙기, 정수기, 음료·쉐이크 제조실, 퇴식구, 설거지실, 행주 걸이, 테이블 청소 (ADR-0014)
    //   - UI 는 CafeUiBuilder
    // 맵 그림은 1칸 = 128px (docs/ART_STYLE.md 5장). 다시 실행하면 씬을 덮어씀
    public static class CafeSceneBuilder
    {
        const string ScenePath = "Assets/_Project/Scenes/Cafe.unity";
        const string MapArtDir = "Assets/_Project/Art/Sprites/Cafe";
        const string DecorArtDir = MapArtDir + "/Decor"; // 빈티지 레트로 벽 장식·조명 (ADR-0070)
        const string OutlineDir = "Assets/_Project/Art/Sprites/Cafe/Outlines";
        const string ObstacleArtDir = "Assets/_Project/Art/Sprites/Cafe/Obstacles"; // 주방 장애물·드론 (ADR-0079)
        const string PlayerArtDir = "Assets/_Project/Art/Sprites/Player";
        const string CustomerArtDir = "Assets/_Project/Art/Sprites/Customers";
        const string StaffArtDir = "Assets/_Project/Art/Sprites/Staff";
        const string HudArt = "Assets/_Project/Art/UI/CafeHud";
        const string ItemIconDir = "Assets/_Project/Art/Icons/Items";
        const int PixelsPerUnit = 128;

        // 구간별 카페 맵 (ADR-0079): 평범한 카페(지금 맵), 회사 카페(주방 13x4 + 섬), 전장 카페(주방 15x4 + 섬·드론).
        // 홀(테이블·손님 동선)은 같은 구조를 주방이 넓어진 만큼 오른쪽(Dx)·위쪽(Dy)으로 민다
        sealed class CafeMap
        {
            public string Scene;
            public string Label;
            public int FirstDay;
            public int Dx;           // 주방이 넓어진 칸 수 = 홀을 오른쪽으로 민 칸 수
            public int Dy;           // 주방이 깊어진 칸 수 = 홀 윗부분(창문·창가 바)을 위로 민 칸 수
            public float KitchenLaneY; // 알바생이 다니는 주방 가로 통로
            public Vector2 PlayerStart;
            public string Theme = "";  // 테마 그림 폴더 이름 뒤에 붙는 말 (Cafe + Office → Art/Sprites/CafeOffice, ADR-0083)
            public string Bgm = AudioManagerBuilder.CafeBgm;
            public string DoorSound;   // 손님 입장 소리 (없으면 기본)
            public (string field, string hex, float intensity)[] Daylight = DaylightColors;
            public string ScenePath => $"Assets/_Project/Scenes/{Scene}.unity";
        }

        // 시간대 조명 (docs/ART_STYLE.md 10장). 정적 필드는 위에서부터 초기화되므로 Maps 보다 위에 둔다
        static readonly (string field, string hex, float intensity)[] DaylightColors =
        {
            ("morning", "#FFF5DF", 1.08f), ("noon", "#FFFBF3", 1f), ("sunsetStart", "#FFE7D2", 0.98f), ("sunsetEnd", "#FFD0B8", 0.86f),
        };
        static readonly (string field, string hex, float intensity)[] OfficeDaylight =
        {
            ("morning", "#F2F5FF", 0.99f), ("noon", "#F7F9FF", 0.96f), ("sunsetStart", "#FBE6DA", 0.92f), ("sunsetEnd", "#EBCAC4", 0.82f),
        };
        static readonly (string field, string hex, float intensity)[] BattleDaylight =
        {
            ("morning", "#FFF2D2", 1.04f), ("noon", "#FFF6E0", 1f), ("sunsetStart", "#FFDFBC", 0.96f), ("sunsetEnd", "#FFBE98", 0.84f),
        };

        static readonly CafeMap[] Maps =
        {
            new CafeMap { Scene = CafeTime.Core.SceneNames.Cafe, Label = "평범한 카페", FirstDay = 1, Dx = 0, Dy = 0, KitchenLaneY = 10.2f, PlayerStart = new Vector2(5.5f, 10.5f) },
            new CafeMap { Scene = CafeTime.Core.SceneNames.CafeOffice, Label = "회사 카페", FirstDay = 6, Dx = 2, Dy = 1, KitchenLaneY = 9.5f, PlayerStart = new Vector2(2.5f, 9.5f),
                Theme = "Office", Bgm = "BGM/officebgm.ogg", DoorSound = "SFX/officedoorsound.wav", Daylight = OfficeDaylight },
            new CafeMap { Scene = CafeTime.Core.SceneNames.CafeBattle, Label = "전장 카페", FirstDay = 11, Dx = 3, Dy = 1, KitchenLaneY = 9.5f, PlayerStart = new Vector2(2.5f, 9.5f),
                Theme = "Battle", Bgm = "BGM/battlebgm.ogg", DoorSound = "SFX/battledoorsound.wav", Daylight = BattleDaylight },
        };

        static CafeMap M = Maps[0]; // 지금 만드는 맵

        internal static string Theme => M.Theme;

        // 구간 테마 그림 (ADR-0083): folder + 테마 이름 폴더에 같은 이름의 그림이 있으면 그것, 없으면 원래 그림
        internal static string Themed(string folder, string name)
        {
            var themed = $"{folder}{M.Theme}/{name}.png";
            return File.Exists(themed) ? themed : $"{folder}/{name}.png";
        }

        static Sprite MapSprite(string name) => LoadSprite(Themed(MapArtDir, name));

        // 맵 크기 (타일). 바깥 한 줄 + 위쪽 두 줄은 벽 (배치는 ADR-0016)
        static int MapWidth => 26 + M.Dx;
        static int MapHeight => 15 + M.Dy;
        const int FrontCounterY = 8;
        const int FrontCounterStartX = 3; // x2 받침대를 없애 주방 입구를 한 칸 넓힌다
        const float TowelX = 3.5f;
        static int KitchenRightX => 10 + M.Dx; // 주방과 홀 사이 칸막이 벽의 x
        static float BackWallY => 12 + M.Dy;
        const float CounterTopY = 8.55f; // 카운터 위에 놓는 기기의 아래쪽 y (상판 위)
        static float HX(float x) => x + M.Dx; // 홀 x (평범한 카페 기준 좌표를 민다)
        static float HY(float y) => y + M.Dy; // 홀·벽 윗부분 y

        // DAY별 주방 배치 (ADR-0079): 기기 7개(설거지실, 쉐이크, 제빙기, 컵 선반, 음료 제조실, 정수기, 에스프레소)의 아래쪽 가운데 위치,
        // 장애물(그림, x, 아래쪽 y), 정찰 드론. 섬 기기는 y 10.5. 겹침·알바생 길·기기 접근은 설계 때 검증했다
        // DAY 1~2 기본 배치, 3~5 이웃한 기기 1쌍 교체 + 상자 1개, 6~10 1~2쌍 교체 + 섬(에스프레소) + 장애물 1~2,
        // 11~15 1~2쌍 교체 + 섬 + 장애물 2~3 + 드론 (2026-12-16 사용자 결정)
        sealed class DayPlan
        {
            public int Day;
            public Vector2[] Stations;
            public (string sprite, float x, float y)[] Obstacles;
            public bool Drone;
        }

        static Vector2 V(float x, float y) => new Vector2(x, y);
        static DayPlan Plan(int day, Vector2[] stations, (string, float, float)[] obstacles, bool drone) =>
            new DayPlan { Day = day, Stations = stations, Obstacles = obstacles, Drone = drone };

        static readonly DayPlan[] DayPlans =
        {
            Plan(1, new[] { V(1.75f, 12f), V(3.125f, 12f), V(4.25f, 12f), V(5.25f, 12f), V(6.375f, 12f), V(7.5f, 12f), V(9f, 12f) }, new (string, float, float)[] {  }, drone: false),
            Plan(2, new[] { V(1.75f, 12f), V(3.125f, 12f), V(4.25f, 12f), V(5.25f, 12f), V(6.375f, 12f), V(7.5f, 12f), V(9f, 12f) }, new (string, float, float)[] {  }, drone: false),
            Plan(3, new[] { V(1.75f, 12f), V(3.125f, 12f), V(5.25f, 12f), V(4.25f, 12f), V(6.375f, 12f), V(7.5f, 12f), V(9f, 12f) }, new (string, float, float)[] { ("OfficeBoxes", 4.7f, 10.6f) }, drone: false),
            Plan(4, new[] { V(1.75f, 12f), V(3.125f, 12f), V(4.25f, 12f), V(5.25f, 12f), V(7.375f, 12f), V(6.25f, 12f), V(9f, 12f) }, new (string, float, float)[] { ("OfficeBoxes", 5.2f, 10.6f) }, drone: false),
            Plan(5, new[] { V(1.75f, 12f), V(4.125f, 12f), V(3f, 12f), V(5.25f, 12f), V(6.375f, 12f), V(7.5f, 12f), V(9f, 12f) }, new (string, float, float)[] { ("OfficeBoxes", 8.2f, 10.6f) }, drone: false),
            Plan(6, new[] { V(1.75f, 13f), V(3.925f, 13f), V(5.85f, 13f), V(7.65f, 13f), V(9.575f, 13f), V(11.5f, 13f), V(7.8f, 10.5f) }, new (string, float, float)[] { ("OfficeBoxes", 5f, 11.4f) }, drone: false),
            Plan(7, new[] { V(1.75f, 13f), V(3.925f, 13f), V(7.65f, 13f), V(5.85f, 13f), V(9.575f, 13f), V(11.5f, 13f), V(7.8f, 10.5f) }, new (string, float, float)[] { ("Copier", 5.6f, 10.5f) }, drone: false),
            Plan(8, new[] { V(1.75f, 13f), V(3.925f, 13f), V(5.85f, 13f), V(7.65f, 13f), V(11.375f, 13f), V(9.45f, 13f), V(8f, 10.5f) }, new (string, float, float)[] { ("OfficeBoxes", 5f, 11.4f), ("Copier", 6f, 10.5f) }, drone: false),
            Plan(9, new[] { V(1.75f, 13f), V(5.725f, 13f), V(3.8f, 13f), V(7.65f, 13f), V(9.575f, 13f), V(11.5f, 13f), V(5.5f, 10.5f) }, new (string, float, float)[] { ("Copier", 7.4f, 10.5f), ("OfficeBoxes", 10.6f, 11.4f) }, drone: false),
            Plan(10, new[] { V(1.75f, 13f), V(5.725f, 13f), V(3.8f, 13f), V(7.65f, 13f), V(11.375f, 13f), V(9.45f, 13f), V(7.5f, 10.5f) }, new (string, float, float)[] { ("OfficeBoxes", 4.8f, 10.5f), ("Copier", 9.4f, 11.4f) }, drone: false),
            Plan(11, new[] { V(1.75f, 13f), V(4.125f, 13f), V(8.25f, 13f), V(6.25f, 13f), V(10.375f, 13f), V(12.5f, 13f), V(6f, 10.5f) }, new (string, float, float)[] { ("Sandbags", 4.2f, 11.4f), ("AmmoCrate", 8.6f, 10.5f) }, drone: true),
            Plan(12, new[] { V(1.75f, 13f), V(4.125f, 13f), V(8.25f, 13f), V(6.25f, 13f), V(12.375f, 13f), V(10.25f, 13f), V(8f, 10.5f) }, new (string, float, float)[] { ("Sandbags", 5.5f, 11.4f), ("AmmoCrate", 10.2f, 10.5f) }, drone: true),
            Plan(13, new[] { V(1.75f, 13f), V(6.125f, 13f), V(4f, 13f), V(8.25f, 13f), V(10.375f, 13f), V(12.5f, 13f), V(5.5f, 10.5f) }, new (string, float, float)[] { ("Sandbags", 7.6f, 11.4f), ("AmmoCrate", 11.6f, 10.5f) }, drone: true),
            Plan(14, new[] { V(1.75f, 13f), V(6.125f, 13f), V(4f, 13f), V(8.25f, 13f), V(12.375f, 13f), V(10.25f, 13f), V(8.5f, 10.5f) }, new (string, float, float)[] { ("Sandbags", 4.2f, 11.4f), ("AmmoCrate", 6.4f, 10.5f) }, drone: true),
            Plan(15, new[] { V(1.75f, 13f), V(4.125f, 13f), V(8.25f, 13f), V(6.25f, 13f), V(12.375f, 13f), V(10.25f, 13f), V(6.5f, 10.5f) }, new (string, float, float)[] { ("Sandbags", 4.2f, 11.4f), ("AmmoCrate", 8.6f, 10.5f), ("Sandbags", 9.7f, 11.4f) }, drone: true),
        };

        static IEnumerable<DayPlan> MapPlans => DayPlans.Where(p => p.Day >= M.FirstDay && p.Day < M.FirstDay + 5);
        const float DroneY = 12.2f; // 전장 카페 드론이 왕복하는 줄 (뒷벽 기기 앞)
        static readonly Vector2 DroneRangeX = new Vector2(2.5f, 11.5f);
        static readonly Dictionary<string, Vector2> ObstacleColliders = new Dictionary<string, Vector2>
        {
            { "OfficeBoxes", new Vector2(0.9f, 0.6f) }, { "Copier", new Vector2(0.9f, 0.6f) },
            { "Sandbags", new Vector2(0.95f, 0.6f) }, { "AmmoCrate", new Vector2(0.9f, 0.6f) },
        };

        static readonly Color DarkBrown = new Color32(0x3E, 0x27, 0x1A, 0xFF);

        enum Screen { Pos, Pickup, CupShelf, Espresso, IceMaker, Water, DrinkRoom, ShakeRoom, TrayReturn, Dishwash, Towel }

        // 기기 배치: 이름, 그림, 가운데 x, 아래쪽 y, 연결할 화면 (SFR-012, ADR-0016). 크기는 그림 크기로 정해짐
        // 주방 기기 7개(앞 7개)는 그 맵 구간 첫날 배치로 만들고, 영업 때 KitchenLayout 이 DAY별 배치로 옮긴다
        static (string name, string sprite, float x, float y, Screen screen)[] Stations => StationsAt(MapPlans.First().Stations);

        static (string name, string sprite, float x, float y, Screen screen)[] StationsAt(Vector2[] k) => new[]
        {
            // 주방 (구간 첫날 배치)
            ("설거지실", "StationDishwash", k[0].x, k[0].y, Screen.Dishwash),
            ("쉐이크 제조실", "StationShakeBar", k[1].x, k[1].y, Screen.ShakeRoom),
            ("제빙기", "StationIceMaker", k[2].x, k[2].y, Screen.IceMaker),
            ("커피잔 선반", "StationCupShelf", k[3].x, k[3].y, Screen.CupShelf),
            ("음료 제조실", "StationDrinkBar", k[4].x, k[4].y, Screen.DrinkRoom),
            ("정수기", "StationWater", k[5].x, k[5].y, Screen.Water),
            ("에스프레소 머신", "StationEspresso", k[6].x, k[6].y, Screen.Espresso),
            // 앞쪽 카운터 위 (왼쪽부터). x1~2는 주방 출입구
            ("행주 걸이", "StationTowel", TowelX, CounterTopY, Screen.Towel),
            ("포스기", "StationPos", 4.625f, CounterTopY, Screen.Pos),
            ("픽업대", "StationPickup", 7.625f, CounterTopY, Screen.Pickup),
            // 홀 왼쪽 벽을 따라 세로로 긴 카운터 (예전 받침대 + 퇴식구를 한 그림으로 합침, 2026-11-12)
            ("퇴식구", "StationTrayReturn", 1.5f, 3.2f, Screen.TrayReturn),
        };
        const int KitchenStationCount = 7;

        // 테이블 (테이블 수는 추후 결정, SFR-024). 아래쪽 줄의 y 와 손님이 걸어오는 가로 통로 y
        static float[] TableXs => new[] { HX(13f), HX(16.4f), HX(19.8f) };
        static readonly (float y, float laneY)[] TableRows = { (8.5f, 10.1f), (5.2f, 6.8f), (1.9f, 3.7f) };

        // 기존 씬을 재생성하지 않고 진열장·손님 동선·행주 걸이·카운터 한 칸만 갱신 (SFR-012, 056).
        [MenuItem("CafeTime/Update Bakery Showcase")]
        public static void UpdateBakeryShowcase()
        {
            var scene = UnityEngine.SceneManagement.SceneManager.GetActiveScene();
            if (EditorApplication.isPlaying || scene.path != ScenePath)
            {
                Debug.LogWarning("Play를 멈추고 Cafe 씬을 연 뒤 실행하세요.");
                return;
            }
            var roots = scene.GetRootGameObjects();
            var customers = roots.SelectMany(root => root.GetComponentsInChildren<CustomerManager>(true)).FirstOrDefault();
            if (customers == null)
            {
                Debug.LogWarning("Cafe 씬에 CustomerManager가 없습니다. 변경하지 않았습니다.");
                return;
            }
            var stations = roots.FirstOrDefault(root => root.name == "Stations");
            var towel = stations != null ? stations.transform.Find("행주 걸이") : null;
            var wallMap = roots.SelectMany(root => root.GetComponentsInChildren<Tilemap>(true))
                .FirstOrDefault(map => map.name == "Walls");
            if (towel == null || wallMap == null)
            {
                Debug.LogWarning("행주 걸이 또는 Walls 타일맵이 없습니다. 변경하지 않았습니다.");
                return;
            }
            Undo.IncrementCurrentGroup();
            int group = Undo.GetCurrentGroup();
            Undo.SetCurrentGroupName("베이커리 진열장 동선 변경");
            var oldShowcase = stations != null ? stations.transform.Find("디저트 진열장") : null;
            if (oldShowcase != null) Undo.DestroyObjectImmediate(oldShowcase.gameObject);
            foreach (var popup in roots.SelectMany(root => root.GetComponentsInChildren<DessertShowcaseScreen>(true)).ToArray())
                Undo.DestroyObjectImmediate(popup.gameObject);
            SetBakeryPickupPoint(customers);
            // 절대 좌표로 적용해 메뉴를 여러 번 눌러도 한 칸씩 계속 이동하지 않는다 (ADR-0033).
            Undo.RecordObject(towel, "행주 걸이 오른쪽으로 한 칸 이동");
            towel.position = new Vector3(TowelX, towel.position.y, towel.position.z);
            Undo.RegisterCompleteObjectUndo(wallMap, "기존 행주 걸이 아래 받침대 제거");
            wallMap.SetTiles(new[] { new Vector3Int(FrontCounterStartX - 1, FrontCounterY, 0) }, new TileBase[] { null });
            wallMap.RefreshAllTiles();
            var collider = wallMap.GetComponent<TilemapCollider2D>();
            if (collider != null) collider.ProcessTilemapChanges();
            Undo.CollapseUndoOperations(group);
            EditorSceneManager.MarkSceneDirty(scene);
            Debug.Log("베이커리 동선 갱신, 행주 걸이 오른쪽 한 칸 이동, 기존 받침대 한 칸 제거를 적용했습니다. 씬을 저장하세요.");
        }

        static void SetBakeryPickupPoint(CustomerManager customers)
        {
            var so = new SerializedObject(customers);
            so.FindProperty("bakeryPickupPoint").vector2Value = CustomerManager.DefaultBakeryPickupPoint;
            so.ApplyModifiedProperties();
        }

        // 구간별 카페 씬 3개(Cafe, CafeOffice, CafeBattle)를 모두 다시 만든다 (ADR-0079)
        [MenuItem("CafeTime/Build Cafe Scene")]
        public static void Build()
        {
            if (GameFont == null) { Debug.LogError("폰트 에셋이 없습니다. CafeTime > Setup Fonts 를 먼저 실행하세요."); return; }
            if (!ConfirmOverwrite(ScenePath, "카페 씬 3개(평범·회사·전장)")) return;

            GameBalanceAssetBuilder.CreateOrUpdate();
            var tiles = new[] { "Floor", "FloorKitchen", "Wall", "WallPlain", "WallKitchen", "WallKitchenUpper", "WallTop", "Counter", "Door" };
            PrepareWorldSprites(MapArtDir, tiles.Concat(new[] { "WorkDoneGrind", "WorkDoneShot", "WorkDoneWater", "WorkDoneBlend", "WorkDoneDish", "WorkBubble", "CleanRequest" }).ToArray());
            foreach (var theme in Maps.Select(m => m.Theme).Where(t => t != "")) // 구간 테마 그림 (ADR-0083)
            {
                PrepareWorldSprites(MapArtDir + theme, tiles);
                PrepareWorldSprites($"{MapArtDir}{theme}/Decor", null);
                PrepareWorldSprites(CustomerArtDir + theme, null);
            }
            PrepareWorldSprites($"{MapArtDir}/Bakery", null); // 진열대 위 작은 빵 (ADR-0034)
            PrepareWorldSprites(DecorArtDir, null); // 벽 장식·조명·덩굴 (ADR-0070)
            PrepareWorldSprites(PlayerArtDir, null);
            PrepareWorldSprites(CustomerArtDir, null);
            PrepareWorldSprites(StaffArtDir, null); // 알바생 (ADR-0057)
            PrepareWorldSprites(BossUiBuilder.SpriteDir, null); // 구간 보스 (ADR-0081)
            var worldHud = new[] { "PromptKeyBlank", "GaugeFrame", "GaugeFill" }; // 맵 위에 그리는 HUD 그림
            PrepareWorldSprites(HudArt, worldHud, worldHud);
            SetSideBorder($"{HudArt}/GaugeFrame.png", 12); // 9-slice: 캡슐 양끝 반원 (높이 24)
            SetSideBorder($"{HudArt}/GaugeFill.png", 8);   // 높이 16
            PrepareSprites(ItemIconDir);
            PrepareCupIcons();
            PrepareWorldSprites(ObstacleArtDir, null); // 주방 장애물·드론 (ADR-0079)

            foreach (var map in Maps)
            {
                M = map;
                BuildMapScene();
            }
            M = Maps[0];
            AssetDatabase.SaveAssets();
            EditorSceneManager.OpenScene(M.ScenePath); // 마지막에 만든 전장 씬이 열린 채 Play 하면 DAY 1 에 전장 배치가 나오므로 평범한 카페를 연다
        }

        static void BuildMapScene()
        {
            var scene = EditorSceneManager.NewScene(NewSceneSetup.EmptyScene, NewSceneMode.Single);
            var globalLight = new GameObject("Global Light 2D").AddComponent<Light2D>();
            globalLight.lightType = Light2D.LightType.Global;

            var walls = BuildMap();
            var tables = BuildSeating();
            var decor = BuildDecor();
            BuildDaylight(globalLight, decor);
            var managers = BuildManagers(tables);
            AudioManagerBuilder.AddToScene(M.Bgm, M.DoorSound); // 구간별 BGM·입장 소리 (ADR-0054, 0083)
            var ui = CafeUiBuilder.Build(managers);
            // 음료를 맡은 알바생이 완성 음료를 올릴 픽업대 (ADR-0074)
            var staffManager = new SerializedObject(managers.Business.GetComponent<StaffManager>());
            Set(staffManager, "pickup", ui.Pickup);
            Set(staffManager, "drinkHud", ui.StaffDrinks);
            staffManager.ApplyModifiedPropertiesWithoutUndo();
            // 단체 주문 이벤트 (SFR-009, ADR-0042): 대표 손님 그림은 손님 1 정면
            var groupOrders = new SerializedObject(managers.Business.AddComponent<GroupOrderManager>());
            Set(groupOrders, "dialog", ui.Dialog);
            Set(groupOrders, "representative", LoadSprite(Themed(CustomerArtDir, "Customer1Portrait")));
            groupOrders.ApplyModifiedPropertiesWithoutUndo();
            // 인플루언서 방문 이벤트 (SFR-009, ADR-0048): 같은 대화창, 인플루언서 그림은 손님 2 정면
            var influencer = new SerializedObject(managers.Business.AddComponent<InfluencerManager>());
            Set(influencer, "dialog", ui.Dialog);
            Set(influencer, "portrait", LoadSprite(Themed(CustomerArtDir, "Customer2Portrait")));
            influencer.ApplyModifiedPropertiesWithoutUndo();
            BossUiBuilder.Build(managers.Business); // 구간 보스 (ADR-0081)
            BuildStations(ui, managers.Business);
            var player = BuildPlayer();

            var camGo = new GameObject("Main Camera");
            camGo.tag = "MainCamera";
            var cam = camGo.AddComponent<Camera>();
            cam.orthographic = true;
            cam.orthographicSize = 4; // 세로 8칸이 보임. 기기가 잘 보이도록 확대 (ADR-0016)
            cam.clearFlags = CameraClearFlags.SolidColor;
            cam.backgroundColor = DarkBrown;
            camGo.AddComponent<AudioListener>();
            camGo.transform.position = new Vector3(player.position.x, player.position.y, -10);
            var follow = new SerializedObject(camGo.AddComponent<CameraFollow>());
            Set(follow, "target", player);
            Set(follow, "mapBounds", walls);
            follow.ApplyModifiedPropertiesWithoutUndo();

            var input = new SerializedObject(new GameObject("CafeSceneInput").AddComponent<CafeSceneInput>());
            Set(input, "pauseMenu", ui.Pause);
            input.ApplyModifiedPropertiesWithoutUndo();

            EditorSceneManager.SaveScene(scene, M.ScenePath);
            if (EditorBuildSettings.scenes.All(s => s.path != M.ScenePath))
                EditorBuildSettings.scenes = EditorBuildSettings.scenes
                    .Append(new EditorBuildSettingsScene(M.ScenePath, true)).ToArray();
            Debug.Log($"{M.Label} 씬 생성 완료: {M.ScenePath}");
        }

        // ───────── 맵 (SFR-012) ─────────

        // 바닥 / 벽·카운터(충돌) 타일맵. 벽 타일맵이 맵 전체 범위를 덮으므로 카메라 경계로도 사용
        static Tilemap BuildMap()
        {
            var floor = LoadTile("Floor");
            var kitchenFloor = LoadTile("FloorKitchen");
            // 위쪽 벽은 정면이 보이는 2줄, 옆벽·아래벽·칸막이는 윗면만 보이는 어두운 띠
            var wall = LoadTile("Wall");
            var wallPlain = LoadTile("WallPlain");
            var wallKitchen = LoadTile("WallKitchen");
            var wallKitchenUpper = LoadTile("WallKitchenUpper"); // 주방 뒷벽 위 줄 (ADR-0070)
            var wallTop = LoadTile("WallTop");
            var counter = LoadTile("Counter");
            var door = LoadTile("Door");

            var grid = new GameObject("Grid", typeof(Grid));
            var floorMap = NewTilemap(grid.transform, "Floor", -20);
            var wallMap = NewTilemap(grid.transform, "Walls", -10);
            wallMap.gameObject.AddComponent<TilemapCollider2D>();

            // 6000.6.4f1에서 SetTile(위치, 타일) 한 칸씩 넣기가 반영되지 않아 SetTiles로 한 번에 넣음
            var floorCells = new List<Vector3Int>();
            var floorTiles = new List<TileBase>();
            var wallCells = new List<Vector3Int>();
            var wallTiles = new List<TileBase>();
            for (int x = 0; x < MapWidth; x++)
            for (int y = 0; y < MapHeight; y++)
            {
                var cell = new Vector3Int(x, y, 0);
                bool border = x == 0 || x == MapWidth - 1 || y == 0 || y >= MapHeight - 2;
                // 앞쪽 카운터: x3~9. x1~2는 주방 출입구 (ADR-0033)
                bool frontCounter = !border && y == FrontCounterY && x >= FrontCounterStartX && x < KitchenRightX;
                bool partition = !border && x == KitchenRightX && y >= FrontCounterY;
                if (border || frontCounter || partition)
                {
                    wallCells.Add(cell);
                    bool facade = y >= MapHeight - 2 && x > 0 && x < MapWidth - 1;
                    wallTiles.Add(frontCounter ? counter
                        : y == 0 && (x == 1 || x == 2) ? door
                        : !facade ? wallTop
                        : y == MapHeight - 1 ? (x < KitchenRightX ? wallKitchenUpper : wallPlain)
                        : x < KitchenRightX ? wallKitchen : wall);
                }
                if (!border && !partition)
                {
                    floorCells.Add(cell);
                    floorTiles.Add(x < KitchenRightX && y > FrontCounterY ? kitchenFloor : floor);
                }
            }
            floorMap.SetTiles(floorCells.ToArray(), floorTiles.ToArray());
            wallMap.SetTiles(wallCells.ToArray(), wallTiles.ToArray());
            return wallMap;
        }

        static TileBase LoadTile(string name)
        {
            var art = Themed(MapArtDir, name);
            var path = art.Replace(".png", "Tile.asset");
            var tile = AssetDatabase.LoadAssetAtPath<Tile>(path);
            if (tile == null)
            {
                tile = ScriptableObject.CreateInstance<Tile>();
                AssetDatabase.CreateAsset(tile, path);
            }
            tile.sprite = LoadSprite(art);
            EditorUtility.SetDirty(tile);
            return tile;
        }

        static Tilemap NewTilemap(Transform grid, string name, int order)
        {
            // Tilemap은 Grid 아래에 붙인 뒤 추가해야 타일이 정상 저장됨
            var go = new GameObject(name);
            go.transform.SetParent(grid, false);
            var tilemap = go.AddComponent<Tilemap>();
            go.AddComponent<TilemapRenderer>().sortingOrder = order;
            return tilemap;
        }

        // 4인용 테이블 + 양옆 의자 + 뒤쪽 정면 의자 2개. 손님은 의자 2자리 + 테이블 뒤 2자리에 앉는다
        static CafeTable[] BuildSeating()
        {
            var root = new GameObject("Seating").transform;
            var tableSprite = MapSprite("Table");
            var chairLeft = MapSprite("ChairLeft");
            var chairRight = MapSprite("ChairRight");
            var chairFront = MapSprite("ChairFront");
            var tables = new List<CafeTable>();
            foreach (var (y, laneY) in TableRows)
            foreach (float x in TableXs)
            {
                var table = WorldObject($"Table {tables.Count + 1}", root, tableSprite, x, y, new Vector2(1.8f, 0.7f));
                // 의자는 충돌 없음 (ADR-0025): 충돌이 있으면 옆 테이블 의자와의 틈이 0.3칸뿐이라 세로로 지나갈 수 없다
                WorldObject("ChairLeft", table.transform, chairLeft, x - 1.3f, y, Vector2.zero);
                WorldObject("ChairRight", table.transform, chairRight, x + 1.3f, y, Vector2.zero);
                // 뒤쪽 자리(SeatBack)보다 살짝 뒤라 앉은 손님이 의자 앞에 그려진다 (2026-12-17 사용자 요청)
                WorldObject("ChairBackLeft", table.transform, chairFront, x - 0.5f, y + 0.97f, Vector2.zero);
                WorldObject("ChairBackRight", table.transform, chairFront, x + 0.5f, y + 0.97f, Vector2.zero);

                var seats = new[]
                {
                    Point("SeatLeft", table.transform, x - 1.3f, y - 0.02f),
                    Point("SeatRight", table.transform, x + 1.3f, y - 0.02f),
                    Point("SeatBackLeft", table.transform, x - 0.5f, y + 0.95f),
                    Point("SeatBackRight", table.transform, x + 0.5f, y + 0.95f),
                };
                var component = table.AddComponent<CafeTable>();
                var so = new SerializedObject(component);
                SetArray(so, "seats", seats.Cast<Object>().ToArray());
                so.FindProperty("laneY").floatValue = laneY;
                Set(so, "gaugePoint", Point("GaugePoint", table.transform, x, y - 0.3f)); // 테이블 앞쪽 (뒤쪽은 포스기 줄과 겹침)
                // 청소 (SFR-066): 두고 간 쟁반, 청소 요청 아이콘, 행주를 들고 E
                // 테이블 윗면은 기준점 위 0.5~1.13칸 (Table.png 192px 중 44~123px, 2026-12-09 상판을 40px 낮춤). 쟁반 바닥을 윗면 앞쪽에 맞추고 윗면 안에 들어가게 줄인다
                var trayOnTable = Decoration("TrayOnTable", table.transform, LoadSprite($"{MapArtDir}/TrayOnTable.png"), x, y + 0.53f, 1);
                trayOnTable.transform.localScale = Vector3.one * 0.82f;
                Set(so, "trayOnTable", trayOnTable);
                Set(so, "cleanIcon", Decoration("CleanRequest", table.transform, LoadSprite($"{MapArtDir}/CleanRequest.png"), x, y + 0.99f, 5));
                var cleanSpot = table.AddComponent<TableCleanSpot>();
                var cso = new SerializedObject(cleanSpot);
                Set(cso, "table", component);
                cso.ApplyModifiedPropertiesWithoutUndo();
                cleanSpot.enabled = false; // 청소 요청이 있을 때만
                Set(so, "cleanSpot", cleanSpot);
                // 테이블 서빙 (ADR-0077): 상판 가운데 번호표(숫자는 TMP) + 쟁반을 들고 E
                var stand = Decoration("NumberStand", table.transform, LoadSprite($"{MapArtDir}/NumberStand.png"), x, y + 0.62f, 2);
                Set(so, "numberStand", stand);
                Set(so, "numberText", NumberTag(stand.transform));
                var serveSpot = table.AddComponent<TableServeSpot>();
                var sso = new SerializedObject(serveSpot);
                Set(sso, "table", component);
                sso.ApplyModifiedPropertiesWithoutUndo();
                serveSpot.enabled = false; // 일행이 앉아 기다릴 때만
                Set(so, "serveSpot", serveSpot);
                so.ApplyModifiedPropertiesWithoutUndo();
                tables.Add(component);
            }
            return tables.ToArray();
        }

        // 가구 (ADR-0016, 0031): 빵 진열대는 손님 픽업 위치이며 플레이어 상호작용은 없다. 창문, 화분 칸막이, 창가 바, 스툴, 부스 (퇴식구 받침대는 2026-11-12 퇴식구 그림에 합침)
        // 빈티지 레트로 장식 (ADR-0070): 홀 뒷벽은 창문 4개 사이에 포스터·칠판·시계·액자, 양 끝 벽등. 창가 바와 부스 위 펜던트 조명, 벽 위 덩굴, 주방 벽 선반
        static readonly float[] WindowXs = { 12.6f, 16f, 20f, 23.4f };
        const float WallDecorY = 13.15f; // 뒷벽 장식 아래끝 (창문은 13.4)

        struct DecorResult
        {
            public GameObject[] Windows;
            public CafeLamp[] Lamps;
            public Light2D[] WindowLights;
        }

        static DecorResult BuildDecor()
        {
            var root = new GameObject("Decor").transform;
            var windows = WindowXs.Select(x => Window(root, HX(x), HY(13.4f))).ToArray();
            BreadShelf("빵 진열대 왼쪽", root, 4.3f);
            BreadShelf("빵 진열대 오른쪽", root, 7.7f);
            foreach (float y in new[] { 1f, 2f, 4.4f, 5f, 6f, 7f }) // 사이 y3~4.4 는 좌석으로 가는 통로
                Decor("화분 칸막이", root, "PlanterSegment", HX(10.5f), y, Vector2.one);
            for (int x = KitchenRightX + 1; x < MapWidth - 1; x++)
                Decor("창가 바", root, "BarSegment", x + 0.5f, HY(12), Vector2.one);
            for (int i = 0; i < 10; i++)
                Decor($"스툴 {i + 1}", root, "Stool", HX(11.8f) + i * 1.03f, HY(11.1f), new Vector2(0.6f, 0.6f));
            var boothYs = new[] { 2f, 4.6f, 7.2f, 9.8f };
            foreach (float y in boothYs)
                Decor("부스", root, "Booth", HX(23.6f), y, new Vector2(2.56f, 1.6f));

            // 벽에 붙은 장식: 캐릭터가 닿지 않는 뒷벽이라 충돌 없음, 창문(-1)과 같은 줄
            var wall = new GameObject("Wall Decor").transform;
            wall.SetParent(root, false);
            WallArt(wall, "포스터", "PosterCoffee", HX(14.3f), HY(WallDecorY), -1);
            WallArt(wall, "칠판 메뉴", "Chalkboard", HX(18f), HY(WallDecorY - 0.1f), -1);
            WallArt(wall, "식물 액자", "FrameBotanical", HX(21.7f), HY(WallDecorY), -1);
            WallArt(wall, "벽시계", "WallClock", HX(21.7f), HY(14.2f), -1);
            WallArt(wall, "주방 선반 왼쪽", "KitchenShelf", 2.6f, HY(14f), -1);
            WallArt(wall, "주방 선반 오른쪽", "KitchenShelf", 7.4f, HY(14f), -1);
            // 덩굴: 몰딩에서 늘어짐. 칠판·시계는 가리지 않게 창문 위에만
            foreach (float x in new[] { 12.6f, 15.8f, 20.2f, 23.6f })
                WallArt(wall, "덩굴", "VineTop", HX(x), HY(14.3f), 1);
            foreach (float x in new[] { 1.6f, 8.4f })
                WallArt(wall, "덩굴", "VineTop", x, HY(14.3f), 1);
            WallArt(wall, "칸막이 덩굴", "VineHang", HX(10.5f), HY(10.4f), 3);

            // 조명: 벽등 2개(뒷벽 양 끝), 창가 바 위 펜던트 4개, 부스 위 펜던트 4개
            var lamps = new List<CafeLamp>();
            var lampRoot = new GameObject("Lamps").transform;
            lampRoot.SetParent(root, false);
            foreach (float x in new[] { 11.3f, 24.7f })
                lamps.Add(Lamp(lampRoot, "벽등", "WallSconce", HX(x), HY(13.6f), -1, new Vector2(0, 0.55f), 1.6f, 0.5f));
            foreach (float x in WindowXs)
                lamps.Add(Lamp(lampRoot, "창가 펜던트", "PendantLamp", HX(x), HY(13.2f), 6, new Vector2(0, 0.15f), 3.6f, 0.7f));
            foreach (float y in boothYs)
                lamps.Add(Lamp(lampRoot, "부스 펜던트", "PendantLamp", HX(22.95f), y + 1.15f, 6, new Vector2(0, 0.15f), 3.3f, 0.65f));

            // 낮 동안 창문 아래 바닥에 떨어지는 햇빛
            var windowLights = WindowXs.Select(x =>
            {
                var light = PointLight(root, "창빛", new Vector3(HX(x), HY(11.4f), 0), 3.2f, 0.35f, new Color(1f, 0.95f, 0.82f));
                return light;
            }).ToArray();

            // 제빙기 파란 LED 빛은 DAY별 배치로 제빙기와 함께 옮기도록 BuildStations 에서 제빙기 아래에 붙인다

            return new DecorResult { Windows = windows, Lamps = lamps.ToArray(), WindowLights = windowLights };
        }

        static void WallArt(Transform parent, string name, string sprite, float x, float y, int order)
        {
            var go = WorldObject(name, parent, MapSprite($"Decor/{sprite}"), x, y, Vector2.zero);
            go.GetComponent<SpriteRenderer>().sortingOrder = order;
        }

        // 조명: 꺼진 그림으로 시작, 빛은 그림 기준점(아래쪽 가운데)에서 glowOffset 만큼 떨어진 곳
        static CafeLamp Lamp(Transform parent, string name, string sprite, float x, float y, int order,
            Vector2 glowOffset, float radius, float intensity)
        {
            var go = WorldObject(name, parent, MapSprite($"Decor/{sprite}Off"), x, y, Vector2.zero);
            var sr = go.GetComponent<SpriteRenderer>();
            sr.sortingOrder = order;
            var glow = PointLight(go.transform, "Glow", new Vector3(x + glowOffset.x, y + glowOffset.y, 0), radius, 0f, new Color(1f, 0.78f, 0.45f));
            glow.enabled = false;
            var lamp = go.AddComponent<CafeLamp>();
            var so = new SerializedObject(lamp);
            Set(so, "lampRenderer", sr);
            Set(so, "offSprite", MapSprite($"Decor/{sprite}Off"));
            Set(so, "onSprite", MapSprite($"Decor/{sprite}On"));
            Set(so, "glow", glow);
            so.FindProperty("onIntensity").floatValue = intensity;
            so.ApplyModifiedPropertiesWithoutUndo();
            return lamp;
        }

        static Light2D PointLight(Transform parent, string name, Vector3 position, float radius, float intensity, Color color)
        {
            var light = new GameObject(name).AddComponent<Light2D>();
            light.transform.SetParent(parent, false);
            light.transform.position = position;
            light.lightType = Light2D.LightType.Point;
            light.pointLightInnerRadius = radius * 0.2f;
            light.pointLightOuterRadius = radius;
            light.intensity = intensity;
            light.color = color;
            // 모든 정렬 레이어(바닥·벽·캐릭터)를 밝힌다
            var so = new SerializedObject(light);
            var layers = so.FindProperty("m_ApplyToSortingLayers");
            if (layers != null)
            {
                layers.arraySize = SortingLayer.layers.Length;
                for (int i = 0; i < SortingLayer.layers.Length; i++) layers.GetArrayElementAtIndex(i).intValue = SortingLayer.layers[i].id;
                so.ApplyModifiedPropertiesWithoutUndo();
            }
            return light;
        }

        // 창문: 아래 그림 + 교차 페이드용 위 그림 (DaylightCycle). 둘을 묶어 캐릭터보다 항상 뒤
        static GameObject Window(Transform parent, float x, float y)
        {
            var go = WorldObject("창문", parent, MapSprite("WindowHallMorning"), x, y, Vector2.one);
            go.AddComponent<SortingGroup>().sortingOrder = -1;
            var over = new GameObject("Over").AddComponent<SpriteRenderer>();
            over.transform.SetParent(go.transform, false);
            over.sortingOrder = 1;
            over.color = Color.clear;
            return go;
        }

        // 시간대 연출: 조명 색·창밖 하늘 (2026-11-19). 색 값은 docs/ART_STYLE.md "시간대 조명"
        static void BuildDaylight(Light2D globalLight, DecorResult decor)
        {
            var windows = decor.Windows;
            var so = new SerializedObject(new GameObject("Daylight").AddComponent<DaylightCycle>());
            Set(so, "globalLight", globalLight);
            SetArray(so, "windowBase", windows.Select(w => (Object)w.GetComponent<SpriteRenderer>()).ToArray());
            SetArray(so, "windowOver", windows.Select(w => (Object)w.transform.Find("Over").GetComponent<SpriteRenderer>()).ToArray());
            Set(so, "morningWindow", MapSprite("WindowHallMorning"));
            Set(so, "noonWindow", MapSprite("WindowHallNoon"));
            Set(so, "sunsetWindow", MapSprite("WindowHallSunset"));
            SetArray(so, "lamps", decor.Lamps.Cast<Object>().ToArray());
            SetArray(so, "windowLights", decor.WindowLights.Cast<Object>().ToArray());
            foreach (var (field, hex, intensity) in M.Daylight)
            {
                ColorUtility.TryParseHtmlString(hex, out var color);
                so.FindProperty($"{field}Light").colorValue = color;
                so.FindProperty($"{field}Intensity").floatValue = intensity;
            }
            so.ApplyModifiedPropertiesWithoutUndo();
        }

        // 빵 진열대 (SFR-056, ADR-0034): 빈 진열대(336x640px) 위에 작은 빵을 가득 늘어놓는다 (재고 없음, ADR-0056).
        // 아래쪽 손님 통로(y 1.25) 바로 위부터 포스기 앞 줄(y 7.25) 아래까지 홀 가운데를 세로로 채운다
        const float BreadShelfY = 1.55f;
        // 칸 순서: 위 행부터 왼쪽→오른쪽 (Art/Sprites/Cafe/Generation.md "빵 진열대 재제작" 칸 좌표 표)
        static readonly (string stockId, string sprite)[] BreadShelfItems =
        {
            ("dessert_strawberry_cake", "BakeryStrawberryCake"), ("dessert_croissant", "BakeryCroissant"),
            ("dessert_bagel", "BakeryBagel"), ("dessert_waffle", "BakeryWaffle"),
            ("dessert_sandwich", "BakerySandwich"), ("dessert_croque_monsieur", "BakeryCroqueMonsieur"),
            ("dessert_cookie", "BakeryCookie"), ("dessert_honey_bread", "BakeryHoneyBread"),
        };
        // 칸 안쪽 선반 영역 (BreadShelf.png 픽셀, 왼쪽 아래 기준 x, y, 너비, 높이)
        static readonly RectInt[] BreadShelfCellsPx =
        {
            new RectInt(30, 488, 128, 64), new RectInt(178, 488, 128, 64),
            new RectInt(30, 346, 128, 64), new RectInt(178, 346, 128, 64),
            new RectInt(30, 204, 128, 64), new RectInt(178, 204, 128, 64),
            new RectInt(30, 62, 128, 64), new RectInt(178, 62, 128, 64),
        };

        static void BreadShelf(string name, Transform parent, float x)
        {
            var go = WorldObject(name, parent, LoadSprite($"{MapArtDir}/BreadShelf.png"), x, BreadShelfY, new Vector2(1.9f, 5f));
            go.AddComponent<SortingGroup>().sortingOrder = -1; // 캐릭터보다 항상 뒤, 그룹 안에서 빵이 진열대 앞
            var view = new SerializedObject(go.AddComponent<BakeryShelfView>());
            var ids = view.FindProperty("stockIds");
            ids.arraySize = BreadShelfItems.Length;
            for (int i = 0; i < BreadShelfItems.Length; i++) ids.GetArrayElementAtIndex(i).stringValue = BreadShelfItems[i].stockId;
            SetArray(view, "sprites", BreadShelfItems.Select(i => (Object)LoadSprite($"{MapArtDir}/Bakery/{i.sprite}.png")).ToArray());
            var cells = view.FindProperty("cells");
            cells.arraySize = BreadShelfCellsPx.Length;
            const float halfWidthPx = 336 / 2f; // 그림 기준점은 아래쪽 가운데
            for (int i = 0; i < BreadShelfCellsPx.Length; i++)
            {
                var px = BreadShelfCellsPx[i];
                cells.GetArrayElementAtIndex(i).rectValue = new Rect(
                    (px.x - halfWidthPx) / PixelsPerUnit, (float)px.y / PixelsPerUnit, (float)px.width / PixelsPerUnit, (float)px.height / PixelsPerUnit);
            }
            view.ApplyModifiedPropertiesWithoutUndo();
        }

        static void Decor(string name, Transform parent, string sprite, float x, float y, Vector2 collider)
        {
            var go = WorldObject(name, parent, MapSprite(sprite), x, y, collider);
            go.GetComponent<SpriteRenderer>().sortingOrder = -1; // 캐릭터와 위에 올라가는 기기보다 항상 뒤
        }

        // 테이블 번호표 위 주문 번호 (ADR-0077). NumberStand.png(96px = 0.75칸)의 번호판(아래에서 33~63px) 가운데에 쓴다
        static TextMeshPro NumberTag(Transform stand)
        {
            var go = new GameObject("Number", typeof(RectTransform));
            go.transform.SetParent(stand, false);
            go.transform.localPosition = new Vector3(0, 0.37f, 0);
            var text = go.AddComponent<TextMeshPro>();
            text.font = GameFont;
            text.text = "";
            text.fontSize = 2.2f;
            text.color = new Color32(0x38, 0x0F, 0x00, 0xFF); // 다크 커피 (ART_STYLE 2장)
            text.alignment = TextAlignmentOptions.Center;
            text.textWrappingMode = TextWrappingModes.NoWrap;
            text.rectTransform.sizeDelta = new Vector2(0.6f, 0.25f);
            text.sortingOrder = 3;
            return text;
        }

        // 충돌 없는 그림 (테이블 위 쟁반, 머리 위 아이콘). 처음엔 꺼 둔다
        static GameObject Decoration(string name, Transform parent, Sprite sprite, float x, float y, int order)
        {
            var sr = new GameObject(name).AddComponent<SpriteRenderer>();
            sr.transform.SetParent(parent, false);
            sr.transform.position = new Vector3(x, y, 0);
            sr.sprite = sprite;
            sr.sortingOrder = order;
            sr.gameObject.SetActive(false);
            return sr.gameObject;
        }

        static Transform Point(string name, Transform parent, float x, float y)
        {
            var t = new GameObject(name).transform;
            t.SetParent(parent, false);
            t.position = new Vector3(x, y, 0);
            return t;
        }

        // 아래쪽 가운데가 기준점인 그림 + 발밑 충돌 영역 (collider 가 0이면 충돌 없음)
        static GameObject WorldObject(string name, Transform parent, Sprite sprite, float x, float y, Vector2 collider)
        {
            var go = new GameObject(name);
            go.transform.SetParent(parent, false);
            go.transform.position = new Vector3(x, y, 0);
            var sr = go.AddComponent<SpriteRenderer>();
            sr.sprite = sprite;
            sr.spriteSortPoint = SpriteSortPoint.Pivot; // 발밑 기준으로 앞뒤 정렬 (Renderer2D Y축 정렬)
            if (collider == Vector2.zero) return go;
            var box = go.AddComponent<BoxCollider2D>();
            box.size = collider;
            box.offset = new Vector2(0, collider.y / 2);
            return go;
        }

        // ───────── 영업 관리 오브젝트 ─────────

        public class Managers
        {
            public GameClock Clock;
            public CustomerManager Customers;
            public BusinessDay Day;
            public GameObject Business;
        }

        static Managers BuildManagers(CafeTable[] tables)
        {
            var go = new GameObject("Business");
            var managers = new Managers
            {
                Clock = go.AddComponent<GameClock>(),
                Customers = go.AddComponent<CustomerManager>(),
                Day = go.AddComponent<BusinessDay>(),
                Business = go,
            };
            go.AddComponent<OrderBoard>();
            go.AddComponent<HandInventory>();
            // 기기 상태 (기기 화면을 닫아도 유지, ADR-0014)
            go.AddComponent<CupShelf>();
            go.AddComponent<CafeTime.EspressoShot.EspressoMachine>();
            go.AddComponent<IceMaker>();
            go.AddComponent<WaterDispenser>();
            go.AddComponent<DrinkStation>();
            go.AddComponent<Blender>();
            go.AddComponent<TrayReturn>();
            go.AddComponent<DishStation>();
            var cleaning = new SerializedObject(go.AddComponent<CleaningManager>());
            SetArray(cleaning, "tables", tables.Cast<Object>().ToArray());
            cleaning.ApplyModifiedPropertiesWithoutUndo();
            BuildStaff(go, tables);

            // 물건 아이콘: ItemSprite 순서, 파일 이름 = 값 이름
            var icons = new SerializedObject(go.AddComponent<ItemIcons>());
            SetItemSprites(icons);
            var pictureIds = icons.FindProperty("menuPictureIds");
            pictureIds.arraySize = CafeUiBuilder.MenuPictures.Length;
            for (int i = 0; i < CafeUiBuilder.MenuPictures.Length; i++) pictureIds.GetArrayElementAtIndex(i).stringValue = CafeUiBuilder.MenuPictures[i].id;
            SetArray(icons, "menuPictures", CafeUiBuilder.MenuPictures.Select(p => (Object)CafeUiBuilder.LoadMenuPicture(p.ice)).ToArray());
            SetArray(icons, "menuPicturesHot", CafeUiBuilder.MenuPictures.Select(p => (Object)CafeUiBuilder.LoadMenuPicture(p.hot)).ToArray());
            icons.ApplyModifiedPropertiesWithoutUndo();

            var customers = new SerializedObject(managers.Customers);
            var looks = customers.FindProperty("looks");
            looks.arraySize = 4;
            var customerArt = Directory.Exists(CustomerArtDir + M.Theme) ? CustomerArtDir + M.Theme : CustomerArtDir; // 같은 네 명의 테마 복장 (ADR-0083)
            for (int i = 0; i < 4; i++) FillLook(looks.GetArrayElementAtIndex(i), $"{customerArt}/Customer{i + 1}");
            Set(customers, "gaugeFrame", LoadSprite($"{HudArt}/GaugeFrame.png"));
            Set(customers, "gaugeFill", LoadSprite($"{HudArt}/GaugeFill.png"));
            SetArray(customers, "tables", tables.Cast<Object>().ToArray());
            // 홀 통로는 주방이 넓어진 만큼 오른쪽으로 (ADR-0079)
            customers.FindProperty("hallRouteX").floatValue = HX(9.5f);
            customers.FindProperty("hallAisleX").floatValue = HX(11.1f);
            customers.ApplyModifiedPropertiesWithoutUndo();
            SetBakeryPickupPoint(managers.Customers);
            return managers;
        }

        // 손님·보스 그림 묶음. path = 폴더/이름 앞부분 (Customer1Down.png → .../Customer1)
        internal static void FillLook(SerializedProperty look, string path)
        {
            // 필드 이름 = 포즈 이름의 첫 글자만 소문자 (SitLeft → sitLeft). SitLeft/SitRight 는 의자에 앉은 옆모습 (SFR-024)
            foreach (var pose in new[] { "Down", "Up", "Left", "Right", "Sit", "SitLeft", "SitRight" })
                look.FindPropertyRelative(char.ToLower(pose[0]) + pose.Substring(1)).objectReferenceValue = LoadSprite($"{path}{pose}.png");
            // 걷기: 오른발·서기·왼발·서기 (플레이어와 같은 순서, 2026-11-19 캐릭터 개편)
            foreach (var dir in new[] { "Down", "Up", "Left", "Right" })
            {
                string Frame(string step) => $"{path}{dir}{step}.png";
                var idle = LoadSprite(Frame(""));
                var walk = look.FindPropertyRelative("walk" + dir);
                var frames = new[] { LoadSprite(Frame("1")), idle, LoadSprite(Frame("2")), idle };
                walk.arraySize = frames.Length;
                for (int f = 0; f < frames.Length; f++) walk.GetArrayElementAtIndex(f).objectReferenceValue = frames[f];
            }
            look.FindPropertyRelative("portrait").objectReferenceValue = LoadSprite($"{path}Portrait.png");
        }

        // 알바생 (ADR-0057): 그림 묶음은 손님과 같은 구조 (Staff{id}Down.png, Staff{id}Down1.png ...)
        static void BuildStaff(GameObject business, CafeTable[] tables)
        {
            var staff = new SerializedObject(business.AddComponent<StaffManager>());
            SetArray(staff, "tables", tables.Cast<Object>().ToArray());
            Set(staff, "gaugeFrame", LoadSprite($"{HudArt}/GaugeFrame.png")); // 음료 제작 게이지 (ADR-0074)
            Set(staff, "gaugeFill", LoadSprite($"{HudArt}/GaugeFill.png"));
            // 구간별 맵의 동선 (ADR-0079): 홀은 오른쪽으로 민 만큼, 주방 통로는 맵마다
            staff.FindProperty("hallRouteX").floatValue = HX(9.5f);
            staff.FindProperty("hallAisleX").floatValue = HX(11.1f);
            staff.FindProperty("hallPost").vector2Value = new Vector2(HX(11.1f), 3.7f);
            staff.FindProperty("serveIdleSpot").vector2Value = new Vector2(HX(9.5f), 7.25f);
            staff.FindProperty("kitchenLaneY").floatValue = M.KitchenLaneY;
            staff.FindProperty("idleSpot").vector2Value = new Vector2(3.4f, M.KitchenLaneY);
            var definitions = CafeTime.Core.GameBalance.Instance.Staff;
            var looks = staff.FindProperty("looks");
            looks.arraySize = definitions.Count;
            for (int i = 0; i < definitions.Count; i++)
            {
                string id = definitions[i].Id;
                var entry = looks.GetArrayElementAtIndex(i);
                entry.FindPropertyRelative("id").stringValue = id;
                var look = entry.FindPropertyRelative("look");
                foreach (var dir in new[] { "Down", "Up", "Left", "Right" })
                {
                    string Frame(string step) => $"{StaffArtDir}/Staff{id}{dir}{step}.png";
                    var idle = LoadSprite(Frame(""));
                    look.FindPropertyRelative(char.ToLower(dir[0]) + dir.Substring(1)).objectReferenceValue = idle;
                    var walk = look.FindPropertyRelative("walk" + dir);
                    var frames = new[] { LoadSprite(Frame("1")), idle, LoadSprite(Frame("2")), idle };
                    walk.arraySize = frames.Length;
                    for (int f = 0; f < frames.Length; f++) walk.GetArrayElementAtIndex(f).objectReferenceValue = frames[f];
                }
                look.FindPropertyRelative("portrait").objectReferenceValue = LoadSprite($"{StaffArtDir}/Staff{id}Portrait.png");
            }
            staff.ApplyModifiedPropertiesWithoutUndo();
        }

        // ───────── 기기 (SFR-012, 020) ─────────

        static void BuildStations(CafeUiBuilder.Screens ui, GameObject business)
        {
            var root = new GameObject("Stations").transform;
            var kitchen = new List<Transform>();
            foreach (var s in Stations)
            {
                var spritePath = $"{MapArtDir}/{s.sprite}.png";
                var sprite = LoadSprite(spritePath);
                var size = sprite != null ? (Vector2)sprite.bounds.size : new Vector2(1.5f, 1.5f);
                // 카운터 위 기기는 충돌 영역을 상판 안으로 줄여 작업 공간을 막지 않게 함
                float colliderHeight = s.y == CounterTopY ? FrontCounterY + 1 - CounterTopY : Mathf.Min(size.y, 1f);
                float colliderWidth = size.x - 0.1f;
                bool wallCounter = s.screen == Screen.TrayReturn;
                if (wallCounter)
                {
                    // 퇴식구는 벽을 따라 긴 카운터 전체가 막힌다. 폭은 예전 받침대(0.75)와 같게 해 앞 통로 폭을 유지 (ADR-0025)
                    colliderWidth = 0.75f;
                    colliderHeight = size.y - 0.2f;
                }
                var go = WorldObject(s.name, root, sprite, s.x, s.y, new Vector2(colliderWidth, colliderHeight));

                // 다가가면 켜지는 테두리 (SFR-013): 기기 그림 모양을 따라 만든 외곽선 그림. 기기와 같은 앞뒤 정렬이라 앞에 선 플레이어를 가리지 않음
                var highlight = new GameObject("Highlight").AddComponent<SpriteRenderer>();
                highlight.transform.SetParent(go.transform, false);
                highlight.sprite = OutlineSprite(spritePath);
                highlight.spriteSortPoint = SpriteSortPoint.Pivot;
                if (wallCounter)
                {
                    // 벽에 붙은 긴 가구라 예전 받침대처럼 캐릭터보다 항상 뒤에 그린다
                    go.GetComponent<SpriteRenderer>().sortingOrder = -1;
                    highlight.sortingOrder = -1;
                    AddTrayReturnView(go);
                }

                var interactable = go.AddComponent<Interactable>();
                var so = new SerializedObject(interactable);
                // 키 안내는 충돌 영역(발밑) 위가 아니라 그림 위쪽에 뜨도록
                so.FindProperty("promptHeight").floatValue = size.y - colliderHeight + 0.35f;
                Set(so, "highlight", highlight.gameObject);
                so.ApplyModifiedPropertiesWithoutUndo();
                Connect(interactable.OnInteract, s, ui, go, business);
                // 게이지·완료 말풍선은 그림 위쪽 투명 여백을 뺀 실제 윗면 위에 (믹서기가 너무 높이 뜨던 문제, 2026-12-09)
                AddWorkStatus(s.screen, business, go, OpaqueHeight(spritePath, size.y));
                highlight.gameObject.SetActive(false);
                if (kitchen.Count < KitchenStationCount) kitchen.Add(go.transform);
                // 제빙기 창의 파란 LED 빛: 항상 은은하게. 창 가운데 = 그림 왼쪽 아래에서 (52.5, 124)px (Art/Sprites/Cafe/Generation.md)
                if (s.screen == Screen.IceMaker)
                    PointLight(go.transform, "제빙기 파란빛", new Vector3(s.x - 0.5f + 52.5f / 128f, s.y + 124f / 128f, 0), 1.3f, 0.45f, new Color(0.55f, 0.78f, 1f));
            }
            BuildKitchenLayout(kitchen, business);
        }

        // DAY별 주방 배치·장애물·드론 (ADR-0079)
        static void BuildKitchenLayout(List<Transform> kitchen, GameObject business)
        {
            var go = new GameObject("KitchenLayout");
            var layout = new SerializedObject(go.AddComponent<KitchenLayout>());
            SetArray(layout, "stations", kitchen.Cast<Object>().ToArray());
            Set(layout, "staff", business.GetComponent<StaffManager>());
            var plans = MapPlans.ToArray();
            var days = layout.FindProperty("days");
            days.arraySize = plans.Length;
            for (int i = 0; i < plans.Length; i++)
            {
                var day = days.GetArrayElementAtIndex(i);
                day.FindPropertyRelative("day").intValue = plans[i].Day;
                day.FindPropertyRelative("drone").boolValue = plans[i].Drone;
                var stations = day.FindPropertyRelative("stations");
                stations.arraySize = plans[i].Stations.Length;
                for (int k = 0; k < plans[i].Stations.Length; k++) stations.GetArrayElementAtIndex(k).vector2Value = plans[i].Stations[k];
                var obstacles = day.FindPropertyRelative("obstacles");
                obstacles.arraySize = plans[i].Obstacles.Length;
                for (int k = 0; k < plans[i].Obstacles.Length; k++)
                {
                    var (sprite, x, y) = plans[i].Obstacles[k];
                    var o = obstacles.GetArrayElementAtIndex(k);
                    o.FindPropertyRelative("sprite").objectReferenceValue = LoadSprite($"{ObstacleArtDir}/{sprite}.png");
                    o.FindPropertyRelative("position").vector2Value = new Vector2(x, y);
                    o.FindPropertyRelative("size").vector2Value = ObstacleColliders[sprite];
                }
            }
            if (plans.Any(p => p.Drone)) Set(layout, "drone", BuildDrone(go.transform));
            layout.ApplyModifiedPropertiesWithoutUndo();
        }

        // 전장 카페 정찰 드론 (ADR-0079): 뒷벽 기기 앞 줄을 왕복. 몸통 그림은 공중에 떠 있어 아래 1/4이 비어 있다
        static KitchenDrone BuildDrone(Transform parent)
        {
            var go = new GameObject("정찰 드론");
            go.transform.SetParent(parent, false);
            go.transform.position = new Vector3(DroneRangeX.x, DroneY, 0);
            var body = go.AddComponent<Rigidbody2D>();
            body.bodyType = RigidbodyType2D.Kinematic;
            var sr = go.AddComponent<SpriteRenderer>();
            sr.sprite = LoadSprite($"{ObstacleArtDir}/Drone0.png");
            sr.spriteSortPoint = SpriteSortPoint.Pivot;
            sr.sortingOrder = 5; // 공중이라 캐릭터·기기보다 앞
            var hit = go.AddComponent<BoxCollider2D>();
            hit.isTrigger = true;
            hit.size = new Vector2(0.7f, 0.5f);
            hit.offset = new Vector2(0, 0.25f);
            var drone = go.AddComponent<KitchenDrone>();
            var so = new SerializedObject(drone);
            Set(so, "body", sr);
            SetArray(so, "frames", new Object[] { LoadSprite($"{ObstacleArtDir}/Drone0.png"), LoadSprite($"{ObstacleArtDir}/Drone1.png") });
            so.FindProperty("rangeX").vector2Value = DroneRangeX;
            so.ApplyModifiedPropertiesWithoutUndo();
            return drone;
        }

        // 반납된 쟁반 수(0~4)에 따라 퇴식구 그림을 바꾼다 (StationTrayReturn.png, StationTrayReturn1~4.png)
        static void AddTrayReturnView(GameObject station)
        {
            var view = new SerializedObject(station.AddComponent<TrayReturnView>());
            Set(view, "target", station.GetComponent<SpriteRenderer>());
            SetArray(view, "byCount", Enumerable.Range(0, 5)
                .Select(n => (Object)LoadSprite($"{MapArtDir}/StationTrayReturn{(n == 0 ? "" : n.ToString())}.png")).ToArray());
            view.ApplyModifiedPropertiesWithoutUndo();
        }

        static void Connect(UnityEvent onInteract, (string name, string sprite, float x, float y, Screen screen) s,
            CafeUiBuilder.Screens ui, GameObject station, GameObject business)
        {
            switch (s.screen)
            {
                case Screen.Pos:
                    var pos = station.AddComponent<PosStation>();
                    var so = new SerializedObject(pos);
                    Set(so, "pos", ui.Pos);
                    so.ApplyModifiedPropertiesWithoutUndo();
                    UnityEventTools.AddVoidPersistentListener(onInteract, pos.Interact);
                    break;
                case Screen.Pickup:
                    UnityEventTools.AddVoidPersistentListener(onInteract, ui.Pickup.Open);
                    // 트레이에 놓은 음료·베이커리를 카운터 위에 보여 준다 (ADR-0053)
                    var counter = new SerializedObject(station.AddComponent<PickupCounterView>());
                    Set(counter, "pickup", ui.Pickup);
                    counter.ApplyModifiedPropertiesWithoutUndo();
                    break;
                case Screen.CupShelf: Open(onInteract, ui.CupShelf); break;
                case Screen.Espresso: // 완료 아이콘 지우기(SFR-022)까지 EspressoMachine.Open 이 처리
                    UnityEventTools.AddVoidPersistentListener(onInteract, business.GetComponent<CafeTime.EspressoShot.EspressoMachine>().Open);
                    break;
                case Screen.IceMaker: Open(onInteract, ui.IceMaker); break;
                case Screen.Water: Open(onInteract, ui.Water); break;
                case Screen.DrinkRoom: Open(onInteract, ui.DrinkRoom); break;
                case Screen.ShakeRoom: Open(onInteract, ui.ShakeRoom); break;
                case Screen.TrayReturn: Open(onInteract, ui.TrayReturn); break;
                case Screen.Dishwash: Open(onInteract, ui.Dishwash); break;
                case Screen.Towel:
                    UnityEventTools.AddVoidPersistentListener(onInteract, station.AddComponent<TowelRack>().Interact);
                    break;
            }
        }

        static void Open(UnityEvent onInteract, CafeTime.UI.Popup screen) =>
            UnityEventTools.AddVoidPersistentListener(onInteract, screen.Open);

        // 그림 아래쪽부터 불투명한 맨 윗줄까지의 높이(칸). 그림을 못 읽으면 fallback
        static float OpaqueHeight(string path, float fallback)
        {
            if (!File.Exists(path)) return fallback;
            var texture = new Texture2D(2, 2);
            texture.LoadImage(File.ReadAllBytes(path));
            var pixels = texture.GetPixels32();
            int w = texture.width, h = texture.height;
            Object.DestroyImmediate(texture);
            for (int y = h - 1; y >= 0; y--)
                for (int x = 0; x < w; x++)
                    if (pixels[y * w + x].a > 40) return fallback * (y + 1) / h;
            return fallback;
        }

        // 작업 시간이 있는 기기 위 진행 게이지 / 완료 아이콘 (SFR-022)
        static void AddWorkStatus(Screen screen, GameObject business, GameObject station, float height)
        {
            MonoBehaviour source = screen switch
            {
                Screen.Espresso => business.GetComponent<CafeTime.EspressoShot.EspressoMachine>(),
                Screen.Water => business.GetComponent<WaterDispenser>(),
                Screen.ShakeRoom => business.GetComponent<Blender>(),
                Screen.Dishwash => business.GetComponent<DishStation>(),
                _ => null,
            };
            if (source == null) return;
            var go = new GameObject("WorkStatus");
            go.transform.SetParent(station.transform, false);
            go.transform.localPosition = new Vector3(0, height + 0.2f, 0);
            // 작업별 완료 말풍선: 에스프레소 머신은 분쇄·샷 추출 둘 (2026-12-09 사용자 요청)
            var kinds = screen switch
            {
                Screen.Espresso => new[] { WorkKind.Grind, WorkKind.Shot },
                Screen.Water => new[] { WorkKind.Water },
                Screen.ShakeRoom => new[] { WorkKind.Blend },
                _ => new[] { WorkKind.Dish },
            };
            var icons = kinds.Select(kind =>
            {
                var done = Decoration($"Done {kind}", go.transform, LoadSprite($"{MapArtDir}/WorkDone{kind}.png"), 0, 0, 20);
                done.transform.localPosition = new Vector3(0, 0.35f, 0);
                return (Object)done.GetComponent<SpriteRenderer>();
            }).ToArray();
            var status = new SerializedObject(go.AddComponent<WorkStatusIcon>());
            Set(status, "source", source);
            var kindsProp = status.FindProperty("kinds");
            kindsProp.arraySize = kinds.Length;
            for (int i = 0; i < kinds.Length; i++) kindsProp.GetArrayElementAtIndex(i).intValue = (int)kinds[i];
            SetArray(status, "doneIcons", icons);
            Set(status, "gaugeFrame", LoadSprite($"{HudArt}/GaugeFrame.png"));
            Set(status, "gaugeFill", LoadSprite($"{HudArt}/GaugeFill.png"));
            status.ApplyModifiedPropertiesWithoutUndo();
        }

        // 기기 그림의 투명하지 않은 부분을 몇 픽셀 넓혀 만든 노란 외곽선. 그림이 바뀌면 다시 만든다
        static Sprite OutlineSprite(string sourcePath)
        {
            if (!File.Exists(sourcePath)) return null;
            Directory.CreateDirectory(OutlineDir);
            var outPath = $"{OutlineDir}/{Path.GetFileNameWithoutExtension(sourcePath)}Outline.png";
            const int pad = 8;
            if (!File.Exists(outPath) || File.GetLastWriteTimeUtc(outPath) < File.GetLastWriteTimeUtc(sourcePath))
            {
                var source = new Texture2D(2, 2);
                source.LoadImage(File.ReadAllBytes(sourcePath));
                int w = source.width, h = source.height, W = w + pad * 2, H = h + pad * 2;
                var alpha = source.GetPixels32().Select(p => p.a > 40).ToArray();
                bool Solid(int x, int y) => x >= 0 && y >= 0 && x < w && y < h && alpha[y * w + x];
                var pixels = new Color32[W * H];
                var glow = new Color32(0xFF, 0xE2, 0x7A, 0xFF);
                for (int y = 0; y < H; y++)
                for (int x = 0; x < W; x++)
                {
                    int sx = x - pad, sy = y - pad;
                    if (Solid(sx, sy)) continue;
                    bool near = false;
                    for (int dy = -6; dy <= 6 && !near; dy += 2)
                    for (int dx = -6; dx <= 6 && !near; dx += 2)
                        near = dx * dx + dy * dy <= 36 && Solid(sx + dx, sy + dy);
                    if (near) pixels[y * W + x] = glow;
                }
                var tex = new Texture2D(W, H, TextureFormat.RGBA32, false);
                tex.SetPixels32(pixels);
                File.WriteAllBytes(outPath, tex.EncodeToPNG());
                Object.DestroyImmediate(tex);
                Object.DestroyImmediate(source);
                AssetDatabase.ImportAsset(outPath);
                ConfigureWorldSprite(outPath, new Vector2(0.5f, (float)pad / H));
            }
            return AssetDatabase.LoadAssetAtPath<Sprite>(outPath);
        }

        // ───────── 플레이어 (SFR-015~021) ─────────

        static Transform BuildPlayer()
        {
            var go = new GameObject("Player");
            go.transform.position = M.PlayerStart;
            var body = go.AddComponent<Rigidbody2D>();
            body.interpolation = RigidbodyInterpolation2D.Interpolate;
            // 발밑만 충돌 영역 → 기기 앞까지 자연스럽게 다가감
            // 모서리를 둥글게(edgeRadius) 해서 이어 붙은 벽 타일·화분 사이 이음새에 걸리지 않게 함. 바깥 크기는 0.6x0.3 그대로
            var feet = go.AddComponent<BoxCollider2D>();
            feet.size = new Vector2(0.5f, 0.2f);
            feet.edgeRadius = 0.05f;
            feet.offset = new Vector2(0, 0.15f);
            var sr = go.AddComponent<SpriteRenderer>();
            sr.spriteSortPoint = SpriteSortPoint.Pivot;
            var movement = go.AddComponent<PlayerMovement>();

            var anim = new SerializedObject(go.AddComponent<PlayerAnimator>());
            Set(anim, "movement", movement);
            foreach (var dir in new[] { "down", "up", "left", "right" })
            {
                string Frame(int step) => $"{PlayerArtDir}/Player{char.ToUpper(dir[0]) + dir.Substring(1)}{step}.png";
                var idle = LoadSprite(Frame(0));
                Set(anim, dir + ".idle", idle);
                var walk = anim.FindProperty(dir + ".walk");
                var frames = new[] { LoadSprite(Frame(1)), idle, LoadSprite(Frame(2)), idle };
                walk.arraySize = frames.Length;
                for (int i = 0; i < frames.Length; i++)
                    walk.GetArrayElementAtIndex(i).objectReferenceValue = frames[i];
                if (dir == "down") sr.sprite = idle;
            }
            anim.ApplyModifiedPropertiesWithoutUndo();

            // 상호작용 키 안내 (오브젝트 위에 표시, 하나를 옮겨 가며 사용)
            var prompt = new GameObject("InteractPrompt").AddComponent<SpriteRenderer>();
            prompt.sortingOrder = 300;
            prompt.sprite = LoadSprite($"{HudArt}/PromptKeyBlank.png");
            // 키 이름은 설정에서 바뀌므로 글자로 얹는다 (ADR-0085)
            var key = new GameObject("Key").AddComponent<TMPro.TextMeshPro>();
            key.transform.SetParent(prompt.transform, false);
            key.rectTransform.sizeDelta = prompt.sprite.bounds.size * 0.72f;
            key.transform.localPosition = new Vector3(0, prompt.sprite.bounds.size.y * 0.06f, 0);
            key.font = GameFont;
            key.color = DarkCoffee;
            key.alignment = TMPro.TextAlignmentOptions.Center;
            key.textWrappingMode = TMPro.TextWrappingModes.NoWrap;
            key.enableAutoSizing = true;
            key.fontSizeMin = 0.5f;
            key.fontSizeMax = 3f;
            key.GetComponent<MeshRenderer>().sortingOrder = 301;
            AddKeyHint(key, "{Interact}");
            prompt.gameObject.SetActive(false);

            var interactor = new SerializedObject(go.AddComponent<PlayerInteractor>());
            Set(interactor, "prompt", prompt);
            interactor.ApplyModifiedPropertiesWithoutUndo();
            return go.transform;
        }

        // 커피잔·샷 컵 아이콘은 도트가 아닌 일러스트라 Bilinear (docs/ART_STYLE.md 1장, 샷 컵은 2026-11-17 스테인리스 일러스트로 교체)
        static void SetItemSprites(SerializedObject icons) =>
            SetArray(icons, "sprites", System.Enum.GetNames(typeof(ItemSprite))
                .Select(n => (Object)LoadSprite($"{ItemIconDir}/{n}.png")).ToArray());

        // 씬을 다시 만들지 않고 물건 아이콘 배열만 ItemSprite 순서대로 다시 채운다 (새 아이콘 추가 시)
        [MenuItem("CafeTime/Update Item Icons")]
        public static void UpdateItemIcons()
        {
            var scene = UnityEngine.SceneManagement.SceneManager.GetActiveScene();
            if (EditorApplication.isPlaying || scene.path != ScenePath)
            {
                Debug.LogWarning("Play를 멈추고 Cafe 씬을 연 뒤 실행하세요.");
                return;
            }
            var itemIcons = scene.GetRootGameObjects().SelectMany(r => r.GetComponentsInChildren<ItemIcons>(true)).FirstOrDefault();
            if (itemIcons == null)
            {
                Debug.LogWarning("Cafe 씬에 ItemIcons 가 없습니다. 변경하지 않았습니다.");
                return;
            }
            PrepareCupIcons();
            var icons = new SerializedObject(itemIcons);
            SetItemSprites(icons);
            icons.ApplyModifiedProperties();
            EditorSceneManager.MarkSceneDirty(scene);
            Debug.Log("물건 아이콘 배열을 갱신했습니다. 씬을 저장하세요.");
        }

        static void PrepareCupIcons()
        {
            foreach (var path in Directory.GetFiles(ItemIconDir, "*.png").Select(p => p.Replace('\\', '/')))
            {
                string name = Path.GetFileNameWithoutExtension(path);
                if (!name.StartsWith("Cup") && !name.StartsWith("ShotGlass") && name != "DirtyCeramic" && name != "DirtyPlastic") continue;
                if (!(AssetImporter.GetAtPath(path) is TextureImporter importer)) continue;
                importer.filterMode = FilterMode.Bilinear;
                importer.SaveAndReimport();
            }
        }

        // ───────── 맵 그림 임포트 (1칸 = 128px) ─────────

        // centered 에 있는 그림(타일 등)은 가운데, 나머지는 아래쪽 가운데 기준점. only 가 있으면 그 파일만
        static void PrepareWorldSprites(string folder, string[] centered, string[] only = null)
        {
            if (!Directory.Exists(folder)) return;
            foreach (var path in Directory.GetFiles(folder, "*.png").Select(p => p.Replace('\\', '/')))
            {
                var name = Path.GetFileNameWithoutExtension(path);
                if (only != null && !only.Contains(name)) continue;
                bool center = centered != null && centered.Contains(name);
                ConfigureWorldSprite(path, center ? new Vector2(0.5f, 0.5f) : new Vector2(0.5f, 0f));
            }
        }

        // 왼쪽·오른쪽만 늘어나지 않는 9-slice 테두리 (가로로 늘려 쓰는 게이지)
        static void SetSideBorder(string path, float side)
        {
            if (!(AssetImporter.GetAtPath(path) is TextureImporter importer)) return;
            importer.spriteBorder = new Vector4(side, 0, side, 0);
            importer.SaveAndReimport();
        }

        static void ConfigureWorldSprite(string path, Vector2 pivot)
        {
            if (!(AssetImporter.GetAtPath(path) is TextureImporter importer)) return;
            importer.textureType = TextureImporterType.Sprite;
            importer.spriteImportMode = SpriteImportMode.Single;
            importer.spritePixelsPerUnit = PixelsPerUnit;
            importer.filterMode = FilterMode.Point;
            importer.textureCompression = TextureImporterCompression.Uncompressed;
            importer.mipmapEnabled = false;
            importer.alphaIsTransparency = true;
            var settings = new TextureImporterSettings();
            importer.ReadTextureSettings(settings);
            settings.spriteAlignment = (int)SpriteAlignment.Custom;
            settings.spritePivot = pivot;
            settings.spriteMeshType = SpriteMeshType.FullRect;
            importer.SetTextureSettings(settings);
            importer.SaveAndReimport();
        }
    }
}
