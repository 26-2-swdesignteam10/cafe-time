using System;
using CafeTime.Core;
using UnityEngine;

namespace CafeTime.Cafe
{
    // 정수기 (SFR-041~043): 뜨거운 물 / 차가운 물 구역이 각각 독립적으로 물을 받는다. 화면을 닫아도 계속된다
    public class WaterDispenser : MonoBehaviour, IWorkStatus
    {
        public const int Hot = 0;
        public const int Cold = 1;

        public static WaterDispenser Instance { get; private set; }

        public Cup[] Cups { get; } = new Cup[2];

        readonly float[] left = new float[2];
        bool done;
        GameBalance balance;

        public event Action Changed;

        public bool Filling(int zone) => left[zone] > 0;

        void Awake()
        {
            Instance = this;
            balance = GameBalance.Instance;
        }

        void OnDestroy()
        {
            if (Instance == this) Instance = null;
        }

        // 구역에는 커피잔만 놓을 수 있다 (SFR-042)
        public bool Place(int zone, int hand)
        {
            if (Cups[zone] != null || !(HandInventory.Instance[hand] is Cup)) return false;
            Cups[zone] = (Cup)HandInventory.Instance.Take(hand);
            if (balance.WaterAutoFill && Cups[zone].IsEmpty) Fill(zone); // 정수기 3단계: 빈 컵을 놓으면 바로 받기 (ADR-0073)
            Changed?.Invoke();
            return true;
        }

        public void Take(int zone)
        {
            if (Cups[zone] == null || Filling(zone)) return; // 물을 받는 중에는 회수 불가
            if (!HandInventory.Instance.TryAdd(Cups[zone])) { Toast.Show(ToastMessage.HandsFull); return; }
            Cups[zone] = null;
            Changed?.Invoke();
        }

        public void Fill(int zone)
        {
            if (Filling(zone)) return;
            if (Cups[zone] == null) { Toast.Show(ToastMessage.PlaceCup); return; }
            left[zone] = balance.WaterSeconds;
            // 정수기 3단계: 다른 구역에 빈 컵이 있으면 함께 받는다 (ADR-0057)
            int other = 1 - zone;
            if (balance.WaterBothZones && Cups[other] != null && Cups[other].IsEmpty && !Filling(other)) left[other] = balance.WaterSeconds;
            Changed?.Invoke();
        }

        void Update()
        {
            for (int zone = 0; zone < 2; zone++)
            {
                if (!Filling(zone)) continue;
                // 받는 동안 조금씩 부어 컵 속 물이 실시간으로 차오르게 한다 (2026-11-17 사용자 요청). 마지막 프레임에 남은 양을 채워 합계는 정확히 WaterAmount
                float before = left[zone];
                left[zone] = Mathf.Max(0, left[zone] - GameClock.Delta);
                float amount = balance.WaterAmount * (before - left[zone]) / balance.WaterSeconds;
                Cups[zone]?.Add(zone == Hot ? RecipeKeys.HotWater : RecipeKeys.ColdWater, amount);
                if (left[zone] <= 0) done = true;
                Changed?.Invoke();
            }

            // SFR-041~043: 어느 한쪽이라도 물을 받는 동안 물소리 재생
            if (AudioManager.Instance != null)
                AudioManager.Instance.SetWaterPouring(
                    Filling(Hot) || Filling(Cold)
                );
        }

        void OnDisable()
        {
            if (AudioManager.Instance != null)
                AudioManager.Instance.SetWaterPouring(false);
        }

        public float ZoneProgress(int zone) => Filling(zone) ? 1f - left[zone] / balance.WaterSeconds : -1f;

        public float Progress => Mathf.Max(ZoneProgress(Hot), ZoneProgress(Cold));
        public WorkKind Done => done ? WorkKind.Water : WorkKind.None;
        public void ClearDone() => done = false;
    }
}
