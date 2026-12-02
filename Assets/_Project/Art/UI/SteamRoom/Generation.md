# 우유 스티밍 창 아트·배치 (2026-11-19)

- 날짜: **2026-11-19**.
- 도구: OpenAI 내장 **image_gen.imagegen** 원화 생성·완드 상태 편집. Python 3 / Pillow로 크롭·크기 정규화·알파 정리·Jua 조판·검수 합성.
- 스타일 참조: ../DrinkTools/Panel.png, MilkCarton.png, MilkCartonPour.png, MilkStream0~7.png, WeightPlate.png; ../DrinkRoom/BigCupCeramic.png, EmptyButton.png, Panel.png, Shelf.png; docs/ART_STYLE.md 1·4·9장.
- 기기 작업 창 예외인 **부드러운 일러스트 / Bilinear**, 왼쪽 위 조명, 크림·세이지·따뜻한 오크·스테인리스. ART_STYLE의 같은 예외 목록에 SteamRoom을 추가했다.
- PNG와 배치 설계 납품이다. 런타임·빌더·씬·프리팹·GameBalance·메뉴/레시피는 변경하지 않았다. 새 ADR 없음(요청된 아트·배치 사양 이행). 기존 PNG를 덮어쓰거나 .meta를 직접 만들지 않았다.

## 조작

사용자가 고른 **피처에 우유 붓기 → 스팀 → 컵에 붓기** 순서를 하단 왼쪽부터 배치했다. **글자가 있는 버튼 자체를 길게 누른다.** 도구 그림은 상태 표현이며 누름 영역이 아니다. 우유팩·피처가 기울어도 버튼 위치는 유지한다.

- MilkButton: 누르는 동안 피처에 우유 투입. 기존 기울인 우유팩과 기존 MilkStream 사용.
- SteamButton: 누르는 동안 완드 노브 열림·증기·온도계 상승. **60~70℃ 띠를 보고 놓는다.**
- PourButton: 누르는 동안 피처를 컵 위로 들어 기울이고 스팀 우유 줄기 표시.
- EmptyButton: 피처 바로 아래 보조 버튼. **짧게 클릭해 피처만 비운다.** 컵 비우기가 아니다.
- 닫기는 기존 공용 X. 창 제목은 넣지 않는다. 요청된 한 줄 안내는 이 새 하위 창에만 둔다.
- 피처 g·온도 ℃·저울 g는 TMP. 납품 PNG에는 예시 값이 없다. 온도계 0~90 눈금과 안내의 60~70은 고정 이미지다.
- 실제 투입/가열 속도·판정 조건·자동 종료 등 게임 수치는 이번 아트 설계에서 정하지 않는다.

## 공통 프롬프트

문서 기본 시작 문장: “Production Unity sprites for a cozy Korean pixel art cafe game. Crisp stepped pixel outlines; warm walnut, honey gold and cream palette; transparent backgrounds; fully visible edges with padding.”

이번 기기 창에서는 위 픽셀 규칙 대신 다음 예외 프롬프트를 적용했다:

> Use case: stylized-concept. Production Unity sprites for a cozy Korean pixel art cafe game. Reference is style reference only: match smooth softly painted realistic game equipment, NOT pixels. Warm light from upper left, 3/4 view slightly above, thin warm gray outlines, brushed stainless steel with subtle beige reflections, no text, no numbers, no logos. Actual transparent background. Fully visible with padding.

고정 문구는 Jua-Regular.ttf로 조판했다. **℃ 한 글자는 Jua에 글리프가 없어 맑은 고딕 Bold로 조판**했다. 한국어·숫자는 Jua. TMP에도 ℃를 표시할 수 있는 폴백 글리프가 필요하며 폰트 에셋은 이번에 수정하지 않았다.

## 파일별 프롬프트·규격

아래 지시는 공통 스타일에 덧붙인 개별 요청이다. 크기는 최종 PNG 원본 픽셀이다.

| 파일 | 파일별 프롬프트 / 후처리 | 크기 |
|---|---|---|
| Panel.png | “EMPTY UI backdrop matching reference walnut/gold frame, cream wall and honey wood counter. Aspect 11:7. Counter back edge at 64% height, footer recess below 83%. Subtle steam-station feeling from brushed steel backsplash on far LEFT only, no equipment, objects, text, labels or buttons. Same upper-left lighting and border thickness. Fully opaque interior.” RGBA 변환·리샘플링. | 2200×1400 |
| Pitcher.png | “Single milk steaming pitcher. Broad stout conical body, rounded bottom, open oval top, spout RIGHT, handle LEFT. Empty interior clearly visible, no milk. Upright.” 알파 경계 크롭·12px 여백 공통 캔버스. | 512×512 |
| PitcherMilk.png | “Upright pitcher containing creamy white milk with tiny microfoam visible in oval mouth, identical shape to empty version.” 같은 캔버스. 담김 한 장으로 양 표현 생략. | 512×512 |
| PitcherPour.png | “Pitcher rotated clockwise 55 degrees, pouring spout points DOWN RIGHT, milk at spout but no detached stream. Entire object visible.” 컵 위로 들었을 때 별도 작은 사각형으로 표시. | 512×512 |
| SteamWand.png | “Isolated espresso machine steam wand. Tall slim chrome curved pipe from small mounting plate at TOP RIGHT, descends leftward, tip at BOTTOM CENTER. Black heatproof grip, round black valve knob. No machine body, pitcher, steam or text. Closed valve, small brass pointer vertical.” | 304×480 |
| SteamWandOn.png | 닫힌 완드를 편집 대상으로 지정: “Preserve EXACT image size, transparency, chrome pipe geometry, mounting plate, black grip and tip coordinates. ONLY rotate tiny GOLD POINTER on black knob 45 degrees clockwise, pointing up-right. No steam, text or glow.” | 304×480 |
| Steam0.png | “ONE soft white vapor animation sprite, frame 0 of four. Three delicate wispy ribbons rising from bottom center, curling left in compact S curves. Low alpha, fine soft edges dissolving at top. No objects, text, cloud blob or outline.” 알파×0.70·흰 RGB·공통 캔버스. | 256×384 |
| Steam1.png | 같은 프롬프트의 frame 1, “upwards in open curves”. 같은 후처리. | 256×384 |
| Steam2.png | 같은 프롬프트의 frame 2, “slightly right in loose curves”. 같은 후처리. | 256×384 |
| Steam3.png | 같은 프롬프트의 frame 3, “left again with wisps dispersing”. 같은 후처리. | 256×384 |
| SteamedMilkStream0.png | MilkStream0 참조: “SINGLE vertical steamed milk stream for HOT ceramic cup. Narrow continuous cream milk ribbon, foamy edges, tiny bubbles, warm #FFE8C4. No jug, cup, separate droplets or text. Same center and endpoints. Frame 0: smooth narrow.” 중앙 32~68% 크롭·헤이즈 제거·32×192 줄기를 72×192의 x20에 정렬. | 72×192 |
| SteamedMilkStream1.png | 같은 프롬프트의 frame 1, “left edge small ripple”. 같은 정렬. | 72×192 |
| SteamedMilkStream2.png | 같은 프롬프트의 frame 2, “right edge small ripple”. 같은 정렬. | 72×192 |
| SteamedMilkStream3.png | 같은 프롬프트의 frame 3, “slightly fuller creamy ribbon”. 같은 정렬. | 72×192 |
| ThermoFrame.png | “Empty vertical ivory thermometer frame, rounded corners, fine brass rim. Transparent well along LEFT half. RIGHT half empty cream for manually typeset 0 to 90 C ticks. No text, numbers, ticks, bulb or fluid.” Jua로 0~90 숫자·5℃ 보조/10℃ 주 눈금 조판. 60~70℃ 세이지 띠와 투명 채움 창 정규화. | 192×672 |
| ThermoFill.png | “Separate plain warm copper thermometer fill bar, no marks or text.” 단순 채움용이므로 Pillow로 가로 명암만 있는 불투명 막대 제작. 높이를 잘라도 이음새 없음. | 28×1080 |
| MilkButton.png | 공통 버튼 원화: “Match reference EXACT sage green enamel pill, honey gold double rim, bevel, upper-left highlight. One wide empty capsule on transparency, no text or icons.” Jua 58px **우유 붓기** 조판. | 480×128 |
| SteamButton.png | 같은 버튼 원화, Jua 58px **스팀**. | 480×128 |
| PourButton.png | 같은 버튼 원화, Jua 58px **컵에 붓기**. | 480×128 |
| EmptyButton.png | 같은 원화의 보조 버튼, Jua 46px **비우기**. | 300×88 |
| Hint.png | **피처에 우유를 붓고 60~70℃로 스팀하세요**. Jua 56px·다크 커피/크림 외곽선·8px 여백·투명 배경. | 942×72 |
| LabelPitcher.png | **피처**, Jua 56px·같은 라벨 규격. | 106×72 |
| LabelTemperature.png | **온도**, Jua 56px·같은 라벨 규격. | 106×72 |

원화 알파를 보존했으며 줄기 주변 헤이즈는 a'=max(0,a−80)×255/175로 정리했다. 완전 투명 픽셀 RGB는 0. 모든 최종 PNG는 RGBA.

## 스팀 창 배치표

**1100×700, 왼쪽 위 원점.** 기존 재료 작업 창처럼 창 전체를 **1.3배** 표시한다. 아래 좌표에 미리 1.3을 곱하지 않는다. 원본 전체 캔버스의 투명 여백을 포함하며 가시 경계만 자동 재정렬하지 않는다.

| 요소 | x | y | w | h | 비고 |
|---|---:|---:|---:|---:|---|
| Panel | 0 | 0 | 1100 | 700 | 불투명 내부 |
| Stations/Close.png | 1000 | 36 | 64 | 64 | 기존 공용 X |
| Hint | 80 | 66 | 471 | 36 | 한 줄, 1/2 표시 |
| 기존 MilkCarton | 55 | 210 | 360 | 288 | 우유 붓기 이외 |
| 기존 MilkCartonPour | 20 | 112 | 360 | 288 | 우유 붓기 중 교체 |
| 기존 MilkStream0~7 | 326 | 234 | 36 | 78 | 중심 (344,234) → 피처 입구 (344,312) |
| Pitcher / PitcherMilk | 250 | 248 | 248 | 248 | 빈 상태 / 담김 상태 교체 |
| SteamWand / SteamWandOn | 330 | 100 | 152 | 240 | 노브 상태만 교체. 끝 약 (401,326) |
| Steam0~3 | 296 | 112 | 192 | 230 | 스팀 중만 표시 |
| PitcherPour | 610 | 100 | 160 | 160 | 컵 위로 들어 옮긴 표현. 원위치 피처 숨김 |
| SteamedMilkStream0~3 | 743.25 | 190.625 | 36 | 155.375 | 아래 HOT 컵 접점 설명 참고 |
| **기존 HOT 큰 컵** | **616** | **164** | **256** | **320** | DrinkRoom/BigCupCeramic, 위치 고정 |
| **기존 무게 판** | **594** | **445** | **300** | **105** | DrinkTools/WeightPlate, 위치 고정 |
| ThermoFrame | 512 | 170 | 96 | 336 | 컵 왼쪽 |
| ThermoFill 전체 기준 | 540 | 202 | 9 | 270 | 아래→위, 프레임 투명 창으로 클리핑 |
| LabelPitcher | 270 | 499 | 53 | 36 | TMP 왼쪽 |
| LabelTemperature | 510 | 512 | 53 | 36 | TMP 위 |
| MilkButton | 64 | 598 | 240 | 64 | 주 조작 1 |
| SteamButton | 344 | 598 | 240 | 64 | 주 조작 2 |
| PourButton | 624 | 598 | 240 | 64 | 주 조작 3 |
| EmptyButton | 330 | 538 | 150 | 44 | 피처 값 아래 보조 조작 |

### HoldButton / 클릭 사각형

| 동작 | 입력 | x,y,w,h |
|---|---|---|
| 피처에 우유 붓기 | HoldButton | **64,598,240,64** |
| 스팀 | HoldButton | **344,598,240,64** |
| 컵에 붓기 | HoldButton | **624,598,240,64** |
| 피처 비우기 | 일반 클릭 | **330,538,150,44** |
| 닫기 | 일반 클릭 | **1000,36,64,64** |

움직이는 도구·증기·줄기·라벨·온도계는 raycast를 받지 않는다. HoldButton 사이 간격 40, 피처 비우기와 주 버튼 사이 간격 16.

### HOT 컵 줄기·레이어

- PitcherPour 원본 주둥이 약 **(484,290)** → 표시 **(761.25,190.625)**.
- 줄기의 원본 중심 x36을 출구에 맞추고 HOT 잔 입구 안쪽 **(761.25,346)**까지 **155.375** 길이로 표시한다. 컵 캔버스 위쪽의 투명 여백은 입구가 아니다.
- 같은 RectTransform에서 프레임만 교체해 중심과 양 끝점을 유지한다.
- 컵 그림 → 기존 CupCeramicSurface(내용물 색) → 피처·줄기. 줄기는 앞벽을 관통하지 않고 액면 안에서 끝난다.
- 원위치 피처 → 완드 → 증기 순서. 우유팩 줄기 아래끝은 피처 입구에 접한다.
- 프레임 시퀀스 제안: **0,1,2,3,2,1** 양방향. 생성 프레임의 루프 경계를 완화하는 표시 지침이며 가열 수치를 정하지 않는다.

### 온도계

- 채움 전체 사각형 **x540~549, y202~472**. 프레임 투명 창 안에 놓는다.
- **0℃ = y472 (아래), 90℃ = y202 (위)**. y(T)=472−3×T, 높이=270×clamp(T/90,0,1).
- **60℃ = y292, 70℃ = y262**. 강조 띠 y262~292.
- 막대는 아래 앵커/피벗으로 세로 fill 또는 클리핑. ThermoFrame을 위에 고정.
- 프레임 원본 기준점 **y604 (0), y64 (90)**. 주 눈금 60px(표시30), 보조 30px(표시15).
- 검수용 65℃ 채움은 y277~472로 적정 띠에 들어간다.

### TextMeshPro 동적 값

모두 Jua SDF·가운데 정렬·자동 크기 조정 끔·줄바꿈 끔. 글자 크기는 1.3배 확대 전 기준. **℃ 글리프 폴백 필요**.

| 값 | x | y | w | h | 글자 크기 | sRGB 색 | 검수 예 |
|---|---:|---:|---:|---:|---:|---|---|
| 피처 우유 g | 325 | 492 | 165 | 38 | 28 | #5A3520FF | 180 g |
| 온도 ℃ | 510 | 552 | 100 | 36 | 28 | #5A3520FF | 65 ℃ |
| 컵 저울 g | 690 | 508 | 108 | 22 | 20 | #3B2A20FF | 120 g |

동적 숫자는 검수 미리보기에만 합성했다.

## 음료 제조실 진입 버튼

**1600×900, 왼쪽 위 원점.**

| 요소 | 경로 | x | y | w | h |
|---|---|---:|---:|---:|---:|
| 버튼 및 일반 클릭 영역 | ../DrinkRoom/SteamButton.png | **1080** | **80** | **330** | **90** |
| 가운데 라벨 | ../DrinkRoom/LabelSteam.png | 1178 | 103 | 134 | 44 |

- 버튼 원본 660×180. 위 파일별 공통 버튼 프롬프트와 같은 원화. 기존 EmptyButton을 스타일 참조로 생성한 세이지/금테 캡슐.
- 라벨 원본 268×88. **스팀 피처**, Jua72px·다크 커피/크림 외곽선·투명 PNG. 버튼 중심 **(1245,125)**에 1/2 크기로 표시.
- 선반 (100,200,920,660), 컵·저울 조작 영역 (1110,184,360,486), 비우기 (1050,712,220,80), 완성 (1290,707,260,90) 유지.
- 버튼 아래끝 y170과 컵·저울 위끝 y184 사이 **14px**. 버튼 오른끝 x1410과 닫기 x1500 사이 **90px**. 선반 오른끝 x1020으로 가로도 겹치지 않는다.

## 내용물 색

docs/ART_STYLE.md 9장에 **milk_steamed = #FFE8C4FA** 추가. 기존 milk #FFF4DEFA보다 따뜻한 크림이다. 검수에서는 기존 CupCeramicSurface의 알파로 합성했다. 새 컵 그림·마스크·런타임 재료 등록은 만들지 않았다.

## 미리보기·검수

저장 폴더: C:/Users/k9425/AppData/Local/Temp/claude/bd37fc10698b196c/3c877158-9d17-4156-bff5-e3db1a17f799/scratchpad/steam/

- **SteamRoomPreview.png**: 3300×744. 1100×700 창 3개 가로 배치. 위44px는 검수용 상태 제목이며 창 좌표에 포함하지 않는다. 왼쪽 우유 붓기 / 가운데 스팀 / 오른쪽 컵에 붓기.
- **DrinkRoomPreview.png**: 1600×900. 기존 패널·선반·컵·저울·하단 버튼과 새 진입 버튼 합성. 선반 재료 아이콘은 생략. 새 버튼은 선반 전체 영역 바깥이다.
- 보조 확대본 SteamRoomDetail.png: 1100×700.
- 검수 합성 build_art.py와 원화 대응 sources.json도 같은 임시 폴더. 게임 임포트 대상이 아니다.
- 육안 확인/수정: 컵·저울 고정 좌표, 붓는 피처가 온도계를 가리던 배치, ℃ 누락 글리프, “우유 붓기 / 스팀 / 컵에 붓기 / 비우기 / 스팀 피처” 철자, 눈금과 채움 기준, 프레임 알파·크기.
- 자동 검사 통과: PNG 총25개(SteamRoom23개 + DrinkRoom2개) 모두 RGBA, 패널 내부·채움 막대 불투명, 나머지 스프라이트 투명 영역 존재, 각 애니메이션4장 크기 일치 및 서로 다른 프레임. 보조 FramesContactSheet.png에서도 증기와 줄기를 육안 확인했다.
- bash .github/scripts/check-repo.sh 통과(추적 파일2281개), 변경 문서 git diff --check 통과. 저장소 스크립트는 추적 파일 기준이므로 새 파일의 .meta 검증은 Unity 임포트 후 수행해야 한다.

## Unity에서 이어 할 일

1. **Unity 6000.6.4f1**로 돌아가 새 파일을 임포트한다. Unity가 폴더·PNG·Generation.md의 .meta를 만들게 한다.
2. Sprite / Single / Full Rect / **Bilinear** / Mip Maps 끔 / Alpha Is Transparency 켬 / 압축 없음. Panel은 Max Size4096(2200px 폭 보존), 나머지는2048.
3. 후속 구현에서 이 표대로 빌더에 배치하고 동적 값은 TMP, ℃는 폴백 글리프를 설정한다. 이번 작업은 코드/씬 연결을 포함하지 않는다.
4. Play에서 1.3배 표시, 누름/놓음, 프레임 교체, 0~90℃ 채움, 60~70℃ 띠, HOT 컵 줄기 접점, 피처 비우기·닫기를 확인한다.


