# ADR-0068: 랭킹은 직접 만든 Node 서버에 엔딩 최종 수익을 기기별 최고 기록으로 올린다

- 상태: 제안
- 날짜: 2026-12-03
- 관련 명세: SFR-069, SFR-070

## 맥락

시작 화면 '랭킹' 팝업은 "랭킹 서버에 연결할 수 없습니다." 안내만 있었다 (ADR-0014 에서 서버를 범위 밖으로 뺐다).
사용자 요청(2026-12-03): "랭킹서버도 이제 구현할 필요가 있어". 질문으로 확인한 사용자 선택은 다음과 같다.

- 서버: 외부 서비스가 아니라 직접 만든 서버, 우선 내 PC 에서 실행
- 점수: 엔딩 최종 수익
- 보는 곳: 시작 화면 '랭킹' 버튼
- 사람 구분: 기기 ID + 닉네임 (기기마다 최고 기록 한 줄, 닉네임 중복 허용)
- 표시: 상위 50명 스크롤 + 내 순위

## 결정

1. 서버는 저장소의 `server/` 폴더에 둔다. Node 24 이상 기본 모듈만 쓴다 (`node:http`, `node:sqlite`, 테스트는 `node:test`). 설치할 패키지가 없다.
   - `GET /api/health`
   - `GET /api/rankings?limit=50&deviceId=…` → `{ total, top[], me }` (`me` 는 이 기기의 기록, 없으면 null)
   - `POST /api/rankings` `{ deviceId, nickname, profit, ending, reputation }` → 이 기기의 기존 기록보다 높을 때만 바꾼다
   - 정렬: 수익 내림차순, 같으면 먼저 달성한 기록이 위. 기록은 `server/data/ranking.db` (SQLite, git 제외)
   - 입력 검사(닉네임 1~10자, 수익 범위, 엔딩 이름, 기기 ID 형식), 요청 본문 4KB 제한, 같은 기기 3초 안 재등록 거절(429)
2. 점수 = 최종 보유금 − 시작 보유금 (엔딩 판정과 같은 '최종 수익'). 엔딩 01(닫힌 카페, 파산)은 올리지 않는다.
3. 기기 ID 는 처음 실행 때 만든 GUID 를 PlayerPrefs 에 둔다. 로그인은 없다.
4. 엔딩 화면(`EndingScreen`)이 기록을 PlayerPrefs 에 맡겨 두고 바로 보낸다. 연결 실패·서버 오류면 남겨 두고 시작 화면(`TitleMenu`)에 올 때마다 다시 보낸다. 서버가 거절(400)한 기록은 버린다. 연습 튜토리얼(IsPreview)은 올리지 않는다.
5. 서버 주소는 `GameBalance.rankingServerUrl` (기본 `http://localhost:3000`). 통신 코드는 `Core/RankingApi.cs`, 화면은 `Title/RankingBoard.cs`·`RankingRowView.cs` 이고 팝업은 `TitlePopupsBuilder.PopulateRanking` 이 만든다.

## 검토한 대안

- Firebase·PlayFab·UGS Leaderboards 같은 외부 서비스: 계정·키 관리와 SDK 추가가 필요하고, 사용자가 직접 만든 서버를 골랐다.
- Express 등 패키지 사용: 엔드포인트가 셋뿐이라 기본 모듈로 충분하고, `npm install` 없이 바로 실행된다.
- 판마다 모든 기록 저장: 한 사람이 목록을 채울 수 있어 기기별 최고 기록 한 줄로 했다.
- 점수를 하루 최고 득점(SFR-067)으로: 사용자가 엔딩 최종 수익을 골랐다.

## 결과

- 서버 실행: `cd server` → `node server.js` (환경 변수 `PORT`, `HOST`, `DB_PATH`). 테스트: `node --test`.
- 기기 ID 만으로 구분하므로 PlayerPrefs 를 지우면 새 사람이 된다. 조작된 요청을 막는 인증은 없다 (지금은 내 PC 실행 단계).
- 다른 PC 에서 접속하려면 `GameBalance` 의 서버 주소를 그 PC 의 IP 로 바꾸고, `http://` 주소이므로 Player Settings > Other Settings > Allow downloads over HTTP 를 켜야 한다 (현재 Not allowed. localhost 는 그대로 동작). 외부 공개 단계에서는 HTTPS·인증을 다시 결정한다.
