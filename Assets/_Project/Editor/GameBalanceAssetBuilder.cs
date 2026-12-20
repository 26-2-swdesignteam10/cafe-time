using System.IO;
using System.Linq;
using CafeTime.Core;
using UnityEditor;
using UnityEngine;

namespace CafeTime.EditorTools
{
    // CafeTime > Create Game Balance : Resources/GameBalance.asset 생성 (ADR-0009)
    // 이미 있으면 기존 수치를 보존하고 메뉴 구성 동기화(ADR-0038)·재료 아이콘 연결을 한다.
    public static class GameBalanceAssetBuilder
    {
        const string AssetPath = "Assets/_Project/Resources/GameBalance.asset";
        const string IconFolder = "Assets/_Project/Art/Icons/Ingredients";

        [MenuItem("CafeTime/Create Game Balance")]
        public static void CreateOrUpdate()
        {
            var balance = AssetDatabase.LoadAssetAtPath<GameBalance>(AssetPath);
            if (balance == null)
            {
                Directory.CreateDirectory(Path.GetDirectoryName(AssetPath));
                balance = ScriptableObject.CreateInstance<GameBalance>(); // 기본값 = docs/GAME_DATA.md 임시 값
                AssetDatabase.CreateAsset(balance, AssetPath);
                Debug.Log("GameBalance 에셋 생성: " + AssetPath);
            }

            balance.EnsureCatalog();
            RaiseCupCounts(balance);
            MigrateBusinessHours(balance);
            RaiseWaterSeconds(balance);
            MigrateRent(balance);
            MigrateEquipment(balance);
            MigrateAdr0074(balance);
            MigrateAdr0075(balance); // ADR-0073 의 엔딩 04 값(600000 → 450000) 이전보다 뒤에 둔다
            MigrateStirTurns(balance);
            MigrateAdr0077(balance);
            EaseDay10Boss(balance);
            CalmBossDays(balance);
            EaseDay15Boss(balance);
            EditorUtility.SetDirty(balance);
            AssignIcons(balance);
            AssetDatabase.SaveAssets();
            Selection.activeObject = balance;
        }

        // 기존 에셋의 컵 개수가 2026-11-18 늘린 값(HOT 16, ICE 20)보다 적으면 올린다. 더 많이 바꿔 둔 값은 그대로
        static void RaiseCupCounts(GameBalance balance)
        {
            var so = new SerializedObject(balance);
            var ceramic = so.FindProperty("ceramicCups");
            var plastic = so.FindProperty("plasticCups");
            ceramic.intValue = Mathf.Max(ceramic.intValue, 16);
            plastic.intValue = Mathf.Max(plastic.intValue, 20);
            so.ApplyModifiedPropertiesWithoutUndo();
        }

        // 기존 에셋의 영업 시간이 예전 값이면 지금 값으로 바꾼다. 따로 고친 값은 그대로
        //  - 1시간 120초 → 35초 (ADR-0021)
        //  - 입장 마감 17:30·종료 18시(ADR-0044) → 입장 마감 20시·마감 21시 (ADR-0055)
        static void MigrateBusinessHours(GameBalance balance)
        {
            var so = new SerializedObject(balance);
            var seconds = so.FindProperty("secondsPerGameHour");
            var entry = so.FindProperty("entryCloseHour");
            var close = so.FindProperty("closeHour");
            if (Mathf.Approximately(seconds.floatValue, 120f)) seconds.floatValue = 35f;
            if (Mathf.Approximately(entry.floatValue, 17.5f)) entry.floatValue = 20f;
            if (close.intValue == 18) close.intValue = 21;
            so.ApplyModifiedPropertiesWithoutUndo();
        }

        // 물 받는 시간이 2026-11-24 사용자 요청 값(7초)보다 짧으면 올린다. 에셋에 3초가 남아 있던 문제도 같이 고친다. 더 길게 바꿔 둔 값은 그대로
        static void RaiseWaterSeconds(GameBalance balance)
        {
            var so = new SerializedObject(balance);
            var water = so.FindProperty("waterSeconds");
            water.floatValue = Mathf.Max(water.floatValue, 7f);
            so.ApplyModifiedPropertiesWithoutUndo();
        }