## 2026-12-01 스팀 리얼리티·라떼아트

- 도구: OpenAI 내장 `image_gen.imagegen` (CLI/API 미사용), Python 3.14 / Pillow 12.3.0으로 크기·알파·기하 정규화, Jua 조판, 검수 합성.
- 스타일 참조: 이 폴더의 `Panel.png`, `Pitcher.png`, `SteamWand.png`, `MilkButton.png`, `SteamButton.png`, `ThermoFrame.png`; `../DrinkRoom/BigCupCeramic.png`. 원본들을 육안 확인하고 파일별로 해당 이미지 경로를 생성 도구의 스타일 참조/편집 대상에 전달했다.
- 부드러운 일러스트 / Bilinear 예외. 크림, 세이지, 금테, 따뜻한 스테인리스 반사, 왼쪽 위 조명. 새 PNG 30개와 이 기록만 납품한다. 기존 Hint.png를 포함한 기존 PNG는 보존했다. 코드·씬·프리팹·.meta·docs/ 변경 없음, 새 ADR 없음.
- 아래 표의 PNG는 원본 픽셀이고 배치는 1100×700 창의 표시 좌표다. 크기는 표시의 2배. S 라벨은 ART_STYLE 4장대로 Jua 56px / 원본 높이 72px / 여백 8px이며 절반 표시. HintNew는 요청의 **942×72 원본 기준**을 적용해 표시 471×36이다.
- 모든 최종 PNG는 RGBA. InsetMilk와 FoamFill은 지시대로 전체 불투명 직사각형이며, 나머지는 배경 투명. 완전 투명 픽셀 RGB는 0.

### 공통 생성 프롬프트

> Use case: stylized-concept. Production Unity sprite for cozy Korean cafe equipment work window. Smooth softly painted illustration, NOT pixel art. Upper-left lighting, warm cream and stainless steel, reference images are STYLE references. Actual transparency, no text.

버튼은 `precise-object-edit`로 기존 SteamButton을 편집 대상으로 지정했다. 애니메이션은 같은 스타일 참조로 각 프레임을 별도 호출했다. 서로 다른 에셋을 한 시트로 생성하지 않았다. 아래는 공통 지시에 덧붙인 파일별 프롬프트다. 고정 글자는 생성 원화에 의존하지 않고 실제 Jua-Regular.ttf로 조판했다.

### 파일별 프롬프트·최종 규격

| 파일 | 원본 px | 파일별 프롬프트 / 후처리 |
|---|---|---|
| SteamButtonOff.png | 480×128 | 480x128. EDIT TARGET existing SteamButton.png. Preserve original EXACT capsule silhouette, position, double gold border geometry, original green enamel and lighting. Remove all existing letters, produce empty button with NO TEXT. OFF state like original, softly raised. No icons. 참조: SteamRoom/SteamButton.png. |
| SteamButtonOn.png | 480×128 | 480x128. EDIT TARGET existing SteamButton.png. Preserve original EXACT capsule silhouette, position, double gold border geometry. Remove all existing letters, produce empty button with NO TEXT. ON state: subtly recessed/depressed green enamel center, slightly darker inset inner edges and gentle pale sage luminous center, match reference material. No icons. 참조: SteamRoom/SteamButton.png. |
| InsetFrame.png | 400×480 | 400x480. Overlay frame ONLY matching the inset background reference exactly. Rounded rectangle brushed silver stainless bezel with fine honey gold rim, transparent empty inner opening. At logical 200x240 canvas, absolutely transparent rectangle x30..170 y40..220 with small glass reflection streaks confined to bezel outside liquid area. No solid glass, no background, no text. 참조: SteamRoom/Pitcher.png, SteamRoom/ThermoFrame.png. |
| InsetBack.png | 400×480 | Front orthographic rectangular cross-section viewport of INSIDE a stainless milk pitcher. Rounded rectangular warm silver metallic bezel, fine gold edge, dark stainless interior, soft vertical brushed gradients. No liquid, wand or text. Logical 200×240: liquid reserve x30..170, y40..220 plain dark metal; bezel outside this rectangle. Transparent outer padding. 후처리: 생성된 어두운 금속 내부 텍스처에 공통 InsetFrame을 합성해 프레임 기하 통일. |
| InsetMilk.png | 280×360 | 280x360. A completely opaque FULL RECTANGULAR cross-section texture of heated liquid milk, warm cream #FFE8C4, top slightly lighter #FFF3DF, gentle VERTICAL gradient only, no border, no container, no meniscus, no bubbles, no perspective, no padding; tile fully covers entire rectangular canvas. This will be filled from bottom by code. 참조: SteamRoom/Pitcher.png. |
| InsetFoam.png | 280×80 | 280x80. A wide straight layer of white cream microfoam cross-section, horizontal strip of many very tiny bubbles; no big soap bubbles, no container. White cream #FFF8E9 with subtle shading, soft horizontal top/bottom feathering only, left/right edges straight. Texture must tolerate vertical stretching, no perspective. 참조: SteamRoom/Pitcher.png. |
| InsetWandTip.png | 48×400 | 48x400. Front orthographic stainless steel straight thin vertical steam nozzle rod descending from top canvas edge. Shaft occupies middle 55% width. Polished brushed warm chrome, lower end flares subtly to a small nozzle tip with two tiny dark steam holes. Tip ends exactly at bottom edge, no padding below. Transparent sides, no steam no liquid no jug no text. 참조: SteamRoom/SteamWand.png. |
| CupTop.png | 400×400 | 400x400. EXACT overhead top-down HOT white ceramic coffee cup, match BigCupCeramic ivory glaze with soft upper-left highlights, NO saucer. Espresso crema warm cinnamon brown with tiny crema flecks. CRITICAL geometry logical canvas 200x200: inner liquid circle center (100,100), radius EXACTLY 80. Thin white ceramic rim extends radius 80..90. Small handle RIGHT only, within canvas x188..199, y78..122. Everything else transparent. No milk, latte art, words, perspective, spoon. 참조: DrinkRoom/BigCupCeramic.png. |
| ArtHeart.png | 400×400 | 400x400. ONLY a white microfoam milk HEART latte-art design on TRANSPARENT background. No coffee brown, no cup, no rim, no circle backdrop. Recognizable beautiful single heart with rounded two lobes at top and tapering fine pour-through point at bottom, silky cream white with subtle translucent feathered milk striations. Center logical (100,100), entire design within radius 68 of center. Orthographic top down, softly illustrated real latte milk texture. 참조: DrinkRoom/BigCupCeramic.png. |
| ArtRosetta.png | 400×400 | 400x400. ONLY white microfoam milk ROSETTA leaf latte-art on TRANSPARENT background. No coffee, no cup, no background disc. One fern leaf design with 8 paired curved fine milk lobes and elegant central pour-through tapered stem pointing down. Recognizable symmetrical rosetta, silky white cream subtle feathered edges and fine nested milk ripples. Entire design inside logical center (100,100) radius 70. Orthographic top down. 참조: DrinkRoom/BigCupCeramic.png. |
| ArtBlob.png | 400×400 | 400x400. ONLY a failed latte art patch of milky microfoam on TRANSPARENT background. Irregular asymmetrical soft blurry white cream puddle, diffused translucent feathered edge, a couple of smaller adjoining smudges. NO heart or leaf shape, no cup, no coffee brown, no backdrop. Entire patch inside logical center (100,100) radius 66. Orthographic top down. 참조: DrinkRoom/BigCupCeramic.png. |
| InsetWhirl0.png | 280×360 | 280x360. Animation frame 0 of 4 of milk vortex cross-section overlay. ONLY delicate semi-transparent white flowing curved streaks on genuine transparency, no solid milk/background/container/wand. Elliptical recirculating vortex centered logical (70,95), broad curved flow sweeps downward on right and rises on left, smooth thin organic lines. Frame phase 0 degrees: upper left main stroke, right descending arc. All strokes confined within logical x8..132 y12..170, transparent surrounding canvas. Low opacity 15-45%, softly painted silky milk, not arrows, not spiral viewed from above. Consistent framing and amount of detail for looping. 참조: SteamRoom/Pitcher.png. |
| InsetBubbles0.png | 280×80 | 280x80. Animation frame 0 of 4, transparent overlay ONLY tiny surface microfoam air bubbles and soft short white ripple arcs, no solid liquid, no jug, no background. Orthographic cross-section, wide straight surface strip. Bubbles cluster near logical x68 and y20, surface ripples run left/right; small bubble emerging, two tiny bubbles at left. Tiny white cream bubbles 1-4 logical pixels, moderate translucency, horizontal surfaces, softly painted NOT soap bubble illustration. All frames same 140x40 logical canvas and consistent scale. 참조: SteamRoom/Pitcher.png. |
| InsetWhirl1.png | 280×360 | 280x360. Animation frame 1 of 4 of milk vortex cross-section overlay. ONLY delicate semi-transparent white flowing curved streaks on genuine transparency, no solid milk/background/container/wand. Elliptical recirculating vortex centered logical (70,95), broad curved flow sweeps downward on right and rises on left, smooth thin organic lines. Frame phase 90 degrees: upper middle main stroke, bottom-right sweeping arc. All strokes confined within logical x8..132 y12..170, transparent surrounding canvas. Low opacity 15-45%, softly painted silky milk, not arrows, not spiral viewed from above. Consistent framing and amount of detail for looping. 참조: SteamRoom/Pitcher.png. |
| InsetBubbles1.png | 280×80 | 280x80. Animation frame 1 of 4, transparent overlay ONLY tiny surface microfoam air bubbles and soft short white ripple arcs, no solid liquid, no jug, no background. Orthographic cross-section, wide straight surface strip. Bubbles cluster near logical x74 and y20, surface ripples run left/right; emerging bubble a little larger, ripple expands. Tiny white cream bubbles 1-4 logical pixels, moderate translucency, horizontal surfaces, softly painted NOT soap bubble illustration. All frames same 140x40 logical canvas and consistent scale. 참조: SteamRoom/Pitcher.png. |
| InsetWhirl2.png | 280×360 | 280x360. Animation frame 2 of 4 of milk vortex cross-section overlay. ONLY delicate semi-transparent white flowing curved streaks on genuine transparency, no solid milk/background/container/wand. Elliptical recirculating vortex centered logical (70,95), broad curved flow sweeps downward on right and rises on left, smooth thin organic lines. Frame phase 180 degrees: lower right main stroke, left rising arc. All strokes confined within logical x8..132 y12..170, transparent surrounding canvas. Low opacity 15-45%, softly painted silky milk, not arrows, not spiral viewed from above. Consistent framing and amount of detail for looping. 참조: SteamRoom/Pitcher.png. |
| InsetBubbles2.png | 280×80 | 280x80. Animation frame 2 of 4, transparent overlay ONLY tiny surface microfoam air bubbles and soft short white ripple arcs, no solid liquid, no jug, no background. Orthographic cross-section, wide straight surface strip. Bubbles cluster near logical x70 and y20, surface ripples run left/right; bubble bursting into two faint arcs, new tiny bubble. Tiny white cream bubbles 1-4 logical pixels, moderate translucency, horizontal surfaces, softly painted NOT soap bubble illustration. All frames same 140x40 logical canvas and consistent scale. 참조: SteamRoom/Pitcher.png. |
| InsetWhirl3.png | 280×360 | 280x360. Animation frame 3 of 4 of milk vortex cross-section overlay. ONLY delicate semi-transparent white flowing curved streaks on genuine transparency, no solid milk/background/container/wand. Elliptical recirculating vortex centered logical (70,95), broad curved flow sweeps downward on right and rises on left, smooth thin organic lines. Frame phase 270 degrees: lower left main stroke, top-right sweeping arc. All strokes confined within logical x8..132 y12..170, transparent surrounding canvas. Low opacity 15-45%, softly painted silky milk, not arrows, not spiral viewed from above. Consistent framing and amount of detail for looping. 참조: SteamRoom/Pitcher.png. |
| InsetBubbles3.png | 280×80 | 280x80. Animation frame 3 of 4, transparent overlay ONLY tiny surface microfoam air bubbles and soft short white ripple arcs, no solid liquid, no jug, no background. Orthographic cross-section, wide straight surface strip. Bubbles cluster near logical x65 and y20, surface ripples run left/right; bubble dissolving, next small bubble emerging. Tiny white cream bubbles 1-4 logical pixels, moderate translucency, horizontal surfaces, softly painted NOT soap bubble illustration. All frames same 140x40 logical canvas and consistent scale. 참조: SteamRoom/Pitcher.png. |
| FoamFrame.png | 400×56 | 400x56. HORIZONTAL thin empty capsule gauge frame in ivory enamel and honey gold fine double rim exactly material of ThermoFrame. Transparent interior, NO numbers, text, markings, ticks, fill, fluid. Logical 200x28: inner fill rectangle x6..194 y6..22 MUST be entirely transparent. Outer rounded bevel, warm upper-left highlights, outer transparent padding 1px. 참조: SteamRoom/ThermoFrame.png. |
| FoamFill.png | 376×32 | 376x32. Fully opaque rectangular white cream foam texture, microfoam fine soft dense pores, no big bubbles, no container, no border, no perspective. Rectangle covers entire canvas without transparent padding, warm white cream, subtle texture tolerates horizontal clipping and stretching. 참조: SteamRoom/Pitcher.png. |
| FoamBand.png | 64×32 | Pillow로 정확한 표시 구간 사양을 제작: 64×32 RGBA, 세이지 #6E9E6A / alpha 115(45.1%), 양끝 3px 세로선 #558052 / alpha 210. 가로 신축 전제. |
| LabelFoam.png | 112×72 | Jua-Regular.ttf로 고정 문구 “거품” 조판. 56px, #380F00 글자 + #FCF0CA 2px 외곽선, 8px 여백, 투명 배경. |
| LabelLatte.png | 113×72 | Jua-Regular.ttf로 고정 문구 “라떼” 조판. 56px, #380F00 글자 + #FCF0CA 2px 외곽선, 8px 여백, 투명 배경. |
| LabelCappuccino.png | 201×72 | Jua-Regular.ttf로 고정 문구 “카푸치노” 조판. 56px, #380F00 글자 + #FCF0CA 2px 외곽선, 8px 여백, 투명 배경. |
| LabelHeart.png | 127×72 | Jua-Regular.ttf로 고정 문구 “하트!” 조판. 56px, #380F00 글자 + #FCF0CA 2px 외곽선, 8px 여백, 투명 배경. |
| LabelRosetta.png | 176×72 | Jua-Regular.ttf로 고정 문구 “로제타!” 조판. 56px, #380F00 글자 + #FCF0CA 2px 외곽선, 8px 여백, 투명 배경. |
| LabelInsetPitcher.png | 170×72 | Jua-Regular.ttf로 고정 문구 “피처 속” 조판. 56px, #380F00 글자 + #FCF0CA 2px 외곽선, 8px 여백, 투명 배경. |
| LabelInsetCup.png | 131×72 | Jua-Regular.ttf로 고정 문구 “잔 위” 조판. 56px, #380F00 글자 + #FCF0CA 2px 외곽선, 8px 여백, 투명 배경. |
| HintNew.png | 942×72 | Jua-Regular.ttf로 고정 문구 “피처를 끌어 노즐에 대고 스팀, 잔 위로 끌어 부어요” 조판. 56px, #380F00 글자 + #FCF0CA 2px 외곽선, 8px 여백, 투명 배경. |

### 후처리·기하·합성 계약

- 두 버튼: 생성된 빈 녹색 에나멜 중심을 기존 버튼의 내부 캡슐에 합성했다. 기존 원본의 외곽 알파와 금테를 그대로 보존했다. On은 눌린 어두운 안쪽 가장자리와 중앙의 은은한 빛, Off는 기존처럼 올라온 상태. Jua 58px로 “스팀 끄기” / “스팀 켜기” 조판.
- 단면 바탕·프레임: 같은 400×480 캔버스. InsetFrame의 원본 **x60~340, y80~440** 사각형은 완전 투명(검사 통과). 프레임 반사광은 이 영역 밖이다. 바탕은 어두운 금속이며 그 위에 우유를 표시한다.
- 우유: 생성 텍스처의 작은 명암만 남기고 위 #FFF4E0 → 아래 #FFE8C4 세로 그라데이션 및 alpha255로 정규화했다. 거품은 흰 크림 미세 기포 질감과 부드러운 위·아래 경계. 우유 채움 영역 전체는 **x915~1055, y150~330**. 높이 H이면 아래 고정, y=330−H. 거품층은 우유 액면 바로 위에 붙이며 늘어난 높이는 코드에서 정한다.
- InsetWandTip: 가시 경계 크롭 후 34×400 막대를 48×400 캔버스 x7에 정렬, 팁이 원본 맨 아래에 온다. 위아래 이동 시 뷰포트 내부만 보이도록 클리핑한다. 미리보기에서 팁 아래끝 (970,228), 막대는 y134부터 보이게 잘랐다. 이는 검수 샘플이며 런타임 깊이값을 정하지 않는다.
- 소용돌이: 전체 280×360 캔버스를 고정하고 원화 알파에 0.36 곱하기. 기포: 전체 280×80 고정, 0~2는 알파 0.68. 3은 알파의 저주파 헤이즈를 GaussianBlur(7) 차감으로 제거하고 미세 기포·잔물결만 남겼다. 모두 서로 다른 네 프레임이며 0→1→2→3→0 루프용이다. 액체 밖으로 나오지 않게 우유 채움 마스크에 클리핑한다.
- CupTop: 생성 액면의 갈색 경계를 기준으로 가로·세로를 각각 정규화해 **표시 중심 (100,100), 액면 반지름 80**에 정렬했다. 원을 보존한 채 오른쪽 손잡이 구간만 가로 압축해 400px 캔버스의 마지막 2px 안쪽까지 들어오도록 보정했다. 라떼아트 3개는 모두 동일한 400×400 원본의 중심 (200,200), 반지름158px 안으로 클리핑했다. 컵·커피 갈색·원형 배경 없이 흰 우유 무늬만 있다. Heart는 두 둥근 윗부분과 아래로 가늘어지는 꼬리, Rosetta는 양쪽 잎과 중앙 줄기, Blob은 비대칭 흐릿한 얼룩.
- FoamFrame: 원본 x12~388, y12~44를 완전 투명으로 정리했다. FoamFill은 해당 직사각형용 alpha255. 레이어는 Fill → Band → Frame.
- HintNew: 긴 문구를 먼저 Jua 56px로 조판하고 내부 글자 폭만 926px로 맞춰 원본 942×72와 좌우 8px 여백을 유지했다. 한국어 철자는 TextReview와 세 장의 미리보기에서 확인했다.
- 스팀 미리보기의 외부 피처는 원위치에서 52px 위로 끌어올린 예다. 물에 잠긴 완드가 피처 앞벽 위로 보이지 않도록 검수 합성에서 가렸다. 실제 빌더에서도 피처 앞벽/우유의 가림 또는 같은 효과의 마스크가 필요하다. 기존 피처·완드 원본 PNG는 수정하지 않았다.

### 최종 배치표

