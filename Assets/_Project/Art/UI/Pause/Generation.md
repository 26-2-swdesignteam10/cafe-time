Generated with OpenAI built-in image_gen. Style reference: Assets/_Project/Art/UI/Stations/PickupPanel.png; Assets/_Project/Art/UI/Pos/Panel.png, ConfirmButton.png, DeleteButton.png; Assets/_Project/Art/UI/OpenPrep/ConfirmUnbought.png.

Prompt set: Production Unity sprites for a cozy Korean pixel art cafe game. Crisp stepped pixel outlines; warm walnut, honey gold and cream palette; transparent backgrounds; fully visible edges with padding.

대상: SFR-023 일시정지 메뉴. 기존 스타일 및 사용자 지정 크기를 적용했으며 새 설계 결정은 없다.

- 패널 1400×1280px, 버튼 840×192px, 확인 메시지 2112×745px. 패널·버튼은 균일한 8px 외부 투명 여백. 패널 내부는 완전 불투명 크림, 제목 아래 내용은 비어 있다.
- 제작 후처리: 최근접 보간으로 크기·여백을 맞췄다. 패널·설정 버튼의 투명 생성본은 내부까지 지워져 제외하고, 단색 시안 배경으로 재생성한 뒤 외부 배경만 알파 0으로 처리했다. 시안은 최종 화면에 표시되지 않는다.
- ConfirmMainMenu.png: 다크 커피 #380F00 + 크림 #FCF0CA. 참조의 첫 줄 y=227..327(101px), 둘째 줄 y=416..517(102px)에 맞춰 각 줄을 가운데 정렬했다. 문구는 "오늘 진행한 영업은 저장되지 않습니다." / "메인 메뉴로 돌아가시겠습니까?". 최종 한글·공백·문장부호를 눈으로 검수했다.

- Panel.png:
  - Prompt: Production Unity sprites for a cozy Korean pixel art cafe game. Crisp stepped pixel outlines; warm walnut, honey gold and cream palette; transparent backgrounds; fully visible edges with padding. ONE pause menu panel target1400x1280. Match PickupPanel.png, near square wooden walnut frame, gold inner line. Physical opaque CREAM PAPER completely fills whole inside. Exact title "일시정지" dark coffee painted at top center with TWO small coffee beans. Rest is uninterrupted cream paper #FAEAC2, EMPTY of content. No hole or transparent center, no vignette. Front view crisp stepped edges. Use a flat pure cyan #00FFFF backdrop OUTSIDE wooden object ONLY for later production alpha key, even padding. All interior absolutely opaque cream. No cyan inside panel.
- ContinueButton.png:
  - Prompt: Production Unity sprites for a cozy Korean pixel art cafe game. Crisp stepped pixel outlines; warm walnut, honey gold and cream palette; transparent backgrounds; fully visible edges with padding. ONE honey amber PRIMARY button, PNG840x192 display420x96. Exact centered bold pixel Korean "계속하기" (계 / 속 / 하 / 기). Same family as Pos/ConfirmButton.png, walnut bevel edge, honey amber #DF7015 face, #F1C97D highlight top-left, dark coffee #380F00 text. Wide short proportions840:192, even8px transparent padding. No icon, no ornament, no extra text.
- SettingsButton.png:
  - Prompt: Production Unity sprites for a cozy Korean pixel art cafe game. Crisp stepped pixel outlines; warm walnut, honey gold and cream palette; transparent backgrounds; fully visible edges with padding. ONE cream SECONDARY button target840x192 wide4.375:1. Match DeleteButton.png bevels and palette exactly. Exact dark coffee centered Korean "설정". Cream #FCF0CA face completely solid clean opaque, no spots or holes. Walnut bevels, crisp stepped pixels, top-left highlight. Flat pure cyan #00FFFF backdrop ONLY outside object for later production alpha key. Even8px margin, no cyan inside, no icons or ornaments.
