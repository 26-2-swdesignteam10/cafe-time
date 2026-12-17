Generated with Python / Pillow (Jua 조판), local material restoration, and built-in ImageGen where noted. Style reference: existing sprites in this folder.


## 2026-11-12 Jua 재조판 (ADR-0026)

- 도구: Python / Pillow의 Jua-Regular.ttf 조판(4배 안티앨리어싱, Lanczos 축소). 바탕이 필요한 파일은 주변 재질 표본 복원 또는 NumPy 확산 인페인트를 사용했다. 글리프를 1px 굵게 만들거나 최근접 보간하는 도트 처리는 하지 않았다.
- 스타일 참조: 이 폴더의 작업 직전 PNG, `Assets/_Project/Art/Fonts/Jua-Regular.ttf`, `docs/ART_STYLE.md` 4장, 승인 ADR-0026. 기존 Galmuri11 조판·AI 글자 설명은 이 절로 대체하며, 과거 기록은 삭제하지 않았다.
- 문구·공백·문장부호는 작업 직전 실제 PNG와 생성 기록을 대조했다. 고정 문구만 재조판하고 가변 게임 값은 새로 넣지 않았다. 글자 없는 그림·아이콘·이미 제거된 패널 제목은 그대로 보존했다.
- Jua에 없는 가운뎃점(`·`)은 같은 Jua의 마침표 글리프를 가운데 높이에 배치했다. 다른 폰트의 글리프를 섞지 않았다.

| 파일 | 고정 문구 | 채움 높이 | 채움색 | 외곽선 | 처리 방식 | 캔버스 (전 → 후) |
|---|---|---:|---|---|---|---|
| Cancel.png | 취소 | 208px | #380F00 | 없음 | 주변 픽셀 확산 인페인트로 옛 글자·외곽선 마스크 복원 + Pillow Jua 조판 | 1967×799 |
| Confirm.png | 확인 | 208px | #380F00 | 없음 | 주변 픽셀 확산 인페인트로 옛 글자·외곽선 마스크 복원 + Pillow Jua 조판 | 1967×799 |
| KeyNormal.png | 단축키 | 182px | #380F00 | 없음 | 주변 픽셀 확산 인페인트로 옛 글자·외곽선 마스크 복원 + Pillow Jua 조판 | 1743×902 |
| KeySelected.png | 단축키 | 182px | #FCF0CA | #380F00 10px | 주변 픽셀 확산 인페인트로 옛 글자·외곽선 마스크 복원 + Pillow Jua 조판 | 1743×902 |
| SoundNormal.png | 사운드 | 182px | #380F00 | 없음 | 주변 픽셀 확산 인페인트로 옛 글자·외곽선 마스크 복원 + Pillow Jua 조판 | 1743×902 |
| SoundSelected.png | 사운드 | 182px | #FCF0CA | #380F00 10px | 주변 픽셀 확산 인페인트로 옛 글자·외곽선 마스크 복원 + Pillow Jua 조판 | 1743×902 |
| Panel.png | 설정 | 80px | #380F00 | #FCF0CA 4px | 주변 재질 표본으로 글자 영역 국소 복원 + Pillow Jua 조판 | 1448×1086 |
| Reference.png | 설정 | 80px | #380F00 | #FCF0CA 4px | 주변 재질 표본으로 글자 영역 국소 복원 + Pillow Jua 조판 | 1448×1086 |
| Reference.png | 사운드 | 32px | #FCF0CA | 없음 | 주변 재질 표본으로 글자 영역 국소 복원 + Pillow Jua 조판 | 1448×1086 |
| Reference.png | 단축키 | 32px | #380F00 | 없음 | 주변 재질 표본으로 글자 영역 국소 복원 + Pillow Jua 조판 | 1448×1086 |
| Reference.png | 마스터볼륨 | 40px | #380F00 | 없음 | 주변 재질 표본으로 글자 영역 국소 복원 + Pillow Jua 조판 | 1448×1086 |
| Reference.png | 배경음악 | 40px | #380F00 | 없음 | 주변 재질 표본으로 글자 영역 국소 복원 + Pillow Jua 조판 | 1448×1086 |
| Reference.png | 효과음 | 40px | #380F00 | 없음 | 주변 재질 표본으로 글자 영역 국소 복원 + Pillow Jua 조판 | 1448×1086 |
| Reference.png | 확인 | 36px | #380F00 | 없음 | 주변 재질 표본으로 글자 영역 국소 복원 + Pillow Jua 조판 | 1448×1086 |
| Reference.png | 취소 | 36px | #380F00 | 없음 | 주변 재질 표본으로 글자 영역 국소 복원 + Pillow Jua 조판 | 1448×1086 |

