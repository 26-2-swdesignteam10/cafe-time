using UnityEngine;

namespace CafeTime.Core
{
    // 까다로운 단골(중간보스) 이벤트 설정 (SFR-009, ADR-0080). 음료 2잔을 차례로 주문하고, 받은 음료마다 HP 가 줄어든다.
    // 2잔 안에 HP 를 0 으로 만들면 이긴다. 시각은 게임 시간(시), 평판 변동은 그날 정산에 더해진다
    [System.Serializable]
    public class RegularBossEvent
    {
        [Tooltip("들어오는 게임 시각 범위 (시). 만석·줄 가득이면 자리가 날 때까지 기다린다")]
        public Vector2 visitHours = new Vector2(11f, 15f);
        [Tooltip("음료 1잔에 붙는 옵션 최대 개수 (메뉴에 붙일 수 있는 만큼)")]
        public int maxOptions = 3;
        public int hp = 100;

        [Header("음료 1잔이 주는 데미지 (실패 등급·다른 메뉴는 0)")]
        public float perfectDamage = 70f;
        public float goodDamage = 50f;
        public float badDamage = 20f;
        [Tooltip("인내심이 다할 때쯤 주었을 때 데미지 배율. 바로 주면 1배이고 그 사이는 고르게 줄어든다")]
        [Range(0f, 1f)] public float slowestRate = 0.5f;
        [Tooltip("요청한 옵션 묶음 1개가 다를 때마다 빼는 데미지")]
        public float optionMissDamage = 15f;

        [Header("결과")]
        public int winTip = 15000;
        public float winReputation = 0.1f;
        public float loseReputation = -0.1f;
    }
}
