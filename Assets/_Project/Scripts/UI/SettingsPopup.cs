using CafeTime.Core;
using TMPro;
using UnityEngine;
using UnityEngine.InputSystem;
using UnityEngine.UI;

namespace CafeTime.UI
{
    // 설정 창 (SFR-004). 메인 메뉴와 일시정지 메뉴(SFR-023)에서 같은 프리팹을 사용
    // 확인: 변경 내용 저장 / 취소·X·ESC: 변경 내용 취소
    public class SettingsPopup : Popup
    {
        [SerializeField] Button soundTabButton;
        [SerializeField] Button keyTabButton;
        [SerializeField] Sprite soundNormalSprite;
        [SerializeField] Sprite soundSelectedSprite;
        [SerializeField] Sprite keyNormalSprite;
        [SerializeField] Sprite keySelectedSprite;
        [SerializeField] GameObject soundTab;
        [SerializeField] GameObject keyTab;
        [SerializeField] Slider masterSlider;
        [SerializeField] Slider bgmSlider;
        [SerializeField] Slider sfxSlider;
        [Header("그래픽 탭 (2026-12-10)")]
        [SerializeField] Button graphicsTabButton;
        [SerializeField] Sprite graphicsNormalSprite;
        [SerializeField] Sprite graphicsSelectedSprite;
        [SerializeField] GameObject graphicsTab;
        [SerializeField] TMP_Text screenModeText;
        [SerializeField] TMP_Text resolutionText;
        [SerializeField] TMP_Text vSyncText;
        [SerializeField] Button screenModePrev;
        [SerializeField] Button screenModeNext;
        [SerializeField] Button resolutionPrev;
        [SerializeField] Button resolutionNext;
        [SerializeField] Button vSyncPrev;
        [SerializeField] Button vSyncNext;
        [Header("단축키 탭 (ADR-0085): GameAction 순서")]
        [SerializeField] Button[] keyButtons;
        [SerializeField] TMP_Text[] keyTexts;
        [SerializeField] TMP_Text keyHint;
        [SerializeField] Button resetKeysButton;
        [SerializeField] Sprite keyCap;
        [SerializeField] Sprite keyCapListening;
        [SerializeField] Button confirmButton;
        [SerializeField] Button cancelButton;

        protected override void Awake()
        {
            base.Awake();
            soundTabButton.onClick.AddListener(() => ShowTab(Tab.Sound));
            keyTabButton.onClick.AddListener(() => ShowTab(Tab.Key));
            if (graphicsTabButton != null)
            {
                graphicsTabButton.onClick.AddListener(() => ShowTab(Tab.Graphics));
                screenModePrev.onClick.AddListener(() => { screenMode = (screenMode + GameSettings.ScreenModes.Length - 1) % GameSettings.ScreenModes.Length; RefreshGraphics(); });
                screenModeNext.onClick.AddListener(() => { screenMode = (screenMode + 1) % GameSettings.ScreenModes.Length; RefreshGraphics(); });
                resolutionPrev.onClick.AddListener(() => { resolution = Mathf.Max(0, resolution - 1); RefreshGraphics(); });
                resolutionNext.onClick.AddListener(() => { resolution = Mathf.Min(resolutions.Count - 1, resolution + 1); RefreshGraphics(); });
                vSyncPrev.onClick.AddListener(() => { vSync = !vSync; RefreshGraphics(); });
                vSyncNext.onClick.AddListener(() => { vSync = !vSync; RefreshGraphics(); });
            }
            for (int i = 0; i < keyButtons.Length; i++)
            {
                int index = i;
                keyButtons[i].onClick.AddListener(() => Listen(index));
            }
            resetKeysButton.onClick.AddListener(() =>
            {
                keys = (Key[])KeyBindings.Defaults.Clone();
                StopListening("기본 키로 되돌렸어요. 확인을 누르면 저장돼요.");
            });
            confirmButton.onClick.AddListener(Confirm);
            cancelButton.onClick.AddListener(Close);
        }

        public override void Open()
        {
            masterSlider.value = GameSettings.MasterVolume;
            bgmSlider.value = GameSettings.BgmVolume;
            sfxSlider.value = GameSettings.SfxVolume;
            screenMode = GameSettings.ScreenModeIndex;
            vSync = GameSettings.VSync;
            resolutions = GameSettings.Resolutions();
            resolution = resolutions.IndexOf(GameSettings.CurrentResolution);
            if (resolution < 0) resolution = resolutions.Count - 1;
            RefreshGraphics();
            keys = KeyBindings.Current;
            ShowTab(Tab.Sound);
            base.Open();
        }

