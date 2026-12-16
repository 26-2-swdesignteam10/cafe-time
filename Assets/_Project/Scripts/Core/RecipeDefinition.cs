using System.Collections.Generic;
using UnityEngine;

namespace CafeTime.Core
{
    // 메뉴 1개의 HOT 또는 ICE 레시피 (SFR-051). 재료 조합(key 집합)으로 메뉴를 알아보고, 정량과의 오차로 등급을 매긴다.
    // HOT 은 HOT 컵, ICE 는 ICE 컵에 만들어야 한다. 정량은 임시값 (docs/GAME_DATA.md 4장)
    // 넣는 순서(RecipeAmount.Step)와 마무리(토핑·젓기·시럽 아트)를 지키지 않아도 완성은 되고 등급만 내려간다 (ADR-0059)
    [System.Serializable]
    public class RecipeDefinition
    {
        [SerializeField] string menuId;
        [SerializeField] Temperature temperature;
        [SerializeField] List<RecipeAmount> amounts = new List<RecipeAmount>();
        [Tooltip("우유를 넣은 뒤 위에 한 번 더 뿌려야 하는 재료 id (카푸치노 시나몬). 없으면 빈 칸")]
        [SerializeField] string topping = "";
        [Tooltip("마지막에 스푼으로 저어야 함 (차)")]
        [SerializeField] bool stir;
        [Tooltip("우유 위에 그리는 시럽 아트의 시럽 id (카라멜마키아또·카페모카). 없으면 빈 칸")]
        [SerializeField] string syrupArt = "";

        public string MenuId => menuId;
        public Temperature Temperature => temperature;
        public IReadOnlyList<RecipeAmount> Amounts => amounts;
        public string Topping => topping;
        public bool Stir => stir;
        public string SyrupArt => syrupArt;

        public RecipeDefinition(string menuId, Temperature temperature, params RecipeAmount[] amounts)
        {
            this.menuId = menuId;
            this.temperature = temperature;
            this.amounts = new List<RecipeAmount>(amounts);
        }

        public RecipeDefinition WithTopping(string id) { topping = id; return this; }
        public RecipeDefinition WithStir() { stir = true; return this; }
        public RecipeDefinition WithSyrupArt(string id) { syrupArt = id; return this; }

        public bool Uses(string key) => amounts.Exists(a => a.Key == key);

        // 라떼아트는 시럽 아트가 없는 스팀 우유 메뉴만 (ADR-0059, 카푸치노 포함 ADR-0064)
        public bool AllowsLatteArt => Uses(RecipeKeys.SteamedMilk) && string.IsNullOrEmpty(syrupArt);

        // 토핑을 뺀 사본 (주문 옵션 '시나몬 빼기', ADR-0078)
        public RecipeDefinition WithoutTopping()
        {
            var copy = (RecipeDefinition)MemberwiseClone();
            copy.topping = "";
            return copy;
        }

        public RecipeDefinition WithAmount(string key, float amount)
        {
            var copy = (RecipeDefinition)MemberwiseClone();
            copy.amounts = amounts.ConvertAll(a => a.Key == key ? a.WithAmount(amount) : a);
            return copy;
        }

        // 정량만 다른 에셋 값으로 바꾼 사본 (순서·마무리는 코드 기본값 유지, GameBalance.EnsureCatalog)
        public RecipeDefinition WithAmountsFrom(RecipeDefinition saved)
        {
            var copy = (RecipeDefinition)MemberwiseClone();
            copy.amounts = new List<RecipeAmount>();
            foreach (var part in amounts)
            {
                int i = saved.amounts.FindIndex(a => a.Key == part.Key);
                copy.amounts.Add(i >= 0 ? part.WithAmount(saved.amounts[i].Amount) : part);
            }
            return copy;
        }
    }
}