- MainMenuButton.png:
  - Prompt: Production Unity sprites for a cozy Korean pixel art cafe game. Crisp stepped pixel outlines; warm walnut, honey gold and cream palette; transparent backgrounds; fully visible edges with padding. ONE cream SECONDARY button, PNG840x192 display420x96. Exact centered bold pixel Korean "메인 메뉴로" (메 / 인 SPACE 메 / 뉴 / 로). Same family as Pos/DeleteButton.png but match proportions ContinueButton, walnut bevel edge, cream #FCF0CA face, dark coffee #380F00 text. Wide short proportions840:192, even8px transparent padding. No icon, no ornament, no extra text.
- ConfirmMainMenu.png:
  - Prompt: Production Unity sprites for a cozy Korean pixel art cafe game. Crisp stepped pixel outlines; warm walnut, honey gold and cream palette; transparent backgrounds; fully visible edges with padding. Match attached ConfirmUnbought.png canvas2112x745 and same glyph size and positions EXACTLY. Replace its two centered lines with EXACT Korean: line1 "오늘 진행한 영업은 저장되지 않습니다." line2 "메인 메뉴로 돌아가시겠습니까?". First line y227..328, second y416..518. Flat dark coffee #380F00 fill, cream #FCF0CA thin outline, bold squared pixel Hangul. Absolutely clean 2-color text, NO shadow, distress, fringe, speckles, texture or ornaments. Alpha-transparent background, no panel. Check every syllable and question mark.


## 2026-11-12 Jua 재조판 (ADR-0026)

- 도구: Python / Pillow의 Jua-Regular.ttf 조판(4배 안티앨리어싱, Lanczos 축소). 바탕이 필요한 파일은 주변 재질 표본 복원 또는 NumPy 확산 인페인트를 사용했다. 글리프를 1px 굵게 만들거나 최근접 보간하는 도트 처리는 하지 않았다.
- 스타일 참조: 이 폴더의 작업 직전 PNG, `Assets/_Project/Art/Fonts/Jua-Regular.ttf`, `docs/ART_STYLE.md` 4장, 승인 ADR-0026. 기존 Galmuri11 조판·AI 글자 설명은 이 절로 대체하며, 과거 기록은 삭제하지 않았다.
- 문구·공백·문장부호는 작업 직전 실제 PNG와 생성 기록을 대조했다. 고정 문구만 재조판하고 가변 게임 값은 새로 넣지 않았다. 글자 없는 그림·아이콘·이미 제거된 패널 제목은 그대로 보존했다.
- Jua에 없는 가운뎃점(`·`)은 같은 Jua의 마침표 글리프를 가운데 높이에 배치했다. 다른 폰트의 글리프를 섞지 않았다.

| 파일 | 고정 문구 | 채움 높이 | 채움색 | 외곽선 | 처리 방식 | 캔버스 (전 → 후) |
|---|---|---:|---|---|---|---|
| ConfirmMainMenu.png | 오늘 진행한 영업은 저장되지 않습니다. / 메인 메뉴로 돌아가시겠습니까? | 84px | #380F00 | #FCF0CA 3px | Pillow Jua 조판 (투명 캔버스·기존 장식 보존) | 2112×745 |
| ContinueButton.png | 계속하기 | 72px | #380F00 | 없음 | 주변 픽셀 확산 인페인트로 옛 글자·외곽선 마스크 복원 + Pillow Jua 조판 | 840×192 |
| MainMenuButton.png | 메인 메뉴로 | 72px | #380F00 | 없음 | 주변 픽셀 확산 인페인트로 옛 글자·외곽선 마스크 복원 + Pillow Jua 조판 | 840×192 |
| SettingsButton.png | 설정 | 72px | #380F00 | 없음 | 주변 픽셀 확산 인페인트로 옛 글자·외곽선 마스크 복원 + Pillow Jua 조판 | 840×192 |
| Panel.png | 일시정지 | 96px | #380F00 | 없음 | 주변 픽셀 확산 인페인트로 옛 글자·외곽선 마스크 복원 + Pillow Jua 조판 | 1400×1280 |

- 검수: 완성 PNG에서 한글 철자·공백·문장부호와 잘림을 눈으로 확인했다. 그림 포함 PNG는 지정 글자 영역 밖의 RGBA가 원본과 일치하고 알파·캔버스 크기가 동일한지 검사했다. 투명 라벨의 높이는 모두 유지했다. `.meta`, 코드, 씬, 프리팹, `.asset`, `docs/`는 수정하지 않았다. Unity에서 재임포트한 뒤 실제 표시 크기의 가독성과 라벨 폭 증가에 따른 배치를 확인해야 한다.

