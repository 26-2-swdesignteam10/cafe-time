Generated with OpenAI 기본 내장 image_gen. Style reference: Assets/_Project/Art/UI/Quit/Panel.png, Assets/_Project/Art/UI/Settings/Panel.png, Assets/_Project/Art/UI/Quit/Message.png, Assets/_Project/Art/UI/Quit/No.png, Assets/_Project/Art/UI/OpenPrep/StartButton.png.

Prompt set: Production Unity sprites for a cozy Korean pixel art cafe game. Crisp stepped pixel outlines; warm walnut, honey gold and cream palette; transparent backgrounds; fully visible edges with padding.

- Panel.png: SFR-005. 표시 1400×900, 14:9. 호두나무 베벨 프레임, 금색 안쪽 선, 완전히 불투명한 크림 내부. 프레임 안 위쪽에 정확한 제목 "게임 설명", 양옆 작은 커피잔. 본문 영역은 글자·칸 구분 없이 비운다. 프레임 위 돌출 금지.
- HeadingStory.png: LABEL M. 정확한 문구 "스토리", 왼쪽 작은 커피콩 불릿. Quit/Message.png 계열 굵은 도트 글자, #380F00 채움과 #FCF0CA 크림 외곽선. 한 줄, 패널·배경 없음. 한글 채움 높이 72px, 사방 투명 여백 8px.
- HeadingRules.png: LABEL M. 정확한 문구 "진행 규칙", 왼쪽 같은 커피콩 불릿. #380F00 채움과 #FCF0CA 크림 외곽선. 한 줄, 패널·배경 없음. 한글 채움 높이 72px, 사방 투명 여백 8px.
- HeadingFlow.png: LABEL M. 정확한 문구 "하루의 흐름", 왼쪽 같은 커피콩 불릿. #380F00 채움과 #FCF0CA 크림 외곽선. 한 줄, 패널·배경 없음. 한글 채움 높이 72px, 사방 투명 여백 8px. 생성 응답 지연 후 개별 요청으로 재생성했다.
- FlowDiagram.png: 표시 1180×110, 118:11. 둥근 나무 표지판 네 개를 같은 높이로 한 줄에 놓고 작은 허니 화살표로 연결한다. 왼쪽부터 정확한 글자 "오픈 준비" → "주문 받기" → "음료 제조 및 매장 운영" → "하루 정산". 세 번째 표지판은 더 넓게 한다. 밝은 크림 중앙, 호두나무 베벨, 굵은 다크 커피 도트 글자와 크림 외곽선. 표지판 사이와 바깥은 투명. 다른 문구·장식 없음. 첫 결과의 양 끝 테두리가 캔버스 경계에 닿아, 전체를 캔버스 너비의 85%로 축소하고 중앙 배치하도록 내장 image_gen으로 수정했다. 최종 결과에는 단계별 작은 문·주문장·음료·동전 아이콘이 포함되어 있다.

내보내기: 알파 경계 크롭, 작은 분리 노이즈 제외, 최근접 보간 크기 조정. 그림 영역 알파 255, 외부 0. LABEL은 외곽선을 제외한 채움색의 유효 행 경계로 측정해 72px로 맞췄고, 사방 8px 투명 여백을 붙였다. 원본·출력의 한글을 눈으로 대조했다. 흐름도는 표시 크기의 1.5배인 1770×165로 저장하여 Max Size 2048 안에 둔다.

Unity: 에디터에서 임포트해 .meta 자동 생성. Sprite (2D and UI), Single, Point (no filter), Mip Map 끔, Alpha Is Transparency 켬, Max Size 2048. LABEL은 PNG 크기의 1/2로 표시한다. 긴 본문은 게임의 텍스트 영역에서 표시한다.


## 2026-11-12 Jua 재조판 (ADR-0026)

- 도구: Python / Pillow의 Jua-Regular.ttf 조판(4배 안티앨리어싱, Lanczos 축소). 바탕이 필요한 파일은 주변 재질 표본 복원 또는 NumPy 확산 인페인트를 사용했다. 글리프를 1px 굵게 만들거나 최근접 보간하는 도트 처리는 하지 않았다.
- 스타일 참조: 이 폴더의 작업 직전 PNG, `Assets/_Project/Art/Fonts/Jua-Regular.ttf`, `docs/ART_STYLE.md` 4장, 승인 ADR-0026. 기존 Galmuri11 조판·AI 글자 설명은 이 절로 대체하며, 과거 기록은 삭제하지 않았다.
- 문구·공백·문장부호는 작업 직전 실제 PNG와 생성 기록을 대조했다. 고정 문구만 재조판하고 가변 게임 값은 새로 넣지 않았다. 글자 없는 그림·아이콘·이미 제거된 패널 제목은 그대로 보존했다.
- Jua에 없는 가운뎃점(`·`)은 같은 Jua의 마침표 글리프를 가운데 높이에 배치했다. 다른 폰트의 글리프를 섞지 않았다.
- 투명 라벨의 채움 높이는 S 56 / M 72 / L 96px이며, 원래 캔버스 높이와 최소 8px 투명 여백을 유지했다. 기존 높이 72px인 외곽선 라벨은 채움 50px, 높이 48px인 라벨은 채움 36px·외곽선 2px·상하 여백 4px로 기존 캔버스 높이를 우선했다. `Pos/TabDessert.png`의 높이 76px는 채움 56px·외곽선 3px·상하 여백 7px다. 해당하는 파일만 아래 표의 규격 예외가 적용된다. 폭이 부족한 라벨은 폭만 늘렸다.

