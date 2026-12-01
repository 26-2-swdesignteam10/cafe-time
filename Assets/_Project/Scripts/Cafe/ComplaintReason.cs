namespace CafeTime.Cafe
{
    // 진상 손님이 말하는 불만 종류 (SFR-009 DAY 8, ADR-0058). 실제로 대접한 결과로 정한다
    public enum ComplaintReason
    {
        Taste,  // 받은 음료가 주문과 다르거나 완벽 등급이 아님 (손님 말이 맞음)
        Wait,   // 음료를 오래 기다림 (손님 말이 맞음)
        Option, // 잘 만들었는데도 얼음·온도 같은 옵션을 트집 잡음 (억지)
    }
}
