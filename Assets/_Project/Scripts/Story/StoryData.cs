using CafeTime.Core;
using System;

namespace CafeTime.Story
{
    public static class StoryData
    {
        // SFR-007, SFR-009: DAY별 메인 스토리 및 장면 배경
        // SFR-008: 대사별 초상화 및 선택지 설정
        public static (
            string speaker,
            string text,
            string backgroundId,
            string portraitId,
            string choiceId
        )[] GetLines(int day)
        {
            switch (day)
            {
                // DAY 1: 프롤로그
                case 1:
                    return new (string, string, string, string, string)[]
                    {
                        ("주인공", "드디어 퇴직금으로 카페를 열었다.", "CafeOutside", "Main_Default", ""),
                        ("뉴스", "해외 전쟁의 영향으로 주식시장이 급격히 하락하고 있습니다.", "News", "", ""),
                        ("주인공", "뭐? 하필 지금 주식이 폭락한다고?", "CafeOutside", "Main_Embarrassed", ""),
                        ("주인공", "지금 팔면 손해가 너무 큰데...", "", "Main_Worried", ""),
                        ("뉴스", "전문가들은 앞으로 약 15일이 중요한 고비가 될 것으로 전망하고 있습니다.", "News", "", ""),
                        ("주인공", "건물주에게 매일 임대료를 내기로 했으니까...", "CafeOutside", "Main_Worried", ""),
                        ("주인공", "좋아. 15일 동안 카페 운영으로 버텨보자.", "", "Main_Determined", "")
                    };

                // DAY 2: 첫 영업을 마친 후
                case 2:
                    return new (string, string, string, string, string)[]
                    {
                        ("주인공", "하... 첫날부터 이렇게 정신없을 줄은 몰랐네.", "CafeInside", "Main_Worried", ""),
                        ("주인공", "그래도 임대료는 냈고.", "", "Main_Default", ""),
                        ("주인공", "재료도 생각보다 많이 썼네. 발주도 신경 써야겠다.", "", "Main_Worried", ""),
                        ("주인공", "앞으로 14일... 일단 내일도 열어보자.", "", "Main_Determined", "")
                    };

                // DAY 5: 자금 압박
                case 5:
                    return new (string, string, string, string, string)[]
                    {
                        ("주인공", "어디 보자... 오늘도 장부부터 확인해야겠네.", "CafeInside", "Main_Default", ""),
                        ("주인공", "임대료에 재료비까지... 생각보다 돈이 빠르게 줄고 있어.", "", "Main_Worried", ""),
                        ("주인공", "분명 손님도 꽤 받았는데, 남는 돈은 왜 이렇게 적은 거야?", "", "Main_Embarrassed", ""),
                        ("뉴스", "해외 정세의 불확실성이 이어지며 주식시장의 변동성이 계속되고 있습니다.", "News2", "", ""),
                        ("주인공", "아직 주식도 회복될 기미가 없네.", "CafeInside", "Main_Worried", ""),
                        ("주인공", "지금 팔자니 손해가 크고, 임대료는 매일 내야 하고...", "", "Main_Worried", ""),
                        ("주인공", "가만히 걱정만 하고 있을 수는 없어.", "", "Main_Default", ""),
                        ("주인공", "오늘은 손님 한 명 한 명에게 더 신경 써보자!", "", "Main_Happy", "")
                    };

                // DAY 9: 익숙한 얼굴들
                case 9:
                    return new (string, string, string, string, string)[]
                    {
                        ("단골 손님", "사장님! 오늘도 저번에 마셨던 걸로 부탁드려요.", "CafeOutside", "", ""),
                        ("주인공", "아, 아이스 바닐라라떼 맞으시죠?", "", "Main_Default", ""),
                        ("단골 손님", "맞아요! 이제 제가 뭘 마시는지 기억하시네요?", "", "", ""),
                        ("주인공", "자주 찾아주시니까 저도 모르게 외웠어요.", "", "Main_Happy", ""),
                        ("단골 손님", "여기는 올 때마다 마음이 편해요. 오래오래 열어주세요!", "", "", ""),
                        ("주인공", "오래오래라...", "", "Main_Default", ""),
                        ("주인공", "사실 난 15일만 어떻게든 버텨보려고 했는데.", "", "Main_Worried", ""),
                        ("주인공", "이렇게 찾아주는 손님들이 있다는 게 꽤 기쁘네.", "", "Main_Default", ""),
                        ("주인공", "내일도 맛있는 커피를 준비해야겠다.", "", "Main_Happy", "")
                    };

                // DAY 12: 카페에 대한 애착
                case 12:
                    return new (string, string, string, string, string)[]
                    {
                        ("주인공", "벌써 12일째라니. 시간이 참 빠르네.", "CafeOutside", "Main_Default", ""),
                        ("주인공", "처음에는 그저 15일 동안 임대료만 내면서 버틸 생각이었는데...", "CafeOutside", "Main_Worried", ""),
                        ("주인공", "요즘은 가게 문을 열기도 전에 손님들 얼굴이 떠올라.", "", "Main_Default", ""),
                        ("주인공", "내가 만든 커피를 마시고 웃던 사람들, 매일 같은 자리에 앉는 단골들...", "", "Main_Default", ""),
                        ("주인공", "어느새 이 카페가 내 일상의 일부가 됐구나.", "CafeInside", "Main_Happy", ""),
                        ("주인공", "15일이 끝나면 이곳은 어떻게 되는 걸까?", "", "Main_Worried", ""),
                        ("주인공", "이제는 단순히 돈 때문에 지키고 싶은 게 아니야.", "", "Main_Determined", ""),
                        ("주인공", "가능하다면 앞으로도 계속 이 카페의 문을 열고 싶어.", "", "Main_Happy", "")
                    };

                // DAY 14: 전쟁 협상 및 주식 회복 소식
                case 14:
                    return new (string, string, string, string, string)[]
                    {
                        ("뉴스", "해외 전쟁 당사국들이 협상에 나서면서 시장의 불안이 다소 완화되고 있습니다.", "News3", "", ""),
                        ("뉴스", "이에 따라 주식시장도 점차 회복세를 보이고 있습니다.", "", "", ""),
                        ("주인공", "뭐? 드디어 협상이 시작됐다고?", "CafeInside", "Main_Embarrassed", ""),
                        ("주인공", "기다리던 소식이 드디어 들려오네.", "", "Main_Default", ""),
                        ("주인공", "조금만 더 기다리면 주식도 회복될 수 있을까?", "", "Main_Worried", ""),
                        ("주인공", "그동안 이 날만 기다렸는데... 이상하게 마음이 복잡하네.", "", "Main_Worried", ""),
                        ("주인공", "처음에는 돈을 지키기 위해 카페를 운영했지만, 지금은 달라.", "", "Main_Default", ""),
                        ("주인공", "손님들과 함께했던 이 공간을 쉽게 포기하고 싶지 않아.", "", "Main_Determined", ""),
                        ("주인공", "좋아. 마지막 날까지 제대로 해보자!", "", "Main_Happy", "")
                    };

                // DAY 15: 마지막 하루
                case 15:
                    return new (string, string, string, string, string)[]
                    {
                        ("주인공", "드디어 15일째 아침이 밝았네.", "CafeOutside", "Main_Default", ""),
                        ("주인공", "처음에는 이 날이 오기만을 기다렸는데...", "", "Main_Worried", ""),
                        ("주인공", "막상 마지막 날이라고 생각하니까 기분이 묘해.", "", "Main_Default", ""),
                        ("주인공", "임대료 때문에 걱정하고, 재료가 떨어져서 당황하고...", "CafeOutside", "Main_Embarrassed", ""),
                        ("주인공", "그래도 내 커피를 좋아해 주는 손님들을 만났어.", "", "Main_Default", ""),
                        ("주인공", "15일 전의 나는 이 카페가 이렇게 소중해질 줄 몰랐겠지.", "", "Main_Happy", ""),
                        ("주인공", "오늘 영업이 어떻게 끝날지는 아직 모르겠어.", "", "Main_Worried", ""),
                        ("주인공", "하지만 후회는 남기고 싶지 않아.", "", "Main_Determined", ""),
                        ("주인공", "자, 마지막 날 영업도 힘내서 시작해보자!", "", "Main_Happy", "")
                    };

                // DAY 3, 4, 6, 7, 8, 10, 11, 13:
                // 메인 스토리 없음. 영업 또는 인게임 이벤트 진행
                default:
                    return Array.Empty<(
                        string speaker,
                        string text,
                        string backgroundId,
                        string portraitId,
                        string choiceId
                    )>();
            }
        }