1100×700, 왼쪽 위 원점. 아래 숫자에는 창 전체 확대율을 곱하지 않았다. 사용자 지정 고정 좌표는 유지했다. 값이 변하는 노즐·거품·기포는 영역과 검수 샘플을 구분한다.

| 요소 | x | y | 표시 w×h | 비고 |
|---|---:|---:|---|---|
| 기존 우유팩 | 55 | 210 | 360×288 | 유지 |
| 기존 피처 | 250 | 248 | 248×248 | 원위치. 스팀 검수 샘플은 y196 |
| 기존 완드 | 330 | 100 | 152×240 | 유지, 잠긴 부분 가림 |
| 기존 온도계 | 512 | 170 | 96×336 | 유지 |
| 기존 큰 컵 | 616 | 164 | 256×320 | 유지 |
| 기존 저울판 | 594 | 445 | 300×105 | 유지 |
| SteamButtonOn / Off | 344 | 598 | 240×64 | 교체, 같은 기하 |
| InsetBack / InsetFrame | 885 | 110 | 200×240 | 단면 모드 전용 |
| InsetMilk / InsetWhirl0~3 | 915 | 150 | 140×180 | 액체 최대 영역, 우유는 아래부터 채움 |
| InsetFoam | 915 | 액면−거품높이 | 140×40 기준 | 높이 가변, 검수 y192 / h18 |
| InsetWandTip | 958 | 코드 이동 | 24×200 기준 | 내부 클리핑. 검수 원점 y78 / h150, 보이는 y134~228 |
| InsetBubbles0~3 | 915 | 표면 기준 | 140×40 | 검수 y181, 코드가 액면에 맞춤 |
| CupTop / ArtHeart / ArtRosetta / ArtBlob | 885 | 130 | 200×200 | 단면 창 중심 (985,230)과 일치, 모드 교체 |
| FoamFrame | 885 | 392 | 200×28 | 유지 |
| FoamFill | 891 | 398 | 188×16 | 왼쪽부터 채움, 검수 폭118 |
| FoamBand | 코드 이동 | 398 | 32×16 기준 | 폭 가변, 검수 x965 / w48 |
| LabelFoam | 885 | 354 | 56×36 | 거품 |
| LabelLatte | 885 | 423 | 56.5×36 | 라떼 |
| LabelCappuccino | 985 | 423 | 100.5×36 | 카푸치노 |
| LabelHeart | 950 | 462 | 63.5×36 | 하트! 성공 때만 |
| LabelRosetta | 950 | 462 | 88×36 | 로제타! 성공 때만, Heart와 교체 |
| LabelInsetPitcher | 955 | 352 | 85×36 | 단면 모드 |
| LabelInsetCup | 959 | 352 | 65.5×36 | 위보기 모드, Pitcher와 교체 |
| HintNew | 80 | 84 | 471×36 | Hint와 교체, 기존 Hint 파일 보존 |

단면 합성 순서: Back → Milk → Whirl(우유 영역 클리핑) → Foam → WandTip(창 내부 클리핑) → Bubbles → Frame. 붓기 모드는 Back/Milk/Foam/Wand/Frame을 숨기고 CupTop → Art를 같은 중심에 표시한다. 거품 게이지는 두 모드에서 유지한다. 원위치 피처·우유팩·온도계 등의 기존 라벨/버튼은 종전 표를 따르며, 드래그 상태에 따른 기존 PourButton 표시 여부는 후속 빌더 담당이다.

### 미리보기·검수

저장소 밖 임시 폴더: `C:/Users/k9425/AppData/Local/Temp/CafeTimeSteamArt20261201/`

- `PreviewSteam.png`: 1100×700, 끌어올린 피처와 스팀 단면·우유·거품·노즐·기포·소용돌이.
- `PreviewHeart.png`: 1100×700, 붓는 피처/줄기·잔 위보기·하트.
- `PreviewRosetta.png`: 1100×700, 붓는 피처/줄기·잔 위보기·로제타.
- `TextReview.png`: 원본 크기로 Jua 글자 검수. `FramesReview.png`: 최종 소용돌이/기포 4프레임 검수. `RawContact.png`: 생성 원화 비교. `sources.json`, `prompts.json`, `sizes.json`, `build_art.py`, `write_record.py`는 같은 임시 폴더의 재현용 자료이며 Unity 임포트 대상이 아니다.
- 육안 확인: 세 상태의 주요 사물 고정 좌표, 안내 글자·노브 간격, 인셋·닫기 버튼 분리, 두 모드 라벨 간격, 게이지·라떼/카푸치노 라벨 가독성, 스팀 버튼 상태와 한국어 철자, 컵 위 무늬 중심, 기포 헤이즈 제거, 잠긴 완드의 가림.
- 자동 확인 통과: 최종 30 PNG의 RGBA·규격, 완전 투명 픽셀 RGB0, 두 4프레임 묶음의 동일 크기·서로 다른 해시, 우유/게이지 채움 alpha255, 단면/게이지 지정 투명 창. 저장소 검사 결과는 아래에 기록한다.
- `bash .github/scripts/check-repo.sh` 원본 실행 통과: 추적 파일 **2700개**, 종료 코드 0. `git diff --check -- Assets/_Project/Art/UI/SteamRoom/Generation.md` 통과. 저장소 검사는 추적 파일 기준이므로 새 PNG의 .meta는 Unity 임포트 후 함께 확인한다. Windows 순회 지연 확인용 임시 래퍼도 검수 폴더에만 두었으며 저장소 검사 스크립트 자체는 변경하지 않았다.
- Unity에서 이어서 할 일: **6000.6.4f1**로 돌아가 PNG 30개를 임포트해 .meta가 자동 생성되게 한다. Sprite / Single / Bilinear / Mip Maps 끔 / Alpha Is Transparency 켬 / 압축 없음. Claude의 빌더에서 위 좌표·마스크·모드 교체를 연결하고 Play에서 fill·노즐 이동·애니메이션·아트 크기/알파를 확인한다. 본 작업에서는 Unity 실행·런타임 검증을 하지 않았다.

## 2026-12-02 별도 스팀 창 리디자인 — 최신 납품 사양
> 2026-12-02 이후: 이 절의 `Studio*` 도트 그림은 그림체가 다른 작업 창과 달라 쓰지 않기로 하고 삭제했다 (ADR-0062). 현재 스팀 창은 아래 "Top 버전" 배치표를 따른다.

- 날짜: 2026-12-02. **PNG·목업·배치 설계 납품**이며 코드 연결은 Claude가 담당한다.
- 도구: OpenAI 내장 `image_gen.imagegen` 원화 생성/피처 우유 상태·붓는 우유팩 편집. Python 3.14 / Pillow 12.3으로 크롭·알파 정리·공통 캔버스 정렬·mesh 정규화·Jua 조판·프레임 파생·목업 합성. CLI/API 대체 사용 없음.
- 스타일 참조(실제 열어 확인): `../SteamRoom/Panel.png`, `PitcherMilk.png`, `SteamWand.png`; `../DrinkTools/MilkCarton.png`; `../DrinkRoom/BigCupCeramic.png`; `../SyrupArt/CupTopCeramic.png`. 참조는 기존 형태·재질·따뜻한 조명용이다.
- 이번 요청의 **도트 화풍 유지**를 우선한다. 기존 Generation 기록의 부드러운 기기 일러스트와 달리, 새 그림은 고해상도 계단식 외곽선·단계 명암이다. 기존 마스터 ART_STYLE 문서와 PNG는 수정하지 않는다. 원본 실루엣/질감의 도트 형태를 유지하려면 Point 필터를 권장한다. 실제 1.3배 표시에서 필터 선택은 연결 담당자가 확인한다.
- 팔레트: 크림 `#FAEAC2`, 밝은 크림 `#FCF0CA`, 진한 크림 `#F7DCA5`, 앰버 `#DF7015`, 골드 `#C57D1F`, 호두나무 `#90471B`, 다크 커피 `#380F00`. 스테인리스의 따뜻한 회색·기기/강조판의 칠판 그린 `#1F362B`·우유 `#FFE8C4`를 재질색으로 사용한다.
- 레이블은 저장소 `Jua-Regular.ttf`로 직접 조판했다. 고정 문구만 PNG이며 g·℃·거품 % 등 변하는 숫자/단위 조합은 TMP 빈 자리다. 0~90 온도 눈금과 55%/90% 안내 눈금은 고정 기준이다. Jua에서 확인되지 않은 등호·중점 대신 한국어와 슬래시를 사용했다. ℃는 TMP 폴백 글리프가 필요하다.
- **디자인 좌표 1100×700, 왼쪽 위 원점.** 표의 크기는 PNG 전체 캔버스의 표시 크기이며 투명 여백을 포함한다. 게임 부모 창에만 1.3배를 적용한다. 패널 PNG는 실제 1100×700, 다른 그림은 보통 표시의 2배다. 원본 크기는 아래 파일 목록을 따른다.
- 닫기는 기존 공용 버튼의 **(1000,36,64,64)** 영역을 비워 둔다. 새 닫기 그림을 만들지 않았으며 목업도 이 영역에 버튼을 합성하지 않았다.
- 새로운 조작 수치·게임 밸런스·판정 구현은 결정하지 않았다. 요청된 조작의 연결용 기하만 기록한다. 기존 ADR 본문 변경 및 새 ADR 없음.

### 공통 원화 프롬프트

> Use case: stylized-concept. Production Unity sprites for a cozy Korean pixel art cafe game. Crisp stepped pixel outlines; warm walnut, honey gold and cream palette; transparent backgrounds; fully visible edges with padding. Premium high-resolution handcrafted pixel illustration, deliberate three-tone material shading, upper-left lighting. No text, numbers, hands or unrelated objects.

각 원화는 개별 호출했다. 여러 에셋을 한 시트로 생성하지 않았다. 단순 UI 프레임·정확한 채움 사각형·눈금·체크·흰 점·가르기 선은 Pillow로 규격대로 래스터화했다. 버튼은 한 공통 원화에 Jua를 조판하고 ON/보조 상태의 재질 명암을 파생했다. 애니메이션은 생성 원화의 정렬된 파생 프레임이다. 완전 투명 픽셀은 RGB 0으로 정리했다.

### 파일 목록 / 파일별 프롬프트·처리

공통 프롬프트에 아래 영문 개별 지시를 더했다. `image_gen` 뒤 UUID는 선택한 원화 파일 `exec-UUID.png`를 가리킨다. 원화 폴더는 `C:/Users/k9425/.codex/generated_images/01a2354a-ad95-7863-b3af-a6cefec1779e/`이며, 최종 PNG는 전부 이 프로젝트 폴더에 저장했다.

| 파일 | 원본 PNG 크기 | 파일별 프롬프트 / 처리 |
|---|---|---|
| `StudioPanel.png` | 1100×700 | image_gen 14f68a94-c321-4b2b-92b7-17c70732b922; Empty 11:7 walnut frame, gold inset, opaque cream interior, blank header and dark walnut footer. No objects, text or close button. / 1100×700 디자인 원본. 내부 불투명; 모서리 밖만 투명. |
| `StudioMachine.png` | 500×750 | image_gen 3e061d38-c482-4bac-929c-80a799687711; Partial espresso machine front, walnut top, brushed steel, brass pressure dial at upper left, empty right mounting area, black drip grate; no wand or cup. / 알파 크롭·공통 캔버스 정렬·Nearest 리샘플링. |
| `StudioCounter.png` | 1480×132 | image_gen 14f68a94-c321-4b2b-92b7-17c70732b922; Empty 11:7 walnut frame, gold inset, opaque cream interior, blank header and dark walnut footer. No objects, text or close button. / Panel 원화 하단 나뭇결 크롭·작업대 레이어 분리. |
| `StudioMilkCarton.png` | 290×440 | image_gen 798d54df-f7f9-4f06-80a8-972fc5b7fd8c; Upright cream milk carton, gold trim, ivory drop emblem, open top-right spout, no letters or numbers. / 알파 크롭·공통 캔버스 정렬·Nearest 리샘플링. |
| `StudioMilkCartonPour.png` | 420×350 | image_gen e3334e37-9969-4a9f-b23b-c967c2411c04; Edit same carton tilted clockwise 75 degrees, base upper left, open spout lower right, no detached milk. / 알파 크롭·공통 캔버스 정렬·Nearest 리샘플링. |
| `StudioPitcherEmpty.png` | 420×420 | image_gen 540a5aca-9cd3-4da6-b7a1-5027b3ca611f; Upright EMPTY steel pitcher, oval mouth, right spout, left handle, detailed three-tone metal reflections. / 알파 크롭·공통 캔버스 정렬·Nearest 리샘플링. |
| `StudioPitcherMilk.png` | 420×420 | image_gen e2627a57-b473-4e79-8278-e0370464a63e; Edit empty pitcher: keep exact silhouette and exterior; fill open oval with cream microfoam milk only. / 알파 크롭·공통 캔버스 정렬·Nearest 리샘플링. |
| `StudioPitcherPour.png` | 360×360 | image_gen 1d5ca488-a807-4fcf-9014-6dbe90273ab8; Steel pitcher tilted clockwise 55 degrees, white milk inside, handle upper left, spout lower right; no detached stream. / 알파 크롭·공통 캔버스 정렬·Nearest 리샘플링. |
| `StudioWandOff.png` | 240×400 | image_gen 9d163421-d359-4b03-a35e-6a86938021f6; Separate chrome steam wand, top-right bracket and black rotary knob, black grip, tiny nozzle bottom-left, no machine or steam. / 알파 크롭·공통 캔버스 정렬·Nearest 리샘플링. |
| `StudioWandOn.png` | 240×400 | image_gen 9d163421-d359-4b03-a35e-6a86938021f6; Separate chrome steam wand, top-right bracket and black rotary knob, black grip, tiny nozzle bottom-left, no machine or steam. / Off 공통 기하 보존, 노브 포인터만 ON 방향 강조. |
| `StudioSteam0.png` | 240×320 | image_gen f5342db4-744f-4260-b3d3-392f7b951e04; Three translucent white curling steam ribbons rising from bottom-center nozzle origin, fade at top; no objects. / 증기 원화의 행별 주기 변위; 하단 원점 고정; alpha×0.6; 0→1→2→3 반복. |
| `StudioSteam1.png` | 240×320 | image_gen f5342db4-744f-4260-b3d3-392f7b951e04; Three translucent white curling steam ribbons rising from bottom-center nozzle origin, fade at top; no objects. / 증기 원화의 행별 주기 변위; 하단 원점 고정; alpha×0.6; 0→1→2→3 반복. |
| `StudioSteam2.png` | 240×320 | image_gen f5342db4-744f-4260-b3d3-392f7b951e04; Three translucent white curling steam ribbons rising from bottom-center nozzle origin, fade at top; no objects. / 증기 원화의 행별 주기 변위; 하단 원점 고정; alpha×0.6; 0→1→2→3 반복. |
| `StudioSteam3.png` | 240×320 | image_gen f5342db4-744f-4260-b3d3-392f7b951e04; Three translucent white curling steam ribbons rising from bottom-center nozzle origin, fade at top; no objects. / 증기 원화의 행별 주기 변위; 하단 원점 고정; alpha×0.6; 0→1→2→3 반복. |
| `StudioMilkStream0.png` | 48×256 | image_gen 4f6e6d65-bbab-4528-8413-d04b6b7efd58; Straight continuous long vertical milk ribbon, parallel edges, subtle repeating cream ripples, no detached drops or objects. / 우유 줄기 알파 크롭, x24 중심, 양끝 고정, 주기적 미세 물결. |
| `StudioSteamedMilkStream0.png` | 48×256 | image_gen 4f6e6d65-bbab-4528-8413-d04b6b7efd58; Straight continuous long vertical milk ribbon, parallel edges, subtle repeating cream ripples, no detached drops or objects. / 스팀우유 줄기, 공통 시작·끝점, 세로 신축 가능. |
| `StudioMilkStream1.png` | 48×256 | image_gen 4f6e6d65-bbab-4528-8413-d04b6b7efd58; Straight continuous long vertical milk ribbon, parallel edges, subtle repeating cream ripples, no detached drops or objects. / 우유 줄기 알파 크롭, x24 중심, 양끝 고정, 주기적 미세 물결. |
| `StudioSteamedMilkStream1.png` | 48×256 | image_gen 4f6e6d65-bbab-4528-8413-d04b6b7efd58; Straight continuous long vertical milk ribbon, parallel edges, subtle repeating cream ripples, no detached drops or objects. / 스팀우유 줄기, 공통 시작·끝점, 세로 신축 가능. |
| `StudioMilkStream2.png` | 48×256 | image_gen 4f6e6d65-bbab-4528-8413-d04b6b7efd58; Straight continuous long vertical milk ribbon, parallel edges, subtle repeating cream ripples, no detached drops or objects. / 우유 줄기 알파 크롭, x24 중심, 양끝 고정, 주기적 미세 물결. |
| `StudioSteamedMilkStream2.png` | 48×256 | image_gen 4f6e6d65-bbab-4528-8413-d04b6b7efd58; Straight continuous long vertical milk ribbon, parallel edges, subtle repeating cream ripples, no detached drops or objects. / 스팀우유 줄기, 공통 시작·끝점, 세로 신축 가능. |
| `StudioMilkStream3.png` | 48×256 | image_gen 4f6e6d65-bbab-4528-8413-d04b6b7efd58; Straight continuous long vertical milk ribbon, parallel edges, subtle repeating cream ripples, no detached drops or objects. / 우유 줄기 알파 크롭, x24 중심, 양끝 고정, 주기적 미세 물결. |
| `StudioSteamedMilkStream3.png` | 48×256 | image_gen 4f6e6d65-bbab-4528-8413-d04b6b7efd58; Straight continuous long vertical milk ribbon, parallel edges, subtle repeating cream ripples, no detached drops or objects. / 스팀우유 줄기, 공통 시작·끝점, 세로 신축 가능. |
| `StudioScale.png` | 560×164 | 크림·금테 저울판, 스테인리스 상판과 비어 있는 녹색 TMP 슬롯, 2배 조판. |
| `StudioThermoFrame.png` | 128×600 | 크림/황동 틀, 원본 투명 창 (20,24,26,536), 고정 0~90 눈금 Jua. |
| `StudioThermoFill.png` | 26×536 | 가열량 세로 채움. 아래 앵커, 직사각형 완전 불투명. |
| `StudioThermoBand.png` | 80×60 | 60~70℃ 적정 구간 제안 띠. 기본 원본80×60, 코드가 위치·크기 결정. |
| `StudioInsetBack.png` | 430×530 | 피처 속 어두운 금속 단면 배경, 내부 여백 포함. |
| `StudioInsetFrame.png` | 430×530 | 투명 가운데, 외곽 황동/크림 테두리만. 내부 직사각형을 덮지 않음. |
| `StudioInsetMilk.png` | 374×466 | 내부 액체 채움용 전체 불투명 직사각형, 세로 늘림 가능. |
| `StudioInsetFoam.png` | 374×44 | image_gen 4d65b615-1fa0-456f-b83e-02e8886073fd; Horizontal strip of cream-white microfoam bubbles, tiny pearl rings and glints on transparency. / 기포 원화 상단 질감과 흰 거품층, 가로374 공통, 코드가 두께 조절. |
| `StudioInsetNozzle.png` | 38×280 | image_gen 9d163421-d359-4b03-a35e-6a86938021f6; Separate chrome steam wand, top-right bracket and black rotary knob, black grip, tiny nozzle bottom-left, no machine or steam. / 완드 원화 하단 튜브·노즐 크롭, 별도 이동 레이어. |
| `StudioInsetWhirl0.png` | 374×280 | image_gen 00b36348-1231-4a2c-9ec6-926fb1eb356f; Separate elliptical white milk whirlpool current, three spiral crescent ribbons with transparent gaps, no liquid rectangle. / 소용돌이를 정사각형에서 0/90/180/270도 순환 회전 후 동일374×280 타원으로 투영, 중심 고정. |
| `StudioInsetBubbles0.png` | 374×80 | image_gen 4d65b615-1fa0-456f-b83e-02e8886073fd; Horizontal strip of cream-white microfoam bubbles, tiny pearl rings and glints on transparency. / 기포 원화의 개별 링 원형 크롭, 일곱 기포의 위쪽 순환 이동·경계 감쇠, 동일374×80 캔버스. |
| `StudioInsetWhirl1.png` | 374×280 | image_gen 00b36348-1231-4a2c-9ec6-926fb1eb356f; Separate elliptical white milk whirlpool current, three spiral crescent ribbons with transparent gaps, no liquid rectangle. / 소용돌이를 정사각형에서 0/90/180/270도 순환 회전 후 동일374×280 타원으로 투영, 중심 고정. |
| `StudioInsetBubbles1.png` | 374×80 | image_gen 4d65b615-1fa0-456f-b83e-02e8886073fd; Horizontal strip of cream-white microfoam bubbles, tiny pearl rings and glints on transparency. / 기포 원화의 개별 링 원형 크롭, 일곱 기포의 위쪽 순환 이동·경계 감쇠, 동일374×80 캔버스. |
| `StudioInsetWhirl2.png` | 374×280 | image_gen 00b36348-1231-4a2c-9ec6-926fb1eb356f; Separate elliptical white milk whirlpool current, three spiral crescent ribbons with transparent gaps, no liquid rectangle. / 소용돌이를 정사각형에서 0/90/180/270도 순환 회전 후 동일374×280 타원으로 투영, 중심 고정. |
| `StudioInsetBubbles2.png` | 374×80 | image_gen 4d65b615-1fa0-456f-b83e-02e8886073fd; Horizontal strip of cream-white microfoam bubbles, tiny pearl rings and glints on transparency. / 기포 원화의 개별 링 원형 크롭, 일곱 기포의 위쪽 순환 이동·경계 감쇠, 동일374×80 캔버스. |
| `StudioInsetWhirl3.png` | 374×280 | image_gen 00b36348-1231-4a2c-9ec6-926fb1eb356f; Separate elliptical white milk whirlpool current, three spiral crescent ribbons with transparent gaps, no liquid rectangle. / 소용돌이를 정사각형에서 0/90/180/270도 순환 회전 후 동일374×280 타원으로 투영, 중심 고정. |
| `StudioInsetBubbles3.png` | 374×80 | image_gen 4d65b615-1fa0-456f-b83e-02e8886073fd; Horizontal strip of cream-white microfoam bubbles, tiny pearl rings and glints on transparency. / 기포 원화의 개별 링 원형 크롭, 일곱 기포의 위쪽 순환 이동·경계 감쇠, 동일374×80 캔버스. |
| `StudioFoamFrame.png` | 430×56 | 가로 게이지 프레임, 투명 안쪽 원본 (12,12,406,32). |
| `StudioFoamFill.png` | 406×32 | 거품량 가로 채움, 전체 불투명. |
| `StudioFoamBand.png` | 64×32 | 단일 적정 구간 띠, 라떼20~45·카푸치노60~90 위치와 폭은 코드가 지정. |
| `StudioTitle.png` | 325×81 | Jua-Regular.ttf 조판: 우유 스티밍; 다크 커피/크림 외곽선, 사방 8px 이상 여백. |
| `StudioSubtitle.png` | 558×56 | Jua-Regular.ttf 조판: 고운 거품과 따뜻한 우유를 만들어요; 다크 커피/크림 외곽선, 사방 8px 이상 여백. |
| `StudioLabelInset.png` | 148×63 | Jua-Regular.ttf 조판: 피처 속; 다크 커피/크림 외곽선, 사방 8px 이상 여백. |
| `StudioLabelPitcher.png` | 97×63 | Jua-Regular.ttf 조판: 피처; 다크 커피/크림 외곽선, 사방 8px 이상 여백. |
| `StudioLabelTemperature.png` | 83×52 | Jua-Regular.ttf 조판: 온도; 다크 커피/크림 외곽선, 사방 8px 이상 여백. |
| `StudioLabelFoam.png` | 140×60 | Jua-Regular.ttf 조판: 거품량; 다크 커피/크림 외곽선, 사방 8px 이상 여백. |
| `StudioLabelLatte.png` | 86×53 | Jua-Regular.ttf 조판: 라떼; 다크 커피/크림 외곽선, 사방 8px 이상 여백. |
| `StudioLabelCappuccino.png` | 150×55 | Jua-Regular.ttf 조판: 카푸치노; 다크 커피/크림 외곽선, 사방 8px 이상 여백. |
| `StudioLabelDrag.png` | 274×51 | Jua-Regular.ttf 조판: 피처를 위로 올려요; 다크 커피/크림 외곽선, 사방 8px 이상 여백. |
| `StudioLabelPour.png` | 285×51 | Jua-Regular.ttf 조판: 잔 위로 끌어 부어요; 다크 커피/크림 외곽선, 사방 8px 이상 여백. |
| `StudioHintLineOne.png` | 387×55 | Jua-Regular.ttf 조판: 우유를 붓고 스팀을 켠 뒤; 다크 커피/크림 외곽선, 사방 8px 이상 여백. |
| `StudioHintLineTwo.png` | 443×56 | Jua-Regular.ttf 조판: 피처를 올려 노즐을 담그세요; 다크 커피/크림 외곽선, 사방 8px 이상 여백. |
| `StudioHintShallow.png` | 223×48 | Jua-Regular.ttf 조판: 얕게 담그면 거품; 다크 커피/크림 외곽선, 사방 8px 이상 여백. |
| `StudioHintDeep.png` | 247×47 | Jua-Regular.ttf 조판: 깊게 담그면 데우기; 다크 커피/크림 외곽선, 사방 8px 이상 여백. |
| `StudioMilkButton.png` | 360×108 | image_gen 97e90969-2d39-49d1-9f0e-f1122904c9c3; One blank horizontal amber enamel action button, clipped pixel corners, thin walnut edge and double honey-gold bevel. / 공통 버튼 원화 크기 정규화; Jua 우유 붓기 조판. |
| `StudioSteamOff.png` | 440×108 | image_gen 97e90969-2d39-49d1-9f0e-f1122904c9c3; One blank horizontal amber enamel action button, clipped pixel corners, thin walnut edge and double honey-gold bevel. / 공통 버튼 원화 크기 정규화; 크림 보조 명암; Jua 스팀 켜기 조판. |
| `StudioSteamOn.png` | 440×108 | image_gen 97e90969-2d39-49d1-9f0e-f1122904c9c3; One blank horizontal amber enamel action button, clipped pixel corners, thin walnut edge and double honey-gold bevel. / 공통 버튼 원화 크기 정규화; 세이지 ON 명암; Jua 스팀 끄기 조판. |
| `StudioEmptyButton.png` | 200×72 | image_gen 97e90969-2d39-49d1-9f0e-f1122904c9c3; One blank horizontal amber enamel action button, clipped pixel corners, thin walnut edge and double honey-gold bevel. / 공통 버튼 원화 크기 정규화; 크림 보조 명암; Jua 비우기 조판. |

