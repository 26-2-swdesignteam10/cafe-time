namespace CafeTime.Core
{
    // 설정에서 키를 바꿀 수 있는 조작 (SFR-004, ADR-0085). KeyBindings.Defaults, 설정 창의 줄과 같은 순서
    public enum GameAction
    {
        MoveUp,
        MoveDown,
        MoveLeft,
        MoveRight,
        Interact,
        Orders,     // 주문 내역 열기·닫기
        Recipe,     // 레시피북 열기·닫기
        ToggleHelp, // 연습 튜토리얼 안내 접기·펴기
    }
}
