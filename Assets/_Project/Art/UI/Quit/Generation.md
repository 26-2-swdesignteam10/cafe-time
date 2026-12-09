Generated with the built-in ImageGen tool. Style reference: ../GameStart/NewGame.png.

Prompt set: Production Unity sprites for a cozy Korean pixel art cafe game. Crisp stepped pixel outlines; warm walnut, honey gold and cream palette; transparent backgrounds; fully visible edges with padding.

- Panel: full rectangular carved walnut frame with a continuous straight top border, opaque cream parchment interior, leafy coffee sprigs, gold inner rule, steaming porcelain coffee cup crest inside the upper area; empty message and button areas; no protruding crest, no text or buttons. Final edit keeps the entire interior opaque so the menu behind the dialog cannot show through.
- Message: exact Korean text “게임을 종료할까요?” on one centered line; bold dark coffee brown pixel lettering, cream outline, symmetrical coffee bean ornaments; no panel or button.
- Yes: beveled wooden button, honey amber center, exact centered Korean text “예”; exit door icon at left and small leaf at right.
- No: beveled wooden button, pale cream center, exact centered Korean text “아니오”; back arrow at left and small leaf at right.


## 2026-11-12 Jua 재조판 (ADR-0026)

- 도구: Python / Pillow의 Jua-Regular.ttf 조판(4배 안티앨리어싱, Lanczos 축소). 바탕이 필요한 파일은 주변 재질 표본 복원 또는 NumPy 확산 인페인트를 사용했다. 글리프를 1px 굵게 만들거나 최근접 보간하는 도트 처리는 하지 않았다.
- 스타일 참조: 이 폴더의 작업 직전 PNG, `Assets/_Project/Art/Fonts/Jua-Regular.ttf`, `docs/ART_STYLE.md` 4장, 승인 ADR-0026. 기존 Galmuri11 조판·AI 글자 설명은 이 절로 대체하며, 과거 기록은 삭제하지 않았다.
- 문구·공백·문장부호는 작업 직전 실제 PNG와 생성 기록을 대조했다. 고정 문구만 재조판하고 가변 게임 값은 새로 넣지 않았다. 글자 없는 그림·아이콘·이미 제거된 패널 제목은 그대로 보존했다.
- Jua에 없는 가운뎃점(`·`)은 같은 Jua의 마침표 글리프를 가운데 높이에 배치했다. 다른 폰트의 글리프를 섞지 않았다.

| 파일 | 고정 문구 | 채움 높이 | 채움색 | 외곽선 | 처리 방식 | 캔버스 (전 → 후) |
|---|---|---:|---|---|---|---|
| Message.png | 게임을 종료할까요? | 180px | #380F00 | #FCF0CA 12px | Pillow Jua 조판 (투명 캔버스·기존 장식 보존) | 2112×745 |
| No.png | 아니요 | 170px | #380F00 | 없음 | 주변 픽셀 확산 인페인트로 옛 글자·외곽선 마스크 복원 + Pillow Jua 조판 | 2060×763 |
| Yes.png | 예 | 170px | #380F00 | 없음 | 주변 픽셀 확산 인페인트로 옛 글자·외곽선 마스크 복원 + Pillow Jua 조판 | 2060×763 |

- 검수: 완성 PNG에서 한글 철자·공백·문장부호와 잘림을 눈으로 확인했다. 그림 포함 PNG는 지정 글자 영역 밖의 RGBA가 원본과 일치하고 알파·캔버스 크기가 동일한지 검사했다. 투명 라벨의 높이는 모두 유지했다. `.meta`, 코드, 씬, 프리팹, `.asset`, `docs/`는 수정하지 않았다. Unity에서 재임포트한 뒤 실제 표시 크기의 가독성과 라벨 폭 증가에 따른 배치를 확인해야 한다.

## 2026-12-08 빈티지 레트로 모달 통일

