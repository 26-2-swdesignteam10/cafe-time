using System;
using CafeTime.UI;
using UnityEngine;
using UnityEngine.UI;

namespace CafeTime.Cafe
{
    // 기기 화면 공통 (SFR-029, 037, 041, 044, 052, 059, 063): 열려 있는 동안 기기·손 상태가 바뀌면 다시 그리고,
    // 열거나 닫으면 맵의 완료 아이콘(SFR-022)을 지운다. 기기 상태는 화면이 아니라 기기 오브젝트에 있어서 닫아도 유지된다
    public abstract class StationScreen : Popup
    {
        // 완료 아이콘을 지울 기기 (없으면 null)
        protected virtual IWorkStatus Work => null;

        protected abstract void Refresh();

        protected override void Awake()
        {
            base.Awake();
            HandInventory.Instance.Changed += RefreshIfOpen;
        }

        protected virtual void OnDestroy()
        {
            if (HandInventory.Instance != null) HandInventory.Instance.Changed -= RefreshIfOpen;
        }

        public override void Open()
        {
            base.Open();
            Work?.ClearDone();
            Refresh();
        }

        // 화면을 연 채로 끝난 작업은 이미 본 것이므로 닫을 때도 지운다 (2026-12-17 사용자 요청)
        protected override void OnDisable()
        {
            base.OnDisable();
            Work?.ClearDone();
        }

        protected void RefreshIfOpen()
        {
            if (isActiveAndEnabled) Refresh();
        }

        // 손 칸에서 끌어다 놓거나, 손 칸을 선택한 뒤 자리를 클릭해 놓기. 자리에 물건이 있으면 클릭으로 손에 회수
        protected static void BindSpot(DropZone zone, Func<int, bool> placeFromHand, Action take, Func<bool> occupied)
        {
            zone.Dropped += e =>
            {
                int hand = DropZone.HandOf(e);
                if (hand >= 0) placeFromHand(hand);
            };
            zone.Clicked += () =>
            {
                if (occupied()) take();
                else if (HandInventory.Instance.Selected >= 0) placeFromHand(HandInventory.Instance.Selected);
            };
        }

        // 진행 게이지. 작업이 없으면 숨김
        protected static void ShowProgress(Image bar, float progress) => GaugeBar.Show(bar, progress);

        // 기기 위에 올린 잔은 손 칸 아이콘보다 크게, 실제 컵 그림으로 보여 준다 (음료 제조실 저울, 정수기)
        // sprites: HOT 빈 잔·물·만드는 중, ICE 빈 잔·물·만드는 중 (Art/UI/DrinkRoom/BigCup*.png). 완성 판정을 받은 잔은 만드는 중 그림
        public static Sprite BigCupSprite(Cup cup, Sprite[] sprites)
        {
            if (cup == null) return null;
            int state = cup.IsEmpty ? 0 : cup.Contents.OnlyWater && !cup.IsFinished ? 1 : 2;
            return sprites[(cup.Type == CupType.Ceramic ? 0 : 3) + state];
        }

        // 빈 컵 그림 + 내용물 층 (ADR-0037). contents 가 없으면 예전처럼 통짜 그림
        public static void ShowCup(Image image, CupContentsView contents, Cup cup, Sprite[] sprites, bool steeping = false)
        {
            if (contents == null) { ShowIcon(image, BigCupSprite(cup, sprites)); return; }
            ShowIcon(image, cup == null ? null : sprites[cup.Type == CupType.Ceramic ? 0 : 3]);
            contents.Show(cup, steeping);
        }

        protected static void ShowIcon(Image image, Sprite sprite)
        {
            image.sprite = sprite;
            image.enabled = sprite != null;
        }
    }
}
