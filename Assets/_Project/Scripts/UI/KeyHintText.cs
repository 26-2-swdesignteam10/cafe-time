using CafeTime.Core;
using TMPro;
using UnityEngine;

namespace CafeTime.UI
{
    // {Interact} 같은 자리를 지금 단축키 이름으로 바꿔 보여 주는 글자 (ADR-0085). 설정에서 키를 바꾸면 바로 따라 바뀐다
    [RequireComponent(typeof(TMP_Text))]
    public class KeyHintText : MonoBehaviour
    {
        [TextArea] [SerializeField] string template;

        void OnEnable()
        {
            KeyBindings.Changed += Refresh;
            Refresh();
        }

        void OnDisable() => KeyBindings.Changed -= Refresh;

        void Refresh() => GetComponent<TMP_Text>().text = KeyBindings.Format(template);
    }
}
