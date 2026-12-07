using CafeTime.Core;
using TMPro;
using UnityEngine;
using UnityEngine.UI;

namespace CafeTime.Title
{
    // 랭킹 한 줄 또는 시상대 카드 (SFR-070): 순위(1~3위는 메달) · 닉네임 · 최종 수익 · 엔딩 배지.
    // 시상대 카드는 순위 숫자 칸(rankText)과 엔딩 이름(endingText)이 없다
    public class RankingRowView : MonoBehaviour
    {
        [SerializeField] TextMeshProUGUI rankText;
        [SerializeField] Image medal;
        [SerializeField] TextMeshProUGUI nicknameText;
        [SerializeField] TextMeshProUGUI profitText;
        [SerializeField] TextMeshProUGUI endingText;
        [SerializeField] Image endingIcon;

        public void Show(RankingRecord record, Sprite medalSprite, Sprite endingSprite)
        {
            medal.sprite = medalSprite;
            medal.gameObject.SetActive(medalSprite != null);
            if (rankText != null)
            {
                rankText.gameObject.SetActive(medalSprite == null);
                rankText.text = record.rank.ToString();
            }
            endingIcon.sprite = endingSprite;
            endingIcon.gameObject.SetActive(endingSprite != null);
            nicknameText.text = record.nickname;
            profitText.text = $"{record.profit:N0}원";
            if (endingText != null) endingText.text = EndingName(record.ending);
        }

        static string EndingName(string ending)
        {
            switch (ending)
            {
                case nameof(EndingType.BarelyKept): return "가까스로 지킨 꿈";
                case nameof(EndingType.Settled): return "자리를 잡은 카페";
                case nameof(EndingType.BelovedCafe): return "모두가 사랑하는 카페";
                default: return ending;
            }
        }
    }
}