### 최종 배치표

레이어 숫자가 클수록 앞에 그린다. 상태 교체 그림은 동시에 그리지 않는다. 프레임·라벨·효과는 raycast를 받지 않으며 표의 버튼과 피처만 입력을 받는다. `~3`은 0·1·2·3 PNG 4장을 뜻한다.

| 요소 | 파일 / 표시 대상 | 창 안 x,y,w,h | 레이어 순서 | 버튼/끌기 여부 | 비고 |
|---|---|---|---:|---|---|
| Panel | `StudioPanel.png` | 0, 0, 1100, 700 | 0 | 표시 |  |
| Counter | `StudioCounter.png` | 40, 505, 740, 66 | 10 | 표시 |  |
| Machine | `StudioMachine.png` | 235, 135, 250, 375 | 12 | 표시 |  |
| Scale | `StudioScale.png` | 492, 493, 240, 82 | 20 | 표시 |  |
| InsetBack | `StudioInsetBack.png` | 825, 180, 215, 265 | 20 | 표시 |  |
| WandOff | `StudioWandOff.png` | 330, 145, 120, 200 | 25 | 상태 교체 | 노즐 끝 창 (342,341), 피처보다 먼저 그림 |
| WandOn | `StudioWandOn.png` | 330, 145, 120, 200 | 25 | 상태 교체 |  |
| Steam0~3 | `StudioSteam0~3.png` | 294, 200, 96, 145 | 27 | 루프 | 아래 중앙을 노즐 끝 (342,341)에 맞춤; 피처 앞벽보다 뒤 |
| MilkCarton | `StudioMilkCarton.png` | 62, 280, 145, 220 | 30 | 표시 |  |
| ../DrinkRoom/BigCupCeramic.png | `../DrinkRoom/BigCupCeramic.png` | 490, 208, 256, 320 | 30 | 기존 그대로 | 새 컵 PNG 없음; 캔버스 투명 여백 포함; 입구 y390 |
| InsetMilk | `StudioInsetMilk.png` | 839, 199, 187, 233 | 30 | 세로 채움 | 내부 최대 영역, 아래 y432 고정 |
| MilkCartonPour | `StudioMilkCartonPour.png` | 208, 162, 210, 175 | 32 | 상태 교체 | 우유 붓기 중만 표시, 주둥이 창 (360,310) |
| MilkStream0~3 | `StudioMilkStream0~3.png` | 348, 310, 24, 61 | 35 | 루프 | 붓는 우유팩 주둥이→피처 입구, 피처 휴식 상태만 |
| InsetWhirl0~3 | `StudioInsetWhirl0~3.png` | 839, 292, 187, 140 | 35 | 루프 | 깊게 담금; 실제 우유 영역 클리핑 |
| PitcherEmpty | `StudioPitcherEmpty.png` | 250, 350, 210, 210 | 40 | 끌기 | 휴식 y350, 최대 상승 y220; 두 상태 동일 캔버스 |
| PitcherMilk | `StudioPitcherMilk.png` | 250, 350, 210, 210 | 40 | 끌기 | 휴식 y350, 최대 상승 y220; 두 상태 동일 캔버스 |
| InsetFoam | `StudioInsetFoam.png` | 839, 280, 187, 22 | 40 | 세로 신축 | 검수 액면 y302, 거품 윗면 y280 |
| PitcherPour | `StudioPitcherPour.png` | 447, 150, 180, 180 | 42 | 드롭 후 상태 | 주둥이 로컬 (167,115), 창 (614,265) |
| InsetNozzle | `StudioInsetNozzle.png` | 922, 187, 19, 140 | 44 | 세로 이동 | 내부 영역 클리핑, 끝 y327 |
| SteamedMilkStream0~3 | `StudioSteamedMilkStream0~3.png` | 602, 265, 24, 125 | 45 | 루프 | 붓는 피처 (614,265)→컵 액면 (614,390) |
| InsetBubbles0~3 | `StudioInsetBubbles0~3.png` | 839, 270, 187, 40 | 48 | 루프 | 얕게 담금; 액면에 맞춰 이동; 단면 내부 클리핑 |
| InsetFrame | `StudioInsetFrame.png` | 825, 180, 215, 265 | 58 | 표시 |  |
| FoamFill | `StudioFoamFill.png` | 831, 504, 203, 16 | 58 | 가로 채움 |  |
| ThermoFill | `StudioThermoFill.png` | 760, 192, 13, 268 | 59 | 세로 채움 | y460=0℃, y192=90℃ |
| FoamBand | `StudioFoamBand.png` | 871.6, 504, 50.75, 16 | 60 | 가로 이동·신축 | 라떼 검수 위치; 카푸치노는 x952.8,w60.9 |
| ThermoBand | `StudioThermoBand.png` | 756, 251.56, 40, 29.78 | 61 | 표시 |  |
| ThermoFrame | `StudioThermoFrame.png` | 750, 180, 64, 300 | 62 | 표시 |  |
| FoamFrame | `StudioFoamFrame.png` | 825, 498, 215, 28 | 62 | 표시 |  |
| Title | `StudioTitle.png` | 45, 35, 162.5, 40.5 | 70 | 표시 |  |
| Subtitle | `StudioSubtitle.png` | 47, 87, 279, 28 | 70 | 표시 |  |
| LabelInset | `StudioLabelInset.png` | 825, 139, 74, 31.5 | 70 | 표시 |  |
| LabelPitcher | `StudioLabelPitcher.png` | 255, 549, 48.5, 31.5 | 70 | 표시 |  |
| LabelTemperature | `StudioLabelTemperature.png` | 755, 492, 41.5, 26 | 70 | 표시 |  |
| LabelFoam | `StudioLabelFoam.png` | 825, 460, 70, 30 | 70 | 표시 |  |
| LabelLatte | `StudioLabelLatte.png` | 825, 534, 43, 26.5 | 70 | 표시 |  |
| LabelCappuccino | `StudioLabelCappuccino.png` | 933, 534, 75, 27.5 | 70 | 표시 |  |
| LabelDrag | `StudioLabelDrag.png` | 240, 116, 137, 25.5 | 70 | 표시 |  |
| LabelPour | `StudioLabelPour.png` | 520, 153, 142.5, 25.5 | 70 | 표시 |  |
| HintLineOne | `StudioHintLineOne.png` | 498, 600, 193.5, 27.5 | 70 | 표시 |  |
| HintLineTwo | `StudioHintLineTwo.png` | 498, 625, 221.5, 28 | 70 | 표시 |  |
| HintShallow | `StudioHintShallow.png` | 825, 573, 111.5, 24 | 70 | 표시 |  |
| HintDeep | `StudioHintDeep.png` | 825, 597, 123.5, 23.5 | 70 | 표시 |  |
| MilkButton | `StudioMilkButton.png` | 48, 604, 180, 54 | 75 | 꾹 누르기 |  |
| SteamOff | `StudioSteamOff.png` | 245, 604, 220, 54 | 75 | 토글 클릭 |  |
| SteamOn | `StudioSteamOn.png` | 245, 604, 220, 54 | 75 | 토글 클릭 |  |
| EmptyButton | `StudioEmptyButton.png` | 380, 550, 100, 36 | 75 | 클릭 |  |
| TMP 피처 g | `TMP 피처 g` | 307, 550, 68, 30 | 80 | TMP 빈 자리 |  |
| TMP 온도 ℃ | `TMP 온도 ℃` | 746, 527, 76, 34 | 80 | TMP 빈 자리 |  |
| TMP 저울 g | `TMP 저울 g` | 561, 542, 103, 22 | 80 | TMP 빈 자리 |  |
| TMP 거품 % | `TMP 거품 %` | 951, 462, 83, 28 | 80 | TMP 빈 자리 |  |
| 기존 공용 Close | `기존 공용 Close` | 1000, 36, 64, 64 | 100 | 클릭 | 새 PNG 없음; 목업은 빈 자리 |

### 스팀 창 기하 / 연결 계약

최신 배치는 이 절만 따른다. 위쪽의 2026-11-19·12-01 기록은 과거 디자인이다. 새 아트는 **Studio 접두사 60 PNG**이며 기존 PNG를 덮어쓰지 않는다. 기존 `PourButton`과 스팀 창의 `CupTop`/하트/로제타는 새 구성에서 사용하지 않는다.

| 기준 | 창 좌표 / PNG 로컬 좌표 |
|---|---|
| 피처 쉬는 위치 | 전체 사각형 **(250,350,210,210)** |
| 피처 최대로 올린 위치 | 전체 사각형 **(250,220,210,210)**, 수직 이동 **130px**, x 고정 |
| 피처 상태 공통 캔버스 | 원본420×420, 표시210×210. 빈/우유 상태는 같은 사각형에서 교체 |
| 완드 노즐 끝 | 창 **(342,341)**, 완드 표시 로컬 약 **(12,196)**. 완드 상태 모두 같은 위치 |
| 피처 우유 최대 수위 | 피처 표시 로컬 **y28**(원본y56), 휴식 y378, 최대 상승 y248. 보이는 타원 액면의 대표 높이 |
| 피처 내부 우유 바닥 | 피처 표시 로컬 **y190**(원본y380). 금속 앞벽 뒤의 용량/단면 매핑용 바닥 기준 |
| 노즐 가림 | 완드 레이어25 → 피처 레이어40. 쉬는 위치에서 노즐은 액면 위 약37px, 최대로 올리면 액면 아래 약93px. 피처 앞벽이 잠긴 관을 가린다 |
| 스팀 효과 | 표시(294,200,96,145), 아래 중앙을 노즐 부근에 맞춤. 피처 뒤에서 그리므로 잠긴 부분은 앞벽에 가려짐 |
| 우유팩 붓기 | `StudioMilkCartonPour` **(208,162,210,175)**, 표시 로컬 출구 **(152,148)** / 원본 **(304,296)** → 창 **(360,310)**. 줄기 **(348,310,24,61)** → 휴식 피처 액면 y371 부근의 뒤쪽 가장자리. 상단 타원 액면 안에 종점 유지 |
| 피처 붓기 | `StudioPitcherPour` (447,150,180,180), 표시 로컬 주둥이 **(167,115)** / 원본 **(334,230)** → 창 **(614,265)** |
| 기존 컵 / 줄기 종점 | `../DrinkRoom/BigCupCeramic.png` **(490,208,256,320)**, 기존 원본512×640 여백 유지. 입구 타원은 약 y338~410, 줄기 종점은 입구 안쪽 **(614,390)**. 줄기 길이 **125px** |
| 단면 전체 창 | **(825,180,215,265)** |
| 단면 내부 최대 액체 영역 | **(839,199,187,233)**, 창 기준 x839~1026, y199~432. 단면 표시 로컬 **(14,19,187,233)** / 원본 **(28,38,374,466)** |
| 단면 우유량 | 아래 y432 고정, 액면 y=432−233×채움비. 원화 `StudioInsetMilk`를 아래 앵커에서 세로 신축하거나 클리핑 |
| 단면 거품 | 액면 바로 위에 `StudioInsetFoam`. 거품 아래끝을 액면에 고정, 두께는 코드가 변경. 검수 우유 액면 y302, 거품 y280~302 |
| 단면 노즐 | `StudioInsetNozzle` 기본 (922,187,19,140), 끝 **(931.5,327)**. 피처 상승량과 반대 관계로 단면 노즐 높이를 갱신하고 내부 직사각형으로 클리핑 |
| 단면 효과 | 얕게: Bubbles를 액면에 따라 이동. 깊게: Whirl을 실제 우유 영역으로 클리핑. 둘을 동시에 켤 필요 없음 |
| 온도계 안쪽 | **(760,192,13,268)**. 0℃=y460, 90℃=y192. `y(T)=460−268×T/90`. 60~70℃ 띠는 y251.56~281.33, 검수65℃는 y266.44 |
| 거품 게이지 안쪽 | **(831,504,203,16)**. 왼쪽 고정 채움. 라떼 띠 **x871.6,w50.75**, 카푸치노 띠 **x952.8,w60.9**. 각각20~45%,60~90%에 해당. 띠 위치는 코드가 선택 |
| 저울 숫자 안쪽 | TMP **(561,542,103,22)**. 원본 저울 이미지(560×164)를 표시240×82로 배치하므로 가로 축척이 달라짐을 반영한 값 |

