using UnityEngine;

namespace CafeTime.Cafe
{
    // 음료를 기다리는 손님 테이블 (ADR-0077): 그 일행 주문의 쟁반을 들고 E 를 누르면 쟁반째 전달한다.
    // 다른 테이블 쟁반만 들고 있으면 막고 안내만 한다. 일행이 앉아 기다릴 때만 켜져 있다
    public class TableServeSpot : Interactable
    {
        [SerializeField] CafeTable table;

        public override void Interact()
        {
            var hands = HandInventory.Instance;
            var party = table.Party;
            if (party == null || party.Order == null) return;
            int hand = hands.Find(item => item is ServingTray t && t.Order == party.Order);
            if (hand < 0)
            {
                Toast.Show(hands.Holds<ServingTray>() ? ToastMessage.WrongTable : ToastMessage.NeedTray);
                return;
            }
            var tray = (ServingTray)hands.Take(hand);
            if (!CustomerManager.Instance.Deliver(tray.Order, tray.Items)) PickupScreen.Instance.PutBack(tray);
        }
    }
}
