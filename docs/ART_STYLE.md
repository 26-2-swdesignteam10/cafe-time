# 아트 스타일 가이드

카페타임의 UI·스프라이트를 만들 때(사람이든 AI든) 따르는 기준이다. 결정 배경은 [ADR-0008](adr/0008-ai-generated-art-assets.md).
이 문서의 규칙이 바뀌면 같은 PR에서 이 문서를 고친다.

## 1. 콘셉트

- **아늑한 한국풍 도트 카페**: 따뜻한 나무 가구, 크림색 종이, 커피·잎사귀 장식
- 고해상도 이미지에 **계단식 픽셀 외곽선**을 쓴 "도트풍" 일러스트 (저해상도 원본 도트를 확대한 방식이 아님)
- 부드러운 그라데이션보다 2~3단계 명암 블록을 쓴다
- **카페 맵 그림은 빈티지 레트로**: 도트는 유지하고 진한 호두나무·초록 타일·버건디 가죽·황동을 쓴다. 팔레트와 장식·조명 규칙은 12장 ([ADR-0070](adr/0070-cafe-map-vintage-retro.md), 2026-12-07 사용자 요청. 이전의 모던 미니멀 시안 ADR-0016 을 대체). 기기(`Station*`)·퇴식구·빵 진열대도 같은 스타일로 다시 그렸다 (제빙기만 업소용 스테인리스 + 검정, 2026-12-07 사용자 요청)
- **영업 중 기기 작업 창은 예외**: 도트 규칙을 적용하지 않은 부드러운 일러스트로 그리고 Bilinear 필터로 표시한다. 기준은 샷 내리기 창(`Art/UI/ShotRoom`)이고, 대상 폴더는 `Art/UI/` 의 `ShotRoom`, `KnockRoom`, `CupShelf`, `IceMaker`, `Water`, `DrinkRoom`, `DrinkTools`, `SteamRoom`, `SyrupArt`, `LatteArt`, `DrinkResult`, `ShakeRoom`, `TrayReturn`, `Dishwash`, `Pos`, `Stations` 이다. 글자는 게임 폰트(4장)를 쓴다. 영업 HUD, 일시정지 창, 아이템·재료 아이콘은 도트 그대로다 (2026-11-09 사용자 요청, 2026-11-12 재료 작업 창 `DrinkTools` 포함). HUD 의 주문 내역·레시피 버튼(`Art/UI/OrderBook/OrdersButton`, `RecipeButton`, `Badge`)도 현대적인 부드러운 일러스트로 바꿨다 (2026-11-17 사용자 요청). 주문 내역·레시피 창(`OrderBook/ModalPanel`, `MenuItem`, `MenuItemSelected`, `TabOn`, `TabOff`)과 HUD 상태창(`CafeHud/StatusBar`)도 부드러운 일러스트로 바꿨다. 선택 탭은 업그레이드 화면처럼 세이지 그린 상태 표시다 (2026-12-09, PR #38). HUD의 나머지(손 칸, 안내 말풍선, 토스트, DAY 숫자)는 도트 그대로다. 재료 작업 창은 재료마다 전용 도구 그림을 두며, 공용 그림과 같은 캔버스·기하로 그린다 (ADR-0038). 영업 준비 화면(장비 업그레이드·알바생 고용, `Art/UI/Upgrade`)도 부드러운 일러스트로 바꿨다: 크림 카드 + 허니 앰버 주요 버튼(2026-12-07 세이지 그린에서 변경, ADR-0071), 얇은 테두리, 저녁 카페 안 흐린 배경 (2026-12-02 사용자 요청). 알바생 초상화(`Art/Sprites/Staff`)는 도트 그대로다
- **커피잔 아이콘도 예외**: `Art/Icons/Items` 의 `CupCeramic*`, `CupPlastic*`, `DirtyCeramic`, `DirtyPlastic` 은 샷 내리기 창과 같은 깔끔한 일러스트로 그리고 Bilinear로 표시한다. 게임 안 이름은 도자기 잔 → **HOT 컵**, 플라스틱 컵 → **ICE 컵** (2026-11-09 사용자 요청). 샷 컵 `ShotGlass`, `ShotGlassFull` 도 같은 예외로, 스테인리스 샷 피처 일러스트다 (2026-11-17 사용자 요청)

## 2. 팔레트

기존 에셋(`Art/UI/Quit`, `Art/UI/Settings`, `Art/Title`)에서 추출한 색이다. 새 에셋은 이 범위 안에서 만든다.

| 역할 | 색 | 쓰는 곳 |
|---|---|---|
| 크림 (바탕) | `#FAEAC2` | 패널 내부, 종이 |
| 밝은 크림 | `#FCF0CA` | 하이라이트, 보조 버튼 중앙 |
| 진한 크림 | `#F7DCA5` | 크림 영역 그림자 |
| 허니 앰버 | `#DF7015` | 주요 버튼(확인·예) 중앙 |
| 허니 골드 | `#C57D1F` | 금색 장식선, 테두리 안쪽 선 |
| 연한 골드 | `#F1C97D` | 버튼 하이라이트 |
| 호두나무 | `#90471B` | 나무 프레임 |
| 진한 호두나무 | `#5D2608` | 프레임 그림자 |
| 다크 커피 | `#380F00` | 외곽선, 이미지 속 글자 |
| UI 텍스트 (TMP) | `#5A3520` | TextMeshPro 기본 글자색 |
| 칠판 그린 | `#1F362B` | 칠판형 패널 (게임 시작 창) |
| 칠판 나무틀 | `#C08858` | 칠판 테두리 |

화면별 강조색(예: 정산 화면의 야경 남색)은 해당 화면 폴더의 `Generation.md` 에 적는다.

## 3. 형태 규칙

- **패널**: 직사각형 호두나무 프레임 + 불투명 크림 내부 + 금색 안쪽 선. 타이틀 모달·일시정지 창은 빈티지 레트로로 통일: 진한 호두나무 틀 + 네 모서리 황동 장식 + 황동 안쪽 선, 제목은 위쪽 가운데 초록 칠판 간판에 크림 분필 Jua 글자 (ADR-0072). 프레임 위로 튀어나오는 장식은 피한다 (레이아웃 계산이 어려워짐). 내부는 완전히 불투명하게 해서 뒤 화면이 비치지 않게 한다.
- **버튼**: 입체감 있는(베벨) 나무 버튼. 주요 동작은 허니 앰버, 보조·취소 동작은 밝은 크림 중앙. 왼쪽에 작은 아이콘, 오른쪽에 작은 잎 장식을 둘 수 있다. 부드러운 일러스트 화면(기기 창·업그레이드)의 주요 버튼도 허니 앰버로 맞춘다 (ADR-0071).
- **닫기 버튼**: 모든 창(타이틀 팝업, 기기 창, 주문 내역·레시피)이 `Art/UI/Settings/Close.png`(크림 도트 X) 하나를 쓴다. 창마다 새 X 그림을 만들지 않는다 (ADR-0071).
- **아이콘**: 정사각형 캔버스, 다크 커피 외곽선, 투명 배경. 같은 묶음(예: 재료 아이콘)은 크기·시점·외곽선 두께를 맞춘다.
- **장식**: 커피콩, 커피 잎, 김이 나는 잔. 과하게 쓰지 않는다.

## 4. 글자

- 게임 폰트: **Jua** (`Art/Fonts/Jua-Regular.ttf`, TMP는 `Art/Fonts/Jua SDF.asset`). 이미지 속 글자도 Jua로 조판한다. 2026-11-12 Galmuri11에서 변경 ([ADR-0026](adr/0026-game-font-jua.md))
  - 금액은 `12,000원` 처럼 숫자 뒤에 "원"을 붙인다. Jua에 `₩` 글자가 없어 네모로 깨지기 때문 (2026-11-18 사용자 확정, 화면 전체 적용)
- **UI는 도형(Unity 기본 박스, Outline)으로 그리지 않는다.** 창, 버튼, 입력 칸, 탭 등 모든 컴포넌트는 디자인 에셋(PNG)으로 만든다.
- **고정 문구는 전부 이미지**로 넣는다: 창 제목, 버튼 이름, 탭 이름, 항목 이름("방문 손님", "총액"), 안내·경고 문구, 확인 팝업 메시지.
  - 버튼·창 제목은 버튼·패널 이미지에 직접 그린다.
  - 나머지는 글자만 있는 투명 PNG(라벨)로 만든다. 다크 커피 Jua 글자 + 크림 외곽선 (어두운 나무 위는 반대 색, 경고는 `#A3261B`).
  - 라벨 글자 높이: S 56px · M 72px · L 96px, 사방 여백 8px. 게임에서는 PNG의 **절반 크기**로 표시한다 (`BuilderUtil.Label`).
- 이미지에 넣지 않는 글자(TextMeshPro): 금액, 수량, DAY, 닉네임, 재고, 재료 이름처럼 바뀌는 값과 긴 본문(게임 설명 내용)
- 한국어 글자가 들어간 이미지는 철자를 반드시 눈으로 확인한다.

## 5. 파일 규격

| 항목 | 규칙 |
|---|---|
| 형식 | PNG, RGBA, 투명 배경 (배경 이미지 제외) |
| 위치 | `Assets/_Project/Art/<화면 또는 기능>/` (예: `Art/UI/OpenPrep/`, `Art/Icons/Ingredients/`) |
| 파일 이름 | PascalCase 영어, 역할이 드러나게 (`BuyButton.png`, `CartPanel.png`, `IngredientMilk.png`) |
| 여백 | 가장자리에 잘림이 없도록 여백 확보, 버튼·패널은 여백을 상하좌우 균일하게 |
| 크기 | 기준 해상도 1920x1080 에서 표시될 크기의 1~2배. 패널·버튼은 기존 에셋 크기를 참고, 아이콘은 256x256 |
| 9-slice | 크기가 변하는 패널은 테두리 두께가 일정하게 그려서 9-slice(Sprite Editor Border)를 쓸 수 있게 한다 |
| 맵 그림 | 타일·가구·기기·캐릭터는 **1칸 = 128px** (Pixels Per Unit 128). 캐릭터 프레임 128x192, 기기는 칸 수 x 128. 3/4 시점, 빛은 왼쪽 위. 기준점은 타일만 가운데, 나머지는 아래쪽 가운데 (`CafeSceneBuilder` 가 임포트 설정) |
| 캐릭터 프레임 | 방향별 서기 1장 + 걷기 2장 (`<이름><방향>.png`, `<이름><방향>1.png`, `<이름><방향>2.png`). 재생 순서는 1·서기·2·서기. Right = mirror(Left). 손님은 앉기 3장(Sit, SitLeft, SitRight)과 초상화(`CustomerNPortrait.png`, 320x320, 가슴 위 버스트)를 추가로 둔다 |

## 6. Unity 임포트 설정

| 설정 | 값 |
|---|---|
| Texture Type | Sprite (2D and UI) |
| Sprite Mode | Single (아이콘 시트는 Multiple) |
| Filter Mode | **Point (no filter)** |
| Generate Mip Maps | 끔 |
| Alpha Is Transparency | 켬 |
| Max Size | 2048 |

## 7. 생성 기록 (Generation.md)

AI로 만든 에셋 폴더에는 `Generation.md` 를 둔다. 형식:

```markdown
Generated with <도구 이름>. Style reference: <참조한 기존 에셋 경로>.

Prompt set: <공통 스타일 프롬프트>

- <파일 이름>: <파일별 프롬프트와 수정 사항>
```

예시: [`Assets/_Project/Art/UI/Quit/Generation.md`](../Assets/_Project/Art/UI/Quit/Generation.md)

### 공통 스타일 프롬프트

새 에셋을 만들 때 아래 문장으로 시작한다.

> Production Unity sprites for a cozy Korean pixel art cafe game. Crisp stepped pixel outlines; warm walnut, honey gold and cream palette; transparent backgrounds; fully visible edges with padding.

## 8. 스타일 참조 에셋

| 종류 | 참조 파일 |
|---|---|
| 크림 패널 | `Art/UI/Quit/Panel.png`, `Art/UI/Settings/Panel.png` |
| 주요 / 보조 버튼 | `Art/UI/Quit/Yes.png` / `Art/UI/Quit/No.png` |
| 큰 메뉴 버튼 | `Art/UI/GameStart/NewGame.png`, `Art/Title/MenuStart.png` |
| 칠판 패널 | `Art/UI/GameStart/Board.png`, `Art/UI/Score/Panel.png` (득점 결과, 2026-11-18: 분필 글씨 기본 `#FCF0CA`·강조 `#F1D889`·감점 `#EDA6A1`, 손그림 분필 아이콘) |
| 배경 일러스트 | `Art/Title/CafeInterior.png` |
| 슬라이더·탭 | `Art/UI/Settings/` |


## 9. 음료 제조실 내용물 레이어 (2026-11-17)

기존 `Art/UI/DrinkRoom/BigCup*`의 깔끔한 회화풍을 따른다. 컵 위에 전체 캔버스를 겹치는 마스크·전면 유리·도자기 액면·폼은 **512×640 RGBA**이며 UI에서는 256×320이다. 원본 컵의 투명 여백까지 유지한다. 작은 반복 텍스처는 LiquidShade 128×8, LiquidSurface 400×64, BubblesTile 64×64, IceCubes 300×170이다. 투명 픽셀의 RGB는 0이며 새 PNG의 `.meta`는 Unity가 생성한다. 상세 좌표·생성 공정은 [DrinkRoom 생성 기록](../Assets/_Project/Art/UI/DrinkRoom/Generation.md)의 2026-11-17 절에 있다.

다음은 런타임 합성용 재료색 **제안**이다. 색 형식은 sRGB `#RRGGBBAA`이며 LiquidShade·LiquidSurface의 중성 RGB와 곱한다. 물·탄산은 매우 투명하고, 우유·스무디는 거의 불투명하다. 차색은 물 전체에 적용한다. 청·과일·블루 시럽에는 재료 구별에 필요한 분홍·주황·연두·청색을 사용한다. 게임 데이터의 용량·레시피·가격은 바꾸지 않는다.

| 재료 키 | 색상 (#RRGGBBAA) | 표현 |
|---|---|---|
| `shot` | `#60351FEF` | 에스프레소·따뜻한 갈색 크레마 계열 |
| `water_hot` | `#E7F4FC24` | 뜨거운 물·매우 옅은 투명 물색 |
| `water_cold` | `#DDF3FF30` | 찬물·매우 옅은 투명 청색 |
| `milk` | `#FFF4DEFA` | 우유·불투명 크림 |
| `milk_steamed` | `#FFE8C4FA` | 스팀 우유·기존 우유보다 따뜻한 크림, 미세 거품 (2026-11-19) |
| `soda` | `#D9F5FF38` | 탄산수·매우 옅은 투명 청백색 |
| `condensed_milk` | `#FFE2A8F5` | 연유·진한 크림 |
| `syrup_vanilla` | `#F5D69796` | 바닐라·옅은 꿀색 |
| `syrup_caramel` | `#C47A32DC` | 카라멜·앰버 |
| `syrup_hazelnut` | `#A56B3ACB` | 헤이즐넛·견과 갈색 |
| `syrup_chocolate` | `#4C2C25F5` | 초콜릿·짙은 갈색 |
| `syrup_blue` | `#268FCAD0` | 블루 시럽·선명한 청색 |
| `cheong_strawberry` | `#CB3F52EB` | 딸기청·붉은 분홍 |
| `cheong_grapefruit` | `#EF8655DC` | 자몽청·코랄 |
| `cheong_yuja` | `#EFC24BD9` | 유자청·황금색 |
| `cheong_lemon` | `#F3E25AD9` | 레몬청·밝은 레몬 노랑 (2026-11-18 추가) |
| `tea_chamomile` | `#E5BD57B8` | 캐모마일·우린 물 전체에 적용 |
| `tea_earlgrey` | `#AD682ED4` | 얼그레이·우린 물 전체에 적용 |
| `smoothie_strawberry` | `#ED8D9AFF` | 딸기 스무디·불투명 분홍 |
| `smoothie_mango` | `#FFC656FF` | 망고 스무디·불투명 노랑 |
| `smoothie_hallabong` | `#FFA23FFF` | 한라봉 스무디·불투명 주황 |
| `smoothie_melon` | `#B8D59AFF` | 멜론 스무디·불투명 연두 |
| `smoothie_cookie` | `#D6C8B6FF` | 쿠키 스무디·불투명 베이지 |

## 10. 시간대 조명 (2026-11-19)

카페 맵의 URP 2D Global Light 색·강도 **제안**이다. 색은 sRGB `#RRGGBB`이며, 실내 전체에 곱해지므로 옅은 크림에서 살구색까지 제한해 바닥·가구·캐릭터의 구분을 유지한다. 현재 씬의 흰색·강도 1 설정은 이번 작업에서 변경하지 않았다.

| 시간대 | Global Light 색 | 강도 | 의도 |
|---|---|---|---|
| 아침 09:00~12:00 | `#FFF5DF` | 1.08 | 밝고 따뜻한 햇빛, 선명한 하늘과 대비 |
| 낮 12:00~15:00 | `#FFFBF3` | 1.00 | 거의 중성인 부드러운 크림빛 |
| 노을 시작 15시 직후 | `#FFE7D2` | 0.98 | 약한 살구빛으로 전환 |
| 노을 끝 18:00 | `#FFD0B8` | 0.86 | 가장 짙은 따뜻한 노을, 명암 구분 유지 |

창문은 `Art/Sprites/Cafe/WindowHallMorning.png`, `WindowHallNoon.png`, `WindowHallSunset.png`를 사용한다. 모두 원본 `WindowHall.png`와 동일한 256×160 RGBA이며, 원본 창틀 RGBA·알파·나무와 구름의 픽셀 좌표를 유지하고 하늘·구름·나무의 색만 바꿨다. 낮은 원본과 픽셀이 같다. 노을 하늘은 도트 스타일을 유지하는 단계식 보라→분홍→주황 그라데이션이며, 해 대신 기존 구름 아래쪽에 금빛 가장자리를 넣었다.

실제 `Floor`, `WallPlain`, `Table`, `ChairLeft`, `StationEspresso`, `Booth`, `PlayerDown0` 스프라이트를 배치해 네 시간대를 육안 점검했다. 미리보기는 sRGB를 선형 RGB로 변환한 뒤 `스프라이트 × 조명색 × 강도`를 계산하고 다시 sRGB로 변환한 근사치다. 창문에도 같은 조명을 곱했다. 노을 시작의 창문은 낮 85% + 노을 15%, 노을 끝은 노을 100%로 합성한 검수용 예시이며 런타임 전환 비율을 확정하지 않는다. Unity 렌더링·색 공간·머티리얼에 따른 최종 모습은 에디터에서 확인한다. 상세 프롬프트와 검수 경로는 [생성 기록](../Assets/_Project/Art/Sprites/Cafe/Generation.md)의 2026-11-19 절에 있다.

### 구간 테마 조명 (2026-12-17, ADR-0083)

회사 구간은 조금 차갑고 중성적인 사무실 빛, 전장 구간은 흙먼지가 낀 노란 빛이다. 값은 `CafeSceneBuilder` 의 `OfficeDaylight`·`BattleDaylight`.

| 구간 | 아침 | 낮 | 노을 시작 | 노을 끝 |
|---|---|---|---|---|
| 회사 (DAY 6~10) | `#F2F5FF` 0.99 | `#F7F9FF` 0.96 | `#FBE6DA` 0.92 | `#EBCAC4` 0.82 |
| 전장 (DAY 11~15) | `#FFF2D2` 1.04 | `#FFF6E0` 1.00 | `#FFDFBC` 0.96 | `#FFBE98` 0.84 |

## 11. 캐릭터 디자인 (2026-11-19)

- **주인공**: 엔딩 일러스트(`Art/UI/Ending/Ending04.png` 등)의 주인공으로 통일한다. 긴 웨이브 진갈색 머리, 반묶음 + 크림색 큰 리본, 크림 블라우스, 올리브 그린 앞치마 원피스. 대화창 초상화(`Art/Story/Portraits`), 인게임 스프라이트(`Art/Sprites/Player`), 엔딩 그림이 같은 인물로 보여야 한다.
- **손님 4종**: 컨셉(직장인 남자, 대학생 여자, 할머니, 안경 쓴 곱슬머리 남자)은 유지하고, 예쁘고 매력 있는 얼굴로 그린다. 인게임 도트와 초상화의 머리·옷이 같아야 한다.
- **초상화 화풍**: 투명 배경이고 효과선·글자는 넣지 않는다.
  - 주인공 대화창 초상화: 디테일한 일러스트풍 도트(머리 결·옷 주름까지). 치비로 단순화한 버전은 "너무 캐주얼하다"는 사용자 피드백으로 쓰지 않는다 (2026-11-19).
  - 손님 초상화(포스기): 머리가 크고 몸이 짧은 치비 도트, 단순한 명암, 큰 눈.

## 12. 카페 맵 빈티지 레트로 (2026-12-07, ADR-0070)

- **팔레트**: 진한 호두나무 `#5D2608` `#90471B` `#B5652B`, 크림 `#FAEAC2` `#FCF0CA` `#F7DCA5`, 깊은 초록 타일 `#2F5D46` `#3E7A5A` `#5E9B78`, 버건디 가죽 `#6E1E24` `#8E2E33` `#B04A4A`, 황동 `#B8892E` `#E3B65A`, 칠판 `#2B3A33`.
- **타일**: 홀 바닥 밝은 캐러멜 헤링본 나무(`Floor`, 진한 가구와 구분되게 한 톤 밝게), 주방 바닥 크림·다크브라운 체크 64px(`FloorKitchen`), 홀 뒷벽 초록 세로 타일 + 호두나무 걸레받이·몰딩(`Wall` 아래 줄, `WallPlain` 위 줄), 주방 뒷벽 크림 서브웨이 타일 + 초록 띠(`WallKitchen` 아래 줄, `WallKitchenUpper` 위 줄), 벽 윗면 호두나무 들보(`WallTop`), 카운터 정면 호두나무 판넬 + 황동 띠(`Counter`).
- **가구**: 테이블·의자·부스·스툴·창가 바·픽업대는 진한 호두나무 + 버건디 가죽 + 황동. 칸막이는 나무 화분 상자 + 꽃(`PlanterSegment`).
- **장식** (`Art/Sprites/Cafe/Decor`, 충돌 없음): 홀 뒷벽 창문 4개 사이에 레트로 커피 포스터·칠판 메뉴('오늘의 커피')·식물 세밀화 액자·벽시계, 벽 위 덩굴(`VineTop`), 칸막이 덩굴(`VineHang`), 주방 벽 선반(`KitchenShelf`). 포스터·액자에는 글자를 넣지 않는다.
- **조명**: 펜던트(창가 바 위 4개, 부스 위 4개)와 벽등(뒷벽 양 끝 2개)은 `*Off`/`*On` 그림 짝 + URP 2D Point Light(색 `#FFC773` 계열). `DaylightCycle.lampsOnHour`(기본 16.5시) 전후 30분 동안 서서히 켜진다. 세기: 창가 펜던트 0.7, 부스 펜던트 0.65, 벽등 0.5. 펜던트는 96×224 그림(갓 약 66px)이다.
- **제빙기 빛**: 제빙기 창 앞에 파란 Point Light(반경 1.3, 세기 0.45)를 항상 켜 둔다.
- **작업 완료 말풍선** (`Art/Sprites/Cafe/WorkDone{Grind,Shot,Water,Blend,Dish}`, 96×96): 크림 말풍선 안에 끝난 작업 그림만 넣는다(체크 표시 없음). 분쇄 = 가루 담긴 포터필터, 샷 추출 = 샷잔, 정수기 = 물컵 + 물방울, 믹서기 = 블렌더 병, 식기 건조 = 반짝이는 접시. 여러 작업이 끝나면 나란히 띄우고, 뜰 때 톡 튀어나온 뒤 위아래로 천천히 흔들린다 (2026-12-09 사용자 요청).
- **창빛**: 창문 아래(y 11.4)에 반경 3.2 Point Light, 세기 0.35. Global Light 색을 따라가고 노을이 짙어질수록 약해진다.

## 13. 구간 테마 (2026-12-17, ADR-0083)

| 구간 | 컨셉 | 팔레트 |
|---|---|---|
| 회사 (DAY 6~10) | 회사 건물 1층의 사내 카페 | 중간 회색·쿨그레이·차콜(무광 블랙 금속) + 차분한 월넛, 포인트는 스틸 블루. 큰 면과 직선 위주로 모던하게 |
| 전장 (DAY 11~15) | 천막과 벙커에 차린 아늑한 야전 카페 (장난감 병정 느낌) | 올리브·카키·모래색·낡은 나무 + 쇠 회색, 포인트는 호박색 랜턴 |

- 테마 그림은 원본과 **파일 이름·캔버스 크기·바닥선이 같아야** 한다. 저장 위치는 원래 폴더 이름 + `Office`/`Battle`.
- 도트 굵기·외곽선·광원은 원본과 같다. 바닥과 벽은 캐릭터·기기가 잘 보이도록 대비를 낮춘다.
- 전장 구간에도 피·시체·겨눈 무기·실제 국기나 군 표식은 넣지 않는다.
