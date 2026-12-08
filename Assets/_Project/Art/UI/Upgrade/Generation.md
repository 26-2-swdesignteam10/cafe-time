# 장비 업그레이드 / 알바생 고용 UI 생성 기록

- 날짜: 2026-11-26.
- 도구: OpenAI 내장 image_gen, Python 3 / Pillow 12.3.0. CLI/API는 사용하지 않았다.
- 범위: 새 UI 에셋 PNG 27개 제작. 화면 대체 기능·흐름·게임 수치·코드는 변경하지 않았다.
- 기존 파일은 참조와 복사만 했다. .meta 생성·커밋 없음. ADR 추가·변경 없음. 기존 ADR-0008과 ADR-0026을 따른다.

## 스타일·구성 참조

- 사용자 시안: `C:/Users/k9425/AppData/Local/Temp/claude/bd37fc10698b196c/8a676556-5541-47b6-ba2f-aa4ffc0de2df/scratchpad/mockup/UpgradeMockup.png`, 같은 폴더의 `StaffMockup.png`. 두 시안의 구성과 아트 방향을 확인했다.
- `../OpenPrep/CardFrame.png`, `BuyButton.png`, `StartButton.png`, `CatalogPanel.png`, `TabSelected.png`, `TabNormal.png`: 계단식 모서리, 나무 베벨, 금색 안쪽 선, 크림·주황 면의 기준. 생성 도구에는 파일별 대응 프레임·탭을 참조 이미지로 전달했다.
- `../Settlement/NightBackground.png`: 야경 구도, 덩굴·꽃·차양·창문 불빛. 생성 도구에 직접 전달했다.
- `../../Sprites/Cafe/StationDishwash.png`, `StationIceMaker.png`, `StationEspresso.png`, `StationPos.png`, `StationTrayReturn.png`, `StationWater.png`: 각 장비의 실제 기기 참조로 생성 도구에 직접 전달했다.
- `../../Fonts/Jua-Regular.ttf`, `../OpenPrep/Generation.md`, `../Score/Generation.md`의 Jua 재조판 절, `docs/ART_STYLE.md`.

## 공통 프롬프트

> Production Unity sprites for a cozy Korean pixel art cafe game. Crisp stepped pixel outlines; warm walnut, honey gold and cream palette; transparent backgrounds; fully visible edges with padding.

공통 요구는 단독 정면 UI 스프라이트, 나무 프레임과 금색 안쪽 선, 바깥 투명·내부 불투명, 글자·숫자 없음이다. 배경만 완전 불투명 야경이다. 장비는 기존 맵 기기의 스테인리스·무광 검정·오크 재질과 시점을 유지한다.

## 파일별 생성 프롬프트

### Background.png

Production Unity sprites for a cozy Korean pixel art cafe game. Crisp stepped pixel outlines; warm walnut, honey gold and cream palette; transparent backgrounds; fully visible edges with padding. Use case: stylized-concept. Create Background.png, ONE 1920x1080 landscape fully opaque night cafe exterior background, matching supplied NightBackground reference and UpgradeMockup composition extremely closely: ivy and tiny cream flowers hanging over dark timber cafe facade, striped awnings, golden illuminated windows, dark navy night sky at upper left, warm cobbled pavement. No words, letters, numbers, UI, panels or people. Darken overall scene slightly for foreground UI readability, retain golden window lights. Reference images are STYLE AND COMPOSITION REFERENCES only. No transparency for this background.

### Panel.png

Production Unity sprites for a cozy Korean pixel art cafe game. Crisp stepped pixel outlines; warm walnut, honey gold and cream palette; transparent backgrounds; fully visible edges with padding. Use case: stylized-concept. ONE isolated production UI sprite, front orthographic view. Match reference frame materials closely: dark coffee #380F00 edges, walnut #90471B and #5D2608 beveled wood, honey gold inset line, cream #FAEAC2. Opaque object interior, actual transparent exterior with equal padding. NO text, numbers, icons, symbols, logos or watermarks. Uniform border thickness for 9-slice, flat single-color center, no texture across the center. Wide empty wooden main panel 1800:760, straight orange brown frame, gold inner line, flat cream interior.

### TabOn.png

Production Unity sprites for a cozy Korean pixel art cafe game. Crisp stepped pixel outlines; warm walnut, honey gold and cream palette; transparent backgrounds; fully visible edges with padding. Use case: stylized-concept. ONE isolated production UI sprite, front orthographic view. Match reference frame materials closely: dark coffee #380F00 edges, walnut #90471B and #5D2608 beveled wood, honey gold inset line, cream #FAEAC2. Opaque object interior, actual transparent exterior with equal padding. NO text, numbers, icons, symbols, logos or watermarks. Uniform border thickness for 9-slice, flat single-color center, no texture across the center. Empty active tab 640:150, stepped corners, orange face, gold inset and walnut bevel.

### TabOff.png

Production Unity sprites for a cozy Korean pixel art cafe game. Crisp stepped pixel outlines; warm walnut, honey gold and cream palette; transparent backgrounds; fully visible edges with padding. Use case: stylized-concept. ONE isolated production UI sprite, front orthographic view. Match reference frame materials closely: dark coffee #380F00 edges, walnut #90471B and #5D2608 beveled wood, honey gold inset line, cream #FAEAC2. Opaque object interior, actual transparent exterior with equal padding. NO text, numbers, icons, symbols, logos or watermarks. Uniform border thickness for 9-slice, flat single-color center, no texture across the center. Empty inactive tab 640:150, stepped corners, cream face, gold inset and walnut bevel.

### EquipmentCard.png

