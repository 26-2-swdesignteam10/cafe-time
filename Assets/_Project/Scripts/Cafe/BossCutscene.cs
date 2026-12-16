using System;
using System.Collections;
using CafeTime.Core;
using CafeTime.UI;
using TMPro;
using UnityEngine;
using UnityEngine.InputSystem;
using UnityEngine.UI;

namespace CafeTime.Cafe
{
    // 구간 보스 연출 (SFR-009, ADR-0081)
    //  - 등장: 경고 띠와 사이렌 → 보스 컷인과 이름 → 대사
    //  - 전투 중: 쟁반을 받을 때마다 데미지 숫자와 흔들림 → 대사
    // 떠 있는 동안 게임 시간이 멈추므로 모든 움직임은 실제 시간(unscaled)으로 돈다. 연출 중에 누르면 건너뛰고, ESC 로는 닫히지 않는다
    public class BossCutscene : Popup
    {
        [SerializeField] Image dim;
        [SerializeField] RectTransform stage; // 흔들리는 묶음
        [SerializeField] Image vignette;
        [SerializeField] Image band;
        [SerializeField] Image boss;
        [SerializeField] RectTransform title;
        [SerializeField] TMP_Text dayText;
        [SerializeField] TMP_Text nameText;
        [SerializeField] RectTransform barTop, barBottom; // 영화처럼 위아래를 가리는 검은 띠
        [SerializeField] GameObject warning;
        [SerializeField] TMP_Text warningText;
        [SerializeField] RectTransform[] stripes; // 경고 줄무늬 (서로 반대로 흐름)
        [SerializeField] RectTransform panel;
        [SerializeField] TMP_Text speakerText;
        [SerializeField] TMP_Text dialogueText;
        [SerializeField] TMP_Text damageText;
        [SerializeField] Image flash;
        [SerializeField] float warningSeconds = 1.4f;
        [SerializeField, Min(0.001f)] float typingSpeed = 0.03f;

        const float SlideDistance = 1200f;
        const float StripeTile = 240f; // HazardStripe.png 가로 크기

        public static bool IsShowing { get; private set; }

        string[] lines;
        int index, openedFrame;
        bool animating, skip, typing;
        float vignetteLevel; // 대사 중 은은하게 깜빡이는 세기
        Vector2 bossHome, titleHome, panelHome, damageHome;
        float barHeight;

        protected override void Awake()
        {
            base.Awake();
            bossHome = boss.rectTransform.anchoredPosition;
            titleHome = title.anchoredPosition;
            panelHome = panel.anchoredPosition;
            damageHome = damageText.rectTransform.anchoredPosition;
            barHeight = barTop.sizeDelta.y;
        }

        public void PlayIntro(int day, string bossName, BossLook bossLook, string[] dialogue)
        {
            Begin(bossName, bossLook.cutIn, dialogue);
            dayText.text = $"DAY {day} 보스";
            nameText.text = bossName;
            band.sprite = bossLook.band;
            StartCoroutine(Intro());
        }

        // damage 가 0 보다 크면 맞은 연출, 아니면 보스가 몰아붙이는 연출
        public void Say(string bossName, BossLook bossLook, int damage, params string[] dialogue)
        {
            Begin(bossName, damage > 0 ? bossLook.hit : bossLook.cutIn, dialogue);
            StartCoroutine(Talk(damage));
        }

        void Begin(string bossName, Sprite face, string[] dialogue)
        {
            lines = dialogue;
            index = 0;
            skip = typing = false;
            animating = true;
            openedFrame = Time.frameCount;
            Open(); // Awake 가 먼저 돌아 제자리 값을 기억한다
            speakerText.text = bossName;
            dialogueText.text = "";
            boss.sprite = face;
            boss.color = Color.white;
            vignetteLevel = 0f;
            stage.anchoredPosition = Vector2.zero;
            foreach (var go in new[] { band.gameObject, boss.gameObject, title.gameObject, warning, panel.gameObject, damageText.gameObject })
                go.SetActive(false);
            SetAlpha(dim, 0f);
            SetAlpha(vignette, 0f);
            SetAlpha(flash, 0f);
            SetBars(0f);
        }

