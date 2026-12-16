using CafeTime.Core;
using CafeTime.UI;
using TMPro;
using UnityEngine;
using UnityEngine.UI;

namespace CafeTime.Cafe
{
    // 보스에게 졌을 때 (ADR-0081): 시간을 멈추고 '다시 도전' 또는 '메인 메뉴로'를 고른다. ESC 로 닫을 수 없다
    public class BossDefeatPopup : Popup
    {
        [SerializeField] TMP_Text titleText;
        [SerializeField] TMP_Text messageText;
        [SerializeField] TMP_Text retryText;
        [SerializeField] Button retryButton;
        [SerializeField] Button mainMenuButton;

        protected override void Awake()
        {
            base.Awake();
            retryButton.onClick.AddListener(Retry);
            mainMenuButton.onClick.AddListener(() => SceneLoader.Load(SceneNames.Title));
        }

        public void Open(string bossName, int hpLeft, int day)
        {
            titleText.text = $"{bossName}에게 졌습니다";
            messageText.text = $"남은 HP {hpLeft}\n오늘 영업은 저장되지 않고, 오픈 준비부터 다시 시작합니다.";
            retryText.text = $"DAY {day} 다시 도전";
            Open();
        }

        public override void Close() { }

        protected override void OnEnable()
        {
            base.OnEnable();
            GameClock.Paused = true;
            Time.timeScale = 0f;
        }

        protected override void OnDisable()
        {
            base.OnDisable();
            GameClock.Paused = false;
            Time.timeScale = 1f;
        }

        // 마지막 저장(어제 정산 직후)을 다시 불러와 그 DAY 를 처음부터
        static void Retry()
        {
            if (SaveSystem.ContinueGame()) SceneLoader.Load(SceneNames.OpenPrep);
            else SceneLoader.Load(SceneNames.Title);
        }
    }
}
