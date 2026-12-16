using System;
using System.Linq;
using CafeTime.Core;
using UnityEngine;

namespace CafeTime.Cafe
{
    // DAY별 주방 배치 (ADR-0079): 구간 씬마다 그 구간 DAY의 기기 위치·장애물·정찰 드론을 영업 시작 전에 적용한다.
    // 장애물은 알바생 통로와 설거지실·음료 제조실 앞 세로 길을 피해 놓는다 (배치 데이터는 CafeSceneBuilder)
    public class KitchenLayout : MonoBehaviour
    {
        [Serializable]
        public class Obstacle
        {
            public Sprite sprite;
            public Vector2 position; // 아래쪽 가운데
            public Vector2 size;     // 발밑 충돌 영역
        }

        [Serializable]
        public class DayPlan
        {
            public int day;
            [Tooltip("stations 와 같은 순서의 기기 위치 (아래쪽 가운데)")]
            public Vector2[] stations;
            public Obstacle[] obstacles;
            public bool drone;
        }

        [Tooltip("옮길 주방 기기: 설거지실, 쉐이크 제조실, 제빙기, 커피잔 선반, 음료 제조실, 정수기, 에스프레소 머신 순")]
        [SerializeField] Transform[] stations;
        [SerializeField] DayPlan[] days;
        [SerializeField] StaffManager staff;
        [SerializeField] KitchenDrone drone;
        [Tooltip("알바생이 설거지·음료를 만들 때 서는 자리: 기기 기준점에서 이만큼 아래")]
        [SerializeField] float staffSpotOffset = 1f;

        const int Dish = 0, Drink = 4;

        void Awake()
        {
            int day = SaveSystem.Current != null ? SaveSystem.Current.day : 1;
            // 그 DAY 계획이 없으면 그 앞의 가장 가까운 DAY (구간 첫날 이전이면 첫 계획)
            var plan = days.Where(d => d.day <= day).OrderByDescending(d => d.day).FirstOrDefault() ?? days.FirstOrDefault();
            if (plan == null) return;
            for (int i = 0; i < stations.Length && i < plan.stations.Length; i++)
                stations[i].position = plan.stations[i];
            foreach (var obstacle in plan.obstacles) Spawn(obstacle);
            if (drone != null) drone.gameObject.SetActive(plan.drone);
            if (staff != null)
                staff.SetKitchenSpots((Vector2)stations[Dish].position + Vector2.down * staffSpotOffset,
                                      (Vector2)stations[Drink].position + Vector2.down * staffSpotOffset);
        }

        void Spawn(Obstacle obstacle)
        {
            var go = new GameObject($"장애물 {obstacle.sprite?.name}");
            go.transform.SetParent(transform, false);
            go.transform.position = obstacle.position;
            var sr = go.AddComponent<SpriteRenderer>();
            sr.sprite = obstacle.sprite;
            sr.spriteSortPoint = SpriteSortPoint.Pivot; // 발밑 기준 앞뒤 정렬 (기기·캐릭터와 같음)
            var box = go.AddComponent<BoxCollider2D>();
            box.size = obstacle.size;
            box.offset = new Vector2(0, obstacle.size.y / 2);
        }
    }
}
