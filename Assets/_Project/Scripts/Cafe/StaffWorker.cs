using System.Collections;
using System.Collections.Generic;
using System.Linq;
using CafeTime.Core;
using UnityEngine;

namespace CafeTime.Cafe
{
    // 알바생 한 명의 하루 (ADR-0057): 맡은 일 중 급한 순서(테이블 청소 → 퇴식구 쟁반 → 설거지 → 음료 제작)로 일감을 찾아
    // 걸어가 처리하고, 할 일이 없으면 주방 대기 자리로 돌아간다. 걷기·그림은 손님(Customer)과 같은 방식
    public class StaffWorker : MonoBehaviour
    {
        StaffDefinition definition;
        Customer body;
        StaffManager manager;
        StaffManager.Place here;
        StaffManager.Place idle;
        GameBalance balance;
        WorldGauge gauge; // 음료 제작 진행 (머리 위)

        public void Init(StaffDefinition staff, Customer customer, StaffManager owner, StaffManager.Place idlePlace)
        {
            definition = staff;
            body = customer;
            manager = owner;
            here = idle = idlePlace;
            balance = GameBalance.Instance;
            StartCoroutine(Run());
        }

        IEnumerator Run()
        {
            while (true)
            {
                if (definition.Does(StaffTask.Tables) && manager.TryClaimTable(out var table))
                    yield return CleanTable(table);
                else if (definition.Does(StaffTask.Trays) && manager.TryClaimTrays())
                    yield return ClearTrays();
                else if (definition.Does(StaffTask.Dishes) && manager.TryClaimDishes())
                    yield return WashDishes();
                else if (definition.Does(StaffTask.Drinks) && manager.TryClaimDrinkOrder(definition, out var order))
                    yield return MakeDrinks(order);
                else if (here != idle)
                    yield return WalkTo(idle);
                else
                    yield return null;
            }
        }

        IEnumerator WalkTo(StaffManager.Place place)
        {
            body.Walk(StaffManager.Route(here, place));
            here = place;
            while (body.IsMoving) yield return null;
            body.Face(place.Facing);
        }

        // 게임 시간으로 seconds 초 동안 일한다. stop 이 true 가 되면 바로 멈춤
        IEnumerator Work(float seconds, System.Func<bool> stop)
        {
            while (seconds > 0f && !stop())
            {
                seconds -= GameClock.Delta;
                yield return null;
            }
        }

        // 청소 요청이 뜬 테이블을 닦는다. 그 사이 플레이어가 닦았으면 그냥 돌아간다
        IEnumerator CleanTable(CafeTable table)
        {
            yield return WalkTo(manager.TablePlace(table));
            yield return Work(balance.StaffCleanSeconds, () => !table.CleaningRequested);
            if (table.CleaningRequested) table.Clean();
            manager.ReleaseTable(table);
        }

        // 퇴식구 쟁반을 하나씩 정리한다: 쓰레기는 버리고, 잔·접시는 모아 설거지 대기 바구니에 넣는다
        IEnumerator ClearTrays()
        {
            yield return WalkTo(manager.TrayReturnPlace);
            var dishes = new List<TrayItemKind>();
            var slots = TrayReturn.Instance.Slots;
            for (int i = 0; i < slots.Length; i++)
            {
                if (slots[i] == null) continue;
                int slot = i;
                yield return Work(balance.StaffCleanSeconds, () => slots[slot] == null);
                var taken = TrayReturn.Instance.ClearSlot(slot);
                if (taken != null) dishes.AddRange(taken);
            }
            manager.ReleaseTrays();
            if (dishes.Count == 0) yield break;
            yield return WalkTo(manager.DishPlace);
            foreach (var dish in dishes) DishStation.Instance.Enqueue(dish);
        }

        // 음료 제조실 앞에서 맡은 주문의 음료를 한 잔씩 만들어 픽업대 트레이에 올린다 (ADR-0074).
        // 늘 완벽한 맛이고, 선반의 깨끗한 잔을 쓴다(잔이 없으면 생길 때까지 기다림). 손님이 떠나거나 호출되면 그만둔다
        IEnumerator MakeDrinks(Order order)
        {
            var pickup = manager.Pickup;
            // 손님이 떠났거나, 호출됐거나, 플레이어가 트레이를 다 채웠으면 그만둔다
            bool Gone() => !OrderBoard.Instance.Orders.Contains(order) || pickup.IsCalled(order) || pickup.PlacedCount(order) >= order.ItemCount;

            yield return WalkTo(manager.DrinkPlace);
            if (gauge == null)
            {
                gauge = WorldGauge.Create(transform, manager.GaugeFrame, manager.GaugeFill, warnColors: false);
                gauge.transform.localPosition = new Vector3(0, 1.7f, 0); // 손님 머리 위 게이지와 같은 높이 (CustomerManager.headHeight)
            }
            foreach (var line in order.PreparationLines)
            for (int i = 0; i < line.Quantity; i++)
            {
                if (Gone()) break;
                float total = balance.StaffDrinkSeconds, left = total;
                gauge.Show(true);
                while (left > 0f && !Gone())
                {
                    left -= GameClock.Delta;
                    gauge.Set(1f - left / total);
                    yield return null;
                }
                var cupType = line.Temperature == Temperature.Hot ? CupType.Ceramic : CupType.Plastic;
                while (!Gone() && !CupShelf.Instance.TryTakeForStaff(cupType)) yield return null;
                gauge.Show(false);
                if (Gone()) break;
                var cup = new Cup(cupType);
                cup.Finish(line.Menu, line.Temperature, DrinkGrade.Perfect);
                if (!pickup.PlaceFromStaff(order, cup)) break;
            }
            gauge.Show(false);
            manager.ReleaseDrinkOrder(order);
        }

        // 싱크대 앞에서 잔·접시를 닦는다. 청소도 맡은 알바생은 청소 요청이 뜨면 손을 멈추고 간다
        IEnumerator WashDishes()
        {
            yield return WalkTo(manager.DishPlace);
            var dish = DishStation.Instance;
            while (dish.InSink != null && !(definition.Does(StaffTask.Tables) && manager.HasTableWork))
            {
                dish.AutoScrub(GameClock.Delta, balance.StaffWashSeconds);
                yield return null;
            }
            manager.ReleaseDishes();
        }
    }
}