Production Unity sprites for a cozy Korean pixel art cafe game. Crisp stepped pixel outlines; warm walnut, honey gold and cream palette; transparent backgrounds; fully visible edges with padding. Use case: stylized-concept. ONE isolated production UI sprite, front orthographic view. Match reference frame materials closely: dark coffee #380F00 edges, walnut #90471B and #5D2608 beveled wood, honey gold inset line, cream #FAEAC2. Opaque object interior, actual transparent exterior with equal padding. NO text, numbers, icons, symbols, logos or watermarks. Uniform border thickness for 9-slice, flat single-color center, no texture across the center. Empty equipment card 260:330, upper square icon frame, lower half plain cream.

### EquipmentCardSelected.png

Production Unity sprites for a cozy Korean pixel art cafe game. Crisp stepped pixel outlines; warm walnut, honey gold and cream palette; transparent backgrounds; fully visible edges with padding. Use case: stylized-concept. ONE isolated production UI sprite, front orthographic view. Match reference frame materials closely: dark coffee #380F00 edges, walnut #90471B and #5D2608 beveled wood, honey gold inset line, cream #FAEAC2. Opaque object interior, actual transparent exterior with equal padding. NO text, numbers, icons, symbols, logos or watermarks. Uniform border thickness for 9-slice, flat single-color center, no texture across the center. Same equipment card silhouette and icon frame, thick orange selected outline, fully opaque cream interior.

### StageBox.png

Production Unity sprites for a cozy Korean pixel art cafe game. Crisp stepped pixel outlines; warm walnut, honey gold and cream palette; transparent backgrounds; fully visible edges with padding. Use case: stylized-concept. ONE isolated production UI sprite, front orthographic view. Match reference frame materials closely: dark coffee #380F00 edges, walnut #90471B and #5D2608 beveled wood, honey gold inset line, cream #FAEAC2. Opaque object interior, actual transparent exterior with equal padding. NO text, numbers, icons, symbols, logos or watermarks. Uniform border thickness for 9-slice, flat single-color center, no texture across the center. Empty stage description box 520:150, cream center, walnut bevel and gold inner rim.

### StageBoxDone.png

Production Unity sprites for a cozy Korean pixel art cafe game. Crisp stepped pixel outlines; warm walnut, honey gold and cream palette; transparent backgrounds; fully visible edges with padding. Use case: stylized-concept. ONE isolated production UI sprite, front orthographic view. Match reference frame materials closely: dark coffee #380F00 edges, walnut #90471B and #5D2608 beveled wood, honey gold inset line, cream #FAEAC2. Opaque object interior, actual transparent exterior with equal padding. NO text, numbers, icons, symbols, logos or watermarks. Uniform border thickness for 9-slice, flat single-color center, no texture across the center. Empty completed stage box 520:150, darker muted beige center, walnut bevel.

### StageArrow.png

Production Unity sprites for a cozy Korean pixel art cafe game. Crisp stepped pixel outlines; warm walnut, honey gold and cream palette; transparent backgrounds; fully visible edges with padding. Use case: stylized-concept. ONE isolated production UI sprite, front orthographic view. Match reference frame materials closely: dark coffee #380F00 edges, walnut #90471B and #5D2608 beveled wood, honey gold inset line, cream #FAEAC2. Opaque object interior, actual transparent exterior with equal padding. NO text, numbers, icons, symbols, logos or watermarks. Uniform border thickness for 9-slice, flat single-color center, no texture across the center. One orange right-pointing chevron >, stepped pixel edges, transparent outside, no shaft.

### ButtonPrimary.png

Production Unity sprites for a cozy Korean pixel art cafe game. Crisp stepped pixel outlines; warm walnut, honey gold and cream palette; transparent backgrounds; fully visible edges with padding. Use case: stylized-concept. ONE isolated production UI sprite, front orthographic view. Match reference frame materials closely: dark coffee #380F00 edges, walnut #90471B and #5D2608 beveled wood, honey gold inset line, cream #FAEAC2. Opaque object interior, actual transparent exterior with equal padding. NO text, numbers, icons, symbols, logos or watermarks. Uniform border thickness for 9-slice, flat single-color center, no texture across the center. Empty action button 720:150, orange face, walnut bevel and gold inner rule.

### ButtonDisabled.png

Production Unity sprites for a cozy Korean pixel art cafe game. Crisp stepped pixel outlines; warm walnut, honey gold and cream palette; transparent backgrounds; fully visible edges with padding. Use case: stylized-concept. ONE isolated production UI sprite, front orthographic view. Match reference frame materials closely: dark coffee #380F00 edges, walnut #90471B and #5D2608 beveled wood, honey gold inset line, cream #FAEAC2. Opaque object interior, actual transparent exterior with equal padding. NO text, numbers, icons, symbols, logos or watermarks. Uniform border thickness for 9-slice, flat single-color center, no texture across the center. Empty disabled button 720:150, desaturated gray beige face and gray brown bevel.

### StaffCard.png

Production Unity sprites for a cozy Korean pixel art cafe game. Crisp stepped pixel outlines; warm walnut, honey gold and cream palette; transparent backgrounds; fully visible edges with padding. Use case: stylized-concept. ONE isolated production UI sprite, front orthographic view. Match reference frame materials closely: dark coffee #380F00 edges, walnut #90471B and #5D2608 beveled wood, honey gold inset line, cream #FAEAC2. Opaque object interior, actual transparent exterior with equal padding. NO text, numbers, icons, symbols, logos or watermarks. Uniform border thickness for 9-slice, flat single-color center, no texture across the center. Empty tall staff card 400:620, walnut gold frame, square portrait inset at top, plain cream lower area.

### StaffSlotPanel.png