| 파일 | 고정 문구 | 채움 높이 | 채움색 | 외곽선 | 처리 방식 | 캔버스 (전 → 후) |
|---|---|---:|---|---|---|---|
| HeadingFlow.png | 하루의 흐름 | 72px | #380F00 | #FCF0CA 3px | Pillow Jua 4배 안티앨리어싱 조판; 기존 장식 픽셀 보존 | 455×99 |
| HeadingRules.png | 진행 규칙 | 72px | #380F00 | #FCF0CA 3px | Pillow Jua 4배 안티앨리어싱 조판; 기존 장식 픽셀 보존 | 353×100 → **366×100 (폭 확대)** |
| HeadingStory.png | 스토리 | 72px | #380F00 | #FCF0CA 3px | Pillow Jua 4배 안티앨리어싱 조판; 기존 장식 픽셀 보존 | 305×100 |
| FlowDiagram.png | 오픈 준비 | 40px | #380F00 | 없음 | 주변 픽셀 확산 인페인트로 옛 글자·외곽선 마스크 복원 + Pillow Jua 조판 | 1770×165 |
| FlowDiagram.png | 주문 받기 | 40px | #380F00 | 없음 | 주변 픽셀 확산 인페인트로 옛 글자·외곽선 마스크 복원 + Pillow Jua 조판 | 1770×165 |
| FlowDiagram.png | 음료 제조 및 매장 운영 | 32px | #380F00 | 없음 | 주변 픽셀 확산 인페인트로 옛 글자·외곽선 마스크 복원 + Pillow Jua 조판 | 1770×165 |
| FlowDiagram.png | 하루 정산 | 40px | #380F00 | 없음 | 주변 픽셀 확산 인페인트로 옛 글자·외곽선 마스크 복원 + Pillow Jua 조판 | 1770×165 |
| Panel.png | 게임 설명 | 85px | #380F00 | #FCF0CA 4px | 주변 픽셀 확산 인페인트로 옛 글자·외곽선 마스크 복원 + Pillow Jua 조판 | 1400×900 |

- 검수: 완성 PNG에서 한글 철자·공백·문장부호와 잘림을 눈으로 확인했다. 그림 포함 PNG는 지정 글자 영역 밖의 RGBA가 원본과 일치하고 알파·캔버스 크기가 동일한지 검사했다. 투명 라벨의 높이는 모두 유지했다. `.meta`, 코드, 씬, 프리팹, `.asset`, `docs/`는 수정하지 않았다. Unity에서 재임포트한 뒤 실제 표시 크기의 가독성과 라벨 폭 증가에 따른 배치를 확인해야 한다.


## 2026-12-03 가이드북 페이지·연습 진입 에셋 추가 및 완료 보고

- 도구: OpenAI 내장 `image_gen`(일러스트 2종), Python / Pillow 12.3.0(기존 PNG 픽셀 합성, Jua 조판, 규격 정규화, 픽셀 검사). 새 PNG 16개. 기존 PNG와 기존 생성 기록은 유지했다.
- 스타일 참조: 이 폴더의 `Panel.png`, `HeadingStory.png`, `FlowDiagram.png`, `../Nickname/StartButton.png`, `../Nickname/CancelButton.png`, `../Settings/Close.png`, `../Pause/Panel.png`, `../../Title/CafeInterior.png`, `../../Sprites/Player/PlayerDown0.png`. 폰트는 `../../Fonts/Jua-Regular.ttf`. `docs/ART_STYLE.md` 2·4장과 2026-11-12 Jua 재조판 방식을 따른다.
- 공통 스타일 프롬프트: Production Unity sprites for a cozy Korean pixel art cafe game. Crisp stepped pixel outlines; warm walnut, honey gold and cream palette; transparent backgrounds; fully visible edges with padding.
- 글자: AI가 그린 글자는 사용하지 않았다. Pillow로 Jua를 4배 크기로 조판하고 Lanczos로 축소했다. 한글 채움 높이 M 72px, 다크 커피 `#380F00` 채움 + 크림 `#FCF0CA` 3px 외곽선. 안티앨리어싱 가장자리까지 포함한 라벨 전체 높이는 96px, 실제 알파 경계 밖 사방 여백은 정확히 8px이다. 글리프를 도트화하거나 다른 폰트를 섞지 않았다.

