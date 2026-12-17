using CafeTime.Core;
using CafeTime.UI;
using TMPro;
using UnityEngine;
using UnityEngine.UI;

namespace CafeTime.Cafe
{
    // 음료를 맡은 알바생(혜선)을 고용한 날 화면 왼쪽 위 상태 바 아래에 보이는 제작 현황: 만드는 음료·옵션·진행 게이지 (2026-12-17 사용자 요청).
    // StaffWorker 가 값을 넣는다. 고용하지 않은 날에는 panel 이 꺼진 채로 있다
    public class StaffDrinkHud : MonoBehaviour
    {
        [SerializeField] GameObject panel;
        [SerializeField] TMP_Text staffText;
        [SerializeField] TMP_Text drinkText;
        [SerializeField] TMP_Text detailText; // 옵션 또는 잔을 기다린다는 안내
        [SerializeField] Image icon;
        [SerializeField] Image fill;

        string staffName;

        public void ShowIdle(string displayName)
        {
            staffName = displayName;
            panel.SetActive(true);
            staffText.text = staffName;
            drinkText.text = "주문 기다리는 중";
            detailText.text = "";
            icon.enabled = false;
            GaugeBar.Show(fill, -1f);
        }

        public void ShowMaking(OrderLine line, int cup, int total)
        {
            staffText.text = $"{staffName} ({cup}/{total})";
            drinkText.text = OrderText.ItemLabel(line.Menu, line.Temperature);
            detailText.text = DrinkOptions.Describe(line.Options);
            icon.sprite = ItemIcons.ForMenu(line.Menu, line.Temperature);
            icon.enabled = icon.sprite != null;
            SetProgress(0f);
        }

        public void SetProgress(float progress) => GaugeBar.Show(fill, Mathf.Clamp01(progress));

        public void ShowWaitingCup() => detailText.text = "깨끗한 잔이 필요해요";
    }
}