입력: 우유 붓기는 **꾹 누르는 동안** 투입, 스팀 버튼은 **클릭 토글**, 비우기는 피처만 초기화한다. 피처를 잔 위로 드롭하면 붓기 상태로 바꾼다. 샷이 든 HOT 잔에 첫 스팀우유로 라떼아트를 시작하는 경우 후속 구현에서 별도 LatteArt 창을 연다. 이번 PNG에는 조건 검사·자동 이동·재료 투입 코드는 없다.

단면 레이어: Back20 → Milk30 → Whirl35 → Foam40 → Nozzle44 → Bubbles48 → Frame58. 클리핑 영역은 모두 위 단면 내부 좌표다. **완드→피처** 순서는 작업대의 실제 도구 레이어에 적용한다.

### 목업 상태

[`docs/mockups/SteamWindowMockup.png`](../../../../../docs/mockups/SteamWindowMockup.png): 1100×700, 피처 최대 상승·스팀 ON·65℃에 해당하는 채움·소용돌이 상태. 동적 숫자는 넣지 않았다. 거품 게이지는 36% 예시 채움과 라떼 적정 띠다. 컵 그림은 지정된 기존 BigCupCeramic 원본을 그대로 합성했다. 닫기 예약 영역은 빈 자리다.

### 애니메이션 / 임포트 / 검수

- 모든 루프는 **0.png~3.png 4장**이며 각 묶음은 동일 크기다. 최대16장 제한 이내다. 줄기/증기/기포/소용돌이는 0→1→2→3 반복, 물보라는 0→1→2→3→2→1 왕복을 권장한다. 재생속도는 연결 담당자가 정한다.
- 프레임별 알파 경계로 위치·크기를 재계산하지 않는다. 우유 줄기는 원본 폭48/중앙x24, y0~256의 동일 시작·끝을 가진다. 가로는 고정하고 세로만 늘린다.
- 투명도를 가진 레이어는 RGBA이며 alpha0인 픽셀 RGB는 모두0이다. 패널 중앙은 alpha255다. 기포·소용돌이·표면 무늬의 원화 알파를 보존하되 생성 헤이즈만 낮은 알파 임계값으로 정리했다.
- PNG 규격·실제 파일 존재·프레임 크기/서로 다른 해시·공통 액면 캔버스·패널 내부 불투명·alpha0 RGB0·목업1100×700·금지 확장자 변경 여부를 자동 확인했다. 목업과 라벨/효과 검수 시트를 육안 확인했다. 실제 Unity 동작은 이번 범위에서 확인하지 않았다.
- `bash .github/scripts/check-repo.sh` **통과: 추적 파일2732개, 종료 코드0**. 검사는 추적 파일 기준이므로 이번 신규 PNG/폴더의 `.meta` 존재까지 보장하는 결과는 아니다. Unity 임포트 후 새 `.meta`와 함께 다시 확인한다. 문서 `git diff --check`도 통과했다.
- 이번 공정의 쓰기 대상은 PNG·Generation.md·목업뿐이다. 보호 파일 스냅숏 대조에서1560개는 동일했고, 기존 `Scenes/Title.unity` 한 파일의 동시 변경을 감지했다. 해당 씬을 열거나 쓰거나 되돌리지 않았다.
- Unity **6000.6.4f1**로 돌아가 신규 폴더·PNG를 임포트해 `.meta`를 Unity가 생성하게 한다. Sprite / Single / Full Rect / Mip Maps 끔 / Alpha Is Transparency 켬 / 압축 없음. Max Size는 패널2048, 표면1024 이상(권장2048). 새 도트 그림은 Point 기준으로 확인하되 기존 BigCupCeramic의 임포트 설정은 유지한다.
- Claude 연결 확인: 표의 좌표/입력 영역 → 단면·액면 마스크 → TMP 슬롯 및 ℃ 폴백 → 스팀 토글/130px 피처 드래그 → 라떼아트 4단계·표면 아래부터 채움 → 1920×1080 캔버스에서 부모1.3배 → 고정 닫기 예약 위치 순으로 Play 검증한다.

## 2026-12-02 재작업 — 부드러운 기기 창 일러스트로 통일

이 절이 이전 기록의 도트·계단 외곽선·Point 필터 지시를 대체한다. `docs/ART_STYLE.md`의 **영업 중 기기 작업 창 예외**를 적용했다. 도트 확대, 디더링, 최근접 리샘플링을 사용하지 않았다. 표시 필터는 **Bilinear**다.

- 도구: OpenAI 내장 `image_gen.imagegen` 개별 원화 생성·스타일 편집. CLI/API 대체 없음. Pillow로 생성 알파 정리, 크롭·Lanczos/Bicubic 기하 정규화, 공통 캔버스 정렬, 효과 위상 파생, Jua 3배 안티앨리어싱 조판, 목업 합성. 이미지에 가변 숫자는 굽지 않았다.
- 실제 이미지 생성 입력으로 넣은 기준: `../DrinkRoom/Panel.png`, `BigCupCeramic.png`, `../ShotRoom/Panel.png`, `PortafilterEmpty.png`, `../DrinkTools/MilkCarton.png`. 라떼아트 스타일 편집에는 교체 전 `CupTopRim.png`, `ArtHeart.png`, `RosettaLeaves.png`, `ArtFailure.png`, `CupSide.png`를 편집 대상으로 함께 넣었다. 원화별 정확한 입력은 아래 표에 있다.
- 기존 에셋에서 직접 재사용한 바탕: `../DrinkTools/MilkCarton.png`, `MilkCartonPour.png`, `../DrinkRoom/SteamButton.png`, `Scale.png`, `BigCupCeramic.png`. 버튼 바탕은 기존 세이지 에나멜·금테를 유지하고 Jua를 조판했다. 잔은 재생성하지 않았다.
- 공통 원화 지시: “ONE production Unity sprite. Match supplied reference images in smooth painted illustration, soft upper-left light, fine warm contours, cream/oak/sage, refined brushed steel. No pixel art, no stepped outlines, no dithering, no text, numbers or unrelated objects.” 스타일 편집은 개별 지시에서 부드러운 기법과 보존 기하를 다시 명시했다.
- 디자인 좌표는 **1100×700, 왼쪽 위 원점**. 창 부모만 **1.3배** 표시한다. 표의 사각형은 투명 여백을 포함한 전체 PNG다. 알파 bbox로 런타임 재크롭하지 않는다. 공용 닫기 `(1000,36,64,64)`는 비워 두었다.
- 쓰기 대상은 PNG·두 폴더 Generation.md·두 목업뿐이다. Studio*.png는 보존했다. 코드·씬·프리팹·.meta를 작성하거나 수정하지 않았다. 기존 화풍 지침 이행과 아트 연결 좌표 기록이므로 추가·변경한 ADR은 없다.

### 선택 원화와 실제 개별 프롬프트

아래 키는 파일별 처리 표의 원화 키와 대응한다. 원화는 `$CODEX_HOME/generated_images/01a235c7-1310-73a2-883e-1d95876d756d/`에 보존하고 최종 PNG를 저장소에 저장했다. 같은 애니메이션의 4장은 해당 원화에서 크기·투명도 또는 내부 광택 위상만 파생했다.

| 원화 키 / 원본 | 실제 넣은 참조 이미지 (Art/UI 기준) | 개별 지시 |
|---|---|---|
| `pitcherback` / `exec-a7fcdb75-4b1a-49ed-9a1f-a01a9bf4c980.png` | `DrinkRoom/Panel.png`, `DrinkRoom/BigCupCeramic.png`, `DrinkTools/MilkCarton.png` | Empty steel pitcher seen from 60 degrees above horizontal, left handle, right spout, centered large opening. Smooth painted style matched to DrinkRoom Panel/BigCupCeramic and DrinkTools MilkCarton. |
| `panel` / `exec-65ed2d4c-2022-4412-bce0-134b6fc22061.png` | `DrinkRoom/Panel.png`, `ShotRoom/Panel.png` | Empty cafe workstation background, 11:7 composition. SAME walnut and fine gold frame as reference Panel, warm greige wall top 22%, broad light oak countertop occupying middle 65%, cream cabinetry bottom 13%. Top-down tilted counter perspective. No equipment or text. Blank top right. |
| `milk` / `exec-e72ebd72-390c-46fe-8dd6-12d4bc5a7089.png` | `DrinkRoom/BigCupCeramic.png`, `DrinkTools/MilkCarton.png` | ONLY a perfectly circular flat ivory milk surface disc, top-down orthographic, subtle creamy gloss and faint microtexture, no swirl or bubbles, no vessel. Disc fills canvas touching all four midpoints, smooth circular silhouette. |
| `swirl` / `exec-da593dd9-4700-4988-a21e-1d4c1feed66e.png` | `DrinkRoom/BigCupCeramic.png`, `DrinkTools/MilkCarton.png` | ONLY a perfectly circular top-down spiral of delicate pale cream flowing milk ribbons, transparent between ribbons. Gentle rotational vortex pattern with 3 flowing curved arms. No vessel or backdrop. Outer circular diameter fills square canvas. No elliptical perspective. |
| `wand` / `exec-acc285a9-7daa-4ae5-a2b7-13f45d090615.png` | `ShotRoom/Panel.png`, `ShotRoom/PortafilterEmpty.png` | ONLY a fixed stainless steel steam wand, view from 60 degrees above horizontal. Long silver pipe enters at top center, bends diagonally right then descends to small rounded perforated nozzle at bottom center. No valve, machine, vessel or steam. Entire pipe visible on tall transparent canvas. |
| `pitcherpour` / `exec-0c403250-faf1-495d-a253-cb0337c82d06.png` | `DrinkRoom/BigCupCeramic.png`, `ShotRoom/PortafilterEmpty.png` | ONLY a stainless milk pitcher tilted 55 degrees clockwise for pouring, handle on upper left, pointed SPOUT at lower RIGHT near (93% width,64% height). Creamy milk visible inside. No detached stream. Square transparent canvas, entire object visible. |
| `crema` / `exec-bc515410-586f-4aeb-b84b-b97b42b4353c.png` | `DrinkRoom/BigCupCeramic.png`, `ShotRoom/Panel.png` | ONLY perfectly round top-down caramel coffee crema surface, subtle soft mottled caramel gloss with tiny natural perimeter bubbles, no angular shading, no vessel, no white milk pattern. Circle fills square touching all four midpoints. |
| `depth` / `exec-ddadfd17-bfd8-47f9-884d-c6c8dd4ff758.png` | `ShotRoom/PortafilterEmpty.png`, `DrinkRoom/BigCupCeramic.png` | A SMALL simplified side cross-section of an empty stainless steel steaming pitcher for an instructional depth inset. Broad cutaway U-shaped steel wall, open top, flat bottom, visible inner silver cavity, no handle, nozzle, milk, text or stand. Front orthographic side view, neutral brushed metal, transparent background. |
| `rim` / `exec-20a5012b-fee8-4fec-b601-b71591676116.png` | `LatteArt/CupTopRim.png`, `DrinkRoom/BigCupCeramic.png` | Style-transfer edit target image 1 ONLY. Redraw the ceramic rim with refined smooth painted ivory, delicate gold hairline and soft gloss matching image 2. Keep exact circular center, transparent inner hole, right handle, silhouette proportions and full canvas composition. No pixelated steps or angular blocks. |
| `heart` / `exec-1eedd473-607a-4882-8c56-a1df490b5496.png` | `LatteArt/ArtHeart.png`, `DrinkRoom/BigCupCeramic.png` | Style-transfer edit target image 1 ONLY: smooth softly painted flowing microfoam heart. Keep same two lobes, pointed bottom, ivory ribbons and central placement with generous transparent margins; no vessel or backdrop. |
| `rosetta` / `exec-13faafe1-78d9-43ac-ab36-276ce844fa7e.png` | `LatteArt/RosettaLeaves.png`, `DrinkRoom/BigCupCeramic.png` | Style-transfer edit target image 1 ONLY: smooth flowing ivory milk rosetta leaves with delicate glossy shading. Keep SAME twelve paired leaves broad at bottom tapering up, transparent gaps, composition and generous margins. No stem, vessel or backdrop. |
| `failure` / `exec-7ee7574e-d26b-4ba7-94d2-d0949f84d562.png` | `LatteArt/ArtFailure.png`, `DrinkRoom/BigCupCeramic.png` | Style-transfer edit target image 1 ONLY: smooth flowing asymmetrical ivory microfoam puddle with three small blobs. Keep same composition and generous margins. No pixel edges, vessel or backdrop. |
| `puff` / `exec-631d82ae-8f02-474f-ba43-fa783304437c.png` | `DrinkRoom/BigCupCeramic.png`, `ShotRoom/Panel.png` | Only a small soft translucent white steam puff rising upwards from bottom-center origin, warm delicate hand-painted wisps. Transparent background, no objects. |
| `ripple` / `exec-d7b17dd2-aa76-4d26-b2fc-678aa98e8e3d.png` | `DrinkRoom/BigCupCeramic.png`, `DrinkTools/MilkCarton.png` | ONLY small top-down milk impact ring, subtle two concentric glossy cream ripples around center, tiny delicate microbubbles, genuinely transparent gaps and center, no liquid disc, cup or object. |
| `splash` / `exec-f3cc4a43-ec0f-42d4-8236-c46ff751ba5c.png` | `DrinkRoom/BigCupCeramic.png`, `DrinkTools/MilkCarton.png` | ONLY small cream milk splash crown seen obliquely from above, several gracefully arcing tiny droplets surrounding center, transparent center and background. No vessel or liquid disc. |
| `bubbles` / `exec-77ac751d-0930-4f2a-84b9-04326ab54252.png` | `DrinkRoom/BigCupCeramic.png`, `DrinkTools/MilkCarton.png` | ONLY scattered large glossy cream milk bubbles, around twenty varied translucent round domes spread evenly over a circular area, transparent between each. View top-down. No disc or vessel. |
| `foam` / `exec-a2cf5c07-604f-40bf-ac2e-86cedddc2ee7.png` | `DrinkRoom/BigCupCeramic.png`, `DrinkTools/MilkCarton.png` | Use case: stylized-concept. One flat top-down microfoam OVERLAY texture for a game milk surface. Square canvas completely filled with an EVEN sparse veil of tiny white/ivory microbubbles and delicate satin flecks, translucent genuinely transparent between tiny flecks. NO circular boundary, NO edge shading, NO dark pixels, NO shadow, NO raised dome, NO cup, no text. Extremely subtle and delicate. Match the smooth painted warm white highlights of supplied cup reference. This texture will be masked to an ellipse later. |
| `stream` / `exec-a99e25eb-d65d-4817-adc5-6b00f5a7819a.png` | `DrinkRoom/BigCupCeramic.png`, `DrinkTools/MilkCarton.png` | ONLY one long straight vertical continuous creamy milk stream, soft glossy cream highlights, slender ribbon with parallel edges and slight organic ripples. Extends top to bottom. Transparent background, no vessels or droplets. |
| `cupside` / `exec-d751b1a7-fa18-484e-919a-b8286d4c7ae5.png` | `LatteArt/CupSide.png (교체 전 편집 대상)`, `DrinkRoom/BigCupCeramic.png` | Use case: style-transfer. Image 1 is edit target. Redraw ONLY rendering into smooth softly painted cafe illustration matching image 2, no pixel blocks, stair steps or dithering. Preserve EXACT geometry: same wide low ivory ceramic teacup and saucer with right handle, gold rim, empty oval mouth; same silhouette, canvas placement and proportions. No text or added objects. Transparent background. |

### 이번 재작업 최종 파일 목록·파일별 처리

각 행은 실제 저장 PNG 한 장이다. 원화 키의 개별 지시와 아래 기하 정규화·Jua 처리 지시를 함께 적용했다.

