# 별도 라떼아트 창 — 2026-12-02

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
| `Panel.png` | 1100×700 | image_gen 14f68a94-c321-4b2b-92b7-17c70732b922; Empty 11:7 walnut frame, gold inset, opaque cream interior, blank header and dark walnut footer. No objects, text or close button. / 1100×700 디자인 원본. 내부 불투명; 모서리 밖만 투명. |
| `MilkStream0.png` | 48×256 | image_gen 4f6e6d65-bbab-4528-8413-d04b6b7efd58; Straight continuous long vertical milk ribbon, parallel edges, subtle repeating cream ripples, no detached drops or objects. / 스팀우유 공통 원화, 중심 x24/원본48, y0~256, 세로 신축 가능. |
| `MilkStream1.png` | 48×256 | image_gen 4f6e6d65-bbab-4528-8413-d04b6b7efd58; Straight continuous long vertical milk ribbon, parallel edges, subtle repeating cream ripples, no detached drops or objects. / 스팀우유 공통 원화, 중심 x24/원본48, y0~256, 세로 신축 가능. |
| `MilkStream2.png` | 48×256 | image_gen 4f6e6d65-bbab-4528-8413-d04b6b7efd58; Straight continuous long vertical milk ribbon, parallel edges, subtle repeating cream ripples, no detached drops or objects. / 스팀우유 공통 원화, 중심 x24/원본48, y0~256, 세로 신축 가능. |
| `MilkStream3.png` | 48×256 | image_gen 4f6e6d65-bbab-4528-8413-d04b6b7efd58; Straight continuous long vertical milk ribbon, parallel edges, subtle repeating cream ripples, no detached drops or objects. / 스팀우유 공통 원화, 중심 x24/원본48, y0~256, 세로 신축 가능. |
| `SideWorkPanel.png` | 660×880 | 왼쪽 높이 조작 공간의 크림·금테 배경. |
| `StepPanel.png` | 450×880 | 4단계와 우유량 슬롯을 담는 별도 크림 패널. |
| `CupSide.png` | 560×390 | image_gen cacecb86-0601-42a3-856e-653250d5c066; Ivory HOT cup and saucer side view, right handle, empty oval mouth, gold rim, stepped three-tone porcelain shading. / 알파 크롭·공통 캔버스 정렬·Nearest 리샘플링. |
| `PitcherPour.png` | 360×360 | image_gen 1d5ca488-a807-4fcf-9014-6dbe90273ab8; Steel pitcher tilted clockwise 55 degrees, white milk inside, handle upper left, spout lower right; no detached stream. / 알파 크롭·공통 캔버스 정렬·Nearest 리샘플링. |
| `HeightBandHigh.png` | 560×94 | 반투명 높이 구간·점선 경계, 라벨과 분리. |
| `HeightBandLow.png` | 560×76 | 반투명 높이 구간·점선 경계, 라벨과 분리. |
| `CremaBase.png` | 880×880 | image_gen 7415a833-3bde-4b28-b2aa-3cafbff5dc0e; Perfect circular top-down caramel crema only, coffee-brown edge, subtle angular mottling and tiny perimeter bubbles; no cup or white pattern. / 원형 크레마를 공통880×880의 중심(440,440), 반지름350에 정렬. |
| `CremaLight.png` | 880×880 | image_gen 7415a833-3bde-4b28-b2aa-3cafbff5dc0e; Perfect circular top-down caramel crema only, coffee-brown edge, subtle angular mottling and tiny perimeter bubbles; no cup or white pattern. / 같은 크레마를 우유색28% 혼합, 공통 원 마스크 유지. 선택 레이어. |
| `CupTopRim.png` | 880×880 | image_gen b2f070c3-31d7-4bd6-a0ab-e42d4552de99; Top-down ivory ceramic rim with gold hairline and right handle, transparent inner hole, perfect orthographic view; no saucer or liquid. / 8px mesh 방사형 보정, 내부 완전 투명 원 r349, 중심440. 손잡이는 오른쪽. |
| `ArtHeart.png` | 880×880 | image_gen c5c6711a-9bac-4a5c-ad5b-e7459d642359; Separate white microfoam heart, two rounded upper lobes, deep cleft, pointed bottom, fine stepped contours, no cup or coffee. / 원화 알파 크롭 후 공통880 캔버스 중심440에 정렬; 원 마스크 내부. |
| `RosettaLeaves.png` | 880×880 | image_gen cf6f5685-db46-4235-81b9-062339595e41; White milk rosetta overlay, twelve pairs curved lobes broad at bottom tapering to top, transparent gaps; no cutting stem, cup or coffee. / 원화 알파 크롭 후 공통880 캔버스 중심440에 정렬; 원 마스크 내부. |
| `ArtFailure.png` | 880×880 | image_gen 9c9bd614-99b5-440f-9edc-83f1048f003d; Failed latte art: asymmetrical ivory milk puddle and three small detached blobs, top-down, no cup or coffee. / 원화 알파 크롭 후 공통880 캔버스 중심440에 정렬; 원 마스크 내부. |
| `WhiteDot.png` | 880×880 | 공통880 캔버스 중심440의 부드러운 3단 흰 원, 반지름116. 코드가 중앙 기준 크기 조절. |
| `RosettaStem.png` | 880×880 | 가르기용 분리 선, 중심 x440, y160~728; 공통880 캔버스. |
| `SurfaceSplash0.png` | 880×880 | image_gen bef854c3-54f8-4fbb-b3fb-fb7f3199da18; Top-down small milk impact ring with six tiny droplets, transparent center, no cup or coffee. / 공통880 중심에서 원화 링 확대·감쇠 4프레임; 코드가 낙하지점으로 이동. |
| `SurfaceSplash1.png` | 880×880 | image_gen bef854c3-54f8-4fbb-b3fb-fb7f3199da18; Top-down small milk impact ring with six tiny droplets, transparent center, no cup or coffee. / 공통880 중심에서 원화 링 확대·감쇠 4프레임; 코드가 낙하지점으로 이동. |
| `SurfaceSplash2.png` | 880×880 | image_gen bef854c3-54f8-4fbb-b3fb-fb7f3199da18; Top-down small milk impact ring with six tiny droplets, transparent center, no cup or coffee. / 공통880 중심에서 원화 링 확대·감쇠 4프레임; 코드가 낙하지점으로 이동. |
| `SurfaceSplash3.png` | 880×880 | image_gen bef854c3-54f8-4fbb-b3fb-fb7f3199da18; Top-down small milk impact ring with six tiny droplets, transparent center, no cup or coffee. / 공통880 중심에서 원화 링 확대·감쇠 4프레임; 코드가 낙하지점으로 이동. |
| `CupFillFrame.png` | 56×320 | 잔 채움 세로 틀. 고정55·90 눈금; 투명 내부(14,20,28,280). |
| `CupFill.png` | 28×280 | 아래→위 채움용 전체 불투명 막대. |
| `CupFillTick.png` | 72×8 | 55%·90% 기준용 독립 고정 눈금, 재사용 가능. |
| `StepActive.png` | 410×152 | 현재 단계 강조용 세이지/황동 인셋. |
| `StepCheck.png` | 48×48 | 완료 체크, 세이지 원/크림 체크/황동 테두리. |
| `Title.png` | 256×79 | Jua-Regular.ttf 조판: 라떼아트; 다크 커피/크림 외곽선, 사방 8px 이상 여백. |
| `Subtitle.png` | 614×55 | Jua-Regular.ttf 조판: 높이와 움직임으로 우유의 무늬를 그려요; 다크 커피/크림 외곽선, 사방 8px 이상 여백. |
| `LabelSide.png` | 159×55 | Jua-Regular.ttf 조판: 붓는 높이; 다크 커피/크림 외곽선, 사방 8px 이상 여백. |
| `LabelTop.png` | 242×55 | Jua-Regular.ttf 조판: 잔 위에서 보기; 다크 커피/크림 외곽선, 사방 8px 이상 여백. |
| `LabelHigh.png` | 84×55 | Jua-Regular.ttf 조판: 높게; 다크 커피/크림 외곽선, 사방 8px 이상 여백. |
| `LabelLow.png` | 86×55 | Jua-Regular.ttf 조판: 낮게; 다크 커피/크림 외곽선, 사방 8px 이상 여백. |
| `LabelFill.png` | 105×45 | Jua-Regular.ttf 조판: 잔 채움; 다크 커피/크림 외곽선, 사방 8px 이상 여백. |
| `LabelFillStart.png` | 66×40 | Jua-Regular.ttf 조판: 55%; 다크 커피/크림 외곽선, 사방 8px 이상 여백. |
| `LabelFillCut.png` | 67×40 | Jua-Regular.ttf 조판: 90%; 다크 커피/크림 외곽선, 사방 8px 이상 여백. |
| `LabelSteps.png` | 226×54 | Jua-Regular.ttf 조판: 이렇게 그려요; 다크 커피/크림 외곽선, 사방 8px 이상 여백. |
| `StepOne.png` | 180×51 | Jua-Regular.ttf 조판: 바탕 채우기; 다크 커피/크림 외곽선, 사방 8px 이상 여백. |
| `StepOneActive.png` | 180×51 | Jua-Regular.ttf 조판: 바탕 채우기; 다크 커피/크림 외곽선, 사방 8px 이상 여백. |
| `StepTwo.png` | 276×52 | Jua-Regular.ttf 조판: 표면 가까이 낮추기; 다크 커피/크림 외곽선, 사방 8px 이상 여백. |
| `StepTwoActive.png` | 276×52 | Jua-Regular.ttf 조판: 표면 가까이 낮추기; 다크 커피/크림 외곽선, 사방 8px 이상 여백. |
| `StepThree.png` | 235×52 | Jua-Regular.ttf 조판: 흔들기 / 가만히; 다크 커피/크림 외곽선, 사방 8px 이상 여백. |
| `StepThreeActive.png` | 235×52 | Jua-Regular.ttf 조판: 흔들기 / 가만히; 다크 커피/크림 외곽선, 사방 8px 이상 여백. |
| `StepFour.png` | 234×50 | Jua-Regular.ttf 조판: 끌어올려 가르기; 다크 커피/크림 외곽선, 사방 8px 이상 여백. |
| `StepFourActive.png` | 234×50 | Jua-Regular.ttf 조판: 끌어올려 가르기; 다크 커피/크림 외곽선, 사방 8px 이상 여백. |
| `StepOneHint.png` | 263×44 | Jua-Regular.ttf 조판: 높게 부어 크레마 만들기; 다크 커피/크림 외곽선, 사방 8px 이상 여백. |
| `StepOneHintActive.png` | 263×44 | Jua-Regular.ttf 조판: 높게 부어 크레마 만들기; 다크 커피/크림 외곽선, 사방 8px 이상 여백. |
| `StepTwoHint.png` | 240×45 | Jua-Regular.ttf 조판: 흰 점을 천천히 키우기; 다크 커피/크림 외곽선, 사방 8px 이상 여백. |
| `StepTwoHintActive.png` | 240×45 | Jua-Regular.ttf 조판: 흰 점을 천천히 키우기; 다크 커피/크림 외곽선, 사방 8px 이상 여백. |
| `StepThreeHint.png` | 243×45 | Jua-Regular.ttf 조판: 좌우로 흔들어 잎 쌓기; 다크 커피/크림 외곽선, 사방 8px 이상 여백. |
| `StepThreeHintActive.png` | 243×45 | Jua-Regular.ttf 조판: 좌우로 흔들어 잎 쌓기; 다크 커피/크림 외곽선, 사방 8px 이상 여백. |
| `StepFourHint.png` | 256×44 | Jua-Regular.ttf 조판: 가운데를 가로질러 끊기; 다크 커피/크림 외곽선, 사방 8px 이상 여백. |
| `StepFourHintActive.png` | 256×44 | Jua-Regular.ttf 조판: 가운데를 가로질러 끊기; 다크 커피/크림 외곽선, 사방 8px 이상 여백. |
| `LabelPitcherMilk.png` | 176×51 | Jua-Regular.ttf 조판: 피처 우유량; 다크 커피/크림 외곽선, 사방 8px 이상 여백. |
| `HintDrag.png` | 389×55 | Jua-Regular.ttf 조판: 피처를 끌면 우유가 흘러요; 다크 커피/크림 외곽선, 사방 8px 이상 여백. |
| `HintPatterns.png` | 519×48 | Jua-Regular.ttf 조판: 가만히 부으면 하트 / 좌우로 흔들면 로제타; 다크 커피/크림 외곽선, 사방 8px 이상 여백. |
| `ResultHeart.png` | 127×68 | Jua-Regular.ttf 조판: 하트!; 다크 커피/크림 외곽선, 사방 8px 이상 여백. |
| `ResultRosetta.png` | 176×66 | Jua-Regular.ttf 조판: 로제타!; 다크 커피/크림 외곽선, 사방 8px 이상 여백. |
| `ResultFailure.png` | 146×68 | Jua-Regular.ttf 조판: 얼룩...; 다크 커피/크림 외곽선, 사방 8px 이상 여백. |
| `DoneButton.png` | 400×108 | image_gen 97e90969-2d39-49d1-9f0e-f1122904c9c3; One blank horizontal amber enamel action button, clipped pixel corners, thin walnut edge and double honey-gold bevel. / 공통 버튼 원화 크기 정규화; Jua 완성 조판. |

