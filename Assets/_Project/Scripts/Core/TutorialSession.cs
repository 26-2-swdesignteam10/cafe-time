namespace CafeTime.Core
{
    // 연습 튜토리얼 (SFR-005, ADR-0067): 게임 설명 마지막 장의 '연습해 보기'로 시작한다.
    // 저장하지 않는 임시 데이터로 영업 씬을 열고, 켜져 있는 동안 영업 씬은 시간이 흐르지 않고 정해진 손님만 온다
    public static class TutorialSession
    {
        public static bool Active { get; private set; }

        public static void Begin()
        {
            SaveSystem.StartTutorial();
            DayResult.StartNewDay();
            Active = true;
        }

        public static void End() => Active = false;
    }
}