| 파일 | PNG 크기 | 원화 / 파일별 처리 |
|---|---|---|
| `TopPanel.png` | 1100×700 | panel 원화 1100×700 Lanczos 정렬 |
| `TopPitcherBack.png` | 880×880 | pitcherback 원화 3×3 mesh 정렬; 입구 중심440,440, 반지름330,260 |
| `TopMilk.png` | 880×880 | milk 정원 원화 → 공통 액면 타원 중심440,440 rx324 ry254 |
| `TopSwirl.png` | 640×640 | 정원640×640, 반지름320; 런타임 세로압축 |
| `TopFoam.png` | 880×880 | milk 원화의 20% 알파 광택 위에 foam 미세 기포 원화를 합성; 공통 액면 타원 마스크 |
| `TopCoarseBubbles.png` | 880×880 | bubbles 원화 같은 액면 마스크 |
| `TopPitcherRim.png` | 880×880 | 같은 몸체에서 앞쪽 테두리·주둥이와 전면 분리; 액면 안쪽 완전 투명 |
| `TopWandOff.png` | 220×460 | wand 동일 원화·동일 노즐 끝(110,450), 상태 전환은 광택 불변 |
| `TopWandOn.png` | 220×460 | wand 동일 원화·동일 노즐 끝(110,450), 상태 전환은 광택 불변 |
| `TopSteamPuff0.png` | 256×256 | puff 원화, 중심(128,128), 위상0, 확대·알파 감쇠 |
| `TopSteamPuff1.png` | 256×256 | puff 원화, 중심(128,128), 위상1, 확대·알파 감쇠 |
| `TopSteamPuff2.png` | 256×256 | puff 원화, 중심(128,128), 위상2, 확대·알파 감쇠 |
| `TopSteamPuff3.png` | 256×256 | puff 원화, 중심(128,128), 위상3, 확대·알파 감쇠 |
| `TopStretchRipple0.png` | 256×256 | ripple 원화, 중심(128,128), 위상0, 확대·알파 감쇠 |
| `TopStretchRipple1.png` | 256×256 | ripple 원화, 중심(128,128), 위상1, 확대·알파 감쇠 |
| `TopStretchRipple2.png` | 256×256 | ripple 원화, 중심(128,128), 위상2, 확대·알파 감쇠 |
| `TopStretchRipple3.png` | 256×256 | ripple 원화, 중심(128,128), 위상3, 확대·알파 감쇠 |
| `TopSplash0.png` | 256×256 | splash 원화, 중심(128,128), 위상0, 확대·알파 감쇠 |
| `TopSplash1.png` | 256×256 | splash 원화, 중심(128,128), 위상1, 확대·알파 감쇠 |
| `TopSplash2.png` | 256×256 | splash 원화, 중심(128,128), 위상2, 확대·알파 감쇠 |
| `TopSplash3.png` | 256×256 | splash 원화, 중심(128,128), 위상3, 확대·알파 감쇠 |
| `TopDepthBack.png` | 300×280 | depth 원화 300×280 정렬 |
| `TopDepthMilk.png` | 240×192 | milk 원화 단면 채움; 단면 액체 사각형으로 클립, 아래 고정 세로 신축 |
| `TopDepthFoam.png` | 240×20 | milk 중앙 광택 원화 → 240×20 수평 띠, 알파200; 액면 상단에 배치 |
| `TopDepthNozzle.png` | 24×140 | wand 하단 파생, 끝 맨아래(12,139) |
| `TopDepthFrame.png` | 330×310 | 단면 외곽 장식; 안쪽 투명 처리 |
| `TopThermoFrame.png` | 400×36 | 3倍AA; 안쪽(8,7,384,22) |
| `TopThermoFill.png` | 384×22 | 완전 불투명 채움; 왼쪽 기준 가로 fill |
| `TopThermoBand.png` | 384×22 | 기준 범위 투명 오버레이; 수치 판정은 후속 구현 |
| `TopFoamFrame.png` | 400×36 | 3倍AA; 안쪽(8,7,384,22) |
| `TopFoamFill.png` | 384×22 | 완전 불투명 채움; 왼쪽 기준 가로 fill |
| `TopFoamBand.png` | 384×22 | 기준 범위 투명 오버레이; 수치 판정은 후속 구현 |
| `TopTextureFrame.png` | 400×36 | 3倍AA; 안쪽(8,7,384,22) |
| `TopTextureFill.png` | 384×22 | 완전 불투명 채움; 왼쪽 기준 가로 fill |
| `TopMilkCarton.png` | 300×400 | 기존 MilkCarton 알파 bbox 비례 정렬 |
| `TopMilkCartonPour.png` | 400×215 | 기존 MilkCartonPour 원화 크롭·정렬; 입구 원본(360,170) |
| `TopPitcherPour.png` | 360×360 | pitcherpour 원화 360×360; 주둥이 원본(334,230) 정렬 |
| `TopMilkStream0.png` | 48×256 | stream 원화, 동일 시작/끝, 하이라이트 위상0 |
| `TopMilkStream1.png` | 48×256 | stream 원화, 동일 시작/끝, 하이라이트 위상1 |
| `TopMilkStream2.png` | 48×256 | stream 원화, 동일 시작/끝, 하이라이트 위상2 |
| `TopMilkStream3.png` | 48×256 | stream 원화, 동일 시작/끝, 하이라이트 위상3 |
| `TopSteamedStream0.png` | 48×256 | stream 원화, 동일 시작/끝, 하이라이트 위상0 |
| `TopSteamedStream1.png` | 48×256 | stream 원화, 동일 시작/끝, 하이라이트 위상1 |
| `TopSteamedStream2.png` | 48×256 | stream 원화, 동일 시작/끝, 하이라이트 위상2 |
| `TopSteamedStream3.png` | 48×256 | stream 원화, 동일 시작/끝, 하이라이트 위상3 |
| `TopMilkButton.png` | 300×104 | DrinkRoom/SteamButton 원본 베벨 + Jua 우유 붓기 |
| `TopSteamOff.png` | 380×110 | DrinkRoom/SteamButton 원본 베벨 + Jua 스팀 켜기 |
| `TopSteamOn.png` | 380×110 | DrinkRoom/SteamButton 원본 베벨 + Jua 스팀 끄기 |
| `TopEmptyButton.png` | 300×110 | DrinkRoom/SteamButton 원본 베벨 + Jua 비우기 |
| `TopTitle.png` | 460×96 | Jua-Regular.ttf 정확한 문구: 우유 스티밍 |
| `TopSubtitle.png` | 720×56 | Jua-Regular.ttf 정확한 문구: 피처를 끌어 노즐 위치를 맞추세요 |
| `TopHintDrag.png` | 840×60 | Jua-Regular.ttf 정확한 문구: 좌우 = 소용돌이, 위로 = 깊게 |
| `TopHintPour.png` | 680×56 | Jua-Regular.ttf 정확한 문구: 잔 위로 끌면 부어요 |
| `TopLabelDepth.png` | 160×60 | Jua-Regular.ttf 정확한 문구: 깊이 |
| `TopLabelTemperature.png` | 150×60 | Jua-Regular.ttf 정확한 문구: 온도 |
| `TopLabelFoam.png` | 200×60 | Jua-Regular.ttf 정확한 문구: 거품량 |
| `TopLabelTexture.png` | 200×60 | Jua-Regular.ttf 정확한 문구: 거품 결 |
| `TopLabelPitcher.png` | 160×60 | Jua-Regular.ttf 정확한 문구: 피처 |
| `TopLabelLatte.png` | 120×40 | Jua-Regular.ttf 정확한 문구: 라떼 |
| `TopLabelCappuccino.png` | 176×40 | Jua-Regular.ttf 정확한 문구: 카푸치노 |
| `TopLabelFine.png` | 120×48 | Jua-Regular.ttf 정확한 문구: 고움 |
| `TopLabelCoarse.png` | 120×48 | Jua-Regular.ttf 정확한 문구: 거침 |

### 스팀 창 최종 배치표 (2026-12-02 Top 버전)

레이어 숫자가 클수록 앞이다. Off/On·세운 팩/붓는 팩·쉬는 피처/붓는 피처는 상태별로 교체한다. 프레임 0~3은 같은 위치에서 하나씩 재생한다. 완드와 효과는 입력을 받지 않으며 피처의 끌기 입력은 묶음 하나로 처리한다. 표는 **쉬는 위치**이며 목업만 피처 묶음을 왼쪽 55px 이동했다.

| 요소 / 파일 | 창 안 x,y,w,h | 레이어 순서 | 버튼/끌기 |
|---|---|---:|---|
| `TopPanel.png` | 0, 0, 1100, 700 | 0 | 표시 |
| `TopDepthFrame.png` | 732.5, 142.5, 165, 155 | 5 | 표시 |
| `../DrinkRoom/Scale.png (기존 재사용)` | 790, 553.333, 240, 140 | 8 | 표시 |
| `TopDepthBack.png` | 740, 150, 150, 140 | 10 | 표시 |
| `TopMilkCarton.png` | 42, 202, 150, 200 | 15 | 우유 붓기 버튼과 연동 |
| `TopPitcherBack.png` | 210, 80, 500, 500 | 20 | 피처 묶음 끌기 |
| `TopDepthMilk.png` | 755, 184, 120, 96 | 20 | 표시 |
| `../DrinkRoom/BigCupCeramic.png (기존 재사용)` | 782, 264, 256, 320 | 20 | 표시 |
| `TopMilk.png` | 210, 80, 500, 500 | 25 | 표시 |
| `TopDepthFoam.png` | 755, 184, 120, 10 | 25 | 표시 |
| `TopSwirl.png` | 275.91, 185.68, 368.18, 288.64 | 30 | 표시 |
| `TopDepthNozzle.png` | 805, 134, 12, 70 | 30 | 표시 |
| `TopFoam.png` | 210, 80, 500, 500 | 32 | 표시 |
| `TopCoarseBubbles.png` | 210, 80, 500, 500 | 34 | 표시 |
| `TopWandOff.png` | 405, 105, 110, 230 | 40 | 표시 |
| `TopWandOn.png` | 405, 105, 110, 230 | 40 | 표시 |
| `TopPitcherRim.png` | 210, 80, 500, 500 | 45 | 표시 |
| `TopSteamPuff0.png` | 396, 266, 128, 128 | 50 | 표시 |
| `TopSteamPuff1.png` | 396, 266, 128, 128 | 50 | 표시 |
| `TopSteamPuff2.png` | 396, 266, 128, 128 | 50 | 표시 |
| `TopSteamPuff3.png` | 396, 266, 128, 128 | 50 | 표시 |
| `TopStretchRipple0.png` | 396, 266, 128, 128 | 50 | 표시 |
| `TopStretchRipple1.png` | 396, 266, 128, 128 | 50 | 표시 |
| `TopStretchRipple2.png` | 396, 266, 128, 128 | 50 | 표시 |
| `TopStretchRipple3.png` | 396, 266, 128, 128 | 50 | 표시 |
| `TopSplash0.png` | 396, 266, 128, 128 | 50 | 표시 |
| `TopSplash1.png` | 396, 266, 128, 128 | 50 | 표시 |
| `TopSplash2.png` | 396, 266, 128, 128 | 50 | 표시 |
| `TopSplash3.png` | 396, 266, 128, 128 | 50 | 표시 |
| `TopMilkStream0.png` | 323, 230, 24, 62 | 50 | 표시 |
| `TopMilkStream1.png` | 323, 230, 24, 62 | 50 | 표시 |
| `TopMilkStream2.png` | 323, 230, 24, 62 | 50 | 표시 |
| `TopMilkStream3.png` | 323, 230, 24, 62 | 50 | 표시 |
| `TopSteamedStream0.png` | 892, 353, 24, 85 | 50 | 표시 |
| `TopSteamedStream1.png` | 892, 353, 24, 85 | 50 | 표시 |
| `TopSteamedStream2.png` | 892, 353, 24, 85 | 50 | 표시 |
| `TopSteamedStream3.png` | 892, 353, 24, 85 | 50 | 표시 |
| `TopThermoFill.png` | 903.2, 176.8, 153.6, 8.8 | 55 | 표시 |
| `TopFoamFill.png` | 903.2, 246.8, 153.6, 8.8 | 55 | 표시 |
| `TopTextureFill.png` | 903.2, 316.8, 153.6, 8.8 | 55 | 표시 |
| `TopMilkCartonPour.png` | 155, 145, 200, 107.5 | 55 | 표시 |
| `TopPitcherPour.png` | 737, 238, 180, 180 | 55 | 잔 위 드래그 상태 |
| `TopThermoBand.png` | 903.2, 176.8, 153.6, 8.8 | 58 | 표시 |
| `TopFoamBand.png` | 903.2, 246.8, 153.6, 8.8 | 58 | 표시 |
| `TopThermoFrame.png` | 900, 174, 160, 14.4 | 60 | 표시 |
| `TopFoamFrame.png` | 900, 244, 160, 14.4 | 60 | 표시 |
| `TopTextureFrame.png` | 900, 314, 160, 14.4 | 60 | 표시 |
| `TopTitle.png` | 44, 34, 230, 48 | 70 | 표시 |
| `TopSubtitle.png` | 45, 90, 360, 28 | 70 | 표시 |
| `TopHintDrag.png` | 220, 575, 420, 30 | 70 | 표시 |
| `TopHintPour.png` | 720, 365, 340, 28 | 70 | 표시 |
| `TopLabelDepth.png` | 744, 110, 80, 30 | 70 | 표시 |
| `TopLabelTemperature.png` | 900, 138, 75, 30 | 70 | 표시 |
| `TopLabelFoam.png` | 900, 208, 100, 30 | 70 | 표시 |
| `TopLabelTexture.png` | 900, 278, 100, 30 | 70 | 표시 |
| `TopLabelPitcher.png` | 234, 129, 80, 30 | 70 | 표시 |
| `TopLabelLatte.png` | 920, 258, 60, 20 | 70 | 표시 |
| `TopLabelCappuccino.png` | 990, 258, 88, 20 | 70 | 표시 |
| `TopLabelFine.png` | 895, 333, 60, 24 | 70 | 표시 |
| `TopLabelCoarse.png` | 1010, 333, 60, 24 | 70 | 표시 |
| `TopMilkButton.png` | 42, 430, 150, 52 | 75 | 클릭 |
| `TopSteamOff.png` | 250, 610, 190, 55 | 75 | 클릭 |
| `TopSteamOn.png` | 250, 610, 190, 55 | 75 | 클릭 |
| `TopEmptyButton.png` | 460, 610, 150, 55 | 75 | 클릭 |

| TMP 피처 g | 314,129,96,30 | 80 | 가변 값 빈 자리 |
| TMP 온도 ℃ | 1000,138,60,30 | 80 | 가변 값 빈 자리 |
| TMP 거품량 % | 1000,208,60,30 | 80 | 가변 값 빈 자리 |
| TMP 거품 결 % | 1000,278,60,30 | 80 | 가변 값 빈 자리 |
| TMP 저울 g | 850,633.333,120,40 | 80 | 기존 LCD 빈 자리 |
| 기존 공용 닫기 | 1000,36,64,64 | 100 | 클릭 / PNG 새로 만들지 않음 |

### 스팀 창 기하 계약

아래 값은 입력·판정 코드를 구현한 결과가 아닌 연결용 아트 좌표다. 물리 수치나 레시피 판정은 확정하지 않는다.

| 항목 | 정확한 계약 |
|---|---|
| 피처 공통 묶음 | `TopPitcherBack`, `TopMilk`, `TopFoam`, `TopCoarseBubbles`, `TopPitcherRim`: **880×880**, 중심 **(440,440)**. 쉬는 표시 사각형 **(210,80,500,500)**, 배율 **25/44**. 다섯 레이어를 함께 이동·스케일한다. |
| 가득 찬 액면 | 원본 중심 **(440,440), rx324, ry254**, bbox **(116,186,648,508)**. 창 중심 **(460,330), rx184.0909, ry144.3182**, bbox **(275.9091,185.6818,368.1818,288.6364)**. 몸체 타원 반지름330/260보다 6px 안쪽이어서 내벽과 전면 테두리가 남는다. |
| 최소 표시 액면 | `TopMilk` 및 표면 오버레이를 같은 중심에서 **0.62배**로 표시하는 연결 기준. 원본 rx200.88/ry157.48, 창 rx114.1364/ry89.4773, bbox **(345.8636,240.5227,228.2727,178.9546)**. 우유 없음은 액면 레이어를 숨겨 빈 바닥을 표시한다. 최소량 판정 수치를 뜻하지 않는다. |
| 소용돌이 원본 | `TopSwirl` **640×640**, 중심320,320, 원형 반지름320. 정원 원본을 먼저 회전하고 표면 부모에서 세로로 누른다. 원본 나선은 24% 알파로 절제했다. |
| 소용돌이 배치 | 가득 찬 상태 **(275.9091,185.6818,368.1818,288.6364)**. 정사각형 대비 세로 압축률 **508/648 = 0.7839506173**. 양에 따라 위 액면과 같은 0.62~1 스케일을 적용한다. 타원 PNG 자체를 회전하지 않는다. |
| 고정 완드 | `TopWandOff/On` **220×460**, 원본 노즐 끝 **(110,450)**. 표시 **(405,105,110,230)**, 노즐 끝 창 **(460,330)**. 두 상태의 캔버스·노즐 위치와 금속 실루엣이 같다. On은 효과 레이어와 버튼 문구로 구별한다. |
| 피처 좌우 이동 | 쉬는 위치에서 **−130~+130px**, 공통 사각형 x80~340. 가득 찬 액면에서 노즐이 타원 안에 남는 수학적 최대 비켜남은 **184.09px**(수직 오프셋0, 배율1). 실제 권장 범위130px은 경계 여유를 남긴다. 최소 액면에서는 이 값을 그대로 쓰지 않고 타원식으로 더 좁게 제한한다. |
| 피처 들어 올리기 | 공통 사각형 y80에서 **위로 0~60px**, 즉 y20~80. 부모 스케일 **1~1.08**을 중앙 기준으로 적용할 수 있다. 배율1이고 위로60px이면 수직 오프셋60에 대한 가득 찬 액면 최대 가로 비켜남은 약 **167.43px**다. |
| 노즐 내부 판정 기하 | 피처 액면 중심 C, 현재 rx/ry와 부모 스케일 s를 써서 **((460−Cx)/(rx·s))² + ((330−Cy)/(ry·s))² ≤ 1**. 양·이동·확대 후 좌표로 평가한다. 가운데/가장자리/공기 주입의 임계값은 연결 코드가 정한다. |
| 효과 공통 중심 | `TopSteamPuff0~3`, `TopStretchRipple0~3`, `TopSplash0~3`는 **256×256**, 노즐 기준 **(128,128)**. 기본 표시 **(396,266,128,128)**으로 중심은(460,330). 김은 중심에서 위로 피어오르고 파문·튀김은 중심 주변이다. Canvas bbox를 다시 잡지 않는다. |
| 깊이 단면 | Back **300×280**, 표시 **(740,150,150,140)**. 전체 Frame **330×310**, 표시 **(732.5,142.5,165,155)**. 액체 영역 창 **(755,184,120,96)**, 단면 Back 로컬 **(30,68,240,192)**. 하단 y280 고정, 세로만 채움/신축하고 사각형 영역으로 클리핑한다. |
| 단면 폼·노즐 | Foam 원본240×20, 표시 **(755,184,120,10)**을 액면 상단으로 이동. Nozzle 원본 **24×140**, 끝 **(12,139)**, 기본 표시 **(805,134,12,70)**, 끝 약 **(811,203.5)**. 노즐 PNG 아래끝을 잠김 깊이 기준으로 쓴다. |
| 게이지 원본 | Thermo/Foam/Texture Frame 모두 **400×36**, 투명 내부 **(8,7,384,22)**. Fill은 **384×22** 불투명 직사각형이다. Frame 배율0.4이므로 안쪽 영역은 아래와 같다. |
| 온도 내부 | **(903.2,176.8,153.6,8.8)**. Band는 같은 사각형, 원본 강조 x135~240. TMP는(1000,138,60,30). |
| 거품량 내부 | **(903.2,246.8,153.6,8.8)**. Band는 같은 사각형. '라떼'·'카푸치노' 라벨은 안내용이며 수치 임계값을 확정하지 않는다. |
| 거품 결 내부 | **(903.2,316.8,153.6,8.8)**. 왼쪽 '고움', 오른쪽 '거침', 채움은 왼쪽에서 오른쪽으로 증가한다. |
| 우유팩 붓기 | `TopMilkCartonPour` **400×215**, 표시 **(155,145,200,107.5)**. 입구 기준 원본 **(360,170)** → 창 **(335,230)**. `TopMilkStream0~3` **48×256**, 중심x24, 표시 **(323,230,24,62)** → (335,292). 쉬는 피처 액면 왼쪽 안으로 들어간다. |
| 기존 잔·저울 | 잔 `../DrinkRoom/BigCupCeramic.png` **512×640**를 **(782,264,256,320)**에 그대로 사용. 저울 `../DrinkRoom/Scale.png` **720×420**를 **(790,553.333,240,140)**에 그대로 사용. 컵 바닥 y264+632/2=**580**, 저울 상판 y553.333+80/3=**580**. |
| 잔 위 붓는 피처 | `TopPitcherPour` **360×360**, 표시 **(737,238,180,180)**. 주둥이 원본 **(334,230)** / 표시 로컬 **(167,115)** / 창 **(904,353)**. |
| 스팀우유 줄기 | `TopSteamedStream0~3` **48×256**, 중심x24. 표시 **(892,353,24,85)** → 잔 안쪽 **(904,438)**. 줄기는 가로 중심 고정, 세로만 신축. 실제 우유 폭은 캔버스보다 가늘다. |
| 잔 위 붓기 영역 | 피처 묶음의 **액면 중심 C**가 **(840,398,130,72)**에 들어가면 붓기 상태로 전환한다. 이는 컵 손잡이/받침이 아닌 입구 안쪽 영역이다. 전환 후 붓는 피처는 위 고정 사각형으로 스냅한다. 스티밍의 좌우±130/위60 범위는 가열 조작 기준이며 잔으로 옮기는 끌기를 제한하지 않는다. 옮기는 중 노즐이 액면 밖이면 김 효과를 쓴다. 중심(840,400)일 때 공통 사각형(590,150,500,500)이 창 안에 있으므로 진입이 가능하다. |
| 목업 상태 | 피처 묶음만 왼쪽55px 이동: 사각형 **(155,80,500,500)**, 액면 중심 **(405,330)**. 완드 끝(460,330)은 중심에서 오른쪽55px 비켜 있고 TopSwirl·작은 파문 표시. On 버튼 표시, 가변 숫자는 표시하지 않았다. |

