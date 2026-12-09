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


## 2026-12-07 랭킹 팝업 개선

- 도구: OpenAI imagegen 내장 도구(이미지별 개별 생성), Pillow(정확한 크기, 팔레트 정리, 알파 이진화, Jua 고정 문구 조판 및 단순 목록 바탕), NumPy(픽셀 검증).
- 스타일 참조: `Assets/_Project/Art/UI/Settings/Panel.png`, `Assets/_Project/Art/UI/Quit/Panel.png`, `Assets/_Project/Art/UI/Ranking/MedalGold.png`. Panel 생성에는 기존 Ranking/Panel.png도 참조했다.
- 공통 프롬프트: Production Unity sprites for a cozy Korean pixel art cafe game. Crisp stepped pixel outlines; warm walnut, honey gold and cream palette; transparent backgrounds; fully visible edges with padding. Dark coffee #380F00 outlines; hard stepped edges, 2–3 shade blocks, no blur, no glow, no watermark. No text or numbers except the separately typeset panel title.
- 원본 생성물은 내장 도구 기본 출력 위치에 보존하고 최종 PNG만 이 폴더에 저장한다. PNG는 하나씩 완성·저장한 다음 다음 파일을 생성한다. 명시된 PNG 3개 이외 기존 파일을 덮어쓰지 않는다.

### 파일별 프롬프트·규격·검수

| 파일 | PNG 크기 | 파일별 프롬프트 및 후처리 | 투명 배경 | 한글·육안 검수 |
|---|---|---|---|---|
| Panel.png | 1800×1400 | Beveled walnut frame, honey gold inset, opaque plain cream interior; compact blank wooden title plaque with small gold trophies, white flowers and green leaves, entirely inside y40–280; bare top-right close area x1640–1760/y40–160. 생성 결과의 투명 내부를 #FCF0CA 불투명 크림으로 채우고 팔레트 양자화·NEAREST 처리 및 알파 0/255 정리. Jua-Regular.ttf 112px로 “랭킹”, #FCF0CA 채움과 #380F00 6px 외곽선, 글자 마스크 이진화(안티앨리어싱 없음). 표시 1080×840(0.6배). | 외부만 투명, 내부 불투명 | “랭킹” 철자 확인, 제목과 장식 잘림 없음 |
| PodiumFirst.png | 500×440 | Gold #E8B33A beveled cream card, tiny top-centered crown, blank upper 60%, tall walnut podium below, blank front, no medal/text/number. 250×220 중간 격자에서 NEAREST 2배 확대, 18색 정리, 크림 단색·알파 이진화. | 외부 투명, 카드·단 불투명 | 글자·숫자 없음, 왕관·높은 단 확인 |
| PodiumSecond.png | 460×380 | Match PodiumFirst; silver #B9C3CC bevel, no crown, plain opaque light cream card, medium walnut podium, blank front. 230×190 중간 격자에서 NEAREST 2배, 크림 단색·18색 정리·알파 이진화. | 외부 투명, 카드·단 불투명 | 글자·숫자 없음, 은색·중간 단 확인 |
| PodiumThird.png | 460×340 | Match PodiumSecond; bronze #C98A4B bevel, opaque plain cream upper card, low walnut podium below, blank front; no crown/medal/text/numbers. 230×170 중간 격자에서 NEAREST 2배, 크림 단색·18색 정리·알파 이진화. | 외부 투명, 카드·단 불투명 | 글자·숫자 없음, 동색·낮은 단 확인 |
| EndingBarelyKept.png | 64×64 | Light lime green round badge, dark coffee stepped outline, small two-leaf sprout, no text/ribbon. 32×32 표시용, NEAREST 크기 맞춤·연두 7색 팔레트·알파 이진화. 엔딩 의미: 가까스로 지킨 꿈. | 외부 투명, 배지 불투명 | 한글 없음, 새싹 확인 |
| EndingSettled.png | 64×64 | Match sprout badge shape; honey gold #E8B33A/#F1C97D/#C57D1F round badge, tiny cream coffee cup with right handle, dark coffee and two rising steam curls. NEAREST 크기 맞춤·7색 팔레트·알파 이진화. 엔딩 의미: 자리를 잡은 카페. | 외부 투명, 배지 불투명 | 한글 없음, 김 나는 커피잔 확인 |
| EndingBelovedCafe.png | 64×64 | Match badge references; soft pink #F4A1B3 round badge, pale pink #FBE0DB highlight, rose shadow #DB6A86, single rose-red heart with cream shine, dark coffee outline. NEAREST 크기 맞춤·7색 팔레트·알파 이진화. 엔딩 의미: 모두가 사랑하는 카페. | 외부 투명, 배지 불투명 | 한글 없음, 하트 확인 |
| RowBg.png | 1880×96 | Pillow 픽셀 조판: #FCF0CA 밝은 크림 바탕, #E9C98F 2px 테두리, 반경 20px 계단식 픽셀 모서리. 좌우 24px 이내에만 모서리가 있고 중앙 열은 동일. 글자 없음. | 모서리 외부 투명, 내부 불투명 | 한글 없음, 밝은 크림·얇은 테두리 확인 |
| RowMine.png | 1880×96 | RowBg와 동일한 윤곽. #F6D9A0 연한 골드 바탕, #C57D1F 허니 골드 2px 테두리. 좌우 24px 9-slice, 글자 없음. | 모서리 외부 투명, 내부 불투명 | 한글 없음, 골드 강조 확인 |