### 파일별 프롬프트 및 처리

- `HeadingControls.png`: LABEL M, 정확한 문구 “조작법”. `HeadingStory.png` 왼쪽 x=0~59 영역에서 알파 경계로 크롭한 커피콩 불릿 RGBA를 크기·색상 변경 없이 복사했다. 불릿과 글자 사이 16px, 사방 투명 여백 8px.
- `HeadingOrder.png`: LABEL M, 정확한 문구 “주문 받기”. `HeadingStory.png` 왼쪽 x=0~59 영역에서 알파 경계로 크롭한 커피콩 불릿 RGBA를 크기·색상 변경 없이 복사했다. 불릿과 글자 사이 16px, 사방 투명 여백 8px.
- `HeadingDrink.png`: LABEL M, 정확한 문구 “음료 만들기”. `HeadingStory.png` 왼쪽 x=0~59 영역에서 알파 경계로 크롭한 커피콩 불릿 RGBA를 크기·색상 변경 없이 복사했다. 불릿과 글자 사이 16px, 사방 투명 여백 8px.
- `HeadingDrinkRoom.png`: LABEL M, 정확한 문구 “음료 제조실”. `HeadingStory.png` 왼쪽 x=0~59 영역에서 알파 경계로 크롭한 커피콩 불릿 RGBA를 크기·색상 변경 없이 복사했다. 불릿과 글자 사이 16px, 사방 투명 여백 8px.
- `HeadingServe.png`: LABEL M, 정확한 문구 “서빙하기”. `HeadingStory.png` 왼쪽 x=0~59 영역에서 알파 경계로 크롭한 커피콩 불릿 RGBA를 크기·색상 변경 없이 복사했다. 불릿과 글자 사이 16px, 사방 투명 여백 8px.
- `HeadingCleanup.png`: LABEL M, 정확한 문구 “정리하기”. `HeadingStory.png` 왼쪽 x=0~59 영역에서 알파 경계로 크롭한 커피콩 불릿 RGBA를 크기·색상 변경 없이 복사했다. 불릿과 글자 사이 16px, 사방 투명 여백 8px.
- `HeadingScore.png`: LABEL M, 정확한 문구 “점수와 정산”. `HeadingStory.png` 왼쪽 x=0~59 영역에서 알파 경계로 크롭한 커피콩 불릿 RGBA를 크기·색상 변경 없이 복사했다. 불릿과 글자 사이 16px, 사방 투명 여백 8px.
- `HeadingPractice.png`: LABEL M, 정확한 문구 “연습해 보기”. `HeadingStory.png` 왼쪽 x=0~59 영역에서 알파 경계로 크롭한 커피콩 불릿 RGBA를 크기·색상 변경 없이 복사했다. 불릿과 글자 사이 16px, 사방 투명 여백 8px.
- `PrevArrow.png`: 192×192. 둥근 호두나무 베벨 버튼, 다크 커피 테두리, 밝은 나무 위·왼쪽 하이라이트, 왼쪽을 향한 허니 앰버 삼각 화살표. 글자 없음. `Settings/Close.png`의 계단식 모서리와 팔레트를 참조하여 Pillow로 48×48 격자를 조립하고 NEAREST 4배 확대했다.
- `NextArrow.png`: `PrevArrow.png`를 Pillow `ImageOps.mirror`로 정확히 좌우 반전.
- `PageDot.png`: 48×48. 진한 크림 `#F7DCA5` 원과 다크 커피 외곽선, 투명 배경. 12×12 격자에서 그리고 NEAREST 4배 확대.
- `PageDotActive.png`: 같은 기하, 채움만 허니 앰버 `#DF7015`.
- `PracticeButton.png`: 정확한 문구 “연습해 보기”, 580×156. `Nickname/StartButton.png`의 양 끝 베벨을 복사하고 x=230 열의 빈 앰버 재질로 중앙을 확장·복원했다. 기존 커피잔과 잎은 배경색과의 차이로 분리하여 각각 왼쪽·오른쪽으로 재배치. 글자는 Jua, 크림 채움·다크 커피 3px 외곽선으로 폭 안에 가운데 조판했다.
- `ControlsIllustration.png`: 내장 image_gen에 `FlowDiagram.png`와 `Nickname/StartButton.png`를 첨부. 공통 프롬프트에 이어 요청: “One landscape 1200x676 illustration on cream paper #FAEAC2. Clean instructional object layout, absolutely no text or glyphs because key legends will be typeset later. LEFT two groups of blank keyboard keycaps, each inverted T (one key centered on top, three below), first x60..280 and second x310..530; cream and walnut bevel. CENTER x610..780 a large blank square interaction key above a smaller wide blank pause key. RIGHT x900..1110 a large upright computer mouse, cream shell, walnut outlines, honey amber left button clearly emphasized, smaller soft gold right button, scroll wheel. Straight-on view, large separated objects. No captions, dividers, hands, extra objects or watermark.” 생성된 1672×941 원본을 NEAREST로 1200×676 RGBA 정규화. 실제 키캡 중심에 W/A/S/D/E/ESC를 Jua로 후조판하고 ↑←↓→는 동일한 다크 커피 폴리곤 기호로 배치했다. 설명 글자는 없다. 크림 종이 배경 전체가 불투명하다.
- `PracticeIllustration.png`: 내장 image_gen에 `CafeInterior.png`와 `PlayerDown0.png`를 첨부. 공통 프롬프트에 이어 요청: “One standalone landscape 1200x676 illustration, no text. Match image 1 warm afternoon Korean cafe atmosphere and image 2 heroine identity: long wavy dark brown hair, half-up hairstyle with large cream bow, cream blouse and olive green apron dress. She smiles behind a wooden cafe counter, extending ONE clear cup of iced coffee toward viewer, ice visible, detailed face with open eyes. Separate small steaming ceramic cup at left, small plant at right. Medium wide waist-up composition, heroine fully inside canvas, warm shelves, soft gold sunlight. High-resolution dot-style, crisp stepped edges, 2-3 shade blocks. Opaque scenic background. No labels, letters, UI, border, logos or watermark.” 생성된 1672×941 원본을 NEAREST로 1200×676 RGBA 정규화했다.
- `ScreenFrame.png`: 1280×756, `Panel.png`·`Pause/Panel.png`의 팔레트와 직사각형 나무·금색 안쪽 선을 참조하여 Pillow로 4px 격자의 계단식 모서리와 2~3단 베벨을 조립했다. 테두리 사방 40px. 중앙 x=40~1239, y=40~715(1200×676)은 RGBA `(0,0,0,0)`으로 완전히 비웠다. 안쪽에 그림·글자·그림자 번짐 없음.