### 검수·Unity 연결

- 최종 PNG **Top 62장**, 목업 `docs/mockups/SteamWindowMockup.png` **1100×700**. 단면·게이지·붓기 상태는 위 계약으로 연결한다. `.meta`는 Unity가 자동 생성하도록 둔다.
- Unity **6000.6.4f1**에서 임포트 → Sprite / Single / Full Rect / **Bilinear** / Mip Maps 끔 / Alpha Is Transparency 켬 / Max Size2048 / 압축 없음 확인 → 코드 연결 담당자가 위 배치 적용 → 부모1.3배에서 좌우·위로 끌기, 고정 노즐·정원 회전, 얕게/깊게 효과, 빈 바닥·양 변화·잔 위 붓기를 Play 확인한다. 이번 납품에 코드 연결이나 Play 검증은 포함하지 않는다.

최종 검수: Top62장·Latte61장 RGBA/크기/투명 RGB0, 효과4장씩의 서로 다른 해시, 라떼 기존61장 캔버스 유지와 전부 재작업, 피처 주둥이 실측(334,230), 두 목업1100×700 확인. 목업과 전체 에셋 검수시트에서 부드러운 화풍·한글 철자를 확인했다. 코드·씬·프리팹·.meta·.asset 1,758개 작업 전후 해시 동일. `bash .github/scripts/check-repo.sh` **통과(추적 파일2,732개)**, 이번 두 Generation.md의 `git diff --check` 통과. 저장소 전체 diff에는 기존 씬의 공백 오류가 있으나 해당 씬은 건드리지 않았다. 저장소 검사는 추적 파일 기준이므로 신규 Top PNG의 .meta 동반 검사는 Unity 임포트 후 진행한다. 검수 원본·후처리·검사 결과는 저장소 밖 `scratchpad/codex/art-rework/`에 보존했다.


## V3 버전 (2026-12-02)

- 범위: PNG 32장, 두 목업, 이 절만. 기존 Top PNG를 보존했다. 코드·씬·프리팹·.meta·.asset는 변경하지 않았다.
- 도구: OpenAI 내장 `image_gen.imagegen`으로 원화와 효과 프레임별 생성. Node.js/pngjs로 캔버스 정렬·타원 마스크·레이어 분리·합성, Windows System.Drawing과 저장소 Jua로 고정 문구 조판. Python 이미지 편집 및 CLI/API 대체 경로는 사용하지 않았다.
- 스타일 참조: 실제 열어 본 `TopPitcherBack.png`, 직전 `docs/mockups/SteamWindowMockup.png`. 목업의 `../DrinkRoom/BigCupCeramic.png`·`Scale.png`와 Top 패널·라벨·게이지·버튼을 그대로 사용한다. 부드러운 따뜻한 일러스트, 도트 금지.
- 사용자 3차 피드백이 이 절의 우선 기준이다. ADR-0062의 별도 깊이 단면 구성은 이번 아트 배치에서 제외한다. 사용자가 변경 파일을 PNG·Generation.md·목업으로 제한하여 ADR은 추가·수정하지 않았다. 이 절은 코드 구현이나 게임 밸런스 확정이 아닌 연결용 아트 계약이다.
- 디자인 좌표: **1100×700, 왼쪽 위 원점, x 오른쪽·y 아래쪽**, 표는 투명 여백을 포함한 전체 캔버스 사각형. 각 PNG는 RGBA, 완전 투명 픽셀 RGB=0.

### V3 파일 목록 / 파일별 프롬프트·처리

공통 생성 프롬프트: “Use case: stylized-concept. Single production game sprite / texture / effect. Soft smooth painted cafe illustration, warm ivory and brushed steel, no pixel art, no text, true transparent background.” 참조는 화풍·재질용이고 직전 넓은 피처 비율은 계승하지 않는다. 효과 원화는 개별 호출했고 시트 분할은 하지 않았다. 검수 중 배경·기기가 섞인 프레임은 제외하고 아래 선택 원화에서 공통 캔버스 프레임을 파생했다.

| 파일 | 원본 PNG 크기 | 파일별 프롬프트 / 처리 | 생성 원화 |
|---|---|---|---|
| `V3Carton.png` | 300×400 | Upright ivory milk carton, sage green lower band, thin gold trim, tiny milk-drop emblem, open screw spout at top right, no lettering. / 300×400, 외곽 12px 기준 맞춤. 쉬는 모습에서 팩 전체를 끈다. | exec-a3d50643-69ed-4a6d-9c95-63ed9faa0750.png |
| `V3CartonPour.png` | 480×360 | Same ivory and sage carton tilted 60 degrees clockwise, base upper-left, open screw spout lower-right pointing downward, no stream, no letters, no pitcher. / 480×360에 맞춤. 주둥이 원화 기준(1098,897) → 최종 로컬(376.6154,332.1231). | exec-90519863-cf40-47b3-b1b6-62949ec2e9ea.png |
| `V3CoarseSurface.png` | 640×640 | Circular distribution of irregular large milk foam bubbles, only sparse bubble rims and highlights on transparent background, no opaque disk or vessel. / 640×640 공통 원 마스크, 원화 알파×0.8. 우유와 같은 각도로 회전. | exec-f1440e1f-1736-4d0c-9683-616b18177565.png |
| `V3EntryRipple0.png` | 256×256 | Tiny gentle concentric ivory ripple arcs at the nozzle entry, no disk or nozzle. / EntryRipple1 선택 원화에서 152×152 축소, 중심 고정, 알파0.65. 배경이 남은 최초 생성본은 미사용. | exec-b7cf1d39-a198-4f5e-b8c8-584aca307e80.png |
| `V3EntryRipple1.png` | 256×256 | Tiny gentle concentric ivory ripple arcs at the nozzle entry, no disk or nozzle. 33-degree view, elliptical ratio 0.54. Animation frame 2: expanding outward. Keep origin centered. / 256×256 공통 캔버스, 중심(128,128), 표시 모양은 압축률0.54의 납작한 타원. | exec-b7cf1d39-a198-4f5e-b8c8-584aca307e80.png |
| `V3EntryRipple2.png` | 256×256 | Tiny gentle concentric ivory ripple arcs at the nozzle entry, no disk or nozzle. 33-degree view, elliptical ratio 0.54. Animation frame 3: widest with delicate outward motion. Keep origin centered. / 256×256 공통 캔버스, 중심(128,128), 표시 모양은 압축률0.54의 납작한 타원. | exec-9b01154c-4bc4-4a16-a7a0-1012a05f6497.png |
| `V3EntryRipple3.png` | 256×256 | Tiny gentle concentric ivory ripple arcs at the nozzle entry, no disk or nozzle. / EntryRipple1 선택 원화에서 248×248 축소, 중심 고정, 알파0.24. 피처가 들어간 최초 생성본은 미사용. | exec-b7cf1d39-a198-4f5e-b8c8-584aca307e80.png |
| `V3FoamSurface.png` | 640×640 | Perfect circular microfoam overlay, overhead, sparse silky white sheen arcs and tiny asymmetric bubbles, mostly translucent, no vessel. / 640×640 공통 원 마스크, 원화 알파×0.45. 우유와 같은 각도로 회전. | exec-b2e8f938-0c74-42d5-91cd-4992d0e3a550.png |
| `V3HintCarton.png` | 560×120 | 우유팩을 피처 위로 끌어 부어요 / Jua-Regular.ttf로 560×120, 두 줄 조판. 색 #5A3520, 크림 #FFF3D6 외곽선. | Jua 조판 / 기존 Top 원화 |
| `V3HintPitcher.png` | 800×144 | 피처를 끌어요: 좌우 = 소용돌이, 위로 = 깊게 / Jua-Regular.ttf로 800×144, 두 줄 조판. 같은 색·외곽선. | Jua 조판 / 기존 Top 원화 |
| `V3MilkStream0.png` | 48×256 | Straight continuous vertical milk ribbon, parallel edges, subtle cream ripples, fixed endpoints, no detached droplets. / 기존 TopMilkStream0.png를 RGBA 그대로 V3 이름으로 복제. 48×256, 시작(24,0), 끝(24,256), 세로만 신축. 원화 프롬프트와 출처는 Top 버전 기록을 계승. | Jua 조판 / 기존 Top 원화 |
| `V3MilkStream1.png` | 48×256 | Straight continuous vertical milk ribbon, parallel edges, subtle cream ripples, fixed endpoints, no detached droplets. / 기존 TopMilkStream1.png를 RGBA 그대로 V3 이름으로 복제. 48×256, 시작(24,0), 끝(24,256), 세로만 신축. 원화 프롬프트와 출처는 Top 버전 기록을 계승. | Jua 조판 / 기존 Top 원화 |
| `V3MilkStream2.png` | 48×256 | Straight continuous vertical milk ribbon, parallel edges, subtle cream ripples, fixed endpoints, no detached droplets. / 기존 TopMilkStream2.png를 RGBA 그대로 V3 이름으로 복제. 48×256, 시작(24,0), 끝(24,256), 세로만 신축. 원화 프롬프트와 출처는 Top 버전 기록을 계승. | Jua 조판 / 기존 Top 원화 |
| `V3MilkStream3.png` | 48×256 | Straight continuous vertical milk ribbon, parallel edges, subtle cream ripples, fixed endpoints, no detached droplets. / 기존 TopMilkStream3.png를 RGBA 그대로 V3 이름으로 복제. 48×256, 시작(24,0), 끝(24,256), 세로만 신축. 원화 프롬프트와 출처는 Top 버전 기록을 계승. | Jua 조판 / 기존 Top 원화 |
| `V3MilkSurface.png` | 640×640 | Perfect circular disk of warmed creamy ivory milk, exactly overhead, delicate asymmetric spiral cream streaks, scattered tiny bubbles, subtle warm sheen, no dramatic vortex hole, no vessel. / 640×640 정원으로 정규화·원 외부 투명. 별도 나선 레이어 대신 이 표면 자체를 회전한다. | exec-5c4eb4e5-9677-4aae-b67f-ae81ec7d5ba1.png |
| `V3PitcherBack.png` | 700×780 | STYLE ONLY reference; one empty tall narrow professional steaming pitcher, soft brushed steel. Camera 33 degrees looking down, horizontal mouth ellipse ratio 0.54, long vertical side wall, subtly tapered base, small upper-left spout and right handle, no text. / 생성 원화 입구 실측 중심(490,297), 반지름(340,237)을 최종(300,170), 반지름(260,140.4)에 구간별 정렬. 전체를 700×780 공통 캔버스로 정규화. 뒤벽·안쪽·빈 바닥·손잡이와 전면 뒤에 가려질 지지 몸통을 포함한다. | exec-53e75f4c-7e74-450a-bc4d-63eded0e626d.png |
| `V3PitcherFront.png` | 700×780 | Same pitcher and registration; front wall, front lip and left spout only, transparent inside. / 같은 정렬 원화에서 앞 타원의 아래 경계 y=170+140.4√(1−((x−300)/260)²), 테두리 5px를 포함한 앞벽만 분리. 두 레이어의 위치 오차 없음. | exec-53e75f4c-7e74-450a-bc4d-63eded0e626d.png |
| `V3Splash0.png` | 256×256 | Small low milk splash crown at vessel edge with a few droplets, flat elliptical base, no vessel. 33-degree view, elliptical ratio 0.54. Animation frame 1: emerging small and tight. Keep origin centered. / 256×256 공통 캔버스, 중심(128,128), 표시 모양은 압축률0.54의 납작한 타원. | exec-729d8181-6124-43b4-9b79-9395ed01ac7a.png |
| `V3Splash1.png` | 256×256 | Small low milk splash crown at vessel edge with a few droplets, flat elliptical base, no vessel. 33-degree view, elliptical ratio 0.54. Animation frame 2: expanding outward. Keep origin centered. / 256×256 공통 캔버스, 중심(128,128), 표시 모양은 압축률0.54의 납작한 타원. | exec-982f3808-3abb-4023-85ad-3eca4135ed14.png |
| `V3Splash2.png` | 256×256 | Small low milk splash crown at vessel edge with a few droplets, flat elliptical base, no vessel. 33-degree view, elliptical ratio 0.54. Animation frame 3: widest with delicate outward motion. Keep origin centered. / 256×256 공통 캔버스, 중심(128,128), 표시 모양은 압축률0.54의 납작한 타원. | exec-4242ed1d-da04-4520-9a43-d5b691a30f51.png |
| `V3Splash3.png` | 256×256 | Small low milk splash crown at vessel edge with a few droplets, flat elliptical base, no vessel. 33-degree view, elliptical ratio 0.54. Animation frame 4: dissipating faint wisps. Keep origin centered. / 256×256 공통 캔버스, 중심(128,128), 표시 모양은 압축률0.54의 납작한 타원. | exec-39f557cf-f984-439f-b4d7-f48eb43be901.png |
| `V3SteamPuff0.png` | 256×256 | Sparse translucent white steam wisps rising upward from the fixed center origin, no nozzle or objects. 33-degree view, elliptical ratio 0.54. Animation frame 1: emerging small and tight. Keep origin centered. / 256×256 공통 캔버스, 하단 원점(128,128), 김은 원점 위로 피어오름. | exec-800709ec-e0a6-461e-aa59-e1fbc5205f39.png |
| `V3SteamPuff1.png` | 256×256 | Sparse translucent white steam wisps rising upward from the fixed center origin, no nozzle or objects. 33-degree view, elliptical ratio 0.54. Animation frame 2: expanding outward. Keep origin centered. / 256×256 공통 캔버스, 하단 원점(128,128), 김은 원점 위로 피어오름. | exec-e96a5e04-9fb1-47ba-86b0-535b03c32e80.png |
| `V3SteamPuff2.png` | 256×256 | Sparse translucent white steam wisps rising upward from the fixed center origin, no nozzle or objects. 33-degree view, elliptical ratio 0.54. Animation frame 3: widest with delicate outward motion. Keep origin centered. / 256×256 공통 캔버스, 하단 원점(128,128), 김은 원점 위로 피어오름. | exec-016c608f-ce05-47b4-ba9c-3fe613b135d1.png |
| `V3SteamPuff3.png` | 256×256 | Sparse translucent white steam wisps rising upward from the fixed center origin, no nozzle or objects. 33-degree view, elliptical ratio 0.54. Animation frame 4: dissipating faint wisps. Keep origin centered. / 256×256 공통 캔버스, 하단 원점(128,128), 김은 원점 위로 피어오름. | exec-af6771c1-27e5-4bd3-a061-d7ab4045ee2e.png |
| `V3Stretch0.png` | 256×256 | ONLY six small ivory bubble rings plus four tiny milk droplets and a subtle thin elliptical ripple; true transparent centers and background, no milk surface, no filled disc, no vessel. / 선택 원화를 180×97에 맞춘 뒤 프레임별 크기0.68/0.85/1/0.9, 알파0.85/1/0.9/0.4, 중심128 고정. 우유 바탕이 남은 최초 생성본들은 미사용. | exec-e279f21a-af8b-43f5-a182-a65e1e306a10.png |
| `V3Stretch1.png` | 256×256 | ONLY six small ivory bubble rings plus four tiny milk droplets and a subtle thin elliptical ripple; true transparent centers and background, no milk surface, no filled disc, no vessel. / 선택 원화를 180×97에 맞춘 뒤 프레임별 크기0.68/0.85/1/0.9, 알파0.85/1/0.9/0.4, 중심128 고정. 우유 바탕이 남은 최초 생성본들은 미사용. | exec-e279f21a-af8b-43f5-a182-a65e1e306a10.png |
| `V3Stretch2.png` | 256×256 | ONLY six small ivory bubble rings plus four tiny milk droplets and a subtle thin elliptical ripple; true transparent centers and background, no milk surface, no filled disc, no vessel. / 선택 원화를 180×97에 맞춘 뒤 프레임별 크기0.68/0.85/1/0.9, 알파0.85/1/0.9/0.4, 중심128 고정. 우유 바탕이 남은 최초 생성본들은 미사용. | exec-e279f21a-af8b-43f5-a182-a65e1e306a10.png |
| `V3Stretch3.png` | 256×256 | ONLY six small ivory bubble rings plus four tiny milk droplets and a subtle thin elliptical ripple; true transparent centers and background, no milk surface, no filled disc, no vessel. / 선택 원화를 180×97에 맞춘 뒤 프레임별 크기0.68/0.85/1/0.9, 알파0.85/1/0.9/0.4, 중심128 고정. 우유 바탕이 남은 최초 생성본들은 미사용. | exec-e279f21a-af8b-43f5-a182-a65e1e306a10.png |
| `V3WandOff.png` | 200×560 | Long slender stainless steel steam wand descending from above, small mounting cap and gentle upper bend, long straight vertical pipe, perforated nozzle at bottom center, no machine or steam. / 200×560, 노즐 끝(100,550)에 정렬. 가느다란 관의 끝까지 포함. | exec-f4af551f-c380-4e97-9ab3-d31c47afae27.png |
| `V3WandOn.png` | 200×560 | Same wand, same canvas, same nozzle tip; preserve metal silhouette exactly. / Off와 동일한 금속 PNG. On 상태는 재사용 TopSteamOn 버튼과 효과로 표시하며 완드 자체는 번쩍이거나 움직이지 않는다. | exec-f4af551f-c380-4e97-9ab3-d31c47afae27.png |
| `V3WhirlShade.png` | 640×640 | Stationary circular milk shading overlay: subtle warm-gray depressed center fading outward, softly luminous raised circular edge; no spiral, no bubbles, transparent. / 생성 원화의 중앙·외곽 음영을 정원 프로파일로 정리: 중앙 반경0.32에 따뜻한 회색 알파 최대0.20, 가장자리 반경0.91에 크림 광택 알파 최대0.32, 원 바깥0. 회전하지 않는다. | exec-1d55b0e1-5cc3-47d3-877e-a5b9e52231ab.png |

