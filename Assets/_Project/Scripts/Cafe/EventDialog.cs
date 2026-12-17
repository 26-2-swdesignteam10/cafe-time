using System;
using System.Collections;
using System.Collections.Generic;
using CafeTime.Core;
using CafeTime.UI;
using TMPro;
using UnityEngine;
using UnityEngine.InputSystem;
using UnityEngine.UI;

namespace CafeTime.Cafe
{
    // 영업 중 NPC 이벤트 대화창 (SFR-008, 009, ADR-0042): 화자 이름·초상화·대사를 차례로 보여 주고,
    // 마지막 대사에서 수락/거절 선택지를 띄운 뒤 고른 결과에 맞는 답 대사를 보여 주고 닫힌다.
    // 선택지 없이 대사만 보여 주고 닫을 수도 있다 (인플루언서 촬영 소감, ADR-0048).
    // 진상 손님 대응처럼 선택지가 셋인 대화는 ShowThreeChoices 를 쓴다 (ADR-0058).
    // 열려 있는 동안 게임 시간과 손님이 멈추고(일시정지 메뉴와 같은 방식), 플레이어 이동·상호작용은 Popup.AnyOpen 으로 막힌다.
    // 선택 전에는 ESC 로 닫을 수 없다
    public class EventDialog : Popup
    {
        [SerializeField] TMP_Text speakerText;
        [SerializeField] TMP_Text dialogueText;
        [SerializeField] Image portrait;
        [SerializeField] GameObject choicePanel;
        [SerializeField] Button acceptButton;
        [SerializeField] Button declineButton;
        [Header("선택지 셋 (진상 손님 대응: 다시 만들기 / 사과하기 / 거절하기, ADR-0058)")]
        [SerializeField] GameObject threeChoicePanel;
        [SerializeField] Button[] threeChoiceButtons;
        [SerializeField, Min(0.001f)] float typingSpeed = 0.03f;
        [Header("이벤트별 제목 리본·초상화 배경 (DailyEvent 순서, docs/ART_STYLE.md)")]
        [SerializeField] RectTransform window;
        [SerializeField] TMP_Text titleText;
        [SerializeField] Image ribbon;
        [SerializeField] Image card;
        [SerializeField] Sprite[] ribbons;
        [SerializeField] Sprite[] cards;
        [SerializeField] RectTransform nextArrow; // 다음 대사로 넘길 수 있을 때 표시

        static readonly string[] Titles = { "", "인플루언서 방문!", "까다로운 손님", "단체 주문!", "점심시간 러시!", "단골손님의 도전" }; // DailyEvent 순서
        const float PopSeconds = 0.18f;

        // 포스기 Enter 결제 등 아래 화면의 키 입력을 막을 때 쓴다
        public static bool IsShowing => open || BossCutscene.IsShowing; // 보스 연출도 같은 방식으로 게임을 멈춘다 (ADR-0081)
        static bool open;

        // 씬을 다시 빌드하기 전(선택지 셋 패널이 없음)에는 false
        public bool HasThreeChoices => threeChoicePanel != null && threeChoiceButtons != null && threeChoiceButtons.Length == 3;

        IReadOnlyList<string> lines;
        Func<int, string> onChoice; // 고른 버튼 번호(두 선택지: 수락 0, 거절 1) → 답 대사
        GameObject activePanel;
        int index;
        bool typing;
        bool waitingChoice;
        bool replied;
        bool closable;
        int ignoreFrame = -1;
        Coroutine typingRoutine;
        float openedAt;
        float arrowY;

        protected override void Awake()
        {
            base.Awake();
            arrowY = nextArrow.anchoredPosition.y;
            acceptButton.onClick.AddListener(() => Choose(0));
            declineButton.onClick.AddListener(() => Choose(1));
            if (!HasThreeChoices) return;
            for (int i = 0; i < threeChoiceButtons.Length; i++)
            {
                int choice = i;
                threeChoiceButtons[i].onClick.AddListener(() => Choose(choice));
            }
        }

        // lines 의 마지막 대사가 끝나면 수락/거절 선택지를 띄운다. onChoice 는 고른 결과(수락 = true)를 처리하고 답 대사를 돌려준다.
        // choice 가 null 이면 선택지 없이 마지막 대사 다음 입력에 닫힌다
        public void Show(DailyEvent kind, string speaker, Sprite face, IReadOnlyList<string> dialogue, Func<bool, string> choice) =>
            Begin(kind, speaker, face, dialogue, choice == null ? null : (Func<int, string>)(i => choice(i == 0)), choicePanel);