### 최종 배치표

레이어 숫자가 클수록 앞에 그린다. 상태 교체 그림은 동시에 그리지 않는다. 프레임·라벨·효과는 raycast를 받지 않으며 표의 버튼과 피처만 입력을 받는다. `~3`은 0·1·2·3 PNG 4장을 뜻한다.

| 요소 | 파일 / 표시 대상 | 창 안 x,y,w,h | 레이어 순서 | 버튼/끌기 여부 | 비고 |
|---|---|---|---:|---|---|
| Panel | `Panel.png` | 0, 0, 1100, 700 | 0 | 표시 |  |
| SideWorkPanel | `SideWorkPanel.png` | 40, 145, 330, 440 | 5 | 표시 |  |
| StepPanel | `StepPanel.png` | 835, 145, 225, 440 | 5 | 표시 |  |
| HeightBandHigh | `HeightBandHigh.png` | 55, 238, 280, 47 | 15 | 표시 |  |
| HeightBandLow | `HeightBandLow.png` | 55, 365, 280, 38 | 15 | 표시 |  |
| StepActive | `StepActive.png` | 845, 337, 205, 76 | 15 | 세로 이동 | 1단계 y177, 2단계 y257, 3단계 y337, 4단계 y417 |
| CremaBase | `CremaBase.png` | 380, 158, 440, 440 | 20 | 표시 |  |
| CremaLight | `CremaLight.png` | 380, 158, 440, 440 | 21 | 선택 교체 |  |
| CupSide | `CupSide.png` | 65, 390, 280, 195 | 30 | 표시 | 옆 단면 대신 잔 옆 채움 게이지 사용; 입구 y438 |
| ArtHeart | `ArtHeart.png` | 380, 158, 440, 440 | 35 | 상태/채움 | Leaves는 아래→위 클리핑, 전체 캔버스 이동 금지 |
| RosettaLeaves | `RosettaLeaves.png` | 380, 158, 440, 440 | 35 | 상태/채움 | Leaves는 아래→위 클리핑, 전체 캔버스 이동 금지 |
| ArtFailure | `ArtFailure.png` | 380, 158, 440, 440 | 35 | 상태/채움 | Leaves는 아래→위 클리핑, 전체 캔버스 이동 금지 |
| WhiteDot | `WhiteDot.png` | 380, 158, 440, 440 | 36 | 크기 변화 | 로제타/하트와 필요할 때만 조합 |
| RosettaStem | `RosettaStem.png` | 380, 158, 440, 440 | 38 | 가르기 때 표시 |  |
| MilkStream0~3 | `MilkStream0~3.png` | 250, 365, 24, 73 | 40 | 루프·세로 신축 | 주둥이→컵 입구 y438; 드래그 중 표시 |
| PitcherPour | `PitcherPour.png` | 95, 250, 180, 180 | 45 | 끌기 | 주둥이 로컬(167,115), 검수 창(262,365) |
| SurfaceSplash0~3 | `SurfaceSplash0~3.png` | 380, 158, 440, 440 | 50 | 루프 | 기본 중심 (600,378); 낮은 붓기 검수 낙하지점(600,400) |
| CupFill | `CupFill.png` | 345, 417, 14, 140 | 58 | 세로 채움 |  |
| CupTopRim | `CupTopRim.png` | 380, 158, 440, 440 | 60 | 표시 |  |
| CupFillFrame | `CupFillFrame.png` | 338, 407, 28, 160 | 62 | 표시 |  |
| CupFillTick | `CupFillTick.png` | 334, 478, 36, 4 | 63 | 2회 사용 | 55% y480, 90% y431 |
| Title | `Title.png` | 45, 35, 128, 39.5 | 70 | 표시 |  |
| Subtitle | `Subtitle.png` | 47, 87, 307, 27.5 | 70 | 표시 |  |
| LabelSide | `LabelSide.png` | 57, 153, 79.5, 27.5 | 70 | 표시 |  |
| LabelTop | `LabelTop.png` | 493, 126, 121, 27.5 | 70 | 표시 |  |
| LabelHigh | `LabelHigh.png` | 57, 245, 42, 27.5 | 70 | 표시 |  |
| LabelLow | `LabelLow.png` | 57, 370, 43, 27.5 | 70 | 표시 |  |
| LabelFill | `LabelFill.png` | 292, 577, 52.5, 22.5 | 70 | 표시 |  |
| LabelFillStart | `LabelFillStart.png` | 302, 468, 33, 20 | 70 | 표시 |  |
| LabelFillCut | `LabelFillCut.png` | 302, 419, 33.5, 20 | 70 | 표시 |  |
| LabelSteps | `LabelSteps.png` | 852, 152, 113, 27 | 70 | 표시 |  |
| StepOne | `StepOne.png` | 879, 188, 90, 25.5 | 70 | 일반 상태 교체 |  |
| StepOneActive | `StepOneActive.png` | 879, 188, 90, 25.5 | 70 | 강조 상태 교체 |  |
| StepTwo | `StepTwo.png` | 879, 268, 138, 26 | 70 | 일반 상태 교체 |  |
| StepTwoActive | `StepTwoActive.png` | 879, 268, 138, 26 | 70 | 강조 상태 교체 |  |
| StepThree | `StepThree.png` | 879, 348, 117.5, 26 | 70 | 일반 상태 교체 |  |
| StepThreeActive | `StepThreeActive.png` | 879, 348, 117.5, 26 | 70 | 강조 상태 교체 |  |
| StepFour | `StepFour.png` | 879, 428, 117, 25 | 70 | 일반 상태 교체 |  |
| StepFourActive | `StepFourActive.png` | 879, 428, 117, 25 | 70 | 강조 상태 교체 |  |
| StepOneHint | `StepOneHint.png` | 857, 218, 131.5, 22 | 70 | 일반 상태 교체 |  |
| StepOneHintActive | `StepOneHintActive.png` | 857, 218, 131.5, 22 | 70 | 강조 상태 교체 |  |
| StepTwoHint | `StepTwoHint.png` | 857, 298, 120, 22.5 | 70 | 일반 상태 교체 |  |
| StepTwoHintActive | `StepTwoHintActive.png` | 857, 298, 120, 22.5 | 70 | 강조 상태 교체 |  |
| StepThreeHint | `StepThreeHint.png` | 857, 378, 121.5, 22.5 | 70 | 일반 상태 교체 |  |
| StepThreeHintActive | `StepThreeHintActive.png` | 857, 378, 121.5, 22.5 | 70 | 강조 상태 교체 |  |
| StepFourHint | `StepFourHint.png` | 857, 458, 128, 22 | 70 | 일반 상태 교체 |  |
| StepFourHintActive | `StepFourHintActive.png` | 857, 458, 128, 22 | 70 | 강조 상태 교체 |  |
| LabelPitcherMilk | `LabelPitcherMilk.png` | 851, 513, 88, 25.5 | 70 | 표시 |  |
| HintDrag | `HintDrag.png` | 47, 612, 194.5, 27.5 | 70 | 표시 |  |
| HintPatterns | `HintPatterns.png` | 402, 612, 259.5, 24 | 70 | 표시 |  |
| ResultHeart | `ResultHeart.png` | 554, 565, 63.5, 34 | 70 | 표시 |  |
| ResultRosetta | `ResultRosetta.png` | 543, 565, 88, 33 | 70 | 표시 |  |
| ResultFailure | `ResultFailure.png` | 554, 565, 73, 34 | 70 | 표시 |  |
| StepCheck | `StepCheck.png` | 849, 194, 24, 24 | 75 | 완료 단계마다 | 목업 1·2단계 표시 |
| DoneButton | `DoneButton.png` | 849, 604, 200, 54 | 75 | 클릭 |  |
| TMP 피처 g | `TMP 피처 g` | 856, 548, 188, 30 | 80 | TMP 빈 자리 |  |
| 기존 공용 Close | `기존 공용 Close` | 1000, 36, 64, 64 | 100 | 클릭 | 새 PNG 없음; 목업은 빈 자리 |