Production Unity sprites for a cozy Korean pixel art cafe game. Crisp stepped pixel outlines; warm walnut, honey gold and cream palette; transparent backgrounds; fully visible edges with padding. Use case: stylized-concept. ONE isolated production UI sprite, front orthographic view. Match reference frame materials closely: dark coffee #380F00 edges, walnut #90471B and #5D2608 beveled wood, honey gold inset line, cream #FAEAC2. Opaque object interior, actual transparent exterior with equal padding. NO text, numbers, icons, symbols, logos or watermarks. Uniform border thickness for 9-slice, flat single-color center, no texture across the center. Empty tall staff slots panel 400:620, walnut gold frame, cream inside, no subdivisions.

### StaffSlotEmpty.png

Production Unity sprites for a cozy Korean pixel art cafe game. Crisp stepped pixel outlines; warm walnut, honey gold and cream palette; transparent backgrounds; fully visible edges with padding. Use case: stylized-concept. ONE isolated production UI sprite, front orthographic view. Match reference frame materials closely: dark coffee #380F00 edges, walnut #90471B and #5D2608 beveled wood, honey gold inset line, cream #FAEAC2. Opaque object interior, actual transparent exterior with equal padding. NO text, numbers, icons, symbols, logos or watermarks. Uniform border thickness for 9-slice, flat single-color center, no texture across the center. Empty staff slot 360:150, beige dashed pixel border, opaque cream center.

### PortraitFrame.png

Production Unity sprites for a cozy Korean pixel art cafe game. Crisp stepped pixel outlines; warm walnut, honey gold and cream palette; transparent backgrounds; fully visible edges with padding. Use case: stylized-concept. ONE isolated production UI sprite, front orthographic view. Match reference frame materials closely: dark coffee #380F00 edges, walnut #90471B and #5D2608 beveled wood, honey gold inset line, cream #FAEAC2. Opaque object interior, actual transparent exterior with equal padding. NO text, numbers, icons, symbols, logos or watermarks. Uniform border thickness for 9-slice, flat single-color center, no texture across the center. Empty square portrait frame 200:200, narrow stepped walnut gold rim, transparent outside AND inside.

### IconDishwasher.png

Production Unity sprites for a cozy Korean pixel art cafe game. Crisp stepped pixel outlines; warm walnut, honey gold and cream palette; transparent backgrounds; fully visible edges with padding. Use case: stylized-concept. ONE isolated equipment inventory icon for a 256x256 UI sprite: a stainless sink cabinet with curved faucet on left and a rack of inverted white cups and dishes on right. Supplied StationDishwash.png is the exact equipment identity reference: match its silhouette, materials, colors and front slightly elevated view. Retain clean minimal stainless silver, charcoal thin outlines, restrained 2-3 shade blocks. Match existing map equipment closely, no scene or enclosing frame. Equipment centered with generous transparent space around every edge. No text, numbers, logos, letters or cast shadow outside object. Real transparent background, opaque machine.

### IconIceMaker.png

Production Unity sprites for a cozy Korean pixel art cafe game. Crisp stepped pixel outlines; warm walnut, honey gold and cream palette; transparent backgrounds; fully visible edges with padding. Use case: stylized-concept. ONE isolated equipment inventory icon for a 256x256 UI sprite: a compact stainless ice maker with dark glass upper bin filled with chunky pale blue ice cubes, lower metal front and vent slits. Supplied StationIceMaker.png is the exact equipment identity reference: match its silhouette, materials, colors and front slightly elevated view. Retain clean minimal stainless silver, charcoal thin outlines, restrained 2-3 shade blocks. Match existing map equipment closely, no scene or enclosing frame. Equipment centered with generous transparent space around every edge. No text, numbers, logos, letters or cast shadow outside object. Real transparent background, opaque machine.

### IconEspresso.png

Production Unity sprites for a cozy Korean pixel art cafe game. Crisp stepped pixel outlines; warm walnut, honey gold and cream palette; transparent backgrounds; fully visible edges with padding. Use case: stylized-concept. ONE isolated equipment inventory icon for a 256x256 UI sprite: a black coffee grinder beside a two-group stainless espresso machine, both on a low stainless cabinet. Supplied StationEspresso.png is the exact equipment identity reference: match its silhouette, materials, colors and front slightly elevated view. Retain clean minimal stainless silver, charcoal thin outlines, restrained 2-3 shade blocks. Match existing map equipment closely, no scene or enclosing frame. Equipment centered with generous transparent space around every edge. No text, numbers, logos, letters or cast shadow outside object. Real transparent background, opaque machine.

### IconPos.png

Production Unity sprites for a cozy Korean pixel art cafe game. Crisp stepped pixel outlines; warm walnut, honey gold and cream palette; transparent backgrounds; fully visible edges with padding. Use case: stylized-concept. ONE isolated equipment inventory icon for a 256x256 UI sprite: a black POS monitor on its pedestal and a separate small payment card terminal at right. Supplied StationPos.png is the exact equipment identity reference: match its silhouette, materials, colors and front slightly elevated view. Retain clean minimal stainless silver, charcoal thin outlines, restrained 2-3 shade blocks. Match existing map equipment closely, no scene or enclosing frame. Equipment centered with generous transparent space around every edge. No text, numbers, logos, letters or cast shadow outside object. Real transparent background, opaque machine.

### IconTrayReturn.png

Production Unity sprites for a cozy Korean pixel art cafe game. Crisp stepped pixel outlines; warm walnut, honey gold and cream palette; transparent backgrounds; fully visible edges with padding. Use case: stylized-concept. ONE isolated equipment inventory icon for a 256x256 UI sprite: a tall narrow warm oak tray return shelving cart with four horizontal tray shelf openings and dark short base. Supplied StationTrayReturn.png is the exact equipment identity reference: match its silhouette, materials, colors and front slightly elevated view. Retain clean minimal stainless silver, charcoal thin outlines, restrained 2-3 shade blocks. Match existing map equipment closely, no scene or enclosing frame. Equipment centered with generous transparent space around every edge. No text, numbers, logos, letters or cast shadow outside object. Real transparent background, opaque machine.

