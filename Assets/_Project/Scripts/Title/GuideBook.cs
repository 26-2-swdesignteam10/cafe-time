using CafeTime.Core;
using UnityEngine;
using UnityEngine.InputSystem;
using UnityEngine.UI;

namespace CafeTime.Title
{
    // 게임 설명 만화책 (SFR-005, ADR-0067, ADR-0086): 게임 설명 팝업 안의 여러 장을 ◀ ▶ 버튼·좌우 방향키로 넘긴다.
    // 팝업을 열 때마다 첫 장부터. 마지막 장의 '연습해 보기'는 연습 튜토리얼을 시작한다
    public class GuideBook : MonoBehaviour
    {
        [SerializeField] GameObject[] pages;
        [SerializeField] Button prevButton;
        [SerializeField] Button nextButton;
        [SerializeField] Image[] dots;
        [SerializeField] Sprite dot;
        [SerializeField] Sprite dotActive;
        [SerializeField] Button practiceButton;

        int page;

        void Awake()
        {
            prevButton.onClick.AddListener(() => Show(page - 1));
            nextButton.onClick.AddListener(() => Show(page + 1));
            practiceButton.onClick.AddListener(StartPractice);
        }

        void OnEnable() => Show(0);

        void Update()
        {
            var keyboard = Keyboard.current;
            if (keyboard == null) return;
            if (keyboard.leftArrowKey.wasPressedThisFrame) Show(page - 1);
            else if (keyboard.rightArrowKey.wasPressedThisFrame) Show(page + 1);
        }

        void Show(int index)
        {
            page = Mathf.Clamp(index, 0, pages.Length - 1);
            for (int i = 0; i < pages.Length; i++) pages[i].SetActive(i == page);
            for (int i = 0; i < dots.Length; i++) dots[i].sprite = i == page ? dotActive : dot;
            prevButton.gameObject.SetActive(page > 0);
            nextButton.gameObject.SetActive(page < pages.Length - 1);
        }

        static void StartPractice()
        {
            TutorialSession.Begin();
            SceneLoader.Load(SceneNames.Cafe);
        }
    }
}
