using System.Collections.Generic;
using System.Linq;
using System.Text;
using TMPro;
using UnityEngine;
using UnityEngine.EventSystems;
using UnityEngine.UI;

namespace CafeTime.Cafe
{
    // 픽업대 트레이 1개 = 주문 1건 (SFR-056): 주문 번호, 메뉴 줄, 음료 자리(주문 개수만큼), 쟁반 들기 버튼, 서빙 중 표시 (ADR-0077).
    // 자리마다 컵받침이 있고, 빈 자리에는 놓아야 할 음료의 그림자 모양을 보여 준다. 트레이·빈 자리를 누르거나 손 칸에서 끌어다 놓으면 놓이고,
    // 놓인 음료를 누르면 손으로 되돌린다
    public class PickupTrayView : MonoBehaviour, IDropHandler, IPointerClickHandler
    {
        [SerializeField] PickupScreen owner;
        [SerializeField] TMP_Text numberText;
        [SerializeField] TMP_Text linesText;
        [SerializeField] Transform slotContainer;
        [SerializeField] Button slotTemplate;   // 자리 그림 + 자식 "Icon"
        [SerializeField] GameObject servingMark; // 쟁반을 들고 나가 테이블로 가는 중 (ADR-0077)
        [Tooltip("'쟁반 들기' 버튼. 단체·인플루언서 주문이면 그림을 '전달하기'로 바꾼다")]
        [SerializeField] Button liftButton;
        [SerializeField] Sprite liftSprite;
        [SerializeField] Sprite handOverSprite;
        [Tooltip("음료를 맡은 알바생이 만들고 있으면 '이름 제조 중' (ADR-0074)")]
        [SerializeField] TMP_Text makerText;
        [Tooltip("단체 주문일 때만 보이는 줄: '단체 주문' 글자 이미지 + 마감 시각 (ADR-0042)")]
        [SerializeField] GameObject groupRow;
        [SerializeField] TMP_Text deadlineText;
        [Tooltip("빈 자리에 놓아야 할 음료의 그림자 색")]
        [SerializeField] Color hintColor = new Color(0.13f, 0.07f, 0.03f, 0.45f);

        readonly List<Button> slots = new List<Button>();
        Order order;

        void Awake()
        {
            slotTemplate.gameObject.SetActive(false);
        }

        public void Setup(Order order, IReadOnlyList<HeldItem> placed, bool isOut)
        {
            this.order = order;
            numberText.text = $"#{order.Number}";
            GroupDeadline.Show(order, groupRow, deadlineText);
            var staff = StaffManager.Instance;
            string maker = staff != null ? staff.DrinkMakerStatus(order) : null;
            var making = staff != null && !isOut ? staff.DrinkMakingLine(order) : null; // 알바생이 지금 만드는 줄은 강조 (2026-12-13 사용자 요청)
            if (makerText != null)
            {
                makerText.text = maker ?? "";
                makerText.gameObject.SetActive(maker != null && !isOut);
            }
            var sb = new StringBuilder();
            for (int i = 0; i < order.PreparationLines.Count; i++)
            {
                var line = order.PreparationLines[i];
                if (i > 0) sb.Append('\n');
                string label = $"{OrderText.LineLabel(line)} x{line.Quantity}";
                sb.Append(line == making ? $"<color={OrderText.MakingColor}><b>{label}</b></color>" : label);
            }
            linesText.text = sb.ToString();

            // 자리마다 주문한 음료 1개. 놓인 물건은 맞는 메뉴 자리부터, 맞는 자리가 없으면 남은 빈 자리에
            var wanted = order.PreparationLines.SelectMany(l => Enumerable.Repeat(l, l.Quantity)).ToList();
            var filled = new HeldItem[wanted.Count];
            var rest = new List<HeldItem>();
            foreach (var item in placed)
            {
                int index = wanted.FindIndex(w => w.Matches(item.Menu, item.Temperature));
                while (index >= 0 && filled[index] != null)
                    index = wanted.FindIndex(index + 1, w => w.Matches(item.Menu, item.Temperature));
                if (index >= 0) filled[index] = item;
                else rest.Add(item);
            }
            for (int i = 0; i < filled.Length && rest.Count > 0; i++)
            {
                if (filled[i] != null) continue;
                filled[i] = rest[0];
                rest.RemoveAt(0);
            }

            while (slots.Count < wanted.Count) slots.Add(Instantiate(slotTemplate, slotContainer));
            for (int i = 0; i < slots.Count; i++)
            {
                slots[i].gameObject.SetActive(i < wanted.Count);
                if (i >= wanted.Count) continue;
                var item = filled[i];
                var icon = slots[i].transform.Find("Icon").GetComponent<Image>();
                icon.sprite = item != null ? ItemIcons.Of(item) : ItemIcons.ForMenu(wanted[i].Menu, wanted[i].Temperature);
                icon.enabled = icon.sprite != null;
                icon.color = item != null ? Color.white : hintColor;
                slots[i].onClick.RemoveAllListeners();
                if (item != null) slots[i].onClick.AddListener(() => owner.TakeBack(order, item));
                else slots[i].onClick.AddListener(() => owner.Click(order));
            }

            if (servingMark != null) servingMark.SetActive(isOut);
            if (liftButton != null)
            {
                liftButton.image.sprite = order.IsEvent ? handOverSprite : liftSprite;
                liftButton.gameObject.SetActive(!isOut && placed.Count > 0);
                liftButton.onClick.RemoveAllListeners();
                liftButton.onClick.AddListener(() => owner.Lift(order));
            }
            gameObject.SetActive(true);
        }

        public void OnPointerClick(PointerEventData eventData)
        {
            if (eventData.button == PointerEventData.InputButton.Left) owner.Click(order);
        }

        public void OnDrop(PointerEventData eventData)
        {
            var hand = eventData.pointerDrag != null ? eventData.pointerDrag.GetComponent<HandSlotView>() : null;
            if (hand != null) owner.PlaceFromHand(order, hand.Hand);
        }
    }
}
