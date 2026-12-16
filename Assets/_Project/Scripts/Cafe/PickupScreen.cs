using System.Collections.Generic;
using System.Linq;
using CafeTime.Core;
using CafeTime.UI;
using UnityEngine;

namespace CafeTime.Cafe
{
    // 픽업대 (SFR-056): 대기 중인 주문마다 트레이가 하나씩 생긴다. 손 칸에서 고른 완성 음료·디저트를
    // 트레이를 눌러(또는 끌어다) 놓고, '쟁반 들기'로 쟁반째 손 칸에 들어 손님 테이블로 가져다준다 (ADR-0018, ADR-0077).
    // 단체·인플루언서 주문은 대표가 픽업대 앞에서 기다리므로 '전달하기'로 바로 건넨다 (ADR-0042, ADR-0048).
    // 주문과 다른 메뉴도 놓을 수 있고, 덜 채운 채로 들고 갈 수도 있다 (만족도 하락)
    public class PickupScreen : Popup
    {
        [SerializeField] Transform trayContainer;
        [SerializeField] PickupTrayView trayTemplate;
        [SerializeField] GameObject emptyLabel;

        // 트레이에 물건을 놓거나 빼거나 트레이가 없어질 때. 맵의 픽업대 카운터 그림이 따라 바뀐다 (PickupCounterView)
        public event System.Action Changed;

        static readonly List<HeldItem> None = new List<HeldItem>();

        // 주문별 트레이에 놓인 물건. 창을 닫아도 남는다
        readonly Dictionary<Order, List<HeldItem>> trays = new Dictionary<Order, List<HeldItem>>();
        readonly List<PickupTrayView> views = new List<PickupTrayView>();
        readonly HashSet<Order> outOrders = new HashSet<Order>(); // 쟁반을 들고 나가 테이블로 가는 중 (ADR-0077)

        // 처음 열 때 정해진다 (창이 꺼진 채 시작). 쟁반은 창을 연 뒤에만 들 수 있으므로 손 칸 '버리기'에서 쓴다
        public static PickupScreen Instance { get; private set; }

        protected override void Awake()
        {
            base.Awake();
            Instance = this;
            trayTemplate.gameObject.SetActive(false);
            OrderBoard.Instance.Changed += RefreshIfOpen;
            OrderBoard.Instance.Removed += Discard;
        }

        void OnDestroy()
        {
            if (Instance == this) Instance = null;
            if (OrderBoard.Instance == null) return;
            OrderBoard.Instance.Changed -= RefreshIfOpen;
            OrderBoard.Instance.Removed -= Discard;
        }

        public override void Open()
        {
            base.Open();
            Refresh();
        }

        // 주문 내역 창의 영수증에 표시할, 이 주문 트레이에 놓인 물건 수
        public int PlacedCount(Order order) => trays.TryGetValue(order, out var items) ? items.Count : 0;

        // 이 주문 트레이에 놓인 물건
        public IReadOnlyList<HeldItem> Placed(Order order) => trays.TryGetValue(order, out var items) ? items : None;

        // 쟁반을 들고 나가 픽업대에 없는 주문 (플레이어나 서빙 알바생이 테이블로 가는 중)
        public bool IsOut(Order order) => outOrders.Contains(order);

        // 트레이를 누름: 손 칸에서 고른 물건을 놓는다. 고른 칸이 없으면 완성품을 든 첫 칸(왼쪽부터)
        public void Click(Order order)
        {
            var hands = HandInventory.Instance;
            int hand = hands.Selected;
            if (hand < 0) hand = hands.Find(item => item.Servable);
            if (hand >= 0) PlaceFromHand(order, hand);
        }

        // 완성 음료·디저트만, 주문 개수까지만 놓을 수 있다. 이 주문의 쟁반을 들고 있으면 쟁반째 내려놓는다
        public void PlaceFromHand(Order order, int hand)
        {
            var item = HandInventory.Instance[hand];
            if (item is ServingTray tray && tray.Order == order)
            {
                PutBack(HandInventory.Instance.Take(hand) as ServingTray);
                return;
            }
            if (item == null || !item.Servable || IsOut(order) || PlacedCount(order) >= order.ItemCount) return;
            if (!trays.TryGetValue(order, out var items)) trays[order] = items = new List<HeldItem>();
            items.Add(HandInventory.Instance.Take(hand));
            Refresh();
            Changed?.Invoke();
        }