### 라떼아트 창 기하 / 연결 계약

| 기준 | 창 좌표 / PNG 로컬 좌표 |
|---|---|
| 옆모습 잔 | **(65,390,280,195)**, `CupSide` 원본560×390. 컵 몸통은 독립 PNG. 액체 높이는 잔 옆 채움 게이지로 보여 준다 |
| 잔 입구 / 줄기 끝 | 입구 타원 내부 낙하지점의 대표 **y438**, 검수 x262. 앞쪽 림보다 안쪽에서 줄기를 끝낸다 |
| 높게 구간 | 주둥이 기준 창 **y238~285**. `HeightBandHigh` **(55,238,280,47)**. 바탕 채우기 단계이며 흰 무늬를 만들지 않음 |
| 낮게 구간 | 주둥이 기준 창 **y365~403**. `HeightBandLow` **(55,365,280,38)**. 표면 가까이 흰 점·잎을 쌓는 구간 |
| 피처 주둥이 | 표시180×180 안 로컬 **(167,115)**, 원본360×360 안 **(334,230)**. 줄기 시작은 항상 피처 왼쪽 위+(167,115) |
| 피처 이동 가능 범위 | 피처 **왼쪽 위 x40~145, y123~288**. 사각형180×180이 함께 이동. 따라서 주둥이 x207~312, y238~403. 마우스 위치에서 고정 클릭 오프셋을 빼서 배치하며, 포인터를 놓으면 붓기를 멈춤 |
| 줄기 길이 | **438−주둥이y**, 즉35~200px. 줄기 전체 폭24, 중심 x=주둥이x. 검수 피처(95,250), 주둥이(262,365), 줄기(250,365,24,73) |
| 위보기 공통 캔버스 | **모든 표면 레이어 원본880×880 / 표시440×440**, 창 왼쪽 위 **(380,158)**. CremaBase/Light, CupTopRim, WhiteDot, ArtHeart, RosettaLeaves, RosettaStem, ArtFailure, SurfaceSplash0~3 모두 동일 |
| 액면 원 중심·반지름 | 원본 **(440,440), r350**, 표시 로컬 **(220,220), r175**, 창 **(600,378), r175**. 지름350px. 컵 테두리와 손잡이는 원 밖 |
| 액면 레이어 합성 | CremaBase20 → 선택 Light21 → Art/Leaves35 → WhiteDot36 → Stem38 → Splash50 → Rim60. 모든 레이어는 공통 사각형 그대로 겹친다. 가시 알파 경계로 재크롭하거나 각각 중심을 다시 잡지 않음 |
| 로제타 잎 드러내기 | 원본 캔버스 y879 아래에서 y0 위 방향으로 클리핑한다. 바닥 잎부터 드러나며, 50% 목업은 y440~879만 표시. `Image.fillOrigin=Bottom` 또는 별도 마스크 사용. 캔버스를 세로 축소해 눌러 그리지 않음 |
| 흰 점 | 기본 중심(440,440), 원본반지름116. 같은 공통 캔버스의 중심 기준 스케일 변경. 코드가 붓는 위치/양에 따라 성장량을 정함 |
| 물보라 | 원본 중심(440,440). 위보기 낙하지점에 맞춰 공통 캔버스 전체를 오프셋하고 **액면 원으로 클리핑**. 목업은 창(600,400)에 합성. 작은 효과로 유지 |
| 잔 채움 게이지 | 틀 **(338,407,28,160)**, 안쪽 **(345,417,14,140)**. 원본 틀56×320 안쪽 **(14,20,28,280)** |
| 게이지 눈금 | 0%=y557, 100%=y417, **55%=y480**, **90%=y431**. 틀에 고정 눈금 포함. CupFillTick은 동일 눈금을 별도 강조할 때만 사용(중복 그리기 불필요) |
| 단계 강조 | `StepActive`는 **(845,y,205,76)**, y=177/257/337/417. 제목·안내 위치는 각 단계 고정. 일반 라벨은 StepOne/Two/Three/Four와 각각 Hint, 현재 단계는 해당 **Active 접미사 흰 글자 PNG로 교체**. 배경 강조만 이동하고 일반/강조 글자를 동시에 그리지 않음 |
| 완료 체크 | `StepCheck` 표시24×24. 창x849, 1~4단계 y194/274/354/434. 완료된 단계에만 표시 |
| 피처 우유량 | TMP 빈 자리 **(856,548,188,30)**. 숫자와 단위는 PNG에 없음 |