- 검수: 완성 PNG에서 한글 철자·공백·문장부호와 잘림을 눈으로 확인했다. 그림 포함 PNG는 지정 글자 영역 밖의 RGBA가 원본과 일치하고 알파·캔버스 크기가 동일한지 검사했다. 투명 라벨의 높이는 모두 유지했다. `.meta`, 코드, 씬, 프리팹, `.asset`, `docs/`는 수정하지 않았다. Unity에서 재임포트한 뒤 실제 표시 크기의 가독성과 라벨 폭 증가에 따른 배치를 확인해야 한다.

## 2026-12-08 빈티지 레트로 모달 통일

- 도구: 내장 ImageGen(파일별 생성·편집), PowerShell / System.Drawing(기존 크기·좌표 정합, 불투명 단색 바탕 복원, 지정 팔레트·알파 정리, 단순 아이콘 정리, 실제 Jua 조판). 파일 하나씩 저장·재열기 검수 후 다음 파일을 작업했다.
- 직접 스타일 기준: 완성한 `Art/UI/Quit/Panel.png`, `Yes.png`, `No.png`. 간접 참조: 작업 전 Settings PNG, `Art/Sprites/Cafe/Counter.png`, `Table.png`, `Booth.png`, `StationPickup.png`, `Decor/Chalkboard.png`. 폰트: `Art/Fonts/Jua-Regular.ttf`. 기존 승인 ADR-0072를 적용하며 docs·ADR은 변경하지 않았다.
- 공통 프롬프트: Production Unity sprites for a cozy Korean pixel art cafe game. Crisp stepped pixel outlines; warm walnut, honey gold and cream palette; transparent backgrounds; fully visible edges with padding. Match finished Quit walnut/brass family. Outline #380F00; walnut #5D2608/#90471B/#B5652B; brass #B8892E/#E3B65A. Flat 2–3 tone blocks, top-left light. No gradient, noise, dithering, blur, flowers, vines or wreaths. Button leaves removed. Center blank for actual Jua typesetting. Final alpha 0/255, transparent RGB zero.
- 패널: 생성본의 내부 투명 구멍·번짐을 단색 #FAEAC2로 복원했다. 기존 장식이 있던 전체 바깥 bbox를 유지하고 꽃을 없앴다. 제목 간판은 (440,133)–(1008,279), “설정” Jua 80px, 중심 (724,206), #FCF0CA. 오른쪽 위 닫기 자리에는 X나 새 컨트롤을 그리지 않았다.
- 탭: 일반 #FCF0CA / 선택 #DF7015. 글자 중심은 원본의 실제 채움 영역을 측정하여 파일별로 유지했다. 선택 스피커·키보드는 같은 뜻의 단순 아이콘으로 정리했다. KeySelected의 추가 생성 응답 지연으로 해당 대기를 중단하고, 최종본은 완성한 KeyNormal의 프레임을 원래 선택 탭 실루엣에 정합한 뒤 색상·아이콘·Jua 조판을 적용했다.
- Fill은 원본과 Track의 모양이 달랐으므로 사용자 요청의 “Track과 같은 모양·크기”를 적용하여 Track과 픽셀 단위로 같은 알파 마스크를 사용했다. 둥근 양 끝을 유지했다.

