namespace CafeTime.Core
{
    // 하루에 하나 일어나는 영업 중 랜덤 이벤트 (SFR-009, ADR-0080)
    public enum DailyEvent
    {
        None,
        Influencer,  // 인플루언서 방문 (ADR-0048)
        Complaint,   // 진상 손님 (ADR-0058)
        GroupOrder,  // 단체 주문 (ADR-0042)
        LunchRush,   // 점심시간 러시 (ADR-0050)
        RegularBoss, // 까다로운 단골: 중간보스 (ADR-0080)
    }
}
