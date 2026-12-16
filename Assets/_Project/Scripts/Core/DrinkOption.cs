namespace CafeTime.Core
{
    // 음료 주문 옵션 (ADR-0078). 같은 묶음(단맛·샷·라떼아트·시나몬) 안에서는 하나만 고른다
    [System.Flags]
    public enum DrinkOption
    {
        None = 0,
        LessSweet = 1 << 0,  // 덜 달게: 시럽·청·연유 절반
        ExtraSyrup = 1 << 1, // 시럽 추가: 시럽·청·연유 1.5배
        ExtraShot = 1 << 2,  // 샷 추가: 샷 +1
        Mild = 1 << 3,       // 연하게: 우유·탄산수 1.5배, 물은 한 번 더 (2배)
        HeartArt = 1 << 4,   // 라떼아트 하트 지정
        RosettaArt = 1 << 5, // 라떼아트 로제타 지정
        NoCinnamon = 1 << 6, // 시나몬 빼기: 위에 뿌리는 시나몬 토핑 없이
    }
}
