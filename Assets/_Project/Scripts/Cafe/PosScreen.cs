using System.Collections.Generic;
using System.Linq;
using CafeTime.Core;
using CafeTime.UI;
using TMPro;
using UnityEngine;
using UnityEngine.EventSystems;
using UnityEngine.InputSystem;
using UnityEngine.UI;

namespace CafeTime.Cafe
{
    // 포스기 화면 (SFR-026, 027). 플레이어가 손님 대사를 보고 직접 입력하고, 잘못 입력해도 그대로 주문서에 들어간다
    public class PosScreen : Popup
    {
        [Header("메뉴")]
        [Tooltip("MenuCategory 순서대로 (커피, 음료, 스무디·쉐이크, 디저트)")]
        [SerializeField] Button[] categoryTabs;
        [SerializeField] Sprite tabNormal;
        [SerializeField] Sprite tabSelected;
        [SerializeField] Transform menuContainer;
        [SerializeField] MenuButtonView menuTemplate;
        [SerializeField] TemperatureSelector temperature;

        [Header("주문 옵션 (ADR-0078): DrinkOptions.All 순서. 분류 탭 아래 요청사항 줄")]
        [SerializeField] Button[] optionButtons;
        [SerializeField] Sprite optionNormal;
        [SerializeField] Sprite optionSelected;

        [Header("주문 목록")]
        [SerializeField] Transform rowContainer;
        [SerializeField] OrderRowView rowTemplate;
        [SerializeField] Button minusButton;
        [SerializeField] Button plusButton;
        [SerializeField] Button deleteButton;
        [SerializeField] Button cancelButton;
        [SerializeField] Button payButton;
        [SerializeField] TMP_Text totalText;
        [SerializeField] ReceiptPopup receipt;

        [Header("손님 주문 채팅")]
        [SerializeField] OrderChatView chat;
        [Tooltip("주문 채팅 옆 손님 초상화 (대표 손님 외형)")]
        [SerializeField] Image portrait;
        [Tooltip("포스기 화면이 열려 있는 동안 숨길 HUD (주문 채팅 자리와 겹치는 양손 칸)")]
        [SerializeField] GameObject[] hideWhileOpen;

        readonly List<MenuButtonView> menuButtons = new List<MenuButtonView>();
        readonly List<OrderRowView> rows = new List<OrderRowView>();
        readonly List<OrderLine> lines = new List<OrderLine>();
        CustomerParty party;
        int selected = -1;
        int openedFrame = -1;
        int day = 1;

        protected override void Awake()
        {
            base.Awake();
            menuTemplate.gameObject.SetActive(false);
            rowTemplate.gameObject.SetActive(false);
            foreach (var menu in GameBalance.Instance.Menus)
            {
                var view = Instantiate(menuTemplate, menuContainer);
                view.Setup(menu, Add); // 카드 그림 = ItemIcons.ForMenu (손 칸의 완성 음료와 같은 그림)
                menuButtons.Add(view);
            }
            temperature.Changed += RefreshIcons; // HOT/ICE 를 바꾸면 카드 그림도 그 온도 그림으로 (2026-11-18 사용자 요청)
            RefreshIcons();
            for (int i = 0; i < categoryTabs.Length; i++)
            {
                var category = (MenuCategory)i;
                categoryTabs[i].onClick.AddListener(() => ShowCategory(category));
            }
            minusButton.onClick.AddListener(() => ChangeQuantity(-1));
            plusButton.onClick.AddListener(() => ChangeQuantity(+1));
            deleteButton.onClick.AddListener(DeleteSelected);
            cancelButton.onClick.AddListener(() => { lines.Clear(); selected = -1; Refresh(); }); // 입력한 음료·베이커리 목록을 비운다
            payButton.onClick.AddListener(Pay);
            optionButtons ??= new Button[0]; // 옵션 버튼이 없는 예전 씬에서도 포스기가 열리도록
            for (int i = 0; i < optionButtons.Length && i < DrinkOptions.All.Length; i++)
            {
                var option = DrinkOptions.All[i];
                optionButtons[i].onClick.AddListener(() => ToggleOption(option));
            }
        }

        public void Open(CustomerParty customerParty)
        {
            party = customerParty;
            openedFrame = Time.frameCount;
            lines.Clear();
            selected = -1;
            Open(); // 처음 열 때 Awake 에서 메뉴 카드를 만든다
            day = SaveSystem.Current != null ? SaveSystem.Current.day : 1;
            foreach (var view in menuButtons) view.SetLocked(!view.Menu.IsUnlocked(day)); // 해금 전 메뉴는 잠금 (ADR-0078)
            ShowCategory(MenuCategory.Coffee);
            Refresh();
            if (chat != null) chat.Show(party.Sentences); // 주문 대사를 보면서 입력하도록 함께 표시
            if (portrait != null)
            {
                portrait.sprite = party.Leader.Look.portrait;
                portrait.enabled = portrait.sprite != null;
            }
        }

        protected override void OnEnable()
        {
            base.OnEnable();
            SetHudHidden(true);
        }

        protected override void OnDisable()
        {
            base.OnDisable();
            SetHudHidden(false);
        }

        void SetHudHidden(bool hidden)
        {
            if (hideWhileOpen == null) return;
            foreach (var go in hideWhileOpen)
                if (go != null) go.SetActive(!hidden);
        }

