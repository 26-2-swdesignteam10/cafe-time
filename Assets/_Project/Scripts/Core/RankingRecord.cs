namespace CafeTime.Core
{
    // 랭킹 서버의 기록 한 줄 (SFR-070, ADR-0068). rank 가 0 이면 기록 없음
    [System.Serializable]
    public class RankingRecord
    {
        public int rank;
        public string nickname;
        public int profit;      // 엔딩 최종 수익 = 최종 보유금 - 시작 자금
        public string ending;   // EndingType 이름
        public float reputation;
    }
}
