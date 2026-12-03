# ADR-0069: 랭킹 서버를 Render 무료 웹 서비스와 Turso DB 로 원격 배포한다

- 상태: 승인
- 날짜: 2026-12-03
- 관련 명세: SFR-069, SFR-070

## 맥락

ADR-0068 의 랭킹 서버는 내 PC 에서 `node server.js` 로 켜야만 동작해서, 서버를 켜 두지 않으면 게임에 "랭킹 서버에 연결할 수 없습니다." 가 뜬다.
사용자 요청(2026-12-03): "랭킹서버에 연결할수 없다고 뜨는데 이거 그냥 원격에 배포라도 할까 하면해". 배포 방식은 질문으로 확인해 사용자가 'Render 무료 + Turso DB' 를 골랐다.

## 결정

1. 서버는 Render 무료 웹 서비스로 띄운다. 설정은 저장소 루트 `render.yaml` (rootDir `server`, `npm ci` → `npm start`, 헬스 체크 `/api/health`, Node 24).
2. Render 무료 서비스는 디스크가 남지 않으므로 기록은 Turso(원격 SQLite) 에 둔다. 서버 코드는 `@libsql/client` 하나로 Turso(`libsql://`) 와 내 PC 의 SQLite 파일(`file:`) 을 같이 쓴다.
   - `TURSO_DATABASE_URL`, `TURSO_AUTH_TOKEN` 이 있으면 Turso, 없으면 `DB_PATH`(기본 `server/data/ranking.db`).
   - 두 값은 비밀이라 저장소에 넣지 않고 Render 대시보드 환경 변수로만 입력한다.
3. 게임은 `GameBalance.rankingServerUrl` 에 Render 주소(`https://….onrender.com`) 를 넣는다. https 라서 Player Settings 의 HTTP 허용 설정은 필요 없다.
4. 무료 서버는 15분 동안 요청이 없으면 잠들고 첫 요청에 30~50초 걸린다. 그래서 요청 제한 시간을 60초로 늘리고, 시작 화면에 들어올 때 `/api/health` 로 미리 깨운다 (`RankingApi.WakeUp`).
5. ADR-0068 의 "설치할 패키지 없음" 은 이 결정으로 `@libsql/client` 하나가 추가된다. 나머지 API·점수·저장 규칙은 그대로다.

## 검토한 대안

- Fly.io + 볼륨: SQLite 코드를 그대로 쓸 수 있지만 CLI 설치와 카드 등록이 필요하다.
- cloudflared 임시 터널: 계정 없이 바로 되지만 내 PC 가 켜져 있어야 하고 실행할 때마다 주소가 바뀐다.
- Render 디스크: 유료 플랜에서만 된다.

## 결과

- PC 를 꺼도 랭킹이 동작하고 주소가 고정된다.
- 첫 요청이 느릴 수 있다 (랭킹 창은 그동안 '불러오는 중...').
- Render 는 GitHub 저장소의 브랜치에서 배포하므로, 서버 코드가 그 브랜치에 push 되어 있어야 한다. 팀 조직 저장소라면 Render 에 조직 접근 권한을 줘야 한다.
- 인증이 없어 조작된 요청을 막지 못하는 점은 ADR-0068 과 같다.
