using System;
using CafeTime.Core;
using UnityEngine;

namespace CafeTime.Cafe
{
    // 쉐이크 제조실 믹서기 (SFR-052~055). 갈기 버튼을 한 번 누르면 다 갈릴 때까지 자동으로 간다 (ADR-0059, ADR-0029 의 누르고 있기 대체).
    // 창을 닫아도 계속 갈리고, 다 갈리면 맵에 완료 아이콘이 뜬다
    public class Blender : MonoBehaviour, IWorkStatus
    {
        public static Blender Instance { get; private set; }

        public Mixture Jar { get; } = new Mixture();
        public Cup CupSpot { get; private set; }
        public bool LidOn { get; private set; } // 뚜껑 (ADR-0036): 덮어야 갈 수 있고, 열어야 재료를 넣거나 부을 수 있다

        float blendTime; // 지금까지 간 시간
        bool blended;
        bool done;       // 다 갈렸고 아직 창을 열어 보지 않음
        public bool Running { get; private set; } // 자동으로 가는 중
        GameBalance balance;

        public event Action Changed;
        public event Action<Cup> Judged;

        public BlenderState State =>
            blended ? BlenderState.Blended : Running ? BlenderState.Blending : Jar.IsEmpty ? BlenderState.Empty : BlenderState.Filled;

        public float Weight => Jar.Weight(balance);

        void Awake()
        {
            Instance = this;
            balance = GameBalance.Instance;
        }

        void OnDestroy()
        {
            if (Instance == this) Instance = null;
        }

        // 갈기 중이거나 갈린 스무디 상태에서는 재료를 넣을 수 없다 (SFR-053)
        bool CanAdd => State == BlenderState.Empty || State == BlenderState.Filled;

        // 재료를 넣을 수 있는 상태인데 뚜껑이 덮여 있으면 안내 (ADR-0036)
        bool LidBlocksAdding()
        {
            if (!LidOn) return false;
            Toast.Show(ToastMessage.OpenLid);
            return true;
        }

        public void SetLid(bool on)
        {
            if (LidOn == on || Running) return; // 가는 동안은 뚜껑을 열 수 없다
            LidOn = on;
            Changed?.Invoke();
        }

        public void AddBase(IngredientDefinition ingredient)
        {
            if (!CanAdd || LidBlocksAdding()) return;
            float amount = balance.AmountPerClick(ingredient);
            Jar.Add(ingredient.Id, amount);
            Changed?.Invoke();
        }

        public bool Pour(IngredientDefinition ingredient, float seconds)
        {
            if (!CanAdd || LidBlocksAdding()) return false;
            float amount = balance.PourPerSecond * seconds;
            Jar.Add(ingredient.Id, amount);
            Changed?.Invoke();
            return true;
        }

        // 얼음이 담긴 스쿱을 용기로 끌어 놓음
        public bool AddIceFromHand(int hand)
        {
            if (!CanAdd || !(HandInventory.Instance[hand] is IceScoop { HasIce: true } scoop) || LidBlocksAdding()) return false;
            scoop.HasIce = false;
            Jar.Add(RecipeKeys.Ice, 1);
            // SFR-053: 믹서기에 얼음이 들어갔을 때 효과음 재생
            if (AudioManager.Instance != null)
                AudioManager.Instance.PlayIceScoop();
            IceMaker.Instance.ReturnFromHand(hand); // 얼음을 부은 빈 스쿱은 제빙기 스쿱 자리로 자동 반납
            HandInventory.Instance.NotifyChanged();
            Changed?.Invoke();
            return true;
        }

        // 갈기 버튼 (SFR-054, ADR-0059): 한 번 누르면 다 갈릴 때까지 Update 가 간다
        public void StartBlend()
        {
            if (blended || Running) return;
            if (Jar.IsEmpty) { Toast.Show(ToastMessage.BlenderEmpty); return; }
            if (!LidOn) { Toast.Show(ToastMessage.CloseLid); return; } // ADR-0036
            Running = true;
            Changed?.Invoke(); // 재료를 더 못 넣는 상태로 바뀜
        }

        void Update()
        {
            if (!Running) return;
            blendTime += Time.deltaTime;
            if (blendTime < balance.BlendSeconds) return;
            blendTime = 0;
            Running = false;
            blended = true;
            done = true;
            Changed?.Invoke();
        }

        // 커피잔 자리에는 빈 커피잔만 (SFR-055)
        public bool PlaceCup(int hand)
        {
            if (CupSpot != null || !(HandInventory.Instance[hand] is Cup { IsEmpty: true })) return false;
            CupSpot = (Cup)HandInventory.Instance.Take(hand);
            Changed?.Invoke();
            return true;
        }

        public void TakeCup()
        {
            if (CupSpot == null) return;
            if (!HandInventory.Instance.TryAdd(CupSpot)) { Toast.Show(ToastMessage.HandsFull); return; }
            CupSpot = null;
            Changed?.Invoke();
        }

        // 붓기 (SFR-055): 갈린 스무디를 잔에 붓고 판정. 용기는 바로 빈 용기로
        public void PourOut()
        {
            if (CupSpot == null) { Toast.Show(ToastMessage.PlaceCup); return; }
            if (State != BlenderState.Blended) { Toast.Show(ToastMessage.BlendFirst); return; }
            if (LidOn) { Toast.Show(ToastMessage.OpenLid); return; } // ADR-0036
            var cup = CupSpot;
            cup.AddBlended(Jar);
            Jar.Clear();
            blended = false;
            blendTime = 0;
            done = false;
            DrinkJudge.Finish(cup, balance);
            if (HandInventory.Instance.TryAdd(cup)) CupSpot = null;
            else Toast.Show(ToastMessage.HandsFull);
            Judged?.Invoke(cup);
            Changed?.Invoke();
        }

        // 붓기 버튼: 잔이 있고 다 갈렸을 때만 붓는 연출을 한다 (아니면 PourOut 이 안내를 띄움)
        public bool CanPour => CupSpot != null && State == BlenderState.Blended && !LidOn;

        public float Progress => Running ? blendTime / balance.BlendSeconds : -1f;
        public WorkKind Done => done ? WorkKind.Blend : WorkKind.None;
        public void ClearDone() => done = false;
    }
}