        protected override void OnEnable()
        {
            base.OnEnable();
            IsShowing = true;
            GameClock.Paused = true;
            Time.timeScale = 0f;
        }

        protected override void OnDisable()
        {
            base.OnDisable();
            IsShowing = false;
            GameClock.Paused = false;
            Time.timeScale = 1f;
        }

        public override void Close() { } // ESC 로는 닫히지 않는다. 마지막 대사 뒤에 Outro 가 닫는다

        // ───────── 등장 ─────────

        IEnumerator Intro()
        {
            // 1. 경고: 화면이 어두워지고 붉게 깜빡이며 줄무늬가 흐른다
            if (AudioManager.Instance != null) AudioManager.Instance.PlayBossSiren();
            warning.SetActive(true);
            yield return Tween(warningSeconds, t =>
            {
                float pulse = Mathf.Abs(Mathf.Sin(t * Mathf.PI * 3f));
                SetAlpha(dim, 0.8f * Mathf.Clamp01(t * 5f));
                SetAlpha(vignette, 0.9f * pulse);
                SetAlpha(warningText, 0.35f + 0.65f * pulse);
                SetBars(Mathf.Clamp01(t * 5f));
                for (int i = 0; i < stripes.Length; i++)
                    stripes[i].anchoredPosition = new Vector2(Mathf.Repeat(t * warningSeconds * 300f, StripeTile) * (i % 2 == 0 ? 1f : -1f), stripes[i].anchoredPosition.y);
            });
            warning.SetActive(false);

            // 2. 컷인: 번쩍이며 띠가 벌어지고 보스가 오른쪽에서 미끄러져 들어온다
            band.gameObject.SetActive(true);
            boss.gameObject.SetActive(true);
            yield return Tween(0.4f, t =>
            {
                float e = EaseOut(t);
                SetAlpha(flash, 0.9f * (1f - t));
                band.rectTransform.localScale = new Vector3(1f, e, 1f);
                boss.rectTransform.anchoredPosition = bossHome + Vector2.right * (SlideDistance * (1f - e));
            });

            // 3. 이름이 크게 찍히며 화면이 흔들린다
            title.gameObject.SetActive(true);
            yield return Tween(0.16f, t => title.localScale = Vector3.one * Mathf.Lerp(2.4f, 1f, t * t));
            if (AudioManager.Instance != null) AudioManager.Instance.PlayBossImpact();
            yield return Shake(0.45f, 26f);
            yield return Tween(0.6f, _ => { });
            vignetteLevel = 0.45f;
            yield return ShowPanel();
        }

        // ───────── 전투 중 대사 ─────────

        IEnumerator Talk(int damage)
        {
            bool hurt = damage > 0;
            boss.gameObject.SetActive(true);
            yield return Tween(0.22f, t =>
            {
                SetAlpha(dim, 0.5f * t);
                boss.rectTransform.anchoredPosition = bossHome + Vector2.right * (SlideDistance * (1f - EaseOut(t)));
            });
            if (hurt)
            {
                if (AudioManager.Instance != null) AudioManager.Instance.PlayBossHit();
                damageText.gameObject.SetActive(true);
                damageText.text = $"-{damage}";
                yield return Tween(0.45f, t =>
                {
                    float left = 1f - t;
                    stage.anchoredPosition = UnityEngine.Random.insideUnitCircle * (22f * left);
                    boss.color = Color.Lerp(Color.white, new Color(1f, 0.35f, 0.3f), left);
                    SetAlpha(flash, 0.5f * Mathf.Clamp01(1f - t * 3f));
                    damageText.rectTransform.localScale = Vector3.one * Mathf.Lerp(1.8f, 1f, EaseOut(Mathf.Clamp01(t * 2f)));
                    damageText.rectTransform.anchoredPosition = damageHome + Vector2.up * (40f * t);
                });
                stage.anchoredPosition = Vector2.zero;
            }
            else
            {
                vignetteLevel = 0.6f;
                if (AudioManager.Instance != null) AudioManager.Instance.PlayBossImpact();
                yield return Shake(0.3f, 14f);
            }
            yield return ShowPanel();
        }