- 도구: 내장 ImageGen(파일별 생성·편집), PowerShell / System.Drawing(좌표 정합, 불투명 종이·팔레트·알파 정리, 실제 Jua 조판). 파일 하나씩 저장·재열기 검수 후 다음 파일을 작업했다.
- 스타일 참조: 작업 전 Quit PNG, `Art/Sprites/Cafe/Counter.png`, `Table.png`, `Booth.png`, `StationPickup.png`, `Decor/Chalkboard.png`. 직접 후속 기준은 완성한 `Quit/Panel.png`, `Yes.png`, `No.png`. 폰트는 `Art/Fonts/Jua-Regular.ttf`. 기존 승인 ADR-0072 적용; docs·ADR 변경 없음.
- 공통 프롬프트: Production Unity sprites for a cozy Korean pixel art cafe game. Crisp stepped pixel outlines; warm walnut, honey gold and cream palette; transparent backgrounds; fully visible edges with padding. Vintage walnut #5D2608/#90471B/#B5652B, outline #380F00, brass #B8892E/#E3B65A. Flat 2–3 tone shading, upper-left light. No blur, soft gradients, dithering, flowers, vines or wreaths. Opaque cream #FAEAC2 paper. Green #2B3A33 chalkboard, thin walnut rim, two brass nails and small cream chalk doodles. Button leaves removed. Actual Jua typesetting after generation; alpha only 0/255, transparent RGB zero.

| 파일 | 크기 | 파일별 프롬프트·최종 조판 |
|---|---|---|
| Panel.png | 1561×1008 | Preserve original body and paper geometry. Replace floral crest with centered green chalkboard at (445,185)–(1115,399), cream title “게임 종료”, small chalk cup left and leaf right. Rectangular walnut frame, four small brass corners, one thin brass inner rule, empty opaque cream paper. 실제 Jua 조판 후 원래 제목 영역 670×214에 정합. |
| Yes.png | 2060×763 | Match finished panel walnut/brass. Preserve bbox (75,140)–(1985,612), simple exit-door-and-arrow icon left. Amber #DF7015, #EE9A3C highlight, #B5560E shadow. Remove leaves and flower dots; center blank for typesetting. “예” Jua 높이 170px, 중심 (1105,375), #FCF0CA + #5D2608 외곽 2px. |
| No.png | 2060×763 | Match finished Yes bevel and brass inset. Preserve bbox (78,140)–(1982,606), simple back-arrow icon left. Cream #FCF0CA, #F7DCA5 shadow, no leaves or dots, center blank. “아니요” Jua 높이 170px, 중심 (1136,385), #380F00. |
| PanelMainMenu.png | 1561×1008 | Change ONLY chalkboard title to “메인 메뉴”; preserve frame, paper, rim, nails and doodles. 최종본은 Panel.png 복제 후 Jua 78px, 중심 (805,290)으로 조판. 틀·종이의 모든 픽셀은 Panel.png와 동일. |
| PanelBlank.png | 1561×1008 | Change ONLY chalkboard interior to ONE small centered cream chalk coffee cup; no words or leaf. Keep exact frame and paper. 최종본은 Panel.png 복제 후 간판 내부만 교체. |

좌상단 원점, 오른쪽·아래 끝 제외. 원본의 희미한 알파 잔여물은 제외하고 알파 128 이상으로 실루엣을 측정했다.

| 측정 항목 | 전 | 후 |
|---|---|---|
| 패널 바깥 실루엣 bbox | (48,140)–(1513,871) | (47,141)–(1515,871), 모든 변 차이 2px 이내 |
| 종이 영역 기준 rect | (111,221)–(1450,803), 계단 모서리 | 동일 |
| 제목 장식 영역 | (445,185)–(1115,399), 높이 214px | 동일 영역의 칠판, 높이 214px |

- 철자 육안 확인: **게임 종료 / 메인 메뉴 / 예 / 아니요**. PanelBlank에는 글자 없이 커피잔 하나만 있다. 세 패널의 차이는 간판 내부뿐임을 픽셀 비교했다. Message.png는 작업 전과 바이트 단위로 동일하다.
- 새 두 PNG의 .meta는 직접 만들지 않고 Unity 임포트에 맡겼다. Unity 6000.6.4f1에서 임포트 완료 후 실제 확인 창 1000×650에서 제목·기존 메시지·버튼 배치를 확인한다. 코드·씬·프리팹·.asset·.meta·docs는 직접 수정하지 않았다.
- 최종 임포트 확인: 자동 생성된 PanelMainMenu.png·PanelBlank.png의 현재 filterMode는 1(Bilinear)이다. 에이전트는 .meta를 수정하지 않았으며, Unity Inspector에서 두 파일의 Filter Mode를 Point (no filter)로 바꿔야 한다.