## 2026-12-08 빈티지 레트로 모달 통일

- 도구: 내장 ImageGen(파일별 생성·편집), PowerShell / System.Drawing(크기·기하 정합, 불투명 종이 복원, 팔레트·알파 정리, 실제 Jua 조판). 파일 하나씩 저장·재열기 검수 후 다음 파일을 작업했다.
- 스타일 참조: 완성한 `Art/UI/Quit/Panel.png`, `Yes.png`, `No.png`가 직접 기준. 작업 전 Pause PNG 및 `Art/Sprites/Cafe/Counter.png`, `Table.png`, `Booth.png`, `StationPickup.png`, `Decor/Chalkboard.png`; 폰트 `Art/Fonts/Jua-Regular.ttf`. 기존 승인 ADR-0072 적용; docs·ADR 변경 없음.
- 공통 프롬프트: Production Unity sprites for a cozy Korean pixel art cafe game. Crisp stepped pixel outlines; warm walnut, honey gold and cream palette; transparent backgrounds; fully visible edges with padding. Match finished Quit walnut/brass family. Outline #380F00, walnut #5D2608/#90471B/#B5652B, brass #B8892E/#E3B65A. Flat 2–3 tone blocks, top-left light. No gradient, noise, dithering, blur, floral patterns, wreaths, button leaves or dots. Center blank for actual Jua typesetting. Final alpha 0/255, transparent RGB zero.

| 파일 | 크기 | 파일별 프롬프트·최종 조판 |
|---|---|---|
| Panel.png | 1400×1280 | Preserve body bbox (8,8)–(1392,1272), opaque cream paper rect (101,101)–(1298,1185). Four small brass corners and one thin brass rule. Replace title and beans with centered green chalkboard, thin walnut rim, two brass nails, cream chalk cup left and leaf right. Empty solid #FAEAC2 paper. 간판을 (320,108)–(1080,242)에 정합. “일시정지” Jua 80px, 중심 (700,175), #FCF0CA. 내부 투명 구멍·번짐을 제거하고 불투명 단색 종이를 복원했다. |
| ContinueButton.png | 840×192 | ONE primary rounded rectangle; bbox (8,8)–(832,184), walnut bevel and thin brass inset. Flat amber #DF7015, #EE9A3C highlight, #B5560E shadow, no icons. “계속하기” Jua 72px, 중심 (420,96), #FCF0CA + #5D2608 외곽 2px. |
| SettingsButton.png | 840×192 | ONE secondary rounded rectangle; same bbox and walnut/brass family, flat cream #FCF0CA, #F7DCA5 shadow, no icons. “설정” Jua 72px, 중심 (420,96), #380F00. |
| MainMenuButton.png | 840×192 | ONE secondary rounded rectangle; same bbox and walnut/brass family, flat cream #FCF0CA, #F7DCA5 shadow, no icons. 최종 프레임은 완성한 SettingsButton.png를 재사용하고 “메인 메뉴로” Jua 72px, 중심 (420,96), #380F00으로 조판했다. |

좌상단 원점, 오른쪽·아래 끝 제외. 실루엣은 알파 128 이상으로 측정했다.

| 측정 항목 | 전 | 후 |
|---|---|---|
| 패널 바깥 실루엣 | (8,8)–(1392,1272) | 동일 |
| 종이 영역 기준 rect | (101,101)–(1298,1185) | 동일, 완전 불투명 |
| 제목·콩 장식의 세로 범위 | y115–242, 높이 127px | 칠판 y108–242, 높이 134px; 경계·높이 차이 7px 이내 |
| 버튼 실루엣 (세 파일) | (8,8)–(832,184) | 동일 |

- 철자 육안 확인: **일시정지 / 계속하기 / 설정 / 메인 메뉴로**. 새 아이콘은 추가하지 않았다. ConfirmMainMenu.png는 작업 전과 바이트 단위로 동일하다.
- Unity 6000.6.4f1에서 임포트 후 700×640 창의 제목과 기존 버튼 배치, 메인 메뉴 확인 창 전환을 Play로 확인한다. 코드·씬·프리팹·.asset·.meta·docs는 직접 수정하지 않았다.


