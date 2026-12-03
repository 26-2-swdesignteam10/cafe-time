namespace CafeTime.Core
{
    // GET /api/rankings 응답 (SFR-070, ADR-0068): 상위 기록 + 이 기기의 기록
    [System.Serializable]
    public class RankingList
    {
        public int total;
        public RankingRecord[] top = new RankingRecord[0];
        public RankingRecord me; // 없으면 null 이거나 rank 0

        public bool HasMe => me != null && me.rank > 0;
    }
}