| 파일 | 캔버스 | 파일별 프롬프트·조판 |
|---|---|---|
| Panel.png | 1448×1086 | ONE settings panel EXACT1448x1086. Preserve original outer silhouette bounds31,33 to1437,1035, paper reference rectangle111,133 to1356,959; replace floral silhouette by plain stepped RECTANGULAR walnut frame within same bounding box. FOUR small brass corners, ONE thin brass inner rule. Solid opaque cream #FAEAC2 without floral patterns. KEEP horizontal division x142..1317 y279..284 and vertical division x408..415 y294..925 EXACT ORIGINAL COORDINATES, left tab compartment and right content compartment. New centered green chalkboard title badge x440,y133,width568,height146, thin walnut rim two brass nails, tiny cream chalk cup left and leaf right; center blank for Jua title. Upper right CLOSE BUTTON SPACE MUST BE EMPTY, no X or decoration at original close icon position. No letters, controls, icons or other content. 최종 Jua “설정”, 채움 높이 80px, 중심 (724,206), #FCF0CA. |
| SoundNormal.png | 1743×902 | ONE settings tab1743x902, opaque shape bounds158,174 to1582,728. Rounded stepped walnut rectangle, thin brass inset, flat cream #FCF0CA #F7DCA5 shadow. Left simple dark-coffee speaker with two sound waves, at original position; no other icons. Center-right lettering area blank for Jua. 최종 Jua “사운드”, 채움 높이 182px, 중심 (1091,462.5), #380F00. |
| SoundSelected.png | 1743×902 | ONE selected settings tab1743x902, opaque shape bounds215,161 to1529,745. Rounded stepped walnut rectangle, thin brass inset, flat amber #DF7015 #EE9A3C highlight #B5560E shadow. Left simple cream speaker with two sound waves, at original position; no other icons. Center-right lettering area blank for Jua. 최종 Jua “사운드”, 채움 높이 182px, 중심 (1075,465.5), #FCF0CA, #5D2608 외곽 2px. |
| KeyNormal.png | 1743×902 | ONE settings tab1743x902, opaque shape bounds273,185 to1470,731. Rounded stepped walnut rectangle, thin brass inset, flat cream #FCF0CA #F7DCA5 shadow. Left simple dark-coffee keyboard icon at original position. Center-right lettering area blank for Jua. 최종 Jua “단축키”, 채움 높이 182px, 중심 (1055.5,469.5), #380F00. |
| KeySelected.png | 1743×902 | ONE selected settings tab1743x902, opaque shape bounds278,196 to1466,707. Rounded stepped walnut rectangle, thin brass inset, flat amber #DF7015 #EE9A3C highlight #B5560E shadow. Left simple cream keyboard icon at original position. Center-right lettering area blank for Jua. 최종 Jua “단축키”, 채움 높이 182px, 중심 (1054.5,462), #FCF0CA, #5D2608 외곽 2px. |
| Confirm.png | 1967×799 | ONE primary rounded rectangle1967x799; preserve opaque bbox161,105 to1806,694 and original centered content position. Flat amber #DF7015 #EE9A3C highlight #B5560E shadow. Remove all old decorative leaves; NO icon, no ornament. 최종 Jua “확인”, 채움 높이 208px, 중심 (980,420), #FCF0CA, #5D2608 외곽 2px. |
| Cancel.png | 1967×799 | ONE secondary rounded rectangle1967x799; preserve opaque bbox207,139 to1759,675 and original centered content position. Flat cream #FCF0CA #F7DCA5 shadow. Remove all old decorative leaves; NO icon, no ornament. 최종 Jua “취소”, 채움 높이 208px, 중심 (984,426), #380F00. |
| Track.png | 2172×724 | ONE horizontal slider track2172x724. Preserve original round-ended capsule opaque bbox63,283 to2110,441 and original rounded ends, usable as 9-slice. Dark walnut groove rim #5D2608 #90471B, inner dark #48200C. Flat 2-3 tones, top-left highlight. Very thin horizontal capsule, NO letters icons ornaments or separate handle. 글자 없음. |
| Fill.png | 2172×724 | ONE horizontal slider FILL2172x724, same exact round-ended capsule shape and placement as finished Track.png, opaque bbox63,283 to2110,441. Flat amber #DF7015 face #EE9A3C upper highlight #B5560E lower shadow, walnut outline thin brass inset. 9-slice retains rounded end caps. NO letters icons ornaments or handle. 글자 없음. |
| Handle.png | 1175×1338 | ONE circular brass slider knob1175x1338, preserve original shape position bbox161,225 to1015,1105. Stepped pixel circle #380F00 dark coffee outline, #5D2608 walnut thin outer rim, brass #B8892E main face and #E3B65A top-left highlight, #90471B lower shadow, 2-3 flat tones. NO gradients blur noise letters icons ornaments. 글자 없음. |

좌표는 좌상단 원점, 오른쪽·아래 끝 제외. 바깥 실루엣은 원본의 희미한 알파 잔여물을 제외한 알파 128 이상으로 측정했다.

