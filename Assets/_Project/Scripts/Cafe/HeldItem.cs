using CafeTime.Core;
using UnityEngine;

namespace CafeTime.Cafe
{
    // 손에 들 수 있는 물건 1개 (SFR-021): 커피잔, 샷 컵, 얼음 스쿱, 디저트, 행주 (ADR-0014)
    public abstract class HeldItem
    {
        public abstract Sprite Icon { get; }

        // 픽업대에 올릴 수 있는 완성 음료·디저트인지 (SFR-056)
        public virtual bool Servable => false;

        // 서빙 판정용 (SFR-068). 완성 음료·디저트가 아니거나 실패한 음료면 null
        public virtual MenuDefinition Menu => null;
        public virtual Temperature Temperature => Temperature.None;
        public virtual DrinkGrade Grade => DrinkGrade.Failed;
        // 완성 음료 위 라떼아트 (ADR-0059). 하트·로제타면 만족도 보너스
        public virtual LatteArt LatteArt => LatteArt.None;
        // 완성 음료가 맞춘 주문 옵션 (라떼아트 무늬 포함, ADR-0078)
        public virtual DrinkOption Options => DrinkOption.None;

        // 손 칸 아이콘 위에 겹쳐 쓰는 짧은 글자 (서빙 쟁반의 주문 번호, ADR-0077). 없으면 null
        public virtual string Badge => null;
    }
}
