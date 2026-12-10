namespace CafeTime.Core
{
    // SFR-073: 엔딩 판정과 스토리 진입 상태
    public static class Endings
    {
        public static EndingType Pending { get; set; }
            = EndingType.BarelyKept;

        public static bool StoryRequested { get; set; }

        public static EndingType Decide(
            SaveData save,
            GameBalance balance)
        {
            int profit = balance.FinalProfit(save); // 장비 가치 포함 (ADR-0075)

            if (profit >= balance.Ending04Profit &&
                save.reputation >= balance.Ending04Reputation)
            {
                return EndingType.BelovedCafe;
            }

            if (profit >= balance.Ending03Profit &&
                save.reputation >= balance.Ending03Reputation)
            {
                return EndingType.Settled;
            }

            return EndingType.BarelyKept;
        }
    }
}