        void ShowCategory(MenuCategory category)
        {
            // 해금 전 테마 신메뉴는 카드 자체를 숨긴다 (ADR-0078)
            foreach (var view in menuButtons) view.gameObject.SetActive(view.Menu.Category == category && view.Menu.IsListed(day));
            var scroll = menuContainer.GetComponentInParent<ScrollRect>();
            if (scroll != null) scroll.verticalNormalizedPosition = 1f; // 탭을 바꾸면 맨 위부터
            // HOT/ICE 를 고를 수 있는 메뉴가 있는 분류(커피)에서만 온도 선택 버튼을 보인다 (2026-11-17 사용자 요청)
            temperature.gameObject.SetActive(menuButtons.Any(v => v.Menu.Category == category && !v.Menu.IsDessert &&
                                                                  v.Menu.OnlyTemperature == Temperature.None));
            for (int i = 0; i < categoryTabs.Length; i++)
                categoryTabs[i].image.sprite = i == (int)category ? tabSelected : tabNormal;
        }

        void RefreshIcons()
        {
            foreach (var view in menuButtons) view.ShowIcon(temperature.For(view.Menu));
        }

        void Add(MenuDefinition menu)
        {
            var temp = temperature.For(menu);
            int index = lines.FindIndex(l => l.Matches(menu, temp, DrinkOption.None));
            if (index >= 0) lines[index].Quantity++;
            else
            {
                lines.Add(new OrderLine(menu, temp, 1));
                index = lines.Count - 1;
            }
            selected = index;
            Refresh();
        }

        // 고른 줄의 옵션을 켜고 끈다. 같은 메뉴·옵션 줄이 생기면 하나로 합친다 (ADR-0078)
        void ToggleOption(DrinkOption option)
        {
            if (selected < 0) return;
            var line = lines[selected];
            line.Options = DrinkOptions.Toggle(line.Options, option);
            int same = lines.FindIndex(l => l != line && l.Matches(line.Menu, line.Temperature, line.Options));
            if (same >= 0)
            {
                lines[same].Quantity += line.Quantity;
                lines.RemoveAt(selected);
                selected = same > selected ? same - 1 : same;
            }
            Refresh();
        }

        void ChangeQuantity(int delta)
        {
            if (selected < 0) return;
            lines[selected].Quantity += delta;
            if (lines[selected].Quantity <= 0) DeleteSelected();
            else Refresh();
        }

        // Enter 로 결제 (SFR-027). 포스기를 연 바로 그 프레임의 Enter(대화 넘기기 등)는 무시
        void Update()
        {
            // 마우스로 누른 버튼이 선택 상태로 남으면 Enter 가 그 버튼을 다시 눌러 버리므로 선택을 풀어 둔다
            var events = EventSystem.current;
            if (events != null && events.currentSelectedGameObject != null) events.SetSelectedGameObject(null);

            if (Time.frameCount == openedFrame || EventDialog.IsShowing) return; // 이벤트 대화 중 Enter 는 대사 넘기기 (SFR-008)
            var keyboard = Keyboard.current;
            if (keyboard != null && (keyboard.enterKey.wasPressedThisFrame || keyboard.numpadEnterKey.wasPressedThisFrame))
                Pay();
        }

        void DeleteSelected()
        {
            if (selected < 0) return;
            lines.RemoveAt(selected);
            selected = Mathf.Min(selected, lines.Count - 1);
            Refresh();
        }

        void Refresh()
        {
            while (rows.Count < lines.Count) rows.Add(Instantiate(rowTemplate, rowContainer));
            for (int i = 0; i < rows.Count; i++)
            {
                if (i >= lines.Count) { rows[i].gameObject.SetActive(false); continue; }
                int index = i;
                rows[i].Setup(lines[i], i == selected, () => { selected = index; Refresh(); });
            }
            int total = lines.Sum(l => l.Price);
            totalText.text = $"{total:N0}원";
            payButton.interactable = lines.Count > 0; // 주문 목록이 비어 있으면 결제 비활성화
            bool hasSelection = selected >= 0;
            minusButton.interactable = plusButton.interactable = deleteButton.interactable = hasSelection;
            RefreshOptions();
        }

        // 요청사항 줄: 고른 줄의 메뉴에 붙일 수 없는 옵션은 흐리게 막고, 켜진 옵션은 강조 (2026-12-17 사용자 요청)
        void RefreshOptions()
        {
            var line = selected >= 0 ? lines[selected] : null;
            var applicable = line == null || line.Menu.IsDessert ? DrinkOption.None
                : DrinkOptions.Applicable(GameBalance.Instance.FindRecipe(line.Menu.Id, line.Temperature), GameBalance.Instance);
            for (int i = 0; i < optionButtons.Length && i < DrinkOptions.All.Length; i++)
            {
                var option = DrinkOptions.All[i];
                bool usable = (applicable & option) != 0;
                optionButtons[i].interactable = usable;
                if (optionButtons[i].TryGetComponent<CanvasGroup>(out var group)) group.alpha = usable ? 1f : 0.45f; // 라벨 그림까지 흐리게
                optionButtons[i].image.sprite = line != null && (line.Options & option) != 0 ? optionSelected : optionNormal;
            }
        }

        void Pay()
        {
            if (lines.Count == 0 || party == null) return;
            var order = CustomerManager.Instance.TakeOrder(party, lines.Select(l => l.Copy()).ToList());
            party = null;
            Close();
            if (order != null)
            {
                if (AudioManager.Instance != null)
                    AudioManager.Instance.PlayPayment();

                receipt.Open(order);
            } // 결제 직전에 손님이 떠났으면 주문 없음
        }
    }
}
