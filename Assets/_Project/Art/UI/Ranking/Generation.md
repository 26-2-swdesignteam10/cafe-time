Generated with OpenAI 기본 내장 image_gen. Style reference: Assets/_Project/Art/UI/Quit/Panel.png, Assets/_Project/Art/UI/Settings/Panel.png, Assets/_Project/Art/UI/Quit/Message.png, Assets/_Project/Art/UI/Quit/No.png.

Prompt set: Production Unity sprites for a cozy Korean pixel art cafe game. Crisp stepped pixel outlines; warm walnut, honey gold and cream palette; transparent backgrounds; fully visible edges with padding.

- Panel.png: SFR-070. 표시 900×700, 9:7. 호두나무 베벨 프레임, 금색 안쪽 선, 완전히 불투명한 크림 내부. 프레임 안 위쪽에 정확한 제목 "랭킹", 양옆 작은 금색 트로피. 아래는 빈 크림 공간. 프레임 위로 장식 돌출 금지.
- ServerError.png: LABEL M. 정확한 문구 "랭킹 서버에 연결할 수 없습니다.". 왼쪽 작은 연결이 끊긴 케이블 픽셀 아이콘. Quit/Message.png 계열 굵은 도트 글자, #380F00 채움과 #FCF0CA 크림 외곽선. 한 줄, 패널·배경 없음. 한글 채움 높이 72px, 사방 투명 여백 8px.
- CloseButton.png: 표시 290×62, 요청한 52:11 비율 우선. Quit/No.png 계열 호두나무 베벨 버튼, 밝은 크림 중앙, 정확한 가운데 글자 "닫기", 왼쪽 작은 문 아이콘.

내보내기: 알파 경계 크롭, 작은 분리 노이즈 제외, 최근접 보간 크기 조정. 그림 영역 알파 255, 외부 0. LABEL은 외곽선을 제외한 채움색의 유효 행 경계로 측정해 72px로 맞췄고, 사방 8px 투명 여백을 붙였다. 원본·출력의 한글과 마침표를 눈으로 대조했다. 버튼의 실제 파일 크기는 572×121로, 요청한 52:11 비율과 1~2배 범위를 충족한다. 서버 연결 구현은 이 에셋 작업의 범위에 포함되지 않는다.

Unity: 에디터에서 임포트해 .meta 자동 생성. Sprite (2D and UI), Single, Point (no filter), Mip Map 끔, Alpha Is Transparency 켬, Max Size 2048. LABEL은 PNG 크기의 1/2로 표시한다.


## 2026-11-12 Jua 재조판 (ADR-0026)

- 도구: Python / Pillow의 Jua-Regular.ttf 조판(4배 안티앨리어싱, Lanczos 축소). 바탕이 필요한 파일은 주변 재질 표본 복원 또는 NumPy 확산 인페인트를 사용했다. 글리프를 1px 굵게 만들거나 최근접 보간하는 도트 처리는 하지 않았다.
- 스타일 참조: 이 폴더의 작업 직전 PNG, `Assets/_Project/Art/Fonts/Jua-Regular.ttf`, `docs/ART_STYLE.md` 4장, 승인 ADR-0026. 기존 Galmuri11 조판·AI 글자 설명은 이 절로 대체하며, 과거 기록은 삭제하지 않았다.
- 문구·공백·문장부호는 작업 직전 실제 PNG와 생성 기록을 대조했다. 고정 문구만 재조판하고 가변 게임 값은 새로 넣지 않았다. 글자 없는 그림·아이콘·이미 제거된 패널 제목은 그대로 보존했다.
- Jua에 없는 가운뎃점(`·`)은 같은 Jua의 마침표 글리프를 가운데 높이에 배치했다. 다른 폰트의 글리프를 섞지 않았다.
- 투명 라벨의 채움 높이는 S 56 / M 72 / L 96px이며, 원래 캔버스 높이와 최소 8px 투명 여백을 유지했다. 기존 높이 72px인 외곽선 라벨은 채움 50px, 높이 48px인 라벨은 채움 36px·외곽선 2px·상하 여백 4px로 기존 캔버스 높이를 우선했다. `Pos/TabDessert.png`의 높이 76px는 채움 56px·외곽선 3px·상하 여백 7px다. 해당하는 파일만 아래 표의 규격 예외가 적용된다. 폭이 부족한 라벨은 폭만 늘렸다.