### 통일 보정

- 2026-12-08 후속 지시 적용: 틀 목표는 이전 20이 아닌 **40 표시px**(진한 바깥 외곽 포함). 종이의 바깥 확장은 제한하지 않고, 안쪽 축소는 변마다 12 표시px 이하로 제한했다. 기존 캔버스와 전체 알파 실루엣은 픽셀 단위로 보존했다.
- 도구: 내장 ImageGen으로 8개 편집 후보 생성 후 PowerShell / System.Drawing으로 치수 정합·원래 나무 재질 재배치·Jua 조판. 생성 후보를 그대로 덮어쓰지 않고, Quit 후보의 황동 조각과 작업 시작 시점 Quit의 나무·간판·낙서를 공통 원본으로 합성했다. 폰트는 `Art/Fonts/Jua-Regular.ttf`. 후보의 황동은 기존 팔레트에 맞췄으며 종이는 #FAEAC2, 칠판은 #2B3A33, 글자는 #FCF0CA를 유지했다.
- 스타일 참조: 이 폴더 작업 시작 시점 Panel PNG, `../Quit/Panel.png`, Quit 생성 기록의 2026-12-08 절, `docs/ART_STYLE.md`, 승인 ADR-0072. docs 및 ADR 변경 없음.
- 공통 편집 프롬프트: Production Unity sprites for a cozy Korean pixel art cafe game. Edit the existing panel; preserve exact canvas, outer silhouette, opaque cream paper, palette and original sign center. Display scale s: walnut frame including outline 40/s source px; paper inward shrink at most 12/s source px, outward expansion unrestricted. Brass corners 28/s square, one brass inner rule 3/s. Chalkboard height 64/s, width at least 260/s, walnut rim 4/s and two brass nails. Actual Jua cream title visible height 32/s; chalk cup and leaf height 24/s, title gap at least 16/s. Preserve Settings division coordinates and keep Settings/Ranking close-button spaces empty. Crisp stepped pixels; no gradients, flowers, buttons or new content.
- 파일별 프롬프트 차이: Panel.png: “게임 종료”, 배율 0.64. PanelMainMenu.png: “메인 메뉴”, 배율 0.64. PanelBlank.png: 글자·잎 없이 중앙 커피잔 하나, 배율 0.70.

모든 치수는 지시의 배율을 곱한 **표시px**다. 정수 그림 픽셀 반올림 오차는 최대 0.4 표시px다. 틀은 종이 직선부의 **좌/상/우/하** 순서이며, 간판·제목과 모서리 장식은 제외한다. 모서리 전 수치는 좌상단 장식의 외곽을 포함한 수동 측정 약값, 후 수치는 네 장식의 공통 외곽 배치 상자다. 글자는 실제 크림 채움 경계로 측정했다.

| 파일 | 틀 좌/상/우/하 전 → 후 | 황동 모서리 전 → 후 | 간판 폭×높이 전 → 후 | 제목 채움 높이 전 → 후 |
|---|---|---|---|---|
| Quit/Panel.png | 40.96/51.2/41.6/43.52 → 40.32/40.32/40.32/40.32 | 약 42.2×42.9 → 28.16×28.16 | 428.8×136.96 → 260.48×64 | 56.96 → 32 |
| Quit/PanelMainMenu.png | 40.96/51.2/41.6/43.52 → 40.32/40.32/40.32/40.32 | 약 42.2×42.9 → 28.16×28.16 | 428.8×136.96 → 260.48×64 | 49.28 → 32 |
| Quit/PanelBlank.png | 44.8/56/45.5/47.6 → 39.9/39.9/39.9/39.9 | 약 46.2×46.9 → 28×28 | 469×149.8 → 260.4×63.7 | 없음 → 없음 |