### IconWater.png

Production Unity sprites for a cozy Korean pixel art cafe game. Crisp stepped pixel outlines; warm walnut, honey gold and cream palette; transparent backgrounds; fully visible edges with padding. Use case: stylized-concept. ONE isolated equipment inventory icon for a 256x256 UI sprite: a compact stainless water dispenser with black top control strip, red and blue taps, drip tray and black base. Supplied StationWater.png is the exact equipment identity reference: match its silhouette, materials, colors and front slightly elevated view. Retain clean minimal stainless silver, charcoal thin outlines, restrained 2-3 shade blocks. Match existing map equipment closely, no scene or enclosing frame. Equipment centered with generous transparent space around every edge. No text, numbers, logos, letters or cast shadow outside object. Real transparent background, opaque machine.

## Jua 조판·복사 지시

| 파일 | 정확한 문구 | 채움 높이 | 채움 / 외곽선 |
|---|---|---:|---|
| LabelTabUpgrade.png | 장비 업그레이드 | 56px | #380F00 / #FCF0CA 3px |
| LabelTabStaff.png | 알바생 고용 | 56px | #380F00 / #FCF0CA 3px |
| LabelTitleUpgrade.png | 장비 업그레이드 | 96px | #FCF0CA / #380F00 4px |
| LabelTitleStaff.png | 알바생 고용 | 96px | #FCF0CA / #380F00 4px |
| LabelMoney.png | 보유금 | 72px | #FCF0CA / #380F00 3px |
| StartButton.png | 영업 시작 | 기존 80px | 기존 Jua 조판 보존 |

- 글자는 AI로 그리지 않고 지정 Jua 폰트로 조판했다. 4배 해상도에서 글리프를 그린 뒤 채움 경계로 자르고 종횡비를 유지해 목표 채움 높이를 맞췄다. 고해상도 마스크 확장으로 외곽선을 만든 뒤 Lanczos로 축소하고 사방 8px 투명 여백을 더했다. 글리프를 임의로 굵게 만들거나 최근접 보간으로 도트화하지 않았다.
- LabelMoney는 기존 OpenPrep/LabelMoney.png의 작은 금색 동전 장식을 읽어 보존하고 새 Jua 글자 앞에 배치했다.
- StartButton은 OpenPrep/StartButton.png를 바이트 그대로 복사했다. 기존 Jua 문구는 정확히 "영업 시작"이며 공백 하나를 유지한다.
- 장비 이름·단계·금액·설명·일당·직원 이름·인원 수·별 등은 이미지에 넣지 않았다. 카드의 아이콘·초상화 틀도 비어 있다.

## 후처리

1. 알파 128 초과 본체 경계로 생성 원화를 크롭했다. 패널·카드·버튼·탭·빈 슬롯·화살표·초상화 틀은 NEAREST로 지정 캔버스보다 가로세로 16px 작은 크기로 맞춰 중앙 배치했다. 사방 완전 투명 여백은 8px이고, 복사한 StartButton은 원본의 6px이다.
2. 패널류는 외부와 이어지지 않은 투명 구멍을 채우고 본체 알파를 0/255로 정리했다. 크림 면을 #FAEAC2로 정리하고 카드 하단의 알파 구멍과 얼룩을 복원했다. PortraitFrame은 예외로 안쪽 알파 0을 유지했다.
3. 선택 탭·주요 버튼 중앙은 #DF7015, 비활성 버튼은 #C5BDAA, 완료 단계 상자는 #DCCBA6이다. 긴 버튼 중앙의 생성 얼룩·장식을 단색 다각형으로 정리했다. 생성된 나무·금색 테두리는 유지했다.
4. 장비 아이콘은 생성 그림과 알파를 보존하며 종횡비를 유지해 최대 224×224로 Lanczos 축소한 뒤 256×256 중앙에 배치했다. 가로세로 비율이 다른 기기를 억지로 정사각형으로 늘리지 않았다.
5. 배경은 1920×1080으로 Lanczos 리사이즈 후 밝기를 생성본의 76%로 낮췄다. 알파는 전부 255이고 창문 불빛·덩굴·꽃·차양을 유지했다. 이 화면의 야경 강조색은 남색·어두운 올리브·주황 창문 불빛이다.
6. 새로 처리한 PNG의 알파 0 픽셀 RGB는 0으로 정리했다. StartButton은 원본 바이트를 보존했다.

## 최종 규격

| 파일 | 최종 크기 |
|---|---|
| Background.png | 1920×1080 RGBA |
| Panel.png | 1800×760 RGBA |
| TabOn.png | 640×150 RGBA |
| TabOff.png | 640×150 RGBA |
| LabelTabUpgrade.png | 427×78 RGBA |
| LabelTabStaff.png | 314×78 RGBA |
| LabelTitleUpgrade.png | 718×120 RGBA |
| LabelTitleStaff.png | 524×120 RGBA |
| LabelMoney.png | 260×94 RGBA |
| EquipmentCard.png | 260×330 RGBA |
| EquipmentCardSelected.png | 260×330 RGBA |
| IconDishwasher.png | 256×256 RGBA |
| IconIceMaker.png | 256×256 RGBA |
| IconEspresso.png | 256×256 RGBA |
| IconPos.png | 256×256 RGBA |
| IconTrayReturn.png | 256×256 RGBA |
| IconWater.png | 256×256 RGBA |
| StageBox.png | 520×150 RGBA |
| StageBoxDone.png | 520×150 RGBA |
| StageArrow.png | 48×64 RGBA |
| ButtonPrimary.png | 720×150 RGBA |
| ButtonDisabled.png | 720×150 RGBA |
| StaffCard.png | 400×620 RGBA |
| StaffSlotPanel.png | 400×620 RGBA |
| StaffSlotEmpty.png | 360×150 RGBA |
| PortraitFrame.png | 200×200 RGBA |
| StartButton.png | 1040×220 RGBA |