### V3 최종 배치표

쉬는 상태 기준이다. 숫자가 클수록 앞이며, 동적 표면·파문은 아래 기하식으로 재배치한다. Off/On·세운 팩/기울인 팩은 동시에 표시하지 않는다. 효과 0~3은 같은 캔버스에서 한 장씩 표시한다. 모든 수치·상태 TMP 자리는 목업에서 비웠다.

| 요소 / 파일 (.png) | 창 안 x,y,w,h | 레이어 순서 | 끌기 / 버튼 |
|---|---|---:|---|
| TopPanel | 0, 0, 1100, 700 | 0 | 표시 |
| ../DrinkRoom/Scale | 790, 553.333, 240, 140 | 8 | 표시 |
| ../DrinkRoom/BigCupCeramic | 782, 264, 256, 320 | 12 | 기존 잔 |
| V3Carton | 70, 260, 150, 200 | 15 | 우유팩 끌기 |
| V3PitcherBack | 350, 245, 350, 390 | 20 | 피처 묶음 끌기 |
| V3MilkSurface | 370, 259.8, 260, 140.4 | 25 | 표면 부모 / 양에 따라 이동·축소 |
| V3FoamSurface | 370, 259.8, 260, 140.4 | 26 | 같은 회전 |
| V3CoarseSurface | 370, 259.8, 260, 140.4 | 27 | 같은 회전 / 상태 알파 |
| V3WhirlShade | 370, 259.8, 260, 140.4 | 28 | 회전 안 함 / 상태 알파 |
| V3WandOff / V3WandOn | 450, 39, 100, 280 | 35 | 고정 / 액면 아래 마스크 |
| V3MilkStream0~3 | 436.308, 276.062, 24, 70.038 | 36 | 붓기 예시: 표면까지 세로 신축 |
| V3EntryRipple0~3 | 436, 266, 128, 128 | 38 | 교점 중심 / 깊게 |
| V3Stretch0~3 | 436, 266, 128, 128 | 38 | 교점 중심 / 얕게 |
| V3PitcherFront | 350, 245, 350, 390 | 40 | 피처 묶음 끌기 |
| V3Splash0~3 | 436, 266, 128, 128 | 45 | 표면 가장자리 교점 |
| V3SteamPuff0~3 | 436, 250, 128, 128 | 45 | 우유 밖: 노즐 끝 중심 |
| V3CartonPour | 260, 110, 240, 180 | 50 | 붓기 상태 교체 / 주둥이448.308,276.062 |
| TopThermoFill | 799.8, 178.2, 230.4, 13.2 | 55 | 왼쪽부터 채움 |
| TopFoamFill | 799.8, 248.2, 230.4, 13.2 | 55 | 왼쪽부터 채움 |
| TopTextureFill | 799.8, 318.2, 230.4, 13.2 | 55 | 왼쪽부터 채움 |
| TopThermoBand | 799.8, 178.2, 230.4, 13.2 | 58 | 표시 |
| TopFoamBand | 799.8, 248.2, 230.4, 13.2 | 58 | 표시 |
| TopThermoFrame | 795, 174, 240, 21.6 | 60 | 표시 |
| TopFoamFrame | 795, 244, 240, 21.6 | 60 | 표시 |
| TopTextureFrame | 795, 314, 240, 21.6 | 60 | 표시 |
| TopTitle | 44, 34, 230, 48 | 70 | 표시 |
| TopSubtitle | 45, 90, 360, 28 | 70 | 표시 |
| V3HintCarton | 44, 477, 280, 60 | 70 | 표시 |
| V3HintPitcher | 650, 48, 400, 72 | 70 | 표시 |
| TopHintPour | 720, 365, 340, 28 | 70 | 표시 |
| TopLabelPitcher | 620, 142, 80, 30 | 70 | 표시 |
| TopLabelTemperature | 795, 138, 75, 30 | 70 | 표시 |
| TopLabelFoam | 795, 208, 100, 30 | 70 | 표시 |
| TopLabelTexture | 795, 278, 100, 30 | 70 | 표시 |
| TopLabelLatte | 820, 258, 60, 20 | 70 | 안내 |
| TopLabelCappuccino | 944, 258, 88, 20 | 70 | 안내 |
| TopLabelFine | 790, 333, 60, 24 | 70 | 표시 |
| TopLabelCoarse | 990, 333, 60, 24 | 70 | 표시 |
| TopSteamOff / TopSteamOn | 60, 560, 190, 55 | 75 | 클릭 |
| TopEmptyButton | 80, 620, 150, 55 | 75 | 클릭 |
| TMP 피처 g | 620, 180, 130, 30 | 80 | 가변 값 |
| TMP 온도 ℃ | 950, 138, 90, 30 | 80 | 가변 값 |
| TMP 거품량 % | 950, 208, 90, 30 | 80 | 가변 값 |
| TMP 거품 결 % | 950, 278, 90, 30 | 80 | 가변 값 |
| TMP 상태 | 70, 175, 245, 40 | 80 | 가변 상태 |
| TMP 저울 g | 850, 633.333, 120, 40 | 80 | 가변 값 |
| 기존 공용 닫기 | 1000, 36, 64, 64 | 100 | 클릭 / 비워 둠 |

### V3 기하 계약

| 항목 | 좌표 / 연결 규칙 |
|---|---|
| 피처 묶음 쉬는 사각형 | **(350,245,350,390)**. Back/Front 원본은 모두 **700×780**, 표시 배율0.5, 동일 원점·같은 사각형·같은 이동량. 몸통 폭 약260px, 표시 높이 약375px; 손잡이·주둥이를 포함한 캔버스 폭은350px이다. |
| 앞뒤 겹침 | Back20 → 우유25 → 폼26 → 큰 거품27 → 고정 음영28 → 마스크된 완드35 → 파문/줄기36~38 → Front40. Front의 속은 투명. 액면이 내려갈수록 앞벽 아래로 가려진다. 빈 상태에서는 모든 표면을 숨겨 Back의 안쪽·바닥 묘사를 노출한다. |
| 바닥 액면 기준 | 원본 로컬 중심 **(300,630)** → 창 중심 **(500,560)**, **rx96px**, ry51.84px. 기준 bbox **(404,508.16,192,103.68)**. 앞벽에 가려질 수 있는 내부 기준이며 빈 상태에 우유를 그리지 않는다. |
| 입구 액면 기준 | 원본 로컬 중심 **(300,170)** → 창 중심 **(500,330)**, **rx130px**, ry70.2px. bbox **(370,259.8,260,140.4)**. 입구 금속 테두리는 Front가 덮는다. |
| 양에 따른 표면 | 정규화된 아트 채움값 q∈[0,1]: **C=(500+dx,560−230q−lift)**, **rx=96+34q**, **ry=0.54rx**. 실제 용량(g)과 q 대응은 코드 담당 범위. 정원 원본은640×640, 중심(320,320), 반지름320, **세로 압축률0.54**. 정원 텍스처를 먼저 회전하고 그 부모를 타원으로 압축한다. 이미 찌그러진 타원 자체를 회전하지 않는다. |
| 전체 우유 회전 | MilkSurface·FoamSurface·CoarseSurface는 같은 중심·각도로 통째로 회전. WhirlShade는 같은 타원 크기와 위치를 따르되 회전하지 않으며 세기 알파만 변경. 중앙 패임은 음영 표현이고 메시 변형은 요구하지 않는다. |
| 고정 완드 | Off/On 원본 **200×560**, 표시 **(450,39,100,280)**. 노즐 끝 원본 로컬 **(100,550)** → **창(500,314)**. 노즐 끝과 완드 부모는 피처 이동을 따라가지 않는다. |
| 액면 가림 / 담김 | 세로 관의 액면 교점 **E=(500,Cy)**, 표면 내부에 관이 있을 때 완드의 y≥Cy 부분을 마스크로 숨긴다. 노즐 끝(500,314)까지는 변하지 않는다. 시각적 잠김 깊이=314−Cy (양수일 때). 파문은 고정 노즐 끝이 아닌 E에 붙인다. 피처를 들어 올릴수록 보이는 관이 짧아진다. |
| 위로 최대 이동 | **lift=0~211.5px**. 쉬면 입구 Cy330, 노즐 y314이므로 노즐 끝이 입구 위16px. 최대로 들면 내부 바닥 중심 y348.5, 노즐 y314: 바닥에서34.5px 위 = 내부 기준 높이230px의 **15%**. 최대 묶음 사각형(350,33.5,350,390). 이 범위는 조작용이며 잔으로 옮기는 끌기는 별도다. |
| 좌우 최대 이동 | 가득 찬 표면 rx130의 **85%=110.5px**, 즉 **dx=−110.5~+110.5**. 현재 양에서는 **abs(dx)≤0.85(96+34q)**로 줄인다. 관 중심선 x500이 표면 안에 남도록 한다. 기울기·픽셀 샘플링을 추가할 때도 금속 두께 여유를 남긴다. |
| 효과 캔버스 / 중심 | 네 묶음 각각4프레임, 모두 **256×256**, 고정 기준점 **(128,128)**. 기본 표시128×128. EntryRipple·Stretch는 **(Ex−64,Ey−64,128,128)**. Splash는 가장자리 교점을 같은 중심에 맞춘다. SteamPuff는 우유 밖일 때 고정 노즐 끝 중심 **(436,250,128,128)**. PNG의 파문 모양이 이미0.54로 납작하므로 효과 캔버스를 다시 세로 압축하지 않는다. |
| 우유팩 쉬는 사각형 | **(70,260,150,200)**, 원본300×400. 팩 전체가 끌기 입력을 받는다. 기존 TopMilkButton은 V3 배치에서 쓰지 않는다. |
| 붓는 팩 / 주둥이 | 원본480×360, 표시240×180. 원본 주둥이 로컬 **(376.6154,332.1231)**, 표시 로컬 **(188.3077,166.0615)**. 목업 표시 사각형 **(260,110,240,180)**이므로 주둥이 창 좌표 **(448.3077,276.0615)**. 기울어진 그림으로 교체해 계속 들고 있는 동안 붓는다. |
| 피처 위 판정 영역 | 쉬는 위치 기준 **(350,180,300,155)**. 끄는 팩의 주둥이가 이 영역에 들어오는지 판정하며, 피처 이동 시 같은 dx,−lift로 영역을 이동한다. 바깥 손잡이는 판정 영역이 아니다. 붓기 상태에서 주둥이 기준으로 그림을 정렬한다. |
| 우유 줄기 | 원본48×256, 시작(24,0), 끝(24,256). 표시 폭24 고정, 주둥이 x를 중심으로 y=주둥이Y에서 현재 액면Y까지 **높이만 변경**. 좌우 팩 이동이 지나치면 표면 타원 내부의 착수점으로 팩 붓기 위치를 스냅한다. 표면 위 착수점에 작은 EntryRipple 사용 가능. 줄기 아래쪽은 Front가 가린다. |
| 게이지 원본 / 내부 | Top*Frame400×36, 내부(8,7,384,22), 표시 배율0.6. Frame=(795,Y,240,21.6), 내부=(799.8,Y+4.2,230.4,13.2). Y=174/244/314. Fill은 내부 왼쪽 고정 채움, Band는 같은 내부 사각형. 라떼·카푸치노는 기존 안내 라벨이며 판정 수치가 아니다. |
| 잔·저울 | 기존 BigCupCeramic512×640 → **(782,264,256,320)**. Scale720×420 → **(790,553.333,240,140)**. 컵 바닥 y580, 저울 상판 y580 유지. LCD TMP=(850,633.333,120,40). |
| 버튼 / TMP / 닫기 | 왼쪽 스팀 버튼(60,560,190,55), 비우기(80,620,150,55). 피처·온도·거품·상태 TMP는 위 배치표. 공용 닫기(1000,36,64,64)는 예약만 하며 새 그림은 없음. |
| 스티밍 목업 | **dx=−35, lift=105, q=1**, 묶음(315,140,350,390), 액면 중심(465,225), rx130/ry70.2. 고정 노즐 끝(500,314), 잠김89px로 최대195.5px의 약46%. 보이는 관을 y225에서 잘라 끝을 숨기고 EntryRipple을(500,225)에 겹친다. 표면 원본 회전각0.43rad, 음영은 비회전. |
| 우유팩 목업 | **dx=0, lift=0, q=0.93**, 액면 중심(500,346.1), rx127.62/ry68.9148. 팩(260,110,240,180), 주둥이(448.3077,276.0615) → 줄기 표시(436.3077,276.0615,24,70.0385). 완드는Off이고 끝314가 액면346.1 위에 있다. q가 증가하면 액면 중심이330으로 올라오고 반지름도130까지 커진다. |

### V3 검수 / Unity 연결

- 두 목업은 위 PNG를 배치한 실제 합성 결과다. 깊이 단면 없음, 우유 붓기 버튼 없음, 상태 글자와 가변 수치 그림 없음. 한글 두 라벨의 철자·Jua 표시, 좁고 긴 피처, 납작한 표면, 앞벽 가림, 주둥이와 줄기의 접점을 육안 검수한다.
- 검수 기록은 저장소 밖 `scratchpad/codex/steam-v3/`의 sources.json, placements.json, Validation.json, Gallery.png에 보관. 보호 대상1,823개의 작업 전후 SHA-256을 비교해 변경0개를 확인한다. 신규 PNG의 .meta는 만들지 않았다.
- Unity **6000.6.4f1**로 돌아가 자동 임포트 → V3 PNG 선택 → Sprite/Single/Full Rect, **Bilinear**, Mip Maps 끔, Alpha Is Transparency 켬, 압축 없음, Max Size2048 확인. 이후 연결 담당자가 위 레이어 순서·정원 회전 부모·완드 마스크·팩 유지 붓기를 연결한다. Play에서 빈 피처/부분량/가득 참, 최대 들어 올림, 좌우 한계, 팩 붓기와 효과 전환을 확인한다. 코드 연결·Unity Play 검증은 이번 작업 범위에 포함되지 않는다.

최종 검수 결과: V3 PNG **32장**, RGBA·투명 RGB0·표면640×640·앞뒤700×780·완드200×560 확인. 효과4종과 줄기 모두 각4프레임의 SHA-256이 서로 다름. 목업 두 장 **1100×700**. 노즐 쉬는 간격16px·최대 들어 올림211.5px·바닥 위15%·좌우110.5px와 주둥이/줄기 접점 검증 통과. 보호 파일1,823개 변경0. `bash .github/scripts/check-repo.sh` **통과(추적 파일2,732개)**, `git diff --check -- Assets/_Project/Art/UI/SteamRoom/Generation.md` 통과. V3의 `.meta` 일부는 실행 중인 Unity가 자동 생성한 것을 관찰했으며 에이전트가 만들거나 수정하지 않았다.

### V3 적용 후 정리 (2026-12-02, Claude)

- V3 배치에서 쓰지 않는 Top 그림 34장(`TopDepth*`, `TopMilk`, `TopSwirl`, `TopFoam`, `TopCoarseBubbles`, `TopPitcherBack`, `TopPitcherRim`, `TopWandOff/On`, `TopSteamPuff0~3`, `TopStretchRipple0~3`, `TopSplash0~3`, `TopMilkStream0~3`, `TopMilkCarton`, `TopMilkCartonPour`, `TopMilkButton`, `TopHintDrag`, `TopLabelDepth`)은 삭제했다. 위 Top 버전 기록은 이력으로 남긴다.
- 계속 쓰는 Top 그림: `TopPanel`, 게이지(`TopThermo*`, `TopFoam{Frame,Fill,Band}`, `TopTexture*`), 라벨(`TopTitle`, `TopSubtitle`, `TopHintPour`, `TopLabel*` 중 깊이 제외), 버튼(`TopSteamOff/On`, `TopEmptyButton`), 잔 붓기(`TopPitcherPour`, `TopSteamedStream0~3`).
- 좌우 이동은 계약의 고정 ±110.5 대신 코드가 "지금 표면 반지름 × 0.95"로 제한한다 (가장자리 0.85 이상에서 튀는 판정이 나와야 하므로).

### 거품량·거품 결 삭제 (2026-12-02, Claude, ADR-0064)

- 스티밍 판정이 온도만 남아 거품 관련 그림 13장을 삭제했다: `V3FoamSurface`, `V3CoarseSurface`, `TopFoamFrame/Fill/Band`, `TopTextureFrame/Fill`, `TopLabelFoam`, `TopLabelTexture`, `TopLabelLatte`, `TopLabelCappuccino`, `TopLabelFine`, `TopLabelCoarse`. 오른쪽 게이지는 온도계 하나다.
- 우유팩 붓기: 포인터 자리 대신 **피처 입구 위 고정 자리**에서 기울인다. 붓는 동안 주둥이 = 피처 묶음 위치 + (98.3, −31.06), 쉬는 위치에서 창 (448.3, 276.1) — V3 우유팩 목업과 같은 자세. 피처를 들거나 옮기면 따라간다.

### 배치 조정 (2026-12-02, Claude, 사용자 요청)

- 안내 문구 그림 삭제: `TopSubtitle`('피처를 끌어 노즐 위치를 맞추세요'), `V3HintPitcher`, `V3HintCarton`, `TopHintPour`. 제목과 TMP 상태 글자만 남는다.
- 저울·잔을 작업대 상판 위로 193px 올렸다: 저울 (790,360.333,240,140) — 바닥 y≈492, 잔 (782,71,256,320), 잔 위 붓기 영역 (790,137,240,170), 잔 위 피처 (737,45,180,180), 스팀 우유 줄기 (892,160,24,85), 저울 무게 TMP (850,440.333,120,40).
- 온도계는 잔과 겹쳐 왼쪽 위로 옮겼다: 라벨 (44,104,75,30), 온도 TMP (194,104,90,30), 테두리 (44,140,240,21.6), 안쪽 (48.8,144.2,230.4,13.2). 상태 TMP (44,180,280,40).

### 피처 0.7배·자유 끌기 (2026-12-02, Claude, ADR-0066)

- 피처 묶음·앞벽 (395,270.5,245,273) — 배치표의 0.7배, 입구 가운데 (500,330)과 노즐 끝 (500,314)은 그대로.
- 우유 표면(묶음 왼쪽 위 기준): 거의 빔 (105,−114.5) r82.9 ~ 가득 (105,−59.5) r91, 세로 0.54. 실제 바닥까지 내리지 않고 입구 근처에서만 오르내려 늘 보이게 했다 (사용자 요청).
- 위로 드는 높이 0~110, 노즐 효과 90x90, 기울인 우유팩 168x126 (주둥이 = 묶음 + (68.8,−21.7), 쉴 때 창 (463.8,292.2)), 우유 줄기 폭 17.
- 우유팩은 팩 그림과 피처 앞벽 사각형이 겹치면 붓는다.
