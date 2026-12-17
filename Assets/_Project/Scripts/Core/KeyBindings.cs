using System;
using System.Linq;
using UnityEngine;
using UnityEngine.InputSystem;

namespace CafeTime.Core
{
    // 단축키 저장·조회 (SFR-004, ADR-0085). 방향키 이동, ESC, Enter 는 고정이라 여기서 다루지 않는다
    public static class KeyBindings
    {
        public static readonly Key[] Defaults = { Key.W, Key.S, Key.A, Key.D, Key.E, Key.Tab, Key.R, Key.H };
        static readonly GameAction[] Actions = (GameAction[])Enum.GetValues(typeof(GameAction));
        static Key[] keys = Load();

        public static event Action Changed;

        public static Key[] Current => (Key[])keys.Clone();

        static string PrefsKey(GameAction action) => $"Key.{action}";

        static Key[] Load()
        {
            var loaded = Actions.Select((action, i) => (Key)PlayerPrefs.GetInt(PrefsKey(action), (int)Defaults[i])).ToArray();
            return loaded.All(CanUse) && loaded.Distinct().Count() == loaded.Length ? loaded : (Key[])Defaults.Clone();
        }

        public static void Save(Key[] newKeys)
        {
            keys = (Key[])newKeys.Clone();
            foreach (var action in Actions) PlayerPrefs.SetInt(PrefsKey(action), (int)keys[(int)action]);
            PlayerPrefs.Save();
            Changed?.Invoke();
        }

        public static bool WasPressed(GameAction action) =>
            Keyboard.current != null && Keyboard.current[keys[(int)action]].wasPressedThisFrame;

        public static bool IsPressed(GameAction action) =>
            Keyboard.current != null && Keyboard.current[keys[(int)action]].isPressed;

        // 다른 기능에 고정된 키(ESC, Enter, 방향키)와 운영체제 키는 지정할 수 없다
        public static bool CanUse(Key key) =>
            Enum.IsDefined(typeof(Key), key) && key <= Key.F12 && key != Key.None && key != Key.Escape && key != Key.Enter && key != Key.NumpadEnter &&
            key != Key.UpArrow && key != Key.DownArrow && key != Key.LeftArrow && key != Key.RightArrow &&
            key != Key.LeftMeta && key != Key.RightMeta && key != Key.ContextMenu && key != Key.PrintScreen;

        public static string Label(GameAction action) => Label(keys[(int)action]);

        public static string Label(Key key) => key switch
        {
            Key.LeftShift => "왼쪽 Shift",
            Key.RightShift => "오른쪽 Shift",
            Key.LeftCtrl => "왼쪽 Ctrl",
            Key.RightCtrl => "오른쪽 Ctrl",
            Key.LeftAlt => "왼쪽 Alt",
            Key.RightAlt => "오른쪽 Alt",
            Key.Backquote => "`",
            Key.Quote => "'",
            Key.Semicolon => ";",
            Key.Comma => ",",
            Key.Period => ".",
            Key.Slash => "/",
            Key.Backslash => "\\",
            Key.LeftBracket => "[",
            Key.RightBracket => "]",
            Key.Minus => "-",
            Key.Equals => "=",
            >= Key.Digit1 and <= Key.Digit0 => key.ToString().Substring("Digit".Length),
            _ => key.ToString(),
        };

        // 안내 문구의 {Interact}, {Orders} 등을 지금 키 이름으로 바꾼다. {Move} 는 이동 키 네 개
        public static string Format(string text)
        {
            text = text.Replace("{Move}", string.Join(" ", new[] { GameAction.MoveUp, GameAction.MoveLeft, GameAction.MoveDown, GameAction.MoveRight }.Select(Label)));
            foreach (var action in Actions) text = text.Replace($"{{{action}}}", Label(action));
            return text;
        }
    }
}
