using CafeTime.Core;

namespace CafeTime.Cafe
{
    // 주문 한 줄: 메뉴 + HOT/ICE + 옵션(ADR-0078) + 수량 (SFR-026)
    public class OrderLine
    {
        public MenuDefinition Menu { get; }
        public Temperature Temperature { get; }
        public int Quantity { get; set; }
        public DrinkOption Options { get; set; }

        public OrderLine(MenuDefinition menu, Temperature temperature, int quantity, DrinkOption options = DrinkOption.None)
        {
            Menu = menu;
            Temperature = temperature;
            Quantity = quantity;
            Options = options;
        }

        public OrderLine Copy() => new OrderLine(Menu, Temperature, Quantity, Options);

        public int Price => Menu.Price * Quantity;

        // 메뉴·온도만 비교 (옵션은 만족도에서 따로 깎는다)
        public bool Matches(MenuDefinition menu, Temperature temperature) => Menu == menu && Temperature == temperature;

        // 옵션까지 같은 줄인지 (주문 줄 합치기)
        public bool Matches(MenuDefinition menu, Temperature temperature, DrinkOption options) =>
            Matches(menu, temperature) && Options == options;
    }
}
