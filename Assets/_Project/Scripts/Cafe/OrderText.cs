using System.Collections.Generic;
using System.Text;
using CafeTime.Core;

namespace CafeTime.Cafe
{
    // 주문 관련 표시 문자열 (메뉴 이름은 데이터라 폰트로 표시한다, docs/ART_STYLE.md 4장)
    public static class OrderText
    {
        static readonly string[] CupCounts = { "", "한", "두", "세", "네", "다섯", "여섯", "일곱", "여덟" };
        static readonly string[] PieceCounts = { "", "하나", "두 개", "세 개", "네 개", "다섯 개", "여섯 개", "일곱 개", "여덟 개" };

        // "[ICE] 바닐라라떼" / "딸기라떼"(ICE 고정) / "딸기 케이크". HOT/ICE 중 하나로 고정된 메뉴는 온도를 붙이지 않는다 (2026-11-17 사용자 요청)
        // 알바생이 지금 만드는 메뉴 줄 강조색 (주문 내역·픽업대 공용, 2026-12-13)
        public const string MakingColor = "#C47816";

        public static string ItemLabel(MenuDefinition menu, Temperature temperature) =>
            temperature == Temperature.None || menu.OnlyTemperature != Temperature.None
                ? menu.DisplayName
                : $"[{(temperature == Temperature.Hot ? "HOT" : "ICE")}] {menu.DisplayName}";

        // 주문 줄 표시: "[ICE] 바닐라라떼 (샷 추가 · 덜 달게)". 옵션이 없으면 ItemLabel 과 같다 (ADR-0078)
        public static string LineLabel(OrderLine line) => WithOptions(ItemLabel(line.Menu, line.Temperature), line.Options);

        public static string WithOptions(string label, DrinkOption options)
        {
            string text = DrinkOptions.Describe(options);
            return text.Length == 0 ? label : $"{label} <size=80%>({text})</size>";
        }

        // 손님 주문 대사 (SFR-026). 메뉴 한 줄당 말풍선 하나: "아이스 바닐라라떼 한 잔이랑" / "딸기 케이크 하나 주세요."
        public static List<string> Sentences(IReadOnlyList<OrderLine> lines)
        {
            var result = new List<string>();
            for (int i = 0; i < lines.Count; i++)
            {
                var line = lines[i];
                bool last = i == lines.Count - 1;
                var sb = new StringBuilder();
                if (line.Temperature != Temperature.None && line.Menu.OnlyTemperature == Temperature.None)
                    sb.Append(line.Temperature == Temperature.Hot ? "따뜻한 " : "아이스 ");
                sb.Append(line.Menu.DisplayName).Append(' ');
                string options = DrinkOptions.Describe(line.Options);
                if (options.Length > 0) sb.Append('(').Append(options).Append(") ");
                int n = UnityEngine.Mathf.Clamp(line.Quantity, 1, CupCounts.Length - 1);
                if (line.Menu.IsDessert)
                    sb.Append(PieceCounts[n]).Append(last ? "" : "랑"); // 하나랑 / 두 개랑
                else
                    sb.Append(CupCounts[n]).Append(" 잔").Append(last ? "" : "이랑");
                if (last) sb.Append(" 주세요.");
                result.Add(sb.ToString());
            }
            return result;
        }
    }
}
