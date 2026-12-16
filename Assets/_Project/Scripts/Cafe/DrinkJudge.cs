using System.Collections.Generic;
using System.Linq;
using CafeTime.Core;
using UnityEngine;

namespace CafeTime.Cafe
{
    // 음료 완성 판정 (SFR-051, 055)
    //  - 들어간 재료 조합(key 집합)이 같은 레시피를 메뉴로 인식. 없으면 '실패한 음료'
    //  - 재료별 오차 비율 중 가장 큰 값으로 완벽 / 좋음 / 나쁨
    //  - 아래 항목은 하나 어길 때마다 한 단계씩 하락 (최저 '나쁨'). 순서를 어겨도 완성은 된다 (ADR-0059)
    //    스팀 우유 온도(ADR-0046), 넣는 순서, 토핑, 젓기, 시럽 아트
    //  - HOT 은 HOT 컵, ICE 는 ICE 컵. 잔이 다르면 정량과 관계없이 '나쁨'
    //  - 주문 옵션(ADR-0078): 기본 레시피와 옵션을 반영한 레시피 중 가장 가까운 것으로 판정하고, 맞춘 옵션을 잔에 기록한다.
    //    옵션은 등급에 영향을 주지 않는다 (주문과 다르면 서빙 때 만족도에서 깎음)
    public static class DrinkJudge
    {
        public static void Finish(Cup cup, GameBalance balance)
        {
            Judge(cup, balance);
            PlaySound(cup.Grade);
        }

        // 완성 효과음 (2026-12-02 사용자 요청): 완벽 = 좋음, 좋음 = 보통, 나쁨·실패 = 나쁨
        static void PlaySound(DrinkGrade grade)
        {
            var audio = AudioManager.Instance;
            if (audio == null) return;
            if (grade == DrinkGrade.Perfect) audio.PlayDrinkGood();
            else if (grade == DrinkGrade.Good) audio.PlayDrinkNormal();
            else audio.PlayDrinkBad();
        }

        static void Judge(Cup cup, GameBalance balance)
        {
            var keys = cup.Contents.Keys.ToList();
            var recipe = balance.Recipes.FirstOrDefault(r =>
                r.Amounts.Count == keys.Count && r.Amounts.All(a => keys.Contains(a.Key)));
            var menu = recipe != null ? balance.FindMenu(recipe.MenuId) : null;
            if (menu == null)
            {
                cup.SetLatteArt(LatteArt.None);
                cup.Finish(null, Temperature.None, DrinkGrade.Failed);
                return;
            }

            var options = DrinkOption.None;
            var baseRecipe = recipe;
            float worst = Worst(cup, recipe);
            foreach (var combo in DrinkOptions.Combinations(DrinkOptions.Applicable(baseRecipe, balance)))
            {
                if (combo == DrinkOption.None) continue;
                var variant = DrinkOptions.Apply(baseRecipe, combo, balance);
                float error = Worst(cup, variant);
                if (error < worst - 0.0001f) { worst = error; options = combo; recipe = variant; } // 같으면 옵션 적은 쪽
            }
            var grade = worst <= balance.PerfectTolerance ? DrinkGrade.Perfect
                : worst <= balance.GoodTolerance ? DrinkGrade.Good : DrinkGrade.Bad;
            int misses = Misses(cup, recipe, balance).Count();
            grade = (DrinkGrade)Mathf.Min((int)DrinkGrade.Bad, (int)grade + misses);
            var rightCup = recipe.Temperature == Temperature.Hot ? CupType.Ceramic : CupType.Plastic;
            if (cup.Type != rightCup) grade = DrinkGrade.Bad;
            if (!recipe.AllowsLatteArt) cup.SetLatteArt(LatteArt.None); // 라떼아트 보너스는 시럽 아트 없는 HOT 라떼류만
            cup.Finish(menu, recipe.Temperature, grade, options);
        }

        // 재료별 오차 비율 중 가장 큰 값
        static float Worst(Cup cup, RecipeDefinition recipe) =>
            recipe.Amounts.Max(a => Mathf.Abs(cup.Contents.Get(a.Key) - a.Amount) / a.Amount);

        // 등급을 한 단계씩 내리는 실수 목록 (ADR-0059)
        static IEnumerable<string> Misses(Cup cup, RecipeDefinition recipe, GameBalance balance)
        {
            if (cup.BadSteam) yield return "steam_temperature"; // 미지근하거나 너무 뜨거운 스팀 우유 (ADR-0046)
            if (!InOrder(cup.Contents.Order, recipe)) yield return "order";
            if (!string.IsNullOrEmpty(recipe.Topping) && !cup.AddedAfterMilk(recipe.Topping)) yield return "topping";
            if (recipe.Stir && !cup.Stirred) yield return "stir";
            if (!string.IsNullOrEmpty(recipe.SyrupArt) && (cup.SyrupArt != recipe.SyrupArt || cup.SyrupArtScore < balance.SyrupArtPass))
                yield return "syrup_art";
        }

        // 처음 넣은 순서(Mixture.Order)가 레시피 단계를 거스르지 않는지. 같은 단계끼리는 순서 상관없음
        public static bool InOrder(IReadOnlyList<string> order, RecipeDefinition recipe)
        {
            int highest = int.MinValue;
            foreach (var key in order)
            {
                int i = recipe.Amounts.ToList().FindIndex(a => a.Key == key);
                if (i < 0) continue;
                int step = recipe.Amounts[i].Step;
                if (step < highest) return false; // 앞 단계 재료를 뒤 단계 재료보다 늦게 처음 넣음
                highest = step;
            }
            return true;
        }
    }
}