        // 임대료가 예전 값이면 지금 기본값으로 바꾼다 (ADR-0056, ADR-0074). 따로 고친 값은 그대로
        static void MigrateRent(GameBalance balance)
        {
            var so = new SerializedObject(balance);
            var rent = so.FindProperty("rentByDay");
            // 예전 값: 매일 ₩60,000 (ADR-0056 이전) 또는 ₩40,000 + 하루 ₩4,000 (ADR-0056, ADR-0074 에서 바꿈)
            bool flat = rent.arraySize > 0, adr0056 = rent.arraySize > 0;
            for (int i = 0; i < rent.arraySize; i++)
            {
                int value = rent.GetArrayElementAtIndex(i).intValue;
                flat &= value == 60000;
                adr0056 &= value == 40000 + 4000 * i;
            }
            if (!flat && !adr0056) return;
            var values = GameBalance.DefaultRent();
            rent.arraySize = values.Length;
            for (int i = 0; i < values.Length; i++) rent.GetArrayElementAtIndex(i).intValue = values[i];
            so.ApplyModifiedPropertiesWithoutUndo();
        }

        // ADR-0057 처음 값. 에셋의 장비 가격·효과 글자가 이 값 그대로면 지금 코드 기본값으로 바꾸고, 따로 고친 값은 그대로 둔다 (ADR-0073)
        static readonly (Equipment id, int[] prices, string[] stages)[] Adr0057Equipment =
        {
            (Equipment.Dishwasher, new[] { 15000, 30000, 60000 }, new[] { "문지르기 절반", "한 번에 2개", "자동 설거지" }),
            (Equipment.IceMaker, new[] { 10000, 20000, 40000 }, new[] { "제빙 속도 1.5배", "보관량 2배", "제빙 속도 2배" }),
            (Equipment.Espresso, new[] { 15000, 30000, 60000 }, new[] { "분쇄 시간 절반", "추출 4초", "샷 2잔 동시 추출" }),
            (Equipment.Pos, new[] { 12000, 25000, 50000 }, new[] { "줄 인내심 +20%", "줄 인내심 +40%", "키오스크 자동 주문" }),
            (Equipment.TrayReturn, new[] { 8000, 16000, 30000 }, new[] { "쟁반 6칸", "냅킨 없음", "쟁반 8칸" }),
            (Equipment.Water, new[] { 8000, 16000, 35000 }, new[] { "물 받기 5초", "물 받기 3초", "두 구역 동시" }),
        };

        // 장비 효과 수치: ADR-0057 처음 값 → ADR-0073 값
        static readonly (string field, float old, float now)[] Adr0073Values =
        {
            ("upgradedDishesPerWash", 2f, 3f),
            ("iceSpeedLevel1", 1.5f, 2f),
            ("iceSpeedLevel3", 2f, 3f),
            ("upgradedExtractSeconds", 4f, 3f),
            ("posPatiencePerLevel", 0.2f, 0.3f),
            ("kioskSeconds", 4f, 2f),
            ("waterSecondsLevel1", 5f, 4f),
            ("waterSecondsLevel2", 3f, 2f),
            ("ending04Profit", 600000f, 450000f),
        };

        static void MigrateEquipment(GameBalance balance)
        {
            var values = new SerializedObject(balance);
            foreach (var (field, old, now) in Adr0073Values)
            {
                var p = values.FindProperty(field);
                if (p == null) continue;
                if (p.propertyType == SerializedPropertyType.Integer) { if (p.intValue == (int)old) p.intValue = (int)now; }
                else if (Mathf.Approximately(p.floatValue, old)) p.floatValue = now;
            }
            values.ApplyModifiedPropertiesWithoutUndo();

            var defaults = GameBalance.DefaultEquipment();
            var so = new SerializedObject(balance);
            var list = so.FindProperty("equipment");
            for (int i = 0; i < list.arraySize; i++)
            {
                var element = list.GetArrayElementAtIndex(i);
                var id = (Equipment)element.FindPropertyRelative("id").enumValueIndex;
                var old = Adr0057Equipment.FirstOrDefault(e => e.id == id);
                var now = defaults.FirstOrDefault(d => d.Id == id);
                if (old.prices == null || now == null) continue;
                var prices = element.FindPropertyRelative("prices");
                var stages = element.FindPropertyRelative("stages");
                for (int level = 0; level < old.prices.Length; level++)
                {
                    if (level < prices.arraySize && prices.GetArrayElementAtIndex(level).intValue == old.prices[level])
                        prices.GetArrayElementAtIndex(level).intValue = now.PriceOf(level + 1);
                    if (level < stages.arraySize && stages.GetArrayElementAtIndex(level).stringValue == old.stages[level])
                        stages.GetArrayElementAtIndex(level).stringValue = now.StageText(level + 1);
                }
            }
            so.ApplyModifiedPropertiesWithoutUndo();
        }