## 철자·그림 검수 결과

- 완성 라벨과 StartButton을 색 배경에 합성해 눈으로 확인했다. "장 / 비 / 공백 / 업 / 그 / 레 / 이 / 드", "알 / 바 / 생 / 공백 / 고 / 용", "보 / 유 / 금", "영 / 업 / 공백 / 시 / 작"을 대조했다. 오탈자·누락·추가 문구 없음. 두 탭과 두 큰 제목의 공백은 각각 하나다.
- 싱크와 식기 랙, 얼음이 보이는 제빙기, 그라인더와 2그룹 에스프레소 머신, 포스 모니터와 카드 단말기, 오크 퇴식 선반, 빨강·파랑 토출구 정수기를 기존 기기와 대조했다. 장비 그림에 문구·숫자 없음.
- PNG 수·크기·RGBA 모드·알파 경계·투명 여백을 검사했다. 패널류 내부는 불투명하고 PortraitFrame 중앙은 완전 투명이다. 배경 알파는 전부 255이다.

## Unity 임포트 안내

1. Unity **6000.6.4f1** 에디터로 돌아가 새 PNG를 임포트하여 .meta를 자동 생성한다.
2. Sprite (2D and UI), Single, Point (no filter), Generate Mip Maps 끔, Alpha Is Transparency 켬, Max Size 2048을 사용한다.
3. Sprite Editor Border는 실제 프레임 안쪽 선을 포함하도록 설정한다. 시작값 제안(좌·하·우·상, px): Panel (96,96,96,96), EquipmentCard 계열 (32,32,32,32), StaffCard/StaffSlotPanel (38,38,38,38), Tab/Button/StageBox 계열 (48,40,48,40), StaffSlotEmpty (20,20,20,20), StartButton (300,60,240,60). 장비·알바생 카드는 상단 안쪽 틀을 포함하므로 원본 크기를 유지하고 틀 아래의 단색 영역에서만 세로 신장을 확인한다. 이 값은 .meta에 적용하지 않았다.
4. 후속 빌더 연결 시 실제 표시 크기에서 라벨 가독성, 선택·비활성 대비, 9-slice 모서리를 확인한다. 이번 작업에는 화면 연결을 포함하지 않았다.

## 2026-12-02 부드러운 일러스트 개편

### 범위와 사용자 확정 방향

- 도구: OpenAI 내장 `image_gen`(파일별 개별 생성), Python/Pillow(요청 크기 정규화·Jua 조판·지정 좌표 목업 합성). CLI/API는 사용하지 않았다.
- 사용자 피드백: **테두리가 두꺼워 답답함, 정보가 너무 많음, 색이 촌스러움(주황·갈색 강함), 배치가 어색함**.
- 사용자 확정: 도트 없는 부드러운 일러스트, 크림 + 세이지 그린, 연한 원목, 얇은 선·둥근 모서리·부드러운 그림자, 저녁 카페 실내 보케. 장비는 왼쪽 목록 + 오른쪽 상세, 알바생은 카드 3장 + 오른쪽 오늘의 알바생.
- 이번 폴더에 한해 위 사용자 지시를 기존 도트·주황·갈색 공통 규칙보다 우선 적용했다. 문서 수정 범위도 사용자 지시에 따라 이 Generation.md로 한정했다. 전역 ART_STYLE·ADR·게임 데이터 변경 없음. 기존 ADR-0008의 에셋 생성/기록 방식과 ADR-0026의 Jua 조판을 따른다.
- 코드·씬·프리팹·.meta는 생성하거나 수정하지 않는다. 실제 빌더 연결은 Claude 담당이다. 이 절의 배치표가 기존 빌더 및 위쪽 2026-11-26 기록보다 우선한다.
- 가격·단계·특기/설명·DAY·인원은 목업 예시이며 게임 데이터나 새 성격/능력 규칙의 확정값이 아니다. 기분 게이지·성격 페널티·서빙 역할을 추가하지 않았다.

### 실제 생성 입력으로 넣은 스타일 참조

다음 **원본 6장 모두**를 읽고 투명도를 유지한 합성 참조 보드 `StyleReferences.png` 한 장으로 묶어 모든 image_gen 호출의 `referenced_image_paths`에 전달했다. 도구의 입력당 파일 제한(최대 5장) 때문에 보드를 사용했으며 단순 경로 언급만 한 것이 아니다. 원본 여섯 장의 그림을 모두 직접 포함했다. 참조 보드는 작업용 scratchpad에만 두고 Unity 에셋으로 추가하지 않았다.

- `Assets/_Project/Art/UI/SteamRoom/TopPanel.png`
- `Assets/_Project/Art/UI/SteamRoom/TopSteamOff.png`
- `Assets/_Project/Art/UI/SteamRoom/TopEmptyButton.png`
- `Assets/_Project/Art/UI/LatteArt/GuidePanel.png`
- `Assets/_Project/Art/UI/LatteArt/GuideHeart.png`
- `Assets/_Project/Art/UI/LatteArt/DoneButton.png`

- 초상화 합성 원본: `Assets/_Project/Art/Sprites/Staff/StaffMinjiPortrait.png`, `StaffDoyunPortrait.png`, `StaffYoungjaPortrait.png`. 원본 도트와 320×320 크기는 변경하지 않았다. 목업에서만 NEAREST로 표시 크기에 맞췄다.
- 조판 원본: `Assets/_Project/Art/Fonts/Jua-Regular.ttf`.

### 팔레트·생성 공통 프롬프트