        // SFR-009: 해당 DAY에 메인 스토리가 있는지 확인
        public static bool HasStory(int day)
        {
            return GetLines(day).Length > 0;
        }

        // SFR-073: 엔딩 종류에 맞는 후일담 반환
        public static (
            string speaker,
            string text,
            string backgroundId,
            string portraitId,
            string choiceId
        )[] GetEndingLines(EndingType ending)
        {
            switch (ending)
            {
                case EndingType.ClosedCafe:
                    return GetClosedCafeEndingLines();

                case EndingType.BarelyKept:
                    return GetBarelyKeptEndingLines();

                case EndingType.Settled:
                    return GetSettledEndingLines();

                case EndingType.BelovedCafe:
                    return GetBelovedCafeEndingLines();

                default:
                    return Array.Empty<(
                        string,
                        string,
                        string,
                        string,
                        string
                    )>();
            }
        }

        // SFR-073: 닫힌 카페 엔딩 후일담
        public static (
            string speaker,
            string text,
            string backgroundId,
            string portraitId,
            string choiceId
        )[] GetClosedCafeEndingLines()
        {
            return new (string, string, string, string, string)[]
            {
        (
            "나레이션",
            "하루를 마친 정산표에는, 내일의 임대료를 낼 돈조차 남아 있지 않았다.",
            "ClosedCafe",
            "",
            ""
        ),
        (
            "나레이션",
            "어떻게든 버텨보려던 작은 카페는 그렇게 문을 닫았다.",
            "",
            "",
            ""
        ),
        (
            "주인공",
            "…결국 이렇게 되는구나.",
            "",
            "Main_Worried",
            ""
        ),
        (
            "주인공",
            "손님이 조금만 더 왔으면, 내가 조금만 더 잘했으면 달라졌을까.",
            "",
            "Main_Worried",
            ""
        ),
        (
            "주인공",
            "가게 열 생각에 신나서 컵부터 골랐는데. 이제 이걸 다 어디에 두지.",
            "",
            "Main_Worried",
            ""
        ),
        (
            "주인공",
            "보증금을 돌려받고, 남은 돈을 계산하고… 다시 일자리도 알아봐야겠네.",
            "",
            "Main_Worried",
            ""
        ),
        (
            "주인공",
            "어디서부터 시작해야 하지.",
            "",
            "Main_Worried",
            ""
        ),
        (
            "나레이션",
            "대답해 줄 사람은 없었다. 나는 한참 동안 계산대 앞에 서 있다가, 마지막으로 가게의 불을 껐다.",
            "",
            "",
            ""
        )
            };
        }

