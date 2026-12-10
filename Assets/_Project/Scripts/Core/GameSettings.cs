using System.Collections.Generic;
using System.Linq;
using UnityEngine;
using UnityEngine.SceneManagement;
using UnityEngine.UI;

namespace CafeTime.Core
{
    // 사운드·그래픽 설정 값 저장/불러오기 (SFR-004)
    public static class GameSettings
    {
        const string MasterKey = "Volume.Master";
        const string BgmKey = "Volume.Bgm";
        const string SfxKey = "Volume.Sfx";
        const string ScreenModeKey = "Graphics.ScreenMode";
        const string WidthKey = "Graphics.Width";
        const string HeightKey = "Graphics.Height";
        const string VSyncKey = "Graphics.VSync";

        public static float MasterVolume { get; private set; } = PlayerPrefs.GetFloat(MasterKey, 1f);
        public static float BgmVolume { get; private set; } = PlayerPrefs.GetFloat(BgmKey, 1f);
        public static float SfxVolume { get; private set; } = PlayerPrefs.GetFloat(SfxKey, 1f);

        // 그래픽 설정 (2026-12-10). 해상도 0 = 아직 고르지 않음(기기 화면 그대로)
        public static readonly FullScreenMode[] ScreenModes = { FullScreenMode.FullScreenWindow, FullScreenMode.ExclusiveFullScreen, FullScreenMode.Windowed };
        public static readonly string[] ScreenModeNames = { "전체 창", "전체화면", "창 모드" };
        public static int ScreenModeIndex { get; private set; } = Mathf.Clamp(PlayerPrefs.GetInt(ScreenModeKey, 0), 0, 2);
        public static int Width { get; private set; } = PlayerPrefs.GetInt(WidthKey, 0);
        public static int Height { get; private set; } = PlayerPrefs.GetInt(HeightKey, 0);
        public static bool VSync { get; private set; } = PlayerPrefs.GetInt(VSyncKey, 1) == 1;

        // 게임 시작 때 한 번: 포커스를 잃어도 게임이 멈추지 않게 하고, 그래픽 설정을 적용하고, 모든 씬의 UI를 화면 비율에 맞춘다
        [RuntimeInitializeOnLoadMethod(RuntimeInitializeLoadType.BeforeSceneLoad)]
        static void Init()
        {
            Application.runInBackground = true; // 다른 창을 눌러도 시간이 흐른다 (2026-12-10 사용자 요청)
            ApplyGraphics();
            SceneManager.sceneLoaded += (scene, mode) => FitCanvases();
        }

        // 16:9 가 아닌 화면(16:10 등)에서도 1920x1080 기준 UI 전체가 화면 안에 들어오게 한다 (2026-12-10)
        public static void FitCanvases()
        {
            foreach (var scaler in Object.FindObjectsByType<CanvasScaler>(FindObjectsInactive.Include, FindObjectsSortMode.None))
            {
                if (scaler.uiScaleMode != CanvasScaler.ScaleMode.ScaleWithScreenSize) continue;
                scaler.screenMatchMode = CanvasScaler.ScreenMatchMode.Expand;
            }
        }

        // 기기가 지원하는 해상도 (가로·세로 중복 제거, 작은 것부터)
        public static List<Vector2Int> Resolutions()
        {
            var list = Screen.resolutions.Select(r => new Vector2Int(r.width, r.height)).Distinct().OrderBy(r => r.x * r.y).ToList();
            var native = new Vector2Int(Display.main.systemWidth, Display.main.systemHeight);
            if (!list.Contains(native)) list.Add(native);
            return list;
        }

        public static Vector2Int CurrentResolution => Width > 0 && Height > 0
            ? new Vector2Int(Width, Height)
            : new Vector2Int(Display.main.systemWidth, Display.main.systemHeight);

        public static void SetGraphics(int screenModeIndex, Vector2Int resolution, bool vSync)
        {
            ScreenModeIndex = Mathf.Clamp(screenModeIndex, 0, ScreenModes.Length - 1);
            Width = resolution.x;
            Height = resolution.y;
            VSync = vSync;
            PlayerPrefs.SetInt(ScreenModeKey, ScreenModeIndex);
            PlayerPrefs.SetInt(WidthKey, Width);
            PlayerPrefs.SetInt(HeightKey, Height);
            PlayerPrefs.SetInt(VSyncKey, vSync ? 1 : 0);
            PlayerPrefs.Save();
            ApplyGraphics();
        }

        static void ApplyGraphics()
        {
            QualitySettings.vSyncCount = VSync ? 1 : 0;
            if (Application.isEditor) return; // 에디터 Game 뷰 크기는 건드리지 않는다
            var size = CurrentResolution;
            Screen.SetResolution(size.x, size.y, ScreenModes[ScreenModeIndex]);
        }

        public static void SetVolumes(float master, float bgm, float sfx)
        {
            MasterVolume = master;
            BgmVolume = bgm;
            SfxVolume = sfx;
            PlayerPrefs.SetFloat(MasterKey, master);
            PlayerPrefs.SetFloat(BgmKey, bgm);
            PlayerPrefs.SetFloat(SfxKey, sfx);
            PlayerPrefs.Save();
            Apply();
        }

        // 배경음악/효과음 볼륨은 사운드 기능 구현 시 각 AudioSource에서 BgmVolume/SfxVolume을 사용
        public static void Apply()
        {
            AudioListener.volume = MasterVolume;
        }
    }
}