크림 `#F6F3E9`, 연한 원목 `#D5C8AF`, 세이지 `#78947F`, 진한 세이지 `#486653`, 본문 `#354A3D`, 보조 글자 `#7C8477`, 밝은 글자 `#FFF8E7`. 주황 UI 없음. 별만 은은한 샴페인 골드.

```text
Use case: stylized-concept. Create ONE production UI PNG sprite for CafeTime. The six supplied images are DIRECT STYLE REFERENCES: match their soft illustrated brushwork, gently shaded painted materials and smooth anti-aliased edges, but simplify radically: thin delicate edges, soft small shadows, generous clean empty space. Palette ivory cream #F6F3E9, pale oak #D5C8AF, muted sage #78947F and deep sage #486653. NO orange, NO heavy brown, NO pixel art, NO thick framing, NO ornate gold bevel. Front orthographic view. Completely empty of letters/numbers/text unless specified. Object occupies 98% of the canvas, exterior genuinely transparent, interior opaque. 
```

### 파일별 실제 프롬프트

아래 각 프롬프트는 위 공통 프롬프트 뒤에 붙여 파일별로 개별 호출했다. 배경은 불투명, 나머지 생성물은 `transparent_background=true`이다. 글자 라벨은 아래 별도 Jua 조판표를 따른다.

#### Background.png

```text
Asset Background.png: opaque 1920x1080 landscape evening cafe INTERIOR, pendant lamps on, windows show muted blue evening, pale oak furniture and sage upholstery. Soft painterly illustration like refs, strong optical defocus and dreamy bokeh, low contrast, dark desaturated green-gray overall values especially top title zone. No UI, no people, no text. Fully bleed, NOT framed.
```

#### Panel.png

```text
Wide empty main panel, aspect 1800:760. Ivory cream, one hairline pale oak border, small rounded corners, subtle paper shading at edges only, perfectly plain center. No inner boxes.
```

#### TabOn.png

```text
Empty active tab, aspect 640:150. Muted sage green filled soft pill, very thin deeper sage edge and gentle surface highlight, no wood frame.
```

#### TabOff.png

```text
Empty inactive tab, aspect 640:150. Ivory cream soft pill, hairline pale sage border and subtle shadow.
```

#### ListRow.png

```text
Empty horizontal list row aspect 560:92. Off-white ivory, softly rounded 14px corners, very faint warm gray thin border. No divisions/icons.
```

#### ListRowSelected.png

```text
Selected empty horizontal list row aspect 560:92. Pale sage green cream fill, thin muted sage outline, softly rounded 14px corners. No symbols/divisions.
```

#### DetailCard.png

```text
Empty wide detail card aspect 1150:624. Almost white ivory cream, faint sage-gray hairline boundary, rounded 22px corners, very gentle shading. Blank center.
```

#### StageBox.png

```text
Empty stage card aspect 340:120, neutral cream, hairline gray sage border, gently rounded 16px corners. Blank center.
```

#### StageBoxDone.png

```text
Completed stage card aspect 340:120, very light sage fill, thin sage outline, rounded 16px corners, ONE small muted sage check at upper left at approx x20 y18. Otherwise blank.
```

#### ButtonPrimary.png

```text
Empty primary action button aspect 720:150. Single simple sage green pill silhouette, soft understated painted shading, thin dark sage border. No gold, no ornaments. Must stretch across aspect 340:90, 280:80 and 200:64.
```

#### ButtonDisabled.png

```text
Empty disabled action button aspect 720:150. Single simple gray beige pill silhouette, soft understated painted shading, thin gray beige border. No ornaments.
```

#### StartButton.png

```text
Empty main start action button aspect 1040:220. Single muted deep sage green pill with gentle highlight, very thin edge and soft shadow. Leave center BLANK for exact Jua text to be typeset later.
```

#### StaffCard.png

```text
Empty tall employee card aspect 400:620. Ivory cream, thin pale oak border, rounded 18px corners. Exactly ONE portrait inset occupying x101..299 y58..251 in this 400x620 coordinate space: pale sage cream rounded rectangle with thin sage border. All remaining space blank, no labels, no buttons, no other lines.
```

#### StaffSlotPanel.png

```text
Empty tall hired staff panel aspect 400:620. Very light sage ivory fill, hairline sage gray border, rounded corners. Completely empty interior for title at top and two hired slots. No portrait boxes, no icons.
```

#### StaffSlotEmpty.png

```text
Empty vacant staff slot aspect 360:150. Very pale desaturated sage cream fill, thin delicate dashed sage border, rounded 18px corners. No text, no icons.
```

#### PortraitFrame.png

```text
One portrait FRAME on 200x200 canvas. Rounded square outer shape, very thin pale oak and muted sage frame. Center 171x171 COMPLETELY TRANSPARENT aperture (corresponding to 94x94 aperture at 110x110 display). No opaque center. No background.
```

#### StarFull.png

```text
One simple softly painted five point star, 96x96 square. Pale champagne gold, thin muted gold edge, soft highlight, no sparkles, no face. Transparent outside.
```

#### StarEmpty.png

```text
One simple softly painted five point star, 96x96 square. Very pale warm gray, thin light gray edge, soft highlight, no sparkles, no face. Transparent outside.
```

#### IconDishwasher.png

```text
One cafe stainless steel dishwasher sink workstation with faucet on left, open sink basin and a few white cups on right draining rack, cream cabinetry. 256x256 square, 3/4 front view. Thin neutral gray contours, soft illustrated metal shading, transparent outside.
```

#### IconIceMaker.png

```text
One upright commercial stainless steel cafe ice maker with transparent upper bin holding pale blue ice cubes and lower vent. 256x256 square, 3/4 front view. Thin neutral gray contours and soft illustrated shading, transparent outside.
```

#### IconEspresso.png

