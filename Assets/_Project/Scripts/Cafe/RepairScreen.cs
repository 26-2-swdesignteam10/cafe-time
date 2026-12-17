using System;
using CafeTime.Core;
using CafeTime.UI;
using TMPro;
using UnityEngine;
using UnityEngine.InputSystem;

namespace CafeTime.Cafe
{
    // 고장 난 기기 수리 미니게임 (ADR-0081): 좌우로 오가는 바늘이 초록 구간에 있을 때 스페이스·E·클릭. 3번 맞추면 수리.
    // 게임 시간은 계속 흐르고, 중간에 닫으면 처음부터 다시 한다
    public class RepairScreen : Popup
    {
        [Tooltip("바늘이 오가는 막대. 초록 구간과 바늘은 이 안에서 가로 비율로 놓인다")]
        [SerializeField] RectTransform zone;
        [SerializeField] RectTransform needle;
        [SerializeField] TMP_Text countText;
        [SerializeField] int hitsNeeded = 3;
        [Tooltip("초록 구간 너비 (막대 대비)")]
        [Range(0.05f, 0.9f)] [SerializeField] float zoneWidth = 0.22f;
        [Tooltip("바늘이 막대 한쪽 끝에서 다른 끝까지 가는 시간 (실제 초)")]
        [SerializeField] float sweepSeconds = 1.1f;
        [Tooltip("빗나가면 이만큼 바늘이 멈춘다")]
        [SerializeField] float missPause = 0.5f;

        Action repaired;
        int hits;
        float zoneStart, time, pauseLeft;
        int openedFrame;

        float NeedleAt => Mathf.PingPong(time / sweepSeconds, 1f);

        public void Open(Action onRepaired)
        {
            repaired = onRepaired;
            hits = 0;
            time = pauseLeft = 0f;
            openedFrame = Time.frameCount; // 창을 연 E 가 첫 시도로 처리되지 않게
            NewZone();
            Open();
            Place();
        }

        void NewZone()
        {
            zoneStart = UnityEngine.Random.Range(0.1f, 0.9f - zoneWidth);
            countText.text = $"{hits} / {hitsNeeded}";
        }

        void Update()
        {
            if (EventDialog.IsShowing) return; // 보스 대사가 위에 뜬 동안
            if (pauseLeft > 0f)
            {
                pauseLeft -= GameClock.Delta;
                return;
            }
            time += GameClock.Delta;
            Place();
            if (Time.frameCount == openedFrame || !Pressed()) return;
            float at = NeedleAt;
            if (at < zoneStart || at > zoneStart + zoneWidth)
            {
                pauseLeft = missPause;
                if (AudioManager.Instance != null) AudioManager.Instance.PlayWarning();
                return;
            }
            hits++;
            if (AudioManager.Instance != null) AudioManager.Instance.PlayKnock();
            if (hits < hitsNeeded)
            {
                NewZone();
                return;
            }
            if (AudioManager.Instance != null) AudioManager.Instance.PlayWorkComplete();
            Close();
            repaired?.Invoke();
        }

        static bool Pressed() =>
            KeyBindings.WasPressed(GameAction.Interact)
            || (Keyboard.current != null && Keyboard.current.spaceKey.wasPressedThisFrame)
            || (Mouse.current != null && Mouse.current.leftButton.wasPressedThisFrame);

        void Place()
        {
            zone.anchorMin = new Vector2(zoneStart, 0f);
            zone.anchorMax = new Vector2(zoneStart + zoneWidth, 1f);
            needle.anchorMin = new Vector2(NeedleAt, 0f);
            needle.anchorMax = new Vector2(NeedleAt, 1f);
        }
    }
}