        // ADR-0073 값 → ADR-0074 값 (시작 자금 0원, 장비 효과 조정). 따로 고친 값은 그대로
        static readonly (string field, float old, float now)[] Adr0074Values =
        {
            ("startingMoney", 150000f, 0f),
            ("upgradedGrindSeconds", 3f, 4f),
            ("upgradedExtractSeconds", 3f, 4f),
            ("waterSecondsLevel1", 4f, 6f),
            ("waterSecondsLevel2", 2f, 5f),
        };

        // ADR-0074 값 → ADR-0075 값 (엔딩 기준에 장비 가치 포함). 따로 고친 값은 그대로
        static readonly (string field, int old, int now)[] Adr0075Values =
        {
            ("ending03Profit", 150000, 300000),
            ("ending04Profit", 450000, 600000),
        };

        // 젓기 바퀴 수: 예전 기본값 3 그대로면 5로 (2026-12-14 사용자 요청, docs/GAME_DATA.md)
        static void MigrateStirTurns(GameBalance balance)
        {
            var so = new SerializedObject(balance);
            var p = so.FindProperty("stirTurns");
            if (p != null && Mathf.Approximately(p.floatValue, 3f)) p.floatValue = 5f;
            so.ApplyModifiedPropertiesWithoutUndo();
        }

        static void MigrateAdr0075(GameBalance balance)
        {
            var so = new SerializedObject(balance);
            foreach (var (field, old, now) in Adr0075Values)
            {
                var p = so.FindProperty(field);
                if (p != null && p.intValue == old) p.intValue = now;
            }
            so.ApplyModifiedPropertiesWithoutUndo();
        }

        // 장비 단계 설명: ADR-0073 글자 → ADR-0074 글자
        static readonly (Equipment id, string[] old)[] Adr0073Stages =
        {
            (Equipment.Espresso, new[] { "분쇄 3초", "추출 3초", "동시 추출·찌꺼기 자동" }),
            (Equipment.TrayReturn, new[] { "쟁반 6칸", "쓰레기 자동 처리", "쟁반 8칸" }),
            (Equipment.Water, new[] { "물 받기 4초", "물 받기 2초", "두 구역·자동 받기" }),
        };

        // 알바생 맡는 일: 예전 값 그대로면 바꾼다 (ADR-0074)
        static readonly (string id, StaffTask oldTasks, string oldText)[] Adr0057Staff =
        {
            ("Minji", StaffTask.Tables | StaffTask.Trays, "테이블 청소, 쟁반 정리"),
            ("Youngja", StaffTask.Tables | StaffTask.Trays | StaffTask.Dishes, "청소, 쟁반 정리, 설거지"),
        };

