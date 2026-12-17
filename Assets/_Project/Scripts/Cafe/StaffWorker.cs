using System.Collections;
using System.Collections.Generic;
using System.Linq;
using CafeTime.Core;
using UnityEngine;

namespace CafeTime.Cafe
{
    // 알바생 한 명의 하루 (ADR-0057): 맡은 일 중 급한 순서(테이블 청소 → 퇴식구 쟁반 → 설거지 → 서빙 → 음료 제작)로 일감을 찾아
    // 걸어가 처리하고, 할 일이 없으면 대기 자리로 돌아간다. 걷기·그림은 손님(Customer)과 같은 방식.
    // 테이블 청소와 서빙은 한 번 하고 나면 정해진 시간 동안 쉰다 (ADR-0077)
    public class StaffWorker : MonoBehaviour
    {
        StaffDefinition definition;
        Customer body;
        StaffManager manager;
        StaffManager.Place here;
        StaffManager.Place idle;
        GameBalance balance;
        WorldGauge gauge; // 음료 제작 진행 (머리 위)
        SpriteRenderer drinkIcon; // 지금 만드는 음료 그림 (게이지 위)
        const float drinkIconBottom = 1.82f; // 게이지(1.7) 바로 위
        const float drinkIconHeight = 0.5f;
        float cleanRest;  // 다음 테이블 청소까지 남은 쉬는 시간 (ADR-0077)
        float serveRest;  // 다음 서빙까지 남은 쉬는 시간

        public void Init(StaffDefinition staff, Customer customer, StaffManager owner, StaffManager.Place idlePlace)
        {
            definition = staff;
            body = customer;
            manager = owner;
            here = idle = idlePlace;
            balance = GameBalance.Instance;
            if (definition.Does(StaffTask.Drinks)) manager.DrinkHud.ShowIdle(definition.DisplayName);
            StartCoroutine(Run());
        }

        IEnumerator Run()
        {
            while (true)
            {
                if (definition.Does(StaffTask.Tables) && cleanRest <= 0f && manager.TryClaimTable(out var table))
                    yield return CleanTable(table);
                else if (definition.Does(StaffTask.Trays) && manager.TryClaimTrays())
                    yield return ClearTrays();
                else if (definition.Does(StaffTask.Dishes) && manager.TryClaimDishes())
                    yield return WashDishes();
                else if (definition.Does(StaffTask.Serve) && serveRest <= 0f && manager.HasServeWork)
                    yield return ServeTray();
                else if (definition.Does(StaffTask.Drinks) && manager.TryClaimDrinkOrder(definition, out var order))
                    yield return MakeDrinks(order);
                else if (here != idle)
                    yield return WalkTo(idle);
                else
                    yield return null;
            }
        }

        void Update()
        {
            cleanRest -= GameClock.Delta;
            serveRest -= GameClock.Delta;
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
            cleanRest = balance.StaffCleanInterval;
        }

        // 픽업대에서 다 채운 쟁반을 들고 그 손님 테이블로 가져다준다 (ADR-0077). 그 사이 손님이 떠나면 쟁반은 사라진다
        IEnumerator ServeTray()
        {
            yield return WalkTo(manager.PickupPlace);
            if (!manager.Pickup.TryLiftForStaff(out var tray)) yield break; // 그 사이 플레이어가 들고 감
            var party = tray.Order.Party;
            var table = party.Table;
            yield return WalkTo(manager.TablePlace(table));
            if (OrderBoard.Instance.Orders.Contains(tray.Order) && !CustomerManager.Instance.Deliver(tray.Order, tray.Items))
                manager.Pickup.PutBack(tray);
            serveRest = balance.StaffServeInterval;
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
        // 늘 완벽한 맛이고, 선반의 깨끗한 잔을 쓴다(잔이 없으면 생길 때까지 기다림). 손님이 떠나거나 쟁반이 나가면 그만둔다
        IEnumerator MakeDrinks(Order order)
        {
            var pickup = manager.Pickup;
            // 손님이 떠났거나, 쟁반이 나갔거나, 플레이어가 트레이를 다 채웠으면 그만둔다
            bool Gone() => !OrderBoard.Instance.Orders.Contains(order) || pickup.IsOut(order) || pickup.PlacedCount(order) >= order.ItemCount;

            yield return WalkTo(manager.DrinkPlace);
            if (gauge == null)
            {
                gauge = WorldGauge.Create(transform, manager.GaugeFrame, manager.GaugeFill, warnColors: false);
                gauge.transform.localPosition = new Vector3(0, 1.7f, 0); // 손님 머리 위 게이지와 같은 높이 (CustomerManager.headHeight)
            }
            int cupNumber = 0;
            foreach (var line in order.PreparationLines)
            for (int i = 0; i < line.Quantity; i++)
            {
                if (Gone()) break;
                cupNumber++;
                manager.SetDrinkMaking(order, line, cupNumber);
                ShowDrinkIcon(ItemIcons.ForMenu(line.Menu, line.Temperature));
                manager.DrinkHud.ShowMaking(line, cupNumber, order.ItemCount);
                float total = balance.StaffDrinkSeconds, left = total;
                gauge.Show(true);
                while (left > 0f && !Gone())
                {
                    left -= GameClock.Delta;
                    gauge.Set(1f - left / total);
                    manager.DrinkHud.SetProgress(1f - left / total);
                    yield return null;
                }
                var cupType = line.Temperature == Temperature.Hot ? CupType.Ceramic : CupType.Plastic;
                while (!Gone() && !CupShelf.Instance.TryTakeForStaff(cupType))
                {
                    manager.DrinkHud.ShowWaitingCup();
                    yield return null;
                }
                gauge.Show(false);
                ShowDrinkIcon(null);
                if (Gone()) break;
                var cup = new Cup(cupType);
                cup.Finish(line.Menu, line.Temperature, DrinkGrade.Perfect, line.Options); // 주문 옵션·지정 라떼아트까지 맞춘다 (ADR-0078)
                cup.SetLatteArt(DrinkOptions.ToLatteArt(line.Options));
                if (!pickup.PlaceFromStaff(order, cup)) break;
            }
            gauge.Show(false);
            ShowDrinkIcon(null);
            manager.DrinkHud.ShowIdle(definition.DisplayName);
            manager.ReleaseDrinkOrder(order);
        }

        // 게이지 바로 위에 지금 만드는 음료 그림을 띄운다. null 이면 숨김 (2026-12-13 사용자 요청)
        void ShowDrinkIcon(Sprite sprite)
        {
            if (drinkIcon == null)
            {
                drinkIcon = new GameObject("DrinkIcon").AddComponent<SpriteRenderer>();
                drinkIcon.transform.SetParent(transform, false);
                drinkIcon.sortingOrder = 202; // 게이지(200·201)보다 앞
            }
            WorldItemSprite.Place(drinkIcon, sprite, 0f, drinkIconBottom, drinkIconHeight);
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