순서: 높게 부어 약55%까지 바탕 → 주둥이를 낮춰 흰 점 성장 → 좌우 흔들기면 로제타, 가만히면 하트 바탕 → 약90%에서 높여 가운데를 가로질러 끊기. 55%와90%는 사용자 요청의 안내 기준이며 판정 여유·속도·임계값은 후속 코드/밸런스 작업에서 정한다. 결과 라벨은 Heart/Rosetta/Failure 중 하나만 표시한다. 완료 버튼은 고정 위치다.

### 목업 상태

[`docs/mockups/LatteArtWindowMockup.png`](../../../../../docs/mockups/LatteArtWindowMockup.png): 1100×700, **3단계 낮게 좌우로 흔드는 중 / 로제타 아래 절반 생성**. 1·2단계 완료 체크, 3단계 강조, 채움76% 예시, 피처 주둥이(262,365), 낙하지점(600,400) 물보라. 동적 우유량·결과 라벨·가르기 줄기는 표시하지 않았다. 실물 PNG만 합성했고 임시 대체 그림은 없다.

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
| `Panel.png` | 1100×700 | panel 원화 1100×700; 배치 고정 |
| `CremaBase.png` | 880×880 | crema 중심440,440 반지름350 정확한 원 마스크 |
| `CremaLight.png` | 880×880 | crema 중심440,440 반지름350 정확한 원 마스크 |
| `CupTopRim.png` | 880×880 | rim style-transfer 원화; 공통880, 안쪽r349 완전 투명 |
| `ArtHeart.png` | 880×880 | heart 스타일 편집 원화; 기존 alpha bbox로 정렬, 공통880 유지 |
| `RosettaLeaves.png` | 880×880 | rosetta 스타일 편집 원화; 기존 alpha bbox로 정렬, 공통880 유지 |
| `ArtFailure.png` | 880×880 | failure 스타일 편집 원화; 기존 alpha bbox로 정렬, 공통880 유지 |
| `CupSide.png` | 560×390 | 기존 부드러운 BigCupCeramic 비례 정렬; 원본560×390 유지 |
| `PitcherPour.png` | 360×360 | pitcherpour 원화, 주둥이(334,230), 캔버스360 고정 |
| `MilkStream0.png` | 48×256 | stream 원화; 기존48×256 동일 시작·끝 |
| `SurfaceSplash0.png` | 880×880 | ripple 원화 위상별 확대; 중심440,440 공통880 |
| `MilkStream1.png` | 48×256 | stream 원화; 기존48×256 동일 시작·끝 |
| `SurfaceSplash1.png` | 880×880 | ripple 원화 위상별 확대; 중심440,440 공통880 |
| `MilkStream2.png` | 48×256 | stream 원화; 기존48×256 동일 시작·끝 |
| `SurfaceSplash2.png` | 880×880 | ripple 원화 위상별 확대; 중심440,440 공통880 |
| `MilkStream3.png` | 48×256 | stream 원화; 기존48×256 동일 시작·끝 |
| `SurfaceSplash3.png` | 880×880 | ripple 원화 위상별 확대; 중심440,440 공통880 |
| `SideWorkPanel.png` | 660×880 | 3배AA 부드러운 크림/세이지 패널, 기존 캔버스 고정 |
| `StepPanel.png` | 450×880 | 3배AA 부드러운 크림/세이지 패널, 기존 캔버스 고정 |
| `StepActive.png` | 410×152 | 3배AA 부드러운 크림/세이지 패널, 기존 캔버스 고정 |
| `HeightBandHigh.png` | 560×94 | 3배AA 반투명 높이 밴드; 기존 영역 |
| `HeightBandLow.png` | 560×76 | 3배AA 반투명 높이 밴드; 기존 영역 |
| `WhiteDot.png` | 880×880 | milk 원화 중심440 반지름116 |
| `RosettaStem.png` | 880×880 | 3배AA 가르기 선; x440,y160~728 고정 |
| `CupFillFrame.png` | 56×320 | 3倍AA, 안쪽(14,20,28,280), 55/90 눈금 고정 |
| `CupFill.png` | 28×280 | 전체 불투명 채움28×280 |
| `CupFillTick.png` | 72×8 | 기존72×8 AA 눈금 |
| `StepCheck.png` | 48×48 | AA 완료 체크; 원래48×48 |
| `DoneButton.png` | 400×108 | DrinkRoom/SteamButton 베벨 + Jua 완성 |
| `Title.png` | 256×79 | Jua 3배AA; 문구·캔버스 유지: 라떼아트 |
| `Subtitle.png` | 614×55 | Jua 3배AA; 문구·캔버스 유지: 높이와 움직임으로 우유의 무늬를 그려요 |
| `LabelSide.png` | 159×55 | Jua 3배AA; 문구·캔버스 유지: 붓는 높이 |
| `LabelTop.png` | 242×55 | Jua 3배AA; 문구·캔버스 유지: 잔 위에서 보기 |
| `LabelHigh.png` | 84×55 | Jua 3배AA; 문구·캔버스 유지: 높게 |
| `LabelLow.png` | 86×55 | Jua 3배AA; 문구·캔버스 유지: 낮게 |
| `LabelFill.png` | 105×45 | Jua 3배AA; 문구·캔버스 유지: 잔 채움 |
| `LabelFillStart.png` | 66×40 | Jua 3배AA; 문구·캔버스 유지: 55% |
| `LabelFillCut.png` | 67×40 | Jua 3배AA; 문구·캔버스 유지: 90% |
| `LabelSteps.png` | 226×54 | Jua 3배AA; 문구·캔버스 유지: 이렇게 그려요 |
| `StepOne.png` | 180×51 | Jua 3배AA; 문구·캔버스 유지: 바탕 채우기 |
| `StepOneActive.png` | 180×51 | Jua 3배AA; 문구·캔버스 유지: 바탕 채우기 |
| `StepTwo.png` | 276×52 | Jua 3배AA; 문구·캔버스 유지: 표면 가까이 낮추기 |
| `StepTwoActive.png` | 276×52 | Jua 3배AA; 문구·캔버스 유지: 표면 가까이 낮추기 |
| `StepThree.png` | 235×52 | Jua 3배AA; 문구·캔버스 유지: 흔들기 / 가만히 |
| `StepThreeActive.png` | 235×52 | Jua 3배AA; 문구·캔버스 유지: 흔들기 / 가만히 |
| `StepFour.png` | 234×50 | Jua 3배AA; 문구·캔버스 유지: 끌어올려 가르기 |
| `StepFourActive.png` | 234×50 | Jua 3배AA; 문구·캔버스 유지: 끌어올려 가르기 |
| `StepOneHint.png` | 263×44 | Jua 3배AA; 문구·캔버스 유지: 높게 부어 크레마 만들기 |
| `StepOneHintActive.png` | 263×44 | Jua 3배AA; 문구·캔버스 유지: 높게 부어 크레마 만들기 |
| `StepTwoHint.png` | 240×45 | Jua 3배AA; 문구·캔버스 유지: 흰 점을 천천히 키우기 |
| `StepTwoHintActive.png` | 240×45 | Jua 3배AA; 문구·캔버스 유지: 흰 점을 천천히 키우기 |
| `StepThreeHint.png` | 243×45 | Jua 3배AA; 문구·캔버스 유지: 좌우로 흔들어 잎 쌓기 |
| `StepThreeHintActive.png` | 243×45 | Jua 3배AA; 문구·캔버스 유지: 좌우로 흔들어 잎 쌓기 |
| `StepFourHint.png` | 256×44 | Jua 3배AA; 문구·캔버스 유지: 가운데를 가로질러 끊기 |
| `StepFourHintActive.png` | 256×44 | Jua 3배AA; 문구·캔버스 유지: 가운데를 가로질러 끊기 |
| `LabelPitcherMilk.png` | 176×51 | Jua 3배AA; 문구·캔버스 유지: 피처 우유량 |
| `HintDrag.png` | 389×55 | Jua 3배AA; 문구·캔버스 유지: 피처를 끌면 우유가 흘러요 |
| `HintPatterns.png` | 519×48 | Jua 3배AA; 문구·캔버스 유지: 가만히 부으면 하트 / 좌우로 흔들면 로제타 |
| `ResultHeart.png` | 127×68 | Jua 3배AA; 문구·캔버스 유지: 하트! |
| `ResultRosetta.png` | 176×66 | Jua 3배AA; 문구·캔버스 유지: 로제타! |
| `ResultFailure.png` | 146×68 | Jua 3배AA; 문구·캔버스 유지: 얼룩... |