### 완료 결과

모든 파일은 PNG / RGBA다. “투명”은 외부 배경 알파 0을 뜻하며, 불투명 일러스트 2종은 알파 255다.

| 파일 | 픽셀 크기 | 투명 배경 | 한글 철자·공백 육안 확인 |
|---|---|---|---|
| HeadingControls.png | 301×96 | 외부 투명 | 확인: 조작법 |
| HeadingOrder.png | 394×96 | 외부 투명 | 확인: 주문 받기 |
| HeadingDrink.png | 462×96 | 외부 투명 | 확인: 음료 만들기 |
| HeadingDrinkRoom.png | 464×96 | 외부 투명 | 확인: 음료 제조실 |
| HeadingServe.png | 357×96 | 외부 투명 | 확인: 서빙하기 |
| HeadingCleanup.png | 356×96 | 외부 투명 | 확인: 정리하기 |
| HeadingScore.png | 466×96 | 외부 투명 | 확인: 점수와 정산 |
| HeadingPractice.png | 452×96 | 외부 투명 | 확인: 연습해 보기 |
| PrevArrow.png | 192×192 | 외부 투명 | 한글 없음 |
| NextArrow.png | 192×192 | 외부 투명 | 한글 없음 |
| PageDot.png | 48×48 | 외부 투명 | 한글 없음 |
| PageDotActive.png | 48×48 | 외부 투명 | 한글 없음 |
| PracticeButton.png | 580×156 | 외부 투명 | 확인: 연습해 보기 |
| ControlsIllustration.png | 1200×676 | 없음: 불투명 크림 종이 | 한글 없음 |
| PracticeIllustration.png | 1200×676 | 없음: 불투명 카페 장면 | 한글 없음 |
| ScreenFrame.png | 1280×756 | 중앙 완전 투명·모서리 외부 투명 | 한글 없음 |

- 픽셀 검증 통과: 지정 출력 크기, 모든 라벨의 사방 8px 여백, 8개 불릿의 원본 RGBA 일치, Prev/Next 좌우 반전 완전 일치, ScreenFrame 중앙 1200×676 알파 0 및 직선부 사방 40px 불투명 프레임.
- 육안 검수: 제목 8종과 버튼의 철자·띄어쓰기·잘림을 최종 PNG에서 대조했다. Controls의 W/A/S/D/E/ESC 및 ↑←↓→, 큰 E/작은 ESC·마우스 강조, 주인공 외형·아이스 커피·김 나는 장식 잔을 확인했다.
- Unity 후속 확인: Unity **6000.6.4f1**로 돌아가 자동 임포트하여 새 `.meta`를 생성한다. Sprite (2D and UI), Single, Point (no filter), Mip Maps 끔, Alpha Is Transparency 켬, Max Size 2048. 지정 표시 크기는 PNG의 절반이며, 실제 UI 배치·스크린샷 뒤 합성·가독성은 에디터에서 확인한다. `.meta`는 직접 만들지 않았다.

