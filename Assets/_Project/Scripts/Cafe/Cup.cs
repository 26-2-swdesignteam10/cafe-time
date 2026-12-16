using CafeTime.Core;
using UnityEngine;

namespace CafeTime.Cafe
{
    // 커피잔 1개 (SFR-028): 빈 잔 → 물·샷·재료가 담긴 잔 → 완성 판정을 받은 음료 (SFR-051)
    public class Cup : HeldItem
    {
        public CupType Type { get; }
        public Mixture Contents { get; } = new Mixture();
        public bool IsFinished { get; private set; }
        // 믹서기로 갈아 부은 잔: 층 없이 한 색으로 섞여 보인다 (ADR-0037)
        public bool Blended { get; private set; }
        // 적정 온도를 벗어난 스팀 우유를 부은 적이 있음 → 판정 때 등급 한 단계 하락 (ADR-0046)
        public bool BadSteam { get; private set; }

        // ── 순서·마무리 (ADR-0059) ──
        // 우유(차가운 우유·스팀 우유)가 든 뒤에 넣은 재료 key. 카푸치노 시나몬 토핑 판정
        readonly System.Collections.Generic.HashSet<string> addedAfterMilk = new System.Collections.Generic.HashSet<string>();
        // 마지막 재료를 넣은 뒤 스푼으로 다 저었음. 재료를 더 넣으면 다시 저어야 한다
        public bool Stirred { get; private set; }
        // 우유 위에 그린 시럽 아트의 시럽 id 와 정확도 (0~1)
        public string SyrupArt { get; private set; } = "";
        public float SyrupArtScore { get; private set; }
        LatteArt latteArt;
        public override LatteArt LatteArt => latteArt;
        DrinkOption options; // 판정 때 맞춘 옵션 (라떼아트 제외, ADR-0078)
        public override DrinkOption Options => IsFinished ? options | DrinkOptions.FromLatteArt(latteArt) : DrinkOption.None;
        public bool HasMilk => Contents.Get("milk") > 0 || Contents.Get(RecipeKeys.SteamedMilk) > 0;
        public bool AddedAfterMilk(string key) => addedAfterMilk.Contains(key);

        MenuDefinition menu;
        Temperature temperature;
        DrinkGrade grade;

        public Cup(CupType type) => Type = type;

        public bool IsEmpty => Contents.IsEmpty;

        public override bool Servable => IsFinished;
        public override MenuDefinition Menu => IsFinished ? menu : null;
        public override Temperature Temperature => IsFinished ? temperature : Temperature.None;
        public override DrinkGrade Grade => IsFinished ? grade : DrinkGrade.Failed;

        // 재료를 더 넣으면 다시 만드는 중인 잔이 된다
        public void Add(string key, float amount)
        {
            if (amount <= 0) return;
            if (HasMilk && key != "milk" && key != RecipeKeys.SteamedMilk) addedAfterMilk.Add(key);
            Contents.Add(key, amount);
            IsFinished = false;
            Stirred = false;
            if (key != RecipeKeys.SteamedMilk) latteArt = LatteArt.None; // 다른 재료를 넣으면 무늬가 흐트러진다
        }

        public void AddAll(Mixture mixture)
        {
            Contents.AddAll(mixture);
            IsFinished = false;
            Stirred = false;
        }

        public void AddSteamedMilk(float amount, bool rightTemperature)
        {
            if (amount <= 0) return;
            Add(RecipeKeys.SteamedMilk, amount);
            if (!rightTemperature) BadSteam = true;
        }

        public void Stir()
        {
            Stirred = true;
            IsFinished = false;
        }

        public void SetSyrupArt(string syrupId, float score)
        {
            SyrupArt = syrupId;
            SyrupArtScore = score;
            IsFinished = false;
        }

        public void SetLatteArt(LatteArt art) => latteArt = art;

        public void AddBlended(Mixture mixture)
        {
            AddAll(mixture);
            Blended = true;
        }

        // 비우기 (SFR-050): 내용물을 모두 버리고 빈 잔으로
        public void Empty()
        {
            Contents.Clear();
            IsFinished = false;
            Blended = false;
            BadSteam = false;
            addedAfterMilk.Clear();
            Stirred = false;
            SyrupArt = "";
            SyrupArtScore = 0f;
            latteArt = LatteArt.None;
        }

        public void Finish(MenuDefinition judgedMenu, Temperature judgedTemperature, DrinkGrade judgedGrade,
                           DrinkOption judgedOptions = DrinkOption.None)
        {
            options = judgedOptions & ~DrinkOptions.Art;
            menu = judgedMenu;
            temperature = judgedTemperature;
            grade = judgedGrade;
            IsFinished = true;
        }

        public override Sprite Icon
        {
            get
            {
                bool ceramic = Type == CupType.Ceramic;
                if (IsFinished)
                {
                    if (menu != null) return ItemIcons.ForMenu(menu, temperature);
                    // 알 수 없는 음료도 HOT 컵·ICE 컵이 구별되게. 아이콘 배열이 아직 갱신되지 않은 씬이면 예전 그림
                    var failed = ItemIcons.Get(ceramic ? ItemSprite.CupCeramicFailed : ItemSprite.CupPlasticFailed);
                    return failed != null ? failed : ItemIcons.Get(ItemSprite.FailedDrink);
                }
                if (IsEmpty) return ItemIcons.Get(ceramic ? ItemSprite.CupCeramic : ItemSprite.CupPlastic);
                if (Contents.OnlyWater) return ItemIcons.Get(ceramic ? ItemSprite.CupCeramicWater : ItemSprite.CupPlasticWater);
                return ItemIcons.Get(ceramic ? ItemSprite.CupCeramicMixing : ItemSprite.CupPlasticMixing);
            }
        }
    }
}
