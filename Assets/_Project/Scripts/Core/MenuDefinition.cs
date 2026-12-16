using UnityEngine;

namespace CafeTime.Core
{
    // 판매 메뉴 하나의 정의 (SFR-026). 판매가는 임시값 (docs/GAME_DATA.md 4장)
    [System.Serializable]
    public class MenuDefinition
    {
        [Tooltip("고유 id. 한번 정하면 바꾸지 않는다")]
        [SerializeField] string id;
        [SerializeField] string displayName;
        [SerializeField] MenuCategory category;
        [SerializeField] int price;
        [SerializeField] bool hot;
        [SerializeField] bool ice;
        [Tooltip("디저트만: 진열대 빵 그림·저장에 쓰는 id (SFR-056, 재고는 없앰 ADR-0056)")]
        [SerializeField] string stockId;
        [Tooltip("이 DAY부터 주문·포스기·레시피북에서 쓸 수 있다 (ADR-0078)")]
        [SerializeField] int unlockDay = 1;
        [Tooltip("해금 전에는 포스기·레시피북에 아예 보이지 않음 (구간 테마 신메뉴, 2026-12-16 사용자 요청)")]
        [SerializeField] bool hiddenUntilUnlocked;

        public string Id => id;
        public string DisplayName => displayName;
        public MenuCategory Category => category;
        public int Price => price;
        public bool IsDessert => category == MenuCategory.Dessert;
        public string StockId => stockId;
        public int UnlockDay => Mathf.Max(1, unlockDay);
        public bool IsUnlocked(int day) => day >= UnlockDay;
        // 포스기·레시피북에 보이는지: 해금됐거나, 해금 전에도 자물쇠로 보여 주는 기존 메뉴
        public bool IsListed(int day) => IsUnlocked(day) || !hiddenUntilUnlocked;

        public bool Allows(Temperature temperature) =>
            IsDessert ? temperature == Temperature.None : temperature == Temperature.Hot ? hot : temperature == Temperature.Ice && ice;

        // HOT / ICE 중 하나만 되는 메뉴의 온도. 둘 다 되거나 디저트면 None
        public Temperature OnlyTemperature => IsDessert || (hot && ice) ? Temperature.None : hot ? Temperature.Hot : Temperature.Ice;

        // 가격만 바꾼 복사본 (기존 에셋의 가격을 보존할 때, GameBalance.EnsureCatalog)
        public MenuDefinition WithPrice(int newPrice) => new MenuDefinition(id, displayName, category, newPrice, hot, ice, stockId, unlockDay, hiddenUntilUnlocked);

        public MenuDefinition(string id, string displayName, MenuCategory category, int price, bool hot, bool ice, string stockId = "", int unlockDay = 1,
                              bool hiddenUntilUnlocked = false)
        {
            this.id = id;
            this.displayName = displayName;
            this.category = category;
            this.price = price;
            this.hot = hot;
            this.ice = ice;
            this.stockId = stockId;
            this.unlockDay = unlockDay;
            this.hiddenUntilUnlocked = hiddenUntilUnlocked;
        }
    }
}