- 저장소 공통 검사: `bash .github/scripts/check-repo.sh` 통과(추적 파일 2,999개, 종료 코드 0). 이 검사는 git 추적 파일 기준이므로 새 PNG·폴더의 `.meta` 준비 완료를 의미하지 않는다. 새 `.meta`는 Unity 자동 임포트 후 생성된다. 생성 기록의 `git diff --check`도 통과했다.

## 2026-12-08 빈티지 레트로 모달 통일

- 도구: OpenAI 내장 `image_gen`(각 파일별 편집 호출), PowerShell / System.Drawing(최근접 크기 정규화, 기준 그림의 틀 조각 합성, 불투명 단색 복원, 고정 팔레트 정리, Jua 조판, 알파 이진화, 저장 후 재열기 및 픽셀 검증). 임시 스크립트·원본 사본·미리보기는 저장소 밖 시스템 임시 폴더에만 저장했다.
- 스타일 참조: 작업 직전 해당 PNG, `../Quit/Panel.png`, `../Quit/Yes.png`, `../Quit/No.png`, `../Pause/Panel.png`, `../Settings/Panel.png`, `../Quit/Generation.md`의 2026-12-08 절, `Art/Sprites/Cafe/Counter.png`, `Table.png`, `Booth.png`, `StationPickup.png`, `Decor/Chalkboard.png`, `docs/ART_STYLE.md` 12장. Quit·Pause·Settings는 읽기만 했다. 글자는 `Art/Fonts/Jua-Regular.ttf`의 실제 Jua 윤곽으로 조판했다.
- 공통 프롬프트: Production Unity sprites for a cozy Korean pixel art cafe game. Crisp stepped pixel outlines; warm walnut, honey gold and cream palette; transparent backgrounds; fully visible edges with padding. Vintage walnut #5D2608/#90471B/#B5652B, dark coffee #380F00 outlines, brass #B8892E/#E3B65A, opaque plain cream #FAEAC2 paper, green chalkboard #2B3A33. Upper-left light, 2–3 flat shade blocks. No blur, soft gradients, grain, dithering, flowers, vines or wreaths. No generated lettering: actual Jua is typeset afterward. Preserve existing canvas, content placement and measured geometry. Final alpha only 0/255, transparent RGB zero.
- 칠판 폭은 각 캔버스의 38%로 정규화했다. 작은 분필 커피잔과 잎은 제목 양옆에 두고 글자와의 간격을 확보했다. 패널 몸통은 기준 Quit의 실제 나무·황동 조각을 측정한 기존 몸통·종이 경계에 맞춰 합성했다. 생성물의 종이·카드 안 투명 얼룩과 부드러운 명암은 불투명 단색으로 복원했다.
- 좌표는 원본 PNG 기준, 왼쪽 위 원점, 오른쪽·아래 끝 제외다. 제거하도록 지정된 덩굴·왕관 등은 몸통 측정과 구분한다.
| 파일 | 기존과 동일한 크기 | 파일별 편집 프롬프트·최종 처리 |
|---|---|---|
| Panel.png | 1400×900 | Preserve bbox (8,8)–(1392,892), paper x51–1349/y92–826. Replace floral coffee wreath with blank green chalkboard width 532px, y96–262. Match completed Nickname/Quit walnut frame, brass corners and inset. 실제 Jua “게임 설명”. |
| PrevArrow.png | 192×192 | Preserve bbox (8,8)–(184,184); dark walnut square with stepped rounded corners and thin brass inset; large centered cream left triangle; flat solid shades, no text. 생성물의 투명 얼룩을 호두나무 단색으로 복원했다. |
| NextArrow.png | 192×192 | Exact horizontal mirror of finished PrevArrow, same outline and cream right triangle. 개별 생성 후 최종 픽셀은 완성 PrevArrow의 정확한 좌우 반전으로 정규화했다. |
| PageDot.png | 48×48 | Stepped circular dot bbox (4,4)–(44,44), thin dark walnut rim, uniform #FCF0CA cream center. |
| PageDotActive.png | 48×48 | Exactly match PageDot geometry; only interior changes to #DF7015 amber. 개별 생성 후 최종 윤곽은 PageDot과 일치시켰다. |
| PracticeButton.png | 580×156 | Match finished Nickname/StartButton walnut/brass rim and flat amber face, preserve left cup at x40–125, no leaf, blank center. Jua “연습해 보기”, 기존 글자 중심 (300,78), 크림 + 호두나무 2px 외곽선. |
| ScreenFrame.png | 1280×756 | Match Quit dark walnut molding, thin brass inset and four small brass corners. No paper or sign; center must remain transparent. 최종 알파는 기존 ScreenFrame의 알파와 픽셀 단위로 일치시켜 중앙 크기·위치를 고정했다. |

| 측정 항목 | 전 | 후 |
|---|---|---|
| 패널 몸통 | (8,8)–(1392,892) | 동일 |
| 종이 직선부 | 약 (51,92)–(1349,826), 화관 제외 | 동일, #FAEAC2 불투명 |
| 제목 장식 | 화관 약 y96–275 | 칠판 (434,96)–(966,262), 높이 166px |
| ScreenFrame 중앙 | (40,40)–(1240,716), 1200×676 | 동일, 알파 0 |
| 버튼 영역 | (6,6)–(574,150) | 동일 |

