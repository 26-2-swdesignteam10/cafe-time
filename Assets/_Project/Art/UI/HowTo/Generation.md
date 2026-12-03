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