        // SFR-073: 가까스로 지킨 꿈 엔딩 후일담
        public static (
            string speaker,
            string text,
            string backgroundId,
            string portraitId,
            string choiceId
        )[] GetBarelyKeptEndingLines()
        {
            return new (string, string, string, string, string)[]
            {
        (
            "나레이션",
            "마지막 날의 임대료를 내고 나니, 통장에는 얼마 남지 않았다.",
            "CafeInside",
            "",
            ""
        ),
        (
            "주인공",
            "…냈다. 오늘 것까지 전부.",
            "",
            "Main_Worried",
            ""
        ),
        (
            "주인공",
            "15일만 버티면 어떻게든 될 줄 알았는데. 내일 임대료는 또 내일 벌어야겠네.",
            "",
            "Main_Worried",
            ""
        ),
        (
            "나레이션",
            "주인공은 정산표를 접어두고, 싱크대에 남은 마지막 컵을 씻었다.",
            "",
            "",
            ""
        ),
        (
            "주인공",
            "이 컵, 처음엔 손님 앞에 내려놓는 것도 어색했는데.",
            "",
            "Main_Default",
            ""
        ),
        (
            "주인공",
            "요즘은 문 열리는 소리만 들어도 누가 왔는지 알 것 같고.",
            "",
            "Main_Happy",
            ""
        ),
        (
            "주인공",
            "…내일은 조금 일찍 나와야겠다. 늘 먼저 오는 손님이 있으니까.",
            "",
            "Main_Determined",
            ""
        ),
        (
            "나레이션",
            "주인공은 깨끗한 컵을 선반에 올렸다. 그리고 내일 아침 바로 꺼낼 수 있도록, OPEN 팻말을 문 옆에 걸어두었다.",
            "",
            "",
            ""
        )
            };
        }