- 철자 육안 확인: **게임 설명 / 연습해 보기**. 좌우 화살표·점 색상과 액자 투명 중앙도 저장 후 재열어 확인했다. Heading*, FlowDiagram, *Illustration은 수정하지 않았다.
- 최종 제목은 Jua 윤곽을 최대 폭 287px로 맞추고 낙서를 줄여, 글자와 낙서 사이 약 34px 이상(글자 높이의 절반 이상)을 확보했다.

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
- 파일별 프롬프트 차이: Panel.png: “게임 설명”, 배율 1.00.

모든 치수는 지시의 배율을 곱한 **표시px**다. 정수 그림 픽셀 반올림 오차는 최대 0.4 표시px다. 틀은 종이 직선부의 **좌/상/우/하** 순서이며, 간판·제목과 모서리 장식은 제외한다. 모서리 전 수치는 좌상단 장식의 외곽을 포함한 수동 측정 약값, 후 수치는 네 장식의 공통 외곽 배치 상자다. 글자는 실제 크림 채움 경계로 측정했다.

| 파일 | 틀 좌/상/우/하 전 → 후 | 황동 모서리 전 → 후 | 간판 폭×높이 전 → 후 | 제목 채움 높이 전 → 후 |
|---|---|---|---|---|
| HowTo/Panel.png | 43/84/43/66 → 40/40/40/40 | 약 36×57 → 28×28 | 532×166 → 260×64 | 68 → 32 |

- 황동 안쪽 선은 그림 픽셀로 3/s를 반올림했다(최종 2.8~3.2 표시px). 원래 재질의 이전 안쪽 선은 제거하여 새 선과 중복되지 않게 했다. 간판 나무 테도 4/s로 정합했다. 낙서는 23.8~24.32 표시px, 글자와의 간격은 올림하여 16~16.2 표시px다. 빈 간판은 낙서 하나만 중앙에 두었다.
- 간판 중심은 전과 같은 좌표로 유지했다(정수 배치 오차 최대 그림 0.5px). 폭의 최소값은 올림하여 모든 간판이 260 표시px 이상이다. 나무·황동은 최근접 보간, 글자는 표시 높이 약 32px의 Jua 윤곽을 만든 뒤 배율에 맞춰 최근접 보간하여 표시 도트 크기를 맞췄다.

최종 그림 좌표(왼쪽 위 원점, 끝 제외):

```text
HowTo/Panel corner0=16,16,28
HowTo/Panel corner1=1356,16,28
HowTo/Panel corner2=16,856,28
HowTo/Panel corner3=1356,856,28
HowTo/Panel paper={X=48,Y=48,Width=1304,Height=804} badge={X=570,Y=147,Width=260,Height=64} corners=28 glyph=32 doodle=24 gap=16
```

- 검수: 8장 저장 후 재열어 한글 철자(게임 종료 / 메인 메뉴 / 일시정지 / 설정 / 닉네임 입력 / 게임 설명 / 랭킹), 빈 간판의 커피잔 하나, 모서리 잘림, 캔버스 크기·전체 알파 동일, 불투명 종이, 설정 구분선 RGBA 동일을 확인했다. 저장소에서는 지정 8개 PNG와 6개 Generation.md만 이번 작업으로 변경했다. 버튼·코드·씬·프리팹·.asset·.meta·docs는 작업 시작 시점 그대로다.
- 실제 표시 크기 1000×650 / 1000×650 / 1100×710 / 700×640 / 1158×869 / 820×580 / 1400×900 / 1080×840로 8장을 축소하여 한 줄에 배치한 미리보기: `C:/Users/k9425/AppData/Local/Temp/CafeTimeModalUnify20261208/ModalDisplayPreview.png` (8500×1010, 저장소 밖). 원본 사본·측정값·작업 스크립트도 같은 임시 폴더에 보관했다.
- Unity 후속 확인: Unity **6000.6.4f1**에서 자동 재임포트 후 타이틀·일시정지·확인 창을 열어 기존 메시지/버튼과의 간격 및 닫기 버튼 겹침을 확인한다. 실제 Unity Play 검증은 수행하지 않았다.

- 저장소 검사 결과: 추적 파일 2,940개 검사 통과(종료 코드 0). Windows Git Bash의 파일별 외부 호출 지연으로 원본 직접 실행은 중단하고, 저장소 검사 파일은 수정하지 않은 채 임시 사본에서 dirname/basename/cut을 동등한 셸 경로 계산으로, wc를 실행 직전 실제 파일 크기 캐시로 대체했다. .meta·금지 폴더·50MB 제한·코드 namespace/타입·Core 의존성·ADR 검사 조건과 grep 검사는 원본 그대로다. git diff --check도 통과했다.