### 통일 보정

- 2026-12-08 후속 지시 적용: 틀 목표는 이전 20이 아닌 **40 표시px**(진한 바깥 외곽 포함). 종이의 바깥 확장은 제한하지 않고, 안쪽 축소는 변마다 12 표시px 이하로 제한했다. 기존 캔버스와 전체 알파 실루엣은 픽셀 단위로 보존했다.
- 도구: 내장 ImageGen으로 8개 편집 후보 생성 후 PowerShell / System.Drawing으로 치수 정합·원래 나무 재질 재배치·Jua 조판. 생성 후보를 그대로 덮어쓰지 않고, Quit 후보의 황동 조각과 작업 시작 시점 Quit의 나무·간판·낙서를 공통 원본으로 합성했다. 폰트는 `Art/Fonts/Jua-Regular.ttf`. 후보의 황동은 기존 팔레트에 맞췄으며 종이는 #FAEAC2, 칠판은 #2B3A33, 글자는 #FCF0CA를 유지했다.
- 스타일 참조: 이 폴더 작업 시작 시점 Panel PNG, `../Quit/Panel.png`, Quit 생성 기록의 2026-12-08 절, `docs/ART_STYLE.md`, 승인 ADR-0072. docs 및 ADR 변경 없음.
- 공통 편집 프롬프트: Production Unity sprites for a cozy Korean pixel art cafe game. Edit the existing panel; preserve exact canvas, outer silhouette, opaque cream paper, palette and original sign center. Display scale s: walnut frame including outline 40/s source px; paper inward shrink at most 12/s source px, outward expansion unrestricted. Brass corners 28/s square, one brass inner rule 3/s. Chalkboard height 64/s, width at least 260/s, walnut rim 4/s and two brass nails. Actual Jua cream title visible height 32/s; chalk cup and leaf height 24/s, title gap at least 16/s. Preserve Settings division coordinates and keep Settings/Ranking close-button spaces empty. Crisp stepped pixels; no gradients, flowers, buttons or new content.
- 파일별 프롬프트 차이: Panel.png: “일시정지”, 배율 0.50.

모든 치수는 지시의 배율을 곱한 **표시px**다. 정수 그림 픽셀 반올림 오차는 최대 0.4 표시px다. 틀은 종이 직선부의 **좌/상/우/하** 순서이며, 간판·제목과 모서리 장식은 제외한다. 모서리 전 수치는 좌상단 장식의 외곽을 포함한 수동 측정 약값, 후 수치는 네 장식의 공통 외곽 배치 상자다. 글자는 실제 크림 채움 경계로 측정했다.

| 파일 | 틀 좌/상/우/하 전 → 후 | 황동 모서리 전 → 후 | 간판 폭×높이 전 → 후 | 제목 채움 높이 전 → 후 |
|---|---|---|---|---|
| Pause/Panel.png | 46.5/46.5/47/43.5 → 40/40/40/40 | 약 30×29.5 → 28×28 | 380×67 → 260×64 | 39.5 → 32 |

- 황동 안쪽 선은 그림 픽셀로 3/s를 반올림했다(최종 2.8~3.2 표시px). 원래 재질의 이전 안쪽 선은 제거하여 새 선과 중복되지 않게 했다. 간판 나무 테도 4/s로 정합했다. 낙서는 23.8~24.32 표시px, 글자와의 간격은 올림하여 16~16.2 표시px다. 빈 간판은 낙서 하나만 중앙에 두었다.
- 간판 중심은 전과 같은 좌표로 유지했다(정수 배치 오차 최대 그림 0.5px). 폭의 최소값은 올림하여 모든 간판이 260 표시px 이상이다. 나무·황동은 최근접 보간, 글자는 표시 높이 약 32px의 Jua 윤곽을 만든 뒤 배율에 맞춰 최근접 보간하여 표시 도트 크기를 맞췄다.

최종 그림 좌표(왼쪽 위 원점, 끝 제외):