        // 음료를 맡은 알바생이 완성 음료를 트레이에 올린다 (ADR-0074). 나갔거나 가득 찼으면 false
        public bool PlaceFromStaff(Order order, HeldItem item)
        {
            if (item == null || !item.Servable || IsOut(order) || PlacedCount(order) >= order.ItemCount) return false;
            if (!trays.TryGetValue(order, out var items)) trays[order] = items = new List<HeldItem>();
            items.Add(item);
            Refresh();
            Changed?.Invoke();
            return true;
        }

        // 트레이에 놓인 물건을 눌러 손으로 되돌림
        public void TakeBack(Order order, HeldItem item)
        {
            if (IsOut(order) || !trays.TryGetValue(order, out var items) || !items.Contains(item)) return;
            if (!HandInventory.Instance.TryAdd(item))
            {
                Toast.Show(ToastMessage.HandsFull);
                return;
            }
            items.Remove(item);
            Refresh();
            Changed?.Invoke();
        }

        // '쟁반 들기' (ADR-0077): 트레이에 놓인 물건을 쟁반째 손 칸 1칸에 든다.
        // 단체·인플루언서 주문은 '전달하기': 픽업대 앞에서 기다리는 대표에게 바로 건넨다 (ADR-0042, ADR-0048)
        public void Lift(Order order)
        {
            if (IsOut(order) || PlacedCount(order) == 0) return;
            if (order.IsEvent)
            {
                // 주문 목록에서 빠지며 트레이도 없어진다
                if (order.IsGroup) GroupOrderManager.Instance.Serve(order, trays[order]);
                else InfluencerManager.Instance.Serve(order, trays[order]);
                if (AudioManager.Instance != null) AudioManager.Instance.PlayServe();
                RefreshIfOpen();
                return;
            }
            var tray = new ServingTray(order, trays[order]);
            if (!HandInventory.Instance.TryAdd(tray))
            {
                Toast.Show(ToastMessage.HandsFull);
                return;
            }
            trays.Remove(order);
            outOrders.Add(order);
            Refresh();
            Changed?.Invoke();
        }

        // 서빙 알바생이 쟁반을 들고 나간다 (ADR-0077). 다 채워진 일반 손님 주문 중 손님이 앉아 기다리는 가장 오래된 주문
        public bool TryLiftForStaff(out ServingTray tray)
        {
            tray = null;
            var order = OrderBoard.Instance.Orders.FirstOrDefault(o => !o.IsEvent && !IsOut(o) && o.ItemCount > 0
                && PlacedCount(o) >= o.ItemCount && o.Party != null && o.Party.Current == CustomerParty.State.Waiting);
            if (order == null) return false;
            tray = new ServingTray(order, trays[order]);
            trays.Remove(order);
            outOrders.Add(order);
            RefreshIfOpen();
            Changed?.Invoke();
            return true;
        }

        // 들고 간 쟁반을 다시 픽업대 트레이에 내려놓는다 (손 칸에서 트레이로 끌어 놓기, 손 칸 '버리기')
        public void PutBack(ServingTray tray)
        {
            if (tray == null || !outOrders.Remove(tray.Order)) return;
            trays[tray.Order] = tray.Items;
            RefreshIfOpen();
            Changed?.Invoke();
        }

        // 손님이 받아 가거나 떠나 주문이 사라지면 트레이가 없어진다 (떠난 손님 트레이의 음료는 버려짐).
        // 플레이어가 그 쟁반을 들고 있었으면 손에서도 사라진다
        void Discard(Order order)
        {
            trays.Remove(order);
            if (outOrders.Remove(order))
            {
                var hands = HandInventory.Instance;
                int hand = hands != null ? hands.Find(item => item is ServingTray t && t.Order == order) : -1;
                if (hand >= 0) hands.Take(hand);
            }
            Changed?.Invoke();
        }

        void RefreshIfOpen()
        {
            if (isActiveAndEnabled) Refresh();
        }

        void Refresh()
        {
            var orders = OrderBoard.Instance.Orders;
            while (views.Count < orders.Count) views.Add(Instantiate(trayTemplate, trayContainer));
            for (int i = 0; i < views.Count; i++)
            {
                if (i < orders.Count) views[i].Setup(orders[i], trays.TryGetValue(orders[i], out var items) ? items : None, IsOut(orders[i]));
                else views[i].gameObject.SetActive(false);
            }
            emptyLabel.SetActive(orders.Count == 0);
        }
    }
}