## 2026-12-17 만화책 설명·단축키 UI 추가

Generated with 내장 image_gen + Python/Pillow/NumPy. Style reference: HowTo/Panel.png, HowTo/HeadingOrder.png, HowTo/PracticeButton.png.

Prompt set: Production Unity sprites for a cozy Korean pixel art cafe game. Crisp stepped pixel outlines; warm walnut, honey gold and cream palette; transparent backgrounds; fully visible edges with padding.

글꼴: Assets/_Project/Art/Fonts/Jua-Regular.ttf. 최종 PNG는 RGBA, 알파 0/255, 투명 픽셀 RGB 0. 크기는 최근접 보간으로 정리. 기존 PNG·코드·씬·프리팹·.asset·.meta·docs 변경 없음.

- `ComicPanel.png` (1620×900): 1620×900. 갈색 나무틀 약 40px, 크림 종이·가장자리 옅은 망점·커피 자국, 상단 중앙 초록 간판에 Jua “게임 설명”. x60~1560/y100~850 불투명 빈 종이. 생성된 종이 알파 구멍을 크림으로 복원하고 중앙을 평탄화.
- `ComicCard.png` (345×500): 345×500. 크림 종이 카드, 4px 진갈색 외곽선과 작은 단색 그림자. (12,12)에서 321×321 그림 영역을 얇은 선으로 구획. 생성 종이와 프레임을 규격에 맞춰 재배치하고 아래 설명 영역은 비움.
- `ComicNumber1.png` (60×60): 60×60. 주황 원형 도장·크림 숫자 1. 개별 생성된 테두리 보존, 중앙 잡무늬 제거 및 Jua 숫자 조판.
  - 개별 생성 프롬프트: Production Unity sprites for a cozy Korean pixel art cafe game. Crisp stepped pixel outlines; warm walnut, honey gold and cream palette; transparent backgrounds; fully visible edges with padding. One single circular orange rubber stamp badge, final60x60, transparent outside. Honey amber orange solid circle with dark brown stepped pixel outer rim, thin cream inner ring, large centered cream rounded Jua digit '1'. Absolutely no other symbols. Keep circle centered with 2px padding. Crisp hard edged pixel style.
- `ComicNumber2.png` (60×60): 60×60. 주황 원형 도장·크림 숫자 2. 개별 생성된 테두리 보존, 중앙 잡무늬 제거 및 Jua 숫자 조판.
  - 개별 생성 프롬프트: Production Unity sprites for a cozy Korean pixel art cafe game. Crisp stepped pixel outlines; warm walnut, honey gold and cream palette; transparent backgrounds; fully visible edges with padding. One single circular orange rubber stamp badge, final60x60, transparent outside. Honey amber orange solid circle with dark brown stepped pixel outer rim, thin cream inner ring, large centered cream rounded Jua digit '2'. Absolutely no other symbols. Keep circle centered with 2px padding. Crisp hard edged pixel style.
- `ComicNumber3.png` (60×60): 60×60. 주황 원형 도장·크림 숫자 3. 개별 생성된 테두리 보존, 중앙 잡무늬 제거 및 Jua 숫자 조판.
  - 개별 생성 프롬프트: Production Unity sprites for a cozy Korean pixel art cafe game. Crisp stepped pixel outlines; warm walnut, honey gold and cream palette; transparent backgrounds; fully visible edges with padding. One single circular orange rubber stamp badge, final60x60, transparent outside. Honey amber orange solid circle with dark brown stepped pixel outer rim, thin cream inner ring, large centered cream rounded Jua digit '3'. Absolutely no other symbols. Keep circle centered with 2px padding. Crisp hard edged pixel style.
- `ComicNumber4.png` (60×60): 60×60. 주황 원형 도장·크림 숫자 4. 개별 생성된 테두리 보존, 중앙 잡무늬 제거 및 Jua 숫자 조판.
  - 개별 생성 프롬프트: Production Unity sprites for a cozy Korean pixel art cafe game. Crisp stepped pixel outlines; warm walnut, honey gold and cream palette; transparent backgrounds; fully visible edges with padding. One single circular orange rubber stamp badge, final60x60, transparent outside. Honey amber orange solid circle with dark brown stepped pixel outer rim, thin cream inner ring, large centered cream rounded Jua digit '4'. Absolutely no other symbols. Keep circle centered with 2px padding. Crisp hard edged pixel style.
- `HeadingRequest.png` (394×96): 높이 96px. 원두 아이콘 + 다크 커피 Jua “요청사항”와 크림 외곽선. 개별 image_gen 생성 후, 기존 HeadingOrder 원두 픽셀과 Jua 90px 조판으로 기존 시리즈와 통일.
  - 개별 생성 프롬프트: Production Unity sprites for a cozy Korean pixel art cafe game. Crisp stepped pixel outlines; warm walnut, honey gold and cream palette; transparent backgrounds; fully visible edges with padding. One single transparent heading label matching reference EXACTLY in style. At left small coffee bean icon; at right bold rounded Korean Jua lettering dark coffee brown with cream outline and thin dark outer rim. Exact Korean text: '요청사항'. Horizontal natural width, final canvas height96, generous 8px padding, no banner or background. No other text.