        static void MigrateAdr0074(GameBalance balance)
        {
            var so = new SerializedObject(balance);
            foreach (var (field, old, now) in Adr0074Values)
            {
                var p = so.FindProperty(field);
                if (p == null) continue;
                if (p.propertyType == SerializedPropertyType.Integer) { if (p.intValue == (int)old) p.intValue = (int)now; }
                else if (Mathf.Approximately(p.floatValue, old)) p.floatValue = now;
            }

            // 제빙기는 업그레이드 대상에서 뺀다
            var defaults = GameBalance.DefaultEquipment();
            var list = so.FindProperty("equipment");
            for (int i = list.arraySize - 1; i >= 0; i--)
            {
                var element = list.GetArrayElementAtIndex(i);
                var id = (Equipment)element.FindPropertyRelative("id").enumValueIndex;
                if (id == Equipment.IceMaker) { list.DeleteArrayElementAtIndex(i); continue; }
                var old = Adr0073Stages.FirstOrDefault(e => e.id == id);
                var now = defaults.FirstOrDefault(d => d.Id == id);
                if (old.old == null || now == null) continue;
                var stages = element.FindPropertyRelative("stages");
                for (int level = 0; level < old.old.Length && level < stages.arraySize; level++)
                    if (stages.GetArrayElementAtIndex(level).stringValue == old.old[level])
                        stages.GetArrayElementAtIndex(level).stringValue = now.StageText(level + 1);
            }

            var staffList = so.FindProperty("staff");
            for (int i = 0; i < staffList.arraySize; i++)
            {
                var element = staffList.GetArrayElementAtIndex(i);
                string id = element.FindPropertyRelative("id").stringValue;
                var old = Adr0057Staff.FirstOrDefault(s => s.id == id);
                if (old.id == null) continue;
                var tasks = element.FindPropertyRelative("tasks");
                var text = element.FindPropertyRelative("taskText");
                if (tasks.intValue != (int)old.oldTasks || text.stringValue != old.oldText) continue;
                var now = id == "Minji"
                    ? (tasks: StaffTask.Tables, text: "테이블 청소")
                    : (tasks: StaffTask.Drinks, text: "음료 제작");
                tasks.intValue = (int)now.tasks;
                text.stringValue = now.text;
            }
            so.ApplyModifiedPropertiesWithoutUndo();
        }

        // 테이블 서빙 (ADR-0077): 도윤은 설거지 → DAY 6 부터 서빙, 영자 씨는 이름만 혜선으로 바꾸고 DAY 11 부터.
        // 예전 값 그대로인 항목만 바꾼다
        static void MigrateAdr0077(GameBalance balance)
        {
            var so = new SerializedObject(balance);
            var staffList = so.FindProperty("staff");
            for (int i = 0; i < staffList.arraySize; i++)
            {
                var element = staffList.GetArrayElementAtIndex(i);
                string id = element.FindPropertyRelative("id").stringValue;
                var name = element.FindPropertyRelative("displayName");
                var tasks = element.FindPropertyRelative("tasks");
                var text = element.FindPropertyRelative("taskText");
                var unlock = element.FindPropertyRelative("unlockDay");
                if (id == "Doyun" && tasks.intValue == (int)StaffTask.Dishes && text.stringValue == "설거지")
                {
                    tasks.intValue = (int)StaffTask.Serve;
                    text.stringValue = "서빙";
                    if (unlock.intValue == 1) unlock.intValue = 6;
                }
                else if (id == "Youngja" && name.stringValue == "베테랑 영자 씨")
                {
                    name.stringValue = "베테랑 혜선";
                    if (unlock.intValue == 10) unlock.intValue = 11;
                }
            }
            so.ApplyModifiedPropertiesWithoutUndo();
        }

        // DAY 10 보스 완화 (2026-12-17 사용자 "어려움" 의견): 예전 값 그대로면 제한 시간 220 → 260초, HP 100 → 65
        static void EaseDay10Boss(GameBalance balance)
        {
            var so = new SerializedObject(balance);
            var bosses = so.FindProperty("bosses");
            for (int i = 0; i < bosses.arraySize; i++)
            {
                var boss = bosses.GetArrayElementAtIndex(i);
                var patience = boss.FindPropertyRelative("patience");
                var hp = boss.FindPropertyRelative("hp");
                if (boss.FindPropertyRelative("day").intValue != 10) continue;
                if (Mathf.Approximately(patience.floatValue, 220f)) patience.floatValue = 260f;
                if (hp.intValue == 100) hp.intValue = 65;
            }
            so.ApplyModifiedPropertiesWithoutUndo();
        }

