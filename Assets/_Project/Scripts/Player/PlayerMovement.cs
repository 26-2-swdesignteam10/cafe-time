using System.Collections.Generic;
using CafeTime.Core;
using CafeTime.UI;
using UnityEngine;
using UnityEngine.InputSystem;

namespace CafeTime.Player
{
    // 캐릭터 이동 (SFR-015), 충돌 (SFR-017). 달리기(SFR-016)는 사용자 요청으로 뺐다 (ADR-0047)
    // - Rigidbody2D(Dynamic, 중력 0)에 속도를 주어 이동 → 벽·기기·가구의 Collider2D에 막힘
    // - 손님과 의자는 충돌 영역이 없어 통과한다 (ADR-0025)
    [RequireComponent(typeof(Rigidbody2D))]
    public class PlayerMovement : MonoBehaviour
    {
        static readonly (GameAction action, Key arrow, Vector2 dir)[] DirectionKeys =
        {
            (GameAction.MoveUp, Key.UpArrow, Vector2.up),
            (GameAction.MoveDown, Key.DownArrow, Vector2.down),
            (GameAction.MoveLeft, Key.LeftArrow, Vector2.left),
            (GameAction.MoveRight, Key.RightArrow, Vector2.right),
        };

        [SerializeField] float walkSpeed = 4.5f;    // 이동 속도 (추후 결정)

        // 누르고 있는 방향을 누른 순서대로 보관. 마지막 원소가 현재 이동 방향
        readonly List<Vector2> heldDirections = new List<Vector2>();
        Rigidbody2D body;
        Vector2 moveDirection;
        Vector2 knockVelocity;
        float knockUntil, stunnedUntil;
        const float KnockSeconds = 0.15f;

        public bool IsMoving => moveDirection != Vector2.zero;
        public Vector2 Facing { get; private set; } = Vector2.down; // 마지막으로 바라본 방향 (SFR-018)

        void Awake()
        {
            body = GetComponent<Rigidbody2D>();
            body.gravityScale = 0;
            body.freezeRotation = true;
        }

        void Update()
        {
            var keyboard = Keyboard.current;
            // UI가 열려 있으면 이동 입력 무시 (SFR-015)
            if (keyboard == null || Popup.AnyOpen)
            {
                heldDirections.Clear();
                moveDirection = Vector2.zero;
                return;
            }

            // 두 방향을 같이 누르면 나중에 누른 방향, 그 키를 떼면 아직 누르고 있는 방향으로 이동
            foreach (var (action, arrow, dir) in DirectionKeys)
            {
                bool held = KeyBindings.IsPressed(action) || keyboard[arrow].isPressed;
                if (!held) heldDirections.Remove(dir);
                else if (!heldDirections.Contains(dir)) heldDirections.Add(dir);
            }

            moveDirection = heldDirections.Count > 0 ? heldDirections[heldDirections.Count - 1] : Vector2.zero;
            if (IsMoving) Facing = moveDirection;
        }

        // 키를 떼면 즉시 정지 (가속/감속 없음). 밀려나는 중·멈춘 동안은 입력을 무시한다
        void FixedUpdate()
        {
            if (Time.time < knockUntil) body.linearVelocity = knockVelocity;
            else if (Time.time < stunnedUntil) body.linearVelocity = Vector2.zero;
            else body.linearVelocity = moveDirection * walkSpeed;
        }

        // 정찰 드론에 부딪힘 (ADR-0079): push 만큼 짧게 밀려난 뒤 stun 초 동안 멈춘다. 벽·기기에는 막힌다
        public void Knock(Vector2 push, float stun)
        {
            knockVelocity = push / KnockSeconds;
            knockUntil = Time.time + KnockSeconds;
            stunnedUntil = Time.time + stun;
        }
    }
}