        // 선택지 셋. onChoice 는 고른 버튼 번호(0, 1, 2)를 받는다.
        // 선택지 셋 패널이 없으면(씬을 다시 빌드하기 전) 수락/거절 두 버튼을 0, 2 로 대신 쓴다
        public void ShowThreeChoices(DailyEvent kind, string speaker, Sprite face, IReadOnlyList<string> dialogue, Func<int, string> choice)
        {
            if (HasThreeChoices)
            {
                Begin(kind, speaker, face, dialogue, choice, threeChoicePanel);
                return;
            }
            Debug.LogWarning("EventDialog 에 선택지 셋 패널이 없어 수락/거절 버튼으로 대신합니다. CafeTime > Build Cafe Scene 을 다시 실행하세요.");
            Begin(kind, speaker, face, dialogue, i => choice(i == 0 ? 0 : 2), choicePanel);
        }

        void Begin(DailyEvent kind, string speaker, Sprite face, IReadOnlyList<string> dialogue, Func<int, string> choice, GameObject panel)
        {
            lines = dialogue;
            onChoice = choice;
            activePanel = panel;
            index = 0;
            replied = waitingChoice = closable = false;
            titleText.text = Titles[(int)kind];
            ribbon.sprite = ribbons[(int)kind];
            card.sprite = cards[(int)kind];
            speakerText.text = speaker;
            portrait.sprite = face;
            portrait.enabled = face != null;
            choicePanel.SetActive(false);
            if (threeChoicePanel != null) threeChoicePanel.SetActive(false);
            ignoreFrame = Time.frameCount;
            Open();
            Display(lines[0]);
        }

        protected override void OnEnable()
        {
            base.OnEnable();
            open = true;
            GameClock.Paused = true;
            Time.timeScale = 0f;
            openedAt = Time.unscaledTime;
            Animate();
        }

        protected override void OnDisable()
        {
            base.OnDisable();
            open = false;
            GameClock.Paused = false;
            Time.timeScale = 1f;
        }

        // ESC(Popup.CloseTop)로는 선택 전에 닫히지 않는다
        public override void Close()
        {
            if (closable) base.Close();
        }

        // SFR-008: 클릭 또는 아무 키로 대사 진행
        void Update()
        {
            Animate();
            if (waitingChoice || Time.frameCount == ignoreFrame) return;
            bool pressed = (Keyboard.current != null && Keyboard.current.anyKey.wasPressedThisFrame && !Keyboard.current.escapeKey.wasPressedThisFrame)
                || (Mouse.current != null && Mouse.current.leftButton.wasPressedThisFrame);
            if (pressed) Advance();
        }

        // 창이 톡 튀어나오고, 다음 화살표가 위아래로 움직인다. 시간이 멈춰 있으므로 실제 시간으로 진행
        void Animate()
        {
            float t = Mathf.Clamp01((Time.unscaledTime - openedAt) / PopSeconds);
            window.localScale = Vector3.one * (Mathf.Lerp(0.85f, 1f, t) + 0.05f * Mathf.Sin(t * Mathf.PI));
            nextArrow.anchoredPosition = new Vector2(nextArrow.anchoredPosition.x, arrowY + 4f * Mathf.Sin(Time.unscaledTime * 6f));
        }

        void Advance()
        {
            if (typing)
            {
                FinishTyping();
                return;
            }
            if (replied)
            {
                closable = true;
                Close();
                return;
            }
            if (index < lines.Count - 1) Display(lines[++index]);
        }

        void Display(string text)
        {
            if (typingRoutine != null) StopCoroutine(typingRoutine);
            nextArrow.gameObject.SetActive(false);
            dialogueText.text = text;
            dialogueText.maxVisibleCharacters = 0;
            dialogueText.ForceMeshUpdate();
            typingRoutine = StartCoroutine(Type(dialogueText.textInfo.characterCount));
        }

        // SFR-008: 타이핑 효과. 시간이 멈춰 있으므로 실제 시간으로 진행
        IEnumerator Type(int count)
        {
            typing = true;
            for (int i = 1; i <= count; i++)
            {
                dialogueText.maxVisibleCharacters = i;
                yield return new WaitForSecondsRealtime(typingSpeed);
            }
            typingRoutine = null;
            OnLineShown();
        }

        void FinishTyping()
        {
            if (typingRoutine != null) StopCoroutine(typingRoutine);
            typingRoutine = null;
            dialogueText.maxVisibleCharacters = int.MaxValue;
            OnLineShown();
        }

        void OnLineShown()
        {
            typing = false;
            if (!replied && index == lines.Count - 1)
            {
                if (onChoice == null)
                {
                    replied = true; // 고를 것 없음: 다음 입력에 닫힘
                    nextArrow.gameObject.SetActive(true);
                    return;
                }
                waitingChoice = true;
                activePanel.SetActive(true);
                return;
            }
            nextArrow.gameObject.SetActive(true);
        }

        void Choose(int choice)
        {
            if (!waitingChoice) return;
            waitingChoice = false;
            activePanel.SetActive(false);
            ignoreFrame = Time.frameCount; // 버튼 클릭이 같은 프레임에 대사 진행으로 처리되지 않게
            replied = true;
            Display(onChoice?.Invoke(choice) ?? "");
        }
    }
}
