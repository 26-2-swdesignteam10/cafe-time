using CafeTime.Core;
using TMPro;
using UnityEngine;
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
            ShowTab(Tab.Sound);
            base.Open();
        }

        void Confirm()
        {
            GameSettings.SetVolumes(masterSlider.value, bgmSlider.value, sfxSlider.value);
            if (graphicsTabButton != null && resolutions.Count > 0)
                GameSettings.SetGraphics(screenMode, resolutions[resolution], vSync);
            Close();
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