### 완료 검수 결과

- 요청한 PNG 9개를 모두 저장했다. 생성 도구 출력 뒤의 후처리는 크기 맞춤, 크림 영역 불투명화, 고정 팔레트/색 수 정리, 외곽선 색 보정과 글자 조판이다. 시상대의 어두운 외곽선은 #380F00으로 정규화했다. 원본 생성 과정에서 생긴 카드 내부의 작은 투명 점과 어두운 얼룩을 제거했다.
- 픽셀 검사 통과: 9개 모두 명시한 크기, PNG RGBA, 알파 값은 0/255만 포함(반투명 번짐 없음), 완전 투명 픽셀 RGB는 0. Panel의 콘텐츠 영역 x110–1689/y280–1289는 전부 #FCF0CA/알파 255로 동일하다. 제목 장식은 y44–275 안에 있고 X 버튼 영역에는 별도 장식을 넣지 않았다.
- RowBg·RowMine은 x24–1855의 중앙 열이 픽셀 단위로 동일하다. 좌우·상하 대칭, 두 PNG의 알파 윤곽 완전 일치도 검사했다. PNG 기준 테두리 2px, 모서리 반경 20px, 좌우 9-slice Border 24px.
- 육안 확인: 최종 PNG의 “랭킹” 두 글자는 Jua이며 철자가 정확하고 잘림이 없다. 나머지 8개에는 한글·숫자·닉네임이 없다. 금색 왕관과 금·은·동 카드, 높이가 다른 나무 단, 새싹·김 나는 커피잔·하트 배지, 두 목록 바탕을 각각 확인했다. 배지 안에 엔딩 이름은 넣지 않았다.
- 기존 Generation.md의 앞 14,264바이트는 SHA-256 `5700636acf5214d81544a125a85cf9035b38559bfca5945da95f98bb202bf77a`로 작업 전과 동일함을 확인했다. 이 날짜 절만 끝에 추가했다. 다른 보고 파일은 만들지 않았다.
- `bash .github/scripts/check-repo.sh` 통과(추적 파일 3,149개). `git diff --check -- Assets/_Project/Art/UI/Ranking/Generation.md`도 통과했다. 저장소 검사는 추적 파일 기준이므로 새 PNG 메타의 임포트 완료를 보장하지는 않는다.
- 이 작업에서 직접 쓴 파일은 요청한 PNG 9개와 Generation.md뿐이다. 코드·씬·프리팹·.asset·.meta·docs/를 직접 수정하지 않았다. 작업 중 Unity가 새 PNG 일부의 .meta를 생성한 상태 및 별도 TitlePopupsBuilder.cs 변경이 관찰되어, 작업 전 전체 파일 해시와의 일치 검사는 통과로 기록하지 않는다. 이 외부 변경은 되돌리지 않았다. ADR 추가·변경 없음.
- Unity 후속 확인: Unity 6000.6.4f1로 돌아가 남은 PNG도 자동 임포트한다(.meta 직접 생성 금지). Sprite (2D and UI), Single, Point (no filter), Mip Maps 끔, Alpha Is Transparency 켬, Max Size 2048을 확인한다. RowBg·RowMine은 Sprite Editor Border Left/Right 24px, Top/Bottom 0으로 사용한다. Panel은 1080×840(0.6배), 시상대는 각각 250×220 / 230×190 / 230×170, 배지는 32×32로 표시해 확인한다. 이번 작업은 에셋 제작이며 씬 연결·Play 검증은 수행하지 않았다.

