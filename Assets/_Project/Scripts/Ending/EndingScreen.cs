using CafeTime.Core;
using UnityEngine;
using UnityEngine.UI;

namespace CafeTime.Ending
{
    // 엔딩 화면 (SFR-073): 하루 정산이 정한 엔딩(Endings.Pending)의 그림·제목·멘트. 게임이 끝났으므로 저장 데이터를 지운다
    public class EndingScreen : MonoBehaviour
    {
        [SerializeField] Image background;
        [SerializeField] Image title;
        [SerializeField] Image line;
        [Tooltip("엔딩 01~04 순서")]
        [SerializeField] Sprite[] backgrounds;
        [SerializeField] Sprite[] titles;
        [SerializeField] Sprite[] lines;
        [SerializeField] Button mainMenuButton;

        void Start()
        {
            int index = Mathf.Clamp((int)Endings.Pending - 1, 0, backgrounds.Length - 1);
            background.sprite = backgrounds[index];
            SetLabel(title, titles[index]);
            SetLabel(line, lines[index]);
            SubmitRanking();
            if (!SaveSystem.IsPreview) SaveSystem.Delete(); // 이어하기 대상 없음
            mainMenuButton.onClick.AddListener(() => SceneLoader.Load(SceneNames.Title));
        }

        // 랭킹 등록 (SFR-069, ADR-0068): 파산 엔딩은 수익이 없으므로 올리지 않는다. 점수 = 최종 보유금 - 시작 자금
        static void SubmitRanking()
        {
            var data = SaveSystem.Current;
            if (SaveSystem.IsPreview || data == null || Endings.Pending == EndingType.ClosedCafe) return;
            RankingApi.Submit(new RankingSubmission
            {
                nickname = data.nickname,
                profit = data.money - GameBalance.Instance.StartingMoney,
                ending = Endings.Pending.ToString(),
                reputation = data.reputation,
            });
        }

        static void SetLabel(Image image, Sprite sprite)
        {
            image.sprite = sprite;
            if (sprite != null) image.rectTransform.sizeDelta = sprite.rect.size * 0.5f; // 글자 이미지는 절반 크기
        }
    }
}
