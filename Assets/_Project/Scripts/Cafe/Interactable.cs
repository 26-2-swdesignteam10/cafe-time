using System.Collections.Generic;
using UnityEngine;
using UnityEngine.Events;

namespace CafeTime.Cafe
{
    // E 키로 상호작용할 수 있는 맵 오브젝트 (기기, 퇴식구, 설거지실 등) (SFR-020)
    // onInteract 에 기기 화면 Open 등을 연결. 동작이 복잡하면 상속해서 Interact()를 override
    [RequireComponent(typeof(Collider2D))]
    public class Interactable : MonoBehaviour
    {
        static readonly List<Interactable> all = new List<Interactable>();

        public static IReadOnlyList<Interactable> All => all;

        [SerializeField] GameObject highlight;        // 플레이어가 다가가면 켜지는 테두리 (SFR-013)
        [SerializeField] float promptHeight = 0.3f;   // 오브젝트 위쪽 끝에서 키 안내까지의 높이
        [SerializeField] UnityEvent onInteract = new UnityEvent();

        Collider2D area;

        public UnityEvent OnInteract => onInteract;
        // 기기 위에 완성 말풍선이 떠 있어 E 키 안내를 띄우지 않는다 (WorkStatusIcon 이 켬, 2026-12-14 사용자 요청). 상호작용은 그대로 된다
        public bool HidePrompt { get; set; }
        // 있으면 원래 동작 대신 실행한다. 고장 난 기기의 수리 창 (BossManager, ADR-0081)
        public System.Action Override { get; set; }
        public Vector3 PromptPosition => new Vector3(area.bounds.center.x, area.bounds.max.y + promptHeight, 0);

        void Awake()
        {
            area = GetComponent<Collider2D>();
            SetHighlighted(false);
        }

        void OnEnable() => all.Add(this);

        void OnDisable() => all.Remove(this);

        // 충돌 영역 가장자리까지의 거리. 큰 기기도 어느 쪽에서 다가가든 같은 기준
        public float DistanceTo(Vector2 point) => Vector2.Distance(point, area.ClosestPoint(point));

        public void SetHighlighted(bool on)
        {
            if (highlight != null) highlight.SetActive(on);
        }

        public virtual void Interact()
        {
            if (Override != null) Override();
            else onInteract.Invoke();
        }

        [RuntimeInitializeOnLoadMethod(RuntimeInitializeLoadType.SubsystemRegistration)]
        static void ResetStatics() => all.Clear();
    }
}