### 라떼아트 기존 배치표·기하 유지

- **위의 기존 '최종 배치표'와 '라떼아트 창 기하 / 연결 계약'은 바뀌지 않았다.** 모든 PNG **61장**을 같은 파일명·같은 캔버스 크기로 교체했다. 새 배치표는 필요하지 않다.
- `PitcherPour`: 원본360×360, 주둥이 **(334,230)** = 표시180×180 로컬 **(167,115)**. 목업 피처(95,250), 주둥이(262,365), 줄기(250,365,24,73), 잔 입구 y438 유지.
- 표면 레이어는 **880×880**, 표시(380,158,440,440), 중심 **(440,440)** / 창(600,378), 액면 반지름 **350** / 표시175 유지. 크레마에 정확한 원 마스크를 적용하고 림 안쪽 r349는 완전 투명하게 유지했다. 무늬는 기존 bbox에 맞춰 정렬했으며 전체 표면 캔버스는 자르지 않았다.
- `WhiteDot` 반지름116, `RosettaStem` x440/y160~728, `CupFillFrame` 내부 **(14,20,28,280)**, 창 게이지 **(345,417,14,140)**, 고정55%/90% 눈금 유지. 라벨은 기존 문구와 캔버스 그대로 Jua로 조판했고 Active는 밝은 글자로 구분했다.
- 목업 `docs/mockups/LatteArtWindowMockup.png` **1100×700**: 기존처럼 3단계 강조·1/2 완료·아래 절반 로제타·76% 채움 예시. 숫자 우유량과 결과 라벨은 표시하지 않았다. 기존 배치에 실제 최종 PNG만 합성했다.
- Unity **6000.6.4f1**에서 재임포트 후 Sprite / Single / Full Rect / **Bilinear** / Mip Maps 끔 / Alpha Is Transparency 켬 / Max Size2048 / 압축 없음 확인 → 기존 배치 그대로 연결 → 높이 조절·흰 점·아래부터 잎 드러내기·가르기·4프레임 효과를 Play 확인한다. 이번 작업에서 코드·입력 판정은 변경하지 않았다.