- 황동 안쪽 선은 그림 픽셀로 3/s를 반올림했다(최종 2.8~3.2 표시px). 원래 재질의 이전 안쪽 선은 제거하여 새 선과 중복되지 않게 했다. 간판 나무 테도 4/s로 정합했다. 낙서는 23.8~24.32 표시px, 글자와의 간격은 올림하여 16~16.2 표시px다. 빈 간판은 낙서 하나만 중앙에 두었다.
- 간판 중심은 전과 같은 좌표로 유지했다(정수 배치 오차 최대 그림 0.5px). 폭의 최소값은 올림하여 모든 간판이 260 표시px 이상이다. 나무·황동은 최근접 보간, 글자는 표시 높이 약 32px의 Jua 윤곽을 만든 뒤 배율에 맞춰 최근접 보간하여 표시 도트 크기를 맞췄다.

최종 그림 좌표(왼쪽 위 원점, 끝 제외):

```text
Quit/Panel corner0=58,152,44
Quit/Panel corner1=1460,152,44
Quit/Panel corner2=60,814,44
Quit/Panel corner3=1458,814,44
Quit/Panel paper={X=110,Y=204,Width=1342,Height=604} badge={X=577,Y=242,Width=407,Height=100} corners=44 glyph=50 doodle=38 gap=25
Quit/PanelMainMenu corner0=58,152,44
Quit/PanelMainMenu corner1=1460,152,44
Quit/PanelMainMenu corner2=60,814,44
Quit/PanelMainMenu corner3=1458,814,44
Quit/PanelMainMenu paper={X=110,Y=204,Width=1342,Height=604} badge={X=577,Y=242,Width=407,Height=100} corners=44 glyph=50 doodle=38 gap=25
Quit/PanelBlank corner0=58,152,40
Quit/PanelBlank corner1=1464,152,40
Quit/PanelBlank corner2=60,818,40
Quit/PanelBlank corner3=1462,818,40
Quit/PanelBlank paper={X=104,Y=198,Width=1354,Height=616} badge={X=594,Y=247,Width=372,Height=91} corners=40 glyph=46 doodle=34 gap=23
```

- 검수: 8장 저장 후 재열어 한글 철자(게임 종료 / 메인 메뉴 / 일시정지 / 설정 / 닉네임 입력 / 게임 설명 / 랭킹), 빈 간판의 커피잔 하나, 모서리 잘림, 캔버스 크기·전체 알파 동일, 불투명 종이, 설정 구분선 RGBA 동일을 확인했다. 저장소에서는 지정 8개 PNG와 6개 Generation.md만 이번 작업으로 변경했다. 버튼·코드·씬·프리팹·.asset·.meta·docs는 작업 시작 시점 그대로다.
- 실제 표시 크기 1000×650 / 1000×650 / 1100×710 / 700×640 / 1158×869 / 820×580 / 1400×900 / 1080×840로 8장을 축소하여 한 줄에 배치한 미리보기: `C:/Users/k9425/AppData/Local/Temp/CafeTimeModalUnify20261208/ModalDisplayPreview.png` (8500×1010, 저장소 밖). 원본 사본·측정값·작업 스크립트도 같은 임시 폴더에 보관했다.
- Unity 후속 확인: Unity **6000.6.4f1**에서 자동 재임포트 후 타이틀·일시정지·확인 창을 열어 기존 메시지/버튼과의 간격 및 닫기 버튼 겹침을 확인한다. 실제 Unity Play 검증은 수행하지 않았다.

- 저장소 검사 결과: 추적 파일 2,940개 검사 통과(종료 코드 0). Windows Git Bash의 파일별 외부 호출 지연으로 원본 직접 실행은 중단하고, 저장소 검사 파일은 수정하지 않은 채 임시 사본에서 dirname/basename/cut을 동등한 셸 경로 계산으로, wc를 실행 직전 실제 파일 크기 캐시로 대체했다. .meta·금지 폴더·50MB 제한·코드 namespace/타입·Core 의존성·ADR 검사 조건과 grep 검사는 원본 그대로다. git diff --check도 통과했다.