| 파일 | 고정 문구 | 채움 높이 | 채움색 | 외곽선 | 처리 방식 | 캔버스 (전 → 후) |
|---|---|---:|---|---|---|---|
| ServerError.png | 랭킹 서버에 연결할 수 없습니다. | 72px | #380F00 | #FCF0CA 3px | Pillow Jua 4배 안티앨리어싱 조판; 기존 장식 픽셀 보존 | 985×98 → **1115×98 (폭 확대)** |
| CloseButton.png | 닫기 | 48px | #380F00 | 없음 | 주변 픽셀 확산 인페인트로 옛 글자·외곽선 마스크 복원 + Pillow Jua 조판 | 572×121 |
| Panel.png | 랭킹 | 106px | #FCF0CA | #380F00 5px | 주변 픽셀 확산 인페인트로 옛 글자·외곽선 마스크 복원 + Pillow Jua 조판 | 1800×1400 |

- 검수: 완성 PNG에서 한글 철자·공백·문장부호와 잘림을 눈으로 확인했다. 그림 포함 PNG는 지정 글자 영역 밖의 RGBA가 원본과 일치하고 알파·캔버스 크기가 동일한지 검사했다. 투명 라벨의 높이는 모두 유지했다. `.meta`, 코드, 씬, 프리팹, `.asset`, `docs/`는 수정하지 않았다. Unity에서 재임포트한 뒤 실제 표시 크기의 가독성과 라벨 폭 증가에 따른 배치를 확인해야 한다.


## 2026-12-03 랭킹 순위표 UI 에셋 추가 및 완료 보고

- 도구: Python / Pillow 12.3.0. 기존 Jua 재조판 방식으로 글자를 조판하고, 단순 UI 도형은 픽셀 격자에서 직접 그렸다. 새 PNG 15개이며 기존 `Panel.png`, `ServerError.png`, `CloseButton.png`는 변경하지 않았다.
- 스타일 참조: `Panel.png`, `../HowTo/HeadingStory.png`, `../Settings/Handle.png`, `../Settings/Track.png`, `../../Fonts/Jua-Regular.ttf`, `docs/ART_STYLE.md` 2~6장. 패널의 호두나무·금색·크림과 Settings의 계단식 가장자리, HowTo의 Jua 라벨을 참조했다.
- 공통 스타일 프롬프트: Production Unity sprites for a cozy Korean pixel art cafe game. Crisp stepped pixel outlines; warm walnut, honey gold and cream palette; transparent backgrounds; fully visible edges with padding.
- 글자: Jua만 사용했다. 4배 해상도 마스크에 조판한 뒤 Lanczos 축소, 다크 커피 `#380F00` 채움 + 밝은 크림 `#FCF0CA` 명목 3px 외곽선. 라벨의 한글 채움 높이는 S 56px / M 72px(채움 마스크 알파 128 이상 경계 기준)이며, 최종 알파 0이 아닌 경계 바깥에 사방 정확히 8px 투명 여백을 붙였다. Lanczos의 옅은 가장자리까지 보존하므로 캔버스 높이는 문구에 따라 83~84px / 99~100px다. 불릿·장식·가변 값은 넣지 않았다. 라벨은 PNG의 절반 크기로 표시한다.

### 파일별 프롬프트 및 처리

