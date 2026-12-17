using System.Collections.Generic;
using System.Linq;
using CafeTime.Core;
using UnityEngine;

namespace CafeTime.Cafe
{
    // 영업 중 진상 손님 이벤트 (SFR-009 DAY 8, ADR-0058)
    //  1. 진상 손님은 혼자 와서 평소처럼 주문하고 테이블에서 음료를 받는다 (ADR-0077) (입장·동선은 CustomerManager)
    //  2. 조금 마신 뒤 대화창으로 불만을 말한다. 불만은 대접한 결과로 정한다: 맛(등급·메뉴) → 대기 시간 → 그 밖에는 옵션 트집
    //  3. 플레이어가 대응을 고른다
    //     - 다시 만들기: 주문한 메뉴가 0원 주문으로 다시 들어온다. 테이블로 다시 가져다주면 결과에 따라 평판이 오르거나 내린다
    //     - 사과하기: 결제 금액을 돌려주고 평판이 조금 내린다. 손님은 마저 마시고 간다
    //     - 거절하기: 손님이 바로 떠난다. 손님 말이 맞았으면 평판이 크게, 억지였으면 조금 내린다
    //  평판 변동은 그날 정산에 더하고(SFR-072), 고른 대응은 SaveData.choices 에 남긴다(SFR-071)
    // CustomerManager 가 오늘 이벤트가 있을 때 붙인다 (씬 오브젝트가 필요 없음)
    public class ComplaintManager : MonoBehaviour
    {
        public const string Remake = "remake";
        public const string Apologize = "apologize";
        public const string Refuse = "refuse";
        const string ReasonSuffix = "_reason"; // taste / wait / option
        const string ResultSuffix = "_result"; // 다시 만들기 결과: success / fail / expired

        const string Speaker = "까다로운 손님";

        ComplaintEvent ev;
        Sprite portrait;
        EventDialog dialog;
        CustomerManager customers;
        ComplaintReason reason;

        static DayResult Result => DayResult.Today;
        static SaveData Save => SaveSystem.Current;

        public void Init(ComplaintEvent complaint, Sprite face, CustomerManager owner)
        {
            ev = complaint;
            portrait = face;
            customers = owner;
            // 단체 주문·인플루언서가 쓰는 대화창을 찾아 쓴다
            dialog = FindAnyObjectByType<EventDialog>(FindObjectsInactive.Include);
        }

        // 조금 마셨으면 불만을 말할 때. 다른 대화 중이면 끝난 뒤에
        public bool ShouldRaise(CustomerParty party) =>
            party.Complaint == ev && !party.ComplaintRaised && !EventDialog.IsShowing
            && party.StayLeft <= party.StayTotal * (1f - ev.complainAfter);

        // ───────── 불만·선택 ─────────

        public void Raise(CustomerParty party)
        {
            party.ComplaintRaised = true;
            if (dialog == null)
            {
                Debug.LogWarning("EventDialog 가 없어 진상 손님 이벤트를 건너뜁니다.");
                return;
            }
            reason = DecideReason(party);
            Save.SetChoice(ev.choiceId + ReasonSuffix, reason.ToString().ToLowerInvariant());
            dialog.ShowThreeChoices(DailyEvent.Complaint, Speaker, portrait, ComplaintLines(party), choice => Choose(party, choice));
        }

        ComplaintReason DecideReason(CustomerParty party)
        {
            var served = party.Served ?? new List<HeldItem>();
            var drinks = party.Wanted.Where(l => !l.Menu.IsDessert).ToList();
            bool wrong = CustomerParty.MatchScore(drinks, served) < 100f
                         || served.Any(i => !(i is DessertItem) && i.Grade != DrinkGrade.Perfect);
            if (wrong) return ComplaintReason.Taste;
            float servePatience = GameBalance.Instance.Difficulty(Save.day).servePatience;
            if (servePatience > 0f && party.WaitedSeconds >= servePatience * ev.slowServeRatio) return ComplaintReason.Wait;
            return ComplaintReason.Option;
        }

        List<string> ComplaintLines(CustomerParty party)
        {
            var line = party.Wanted.FirstOrDefault(l => !l.Menu.IsDessert);
            string menu = line == null ? "음료" : MenuText(line);
            switch (reason)
            {
                case ComplaintReason.Taste:
                    return new List<string>
                    {
                        "저기요, 사장님! 이거 맛이 왜 이래요?",
                        $"제가 시킨 {menu} 맞아요? 제가 아는 맛이랑 완전 다른데요.",
                        "이걸 돈 받고 파시는 거예요? 어떻게 하실 거예요?",
                    };
                case ComplaintReason.Wait:
                    return new List<string>
                    {
                        "사장님, 음료 하나 받는 데 얼마나 걸린 줄 아세요?",
                        $"{menu} 한 잔에 이렇게 오래 기다릴 줄 알았으면 안 왔죠. 다 식었잖아요.",
                        "이건 그냥 넘어갈 수 없겠는데요. 어떻게 하실 거예요?",
                    };
                default:
                    string nitpick = line == null || line.Temperature != Temperature.Hot
                        ? "얼음을 이렇게 많이 넣으면 금방 싱거워지잖아요. 얼음은 반만 넣어 달라고 했어야 했나?"
                        : "너무 뜨거워서 한 모금도 못 마시겠네요. 미지근하게 해 달라는 말을 꼭 해야 알아요?";
                    return new List<string>
                    {
                        "음... 사장님, 잠깐만요.",
                        $"{menu}, 맛은 그럭저럭인데요. {nitpick}",
                        "이런 건 손님이 말 안 해도 알아서 해 주셔야죠. 어떻게 하실 거예요?",
                    };
            }
        }