최종 검수: PNG61장 모두 기존 캔버스 크기 유지·재작업 완료, RGBA/투명 RGB0, 주둥이 실측(334,230), 목업1100×700 확인. 전체 에셋 검수시트와 목업의 화풍·한글 철자를 확인했다. 코드·씬·프리팹·.meta·.asset 1,758개 작업 전후 해시 동일. `bash .github/scripts/check-repo.sh` **통과(추적 파일2,732개)**, 이번 두 Generation.md의 `git diff --check` 통과. 저장소 전체 diff에는 기존 씬의 공백 오류가 있으나 해당 씬은 건드리지 않았다. 검수 원본·후처리·검사 결과는 저장소 밖 `scratchpad/codex/art-rework/`에 보존했다.

## 2026-12-02 단순화 (Claude, ADR-0065)

사용자: "라떼아트 하는 창 복잡한데 … 그냥 깔끔하게 해줘". 위에서 본 잔 하나만 두고, 안내 글자를 모두 없앴다. 새 그림은 없고 기존 그림을 다시 배치했다.

삭제한 그림 (40장): `SideWorkPanel`, `StepPanel`, `HeightBandHigh/Low`, `Step*` 전부, `CupSide`, `CupFill`, `CupFillFrame`, `CupFillTick`, `Label*` 전부, `HintDrag`, `HintPatterns`, `Subtitle`, `ArtFailure`, `ResultFailure`. 얼룩 결과가 없어져 얼룩 그림도 뺐다.

