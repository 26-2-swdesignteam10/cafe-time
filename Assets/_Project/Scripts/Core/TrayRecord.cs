using System.Collections.Generic;

namespace CafeTime.Core
{
    // 영업이 끝날 때 퇴식구에 남아 있던 쟁반 하나의 잔·접시 (ADR-0061). 값은 CafeTime.Cafe.TrayItemKind 의 정수
    [System.Serializable]
    public class TrayRecord
    {
        public List<int> items = new List<int>();
    }
}
