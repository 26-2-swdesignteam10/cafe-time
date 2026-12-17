using TMPro;
using UnityEngine;

namespace CafeTime.EspressoShot
{
    // 그룹헤드 위 LCD 글자. 그룹헤드 하나당 하나씩 (L, R) 붙이세요.
    // 글자(TMP_Text) 오브젝트에 이 스크립트를 붙이고 Head / Label 을 연결합니다.
    public class ExtractDisplay : MonoBehaviour
    {
        public PortafilterSlot head;   // Slot_GroupL 또는 Slot_GroupR
        public TMP_Text label;         // 같은 오브젝트의 TMP 글자

        void Reset() { label = GetComponent<TMP_Text>(); }

        void Update()
        {
            if (head == null || label == null) return;

            if (head.Locked && head.TimeLeft > 0f)
            {
                label.text = "추출 중...\n" + Mathf.CeilToInt(head.TimeLeft) + "초 남음";
                return;
            }

            Portafilter pf = head.Current;
            if (pf == null) label.text = "대기";
            // 찌꺼기 자동 제거(ADR-0073)면 필터가 비어 있어도 잔에 샷이 있으면 추출 완료
            else if (pf.State == PortafilterState.Used || (head.cup != null && head.cup.Glass != null && head.cup.Glass.HasShot)) label.text = "추출\n완료";
            else label.text = "준비\n완료";
        }
    }
}