        // 대사용 메뉴 이름: "아이스 바닐라라떼" (온도 고정 메뉴는 온도를 붙이지 않음)
        static string MenuText(OrderLine line) =>
            line.Temperature == Temperature.None || line.Menu.OnlyTemperature != Temperature.None
                ? line.Menu.DisplayName
                : $"{(line.Temperature == Temperature.Hot ? "따뜻한" : "아이스")} {line.Menu.DisplayName}";

        // 0 다시 만들기, 1 사과하기, 2 거절하기 → 손님 답 대사
        string Choose(CustomerParty party, int choice)
        {
            bool justified = reason != ComplaintReason.Option;
            switch (choice)
            {
                case 0:
                    Save.SetChoice(ev.choiceId, Remake);
                    StartRemake(party);
                    return "흠, 그럼 이번엔 제대로 해 주세요. 자리에서 기다릴게요.";
                case 1:
                    Save.SetChoice(ev.choiceId, Apologize);
                    Save.money -= party.Paid;
                    Result.revenue -= party.Paid;
                    AddReputation(ev.apologizeReputation);
                    return party.Paid > 0
                        ? $"{party.Paid:N0}원은 돌려받을게요. 다음부턴 신경 좀 써 주세요."
                        : "말이라도 그렇게 하시니 넘어갈게요. 다음부턴 신경 좀 써 주세요.";
                default:
                    Save.SetChoice(ev.choiceId, Refuse);
                    AddReputation(justified ? ev.refuseJustifiedReputation : ev.refuseUnjustReputation);
                    customers.SendAway(party);
                    return justified
                        ? "뭐라고요? 이런 가게는 처음 보네요. 리뷰에 그대로 쓸 거예요!"
                        : "참 나, 손님을 이렇게 대하다니... 다시는 안 와요!";
            }
        }

        // 주문한 메뉴를 0원 주문으로 다시 등록하고, 손님은 앉아서 다시 기다린다
        void StartRemake(CustomerParty party)
        {
            var lines = party.Wanted.Where(l => !l.Menu.IsDessert)
                .Select(l => l.Copy()).ToList();
            party.Remaking = true;
            party.Order = OrderBoard.Instance.Register(lines, 0, party);
            customers.WaitForRemake(party, ev.remakePatience);
        }

        // ───────── 다시 만든 음료 ─────────

        // 테이블에서 다시 받음 (CustomerManager.Serve). 주문한 메뉴를 완벽·좋음 등급으로 받으면 성공
        public void FinishRemake(CustomerParty party, IReadOnlyList<HeldItem> items)
        {
            party.Remaking = false;
            bool success = RemadeWell(party.Wanted, items);
            AddReputation(success ? ev.remakeSuccessReputation : ev.remakeFailReputation);
            Save.SetChoice(ev.choiceId + ResultSuffix, success ? "success" : "fail");
            if (dialog == null) return;
            dialog.Show(DailyEvent.Complaint, Speaker, portrait, success
                ? new List<string> { "...음, 이번 건 괜찮네요.", "처음부터 이렇게 해 주셨으면 좋았잖아요. 잘 마실게요." }
                : new List<string> { "다시 만들어 준 게 이거예요?", "됐어요. 그냥 마시고 갈게요. 기대한 제가 잘못이죠." }, null);
        }

        // 주문한 음료를 빠짐없이, 다른 음료 없이, 모두 완벽·좋음 등급으로 받았는지
        static bool RemadeWell(IEnumerable<OrderLine> wanted, IReadOnlyList<HeldItem> items)
        {
            var remaining = wanted.Where(l => !l.Menu.IsDessert)
                .SelectMany(l => Enumerable.Repeat((l.Menu, l.Temperature), l.Quantity)).ToList();
            foreach (var item in items)
            {
                int index = remaining.FindIndex(w => w.Menu == item.Menu && w.Temperature == item.Temperature);
                if (index < 0 || (item.Grade != DrinkGrade.Perfect && item.Grade != DrinkGrade.Good)) return false;
                remaining.RemoveAt(index);
            }
            return remaining.Count == 0;
        }

        // 다시 만든 음료를 기다리다 떠남 (인내심이 다함, 영업 종료). 손님 이탈 감점은 CustomerManager 가 준다
        public void RemakeExpired(CustomerParty party)
        {
            party.Remaking = false;
            AddReputation(ev.remakeFailReputation);
            Save.SetChoice(ev.choiceId + ResultSuffix, "expired");
        }

        static void AddReputation(float change) => Result.eventReputationChange += change; // 오늘 정산 평판에 더함 (SFR-072)
    }
}