| 측정 항목 | 전 | 후 |
|---|---|---|
| Panel 전체 바깥 실루엣 bbox | (31,33)–(1437,1035), 꽃 장식 포함 | 동일 bbox의 호두나무 틀·황동 장식, 꽃 없음 |
| 종이 영역 기준 rect | (111,133)–(1356,959) | 동일 기준 rect, 단색·완전 불투명 |
| 제목이 있던 헤더 영역 | y133–279, 높이 146px; “설정”은 왼쪽 | y133–279, 높이 146px; 가운데 칠판 |
| 가로 구분선 | (142,279)–(1317,284) | 동일 |
| 세로 구분선 | x408–415, y294–925 | 동일, 얇은 황동 하이라이트 |
| Track 실루엣 | (63,283)–(2110,441) | 동일 |
| Fill 실루엣 | (43,289)–(2129,429) | Track과 같은 (63,283)–(2110,441), 알파 마스크 동일 |
| Handle 실루엣 | (161,225)–(1015,1105) | 동일, 황동 둥근 손잡이 |

- 철자 육안 확인: **설정 / 사운드 / 단축키 / 확인 / 취소**. 일반·선택 네 탭을 각각 확인했다. Close.png·Reference.png는 보존했다.
- Unity 6000.6.4f1에서 재임포트 후 설정 창을 열어 두 탭 전환, 닫기 버튼 겹침, 확인·취소, 슬라이더 0/50/100%와 손잡이 이동을 확인한다. 코드·씬·프리팹·.asset·.meta·docs는 수정하지 않았다.
- 최종 정리: 네 모서리에 작은 황동 판 장식을 명확하게 정리했고, Confirm 테두리의 6픽셀 알파 틈을 주변 #380F00으로 복원했다.


### 통일 보정

- 2026-12-08 후속 지시 적용: 틀 목표는 이전 20이 아닌 **40 표시px**(진한 바깥 외곽 포함). 종이의 바깥 확장은 제한하지 않고, 안쪽 축소는 변마다 12 표시px 이하로 제한했다. 기존 캔버스와 전체 알파 실루엣은 픽셀 단위로 보존했다.
- 도구: 내장 ImageGen으로 8개 편집 후보 생성 후 PowerShell / System.Drawing으로 치수 정합·원래 나무 재질 재배치·Jua 조판. 생성 후보를 그대로 덮어쓰지 않고, Quit 후보의 황동 조각과 작업 시작 시점 Quit의 나무·간판·낙서를 공통 원본으로 합성했다. 폰트는 `Art/Fonts/Jua-Regular.ttf`. 후보의 황동은 기존 팔레트에 맞췄으며 종이는 #FAEAC2, 칠판은 #2B3A33, 글자는 #FCF0CA를 유지했다.
- 스타일 참조: 이 폴더 작업 시작 시점 Panel PNG, `../Quit/Panel.png`, Quit 생성 기록의 2026-12-08 절, `docs/ART_STYLE.md`, 승인 ADR-0072. docs 및 ADR 변경 없음.
- 공통 편집 프롬프트: Production Unity sprites for a cozy Korean pixel art cafe game. Edit the existing panel; preserve exact canvas, outer silhouette, opaque cream paper, palette and original sign center. Display scale s: walnut frame including outline 40/s source px; paper inward shrink at most 12/s source px, outward expansion unrestricted. Brass corners 28/s square, one brass inner rule 3/s. Chalkboard height 64/s, width at least 260/s, walnut rim 4/s and two brass nails. Actual Jua cream title visible height 32/s; chalk cup and leaf height 24/s, title gap at least 16/s. Preserve Settings division coordinates and keep Settings/Ranking close-button spaces empty. Crisp stepped pixels; no gradients, flowers, buttons or new content.
- 파일별 프롬프트 차이: Panel.png: “설정”, 배율 0.80.

모든 치수는 지시의 배율을 곱한 **표시px**다. 정수 그림 픽셀 반올림 오차는 최대 0.4 표시px다. 틀은 종이 직선부의 **좌/상/우/하** 순서이며, 간판·제목과 모서리 장식은 제외한다. 모서리 전 수치는 좌상단 장식의 외곽을 포함한 수동 측정 약값, 후 수치는 네 장식의 공통 외곽 배치 상자다. 글자는 실제 크림 채움 경계로 측정했다.

| 파일 | 틀 좌/상/우/하 전 → 후 | 황동 모서리 전 → 후 | 간판 폭×높이 전 → 후 | 제목 채움 높이 전 → 후 |
|---|---|---|---|---|
| Settings/Panel.png | 59.2/80/60/60.8 → 40/40/40/40 | 약 47.2×48.8 → 28×28 | 454.4×116.8 → 260×64 | 63.2 → 32 |

