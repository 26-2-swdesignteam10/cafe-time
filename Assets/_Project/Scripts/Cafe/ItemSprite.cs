namespace CafeTime.Cafe
{
    // 물건 아이콘 종류. 이름 = Art/Icons/Items 의 파일 이름, ItemIcons.sprites 배열 순서
    public enum ItemSprite
    {
        HotCoffee,
        IceCoffee,
        HotTea,
        IceDrink,
        Smoothie,
        CupCeramic,
        CupPlastic,
        CupCeramicWater,
        CupPlasticWater,
        CupCeramicMixing,
        CupPlasticMixing,
        FailedDrink,
        ShotGlass,
        ShotGlassFull,
        Scoop,
        ScoopIce,
        Towel,
        Plate,
        Straw,
        Napkin,
        UsedTeabag,
        DirtyCeramic,
        DirtyPlastic,
        DirtyPlate,
        // 알 수 없는(실패한) 음료를 컵 종류대로 (2026-12-03). 기존 씬의 아이콘 배열 순서가 밀리지 않도록 맨 뒤에 둔다
        CupCeramicFailed,
        CupPlasticFailed,
        ServingTray, // 픽업대에서 들어 올린 주문 쟁반 (ADR-0077)
    }
}