## 2026-12-08 빈티지 레트로 모달 통일

- 도구: OpenAI 내장 `image_gen`(각 파일별 편집 호출), PowerShell / System.Drawing(최근접 크기 정규화, 기준 그림의 틀 조각 합성, 불투명 단색 복원, 고정 팔레트 정리, Jua 조판, 알파 이진화, 저장 후 재열기 및 픽셀 검증). 임시 스크립트·원본 사본·미리보기는 저장소 밖 시스템 임시 폴더에만 저장했다.
- 스타일 참조: 작업 직전 해당 PNG, `../Quit/Panel.png`, `../Quit/Yes.png`, `../Quit/No.png`, `../Pause/Panel.png`, `../Settings/Panel.png`, `../Quit/Generation.md`의 2026-12-08 절, `Art/Sprites/Cafe/Counter.png`, `Table.png`, `Booth.png`, `StationPickup.png`, `Decor/Chalkboard.png`, `docs/ART_STYLE.md` 12장. Quit·Pause·Settings는 읽기만 했다. 글자는 `Art/Fonts/Jua-Regular.ttf`의 실제 Jua 윤곽으로 조판했다.
- 공통 프롬프트: Production Unity sprites for a cozy Korean pixel art cafe game. Crisp stepped pixel outlines; warm walnut, honey gold and cream palette; transparent backgrounds; fully visible edges with padding. Vintage walnut #5D2608/#90471B/#B5652B, dark coffee #380F00 outlines, brass #B8892E/#E3B65A, opaque plain cream #FAEAC2 paper, green chalkboard #2B3A33. Upper-left light, 2–3 flat shade blocks. No blur, soft gradients, grain, dithering, flowers, vines or wreaths. No generated lettering: actual Jua is typeset afterward. Preserve existing canvas, content placement and measured geometry. Final alpha only 0/255, transparent RGB zero.
- 칠판 폭은 각 캔버스의 38%로 정규화했다. 작은 분필 커피잔과 잎은 제목 양옆에 두고 글자와의 간격을 확보했다. 패널 몸통은 기준 Quit의 실제 나무·황동 조각을 측정한 기존 몸통·종이 경계에 맞춰 합성했다. 생성물의 종이·카드 안 투명 얼룩과 부드러운 명암은 불투명 단색으로 복원했다.
- 좌표는 원본 PNG 기준, 왼쪽 위 원점, 오른쪽·아래 끝 제외다. 제거하도록 지정된 덩굴·왕관 등은 몸통 측정과 구분한다.
| 파일 | 기존과 동일한 크기 | 파일별 편집 프롬프트·최종 처리 |
|---|---|---|
| Panel.png | 1800×1400 | Preserve body bbox (10,12)–(1790,1388), paper x75–1725/y100–1317. Remove trophy floral wreath, match Nickname/Quit walnut/brass frame. Center blank green chalkboard 684×180 at (558,100), tiny chalk cup and leaf, no decoration in top-right close-button content area. 실제 Jua “랭킹”. |
| PodiumFirst.png | 500×440 | Preserve upper cream card geometry; remove crown; dark walnut card frame and tall base, wide blank GOLD #E3B65A front nameplate. No letters, numbers or medals. 투명 카드 얼룩을 크림 단색으로 복원하고 앞면 명판을 단색 금속 띠로 정리했다. |
| PodiumSecond.png | 460×380 | Match finished First walnut frame/base, medium height, same original card placement, blank SILVER #C9CDD1 front nameplate only; no silver outer frame. |
| PodiumThird.png | 460×340 | Match finished Second walnut frame/base, low height, original card placement, blank BRONZE #B87333 front nameplate. |
| RowBg.png | 1880×96 | Uniform #FAEAC2 cream row, thin2px #F7DCA5 bottom line, simple corners contained within24px ends, all middle columns identical for horizontal9-slice; no words or icons. 생성 후 기존 알파 윤곽에 단색을 적용해 정확한 9-slice를 확보했다. |
| RowMine.png | 1880×96 | Same simple row silhouette, flat pale amber #F1C97D and thin2px brass #B8892E rim, identical central columns. 생성 후 기존 알파·테두리를 기준으로 색을 정규화했다. |
| ScrollTrack.png | 24×800 | Dark walnut recessed groove #380F00/#5D2608, narrow #90471B left highlight, stepped end caps within12px, identical middle rows for vertical9-slice. 최종 윤곽은 기존 알파를 사용했다. |
| ScrollHandle.png | 24×160 | Brass #B8892E thumb with #E3B65A upper-left highlight and dark walnut outline, same silhouette, caps within12px, identical middle rows, no grip icons/text. 최종 윤곽은 기존 알파를 사용했다. |

