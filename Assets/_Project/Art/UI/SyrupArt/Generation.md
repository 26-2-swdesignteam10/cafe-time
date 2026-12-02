# 시럽 아트 모달 — 2026-12-01

- 도구: OpenAI 내장 `image_gen.imagegen`(원화 생성·초코 병 및 얼음 편집), Python 3 / Pillow(기하 정렬, Lanczos 리샘플링, 알파 정리, Jua 조판, 검수 합성). CLI/API 대체 사용 없음.
- 스타일 참조: `../DrinkTools/Panel.png`, `PumpBottleSyrupCaramel.png`, `PumpBottleSyrupChocolate.png`, `SpoonFull.png`, `../DrinkRoom/BigCupCeramic.png`, `BigCupPlastic.png`, `CompleteButton.png`, `EmptyButton.png`. 실제 참조 모음은 임시 폴더의 `References.jpg`.
- 공통 프롬프트: “Use case: stylized-concept. Production Unity isolated sprite for cozy Korean cafe. Reference image for STYLE only: premium soft painted 2D cafe illustration, smooth non-pixel contours, soft upper left light, warm cream, caramel, neutral stainless steel. Not photo, not pixel art. True transparent background.”
- 요청된 영업 중 기기 창 예외를 적용한다. 도트가 아닌 부드러운 일러스트, Bilinear 대상. 참조 버튼의 세이지색 대신 사용자 지정 허니 앰버·크림을 사용했다.
- 원본은 표시 크기의 2배, 모두 RGBA. 패널 내부는 알파 255. 투명 픽셀 RGB는 0, 알파 12 미만 헤이즈 제거. 기존 참조 PNG는 수정하지 않았다.
- 고정 문구: 저장소 `Art/Fonts/Jua-Regular.ttf`, 다크 커피 `#380F00`, 크림 `#FAEAC2` 외곽선. S 라벨은 글자·외곽선 영역 높이 56px(채움 52px + 외곽선 각 2px), 사방 투명 여백 8px로 총 높이 72px. 100px Jua로 래스터화 후 높이를 맞췄다. 안내·제목·정확도·버튼 문구를 육안 확인했다. 숫자는 넣지 않았다.

## 파일별 프롬프트와 후처리

공통 프롬프트에 아래 개별 지시를 더했다. 단순 반복 점과 정확한 글자는 Pillow로 조판하고, 삽화는 내장 이미지 생성 원화를 사용했다.

| 파일 | 원본 PNG 크기 | 개별 프롬프트 / 후처리 |
|---|---|---|
| Panel.png | 2200×1400 | “Empty cafe workbench background, warm walnut frame, gold inset, opaque cream wall and light oak counter; no tools, text or decorations; upper right empty.” 기존 DrinkTools/Panel.png를 새 경로로 복제하여 원본 픽셀을 유지했다. 별도 재생성 없음. |
| CupTopCeramic.png | 880×880 | “One isolated TOP DOWN ceramic cup and round saucer. Perfect orthographic overhead, centered circular bright #FFE8C4 steamed milk microfoam, no latte art or syrup; thin ceramic rim, compact handle at 3 o'clock.” 생성 액면을 중심 (440,440), 반지름 340에 맞추어 8px mesh로 방사형 재배치. 도자기·받침·손잡이를 보존하고 원 내부를 균일한 #FFE8C4로 마스킹했다. |
| CupTopPlastic.png | 880×880 | “One top-down transparent plastic ICE cup with bright milk, centered perfect circle, thin clear double rim, subtle submerged ice, no straw/lid/syrup.” 2차 편집: “Preserve exact cup and canvas. Add THREE recognizable rounded square translucent ICE CUBES beneath creamy milk at upper left, upper right and lower center; subtle gray blue edges, tiny white glints.” 타원형 원화를 원형 액면 좌표에 정렬, 내부를 #FFF0D8 15%와 혼합하여 대비 완화. |
| SqueezeCaramel.png | 280×560 | “One inverted soft plastic squeeze sauce bottle, caramel amber contents, rounded body, cream screw cap below, pointed conical nozzle facing STRAIGHT DOWN, tip bottom center, small cream oval label with caramel cube illustration, NO letters, no pump/hand/drips.” 원화 (114,73)-(772,1719)를 224×556으로 정렬해 (28,4)에 배치. 마지막 노즐 서브픽셀을 하단 중앙에 정렬했다. |
| SqueezeChocolate.png | 280×560 | 카라멜 원화 편집: “Preserve exact silhouette, geometry, canvas, cap and nozzle. Change ONLY contents to #4C2C25 dark chocolate; replace caramel illustration with two chocolate squares and cocoa bean. No text.” 카라멜과 동일 크롭·변환, 카라멜 알파를 복원하고 원본 y365 아래 캡·노즐 RGB를 공유한다. |
| GuideDot.png | 28×28 | “One semitransparent dark coffee circle with thin cream border, transparent outside.” Pillow 4배 슈퍼샘플링. 내부 #380F00 알파125, 테두리 #FAEAC2 알파220, 원본 기준 테두리 약 2px. |
| DoneButton.png | 440×160 | “One horizontal rounded main action button, warm walnut/gold double bevel rim, honey amber #DF7015 center, blank, no icon, transparent.” 알파 경계 크롭 후 8px 여백, 424×144로 정렬. Jua ‘완성’을 중앙에 합성했다. |
| ResetButton.png | 440×160 | “One horizontal rounded secondary action button, warm walnut/gold double bevel rim, bright cream #FCF0CA center, blank, no icon, transparent.” 같은 버튼 캔버스·여백 적용. Jua ‘다시 그리기’를 중앙에 합성했다. |
| HintCaramel.png | 920×72 | Jua 정확한 문구 “점선 격자를 따라 카라멜 소스를 뿌려요”. 공통 S 라벨 조판. |
| HintChocolate.png | 697×72 | Jua 정확한 문구 “점선을 따라 초코 소스를 뿌려요”. 공통 S 라벨 조판. |
| LabelAccuracy.png | 164×72 | Jua “정확도”. 숫자 없음. |
| LabelCaramelArt.png | 330×72 | Jua “카라멜 드리즐”. 제목용 독립 투명 라벨. |
| LabelChocolateArt.png | 270×72 | Jua “초코 드리즐”. 제목용 독립 투명 라벨. |