- `HeaderRank.png`: LABEL S, 정확한 문구 “순위”.
- `HeaderName.png`: LABEL S, 정확한 문구 “닉네임”.
- `HeaderProfit.png`: LABEL S, 정확한 문구 “최종 수익”.
- `HeaderEnding.png`: LABEL S, 정확한 문구 “엔딩”.
- `Loading.png`: LABEL M, 정확한 문구 “불러오는 중...”. 마침표 3개이며 단일 말줄임표 글리프로 바꾸지 않았다.
- `Empty.png`: LABEL M, 정확한 문구 “아직 등록된 기록이 없어요”.
- `MyRecord.png`: LABEL S, 정확한 문구 “내 기록”.
- `NoMyRecord.png`: LABEL S, 정확한 문구 “15일을 버티면 기록이 올라가요”.
- `RowBg.png`: 1880×96 RGBA. 표시 940×48. 밝은 크림 `#FCF0CA` 바탕, 진한 크림 `#F7DCA5` 2px(PNG 기준, 표시 1px) 테두리. 940×48 격자에서 반경 10px의 둥근 직사각형을 그리고 NEAREST 2배 확대했다. 최종 모서리 반경 20px, 외부 모서리는 투명, 내부는 완전 불투명. 글자 없음. 좌우 Border 24px 안에 모서리가 모두 들어가며 중앙 열은 동일하다.
- `RowMine.png`: RowBg와 같은 크기·바깥 윤곽. 연한 골드 `#F1C97D` 바탕, 허니 골드 `#C57D1F` 4px(PNG 기준, 표시 2px) 테두리. 글자 없음. 좌우 Border 24px.
- `MedalGold.png`: 80×80, 표시 40×40. 다크 커피 외곽선, 둥근 메달과 짧은 V 리본, Jua 숫자 “1”. 연한 골드 `#F1C97D`·허니 골드 `#C57D1F`·크림 하이라이트. 도형은 40×40 격자에서 NEAREST 2배 확대, 숫자 채움 높이는 PNG 기준 29px로 Jua 후조판했다.
- `MedalSilver.png`: Gold와 같은 기하·광원, Jua 숫자 “2”. 은색 구분을 위한 따뜻한 회색 보조 팔레트: 바탕 `#D8D4C9`, 하이라이트 `#F5F0E4`, 그림자 `#A09A8E`. 다크 커피 외곽선·호두나무 리본은 공통이다.
- `MedalBronze.png`: Gold와 같은 기하·광원, Jua 숫자 “3”. 동색 바탕 `#C88C59`, 하이라이트 `#E8B982`, 호두나무 `#90471B` 그림자. 은·동색은 이 메달 묶음에만 사용한다.
- `ScrollTrack.png`: 24×800, 표시 12×400. 진한 크림 `#F7DCA5` 둥근 세로 홈, 투명 모서리. 12×400 격자에서 반경 5px로 그리고 NEAREST 2배 확대했다. 상하 Border 12px 안에 끝 모양이 모두 들어가며 중앙 행은 동일하다.
- `ScrollHandle.png`: 24×160, 표시 12×80. 같은 폭·끝 모양의 호두나무 `#90471B` 손잡이. 상하 Border 12px. 글자·추가 장식 없음.

### 완료 결과

모든 출력은 PNG / RGBA다. “투명”은 라벨·메달 바깥 또는 둥근 부품 모서리 바깥의 알파 0을 뜻한다. 행 바탕과 스크롤 부품의 내부는 알파 255이며, 투명 픽셀의 RGB는 모두 0이다.

| 파일 | PNG 픽셀 크기 | 투명 배경 | 한글 철자·공백 육안 확인 |
|---|---|---|---|
| HeaderRank.png | 132×84 | 외부 투명 | 확인: 순위 |
| HeaderName.png | 184×84 | 외부 투명 | 확인: 닉네임 |
| HeaderProfit.png | 253×84 | 외부 투명 | 확인: 최종 수익 |
| HeaderEnding.png | 132×84 | 외부 투명 | 확인: 엔딩 |
| Loading.png | 441×100 | 외부 투명 | 확인: 불러오는 중... |
| Empty.png | 859×99 | 외부 투명 | 확인: 아직 등록된 기록이 없어요 |
| MyRecord.png | 204×83 | 외부 투명 | 확인: 내 기록 |
| NoMyRecord.png | 789×83 | 외부 투명 | 확인: 15일을 버티면 기록이 올라가요 |
| RowBg.png | 1880×96 | 외부 투명 | 한글 없음 |
| RowMine.png | 1880×96 | 외부 투명 | 한글 없음 |
| ScrollTrack.png | 24×800 | 외부 투명 | 한글 없음 |
| ScrollHandle.png | 24×160 | 외부 투명 | 한글 없음 |
| MedalGold.png | 80×80 | 외부 투명 | 한글 없음, Jua 숫자 1 확인 |
| MedalSilver.png | 80×80 | 외부 투명 | 한글 없음, Jua 숫자 2 확인 |
| MedalBronze.png | 80×80 | 외부 투명 | 한글 없음, Jua 숫자 3 확인 |

