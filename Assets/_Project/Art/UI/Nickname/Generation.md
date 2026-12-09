Generated with OpenAI 기본 내장 image_gen + Python Pillow 후처리. Style reference: Assets/_Project/Art/Title/TitleSignText.png, Assets/_Project/Art/Title/MenuStart.png, Assets/_Project/Art/UI/GameStart/NewGame.png, Assets/_Project/Art/UI/GameStart/Continue.png, Assets/_Project/Art/Title/CafeInterior.png, Assets/_Project/Art/UI/Quit/Message.png.

Prompt set: Production Unity sprites for a cozy Korean pixel art cafe game. Crisp stepped pixel outlines; warm walnut, honey gold and cream palette; transparent backgrounds; fully visible edges with padding.

SFR-003 닉네임 입력 창 재디자인. 아래는 파일별 생성 프롬프트의 요구사항 기록이다. 개별 이미지 생성 호출마다 위 공통 프롬프트와 해당 파일의 요구사항을 전달하고 기존 이미지를 스타일 참조로 첨부했다. 기존 공용 스타일·규격의 변경은 없다.

- Panel.png: 1640:1160. TitleSignText의 호두나무 베벨 프레임, 허니 골드 안쪽 선, 좌우 상단 아이비, 상단 중앙 작은 커피잔. 크림 리본 안에 정확한 제목 "닉네임 입력", 양옆 커피콩. 왼쪽 아래 작은 화분, 오른쪽 아래 하트 라테 잔. 장식은 프레임·제목·모서리에 한정. x=120~1520, y=370~1040 내부는 비어 있는 불투명 #FCF0CA. 바깥은 투명. 로프·추가 글자 금지.
- InputField.png: 1200:176. Continue 버튼 계열의 얇은 호두나무 테두리와 크림색 오목한 메모 카드. 왼쪽 끝 작은 연필, 오른쪽 끝 작은 커피콩. 중앙은 평평한 크림색 빈칸. 글자 없음.
- Placeholder.png: LABEL S. 정확한 "닉네임을 입력하세요". Quit/Message 계열의 굵은 도트 글자. #9E6840 채움, 외곽선·그림자·장식 없음. 채움 높이 56px, 투명 여백 8px, 한 줄.
- Warning.png: LABEL WARNING S. 정확한 "주의! 기존에 플레이했던 데이터가 사라집니다". #A3261B 채움, #FCF0CA 3px 외곽선. 채움 높이 56px, 투명 여백 8px, 한 줄. 장식 아이콘 없음.
- Info.png: LABEL S. 정확한 "입력한 닉네임은 랭킹에 표시됩니다". #380F00 채움, #FCF0CA 3px 외곽선. 채움 높이 56px, 투명 여백 8px, 한 줄. 장식 아이콘 없음.
- StartButton.png: 580:124. MenuStart·NewGame 버튼 계열. #DF7015 허니 앰버 중앙, #F1C97D 밝은 베벨, 호두나무·다크 커피 테두리. 왼쪽 김 나는 커피잔, 정확한 "시작"을 크림 채움·다크 커피 외곽선으로 표시, 오른쪽 작은 잎. 균일한 투명 여백.
- CancelButton.png: 580:124. Continue 계열의 크림 중앙, 호두나무 베벨과 다크 커피 테두리. 왼쪽 뒤로 화살표, 정확한 "취소"를 다크 커피 굵은 글자로 표시. 오른쪽 작은 잎, 균일한 투명 여백.

후처리: 알파 경계 크롭과 낮은 알파 번짐 제거 후 NEAREST로 패널 1640×1160, 입력칸 1200×176, 버튼 각각 580×124로 정규화했다. 하단 프레임 영역은 세로로 압축하여 소품을 예약 영역 아래에 배치했다. 크림 바탕을 합성하여 내부를 불투명하게 만들고, 예약 영역 x=120~1519, y=370~1039는 #FCF0CA 단색·알파 255로 고정했다. 입력칸 중앙도 평평한 불투명 크림으로 정리했다.