```text
One cafe commercial two group espresso machine, charcoal top and brushed steel lower body, small grinder at left. 256x256 square, 3/4 front view. Thin gray contours and softly illustrated shading, transparent outside.
```

#### IconPos.png

```text
One modern black touchscreen cafe POS terminal with small card reader at right. Blank dark green screen, no text. 256x256 square, 3/4 front view. Thin gray contours and softly illustrated shading, transparent outside.
```

#### IconTrayReturn.png

```text
One cafe tray return station: tall slender PALE OAK vertical cabinet with FIVE open horizontal tray shelves, dark toe base. Recognizable bussing station, NOT a trash bin, NOT a closed cabinet. 256x256 square, 3/4 front view. Neutral pale wood, thin contours, soft illustration, transparent outside.
```

#### IconWater.png

```text
One tall charcoal and stainless steel cafe water dispenser purifier, two little dispensing spouts, recessed cup tray and a plain lower cabinet. 256x256 square, 3/4 front view. Thin gray contours and soft illustrated shading, transparent outside.
```

### Jua 고정 문구 조판

생성 도구로 글자를 흉내 내지 않고 실제 Jua 글리프를 3배 해상도로 렌더링한 뒤 Lanczos로 축소·중앙 배치했다. 라벨의 원본 캔버스 크기를 유지했다. 탭 문구는 두 상태에서 읽히도록 진한 세이지 글자 + 밝은 크림 외곽선(기준 2px)으로 조판했다. 제목·보유금은 밝은 크림이다. `StartButton`은 빈 세이지 버튼 원화에 Jua 문구를 합성했다. 금액·DAY·장비명·직원명·인원·단계 본문·고용/취소 버튼 문구는 에셋에 넣지 않고 목업에만 표시했다.

| 파일 | 정확한 문구 | 원본 크기 | 색 |
|---|---|---|---|
| LabelTitleUpgrade.png | 장비 업그레이드 | 718×120 | 밝은 크림 |
| LabelTitleStaff.png | 알바생 고용 | 524×120 | 밝은 크림 |
| LabelTabUpgrade.png | 장비 업그레이드 | 427×78 | 진한 세이지 + 크림 외곽선 |
| LabelTabStaff.png | 알바생 고용 | 314×78 | 진한 세이지 + 크림 외곽선 |
| LabelMoney.png | 보유금 | 260×94 | 밝은 크림 |
| StartButton.png | 영업 시작 | 1040×220 | 밝은 크림 |

### 최종 배치표

캔버스 **1920×1080**, 왼쪽 위 원점. 지정된 좌표는 변경하지 않았다. 패널 안 좌표에는 화면 좌표 (60,270), 카드 안 좌표에는 각 카드 원점을 더한다. 기존 PNG 크기 유지 조건이 표시 비율보다 우선이므로 빌더에서 아래 표시 크기로 사용한다. StaffSlotPanel은 원본 400×620을 유지하고 표시만 430×620이다.

| 화면 공통 요소 | x | y | 표시 너비×높이 |
|---|---:|---:|---|
| 배경 | 0 | 0 | 1920×1080 |
| 제목 | 60 | 44 | 장비 431×72 / 알바 314×72 |
| 보유금 라벨 | 1230 | 52 | 156×56 |
| 보유금 숫자 TMP | 1440 | 40 | 420×76, 우측 정렬 |
| DAY TMP | 1440 | 118 | 420×44, 우측 정렬 |
| 장비 탭 | 60 | 180 | 320×76 |
| 알바 탭 | 400 | 180 | 320×76 |
| 오늘 정산 TMP | 760 | 196 | 1100×44, 우측 정렬 |
| 큰 패널 | 60 | 270 | 1800×680 |
| 영업 시작 | 1340 | 962 | 520×110 |

| 장비 탭 요소 (큰 패널 안) | x | y | 표시 너비×높이 |
|---|---:|---:|---|
| 목록 줄 i=0…5 | 30 | 28+i×104 | 560×92 |
| 줄 안 아이콘 | 16 | 10 | 72×72 |
| 줄 안 이름 TMP | 104 | 10 | 300×40 |
| 줄 안 별 3개 | 104+n×30 | 43 (중심 56) | 26×26 |
| 줄 안 가격 TMP | 380 | 26 | 160×40, 우측 정렬 |
| 상세 카드 | 620 | 28 | 1150×624 |
| 상세 아이콘 | 660 | 60 | 220×220 |
| 상세 이름 TMP | 910 | 70 | 800×60 |
| 설명 TMP | 910 | 140 | 820×110 |
| 단계 i=0…2 | 660+i×360 | 330 | 340×120 |
| 단계 안 제목 TMP | 42 | 18 | 270×36 |
| 단계 안 설명 TMP | 24 | 65 | 292×34 |
| 업그레이드 버튼 | 1400 | 520 | 340×90 |

| 알바 탭 요소 | x | y | 표시 너비×높이 / 기준 |
|---|---:|---:|---|
| 알바 카드 i=0…2 | 40+i×430 | 30 | 400×620, 큰 패널 안 |
| 초상화 칸 | 101 | 58 | 198×193, 카드 안 (x101…299,y58…251) |
| 초상화 이미지 | 106 | 62 | 188×186, 카드 안 |
| 이름 TMP | 12 | 266 | 376×50, 카드 안, 중앙 정렬 |
| 맡는 일 캡션 TMP | 0 | 320 | 400×30, 카드 안 |
| 맡는 일 TMP | 16 | 352 | 368×40, 카드 안 |
| 특기/설명 TMP | 16 | 398 | 368×36, 카드 안 |
| 일당 TMP | 0 | 440 | 400×46, 카드 안 |
| 고용 버튼 | 60 | 498 | 280×80, 카드 안 |
| 오늘의 알바생 패널 | 1330 | 30 | 430×620, 큰 패널 안 |
| 오늘의 알바생 n / 2 TMP | 0 | 24 | 430×44, 알바생 패널 안 |
| 자리 i=0…1 | 20 | 96+i×262 | 390×240, 알바생 패널 안 |
| 자리 초상화 틀 | 0 | 0 | 110×110, 자리 안 |
| 자리 초상화 | 8 | 8 | 94×94, 자리 안 |
| 자리 이름 TMP | 124 | 4 | 266×40, 자리 안 |
| 자리 일 TMP | 124 | 46 | 266×32, 자리 안 |
| 자리 일당 TMP | 124 | 80 | 266×32, 자리 안 |
| 고용 취소 | 95 | 136 | 200×64, 자리 안 |
| 빈 자리 | 15 | 40 | 360×150, 자리 안 |

