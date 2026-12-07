using System.Collections.Generic;
using CafeTime.Core;
using UnityEngine;

namespace CafeTime.Title
{
    // 랭킹 팝업 내용 (SFR-070, ADR-0068): 열 때마다 서버에서 상위 기록과 내 기록을 받아 보여 준다.
    // 1~3위는 시상대 카드, 4위부터 스크롤 목록. 상태: 불러오는 중 → 순위표 / 기록 없음 / 서버 연결 실패
    public class RankingBoard : MonoBehaviour
    {
        [SerializeField] int limit = 50;
        [SerializeField] GameObject loading;
        [SerializeField] GameObject empty;
        [SerializeField] GameObject serverError;
        [SerializeField] GameObject list;               // 시상대 + 머리줄 + 스크롤 목록을 묶은 순위표
        [Tooltip("1·2·3위 시상대 카드")]
        [SerializeField] RankingRowView[] podium;
        [SerializeField] RectTransform content;         // 스크롤 안쪽, 줄을 세로로 쌓는다
        [SerializeField] RankingRowView rowTemplate;    // 비활성 원본 줄
        [SerializeField] RankingRowView myRow;          // 아래 고정된 내 기록 줄
        [SerializeField] GameObject noMyRecord;         // 내 기록이 없을 때 안내
        [Tooltip("1·2·3위 메달")]
        [SerializeField] Sprite[] medals;
        [Tooltip("엔딩 배지: 가까스로 지킨 꿈 · 자리를 잡은 카페 · 모두가 사랑하는 카페")]
        [SerializeField] Sprite[] endingIcons;

        readonly List<RankingRowView> rows = new List<RankingRowView>();
        int requestId; // 창을 닫았다 다시 열면 이전 응답은 버린다

        void OnEnable()
        {
            ShowState(loading);
            myRow.gameObject.SetActive(false);
            noMyRecord.SetActive(false);
            int id = ++requestId;
            RankingApi.Fetch(limit,
                result => { if (id == requestId && this != null && isActiveAndEnabled) Show(result); },
                error =>
                {
                    if (id != requestId || this == null || !isActiveAndEnabled) return;
                    Debug.Log($"랭킹을 불러오지 못했습니다: {error}");
                    ShowState(serverError);
                });
        }

        void OnDisable() => requestId++;

        void Show(RankingList result)
        {
            var top = result.top ?? new RankingRecord[0];
            ShowState(top.Length > 0 ? list : empty);

            for (int i = 0; i < podium.Length; i++)
            {
                bool used = i < top.Length;
                podium[i].gameObject.SetActive(used);
                if (used) Show(podium[i], top[i]);
            }

            int listCount = Mathf.Max(0, top.Length - podium.Length);
            while (rows.Count < listCount)
                rows.Add(Instantiate(rowTemplate, content));
            for (int i = 0; i < rows.Count; i++)
            {
                bool used = i < listCount;
                rows[i].gameObject.SetActive(used);
                if (used) Show(rows[i], top[podium.Length + i]);
            }

            myRow.gameObject.SetActive(result.HasMe);
            noMyRecord.SetActive(!result.HasMe);
            if (result.HasMe) Show(myRow, result.me);
        }

        void Show(RankingRowView view, RankingRecord record) => view.Show(record, Medal(record.rank), EndingIcon(record.ending));

        Sprite EndingIcon(string ending)
        {
            if (!System.Enum.TryParse(ending, out EndingType type)) return null;
            int index = (int)type - (int)EndingType.BarelyKept; // 닫힌 카페는 랭킹에 없다
            return index >= 0 && index < endingIcons.Length ? endingIcons[index] : null;
        }

        Sprite Medal(int rank) => rank >= 1 && rank <= medals.Length ? medals[rank - 1] : null;

        void ShowState(GameObject active)
        {
            loading.SetActive(active == loading);
            empty.SetActive(active == empty);
            serverError.SetActive(active == serverError);
            list.SetActive(active == list);
        }
    }
}
