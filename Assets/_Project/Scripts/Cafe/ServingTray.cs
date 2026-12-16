using System.Collections.Generic;
using UnityEngine;

namespace CafeTime.Cafe
{
    // 픽업대에서 들어 올린 주문 하나의 쟁반 (ADR-0077). 손 칸 1칸을 차지하고, 주문한 손님 테이블에서 E 를 누르면 전달된다.
    // 여러 개를 들고 여러 테이블을 돌 수 있다
    public class ServingTray : HeldItem
    {
        public Order Order { get; }
        public List<HeldItem> Items { get; }

        public ServingTray(Order order, List<HeldItem> items)
        {
            Order = order;
            Items = items;
        }

        public override Sprite Icon => ItemIcons.Get(ItemSprite.ServingTray);

        public override string Badge => $"#{Order.Number}";
    }
}
