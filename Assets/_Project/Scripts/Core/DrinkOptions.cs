using System.Collections.Generic;
using System.Linq;
using UnityEngine;

namespace CafeTime.Core
{
    // 주문 옵션 규칙 (ADR-0078): 메뉴에 붙일 수 있는 옵션, 옵션을 반영한 레시피, 표시 문구, 손님 비교
    public static class DrinkOptions
    {
        public const DrinkOption Sweet = DrinkOption.LessSweet | DrinkOption.ExtraSyrup;
        public const DrinkOption Shot = DrinkOption.ExtraShot | DrinkOption.Mild;
        public const DrinkOption Art = DrinkOption.HeartArt | DrinkOption.RosettaArt;
        public const DrinkOption Cinnamon = DrinkOption.NoCinnamon;
        public static readonly DrinkOption[] Groups = { Sweet, Shot, Art, Cinnamon };

        // 포스기 버튼·문구 순서
        public static readonly DrinkOption[] All =
        {
            DrinkOption.LessSweet, DrinkOption.ExtraSyrup, DrinkOption.ExtraShot, DrinkOption.Mild,
            DrinkOption.HeartArt, DrinkOption.RosettaArt, DrinkOption.NoCinnamon,
        };

        public static string Label(DrinkOption option) => option switch
        {
            DrinkOption.LessSweet => "덜 달게",
            DrinkOption.ExtraSyrup => "시럽 추가",
            DrinkOption.ExtraShot => "샷 추가",
            DrinkOption.Mild => "연하게",
            DrinkOption.HeartArt => "하트",
            DrinkOption.RosettaArt => "로제타",
            DrinkOption.NoCinnamon => "시나몬 빼기",
            _ => "",
        };

        // "샷 추가 · 덜 달게". 옵션이 없으면 빈 문자열
        public static string Describe(DrinkOption options) =>
            string.Join(" · ", All.Where(o => (options & o) != 0).Select(Label));

        public static DrinkOption GroupOf(DrinkOption option) => Groups.FirstOrDefault(g => (g & option) != 0);

        // 옵션 하나를 켜고 끈다. 같은 묶음의 다른 옵션은 꺼진다
        public static DrinkOption Toggle(DrinkOption options, DrinkOption option) =>
            (options & option) != 0 ? options & ~option : (options & ~GroupOf(option)) | option;

        public static DrinkOption FromLatteArt(LatteArt art) =>
            art == LatteArt.Heart ? DrinkOption.HeartArt : art == LatteArt.Rosetta ? DrinkOption.RosettaArt : DrinkOption.None;

        public static LatteArt ToLatteArt(DrinkOption options) =>
            (options & DrinkOption.HeartArt) != 0 ? LatteArt.Heart : (options & DrinkOption.RosettaArt) != 0 ? LatteArt.Rosetta : LatteArt.None;

        // 원한 옵션과 받은 음료의 옵션이 다른 묶음 수. 라떼아트는 지정했는데 다른 무늬일 때만 센다 (지정 안 한 무늬는 보너스)
        public static int Mismatches(DrinkOption wanted, DrinkOption got)
        {
            int count = 0;
            foreach (var group in Groups)
            {
                if (group == Art && (wanted & Art) == 0) continue;
                if ((wanted & group) != (got & group)) count++;
            }
            return count;
        }

        static bool IsSweet(string key, GameBalance balance) =>
            key == "condensed_milk" || balance.FindIngredient(key)?.Category == IngredientCategory.SyrupCheong;

        static bool IsWater(string key) => key == RecipeKeys.HotWater || key == RecipeKeys.ColdWater;

        static bool IsDiluent(string key) => IsWater(key) || key == "milk" || key == "soda" || key == RecipeKeys.SteamedMilk;