라벨은 생성된 글자의 채움 마스크를 추출하고 NEAREST로 비율을 유지하면서 채움 높이를 56px로 통일했다. 지정 색상으로 채우고 Warning·Info에 3px 크림 외곽선을 다시 입혔다. Placeholder는 외곽선이 없다. 유효 그림 바깥에 사방 8px 투명 여백을 붙였다. 제목·버튼·라벨 문구를 글자별로 눈으로 대조했다.

미리보기: 지정된 scratch 경로의 nickname_preview.png에 실제 표시 크기로 합성했다. 패널 820×580, 경고 중심 (410,205), 안내 중심 (410,255), 입력칸 (110,295)에 600×88, 시작 (110,435)·취소 (420,435)에 290×62, 라벨은 PNG의 절반 크기다. 겹침·여백·한글 가독성을 확인했다. 미리보기는 Assets에 저장하지 않았다.

Unity 확인: 기존 .meta·씬·프리팹·스크립트는 변경하지 않았다. Unity 6000.6.4f1에서 자동 재임포트 후 타이틀의 닉네임 입력 창을 열고 입력 전·후와 버튼 표시를 확인한다.

## 2026-11-11 버튼 세로 늘리기

- 대상: `StartButton.png`, `CancelButton.png`를 같은 이름으로 덮어썼다. 각각 RGBA 580×124 → 580×156이며 화면 표시 기준은 290×78이다.
- 도구: OpenAI 내장 image_gen으로 원본을 참조한 편집 시안을 생성하고, Python Pillow로 최종 후처리했다. 프롬프트는 기존 색·베벨·계단식 테두리·왼쪽 아이콘·정확한 “시작”/“취소”·오른쪽 잎을 유지하면서 몸통 높이만 32px 늘리고 글자와 장식은 비율을 유지해 세로 가운데 정렬하도록 요청했다.
- 후처리: 생성 시안에는 원본과 픽셀 차이가 있어 최종본은 기존 PNG 픽셀로 재조립했다. 글자·아이콘·잎·작은 장식은 주변 배경과의 색 차이로 마스크를 추출하고 외곽선 내부를 채워 분리했다. 분리한 자리의 배경은 같은 행의 빈 배경 픽셀로 복원했다. 몸통 중앙의 가로 한 줄을 NEAREST로 32px 높이로 복제해 삽입하고, 원본 장식 픽셀을 크기 변경 없이 아래로 16px 옮겨 합성했다. 위아래 베벨과 모서리, 좌우 테두리 두께는 유지했다.
- 검증: 두 버튼 모두 580×156, 유효 영역 `(6, 6)–(574, 150)`, 사방 투명 여백 6px를 확인했다. 분리한 글자·장식 픽셀이 원본과 같은지 좌표를 대조했다. 원본 크기와 NEAREST 절반 크기 미리보기에서 “시작”, “취소” 철자와 중앙 정렬을 눈으로 확인했다.
- 미리보기: Assets 밖 scratchpad의 `nickname-taller/ButtonsFullPreview.png`, `nickname-taller/ButtonsHalfPreview.png`에 저장했다. `.meta`, `.cs`, `.unity`, `.prefab`, `.asset`은 수정하거나 생성하지 않았다.


## 2026-11-12 Jua 재조판 (ADR-0026)

- 도구: Python / Pillow의 Jua-Regular.ttf 조판(4배 안티앨리어싱, Lanczos 축소). 바탕이 필요한 파일은 주변 재질 표본 복원 또는 NumPy 확산 인페인트를 사용했다. 글리프를 1px 굵게 만들거나 최근접 보간하는 도트 처리는 하지 않았다.
- 스타일 참조: 이 폴더의 작업 직전 PNG, `Assets/_Project/Art/Fonts/Jua-Regular.ttf`, `docs/ART_STYLE.md` 4장, 승인 ADR-0026. 기존 Galmuri11 조판·AI 글자 설명은 이 절로 대체하며, 과거 기록은 삭제하지 않았다.
- 문구·공백·문장부호는 작업 직전 실제 PNG와 생성 기록을 대조했다. 고정 문구만 재조판하고 가변 게임 값은 새로 넣지 않았다. 글자 없는 그림·아이콘·이미 제거된 패널 제목은 그대로 보존했다.
- Jua에 없는 가운뎃점(`·`)은 같은 Jua의 마침표 글리프를 가운데 높이에 배치했다. 다른 폰트의 글리프를 섞지 않았다.
- 투명 라벨의 채움 높이는 S 56 / M 72 / L 96px이며, 원래 캔버스 높이와 최소 8px 투명 여백을 유지했다. 기존 높이 72px인 외곽선 라벨은 채움 50px, 높이 48px인 라벨은 채움 36px·외곽선 2px·상하 여백 4px로 기존 캔버스 높이를 우선했다. `Pos/TabDessert.png`의 높이 76px는 채움 56px·외곽선 3px·상하 여백 7px다. 해당하는 파일만 아래 표의 규격 예외가 적용된다. 폭이 부족한 라벨은 폭만 늘렸다.

