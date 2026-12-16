using CafeTime.Player;
using UnityEngine;

namespace CafeTime.Cafe
{
    // 전장 구간 주방을 왕복하는 정찰 드론 (ADR-0079). 플레이어와 부딪히면 살짝 밀어내고 잠깐 멈추게 한다.
    // 알바생·손님은 충돌 영역이 없어 그냥 지나간다
    [RequireComponent(typeof(Rigidbody2D))]
    public class KitchenDrone : MonoBehaviour
    {
        [SerializeField] SpriteRenderer body;
        [SerializeField] Sprite[] frames;
        [SerializeField] float frameSeconds = 0.08f;
        [Tooltip("왕복하는 가로 구간 (x 왼쪽 끝, 오른쪽 끝). y 는 지금 위치")]
        [SerializeField] Vector2 rangeX = new Vector2(2.5f, 11.5f);
        [SerializeField] float speed = 1.6f;
        [Tooltip("부딪혔을 때 밀어내는 거리와 멈추는 시간 (2026-12-16 사용자 결정 0.5초)")]
        [SerializeField] float pushDistance = 0.6f;
        [SerializeField] float stunSeconds = 0.5f;
        [Tooltip("한 번 부딪힌 뒤 다시 부딪힐 수 있을 때까지")]
        [SerializeField] float hitCooldown = 1.2f;

        Rigidbody2D rb;
        int direction = 1;
        float frameTime, lastHit = -10f;

        void Awake()
        {
            rb = GetComponent<Rigidbody2D>();
            rb.bodyType = RigidbodyType2D.Kinematic;
        }

        void FixedUpdate()
        {
            var p = rb.position;
            p.x += direction * speed * GameClock.Delta;
            if (p.x >= rangeX.y) { p.x = rangeX.y; direction = -1; }
            else if (p.x <= rangeX.x) { p.x = rangeX.x; direction = 1; }
            rb.MovePosition(p);
        }

        void Update()
        {
            if (frames == null || frames.Length == 0 || body == null) return;
            frameTime += GameClock.Delta;
            body.sprite = frames[(int)(frameTime / frameSeconds) % frames.Length];
            body.flipX = direction < 0;
        }

        void OnTriggerEnter2D(Collider2D other) => Hit(other);
        void OnTriggerStay2D(Collider2D other) => Hit(other);

        void Hit(Collider2D other)
        {
            if (Time.time - lastHit < hitCooldown || CafeTime.UI.Popup.AnyOpen) return; // 기기 화면을 보는 중에는 밀지 않음
            var player = other.GetComponentInParent<PlayerMovement>();
            if (player == null) return;
            lastHit = Time.time;
            Vector2 away = (Vector2)player.transform.position - rb.position;
            if (away.sqrMagnitude < 0.0001f) away = Vector2.down;
            player.Knock(away.normalized * pushDistance, stunSeconds);
        }
    }
}