        void Confirm()
        {
            GameSettings.SetVolumes(masterSlider.value, bgmSlider.value, sfxSlider.value);
            if (graphicsTabButton != null && resolutions.Count > 0)
                GameSettings.SetGraphics(screenMode, resolutions[resolution], vSync);
            KeyBindings.Save(keys);
            Close();
        }

        // ───────── 단축키 ─────────

        const string KeyGuide = "바꿀 키를 누른 뒤 새 키를 입력하세요.";

        Key[] keys; // 고르는 중인 키. 확인을 누를 때 저장한다
        int listening = -1; // 새 키를 기다리는 줄. 없으면 -1
        int cancelFrame = -1;

        void Listen(int index)
        {
            StopListening("새 키를 누르세요. (ESC: 취소)");
            listening = index;
            keyTexts[index].text = "입력...";
            keyButtons[index].image.sprite = keyCapListening;
        }

        void StopListening(string hint)
        {
            listening = -1;
            keyHint.text = hint;
            for (int i = 0; i < keyButtons.Length; i++)
            {
                keyTexts[i].text = KeyBindings.Label(keys[i]);
                keyButtons[i].image.sprite = keyCap;
            }
        }

        void Update()
        {
            if (listening < 0) return;
            if (Mouse.current != null && Mouse.current.leftButton.wasPressedThisFrame)
            {
                StopListening(KeyGuide);
                return;
            }
            if (Keyboard.current == null) return;
            foreach (var control in Keyboard.current.allKeys)
            {
                if (control == null || !control.wasPressedThisFrame) continue;
                Assign(control.keyCode);
                return;
            }
        }

        void Assign(Key key)
        {
            if (key == Key.Escape)
            {
                cancelFrame = Time.frameCount;
                StopListening(KeyGuide);
                return;
            }
            if (!KeyBindings.CanUse(key))
            {
                keyHint.text = "이 키는 쓸 수 없어요. 다른 키를 눌러 주세요.";
                return;
            }
            int other = System.Array.IndexOf(keys, key);
            bool swapped = other >= 0 && other != listening;
            if (swapped) keys[other] = keys[listening]; // 이미 쓰는 키면 서로 맞바꿔 겹치지 않게 한다
            keys[listening] = key;
            StopListening(swapped ? "이미 쓰던 키라 서로 맞바꿨어요." : "바꿨어요. 확인을 누르면 저장돼요.");
        }

        // 새 키를 기다리는 중의 ESC 는 창을 닫지 않고 입력만 취소한다 (ESC 로 창을 닫는 곳이 먼저 불려도 같다)
        public override void Close()
        {
            if (listening >= 0 || cancelFrame == Time.frameCount)
            {
                cancelFrame = Time.frameCount;
                StopListening(KeyGuide);
                return;
            }
            base.Close();
        }

        enum Tab { Sound, Key, Graphics }

        // 그래픽 탭에서 고르는 중인 값. 확인을 누를 때 적용한다
        int screenMode;
        int resolution;
        bool vSync;
        System.Collections.Generic.List<Vector2Int> resolutions = new System.Collections.Generic.List<Vector2Int>();

        void RefreshGraphics()
        {
            if (graphicsTabButton == null) return;
            screenModeText.text = GameSettings.ScreenModeNames[screenMode];
            resolutionText.text = resolutions.Count > 0 ? $"{resolutions[resolution].x} x {resolutions[resolution].y}" : "-";
            vSyncText.text = vSync ? "켜기" : "끄기";
            resolutionPrev.interactable = resolution > 0;
            resolutionNext.interactable = resolution < resolutions.Count - 1;
        }

        void ShowTab(Tab tab)
        {
            StopListening(KeyGuide);
            soundTab.SetActive(tab == Tab.Sound);
            keyTab.SetActive(tab == Tab.Key);
            soundTabButton.image.sprite = tab == Tab.Sound ? soundSelectedSprite : soundNormalSprite;
            keyTabButton.image.sprite = tab == Tab.Key ? keySelectedSprite : keyNormalSprite;
            if (graphicsTabButton == null) return;
            graphicsTab.SetActive(tab == Tab.Graphics);
            graphicsTabButton.image.sprite = tab == Tab.Graphics ? graphicsSelectedSprite : graphicsNormalSprite;
        }
    }
}