        // SFR-073: 자리를 잡은 카페 엔딩 후일담
        public static (
            string speaker,
            string text,
            string backgroundId,
            string portraitId,
            string choiceId
        )[] GetSettledEndingLines()
        {
            return new (string, string, string, string, string)[]
            {
        (
            "나레이션",
            "마지막 날의 정산을 마치고도, 장부에는 앞으로의 영업을 준비할 여유가 남아 있었다.",
            "CafeInside",
            "",
            ""
        ),
        (
            "주인공",
            "임대료도 냈고, 나갈 돈도 정리했고… 이 정도면 꽤 괜찮네.",
            "",
            "Main_Happy",
            ""
        ),
        (
            "주인공",
            "처음에는 주식이 회복될 때까지만 버틸 생각이었는데.",
            "",
            "Main_Default",
            ""
        ),
        (
            "나레이션",
            "주인공은 장부 옆에 새 종이를 펼쳤다. 이번에는 밀린 지출 대신, 가게에서 바꾸고 싶은 것들을 적었다.",
            "",
            "",
            ""
        ),
        (
            "주인공",
            "창가 의자는 조금 더 편한 걸로 바꾸고. 늘 오시는 손님께 새 메뉴도 한번 여쭤봐야겠다.",
            "",
            "Main_Happy",
            ""
        ),
        (
            "주인공",
            "아, 내일 쓸 컵부터 정리해야지. 아침엔 정신없으니까.",
            "",
            "Main_Default",
            ""
        ),
        (
            "주인공",
            "…이제 누가 시키지 않아도 내일 장사부터 생각하네.",
            "",
            "Main_Happy",
            ""
        ),
        (
            "나레이션",
            "종이 위에 적을 일이 하나씩 늘어났다. 카페는 더 이상 잠시 버티는 곳이 아니었다.",
            "",
            "",
            ""
        )
            };
        }

        // SFR-073: 모두가 사랑하는 카페 엔딩 후일담
        public static (
            string speaker,
            string text,
            string backgroundId,
            string portraitId,
            string choiceId
        )[] GetBelovedCafeEndingLines()
        {
            return new (string, string, string, string, string)[]
            {
        (
            "나레이션",
            "마지막 날의 영업을 마쳤지만, 손님들이 남긴 인사로 가게는 한동안 떠들썩했다.",
            "CafeInside",
            "",
            ""
        ),
        (
            "단골 손님",
            "사장님, 내일 친구랑 같이 와도 되죠? 여기 커피 꼭 마셔보라고 했거든요.",
            "",
            "",
            ""
        ),
        (
            "주인공",
            "물론이죠. 좋아하시는 자리도 비워둘게요.",
            "",
            "Main_Happy",
            ""
        ),
        (
            "단골 손님",
            "처음에는 커피 때문에 왔는데, 이제는 여기 안 들르면 하루가 허전해요.",
            "",
            "",
            ""
        ),
        (
            "나레이션",
            "손님을 배웅하고 돌아온 계산대에는 작은 메모가 놓여 있었다.",
            "",
            "",
            ""
        ),
        (
            "나레이션",
            "‘오늘도 잘 마셨어요. 내일 또 올게요!’",
            "",
            "",
            ""
        ),
        (
            "주인공",
            "처음에는 내 돈을 지키려고 시작한 일이었는데.",
            "",
            "Main_Default",
            ""
        ),
        (
            "주인공",
            "이제는 기다리는 사람이 생겼네. 나도, 손님들도.",
            "",
            "Main_Happy",
            ""
        ),
        (
            "주인공",
            "내일도 맛있게 준비해둘게요.",
            "",
            "Main_Determined",
            ""
        ),
        (
            "나레이션",
            "주인공은 메모를 계산대 안쪽에 붙였다. 작은 카페에는 내일도 찾아올 사람들의 자리가 있었다.",
            "",
            "",
            ""
        )
            };
        }
    }
}
