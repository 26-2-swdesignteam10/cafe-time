using System.Linq;
using CafeTime.Core;
using UnityEngine;

namespace CafeTime.Cafe
{
    // 설거지 거리 이월 (ADR-0061, 2026-12-02 사용자 요청): 영업이 끝날 때 못 씻은 잔·접시는 다음 날에도 그대로 남는다.
    // 퇴식구 쟁반은 같은 칸에, 설거지 대기·싱크대·손에 든 더러운 잔·테이블에 남은 쟁반의 잔·접시는 설거지 대기로.
    // 쓰레기는 버리고, 건조대의 잔·접시는 밤새 말라 선반으로 돌아간다. 남은 잔·접시만큼 다음 날 선반 재고가 줄어든다
    public static class DishCarryOver
    {
        // 영업 종료 때 (BusinessDay). 저장은 하루 정산 때 (ADR-0005)
        public static void Save(SaveData save)
        {
            save.returnTrays.Clear();
            save.dirtyDishes.Clear();

            foreach (var tray in TrayReturn.Instance.Slots)
            {
                if (tray == null) continue;
                var record = new TrayRecord();
                record.items.AddRange(tray.Items.Where(k => !Tray.IsTrash(k)).Select(k => (int)k));
                if (record.items.Count > 0) save.returnTrays.Add(record);
            }

            var station = DishStation.Instance;
            if (station.InSink != null) save.dirtyDishes.Add((int)station.InSink.Value);
            save.dirtyDishes.AddRange(station.Waiting.Select(k => (int)k));

            var hands = HandInventory.Instance;
            for (int i = 0; i < HandInventory.SlotCount; i++)
                if (hands[i] is DirtyDish dish) save.dirtyDishes.Add((int)dish.Kind);

            foreach (var table in Object.FindObjectsByType<CafeTable>(FindObjectsSortMode.None))
                if (table.LeftTray != null)
                    save.dirtyDishes.AddRange(table.LeftTray.Items.Where(k => !Tray.IsTrash(k)).Select(k => (int)k));
        }

        // 영업 시작 때 (DishStation.Start, 모든 Awake 뒤)
        public static void Restore(SaveData save)
        {
            if (save == null) return;
            foreach (var record in save.returnTrays)
            {
                var tray = new Tray();
                tray.Items.AddRange(record.items.Select(i => (TrayItemKind)i));
                foreach (var kind in tray.Items) CupShelf.Instance.TakeOut(kind);
                TrayReturn.Instance.TryReturn(tray); // 퇴식구 칸 수는 업그레이드로 늘기만 한다
            }
            foreach (int i in save.dirtyDishes)
            {
                var kind = (TrayItemKind)i;
                CupShelf.Instance.TakeOut(kind);
                DishStation.Instance.Enqueue(kind);
            }
        }
    }
}