### 단순화 배치표 (1100x700, 왼쪽 위 원점)

| 요소 / 파일 | 창 안 x,y,w,h | 비고 |
|---|---|---|
| Panel | 0,0,1100,700 | 배경 |
| Title | 45,35,128,39.5 | 제목만 |
| CremaBase · CremaLight · ArtHeart · RosettaLeaves · WhiteDot · RosettaStem · CupTopRim | 290,100,520,520 | 같은 캔버스, 가운데 (550,360). 액면 원 반지름 = 한 변 × 175/440 ≈ 207 |
| SurfaceSplash0~3 | 520x520, 가운데 = 낙하 지점 | 붓는 동안만 |
| MilkStream0~3 | 24x70, 위끝 가운데 = 주둥이 | 주둥이 → 아래 70px = 낙하 지점 |
| PitcherPour | 190x190, 피벗 = 주둥이 (원본 334,230) | 끌기. 쉴 때 주둥이 (220,300) |
| ResultHeart / ResultRosetta | 가운데 x550, y628 | 결과 |
| DoneButton | 849,604,200,54 | 완성 |
| 공용 닫기 | 1000,36,64,64 | |

## 2026-12-02 가이드 추가

사용자가 선택한 무늬 예시 2개를 오른쪽에 추가했다. 가만히 부으면 하트, 붓는 동안 좌우로 흔들면 로제타라는 기존 조작을 그림으로 안내한다. 이 절의 가이드 배치를 위 단순화 배치표에 추가하며, 큰 잔·피처·완성 버튼·닫기 좌표는 유지한다.

### 도구와 스타일 참조

- 원화 생성: OpenAI 내장 `image_gen` (에셋별 개별 호출, 투명 배경).
- 후처리: Python Pillow로 원화를 지정 크기로 LANCZOS 축소하고, 저장소의 `Assets/_Project/Art/Fonts/Jua-Regular.ttf`로 글자를 3배 해상도에서 조판한 뒤 축소했다. 생성 모델에 폰트 모양을 맡기지 않았다.
- **세 번의 원화 생성 모두 아래 5장을 `referenced_image_paths`에 직접 입력**했다. 경로의 기준은 `Assets/_Project/Art/UI/LatteArt/`이다.
  1. `Panel.png`: 따뜻한 목재·금색 베벨·광원
  2. `DoneButton.png`: 매끈한 테두리와 기존 UI 질감
  3. `ArtHeart.png`: 하트 우유 무늬
  4. `RosettaLeaves.png`: 층층이 쌓인 로제타 잎
  5. `CremaBase.png`: 황금빛 크레마
- 부드러운 일러스트이며 도트 표현을 쓰지 않았다. 새 팔레트·공통 아트 규칙은 추가하지 않았다.

### 파일별 프롬프트와 조판

공통 프롬프트(아래 세 원화 프롬프트의 앞에 그대로 붙임):

> Production Unity sprites for a cozy Korean cafe game. Smooth softly painted illustration, NO pixel art. Directly match provided references: image 1 Panel warm wood and gold bevels; image 2 DoneButton restrained polished edges; image 3 ArtHeart milk heart; image 4 RosettaLeaves layered white fern; image 5 CremaBase golden crema. Fully visible edges, transparent exterior, no watermark. 

#### GuidePanel.png

