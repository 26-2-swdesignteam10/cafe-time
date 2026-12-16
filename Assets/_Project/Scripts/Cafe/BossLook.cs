using UnityEngine;

namespace CafeTime.Cafe
{
    // 구간 보스 1명의 전용 그림 묶음 (ADR-0081). BossEvent.day 로 찾는다
    [System.Serializable]
    public class BossLook
    {
        public int day;
        public CustomerLook look; // 맵에서 걷고 앉는 그림 (Art/Sprites/Bosses)
        public Sprite cutIn;      // 등장·대사 일러스트 (Art/UI/Boss)
        public Sprite hit;        // 데미지를 받았을 때
        public Sprite band;       // 등장할 때 뒤에 깔리는 띠 배경
    }
}