### 파일 규격과 인계

- 기존 24개 PNG는 같은 이름으로 교체하고 원본 크기를 유지한다. 기존 `EquipmentCard.png`, `EquipmentCardSelected.png`, `StageArrow.png`는 수정·삭제하지 않았다.
- 새 PNG 5개: `ListRow.png` 1120×184, `ListRowSelected.png` 1120×184, `DetailCard.png` 2300×1248, `StarFull.png` 96×96, `StarEmpty.png` 96×96.
- 기존 원본: Background 1920×1080, Panel 1800×760, TabOn/TabOff 640×150, StageBox/StageBoxDone 520×150, ButtonPrimary/ButtonDisabled 720×150, StaffCard 400×620, StaffSlotPanel 400×620, StaffSlotEmpty 360×150, PortraitFrame 200×200, 장비 아이콘 6종 256×256. 라벨과 StartButton 크기는 위 조판표 참조.
- StaffCard는 생성 원화의 빈 크림 카드 부분과 초상화 틀 부분을 분리 합성해 초상화 칸을 정확히 (101,58)–(299,251)에 맞췄다. 합성 이음은 원화끼리 32행 교차 혼합했다.
- PortraitFrame은 생성 알파를 유지하되 중앙 (14,14)–(186,186)을 완전히 투명하게 정규화했다(110×110 표시에서 약 94×94).
- 원화의 투명 외곽 경계를 정규화한 뒤 Lanczos로 규격화했다. 아이콘/별은 종횡비를 유지하고 캔버스의 약 90% 안에 중앙 배치했다. 도트 초상화만 NEAREST. 생성 알파를 유지하며 배경은 불투명 RGBA다.
- Jua에 없는 가운데점은 목업에서 쉼표로 조판해 네모 글리프를 피했다.
- 목업: `docs/mockups/UpgradeWindowMockup.png`, `docs/mockups/StaffWindowMockup.png`, 각각 1920×1080. UI PNG와 실제 초상화, Jua 예시 TMP를 위 좌표로 합성했다.
- Unity 인계: 새 PNG를 에디터에서 임포트해 .meta 자동 생성. 부드러운 UI는 **Bilinear**, Mip Maps 끔, Alpha Is Transparency 켬. DetailCard는 원본 가로가 2300이므로 Max Size 4096 권장. 초상화는 기존 Point 유지. 9-slice Border는 임포트 후 실제 모서리에 맞춰 설정한다.
- Claude 빌더에서 세이지/크림 스프라이트에 흰색 tint를 사용하고 기존 Orange tint를 제거해야 원화색이 유지된다. 장비 별 경로는 Upgrade/StarFull.png 및 StarEmpty.png를 연결한다. 기존 빌더는 이전 카드 6열 배치이므로 실행 전 이 표대로 수정해야 한다. 이번 작업에서 빌더/씬은 수정하지 않았다.

### 최종 검수

- PNG 29개의 원본 크기·RGBA, 목업 2장의 1920×1080, PortraitFrame 중앙 투명 영역 검사 통과. 두 목업과 에셋 검수 보드를 육안 확인했다.
- 코드·씬·프리팹·.meta 내용 지문 비교에서 수정 없음. PNG 저장 뒤 Unity가 자동 생성한 새 .meta는 직접 작성하거나 수정하지 않았다.
- `EquipmentCard.png`, `EquipmentCardSelected.png`, `StageArrow.png` 변경 없음.
- `bash .github/scripts/check-repo.sh`: **검사 통과 (파일 2732개)**. 새 에셋의 임포트 설정·실제 UI 표시·9-slice는 Unity에서 후속 확인한다.
- ADR 추가·변경 없음.


### 삭제 (2026-12-02)

- `EquipmentCard.png`, `EquipmentCardSelected.png`, `StageArrow.png`: 장비 탭이 왼쪽 목록(`ListRow`) + 오른쪽 상세(`DetailCard`)로 바뀌고 단계 사이 화살표를 없애 더 쓰지 않아 지웠다.
- 알바 카드의 "맡는 일" 캡션은 정보를 줄이려고 빌더에서 뺐다 (위 배치표의 캡션 줄은 쓰지 않음).

## 2026-12-07 주요 버튼 앰버 통일

- 대상: `ButtonPrimary.png`, `StartButton.png`. 스타일 참조: 각 원본과 `docs/ART_STYLE.md` 2·3장.
- 방법: 생성형 재작화 없이 Python + Pillow/numpy로 초록·올리브 계열 픽셀만 명도 순서대로 `#8A3F08 → #B5560E → #DF7015 → #EE9A3C → #F1C97D` 램프에 연속 보간했다. 크림·흰 글자와 비초록 부분은 보존했다. 글자 대비 육안 확인 후 외곽선은 추가하지 않았다.
- 검사: 캔버스 크기·실루엣·글자 위치 유지, 원본 대비 알파 채널 바이트 완전 일치, 비초록 픽셀 및 완전 투명 픽셀 RGBA 동일 검사 통과.
