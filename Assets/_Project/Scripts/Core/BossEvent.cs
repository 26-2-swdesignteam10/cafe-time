using System;
using UnityEngine;

namespace CafeTime.Core
{
    // 구간 마지막 날 보스 하나의 설정 (SFR-009, ADR-0081, 수치는 임시). DAY 5 진상 / DAY 10 사장님 일행 / DAY 15 사령관
    // 테이블마다 orders 번 주문하고, 쟁반을 받을 때마다 HP 가 줄어든다. 주문을 다 받고도 HP 가 남으면 패배 → 그 DAY 재도전
    [Serializable]
    public class BossEvent
    {
        public int day;
        public string displayName;
        [Tooltip("보스가 들어오는 게임 시각 (시)")]
        public float startHour;

        [Header("주문")]
        [Tooltip("앉는 테이블 수")]
        public int tables = 1;
        [Tooltip("테이블마다 앉는 사람 수 = 주문 한 번의 잔 수 (같은 음료)")]
        public int partySize = 1;
        [Tooltip("테이블마다 이어서 주문하는 횟수")]
        public int orders = 1;
        [Tooltip("음료 1잔에 붙는 옵션 묶음 수 (붙일 수 있는 만큼)")]
        public int maxOptions;
        [Tooltip("주문 한 번을 기다리는 시간 (실제 초). 넘기면 그 주문은 데미지 0")]
        public float patience = 100f;

        [Header("HP")]
        public int hp = 100;
        [Tooltip("주문 한 번의 데미지. 등급별 (실패·다른 메뉴는 0), 여러 잔이면 잔마다 나눈 평균")]
        public float perfectDamage = 40f, goodDamage = 30f, badDamage = 12f;
        [Tooltip("시간이 다할 때쯤 주면 데미지가 이 비율로 줄어든다 (바로 주면 1)")]
        [Range(0f, 1f)] public float slowestRate = 0.6f;
        [Tooltip("옵션 묶음 1개가 다를 때 깎는 데미지")]
        public float optionMissDamage = 10f;

        [Header("보스전 중 카페")]
        [Tooltip("보스전 동안 일반 손님이 오는 간격 배율")]
        public float quietMultiplier = 2.5f;
        [Tooltip("기기가 고장 나는 간격 (실제 초, 앞 고장을 고친 뒤부터). 0 이면 고장 없음")]
        public float breakInterval;

        [Header("이겼을 때")]
        public int winTip;
        public float winReputation = 0.2f;
    }
}
