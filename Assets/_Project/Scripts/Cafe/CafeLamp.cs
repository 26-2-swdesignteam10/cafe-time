using UnityEngine;
using UnityEngine.Rendering.Universal;

namespace CafeTime.Cafe
{
    // 카페 조명 하나 (펜던트·벽등, ADR-0070): 꺼진/켜진 그림 + 주변을 밝히는 2D 빛. DaylightCycle 이 시각에 맞춰 켠다
    public class CafeLamp : MonoBehaviour
    {
        [SerializeField] SpriteRenderer lampRenderer;
        [SerializeField] Sprite offSprite;
        [SerializeField] Sprite onSprite;
        [SerializeField] Light2D glow;
        [SerializeField] float onIntensity = 0.7f;

        // amount: 0 = 꺼짐, 1 = 완전히 켜짐. 그림은 반쯤 켜졌을 때 바꾼다
        public void SetOn(float amount)
        {
            var sprite = amount >= 0.5f ? onSprite : offSprite;
            if (lampRenderer.sprite != sprite) lampRenderer.sprite = sprite;
            glow.intensity = onIntensity * amount;
            glow.enabled = amount > 0f;
        }
    }
}