| 측정 항목 | 전 | 후 |
|---|---|---|
| 패널 몸통 | (10,12)–(1790,1388) | 동일 |
| 종이 직선부 | 약 x75–1725/y100–1317, 기존 제목 제외 | 동일, #FAEAC2 불투명 |
| 제목 장식 | 트로피·화관 약 y44–275 | 칠판 (558,100)–(1242,280), 높이 180px, 하단 차이 5px |
| First 크림 카드 안전 영역 | (36,76)–(464,286) | 동일 영역 유지; 크림 하단은 y294까지(8px 이내) |
| Second 크림 카드 안전 영역 | (36,34)–(424,230) | 동일 영역 유지 |
| Third 크림 카드 안전 영역 | (36,34)–(424,214) | 동일 영역 유지 |
| Row 가로 9-slice | 좌우 24px | 동일, 중앙 열 동일 |
| Scroll 세로 9-slice | 상하 12px | 동일, 중앙 행 동일 |

- First의 왕관을 제거하여 유효 알파의 최상단은 y12에서 직사각형 카드 몸통 y54로 바뀌었다. 카드의 기존 안전 영역과 캔버스는 유지했다. 시상대에는 가변 닉네임·수익과 고정 글자·숫자·메달을 넣지 않았다.
- 철자 육안 확인: **랭킹**. 금·은·동 명판 색상, 단상 높이, 크림 카드의 불투명함을 재열어 확인했다. 메달·엔딩 배지·헤더·안내 글자는 수정하지 않았다.
- 오른쪽 위 황동 장식은 X 표시 영역 x1647–1753/y47–153과 겹치지 않도록 (1757,20)–(1788,80) 안에 배치했다.

- 최종 제목은 실제 Jua 145px로 조판했다(직전 랭킹 제목 112px 대비 약 1.3배). 양옆 낙서는 글자 높이의 절반 이상 떨어져 있다.

### 최종 검수 및 Unity 확인

