using UnityEngine;
using CafeTime.Core;

namespace CafeTime.Cafe
{
    // 맵의 기기 위 작업 상태 표시 (SFR-022): 작업 중이면 진행 게이지, 끝나면 작업별 완료 말풍선(기기 화면을 열면 사라짐)
    public class WorkStatusIcon : MonoBehaviour
    {
        [Tooltip("IWorkStatus 를 구현한 기기 (EspressoMachine, WaterDispenser, Blender, DishStation)")]
        [SerializeField] MonoBehaviour source;
        [Tooltip("이 기기에서 끝날 수 있는 작업 종류. doneIcons 와 같은 순서")]
        [SerializeField] WorkKind[] kinds;
        [Tooltip("작업별 완료 말풍선. 여러 개가 끝나면 가운데 정렬로 나란히 놓는다")]
        [SerializeField] SpriteRenderer[] doneIcons;
        [SerializeField] Sprite gaugeFrame;
        [SerializeField] Sprite gaugeFill;

        [Header("말풍선 움직임")]
        [SerializeField] float popSeconds = 0.25f;   // 처음 뜰 때 톡 커졌다 돌아오는 시간
        [SerializeField] float popOvershoot = 1.25f; // 가장 커질 때 배율
        [SerializeField] float bobHeight = 0.05f;    // 위아래 흔들림 높이(유닛)
        [SerializeField] float bobSeconds = 1.2f;    // 위아래 한 번 오가는 시간
        [SerializeField] float spacing = 0.05f;      // 나란히 놓을 때 말풍선 사이 간격(유닛)

        IWorkStatus status;
        Interactable station; // 이 표시가 붙은 기기. 완성 말풍선이 떠 있는 동안 E 키 안내를 숨긴다
        WorldGauge gauge;
        WorkKind shown;
        float[] popTime;
        Vector3[] baseScale;
        float baseY;
        float bobTime;

        void Start()
        {
            status = source as IWorkStatus;
            station = GetComponentInParent<Interactable>();
            gauge = WorldGauge.Create(transform, gaugeFrame, gaugeFill, warnColors: false);
            popTime = new float[doneIcons.Length];
            baseScale = new Vector3[doneIcons.Length];
            for (int i = 0; i < doneIcons.Length; i++) baseScale[i] = doneIcons[i].transform.localScale;
            if (doneIcons.Length > 0) baseY = doneIcons[0].transform.localPosition.y;
        }

        void Update()
        {
            if (status == null) return;

            float progress = status.Progress;
            gauge.Show(progress >= 0);

            if (progress >= 0)
                gauge.Set(progress);

            var done = progress < 0 ? status.Done : WorkKind.None;
            if (station != null) station.HidePrompt = done != WorkKind.None; // 말풍선과 E 키 안내가 겹치지 않게

            // SFR-022: 새 완료 말풍선이 켜지는 순간 한 번만 재생
            if ((done & ~shown) != WorkKind.None && AudioManager.Instance != null)
                AudioManager.Instance.PlayWorkComplete();

            if (done != WorkKind.None) bobTime += Time.deltaTime;
            else bobTime = 0f;
            float bob = bobSeconds > 0 ? Mathf.Sin(bobTime / bobSeconds * Mathf.PI * 2f) * bobHeight : 0f;

            // 켜진 말풍선 폭 합계 → 가운데 정렬
            float total = 0f;
            int count = 0;
            for (int i = 0; i < doneIcons.Length; i++)
            {
                if ((done & kinds[i]) == WorkKind.None) continue;
                total += doneIcons[i].sprite.bounds.size.x * baseScale[i].x;
                count++;
            }
            float x = -(total + spacing * Mathf.Max(0, count - 1)) / 2f;

            for (int i = 0; i < doneIcons.Length; i++)
            {
                var icon = doneIcons[i];
                bool on = (done & kinds[i]) != WorkKind.None;
                if (on && (shown & kinds[i]) == WorkKind.None) popTime[i] = 0f;
                icon.gameObject.SetActive(on);
                if (!on) continue;

                float width = icon.sprite.bounds.size.x * baseScale[i].x;
                icon.transform.localPosition = new Vector3(x + width / 2f, baseY + bob, 0);
                x += width + spacing;

                popTime[i] += Time.deltaTime;
                icon.transform.localScale = baseScale[i] * PopScale(popTime[i]);
            }

            shown = done;
        }

        // 0 → popOvershoot → 1 로 톡 튀어나오는 배율
        float PopScale(float t)
        {
            if (popSeconds <= 0 || t >= popSeconds) return 1f;
            float half = popSeconds / 2f;
            return t < half
                ? Mathf.Lerp(0f, popOvershoot, t / half)
                : Mathf.Lerp(popOvershoot, 1f, (t - half) / half);
        }
    }
}