| 파일 | 고정 문구 | 채움 높이 | 채움색 | 외곽선 | 처리 방식 | 캔버스 (전 → 후) |
|---|---|---:|---|---|---|---|
| Info.png | 입력한 닉네임은 랭킹에 표시됩니다 | 56px | #380F00 | #FCF0CA 3px | Pillow Jua 4배 안티앨리어싱 조판 | 796×78 → **855×78 (폭 확대)** |
| Placeholder.png | 닉네임을 입력하세요 | 56px | #9E6840 | 없음 | Pillow Jua 4배 안티앨리어싱 조판 | 527×72 |
| Warning.png | 주의! 기존에 플레이했던 데이터가 사라집니다 | 56px | #A3261B | #FCF0CA 3px | Pillow Jua 4배 안티앨리어싱 조판 | 1040×78 → **1139×78 (폭 확대)** |
| CancelButton.png | 취소 | 56px | #380F00 | 없음 | 주변 픽셀 확산 인페인트로 옛 글자·외곽선 마스크 복원 + Pillow Jua 조판 | 580×156 |
| Panel.png | 닉네임 입력 | 82px | #380F00 | 없음 | 주변 재질 표본으로 글자 영역 국소 복원 + Pillow Jua 조판 | 1640×1160 |
| StartButton.png | 시작 | 56px | #FCF0CA | #380F00 3px | 주변 픽셀 확산 인페인트로 옛 글자·외곽선 마스크 복원 + Pillow Jua 조판 | 580×156 |

- 검수: 완성 PNG에서 한글 철자·공백·문장부호와 잘림을 눈으로 확인했다. 그림 포함 PNG는 지정 글자 영역 밖의 RGBA가 원본과 일치하고 알파·캔버스 크기가 동일한지 검사했다. 투명 라벨의 높이는 모두 유지했다. `.meta`, 코드, 씬, 프리팹, `.asset`, `docs/`는 수정하지 않았다. Unity에서 재임포트한 뒤 실제 표시 크기의 가독성과 라벨 폭 증가에 따른 배치를 확인해야 한다.

## 2026-12-08 빈티지 레트로 모달 통일