## 최종 배치

창 1100×700, 왼쪽 위 원점, PNG 전체 캔버스 좌표. 부모 창을 1.3배 표시할 때 아래 값도 함께 변환한다. 아래 표는 아트 배치 기록이며 코드·씬에 적용하지 않았다.

| 요소 | x | y | 표시 w×h | 비고 |
|---|---:|---:|---|---|
| Panel | 0 | 0 | 1100×700 | 내부 불투명 |
| CupTopCeramic / CupTopPlastic | 330 | 150 | 440×440 | 둘 중 하나 |
| 액체 원 | 550 | 370 | 반지름 170 | 창 기준 중심. PNG 표시 로컬 중심 (220,220). 원본 중심 (440,440), 반지름340 |
| SqueezeCaramel / SqueezeChocolate | 마우스 x−70 | 마우스 y−280 | 140×280 | 하단 노즐 끝 표시 (70,280), 원본 경계 (140,560). 마지막 채색 행 y559. 미리보기 대기 위치 (820,230) |
| GuideDot | 코드 | 코드 | 14×14 | 가운데를 점선 경로에 놓는다 |
| DoneButton | 840 | 600 | 220×80 | 완성 |
| ResetButton | 600 | 600 | 220×80 | 다시 그리기 |
| HintCaramel | 60 | 60 | 460×36 | 왼쪽 정렬 |
| HintChocolate | 60 | 60 | 348.5×36 | 왼쪽 정렬 |
| LabelAccuracy | 60 | 600 | 82×36 | 오른쪽 빈 공간은 동적 숫자용 |
| LabelCaramelArt | 60 | 112 | 165×36 | 제목을 쓸 경우의 미리보기 위치 |
| LabelChocolateArt | 60 | 112 | 135×36 | 위 제목과 택일 |
| Close 예약 | 1000 | 36 | 64×64 | 새 닫기 PNG 없음 |

레이어: Panel → Cup → 코드 점선·시럽 선 → 병 → 고정 라벨·버튼 → 기존 닫기 버튼. 납품 컵 PNG에는 점선·시럽 선이 없다. 미리보기의 격자·지그재그·일부 시럽 선·닫기 표시는 검수용 합성이다. 실제 GuideDot PNG를 14×14로 사용했다.

## 생성 원화 대응

내장 도구 원본 폴더: `C:/Users/k9425/.codex/generated_images/01a22fbe-5c35-7922-b565-87ebc1fe26a5/`.

| 최종 파일 | 선택 원화 |
|---|---|
| CupTopCeramic | exec-adef4742-a54c-4973-908a-37a892c007d7.png |
| CupTopPlastic | exec-74cc6ae3-50b4-4077-b79c-e772d04373f5.png（초안 exec-b299457c-1d06-476b-a6c4-b09949d97cb4.png 편집） |
| SqueezeCaramel | exec-c3ac62e8-d194-423c-9d78-e2901739e931.png |
| SqueezeChocolate | exec-348a98d3-3d8e-46dd-993a-a4bf497c5457.png |
| DoneButton | exec-e1382527-fcab-4e4e-ae70-2d3d67cf3f66.png |
| ResetButton | exec-52c574db-6bd1-4b8c-b2c6-c27195f40b99.png |

## 미리보기·검수·임포트

- 저장소 밖 임시 폴더: `C:/Users/k9425/AppData/Local/Temp/CafeTimeSyrupArt20261201/`.
- `PreviewCaramel.png`: 1100×700, HOT 잔·격자 점선·일부 카라멜 선.
- `PreviewChocolate.png`: 1100×700, ICE 컵·지그재그·일부 초코 선.
- `LabelsCheck.png`: 모든 안내·제목·정확도·젓기 라벨의 1배 조판 철자 검수.
- `build_assets.py`: 원화→최종 PNG 후처리와 검수 합성. `Validation.json`: 크기·RGBA·SHA-256. 최종 버튼 문구, 컵·병·라벨·버튼·닫기 예약 영역의 간격을 육안 확인했다.
- 두 병의 전체 알파가 같고, 캡·노즐 RGB가 같다. 액체 중심·반지름의 공통 원을 사용하며 HOT 원 내부는 균일하다. 점선과 액체 선은 Assets에 저장하지 않았다.
- 요청 범위대로 코드·씬·프리팹·.meta·docs 및 SteamRoom은 수정하지 않았다. 새 ADR 없음.
- Unity **6000.6.4f1**로 돌아가 새 PNG를 임포트해 `.meta`를 자동 생성한다. Sprite / Single / **Bilinear** / Mip Maps 끔 / Alpha Is Transparency 켬 / Mesh Full Rect. Panel은 Max Size **4096**, 나머지는 **2048**. 원본 크기를 유지해 코드 연결 담당자가 위 표로 연결하고 1.3배 표시에서 확인한다.

- ?? ??: `bash .github/scripts/check-repo.sh` ?? ?? 0, ?? ?? 2,700? ?? ??. ?? PNG 16? ?? ??(RGBA, ?? ??255??? ?? ??, ? ? ?? ???????, HOT ? ?? #FFE8C4, ?? RGB0, ????4? 1100?700)? ????. ? ??? `.meta`? Unity ????? ????.