- 황동 안쪽 선은 그림 픽셀로 3/s를 반올림했다(최종 2.8~3.2 표시px). 원래 재질의 이전 안쪽 선은 제거하여 새 선과 중복되지 않게 했다. 간판 나무 테도 4/s로 정합했다. 낙서는 23.8~24.32 표시px, 글자와의 간격은 올림하여 16~16.2 표시px다. 빈 간판은 낙서 하나만 중앙에 두었다.
- 간판 중심은 전과 같은 좌표로 유지했다(정수 배치 오차 최대 그림 0.5px). 폭의 최소값은 올림하여 모든 간판이 260 표시px 이상이다. 나무·황동은 최근접 보간, 글자는 표시 높이 약 32px의 Jua 윤곽을 만든 뒤 배율에 맞춰 최근접 보간하여 표시 도트 크기를 맞췄다.
- 종이 좌우의 전 경계는 중앙 행에서 재측정한 x105..1362를 사용했다(이전 기록의 보수적 기준 rect x111..1356과 구분). 가로선 (142,279)–(1317,284), 세로선 (408,294)–(415,925)는 원본 RGBA와 완전히 동일하다. 닫기 버튼 자리에는 장식을 추가하지 않았다.

최종 그림 좌표(왼쪽 위 원점, 끝 제외):

```text
Settings/Panel corner0=57,59,35
Settings/Panel corner1=1376,59,35
Settings/Panel corner2=57,974,35
Settings/Panel corner3=1381,979,35
Settings/Panel paper={X=81,Y=83,Width=1306,Height=902} badge={X=562,Y=166,Width=325,Height=80} corners=35 glyph=40 doodle=30 gap=20
```

- 검수: 8장 저장 후 재열어 한글 철자(게임 종료 / 메인 메뉴 / 일시정지 / 설정 / 닉네임 입력 / 게임 설명 / 랭킹), 빈 간판의 커피잔 하나, 모서리 잘림, 캔버스 크기·전체 알파 동일, 불투명 종이, 설정 구분선 RGBA 동일을 확인했다. 저장소에서는 지정 8개 PNG와 6개 Generation.md만 이번 작업으로 변경했다. 버튼·코드·씬·프리팹·.asset·.meta·docs는 작업 시작 시점 그대로다.
- 실제 표시 크기 1000×650 / 1000×650 / 1100×710 / 700×640 / 1158×869 / 820×580 / 1400×900 / 1080×840로 8장을 축소하여 한 줄에 배치한 미리보기: `C:/Users/k9425/AppData/Local/Temp/CafeTimeModalUnify20261208/ModalDisplayPreview.png` (8500×1010, 저장소 밖). 원본 사본·측정값·작업 스크립트도 같은 임시 폴더에 보관했다.
- Unity 후속 확인: Unity **6000.6.4f1**에서 자동 재임포트 후 타이틀·일시정지·확인 창을 열어 기존 메시지/버튼과의 간격 및 닫기 버튼 겹침을 확인한다. 실제 Unity Play 검증은 수행하지 않았다.

- 저장소 검사 결과: 추적 파일 2,940개 검사 통과(종료 코드 0). Windows Git Bash의 파일별 외부 호출 지연으로 원본 직접 실행은 중단하고, 저장소 검사 파일은 수정하지 않은 채 임시 사본에서 dirname/basename/cut을 동등한 셸 경로 계산으로, wc를 실행 직전 실제 파일 크기 캐시로 대체했다. .meta·금지 폴더·50MB 제한·코드 namespace/타입·Core 의존성·ADR 검사 조건과 grep 검사는 원본 그대로다. git diff --check도 통과했다.

## 2026-12-10 그래픽 설정 UI 추가

- 도구: **Codex + PIL (Pillow)**. Python/PIL로 기존 PNG를 열어 팔레트·알파·글자 경계를 측정하고, 원본 재질 합성과 Jua 조판으로 생성했다.
- 스타일 참조: 같은 폴더의 `KeyNormal.png`, `KeySelected.png`, `SoundNormal.png`, `SoundSelected.png`, `Reference.png` (라벨 주변 x440–740, y332–415), `Handle.png`, `Close.png`, `Track.png`, `Panel.png`. 폰트: `Assets/_Project/Art/Fonts/Jua-Regular.ttf`. 기준: `docs/ART_STYLE.md`.
- 공통 프롬프트: Production Unity sprites for a cozy Korean pixel art cafe game. Crisp stepped pixel outlines; warm walnut, honey gold and cream palette; transparent backgrounds; fully visible edges with padding. 기존 Settings UI의 나무·황동 베벨, 크림/앰버 상태, 진갈색 Jua를 그대로 따른다. 지정 문구 외 글자는 넣지 않는다.