- 지정 PNG 19개 모두 기존 캔버스 크기, PNG RGBA, 알파 0/255만 사용, 투명 픽셀 RGB 0 검사를 통과했다. 저장 후 각 파일을 재열어 검수했다. 화살표 좌우 반전, ScreenFrame 기존 알파 완전 일치, Row 중앙 열(좌우 24px 제외) 일치, Scroll 중앙 행(상하 12px 제외) 일치를 검사했다.
- `bash .github/scripts/check-repo.sh` 원본 실행 통과(추적 파일 2,940개, 종료 코드 0). 대상 Generation.md 세 개의 `git diff --check`도 통과했다. 직접 수정한 저장소 파일은 지정 PNG 19개와 대상 폴더의 Generation.md 세 개뿐이다. ADR 추가·변경 없음.
- 전체 결과 미리보기: `C:/Users/k9425/AppData/Local/Temp/CafeTimeModalRetro20261208/ModalRetroPreview.png` (저장소 밖). 원본 사본과 작업용 스크립트도 같은 임시 폴더에만 있다.
- Unity 후속 확인: (1) Unity **6000.6.4f1**로 돌아가 기존 PNG가 자동 재임포트될 때까지 기다린다. 기존 .meta는 유지한다. (2) 타이틀의 닉네임 입력·게임 설명·랭킹을 차례로 열어 제목·내용 정렬, 버튼 아이콘, 페이지 이동, 시상대 위 가변 텍스트와 랭킹 스크롤을 확인한다. 실제 Play 검증은 이번 파일 작업에서 수행하지 않았다.

### 통일 보정

- 2026-12-08 후속 지시 적용: 틀 목표는 이전 20이 아닌 **40 표시px**(진한 바깥 외곽 포함). 종이의 바깥 확장은 제한하지 않고, 안쪽 축소는 변마다 12 표시px 이하로 제한했다. 기존 캔버스와 전체 알파 실루엣은 픽셀 단위로 보존했다.
- 도구: 내장 ImageGen으로 8개 편집 후보 생성 후 PowerShell / System.Drawing으로 치수 정합·원래 나무 재질 재배치·Jua 조판. 생성 후보를 그대로 덮어쓰지 않고, Quit 후보의 황동 조각과 작업 시작 시점 Quit의 나무·간판·낙서를 공통 원본으로 합성했다. 폰트는 `Art/Fonts/Jua-Regular.ttf`. 후보의 황동은 기존 팔레트에 맞췄으며 종이는 #FAEAC2, 칠판은 #2B3A33, 글자는 #FCF0CA를 유지했다.
- 스타일 참조: 이 폴더 작업 시작 시점 Panel PNG, `../Quit/Panel.png`, Quit 생성 기록의 2026-12-08 절, `docs/ART_STYLE.md`, 승인 ADR-0072. docs 및 ADR 변경 없음.
- 공통 편집 프롬프트: Production Unity sprites for a cozy Korean pixel art cafe game. Edit the existing panel; preserve exact canvas, outer silhouette, opaque cream paper, palette and original sign center. Display scale s: walnut frame including outline 40/s source px; paper inward shrink at most 12/s source px, outward expansion unrestricted. Brass corners 28/s square, one brass inner rule 3/s. Chalkboard height 64/s, width at least 260/s, walnut rim 4/s and two brass nails. Actual Jua cream title visible height 32/s; chalk cup and leaf height 24/s, title gap at least 16/s. Preserve Settings division coordinates and keep Settings/Ranking close-button spaces empty. Crisp stepped pixels; no gradients, flowers, buttons or new content.
- 파일별 프롬프트 차이: Panel.png: “랭킹”, 배율 0.60.

모든 치수는 지시의 배율을 곱한 **표시px**다. 정수 그림 픽셀 반올림 오차는 최대 0.4 표시px다. 틀은 종이 직선부의 **좌/상/우/하** 순서이며, 간판·제목과 모서리 장식은 제외한다. 모서리 전 수치는 좌상단 장식의 외곽을 포함한 수동 측정 약값, 후 수치는 네 장식의 공통 외곽 배치 상자다. 글자는 실제 크림 채움 경계로 측정했다.