        // 이 레시피에 붙일 수 있는 옵션 (손님 주문·포스기 버튼·판정 변형 공용)
        public static DrinkOption Applicable(RecipeDefinition recipe, GameBalance balance)
        {
            if (recipe == null) return DrinkOption.None;
            var result = DrinkOption.None;
            if (recipe.Amounts.Any(a => IsSweet(a.Key, balance))) result |= Sweet;
            if (recipe.Uses(RecipeKeys.Shot))
            {
                result |= DrinkOption.ExtraShot;
                if (recipe.Amounts.Any(a => IsDiluent(a.Key))) result |= DrinkOption.Mild;
            }
            if (recipe.AllowsLatteArt) result |= Art;
            // 우유 전에 넣는 시나몬이 따로 있는 메뉴(카푸치노)만. 토핑이 전부인 메뉴는 빼면 다른 메뉴가 된다
            var cinnamon = recipe.Amounts.FirstOrDefault(a => a.Key == "cinnamon");
            if (recipe.Topping == "cinnamon" && cinnamon.Amount > balance.SyrupPerClick + 0.01f) result |= DrinkOption.NoCinnamon;
            return result;
        }

        // 옵션을 반영한 레시피 사본. 라떼아트는 정량과 관계없어 그대로
        public static RecipeDefinition Apply(RecipeDefinition recipe, DrinkOption options, GameBalance balance)
        {
            var result = recipe;
            foreach (var part in recipe.Amounts)
            {
                float amount = part.Amount;
                if (IsSweet(part.Key, balance))
                {
                    if ((options & DrinkOption.LessSweet) != 0) amount = ToClicks(amount * 0.5f, balance.SyrupPerClick);
                    if ((options & DrinkOption.ExtraSyrup) != 0) amount = ToClicks(amount * 1.5f, balance.SyrupPerClick);
                }
                if (part.Key == RecipeKeys.Shot && (options & DrinkOption.ExtraShot) != 0) amount += 1f;
                if ((options & DrinkOption.Mild) != 0 && IsDiluent(part.Key))
                    amount *= IsWater(part.Key) ? 2f : 1.5f; // 정수기는 한 번에 정해진 양만 나와 물은 한 번 더 받기
                if (part.Key == "cinnamon" && (options & DrinkOption.NoCinnamon) != 0) amount -= balance.SyrupPerClick;
                if (!Mathf.Approximately(amount, part.Amount)) result = result.WithAmount(part.Key, amount);
            }
            if ((options & DrinkOption.NoCinnamon) != 0) result = result.WithoutTopping();
            return result;
        }

        // 시럽 펌프 1번 양의 배수로 (반은 올림: 15g → 20g)
        static float ToClicks(float amount, float click) =>
            Mathf.Max(click, (float)System.Math.Round(amount / click, System.MidpointRounding.AwayFromZero) * click);

        // 라떼아트를 뺀, 붙일 수 있는 옵션의 모든 조합 (옵션 없음 포함, 옵션 없음이 맨 앞)
        public static IEnumerable<DrinkOption> Combinations(DrinkOption applicable)
        {
            IEnumerable<DrinkOption> result = new[] { DrinkOption.None };
            foreach (var group in Groups)
            {
                if (group == Art) continue;
                var choices = new List<DrinkOption> { DrinkOption.None };
                choices.AddRange(All.Where(o => (group & o) != 0 && (applicable & o) != 0));
                result = result.SelectMany(r => choices.Select(c => r | c)).ToList();
            }
            return result.OrderBy(Count);
        }

        public static int Count(DrinkOption options)
        {
            int n = 0;
            for (int v = (int)options; v != 0; v &= v - 1) n++;
            return n;
        }

        // 손님이 고를 옵션: 붙일 수 있는 묶음 중 서로 다른 묶음에서 최대 max 개
        public static DrinkOption Random(DrinkOption applicable, int max)
        {
            var groups = Groups.Where(g => (applicable & g) != 0).OrderBy(_ => UnityEngine.Random.value).Take(max);
            var result = DrinkOption.None;
            foreach (var group in groups)
            {
                var choices = All.Where(o => (group & o) != 0 && (applicable & o) != 0).ToList();
                result |= choices[UnityEngine.Random.Range(0, choices.Count)];
            }
            return result;
        }
    }
}