| 파일 | 크기(px) | 파일별 설명·프롬프트 |
|---|---|---|
| GraphicsNormal.png | 1743×902 | KeyNormal의 캔버스·버튼 위치·프레임·키보드 아이콘·알파를 보존하고 글자만 “그래픽”으로 교체. 단색 크림 면으로 기존 글자 영역 복원. Jua 채움 높이 182px, 중심 (1055.5,469.5), #380F00, 외곽선 없음. |
| GraphicsSelected.png | 1743×902 | KeySelected의 캔버스·버튼 위치·프레임·키보드 아이콘·알파를 보존하고 글자만 “그래픽”으로 교체. 앰버 #DF7015 바탕, Jua 채움 높이 182px, 중심 (1054.5,462), #FCF0CA 채움과 #5D2608 2px 외곽선. |
| ScreenModeLabel.png | 306×83 | “화면 모드”. Reference의 라벨처럼 외곽선 없는 #380F00 Jua. 실제 글자 높이 67px, 사방 8px 투명 여백. |
| ResolutionLabel.png | 215×83 | “해상도”. 동일 Jua·진갈색·글자 높이·투명 여백. |
| VSyncLabel.png | 358×83 | “수직 동기화”. 동일 Jua·진갈색·글자 높이·투명 여백. |
| ArrowLeft.png | 96×96 | Handle의 계단식 원형 나무 테두리와 왼쪽 위 광원을 재사용. 황동 면은 밝은 크림, 강조부는 더 밝은 크림으로 치환. 가운데 진갈색 왼쪽 화살표 하나, 사방 4px 투명 여백. |
| ArrowRight.png | 96×96 | ArrowLeft와 같은 테두리·면·광원. 화살표 기호만 좌우 반전하여 오른쪽을 가리킨다. 글자 없음. |
| ValueBox.png | 460×84 | Track의 양 끝 베벨과 계단식 둥근 실루엣을 보존하는 3-slice 크기 조정. 안쪽은 가변 TMP 값 표시를 위한 단색 밝은 크림 #FCF0CA로 정리. 글자·아이콘 없음, 사방 4px 투명 여백. |

- 조판은 4배 크기로 그린 뒤 Lanczos 축소, 재질·도트 테두리 크기 조정은 최근접 보간을 사용했다. 투명 픽셀의 RGB는 0으로 정리했다.
- 검수: 저장 후 8장을 다시 열어 RGBA·치수·투명 배경을 확인했다. “그래픽 / 화면 모드 / 해상도 / 수직 동기화” 철자와 공백을 완성 이미지에서 육안 확인했다. 그래픽 탭의 알파는 각 Key 원본과 픽셀 단위로 동일하며, 글자 편집 영역 밖 RGBA도 동일하다. 기존 참조 PNG의 SHA-256이 작업 전후 동일한지 확인했다.
- 기존 PNG·코드·씬·프리팹·.asset·.meta·docs·ADR은 수정하지 않았다. 새 `.meta`는 직접 만들지 않는다. Unity **6000.6.4f1**로 돌아가 새 PNG 임포트와 `.meta` 생성을 기다린 뒤 Sprite (2D and UI), Point, Mip Maps 끔, Alpha Is Transparency 켬을 확인한다. 탭은 기존 탭과 같은 불투명 영역 크롭 설정을 적용하고 실제 UI에서 세 번째 탭·선택 상태·라벨·값 상자 가독성을 확인한다. Unity Play 검증은 수행하지 않았다.


## 2026-12-17 만화책 설명·단축키 UI 추가

Generated with 내장 image_gen + Python/Pillow/NumPy. Style reference: Settings/ValueBox.png, Settings/SoundSelected.png, CafeHud/PromptKey.png.

Prompt set: Production Unity sprites for a cozy Korean pixel art cafe game. Crisp stepped pixel outlines; warm walnut, honey gold and cream palette; transparent backgrounds; fully visible edges with padding.