        // DAY 15 사령관 완화 (2026-12-20 사용자 "너무 빡세다" 의견, 중간 완화 선택, SFR-009):
        // 예전 값 그대로면 HP 150 → 100, 제한 시간 110 → 150초, 고장 간격 40 → 60초. 옵션 2개는 유지
        static void EaseDay15Boss(GameBalance balance)
        {
            var so = new SerializedObject(balance);
            var bosses = so.FindProperty("bosses");
            for (int i = 0; i < bosses.arraySize; i++)
            {
                var boss = bosses.GetArrayElementAtIndex(i);
                if (boss.FindPropertyRelative("day").intValue != 15) continue;
                var hp = boss.FindPropertyRelative("hp");
                var patience = boss.FindPropertyRelative("patience");
                var breakInterval = boss.FindPropertyRelative("breakInterval");
                if (hp.intValue == 150) hp.intValue = 100;
                if (Mathf.Approximately(patience.floatValue, 110f)) patience.floatValue = 150f;
                if (Mathf.Approximately(breakInterval.floatValue, 40f)) breakInterval.floatValue = 60f;
            }
            so.ApplyModifiedPropertiesWithoutUndo();
        }

        // 보스 날은 손님이 1~2명씩 덜 오고 더 오래 기다린다 (2026-12-17 사용자 요청): 예전 값 그대로면 간격·인내심 1.5배, 일행 7:3:0:0
        static readonly (int day, Vector2 oldInterval, Vector2 interval, float oldOrder, float order, float oldServe, float serve, int[] oldWeights)[] BossDays =
        {
            (5, new Vector2(36, 60), new Vector2(54, 90), 26, 39, 320, 480, new[] { 4, 4, 2, 0 }),
            (10, new Vector2(27, 45), new Vector2(40, 68), 22, 33, 260, 390, new[] { 3, 3, 2, 1 }),
            (15, new Vector2(20, 32), new Vector2(30, 48), 18, 27, 210, 315, new[] { 2, 3, 3, 2 }),
        };

        static void CalmBossDays(GameBalance balance)
        {
            var so = new SerializedObject(balance);
            var days = so.FindProperty("difficultyByDay");
            foreach (var d in BossDays)
            {
                if (d.day > days.arraySize) continue;
                var row = days.GetArrayElementAtIndex(d.day - 1);
                var interval = row.FindPropertyRelative("arrivalInterval");
                var order = row.FindPropertyRelative("orderPatience");
                var serve = row.FindPropertyRelative("servePatience");
                if (interval.vector2Value == d.oldInterval) interval.vector2Value = d.interval;
                if (Mathf.Approximately(order.floatValue, d.oldOrder)) order.floatValue = d.order;
                if (Mathf.Approximately(serve.floatValue, d.oldServe)) serve.floatValue = d.serve;
                var weights = row.FindPropertyRelative("partySizeWeights");
                if (weights.arraySize != 4 || !d.oldWeights.Select((w, i) => weights.GetArrayElementAtIndex(i).intValue == w).All(same => same)) continue;
                var light = new[] { 7, 3, 0, 0 };
                for (int i = 0; i < light.Length; i++) weights.GetArrayElementAtIndex(i).intValue = light[i];
            }
            so.ApplyModifiedPropertiesWithoutUndo();
        }

        // 아이콘 파일 이름 = 재료 id 의 PascalCase (bean → Bean.png, syrup_vanilla → SyrupVanilla.png)
        static void AssignIcons(GameBalance balance)
        {
            BuilderUtil.PrepareSprites(IconFolder);
            var so = new SerializedObject(balance);
            var list = so.FindProperty("ingredients");
            int missing = 0;
            for (int i = 0; i < list.arraySize; i++)
            {
                var element = list.GetArrayElementAtIndex(i);
                string id = element.FindPropertyRelative("id").stringValue;
                var sprite = AssetDatabase.LoadAssetAtPath<Sprite>($"{IconFolder}/{ToPascal(id)}.png");
                if (sprite == null) missing++;
                element.FindPropertyRelative("icon").objectReferenceValue = sprite;
            }
            so.ApplyModifiedPropertiesWithoutUndo();
            if (missing > 0) Debug.LogWarning($"재료 아이콘 {missing}개가 없습니다. ({IconFolder})");
        }

        static string ToPascal(string id) =>
            string.Concat(id.Split('_').Select(part => char.ToUpperInvariant(part[0]) + part.Substring(1)));
    }
}