        // ───────── 대사창 ─────────

        IEnumerator ShowPanel()
        {
            panel.gameObject.SetActive(true);
            yield return Tween(0.18f, t => panel.anchoredPosition = panelHome + Vector2.down * (420f * (1f - EaseOut(t))));
            animating = skip = false;
            yield return Type();
        }

        IEnumerator Type()
        {
            typing = true;
            dialogueText.text = lines[index];
            dialogueText.maxVisibleCharacters = 0;
            dialogueText.ForceMeshUpdate();
            int count = dialogueText.textInfo.characterCount;
            for (int i = 1; i <= count && typing; i++)
            {
                dialogueText.maxVisibleCharacters = i;
                yield return new WaitForSecondsRealtime(typingSpeed);
            }
            dialogueText.maxVisibleCharacters = int.MaxValue;
            typing = false;
        }

        IEnumerator Outro()
        {
            animating = true;
            vignetteLevel = 0f;
            float dimFrom = dim.color.a, vignetteFrom = vignette.color.a, bars = barTop.sizeDelta.y / barHeight;
            yield return Tween(0.25f, t =>
            {
                boss.rectTransform.anchoredPosition = bossHome + Vector2.right * (SlideDistance * t * t);
                title.anchoredPosition = titleHome + Vector2.left * (SlideDistance * t * t);
                panel.anchoredPosition = panelHome + Vector2.down * (420f * t * t);
                band.rectTransform.localScale = new Vector3(1f, 1f - t, 1f);
                SetAlpha(dim, dimFrom * (1f - t));
                SetAlpha(vignette, vignetteFrom * (1f - t));
                SetBars(bars * (1f - t));
            });
            boss.rectTransform.anchoredPosition = bossHome;
            title.anchoredPosition = titleHome;
            panel.anchoredPosition = panelHome;
            base.Close();
        }

        void Update()
        {
            if (!animating)
            {
                // 대사 중: 보스가 숨 쉬듯 움직이고 화면 가장자리가 붉게 일렁인다
                float time = Time.unscaledTime;
                boss.rectTransform.anchoredPosition = bossHome + Vector2.down * (6f + 6f * Mathf.Sin(time * 2.2f));
                SetAlpha(vignette, vignetteLevel * (0.6f + 0.4f * Mathf.Sin(time * 3.5f)));
            }
            if (Time.frameCount == openedFrame || !Pressed()) return;
            if (animating) skip = true;
            else if (typing) typing = false;
            else if (index < lines.Length - 1)
            {
                index++;
                StopAllCoroutines(); // 앞 대사의 남은 대기를 끊고 다음 대사로
                StartCoroutine(Type());
            }
            else
            {
                StopAllCoroutines();
                StartCoroutine(Outro());
            }
        }

        static bool Pressed() =>
            (Keyboard.current != null && Keyboard.current.anyKey.wasPressedThisFrame && !Keyboard.current.escapeKey.wasPressedThisFrame)
            || (Mouse.current != null && Mouse.current.leftButton.wasPressedThisFrame);

        // ───────── 도우미 ─────────

        // 0 → 1 로 실제 시간에 따라 진행. 건너뛰면 바로 1
        IEnumerator Tween(float seconds, Action<float> step)
        {
            for (float time = 0f; time < seconds && !skip; time += Time.unscaledDeltaTime)
            {
                step(time / seconds);
                yield return null;
            }
            step(1f);
        }

        IEnumerator Shake(float seconds, float strength)
        {
            yield return Tween(seconds, t => stage.anchoredPosition = UnityEngine.Random.insideUnitCircle * (strength * (1f - t)));
        }

        static float EaseOut(float t) => 1f - Mathf.Pow(1f - t, 3f);

        static void SetAlpha(Graphic graphic, float alpha)
        {
            var color = graphic.color;
            color.a = alpha;
            graphic.color = color;
        }

        void SetBars(float shown) =>
            barTop.sizeDelta = barBottom.sizeDelta = new Vector2(barTop.sizeDelta.x, barHeight * shown);
    }
}