글꼴: Assets/_Project/Art/Fonts/Jua-Regular.ttf. 최종 PNG는 RGBA, 알파 0/255, 투명 픽셀 RGB 0. 크기는 최근접 보간으로 정리. 기존 PNG·코드·씬·프리팹·.asset·.meta·docs 변경 없음.

- `KeyRow.png` (410×72): 410×72. 살짝 진한 크림 종이, 얇은 갈색 계단식 둥근 테두리. 중앙 열 반복으로 양끝 24px 밖의 가로 장식 제거.
- `KeyCap.png` (132×56): 132×56. 크림 키캡, 아래쪽 갈색 입체 베벨, 글자 없음. 중앙 열 반복으로 양끝 20px 안에만 가로 장식.
- `KeyCapListening.png` (132×56): 132×56. 동일 키캡의 주황 눌림 상태. 생성본의 주황 팔레트를 사용하고 KeyCap의 실루엣을 유지하며 하단 베벨 축소.
  - 개별 생성 프롬프트: Production Unity sprites for a cozy Korean pixel art cafe game. Crisp stepped pixel outlines; warm walnut, honey gold and cream palette; transparent backgrounds; fully visible edges with padding. One single blank orange pressed keyboard keycap, wide132:56 aspect. Stepped round corners dark brown outline, honey amber orange face lowered, thinner lower brown bevel than raised key. NO TEXT. Flat central area horizontally, end details confined to20px each side.
- `KeyHeadingMove.png` (113×44): 113×44. 생성된 발자국 아이콘 + 진갈색 Jua “이동”.
  - 개별 생성 프롬프트: Production Unity sprites for a cozy Korean pixel art cafe game. Crisp stepped pixel outlines; warm walnut, honey gold and cream palette; transparent backgrounds; fully visible edges with padding. One small transparent horizontal heading final height44: small two dark brown pixel footprints at left, Korean rounded Jua text '이동' dark coffee brown at right. Cream thin outline. No background, no extra text.
- `KeyHeadingWork.png` (113×44): 113×44. 생성된 커피잔 아이콘 + 진갈색 Jua “영업”.
  - 개별 생성 프롬프트: Production Unity sprites for a cozy Korean pixel art cafe game. Crisp stepped pixel outlines; warm walnut, honey gold and cream palette; transparent backgrounds; fully visible edges with padding. One small transparent horizontal heading final height44: small steaming cream coffee cup icon outlined brown at left, Korean rounded Jua text '영업' dark coffee brown at right. Cream thin outline. No background, no extra text.
- `ResetKeys.png` (270×64): 270×64. 크림 바탕·갈색 테두리와 되돌리기 화살표. 오른쪽 Jua “기본값으로”.
  - 개별 생성 프롬프트: Production Unity sprites for a cozy Korean pixel art cafe game. Crisp stepped pixel outlines; warm walnut, honey gold and cream palette; transparent backgrounds; fully visible edges with padding. One single wide cream secondary button, final270x64 aspect. Brown stepped rounded outline, slight lower brown bevel, small dark brown counterclockwise reset/undo arrow on left. Face BLANK for Korean Jua words to be typeset later in right portion. Subtle gold inset. Fully visible, transparent outside.

- 검수: 최종 18개 PNG의 크기·RGBA·알파 0/255·투명 RGB 0 검사, 한글 철자 및 개별 그림과 합성 화면 육안 확인. 키 바탕·키캡의 중앙 영역은 가로로 일정. 새 .meta는 직접 생성하지 않음.
- 합성 미리보기: `C:/Users/k9425/AppData/Local/Temp/cafe-comic/ui_preview.png` (1620×2006). ComicPanel 위 카드 4장 (90,185)/(455,185)/(820,185)/(1185,185), HeadingBoss 절반 크기 (80,116). Settings/Panel 원본 1448×1086 위 KeyRow (450,352)/(880,352)부터 세로 80px 간격 각 4장, 오른쪽 KeyCap. 추가 개별 검수: `C:/Users/k9425/AppData/Local/Temp/cafe-comic/detail_preview.png`.
- 남은 확인: Unity 6000.6.4f1에서 새 PNG 임포트 및 .meta 자동 생성, Sprite (2D and UI)·Point·Mip Maps 끔·Alpha Is Transparency 켬. Unity 실제 UI 배치·가로 확장 확인은 미실행.
