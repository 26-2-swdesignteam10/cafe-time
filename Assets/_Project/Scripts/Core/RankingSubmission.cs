namespace CafeTime.Core
{
    // POST /api/rankings 요청 (SFR-069, ADR-0068)
    [System.Serializable]
    public class RankingSubmission
    {
        public string deviceId;
        public string nickname;
        public int profit;
        public string ending;
        public float reputation;
    }
}