> Generate ONE blank GuidePanel background sprite. Tall vertical aspect 460x880. Simple cream paper interior (#FAEAC2), thin softly rounded walnut wood frame with a restrained honey gold inner trim matching Panel and DoneButton. Very narrow 10px frame at 460px width; quiet mostly uniform opaque interior, gentle paper texture, light upper-left. Fill almost entire canvas with 4px exterior padding. No cup, no icons, no decorations, no text. This holds two guide cards and a title later; keep all interior blank.

후처리: 원화를 **460×880 RGBA**로 축소. 패널 내부는 불투명 크림 종이, 프레임 바깥은 생성된 투명 알파를 유지했다. 글자와 카드는 별도 PNG다.

#### GuideTitle.png

조판 명세(이미지 생성 호출 없이 기존 Jua 폰트로 직접 렌더링):

> Transparent 280x68 RGBA title label. Exact Korean text "무늬 만들기". Use repository Jua-Regular.ttf at 52px, dark brown #5A3520, subtle 1px cream #FCF0CA outline. Center text horizontally and vertically. Render at 3x and downsample for smooth edges. No other graphics.

원본 **280×68**, 표시 **140×34**. 철자: **무늬 만들기**.

#### GuideHeart.png

> Generate ONE GuideHeart small recipe example card sprite, landscape 400x360 aspect. Pale ivory cream paper card, softly rounded corners, subtle fine warm tan edge, no heavy wood frame. Top-down round white porcelain latte cup with small handle to right, honey gold rim line; amber crema and a SINGLE elegant creamy WHITE HEART latte-art pattern directly matching ArtHeart reference. Cup centered in upper 70% of card, large and readable, including handle, extends x80..320 y12..250 in intended 400x360 canvas. Lower 95px of card must be blank clean pale cream for later Korean typography. NO text, NO letters, NO arrows, NO extra symbols. Match warm existing asset illustrations, smooth painterly detail. Fill canvas nearly entirely with only 4px transparent padding.

후처리: 원화를 **400×360 RGBA**로 축소한 뒤, 아래 빈 공간 중앙 **(200,317)**에 **가만히 부으면 하트**를 Jua 36px / `#5A3520`으로 한 줄 조판했다(최대 폭 356px). 표시 크기에서 글자 크기는 18px 상당이다. 철자와 하트 모양을 육안 확인했다.

#### GuideRosetta.png

> Generate ONE GuideRosetta small recipe example card sprite, landscape 400x360 aspect. Pale ivory cream paper card, softly rounded corners, subtle fine warm tan edge, no heavy wood frame. Top-down round white porcelain latte cup with small handle to right, honey gold rim line; amber crema and an elegant creamy WHITE ROSETTA fern latte-art pattern directly matching RosettaLeaves reference, central stem and many symmetric stacked leaf pairs. Cup centered upper 70% of card, large and readable, including handle, extends x80..320 y12..250 in intended 400x360 canvas. Add a SMALL simple dark warm brown horizontal double headed left-right arrow beneath the cup around y263, showing side-to-side motion. Lower 75px of card blank clean pale cream for later Korean typography. NO text, NO letters, NO extra symbols except this left-right arrow. Match warm existing asset illustrations, smooth painterly detail. Fill canvas nearly entirely with only 4px transparent padding.

후처리: 원화를 **400×360 RGBA**로 축소한 뒤, 아래 빈 공간 중앙 **(200,317)**에 **좌우로 흔들면 로제타**를 Jua 36px / `#5A3520`으로 한 줄 조판했다(최대 폭 356px). 잔 아래 작은 좌우 양방향 화살표는 원화에 포함되어 있다. 철자·로제타 잎·화살표를 육안 확인했다.

#### docs/mockups/LatteArtWindowMockup.png

합성 명세:

> Preserve the existing 1100x700 mockup pixel-for-pixel outside the guide rectangle (840,110,230,440). Alpha-composite GuidePanel, GuideTitle, GuideHeart and GuideRosetta at the final placement table coordinates, using half-size LANCZOS scaling. Preserve the existing large cup, pitcher, background and DoneButton. Do not add or move the close button.

기존 목업 위에 최종 PNG 4장을 합성해 같은 경로로 덮어썼다. 기존 목업에는 닫기 그림이 표시되지 않아 그대로 두었으며, 예약 영역 **(1000,36,64,64)**과의 비겹침을 검증했다.

### 최종 배치표 (1100×700, 왼쪽 위 원점)

| 요소 / 파일 | 원본 크기 | 창 안 x,y,w,h | 비고 |
|---|---|---|---|
| `GuidePanel.png` | 460×880 | 840,110,230,440 | 오른쪽 세로 패널 |
| `GuideTitle.png` | 280×68 | 885,123,140,34 | 패널 위쪽 가운데 |
| `GuideHeart.png` | 400×360 | 855,165,200,180 | 하트 잔 + 가만히 부으면 하트 |
| `GuideRosetta.png` | 400×360 | 855,355,200,180 | 로제타 잔 + 좌우 화살표 + 좌우로 흔들면 로제타 |
| 큰 잔 공통 레이어 | 기존 유지 | 290,100,520,520 | 변경 없음 |
| `DoneButton.png` | 400×108 (기존) | 849,604,200,54 | 변경 없음 |
| 공용 닫기 | 기존 유지 | 1000,36,64,64 | 예약 영역 유지, 원본 목업과 동일 |

- 제목 아래와 첫 카드 사이 8px, 두 카드 사이 10px. 가이드와 큰 잔 사이 30px, 가이드와 완성 버튼 사이 54px, 닫기 예약 영역과 가이드 사이 10px.
- PNG는 RGBA이며 완전히 투명한 픽셀의 RGB를 0으로 정리했다.
- Unity **6000.6.4f1**로 돌아가 새 PNG 4장을 임포트해 `.meta`가 자동 생성되게 한다. Sprite (2D and UI) / Single / **Bilinear** / Mip Maps 끔 / Alpha Is Transparency 켬 / Max Size 2048을 확인한다.
- 이번 작업은 PNG 4장, 이 생성 기록, 목업만 변경했다. 코드·씬·프리팹·`.meta`는 생성하거나 수정하지 않았고, 런타임 연결은 포함하지 않는다. ADR 추가·수정 없음.

### 검수

- PNG 4장의 지정 크기·RGBA·투명 픽셀 RGB 0 검사 통과.
- 원본 목업과의 픽셀 차이 영역은 `(841,113)~(1069,547)`로 가이드 영역 안에만 있다. 완성 버튼·닫기 예약 영역 픽셀은 원본과 동일하다.
- 실제 표시 크기 목업과 확대 검수 이미지에서 Jua 문구 세 개의 철자, 하트·로제타 구분, 좌우 화살표를 확인했다.
- 작업 중 별도 프로세스에 의한 코드 변경과 새 PNG의 `.meta` 생성을 관찰했다. 해당 파일은 이 작업에서 생성·수정·되돌리지 않았다.
- `git diff --check -- Assets/_Project/Art/UI/LatteArt/Generation.md` 통과. `bash .github/scripts/check-repo.sh`는 10분 넘게 결과 출력 없이 실행되어 중단했으므로 전체 저장소 검사 통과는 확인하지 못했다.

