using System.Collections.Generic;

namespace CafeTime.Core
{
    // 오늘의 랜덤 이벤트 고르기 (SFR-009, ADR-0080): DAY 3 부터 보스 날(5·10·15)을 빼고 매일 하나. 구간이 바뀔 때마다 후보가 늘고,
    // 바로 전 이벤트는 다시 나오지 않는다. 단골 보스는 한 게임에 한 번은 나온다. 저장 데이터의 eventSeed 로 정하므로 같은 DAY 를 다시 시작해도 같은 이벤트다
    public static class DailyEvents
    {
        const int FirstDay = 3;
        const int LastRegularBossDay = 14; // 이때까지 단골 보스가 안 나왔으면 이 날 나온다 (ADR-0084)

        public static DailyEvent Today =>
            SaveSystem.Current == null ? DailyEvent.None : For(SaveSystem.Current.eventSeed, SaveSystem.Current.day);

        public static bool IsBossDay(int day) => day % 5 == 0;

        public static DailyEvent For(int seed, int day)
        {
            if (day < FirstDay || IsBossDay(day)) return DailyEvent.None;
            var last = DailyEvent.None;
            bool bossCame = false;
            for (int d = FirstDay; d <= day; d++)
            {
                if (IsBossDay(d)) continue;
                var pool = Pool(d);
                pool.Remove(last);
                last = d == LastRegularBossDay && !bossCame
                    ? DailyEvent.RegularBoss
                    : pool[(int)(Hash(seed, d) % (uint)pool.Count)];
                bossCame |= last == DailyEvent.RegularBoss;
            }
            return last;
        }

        static List<DailyEvent> Pool(int day)
        {
            var pool = new List<DailyEvent> { DailyEvent.Influencer, DailyEvent.Complaint };
            if (day > 5) pool.AddRange(new[] { DailyEvent.GroupOrder, DailyEvent.LunchRush });
            if (day > 10) pool.Add(DailyEvent.RegularBoss);
            return pool;
        }

        static uint Hash(int seed, int day)
        {
            unchecked
            {
                uint h = (uint)seed * 73856093u ^ (uint)day * 19349663u;
                h = (h ^ (h >> 13)) * 0x5bd1e995u;
                return h ^ (h >> 15);
            }
        }
    }
}