```text
Pause/Panel corner0=38,38,56
Pause/Panel corner1=1306,38,56
Pause/Panel corner2=37,1187,56
Pause/Panel corner3=1307,1187,56
Pause/Panel paper={X=88,Y=88,Width=1224,Height=1104} badge={X=440,Y=111,Width=520,Height=128} corners=56 glyph=64 doodle=48 gap=32
```

- 검수: 8장 저장 후 재열어 한글 철자(게임 종료 / 메인 메뉴 / 일시정지 / 설정 / 닉네임 입력 / 게임 설명 / 랭킹), 빈 간판의 커피잔 하나, 모서리 잘림, 캔버스 크기·전체 알파 동일, 불투명 종이, 설정 구분선 RGBA 동일을 확인했다. 저장소에서는 지정 8개 PNG와 6개 Generation.md만 이번 작업으로 변경했다. 버튼·코드·씬·프리팹·.asset·.meta·docs는 작업 시작 시점 그대로다.
- 실제 표시 크기 1000×650 / 1000×650 / 1100×710 / 700×640 / 1158×869 / 820×580 / 1400×900 / 1080×840로 8장을 축소하여 한 줄에 배치한 미리보기: `C:/Users/k9425/AppData/Local/Temp/CafeTimeModalUnify20261208/ModalDisplayPreview.png` (8500×1010, 저장소 밖). 원본 사본·측정값·작업 스크립트도 같은 임시 폴더에 보관했다.
- Unity 후속 확인: Unity **6000.6.4f1**에서 자동 재임포트 후 타이틀·일시정지·확인 창을 열어 기존 메시지/버튼과의 간격 및 닫기 버튼 겹침을 확인한다. 실제 Unity Play 검증은 수행하지 않았다.

- 저장소 검사 결과: 추적 파일 2,940개 검사 통과(종료 코드 0). Windows Git Bash의 파일별 외부 호출 지연으로 원본 직접 실행은 중단하고, 저장소 검사 파일은 수정하지 않은 채 임시 사본에서 dirname/basename/cut을 동등한 셸 경로 계산으로, wc를 실행 직전 실제 파일 크기 캐시로 대체했다. .meta·금지 폴더·50MB 제한·코드 namespace/타입·Core 의존성·ADR 검사 조건과 grep 검사는 원본 그대로다. git diff --check도 통과했다.

## 2026-12-09 메인 메뉴 확인 문구 여백 크롭

- 도구: Python / Pillow / NumPy. 새 이미지 생성·조판은 수행하지 않았다.
- 대상: `ConfirmMainMenu.png`. 큰 투명 여백 때문에 화면에서 글자가 작게 보이는 문제를 줄이기 위해 내용 경계에 사방 정확히 8px 투명 여백만 남겼다.
- 후처리: 원본 2112×745 RGBA의 알파가 0보다 큰 내용 경계는 (363,253)–(1748,492), 크롭 영역은 (355,245)–(1756,500)이다. 오른쪽·아래 좌표는 제외 경계다. 리샘플링·재조판·글자 픽셀 변경 없이 캔버스만 잘라 원본 파일에 저장했다.
- 최종 크기: **1401×255 RGBA**. 내용 경계는 (8,8)–(1393,247)이며, 상하좌우 투명 여백은 각각 정확히 8px이다.
- 검수: 크롭 전후 내용 영역의 모든 RGBA 픽셀이 동일함을 배열 비교로 확인했다. 두 줄 한글 문구·줄 간격·글자 크기·외곽선은 보존했다. Unity 6000.6.4f1에서 재임포트 후 확인 창의 실제 표시 크기와 배치를 확인한다. `.meta`는 수정하지 않았다.

## 2026-12-09 ConfirmMainMenu.png 여백 자르기

- 2112×745 캔버스에 글씨가 가운데 작게 있어 확인 창(800×110 칸)에서 글씨가 약 12px로 보였다. 투명 여백만 잘라 내용 영역 + 사방 8px 투명 여백으로 맞췄다 (Python Pillow, Codex). 글자 픽셀은 바꾸지 않았고, 잘라 낸 뒤 내용의 RGBA 픽셀이 원본과 같은 것을 확인했다.
- 최종 크기: 1401×255px, RGBA PNG. 화면에서 글씨 높이 약 36px.
