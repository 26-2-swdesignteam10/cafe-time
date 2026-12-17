using CafeTime.UI;
using TMPro;
using UnityEngine;
using UnityEngine.UI;

namespace CafeTime.Cafe
{
    // 보스전 동안 화면 오른쪽 아래에 보이는 이름·HP·남은 주문과 시간·기기 고장 안내 (ADR-0081). BossManager 가 값을 넣는다
    public class BossHud : MonoBehaviour
    {
        [SerializeField] GameObject panel;
        [SerializeField] TMP_Text nameText;
        [SerializeField] TMP_Text hpText;
        [SerializeField] Image hpFill;
        [SerializeField] Image hpLag; // 깎인 만큼 잠깐 남았다가 따라 줄어드는 밝은 부분
        [SerializeField] TMP_Text statusText;
        [SerializeField] TMP_Text warningText; // 고장 안내 또는 잠깐 뜨는 데미지
        [SerializeField] float noticeSeconds = 3f;
        [SerializeField] float shakeSeconds = 0.4f;

        float maxHp, hp, shownHp, lagHp; // 막대는 실제 HP 를 따라 움직인다
        float shakeLeft;
        Vector2 home;
        float noticeUntil;
        string warning;

        RectTransform PanelRect => (RectTransform)panel.transform;

        void Awake()
        {
            home = PanelRect.anchoredPosition;
            panel.SetActive(false);
        }

        // HP 막대는 0 에서 가득 차오르며 나타난다
        public void Show(string bossName, float fullHp)
        {
            panel.SetActive(true);
            nameText.text = bossName;
            maxHp = hp = fullHp;
            shownHp = lagHp = 0f;
            hpText.text = $"HP {hp:0} / {maxHp:0}";
            DrawBars();
            SetWarning(null);
        }

        public void Hide() => panel.SetActive(false);

        public void SetHp(float value)
        {
            if (value < hp) shakeLeft = shakeSeconds;
            hp = value;
            hpText.text = $"HP {hp:0} / {maxHp:0}";
        }

        // 보스 대사로 게임이 멈춘 동안에도 움직이게 실제 시간을 쓴다
        void Animate(float dt)
        {
            shownHp = Mathf.MoveTowards(shownHp, hp, maxHp * 2f * dt);
            lagHp = Mathf.Max(shownHp, Mathf.MoveTowards(lagHp, hp, maxHp * 0.35f * dt));
            DrawBars();
            shakeLeft = Mathf.Max(0f, shakeLeft - dt);
            PanelRect.anchoredPosition = home + Random.insideUnitCircle * (14f * shakeLeft / shakeSeconds);
        }

        void DrawBars()
        {
            GaugeBar.Show(hpFill, shownHp / maxHp);
            GaugeBar.Show(hpLag, lagHp / maxHp);
        }

        // seconds 가 음수면 아직 자리로 가는 중이라 시간을 보이지 않는다
        public void SetStatus(int ordersLeft, int seconds) =>
            statusText.text = seconds >= 0 ? $"남은 주문 {ordersLeft}번 / {seconds}초" : $"남은 주문 {ordersLeft}번";

        // 계속 보이는 안내. null 이면 지움
        public void SetWarning(string text)
        {
            warning = text;
            noticeUntil = 0f;
            warningText.text = text ?? "";
        }

        // 잠깐 보였다가 원래 안내로 돌아간다
        public void Notice(string text)
        {
            warningText.text = text;
            noticeUntil = Time.time + noticeSeconds;
        }

        void Update()
        {
            if (panel.activeSelf) Animate(Time.unscaledDeltaTime);
            if (noticeUntil <= 0f || Time.time < noticeUntil) return;
            noticeUntil = 0f;
            warningText.text = warning ?? "";
        }
    }
}
