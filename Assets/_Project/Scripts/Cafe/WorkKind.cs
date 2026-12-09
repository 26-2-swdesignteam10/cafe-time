using System;

namespace CafeTime.Cafe
{
    // 시간이 걸리는 작업 종류 (SFR-022). 맵 완료 말풍선에 작업별 그림을 띄우는 데 쓴다
    [Flags]
    public enum WorkKind
    {
        None = 0,
        Grind = 1 << 0, // 원두 분쇄
        Shot = 1 << 1,  // 샷 추출
        Water = 1 << 2, // 정수기 물 받기
        Blend = 1 << 3, // 믹서기
        Dish = 1 << 4,  // 식기 건조
    }
}