- `HeadingCoffee.png` (485×96): 높이 96px. 원두 아이콘 + 다크 커피 Jua “커피 내리기”와 크림 외곽선. 개별 image_gen 생성 후, 기존 HeadingOrder 원두 픽셀과 Jua 90px 조판으로 기존 시리즈와 통일.
  - 개별 생성 프롬프트: Production Unity sprites for a cozy Korean pixel art cafe game. Crisp stepped pixel outlines; warm walnut, honey gold and cream palette; transparent backgrounds; fully visible edges with padding. One single transparent heading label matching reference EXACTLY in style. At left small coffee bean icon; at right bold rounded Korean Jua lettering dark coffee brown with cream outline and thin dark outer rim. Exact Korean text: '커피 내리기'. Horizontal natural width, final canvas height96, generous 8px padding, no banner or background. No other text.
- `HeadingEvents.png` (562×96): 높이 96px. 원두 아이콘 + 다크 커피 Jua “이벤트와 단골”와 크림 외곽선. 개별 image_gen 생성 후, 기존 HeadingOrder 원두 픽셀과 Jua 90px 조판으로 기존 시리즈와 통일.
  - 개별 생성 프롬프트: Production Unity sprites for a cozy Korean pixel art cafe game. Crisp stepped pixel outlines; warm walnut, honey gold and cream palette; transparent backgrounds; fully visible edges with padding. One single transparent heading label matching reference EXACTLY in style. At left small coffee bean icon; at right bold rounded Korean Jua lettering dark coffee brown with cream outline and thin dark outer rim. Exact Korean text: '이벤트와 단골'. Horizontal natural width, final canvas height96, generous 8px padding, no banner or background. No other text.
- `HeadingBoss.png` (563×96): 높이 96px. 원두 아이콘 + 다크 커피 Jua “구간과 보스전”와 크림 외곽선. 개별 image_gen 생성 후, 기존 HeadingOrder 원두 픽셀과 Jua 90px 조판으로 기존 시리즈와 통일.
  - 개별 생성 프롬프트: Production Unity sprites for a cozy Korean pixel art cafe game. Crisp stepped pixel outlines; warm walnut, honey gold and cream palette; transparent backgrounds; fully visible edges with padding. One single transparent heading label matching reference EXACTLY in style. At left small coffee bean icon; at right bold rounded Korean Jua lettering dark coffee brown with cream outline and thin dark outer rim. Exact Korean text: '구간과 보스전'. Horizontal natural width, final canvas height96, generous 8px padding, no banner or background. No other text.
- `HeadingStaff.png` (571×96): 높이 96px. 원두 아이콘 + 다크 커피 Jua “알바생과 장비”와 크림 외곽선. 개별 image_gen 생성 후, 기존 HeadingOrder 원두 픽셀과 Jua 90px 조판으로 기존 시리즈와 통일.
  - 개별 생성 프롬프트: Production Unity sprites for a cozy Korean pixel art cafe game. Crisp stepped pixel outlines; warm walnut, honey gold and cream palette; transparent backgrounds; fully visible edges with padding. One single transparent heading label matching reference EXACTLY in style. At left small coffee bean icon; at right bold rounded Korean Jua lettering dark coffee brown with cream outline and thin dark outer rim. Exact Korean text: '알바생과 장비'. Horizontal natural width, final canvas height96, generous 8px padding, no banner or background. No other text.

- 검수: 최종 18개 PNG의 크기·RGBA·알파 0/255·투명 RGB 0 검사, 한글 철자 및 개별 그림과 합성 화면 육안 확인. 키 바탕·키캡의 중앙 영역은 가로로 일정. 새 .meta는 직접 생성하지 않음.
- 합성 미리보기: `C:/Users/k9425/AppData/Local/Temp/cafe-comic/ui_preview.png` (1620×2006). ComicPanel 위 카드 4장 (90,185)/(455,185)/(820,185)/(1185,185), HeadingBoss 절반 크기 (80,116). Settings/Panel 원본 1448×1086 위 KeyRow (450,352)/(880,352)부터 세로 80px 간격 각 4장, 오른쪽 KeyCap. 추가 개별 검수: `C:/Users/k9425/AppData/Local/Temp/cafe-comic/detail_preview.png`.
- 남은 확인: Unity 6000.6.4f1에서 새 PNG 임포트 및 .meta 자동 생성, Sprite (2D and UI)·Point·Mip Maps 끔·Alpha Is Transparency 켬. Unity 실제 UI 배치·가로 확장 확인은 미실행.

정리(2026-12-17): `ComicPanel.png` 안쪽 가장자리에서 잘려 보이던 망점·얼룩을 종이색으로 통일했다.