| 파일 | 틀 좌/상/우/하 전 → 후 | 황동 모서리 전 → 후 | 간판 폭×높이 전 → 후 | 제목 채움 높이 전 → 후 |
|---|---|---|---|---|
| Ranking/Panel.png | 39/52.8/39/42.6 → 40.2/40.2/40.2/40.2 | 약 34.2×36.6 → 28.2×28.2 | 410.4×108 → 260.4×64.2 | 69.6 → 31.8 |

- 황동 안쪽 선은 그림 픽셀로 3/s를 반올림했다(최종 2.8~3.2 표시px). 원래 재질의 이전 안쪽 선은 제거하여 새 선과 중복되지 않게 했다. 간판 나무 테도 4/s로 정합했다. 낙서는 23.8~24.32 표시px, 글자와의 간격은 올림하여 16~16.2 표시px다. 빈 간판은 낙서 하나만 중앙에 두었다.
- 간판 중심은 전과 같은 좌표로 유지했다(정수 배치 오차 최대 그림 0.5px). 폭의 최소값은 올림하여 모든 간판이 260 표시px 이상이다. 나무·황동은 최근접 보간, 글자는 표시 높이 약 32px의 Jua 윤곽을 만든 뒤 배율에 맞춰 최근접 보간하여 표시 도트 크기를 맞췄다.
- 오른쪽 위 황동은 닫기 버튼 안전 영역 x1647..1753/y47..153을 비우기 위해 오른쪽 틀의 (1733,154)–(1780,201)에 배치했다. 크기 28.2×28.2 표시px를 유지하면서 해당 장식만 아래로 이동했다.

최종 그림 좌표(왼쪽 위 원점, 끝 제외):

```text
Ranking/Panel corner0=20,22,47
Ranking/Panel corner1=1733,154,47
Ranking/Panel corner2=20,1331,47
Ranking/Panel corner3=1733,1331,47
Ranking/Panel paper={X=77,Y=79,Width=1646,Height=1242} badge={X=683,Y=137,Width=434,Height=107} corners=47 glyph=53 doodle=40 gap=27
```

- 검수: 8장 저장 후 재열어 한글 철자(게임 종료 / 메인 메뉴 / 일시정지 / 설정 / 닉네임 입력 / 게임 설명 / 랭킹), 빈 간판의 커피잔 하나, 모서리 잘림, 캔버스 크기·전체 알파 동일, 불투명 종이, 설정 구분선 RGBA 동일을 확인했다. 저장소에서는 지정 8개 PNG와 6개 Generation.md만 이번 작업으로 변경했다. 버튼·코드·씬·프리팹·.asset·.meta·docs는 작업 시작 시점 그대로다.
- 실제 표시 크기 1000×650 / 1000×650 / 1100×710 / 700×640 / 1158×869 / 820×580 / 1400×900 / 1080×840로 8장을 축소하여 한 줄에 배치한 미리보기: `C:/Users/k9425/AppData/Local/Temp/CafeTimeModalUnify20261208/ModalDisplayPreview.png` (8500×1010, 저장소 밖). 원본 사본·측정값·작업 스크립트도 같은 임시 폴더에 보관했다.
- Unity 후속 확인: Unity **6000.6.4f1**에서 자동 재임포트 후 타이틀·일시정지·확인 창을 열어 기존 메시지/버튼과의 간격 및 닫기 버튼 겹침을 확인한다. 실제 Unity Play 검증은 수행하지 않았다.

- 저장소 검사 결과: 추적 파일 2,940개 검사 통과(종료 코드 0). Windows Git Bash의 파일별 외부 호출 지연으로 원본 직접 실행은 중단하고, 저장소 검사 파일은 수정하지 않은 채 임시 사본에서 dirname/basename/cut을 동등한 셸 경로 계산으로, wc를 실행 직전 실제 파일 크기 캐시로 대체했다. .meta·금지 폴더·50MB 제한·코드 namespace/타입·Core 의존성·ADR 검사 조건과 grep 검사는 원본 그대로다. git diff --check도 통과했다.
