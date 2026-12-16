using UnityEngine;

namespace CafeTime.Core
{
    // 영업 중 진상 손님 이벤트 1건의 설정 (SFR-009, ADR-0058). GameBalance 의 진상 손님 목록 한 줄이다.
    // 시각은 게임 시간(시, 소수 가능: 11.5 = 11:30). 평판 변동은 그날 정산에 더해진다
    [System.Serializable]
    public class ComplaintEvent
    {
        [Tooltip("이 DAY 부터 쓰는 설정 (ADR-0080)")]
        public int day;
        [Tooltip("진상 손님이 들어오는 게임 시각 범위 (시). 이 사이에서 무작위. 만석·줄 가득이면 자리가 날 때까지 기다린다")]
        public Vector2 visitHours;
        [Tooltip("손님 외형 번호 (CustomerManager.looks 순서, 0부터)")]
        public int lookIndex;
        [Tooltip("대응 결과를 저장할 선택 id (SaveData.choices, SFR-071). 불만 종류는 '<id>_reason', 재제작 결과는 '<id>_result'")]
        public string choiceId;

        [Header("불만 시점·종류")]
        [Tooltip("음료를 받고 머무는 시간 중 이 비율만큼 마신 뒤 불만을 말한다 (0~1)")]
        [Range(0f, 1f)] public float complainAfter = 0.3f;
        [Tooltip("음료 대기 인내심 중 이 비율 이상 기다렸으면 '대기 시간' 불만 (0~1)")]
        [Range(0f, 1f)] public float slowServeRatio = 0.5f;

        [Header("대응: 다시 만들기")]
        [Tooltip("다시 만든 음료를 기다리는 인내심 (실제 초)")]
        public float remakePatience = 120f;
        [Tooltip("주문한 메뉴를 완벽·좋음 등급으로 다시 대접")]
        public float remakeSuccessReputation = 0.1f;
        [Tooltip("다시 만든 음료도 나쁨·실패·다른 메뉴이거나 기다리다 떠남 (떠나면 손님 이탈 감점도 받는다)")]
        public float remakeFailReputation = -0.3f;

        [Header("대응: 사과하기 (결제 금액 환불)")]
        public float apologizeReputation = -0.05f;

        [Header("대응: 요청 거절 (손님이 바로 떠남)")]
        [Tooltip("맛·대기 시간 불만처럼 손님 말이 맞을 때 거절")]
        public float refuseJustifiedReputation = -0.3f;
        [Tooltip("옵션 트집처럼 억지 불만을 거절")]
        public float refuseUnjustReputation = -0.1f;

        public ComplaintEvent(int day, Vector2 visitHours, int lookIndex, string choiceId)
        {
            this.day = day;
            this.visitHours = visitHours;
            this.lookIndex = lookIndex;
            this.choiceId = choiceId;
        }
    }
}