- 픽셀 검사 통과: 15개 파일의 크기·RGBA·알파 0/255 포함 여부·투명 픽셀 RGB 0, 라벨 사방 8px 여백, 한글 채움 S 56px / M 72px. 행 바탕의 좌우 대칭 및 x=24~1855 중앙 열 완전 일치, 스크롤의 상하 대칭 및 y=12~높이-13 중앙 행 완전 일치를 검사했다. 지정 Border로 늘릴 때 끝 모양과 테두리 두께를 보존할 수 있다.
- 기존 파일 보존: 기존 PNG 3개의 SHA-256이 작업 전과 일치한다. 기존 Generation.md 내용은 바이트 그대로 유지하고 이 절만 추가했다. 코드·씬·프리팹·`.asset`·`.meta`·`docs/`는 이 작업에서 수정하지 않았다. ADR 추가·변경 없음.
- 육안 검수: 완성 PNG를 합친 검사 시트에서 “순위”, “닉네임”, “최종 수익”, “엔딩”, “불러오는 중...”, “아직 등록된 기록이 없어요”, “내 기록”, “15일을 버티면 기록이 올라가요”의 철자·띄어쓰기·문장부호·잘림을 확인했다. 금·은·동 숫자 1/2/3도 확인했다. 기존 Panel을 1080×840으로 표시한 임시 합성에서 머리줄, 940×48 행, 40×40 메달, 스크롤, 내 기록 라벨·행의 가독성과 색을 확인했다. 합성은 배치 검수 예시이며 실제 스크롤·게임 동작 검증은 아니다. 검사 시트·임시 합성은 시스템 임시 폴더에만 저장했고 Assets 안에는 결과 보고 파일을 추가하지 않았다.
- Unity 후속 확인: Unity **6000.6.4f1**로 돌아가 자동 임포트하여 새 `.meta`를 생성한다. Texture Type Sprite (2D and UI), Sprite Mode Single, Filter Point (no filter), Mip Maps 끔, Alpha Is Transparency 켬, Max Size 2048. Sprite Editor에서 RowBg·RowMine의 Border를 Left/Right 24px(Top/Bottom 0), ScrollTrack·ScrollHandle은 Top/Bottom 12px(Left/Right 0)로 지정하고 Image Type Sliced로 사용한다. 이 Border 값은 원본 PNG 픽셀 기준이다. Unity에서 최종 표시 크기와 가독성·스크롤 확장을 확인한다. 해당 설정·씬 연결은 이번 에셋 작업에서 수행하지 않았다.

## 2026-12-03 순위표 에셋 (SFR-070, ADR-0068)

- 도구: Codex (Pillow 의 Jua-Regular.ttf 조판 + 픽셀 그림). Codex 작업이 시간 제한으로 끝나 이 절은 Claude 가 작업 지시문과 결과 PNG 를 보고 적었다.
- 스타일 참조: 이 폴더 `Panel.png`, `Art/UI/HowTo/HeadingStory.png`, `Art/UI/Settings/`. 호두나무·허니·크림 팔레트.
- 글자 라벨: #380F00 채움 + #FCF0CA 외곽선, 사방 투명 여백. 게임에서는 PNG 크기의 1/2 로 표시한다.

| 파일 | 크기(px) | 내용 / 프롬프트 요약 |
|---|---|---|
| HeaderRank.png / HeaderName.png / HeaderProfit.png / HeaderEnding.png | 132×84 / 184×84 / 253×84 / 132×84 | LABEL S "순위" / "닉네임" / "최종 수익" / "엔딩" |
| Loading.png | 441×100 | LABEL M "불러오는 중..." |
| Empty.png | 859×99 | LABEL M "아직 등록된 기록이 없어요" |
| MyRecord.png | 204×83 | LABEL S "내 기록" |
| NoMyRecord.png | 789×83 | LABEL S "15일을 버티면 기록이 올라가요" |
| RowBg.png | 1880×96 | 목록 한 줄 바탕. 밝은 크림 둥근 직사각형 + 얇은 진한 크림 테두리, 글자 없음, 좌우 9-slice 24px |
| RowMine.png | 1880×96 | 내 기록 줄. RowBg 와 같은 모양, 허니 골드 테두리 + 연한 골드 바탕 |
| MedalGold.png / MedalSilver.png / MedalBronze.png | 80×80 | 둥근 메달 + 짧은 리본, 가운데 숫자 1/2/3, 다크 커피 외곽선 |
| ScrollTrack.png / ScrollHandle.png | 24×800 / 24×160 | 진한 크림 세로 홈 / 호두나무 손잡이, 상하 9-slice 12px |

- 검수: 모든 글자 PNG 의 한글 철자·문장부호를 눈으로 확인했다. 9-slice 테두리는 `TitlePopupsBuilder` 가 임포트 설정에 넣는다.

- 저장소 검사: `git diff --check -- Assets/_Project/Art/UI/Ranking/Generation.md` 통과. `bash .github/scripts/check-repo.sh`는 8분 넘게 출력 없이 실행되어 종료했으며 통과 여부는 미확인이다. 이 공통 검사는 추적 파일 기준이므로 새 PNG의 `.meta` 생성 여부를 보장하지 않는다. `.meta`는 Unity 자동 임포트 후 확인한다.