- 도구: OpenAI 내장 `image_gen`(각 파일별 편집 호출), PowerShell / System.Drawing(최근접 크기 정규화, 기준 그림의 틀 조각 합성, 불투명 단색 복원, 고정 팔레트 정리, Jua 조판, 알파 이진화, 저장 후 재열기 및 픽셀 검증). 임시 스크립트·원본 사본·미리보기는 저장소 밖 시스템 임시 폴더에만 저장했다.
- 스타일 참조: 작업 직전 해당 PNG, `../Quit/Panel.png`, `../Quit/Yes.png`, `../Quit/No.png`, `../Pause/Panel.png`, `../Settings/Panel.png`, `../Quit/Generation.md`의 2026-12-08 절, `Art/Sprites/Cafe/Counter.png`, `Table.png`, `Booth.png`, `StationPickup.png`, `Decor/Chalkboard.png`, `docs/ART_STYLE.md` 12장. Quit·Pause·Settings는 읽기만 했다. 글자는 `Art/Fonts/Jua-Regular.ttf`의 실제 Jua 윤곽으로 조판했다.
- 공통 프롬프트: Production Unity sprites for a cozy Korean pixel art cafe game. Crisp stepped pixel outlines; warm walnut, honey gold and cream palette; transparent backgrounds; fully visible edges with padding. Vintage walnut #5D2608/#90471B/#B5652B, dark coffee #380F00 outlines, brass #B8892E/#E3B65A, opaque plain cream #FAEAC2 paper, green chalkboard #2B3A33. Upper-left light, 2–3 flat shade blocks. No blur, soft gradients, grain, dithering, flowers, vines or wreaths. No generated lettering: actual Jua is typeset afterward. Preserve existing canvas, content placement and measured geometry. Final alpha only 0/255, transparent RGB zero.
- 칠판 폭은 각 캔버스의 38%로 정규화했다. 작은 분필 커피잔과 잎은 제목 양옆에 두고 글자와의 간격을 확보했다. 패널 몸통은 기준 Quit의 실제 나무·황동 조각을 측정한 기존 몸통·종이 경계에 맞춰 합성했다. 생성물의 종이·카드 안 투명 얼룩과 부드러운 명암은 불투명 단색으로 복원했다.
- 좌표는 원본 PNG 기준, 왼쪽 위 원점, 오른쪽·아래 끝 제외다. 제거하도록 지정된 덩굴·왕관 등은 몸통 측정과 구분한다.
| 파일 | 기존과 동일한 크기 | 파일별 편집 프롬프트·최종 처리 |
|---|---|---|
| Panel.png | 1640×1160 | Preserve main walnut body and paper geometry; remove vines, ribbon, potted plants and crest. Four small brass corners and one brass inset. Center blank green chalkboard width 38%, small chalk cup and leaf, empty cream paper. 실제 Jua “닉네임 입력”, 크림 채움. |
| StartButton.png | 580×156 | Match Quit/Yes walnut stepped rounded rim and thin brass inset; flat amber #DF7015, #EE9A3C highlight, #B5560E shadow; redraw left steaming coffee cup; remove leaf; blank center. Jua “시작”, 중심 (330,78), 크림 + 호두나무 2px 외곽선. |
| CancelButton.png | 580×156 | Match finished StartButton rim; flat cream fill with bottom shade, simple dark coffee return arrow on left, no leaf or flower dots, blank center. Jua “취소”, 중심 (330,78), #380F00. |
| InputField.png | 1200×176 | Preserve bbox (8,8)–(1192,168); very thin walnut rim and brass inset, lighter #FCF0CA empty input area, hard bottom shadow; remove pencil and coffee bean; no text. |

| 측정 항목 | 전 | 후 |
|---|---|---|
| 패널 직사각형 몸통 | 약 (48,120)–(1596,1152), 덩굴·상단 돌출 장식 별도 | (48,120)–(1596,1152) |
| 종이 안쪽 직선부 | (111,190)–(1528,1108), 제목·하단 소품 제외 | 동일, #FAEAC2 불투명 |
| 제목 장식 영역 | 리본 약 y196–366 | 칠판 (508,192)–(1131,364), 높이 172px |
| 버튼 유효 영역 | (6,6)–(574,150) | 동일 |

- 덩굴·상단 커피잔·구석 소품을 제거하여 장식까지 포함한 알파 전체 경계는 (8,8)–(1632,1152)에서 몸통 경계로 줄었다. 종이와 몸통 좌표를 유지한 결과이며 캔버스는 바꾸지 않았다.
- 철자 육안 확인: **닉네임 입력 / 시작 / 취소**. 버튼 왼쪽 커피잔·돌아가기 화살표와 잎 제거도 재열어 확인했다. 입력 칸은 글자·아이콘이 없다.
- 최종 제목은 Jua 윤곽을 최대 폭 361px로 맞추고 낙서를 줄여, 글자와 낙서 사이 약 36px 이상(글자 높이의 절반 이상)을 확보했다.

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
- 파일별 프롬프트 차이: Panel.png: “닉네임 입력”, 배율 0.50.

모든 치수는 지시의 배율을 곱한 **표시px**다. 정수 그림 픽셀 반올림 오차는 최대 0.4 표시px다. 틀은 종이 직선부의 **좌/상/우/하** 순서이며, 간판·제목과 모서리 장식은 제외한다. 모서리 전 수치는 좌상단 장식의 외곽을 포함한 수동 측정 약값, 후 수치는 네 장식의 공통 외곽 배치 상자다. 글자는 실제 크림 채움 경계로 측정했다.

