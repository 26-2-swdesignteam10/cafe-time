using System;
using System.Text;
using UnityEngine;
using UnityEngine.Networking;

namespace CafeTime.Core
{
    // 랭킹 서버 통신 (SFR-069, 070, ADR-0068). 서버 주소는 GameBalance.RankingServerUrl.
    // 기기는 처음 실행 때 만든 무작위 ID(PlayerPrefs)로 구분하고, 기기마다 최고 기록 한 줄만 서버에 남는다.
    // 등록은 먼저 PlayerPrefs 에 맡겨 두고 보내서, 서버가 꺼져 있었으면 다음에 시작 화면에서 다시 보낸다
    public static class RankingApi
    {
        const string DeviceIdKey = "CafeTime.DeviceId";
        const string PendingKey = "CafeTime.PendingRanking";
        const int TimeoutSeconds = 60; // Render 무료 서버는 쉬다가 첫 요청에 깨어나는 데 30~50초 걸린다 (ADR-0069)

        public static string DeviceId
        {
            get
            {
                var id = PlayerPrefs.GetString(DeviceIdKey, "");
                if (string.IsNullOrEmpty(id))
                {
                    id = Guid.NewGuid().ToString("N");
                    PlayerPrefs.SetString(DeviceIdKey, id);
                    PlayerPrefs.Save();
                }
                return id;
            }
        }

        static string BaseUrl => GameBalance.Instance != null ? GameBalance.Instance.RankingServerUrl : "https://cafetime-ranking.onrender.com";

        // 시작 화면에서 미리 서버를 깨워 둔다. 랭킹 창을 열 때 기다리는 시간을 줄이려는 것이라 결과는 보지 않는다
        public static void WakeUp()
        {
            var request = UnityWebRequest.Get($"{BaseUrl}/api/health");
            request.timeout = TimeoutSeconds;
            request.SendWebRequest().completed += _ => request.Dispose();
        }

        // 상위 limit 명과 이 기기의 기록. 실패하면 onError(사유)
        public static void Fetch(int limit, Action<RankingList> onDone, Action<string> onError)
        {
            var request = UnityWebRequest.Get($"{BaseUrl}/api/rankings?limit={limit}&deviceId={DeviceId}");
            request.timeout = TimeoutSeconds;
            request.SendWebRequest().completed += _ =>
            {
                if (request.result == UnityWebRequest.Result.Success)
                {
                    RankingList list = null;
                    try { list = JsonUtility.FromJson<RankingList>(request.downloadHandler.text); }
                    catch (ArgumentException) { }
                    if (list != null) onDone(list);
                    else onError("응답을 읽을 수 없음");
                }
                else onError(request.error);
                request.Dispose();
            };
        }

        // 엔딩 기록 등록: 맡겨 두고 바로 보낸다
        public static void Submit(RankingSubmission submission)
        {
            submission.deviceId = DeviceId;
            PlayerPrefs.SetString(PendingKey, JsonUtility.ToJson(submission));
            PlayerPrefs.Save();
            SubmitPending();
        }

        // 맡겨 둔 기록이 있으면 보낸다. 성공하거나 서버가 받을 수 없는 기록(400)이면 지우고, 연결 실패·서버 오류면 남겨 둔다
        public static void SubmitPending()
        {
            var json = PlayerPrefs.GetString(PendingKey, "");
            if (string.IsNullOrEmpty(json)) return;
            var request = new UnityWebRequest($"{BaseUrl}/api/rankings", UnityWebRequest.kHttpVerbPOST)
            {
                uploadHandler = new UploadHandlerRaw(Encoding.UTF8.GetBytes(json)),
                downloadHandler = new DownloadHandlerBuffer(),
                timeout = TimeoutSeconds,
            };
            request.SetRequestHeader("Content-Type", "application/json");
            request.SendWebRequest().completed += _ =>
            {
                long code = request.responseCode;
                if (request.result == UnityWebRequest.Result.Success || code == 400)
                {
                    if (code == 400) Debug.LogWarning($"랭킹 서버가 기록을 거절했습니다: {request.downloadHandler.text}");
                    PlayerPrefs.DeleteKey(PendingKey);
                    PlayerPrefs.Save();
                }
                else Debug.Log($"랭킹 등록 실패, 다음에 다시 보냅니다: {request.error}");
                request.Dispose();
            };
        }
    }
}