| 파일 | 틀 좌/상/우/하 전 → 후 | 황동 모서리 전 → 후 | 간판 폭×높이 전 → 후 | 제목 채움 높이 전 → 후 |
|---|---|---|---|---|
| Nickname/Panel.png | 31.5/35/34/22 → 40/40/40/34 | 약 26.5×23.5 → 28×28 | 311.5×86 → 274.5×64 | 35 → 32 |

- 황동 안쪽 선은 그림 픽셀로 3/s를 반올림했다(최종 2.8~3.2 표시px). 원래 재질의 이전 안쪽 선은 제거하여 새 선과 중복되지 않게 했다. 간판 나무 테도 4/s로 정합했다. 낙서는 23.8~24.32 표시px, 글자와의 간격은 올림하여 16~16.2 표시px다. 빈 간판은 낙서 하나만 중앙에 두었다.
- 간판 중심은 전과 같은 좌표로 유지했다(정수 배치 오차 최대 그림 0.5px). 폭의 최소값은 올림하여 모든 간판이 260 표시px 이상이다. 나무·황동은 최근접 보간, 글자는 표시 높이 약 32px의 Jua 윤곽을 만든 뒤 배율에 맞춰 최근접 보간하여 표시 도트 크기를 맞췄다.
- **제한 적용:** 아래 틀은 22 → 34 표시px. 40까지 두껍게 하면 종이가 18 표시px 줄어들므로, 허용된 12 표시px만 축소했다. 좌/상/우는 40이며 종이 축소량은 각각 8.5/5/6 표시px다.

최종 그림 좌표(왼쪽 위 원점, 끝 제외):

```text
Nickname/Panel corner0=60,132,56
Nickname/Panel corner1=1528,132,56
Nickname/Panel corner2=60,1084,56
Nickname/Panel corner3=1528,1084,56
Nickname/Panel paper={X=128,Y=200,Width=1388,Height=884} badge={X=545,Y=214,Width=549,Height=128} corners=56 glyph=64 doodle=48 gap=32
```

- 검수: 8장 저장 후 재열어 한글 철자(게임 종료 / 메인 메뉴 / 일시정지 / 설정 / 닉네임 입력 / 게임 설명 / 랭킹), 빈 간판의 커피잔 하나, 모서리 잘림, 캔버스 크기·전체 알파 동일, 불투명 종이, 설정 구분선 RGBA 동일을 확인했다. 저장소에서는 지정 8개 PNG와 6개 Generation.md만 이번 작업으로 변경했다. 버튼·코드·씬·프리팹·.asset·.meta·docs는 작업 시작 시점 그대로다.
- 실제 표시 크기 1000×650 / 1000×650 / 1100×710 / 700×640 / 1158×869 / 820×580 / 1400×900 / 1080×840로 8장을 축소하여 한 줄에 배치한 미리보기: `C:/Users/k9425/AppData/Local/Temp/CafeTimeModalUnify20261208/ModalDisplayPreview.png` (8500×1010, 저장소 밖). 원본 사본·측정값·작업 스크립트도 같은 임시 폴더에 보관했다.
- Unity 후속 확인: Unity **6000.6.4f1**에서 자동 재임포트 후 타이틀·일시정지·확인 창을 열어 기존 메시지/버튼과의 간격 및 닫기 버튼 겹침을 확인한다. 실제 Unity Play 검증은 수행하지 않았다.

- 저장소 검사 결과: 추적 파일 2,940개 검사 통과(종료 코드 0). Windows Git Bash의 파일별 외부 호출 지연으로 원본 직접 실행은 중단하고, 저장소 검사 파일은 수정하지 않은 채 임시 사본에서 dirname/basename/cut을 동등한 셸 경로 계산으로, wc를 실행 직전 실제 파일 크기 캐시로 대체했다. .meta·금지 폴더·50MB 제한·코드 namespace/타입·Core 의존성·ADR 검사 조건과 grep 검사는 원본 그대로다. git diff --check도 통과했다.
