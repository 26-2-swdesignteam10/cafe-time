# 재료 작업 창 일러스트 (2026-11-12)

- 도구: OpenAI 내장 `image_gen.imagegen` 원화 생성·상태 편집. Python 3 / Pillow로 크롭, Lanczos 리샘플링, 공통 캔버스 정렬, 알파 정리, 생성 원화 마스킹, 프레임 분할·루프 경계 블렌딩, 검수 합성을 수행했다.
- 스타일 참조: `docs/ART_STYLE.md` 1장 기기 작업 창 예외, `../Water/Generation.md`의 **2026-11-12 일러스트 교체**, `../Water/Panel.png`, `../Water/HotZone.png`, `../Water/WaterStream0.png`~`WaterStream7.png`, `../DrinkRoom/BigCup*.png`.
- 부드러운 일러스트 / Bilinear 대상이다. 공통 재료는 크림, 세이지, 중립 스테인리스, 밝은 오크, 따뜻한 호박색 유리이며 조명은 왼쪽 위다. 투명 탄산수에만 옅은 청색을 사용했다.
- 공통 프롬프트: “Production Unity isolated sprite, premium soft painted 2D cafe illustration, clean charcoal contours, soft upper-left light, neutral brushed silver, warm cream, restrained sage accents, match Water machine and existing cups. Not pixel art or photo. True alpha background, no text, letters, digits, branding, hands or cup. Fully visible with padding.”
- 재료 이름, 무게, 제목, 안내 문구, 닫기 버튼은 에셋에 넣지 않았다. 병·팩·상자·꼬리표·LCD 라벨은 비어 있다. 미리보기의 이름·125 g·닫기는 임시 합성이며 납품 PNG에 포함되지 않는다.
- 새 ADR은 없다. 기존 기기 창 일러스트 예외와 ADR-0019(승인)의 제목 제거·큰 컵 방침을 따른다. `docs/ART_STYLE.md` 예외 목록에 하위 작업 창 `DrinkTools`를 명시했다.

### 파일별 프롬프트·후처리

아래 프롬프트는 공통 스타일에 추가한 개별 지시다. 원본과 최종 파일 대응은 이 문서 하단에 기록했다.

| 파일 | 개별 프롬프트 / 최종 후처리 | PNG 크기 |
|---|---|---|
| Panel.png | “Empty cafe workbench background, aspect 11:7. Match Water panel walnut rounded frame, narrow gold inset, warm greige wall, light oak counter. No tools, cups, scale, text, headings, buttons or decorations; upper right empty; opaque interior.” 2200×1400으로 리샘플링. 저울 발이 작업면에 놓이도록 내부 x42..2157에서 카운터 표면 y896..983을 y896..1095로 늘리고, 앞 나무턱 y984..1051을 y1096..1163으로, 아래 캐비닛 y1052..1359를 y1164..1359로 재배치했다. 외곽 프레임과 상단 벽은 보존하고 알파는 전체 255. | 2200×1400 |
| PumpBottle.png | “Neutral amber glass syrup pump bottle, blank cream label, chrome pump extended to RIGHT, extra long straight horizontal arm and downward outlet over empty space, body lower left, base visible, no liquid.” 원본 공통 경계를 크롭해 1000×800에 배치. 출구가 오른쪽 잔 위에 오도록 했다. 여러 맛과 연유에 공용으로 쓰는 중립 병이다. | 1000×800 |
| PumpBottlePressed.png | PumpBottle을 편집 대상으로 “Change ONLY chrome pump head and arm: press straight DOWN, retract exposed piston about 60%; body, label, cap, base, camera and canvas identical; no liquid or hands.” 원본과 같은 크롭·배율·좌표를 적용하고 원본 y360 아래 병 몸체를 정확히 교체 복사해 라벨·병이 전환 때 흔들리지 않게 했다. | 1000×800 |
| CheongJar.png | “Open glass fruit preserve jar, muted golden amber citrus preserve, blank cream label. Silver spoon standing in jar, handle toward upper right. Body lower left, base visible, no spare lid.” 동일 변환으로 병 바닥을 y792에 맞췄다. 딸기·자몽·유자 재료 이름과 실제 종류 구분은 코드가 맡으며 그림은 공용 청 병이다. | 1000×800 |
| CheongJarScoop.png | CheongJar을 편집 대상으로 “Preserve jar, blank label and base EXACTLY. Remove upright spoon; same silver spoon lifted horizontal above jar with preserve-filled bowl at far RIGHT, over transparent area. No hand, cup or falling syrup.” 두 상태의 원본 y540 아래는 같은 병 몸체를 사용했다. 숟가락만 최종 캔버스에서 오른쪽 60px 이동해 방울이 잔 안으로 떨어지게 했다. | 1000×800 |
| TeaBox.png | “Upright cream and sage tea bag box, blank broad label and subtle botanical leaf emblem. Open top reveals orderly individual paper tea packets, one protruding packet. No scattered separate objects, base visible.” 알파 경계를 크롭하고 공용 캔버스 왼쪽에 배치, 바닥 y792. 클릭 1회당 티백 1개를 넣는 동작용 정지 그림이다. | 1000×800 |
| MilkCarton.png | “Upright cream paper milk carton, muted sage bottom, small milk-drop emblem, BLANK label. Folded gable with uncapped open spout upper RIGHT. No cap elsewhere.” 비례 축소, 공용 캔버스, 바닥 y792. | 1000×800 |
| MilkCartonPour.png | MilkCarton을 참조해 “EXACT same carton, cream/sage, blank front and drop emblem. Lift and tilt CLOCKWISE about 100 degrees; open spout points DOWN-RIGHT at far right; body extends left. No hand, liquid, cup or floor.” 원본 0.60배로 축소하고 출구 하단 기준점 원본 (1115,552)을 공용 캔버스 (900,340)에 맞췄다. 정지 자세에서 들고 기울인 상태다. | 1000×800 |
| SodaBottle.png | “Upright transparent pale blue sparkling-water glass bottle, tiny interior bubbles, blank sage label, uncapped narrow neck, no separate cap. Full base visible.” 비례 축소, 공용 캔버스, 바닥 y792. | 1000×800 |
| SodaBottlePour.png | SodaBottle을 참조해 “EXACT same transparent bottle and blank sage label, tiny bubbles. Lift and tilt CLOCKWISE110 degrees: body across upper left, narrow neck to far RIGHT, mouth points DOWN-RIGHT. No stream, cup, hand, floor or text.” 원본 0.60배, 출구 하단 원본 (1284,532)을 공용 캔버스 (940,300)에 맞췄다. | 1000×800 |
| SyrupDrip0.png~SyrupDrip3.png | “Four-frame animation strip ONLY liquid on TRANSPARENCY, four equal columns. Delicate honey amber drops descending from center top to tiny bottom ripple: elongating drop, upper-third drop, lower-third drop, bottom splash. No machine, bottle, cup, background, labels or dividers.” 1448×1086 원본을 공통 4셀로 분할해 각각 72×192. 생성된 상단 헤이즈는 액체 부분만 남기는 좁은 마스크로 제거했다. 마지막 파문은 캔버스 하단에 정렬. 청에도 같이 쓰기 위해 중립적인 옅은 꿀색을 유지했다. | 각각 72×192, 4장 |
| MilkStream0.png~MilkStream7.png | “Eight-frame animation strip of WHITE MILK ONLY on transparent background, eight equal columns, 2048×768. Same slender creamy white continuous vertical thread from center TOP to tiny elliptical bottom ripple, ivory highlights travel down 1/8 cycle. No container, machine, cup, nozzle, steam, text or dividers.” 256px 폭 8셀로 분할, 72×192로 축소. 상단 출구 중심 x36, 하단 파문 공통 경계 정렬. 마지막 6·7위상에 첫 위상 25%·60%를 블렌딩해 루프 경계 완화. | 각각 72×192, 8장 |
| SodaStream0.png~SodaStream7.png | “Eight-frame animation strip of CLEAR SPARKLING WATER ONLY on transparency. Same slender pale blue transparent thread from center TOP to tiny bottom ripple; small bubbles and white glints travel down 1/8 cycle, seamless loop. No machine, bottle, cup, nozzle, steam, text or dividers.” 1774×887 원본을 8등분, 우유와 같은 72×192·상단 중심·하단 파문 규칙 및 6·7위상 블렌딩 적용. | 각각 72×192, 8장 |
| TeaBagInCupCeramic.png | BigCupCeramic을 위치 참조로 “OVERLAY ONLY: cream tea string starts inside cup, curves to rear rim, drapes over RIGHT rim and down to small blank cream/sage paper tag outside. No cup, saucer, liquid or tea bag body, actual transparent background.” 줄+꼬리표 원화 경계를 컵 원본 (238,279)~(418,446)에 배치. | 512×640 |
| TeaBagInCupPlastic.png | BigCupPlastic을 위치 참조로 같은 지시, 플라스틱의 높은 입구에 맞게 “inside (236,300), back rim (291,186), right rim (402,260), external tag near (407,340).” 원화 경계를 (236,186)~(422,365)에 맞춰 별도 정렬. | 512×640 |
| WeightPlate.png | “Small front-facing cafe digital scale, broad flat brushed silver platform, low warm grey body, sage-grey BLANK LCD centered front, subtle oak side trim, no digits, markings or buttons. Same elevated perspective as cups, transparent.” 경계 크롭, 비례 축소해 800×280에 중앙 배치. 패널에 저울이 없으므로 이 그림을 컵 뒤에 놓는다. | 800×280 |

- 모든 투명 PNG는 생성 헤이즈 중 알파 12 미만을 제거하고 완전 투명 픽셀 RGB도 0으로 정리했다. 부드러운 반투명 외곽과 유리의 투과감은 보존했다.
- 정수기를 스타일 참조한 첫 액체 시트 3종은 정수기 몸체까지 생성되어 폐기했다. 최종 액체 시트는 액체만 지시해 재생성했다. 폐기 원화를 Assets에 넣지 않았다.
- 도구 캔버스는 모두 **1000×800**, 표시 **500×400**이다. 긴 펌프·숟가락의 출구가 잔 위에 닿도록 투명 오른쪽 공간을 포함한다. 정지 상태 5종과 펌프 눌림·청 뜨기 상태의 병 바닥은 모두 **원본 y792**, 아래 여백 **8px**이다. 우유·탄산수 따르기 상태는 들어 올린 자세이므로 바닥에서 떨어진다. 같은 재료의 재질·문양·캔버스는 유지된다.

### 배치 (2026-11-12)

1100×700 창의 **왼쪽 위 (0,0) 기준 화면 px**. x/y는 PNG 전체 캔버스 표시 영역의 왼쪽 위, w/h는 표시 크기다. 코드·씬에는 적용하지 않았다. 컵 종류에 따라 줄기 **높이만** 바꾼다.

| 요소 | x | y | w | h | 접점 / 용도 |
|---|---:|---:|---:|---:|---|
| Panel | 0 | 0 | 1100 | 700 | 원본의 0.5배 |
| Tool | 260 | 84 | 500 | 400 | 9개 도구 공용, 정지 바닥 84+792×0.5=480 |
| ToolHit | 260 | 84 | 500 | 400 | Tool과 같음, 별도 확대 없음 |
| Cup | 616 | 164 | 256 | 320 | BigCup 원본 0.5배, 바닥 164+632×0.5=480 |
| TeaBag | 616 | 164 | 256 | 320 | Cup과 완전히 동일; HOT/ICE 맞는 덧그림 선택 |
| WeightPlate | 594 | 445 | 300 | 105 | 컵보다 먼저 그림; 컵 바닥 y480이 상판 위에 닿음 |
| Stream_Pump | 710 | 180 | 36 | 160 | 눌림 출구 (728,180) → HOT 내부 (728,340) |
| Stream_Cheong | 687 | 234 | 36 | 106 | 숟가락 아래 (705,234) → HOT 내부 (705,340) |
| Stream_Milk | 692 | 254 | 36 | 47 | 팩 입구 아래 (710,254) → ICE 내부 (710,301) |
| Stream_Soda | 712 | 234 | 36 | 67 | 병 입구 아래 (730,234) → ICE 내부 (730,301) |
| Name | 260 | 40 | 220 | 38 | 중심 (370,59), TMP 재료 이름 |
| Weight | 690 | 508 | 108 | 22 | 중심 (744,519), TMP 무게; 미리보기 Galmuri11 20px |
| Close 예약 | 1000 | 36 | 64 | 64 | 기존 닫기 버튼을 코드에서 표시, 본 에셋에 없음 |

- HOT 표면 도착 y340, ICE 표면 도착 y301을 기준으로 한다. **ICE의 펌프 h121 / 청 h67**, **HOT의 우유 h86 / 탄산수 h106**으로 표시하면 된다. x/y/w는 표와 같다. 빈 컵·수면이 다른 BigCup 상태에서는 내부에서 끝나도록 높이를 조정한다.
- 레이어: Panel → WeightPlate → Tool → Cup → Stream → TeaBag → Name/Weight → Close. 도구의 오른쪽 투명 영역이 Cup과 겹치는 것은 의도한 배치이며, 출구와 액체만 잔 위에 온다.
- SyrupDrip은 0→1→2→3으로 1회 재생, 프레임당 약 0.08초(총 0.32초) 후 숨김을 미리보기 권장값으로 둔다. 마지막 파문 다음 클릭 때 0으로 돌아간다.
- MilkStream/SodaStream은 0→1→…→7→0, 프레임당 0.1초(10fps) 권장. 누르는 동안만 보이고 놓으면 숨긴다. 이는 검수용 애니메이션 제안이며 게임 수치나 코드 설정을 변경한 것은 아니다.
- 모든 사각형이 창 안에 있고 Close 예약 영역과 교차하지 않는다. 컵 하단의 4px 투명 여백과 도구 하단의 4px 표시 여백은 접촉선 계산에서 제외했다.

### 미리보기·검수·Unity 적용

- Assets 밖 작업·미리보기 폴더: `C:/Users/k9425/AppData/Local/Temp/claude/bd37fc10698b196c/fec95591-d3a3-47b1-89d7-0c4e1896d871/scratchpad/drinktools-20261112/`.
- 요청한 1100×700 PNG 4장: `PumpMoment.png`(눌린 펌프+방울), `TeaInCup.png`(HOT 티백 덧그림), `MilkPouring.png`, `SodaPouring.png`. `PreviewFour.png`는 4장 축소 모음이다.
- 추가 확인: `CheongCheck.png`, `TeaPlasticCheck.png`, `ToolsContact.png`, `StreamsContact.png`, `StreamsLoop.gif`, `Validation.json`. 전체 도구의 여백·바닥선, 두 컵 입구와 꼬리표, 출구와 액체, 저울 접촉, LCD 글자 영역을 눈으로 확인했다.
- 33장 PNG의 RGBA/크기/투명 모서리, 정지 도구 공통 y792, 컵 바닥 y632, 패널 알파 255, 참조 Water PNG와 BigCup PNG 21장 원본 해시 보존을 검사했다. 새 그림에는 글자가 없다.
- Unity **6000.6.4f1**로 돌아가 임포트한다. `.meta`는 Unity가 생성하도록 둔다. Sprite (2D and UI) / Single / **Bilinear** / Mip Maps 끔 / Alpha Is Transparency 켬. Panel은 Max Size **4096**, 나머지는 **2048**. Sprite Mesh는 Full Rect 권장(공통 투명 캔버스 좌표 유지).
- 위 표대로 연결한 뒤 HOT/ICE 컵을 각각 확인하고, 펌프·청은 클릭 순간만 상태/방울 표시, 우유·탄산수는 누르는 동안만 따르기/줄기 표시, 티백은 넣은 뒤 컵 종류에 맞는 덧그림 표시를 Play에서 확인한다.
- 본 작업은 `.meta`, `.cs`, `.unity`, `.prefab`, `.asset`을 생성·수정하지 않았다. 폴더와 PNG 임포트, 배치 연결은 Unity에서 별도로 수행해야 한다. 저장소 검사는 추적 파일 기준이므로 아직 미추적 상태인 새 PNG의 `.meta` 동반 여부는 검사 대상이 아니며 임포트 후 확인해야 한다.

### 선택한 생성 원본

원본 폴더: `C:/Users/k9425/.codex/generated_images/01a1ce75-1606-78b0-9e70-2c07962f1ce2/`. 원본은 보존하고 프로젝트에 후처리 결과를 복사했다.

| 최종 파일 / 시트 | 선택한 원본 |
|---|---|
| Panel | `exec-c95e8f88-6472-494a-a703-3c1e800e866c.png` |
| PumpBottle | `exec-043e4da4-65f1-4471-87ca-71f533814cb2.png` |
| PumpBottlePressed | `exec-4cba5c40-17f7-4b94-9c1f-1415d6dd7709.png` |
| TeaBox | `exec-bcfac466-39d2-4386-8ad6-3acab156e174.png` |
| CheongJar | `exec-86badee0-e2a5-416f-833d-cc6cf1a0088e.png` |
| CheongJarScoop | `exec-268ce73d-8d4b-40de-8945-34d2cfbc925c.png` |
| MilkCarton | `exec-e204d3bc-a9af-4189-87a2-133e48685b52.png` |
| SodaBottle | `exec-dd5ea5b4-34d1-433a-b211-65c60f7dcf74.png` |
| SyrupDripSheet | `exec-625927dd-4630-43f5-9616-f72ae5d13ab8.png` |
| MilkStreamSheet | `exec-3c49241f-20df-4aa9-bc7f-b6b5b47a9a97.png` |
| SodaStreamSheet | `exec-48838e84-595e-4fe0-86a7-4c0388095ad0.png` |
| MilkCartonPour | `exec-075d3b16-e8cb-4ba9-8c21-46ec89cebc19.png` |
| TeaBagInCupCeramic | `exec-b6580da4-334d-4bd8-b0b4-9c8781ca3101.png` |
| TeaBagInCupPlastic | `exec-169ecab1-a4f0-463c-ac51-dc84662e5288.png` |
| WeightPlate | `exec-2682ccbe-1d19-47ef-846c-803aa4fe6d6a.png` |
| SodaBottlePour | `exec-18fb2523-dd08-4c0c-a20d-5a6c7cc24b73.png` |


### 배치 2차 (2026-11-12)

이번 추가분은 청 숟가락·티백 끌기와 1회 담그기 **그림만** 제공한다. 기존 PNG와 코드·씬·프리팹·에셋·.meta는 수정하지 않았다. 새 ADR은 없다. 사용자 지정 동작을 그리기 위한 배치이며 코드의 동작 변경은 이 작업에 포함하지 않는다.

모든 좌표는 창 **1100×700, 왼쪽 위 기준 px**, 이미지의 투명 여백을 포함한다. 창 전체 1.3배 표시 시 1430×910이 되며, 아래 좌표·크기·잡는 점을 부모 변환과 함께 1.3배 적용한다. PNG 원본을 확대 저장하지 않는다. 기존 `TeaBag` 배치 행은 **잔에 남는 TeaBagInCup 덧그림**이고, 아래 `TeaBag`은 **마우스로 끄는 독립 티백**이다.

| 요소 | x | y | w | h | 잡는 점 / 용도 |
|---|---:|---:|---:|---:|---|
| CheongJarOpen | 260 | 84 | 500 | 400 | CheongJar와 같은 1000×800 원본·같은 위치, 병 바닥 y480 |
| CheongGrab | 446 | 104 | 56 | 86 | 기존 CheongJar의 위쪽 은색 손잡이; 창 기준 추천 시작점 (474,142) |
| TeaGrab | 378 | 188 | 98 | 72 | TeaBox 앞쪽으로 올라온 개별 티백 포장 부근; 시작점 (427,224) |
| SpoonFull | 마우스 x−22 | 마우스 y−40 | 320 | 80 | 표시 이미지 왼쪽 위 기준 잡는 점 **(22,40)**; 원본 (44,80) |
| TeaBag | 마우스 x−112 | 마우스 y−71 | 128 | 160 | 꼬리표의 잡는 점 **(112,71)**; 원본 (224,142) |
| SpoonPour | 428 | 78 | 320 | 160 | 끝의 청 접점 약 (732,231), 컵 입구 안쪽으로 수직 낙하 |
| SyrupDrip HOT | 714 | 231 | 36 | 109 | 줄기 중심 x732, 하단 (732,340) |
| SyrupDrip ICE | 714 | 231 | 36 | 70 | 줄기 중심 x732, 하단 (732,301) |
| TeaSteep HOT | 616 | 164 | 256 | 320 | Cup과 정확히 같은 영역; TeaSteepCeramic0~7 |
| TeaSteep ICE | 616 | 164 | 256 | 320 | Cup과 정확히 같은 영역; TeaSteepPlastic0~7 |
| TeaBagInCup 최종 | 616 | 164 | 256 | 320 | 기존 Ceramic/Plastic 덧그림으로 교체 |

- 끌기 그림은 잡는 점이 마우스에 놓이게 한다. 1.3배 실제 화면에서 SpoonFull은 416×104, 잡는 점 (28.6,52), TeaBag은 166.4×208, 잡는 점 (145.6,92.3)이다. 마우스 좌표를 창 로컬 좌표로 변환했다면 표의 원래 값을 사용한다.
- 청 붓기 레이어: Panel → WeightPlate → CheongJarOpen → Cup → SpoonPour → SyrupDrip. 숟가락이 돌아오면 기존 CheongJar로 복귀한다. 기존 `CheongJarScoop`은 이번 끌기/붓기 그림에 사용하지 않는다.
- 담그기 레이어: Panel → WeightPlate → TeaBox → **BigCup*Water** → **TeaSteep***. TeaSteep에 줄·꼬리표가 들어 있으므로 재생 중 TeaBagInCup을 중복 표시하지 않는다.
- TeaSteep은 **0→1→…→7, 프레임당 0.125초, 총 약 1초, 루프 없음**을 미리보기 기준으로 삼았다. 종료 시 아래를 **BigCup*Mixing**으로 바꾸고 TeaSteep을 숨긴 다음 기존 **TeaBagInCup***만 올린다. 마지막 프레임의 색은 Mixing 원본에서 가져와 연결했다. 이는 아트 재생 안내이며 코드·GameBalance를 변경한 값이 아니다.

### 2차 도구·참조·파일별 프롬프트

- 도구: OpenAI 내장 `image_gen.imagegen` (투명 배경 원화 생성 및 편집), Python 3 / Pillow (마스크, 원본 픽셀 복원, Lanczos 비례 축소·정렬, 액체 영역 제한, 확산·파문 위상 정리, 합성 검수).
- 참조: `CheongJar.png`, `CheongJarScoop.png`(숟가락에 가렸던 병 입구 복원용), `TeaBox.png`, `TeaBagInCupCeramic.png`, `TeaBagInCupPlastic.png`, `../DrinkRoom/BigCupCeramicWater.png`, `BigCupPlasticWater.png`, `BigCupCeramicMixing.png`, `BigCupPlasticMixing.png`. 토스트는 CafeHud/Generation.md에 별도 기록한다.
- 공통 스타일: “Production Unity isolated sprite, premium soft painted 2D cafe illustration, clean contours, soft upper-left light, neutral brushed silver, warm cream, restrained sage accents, match existing tools and cups. Not pixel art or photo. True alpha background, fully visible with padding, no text, hands or background.”

| 파일 | 생성 프롬프트 / 후처리 | 원본 크기 |
|---|---|---|
| CheongJarOpen.png | 편집 지시: “Remove ONLY the upright metal spoon entirely including its immersed bowl, reconstruct exposed amber fruit preserve surface and back rim. Keep jar, preserve, blank cream sage label, contours, perspective, lighting, position and size EXACTLY unchanged; open lid state, no lid or spare objects; same 1000×800 canvas.” 생성본의 입구 재질·경계가 미세하게 달라 **생성본은 채택하지 않았다**. 최종은 기존 CheongJar를 보존하고 CheongJarScoop에서 동일 위치의 숟가락 없는 입구만 가져와 원본 숟가락 가림 영역에 마스킹했다. y270 위 손잡이는 투명화했다. y358 아래 병 전체는 원본과 픽셀 단위 동일하다. | 1000×800 |
| SpoonFull.png | “ONE long silver teaspoon horizontal, handle tip at LEFT, oval filled bowl at RIGHT, slightly above view. Generous orange amber glossy fruit preserve mound with pale gold pulp chunks, neutral for strawberry grapefruit yuzu. Same rounded broad handle end, sage inset and brushed silver as jar. No falling liquid, jar, cup, hand or text.” 알파 경계 크롭 후 종횡비 유지, 여백 12px 이상으로 배치. | 640×160 |
| SpoonPour.png | SpoonFull 생성 원화를 편집 대상으로: “EXACT same silver spoon, rounded handle with sage inset and orange amber chunky preserve. Tilt clockwise about 25 degrees, handle upper LEFT, bowl lower RIGHT; glossy short tongue of preserve over LOWER RIGHT lip, pointing down. Leave long falling thread for separate game effect. Entire utensil visible, no cup, jar, hand or backdrop.” 비례 축소, 640×320 공통 캔버스에 중앙 정렬. 낙하 끝에 기존 SyrupDrip을 연결한다. | 640×320 |
| TeaBag.png | “ONE loose tea bag ONLY: beige translucent fine mesh rectangular pouch filled with dark brown tea leaves, crimped sealed top; thin warm cream string curves upward-right to small blank cream/sage paper tag. Pouch lower left, tag upper right. Match reference TeaBagInCup string and blank tag design. No tea box, envelope, text, print, cup, hands or ground shadow.” 비례 축소, 256×320에 정렬, 투명 바깥 RGB 정리. | 256×320 |
| TeaSteepCeramic0~7.png | 아래 HOT 공통 위치 프롬프트 + 프레임별 위상. 원화의 액체 세부를 정렬·추출하고, 수면 마스크 안에서 파문과 Mixing색 확산을 합성했다. 주머니는 TeaBag의 동일 망 원화를 48×60으로 잘라 하강·투명도 변화로 통일했다. | 각 512×640, 8장 |
| TeaSteepPlastic0~7.png | 아래 ICE 공통 위치 프롬프트 + 같은 위상. 컵 아래로 보이는 찻물 확산도 포함한다. 플라스틱 외벽·테두리를 새로 그리지 않고 기존 Mixing의 액체색을 내부 영역에만 제한했다. | 각 512×640, 8장 |

HOT 공통 위치 프롬프트: “Production Unity soft painted cafe animation OVERLAY ONLY, 512×640 transparent canvas. Frame {i}/7 in one-shot tea steep animation. {phase}. Reference Water for registration ONLY; do NOT draw ceramic cup, handle, saucer or steam. Water surface ellipse center (245,354), radii (126,45), exactly inside reference cup. Effects confined to surface ellipse. Pouch center around (240,321 at contact, then descending), width48 height65. Copy existing cream string and blank tag positions: submerged end (240,365), arch (307,281), right drape (394,340), tag bbox (370,400,417,445). Mixing reference for final subdued tan golden amber color, not saturated orange. True alpha, no cup, text or backdrop.”

ICE 공통 위치 프롬프트: “Production Unity premium soft painted cafe animation OVERLAY ONLY, 512×640 transparent canvas. Frame {i}/7 one-shot tea dipping. {phase}. Reference Water for registration ONLY; OMIT entire cup, rim, plastic walls and bottom. Isolated effects within water surface ellipse center (253,280), radii (145,30). Pouch48×65 near (240,245 at contact, then descending). Amber cloud inside liquid; subdued tan amber from Mixing. Exact string/tag placement: submerged end (237,305), rear arch (315,188), right drape (406,268), sage cream tag (390,326) to (421,365). True alpha, transparent outside liquid and string/tag; no background or text.”

HOT 8장·ICE 8장 각각을 별도 생성 호출로 만들었다.

| 프레임 (두 종류 공통) | 개별 phase 프롬프트 / 최종 위상 |
|---|---|
| 0 | “Tea pouch just touching water, tiny contact ring, no amber yet.” 접촉, 망 주머니 선명, 맑은 물 |
| 1 | “Pouch dips halfway, two tiny upward water droplets, tight ripple, faint amber starts.” 하강 시작·좁은 파문·옅은 확산 |
| 2 | “Pouch sinks, small expanding elliptical ripple, small amber curl.” 주머니가 흐려지고 파문 확대 |
| 3 | “Submerged pouch visible under water, larger gentle concentric ripples, amber cloud spreads halfway.” 수면 중앙에 호박색 확산 |
| 4 | “Submerged pouch faint, broad fading ripples, amber diffuses to three quarters.” 확산 범위 확대, 망은 희미해짐 |
| 5 | “Pouch barely visible, very faint ring, amber almost evenly spread.” 찻물 대부분 채움, 파문 감쇠 |
| 6 | “Pouch nearly invisible, no splash, last faint ring, settled amber surface.” 종료 직전, 약한 잔물결 |
| 7 | “Settled clear amber tea, no pouch visible, no ripples, match Mixing liquid exactly.” 기존 Mixing 액체색, 기존 줄·꼬리표와 정확히 동일 |

후처리 상세: 생성 원화의 컵·수면 크기 편차 때문에 원화를 그대로 축소하지 않았다. 가장 넓은 액체 행의 알파 경계로 원화의 수면을 찾아 각 컵의 내부 수면에 정렬하고, 국소 명도 차에서 액체 세부를 추출했다. 생성된 주머니·줄의 잔상이 남지 않도록 중앙·꼬리표 영역 및 확장하는 타원 파문 띠 밖을 마스킹했다. 같은 망 주머니가 0~6에서 아래로 이동하며 사라지고, 찻물은 접점에서 방사형으로 넓어져 7에서 Mixing 원본색으로 끝난다. 0~2의 컵 안쪽 줄 끝만 주머니에 연결되도록 조정하고 **컵 테두리에 걸린 부분·꼬리표는 모든 프레임에서 기존 픽셀을 보존**했다. 3~7은 기존 TeaBagInCup 전체를 그대로 합성했다. 외부 투명 픽셀은 RGBA=(0,0,0,0), 부드러운 알파 경계 보존. 컵·손잡이·받침·김은 최종 덧그림에 없다.

### 2차 미리보기·검수·Unity 적용

- Assets 밖 작업·미리보기: `C:/Users/k9425/AppData/Local/Temp/claude/bd37fc10698b196c/fec95591-d3a3-47b1-89d7-0c4e1896d871/scratchpad/drinktools-phase2/`.
- 1100×700 합성 12장: `SpoonDraggingHot.png`, `SpoonDraggingIce.png`, `SpoonPouringHot.png`, `SpoonPouringIce.png`, `TeaDraggingHot.png`, `TeaDraggingIce.png`, `TeaSteepHot0.png`, `TeaSteepHot3.png`, `TeaSteepHot7.png`, `TeaSteepIce0.png`, `TeaSteepIce3.png`, `TeaSteepIce7.png`. `PreviewAll.png`는 12장 모음이다.
- `TeaSteepHotContact.png`, `TeaSteepIceContact.png`: 각 8프레임 접촉표. `TeaSteepHotOnce.gif`, `TeaSteepIceOnce.gif`: 루프 없이 1회 재생한 뒤 기존 Mixing+TeaBagInCup 종료 상태를 표시한다. 미리보기 배경·컵은 검수 합성에만 존재한다.
- `OriginalHashes.json`, `Validation.json`에 기존 PNG 해시 보존·새 파일 크기/RGBA·투명 경계·줄/꼬리표 정렬 검증을 남겼다. 토스트는 `ToastWaterFirst2x.png`에서 물 / 을 / 공백 / 먼 / 저 / 공백 / 받 / 아 / 공백 / 주 / 세 / 요 / . 를 눈으로 확인했다.
- Unity **6000.6.4f1**에서 임포트하여 .meta가 자동 생성되게 한다. DrinkTools 추가 PNG: Sprite(2D and UI), Single, **Bilinear**, Mip Maps 끔, Alpha Is Transparency 켬, Max Size2048, Mesh Full Rect 권장. 공통 512×640 덧그림은 투명 여백을 잘라 배치하지 않는다.
- 연결 후 HOT/ICE 각각 숟가락 잡기→병 전환→컵 안/밖 놓기→돌아오기, 물 있는 컵의 티백 0~7→Mixing+기존 덧그림 전환, 빈 컵의 “물을 먼저 받아 주세요.” 토스트를 Play에서 확인한다. 창 전체 1.3배와 마우스 잡는 점도 함께 확인한다. 이 작업에서는 Unity 실행·코드 연결은 하지 않았다.

### 2차 생성 원본 대응

원본 폴더: `C:/Users/k9425/.codex/generated_images/01a1ceb5-1e0c-7031-92cd-2a8d521c4cfc/`. 원화는 보존하고 최종 마스킹·정렬 결과만 Assets에 저장했다. 마지막 프레임은 생성 원화보다 기존 Mixing과의 정확한 연결을 우선해 Mixing의 액체 픽셀과 기존 덧그림을 사용했다.

| 파일 | 생성 원본 |
|---|---|
| CheongJarOpen 편집 시안 (미채택) | exec-db0097be-9817-406f-bc32-11c9f50e9996.png |
| SpoonFull | exec-11a39081-7ff1-41fa-a6ca-67b5e48f625f.png |
| SpoonPour | exec-e59a0e8e-559b-425e-ae85-4fd11c005b06.png |
| TeaBag | exec-eb03079b-fc85-4c2c-af47-dd1450b0b00a.png |
| TeaSteepCeramic0 | exec-f0fa874e-26e6-4f92-9c09-0cb649750d66.png |
| TeaSteepCeramic1 | exec-16766043-c4b8-40db-8e21-f894f72855bf.png |
| TeaSteepCeramic2 | exec-8d80e0c6-5f0d-47d7-af87-89844992091a.png |
| TeaSteepCeramic3 | exec-fc453b2e-9ab3-4841-a4fd-92f378bb5565.png |
| TeaSteepCeramic4 | exec-31aeb0cb-48bb-4398-b8ad-27d68da67915.png |
| TeaSteepCeramic5 | exec-889b7b15-2253-4470-a9eb-5fefd3d79339.png |
| TeaSteepCeramic6 | exec-08d66a1d-d389-4d3a-9211-da678e17a67c.png |
| TeaSteepCeramic7 | exec-8596070c-e697-4ff7-95bc-e81d9a6d38fa.png |
| TeaSteepPlastic0 | exec-c945f2da-4dda-49cd-8182-bc33370dece2.png |
| TeaSteepPlastic1 | exec-fda85e62-a4c9-458f-9eb3-ad41db57c3a1.png |
| TeaSteepPlastic2 | exec-24ae2f7c-3029-4b10-a647-2e2938bf771a.png |
| TeaSteepPlastic3 | exec-defa171d-4e81-44f6-b2ba-0678a762aed6.png |
| TeaSteepPlastic4 | exec-f449c1d5-f624-4f1a-a062-1e4e7bd79b5d.png |
| TeaSteepPlastic5 | exec-23b8e8a2-971d-45c3-96a9-68a8901c57c9.png |
| TeaSteepPlastic6 | exec-da76714b-9cea-4819-a0c9-b986e03c76db.png |
| TeaSteepPlastic7 | exec-0774f786-e769-44d7-8b3f-b80d400ae9a5.png |

## 재료별 전용 도구 변형 (2026-11-17)

- 도구: OpenAI 내장 `image_gen.imagegen`으로 기존 도구 편집 원화·재료별 라벨 삽화·분말 낙하 시트를 생성했다. Python 3 / Pillow로 내용물 마스킹, 색상 조정, 생성 원화 내부 합성, Jua 조판, 상태 간 정렬, 알파 복원 및 차이 겹침 검수를 수행했다.
- 스타일 참조: 이 폴더의 `PumpBottle.png`, `PumpBottlePressed.png`, `CheongJar.png`, `CheongJarOpen.png`, `SpoonFull.png`, `SpoonPour.png`, `TeaBox.png`, `SodaBottle.png`, `SodaBottlePour.png`, 기존 액체 프레임 및 `docs/ART_STYLE.md` 1·4·9장. 부드러운 일러스트 / Bilinear이며 도트 스타일이 아니다.
- **변형은 범용 그림과 같은 기하**다. 원본 캔버스·투명 여백을 유지하고, 대응 원본의 알파 채널을 바이트 단위로 복사했다. 펌프 금속 조작부, 숟가락 손잡이, 병·숟가락·출구 실루엣을 이동하거나 재생성해 교체하지 않았다. 변경 영역은 재료색·내용물·용기 재질·라벨이다. 말차 통의 금속 재질과 시나몬·딸기 내용물은 생성 편집 원화를 원본 내부 마스크에만 합성했다.
- 공통 원화 프롬프트: “Use case: precise-object-edit / illustration-story. Premium soft painted 2D cafe game illustration, fine warm charcoal contours, upper-left light, matching reference. Change ONLY ingredient contents / label artwork; preserve canvas, silhouette, utensil and outlet coordinates. True transparent background, fully visible with padding, no hands, no watermark, no checkerboard, no variable text.” 재료별 삽화는 개별 호출로 생성하고, 병·숟가락은 같은 원본에서 상태별로 합성했다.
- 고정 재료명만 `Art/Fonts/Jua-Regular.ttf`로 조판했다. 일반 시럽 / 바닐라 / 카라멜 / 헤이즐넛 / 초코 / 블루 시럽 / 연유 / 딸기청 / 자몽청 / 유자청 / 말차 / 시나몬 / 캐모마일 / 얼그레이 / 콜드브루 철자를 최종 미리보기에서 확인했다. 금액·수량·메뉴명은 없다.
- 기존 PNG 53개는 SHA-256이 모두 유지됐다. `.meta`, 코드, 씬, 프리팹, `.asset`은 이 작업에서 작성·수정하지 않았다. 새 ADR은 없다.

### 파일별 프롬프트·후처리 및 알파 IoU

IoU는 알파 > 0 영역의 교집합 픽셀 수 / 합집합 픽셀 수다. 아래 대응 변형 50개는 IoU뿐 아니라 알파 값 자체도 원본과 완전히 일치한다. 신규 낙하 그림 4개에는 비교할 범용 분말 원본이 없다.

| 파일 | 크기 | 원본 | 개별 프롬프트 / 후처리 | 알파 IoU |
|---|---|---|---|---:|
| PumpBottleSyrupPlain.png | 1000×800 | PumpBottle.png | 일반 시럽: 투명 연금색 #F5E6BB, 시럽 방울과 각설탕; 원본 액체 영역만 착색, 생성 삽화·한글 라벨 합성. Pressed는 같은 라벨·몸체. | 1.0000 |
| PumpBottleSyrupPlainPressed.png | 1000×800 | PumpBottlePressed.png | 일반 시럽: 투명 연금색 #F5E6BB, 시럽 방울과 각설탕; 원본 액체 영역만 착색, 생성 삽화·한글 라벨 합성. Pressed는 같은 라벨·몸체. | 1.0000 |
| PumpBottleSyrupVanilla.png | 1000×800 | PumpBottle.png | 바닐라: 옅은 꿀색 #F5D697, 바닐라꽃·꼬투리; 원본 액체 영역만 착색, 생성 삽화·한글 라벨 합성. Pressed는 같은 라벨·몸체. | 1.0000 |
| PumpBottleSyrupVanillaPressed.png | 1000×800 | PumpBottlePressed.png | 바닐라: 옅은 꿀색 #F5D697, 바닐라꽃·꼬투리; 원본 액체 영역만 착색, 생성 삽화·한글 라벨 합성. Pressed는 같은 라벨·몸체. | 1.0000 |
| PumpBottleSyrupCaramel.png | 1000×800 | PumpBottle.png | 카라멜: 앰버 #C47A32, 카라멜 조각; 원본 액체 영역만 착색, 생성 삽화·한글 라벨 합성. Pressed는 같은 라벨·몸체. | 1.0000 |
| PumpBottleSyrupCaramelPressed.png | 1000×800 | PumpBottlePressed.png | 카라멜: 앰버 #C47A32, 카라멜 조각; 원본 액체 영역만 착색, 생성 삽화·한글 라벨 합성. Pressed는 같은 라벨·몸체. | 1.0000 |
| PumpBottleSyrupHazelnut.png | 1000×800 | PumpBottle.png | 헤이즐넛: 견과 갈색 #A56B3A, 껍질·알맹이; 원본 액체 영역만 착색, 생성 삽화·한글 라벨 합성. Pressed는 같은 라벨·몸체. | 1.0000 |
| PumpBottleSyrupHazelnutPressed.png | 1000×800 | PumpBottlePressed.png | 헤이즐넛: 견과 갈색 #A56B3A, 껍질·알맹이; 원본 액체 영역만 착색, 생성 삽화·한글 라벨 합성. Pressed는 같은 라벨·몸체. | 1.0000 |
| PumpBottleSyrupChocolate.png | 1000×800 | PumpBottle.png | 초코: 진갈색 #4C2C25, 초콜릿·카카오; 원본 액체 영역만 착색, 생성 삽화·한글 라벨 합성. Pressed는 같은 라벨·몸체. | 1.0000 |
| PumpBottleSyrupChocolatePressed.png | 1000×800 | PumpBottlePressed.png | 초코: 진갈색 #4C2C25, 초콜릿·카카오; 원본 액체 영역만 착색, 생성 삽화·한글 라벨 합성. Pressed는 같은 라벨·몸체. | 1.0000 |
| PumpBottleSyrupBlue.png | 1000×800 | PumpBottle.png | 블루 시럽: 청색 #268FCA, 푸른 시럽 방울; 원본 액체 영역만 착색, 생성 삽화·한글 라벨 합성. Pressed는 같은 라벨·몸체. | 1.0000 |
| PumpBottleSyrupBluePressed.png | 1000×800 | PumpBottlePressed.png | 블루 시럽: 청색 #268FCA, 푸른 시럽 방울; 원본 액체 영역만 착색, 생성 삽화·한글 라벨 합성. Pressed는 같은 라벨·몸체. | 1.0000 |
| PumpBottleCondensedMilk.png | 1000×800 | PumpBottle.png | 연유: 불투명 크림색 #FFE2A8, 연유를 담은 작은 숟가락; 원본 액체 영역만 착색, 생성 삽화·한글 라벨 합성. Pressed는 같은 라벨·몸체. | 1.0000 |
| PumpBottleCondensedMilkPressed.png | 1000×800 | PumpBottlePressed.png | 연유: 불투명 크림색 #FFE2A8, 연유를 담은 작은 숟가락; 원본 액체 영역만 착색, 생성 삽화·한글 라벨 합성. Pressed는 같은 라벨·몸체. | 1.0000 |
| CheongJarCheongStrawberry.png | 1000×800 | CheongJar.png | 딸기청: #CB3F52 계열 붉은 딸기 조각·씨, 딸기 그림; 원본 입구·손잡이·바닥 보존, 생성 질감·라벨 합성. Open은 원본 숟가락 없는 상태. | 1.0000 |
| CheongJarCheongStrawberryOpen.png | 1000×800 | CheongJarOpen.png | 딸기청: #CB3F52 계열 붉은 딸기 조각·씨, 딸기 그림; 원본 입구·손잡이·바닥 보존, 생성 질감·라벨 합성. Open은 원본 숟가락 없는 상태. | 1.0000 |
| SpoonCheongStrawberryFull.png | 640×160 | SpoonFull.png | 딸기청: #CB3F52 계열 붉은 딸기 조각·씨, 딸기 그림; 원본 손잡이 보존, 내용물만 교체. Full은 수평, Pour는 원본 기울기·낙하 끝 유지. | 1.0000 |
| SpoonCheongStrawberryPour.png | 640×320 | SpoonPour.png | 딸기청: #CB3F52 계열 붉은 딸기 조각·씨, 딸기 그림; 원본 손잡이 보존, 내용물만 교체. Full은 수평, Pour는 원본 기울기·낙하 끝 유지. | 1.0000 |
| CheongJarCheongGrapefruit.png | 1000×800 | CheongJar.png | 자몽청: 코랄 #EF8655 과육, 자몽 단면 그림; 원본 입구·손잡이·바닥 보존, 생성 질감·라벨 합성. Open은 원본 숟가락 없는 상태. | 1.0000 |
| CheongJarCheongGrapefruitOpen.png | 1000×800 | CheongJarOpen.png | 자몽청: 코랄 #EF8655 과육, 자몽 단면 그림; 원본 입구·손잡이·바닥 보존, 생성 질감·라벨 합성. Open은 원본 숟가락 없는 상태. | 1.0000 |
| SpoonCheongGrapefruitFull.png | 640×160 | SpoonFull.png | 자몽청: 코랄 #EF8655 과육, 자몽 단면 그림; 원본 손잡이 보존, 내용물만 교체. Full은 수평, Pour는 원본 기울기·낙하 끝 유지. | 1.0000 |
| SpoonCheongGrapefruitPour.png | 640×320 | SpoonPour.png | 자몽청: 코랄 #EF8655 과육, 자몽 단면 그림; 원본 손잡이 보존, 내용물만 교체. Full은 수평, Pour는 원본 기울기·낙하 끝 유지. | 1.0000 |
| CheongJarCheongYuja.png | 1000×800 | CheongJar.png | 유자청: 황금 노랑 #EFC24B 과육·유자 채, 유자 그림; 원본 입구·손잡이·바닥 보존, 생성 질감·라벨 합성. Open은 원본 숟가락 없는 상태. | 1.0000 |
| CheongJarCheongYujaOpen.png | 1000×800 | CheongJarOpen.png | 유자청: 황금 노랑 #EFC24B 과육·유자 채, 유자 그림; 원본 입구·손잡이·바닥 보존, 생성 질감·라벨 합성. Open은 원본 숟가락 없는 상태. | 1.0000 |
| SpoonCheongYujaFull.png | 640×160 | SpoonFull.png | 유자청: 황금 노랑 #EFC24B 과육·유자 채, 유자 그림; 원본 손잡이 보존, 내용물만 교체. Full은 수평, Pour는 원본 기울기·낙하 끝 유지. | 1.0000 |
| SpoonCheongYujaPour.png | 640×320 | SpoonPour.png | 유자청: 황금 노랑 #EFC24B 과육·유자 채, 유자 그림; 원본 손잡이 보존, 내용물만 교체. Full은 수평, Pour는 원본 기울기·낙하 끝 유지. | 1.0000 |
| MatchaTin.png | 1000×800 | CheongJar.png | 말차: 녹색 미세 가루, 말차 가루·찻잎 그림; 원본 입구·손잡이·바닥 보존, 생성 질감·라벨 합성. Open은 원본 숟가락 없는 상태. | 1.0000 |
| MatchaTinOpen.png | 1000×800 | CheongJarOpen.png | 말차: 녹색 미세 가루, 말차 가루·찻잎 그림; 원본 입구·손잡이·바닥 보존, 생성 질감·라벨 합성. Open은 원본 숟가락 없는 상태. | 1.0000 |
| SpoonMatchaFull.png | 640×160 | SpoonFull.png | 말차: 녹색 미세 가루, 말차 가루·찻잎 그림; 원본 손잡이 보존, 내용물만 교체. Full은 수평, Pour는 원본 기울기·낙하 끝 유지. | 1.0000 |
| SpoonMatchaPour.png | 640×320 | SpoonPour.png | 말차: 녹색 미세 가루, 말차 가루·찻잎 그림; 원본 손잡이 보존, 내용물만 교체. Full은 수평, Pour는 원본 기울기·낙하 끝 유지. | 1.0000 |
| CinnamonJar.png | 1000×800 | CheongJar.png | 시나몬: 적갈색 미세 가루, 시나몬 스틱 그림; 원본 입구·손잡이·바닥 보존, 생성 질감·라벨 합성. Open은 원본 숟가락 없는 상태. | 1.0000 |
| CinnamonJarOpen.png | 1000×800 | CheongJarOpen.png | 시나몬: 적갈색 미세 가루, 시나몬 스틱 그림; 원본 입구·손잡이·바닥 보존, 생성 질감·라벨 합성. Open은 원본 숟가락 없는 상태. | 1.0000 |
| SpoonCinnamonFull.png | 640×160 | SpoonFull.png | 시나몬: 적갈색 미세 가루, 시나몬 스틱 그림; 원본 손잡이 보존, 내용물만 교체. Full은 수평, Pour는 원본 기울기·낙하 끝 유지. | 1.0000 |
| SpoonCinnamonPour.png | 640×320 | SpoonPour.png | 시나몬: 적갈색 미세 가루, 시나몬 스틱 그림; 원본 손잡이 보존, 내용물만 교체. Full은 수평, Pour는 원본 기울기·낙하 끝 유지. | 1.0000 |
| TeaBoxChamomile.png | 1000×800 | TeaBox.png | 캐모마일: 노란색 상자, 노란 꽃술·흰 꽃잎 그림; 상자 색·전면 및 티백 포장 삽화·고정 한글명만 변경. | 1.0000 |
| TeaBoxEarlgrey.png | 1000×800 | TeaBox.png | 얼그레이: 남색 상자, 베르가못 그림; 상자 색·전면 및 티백 포장 삽화·고정 한글명만 변경. | 1.0000 |
| ColdBrewBottle.png | 1000×800 | SodaBottle.png | 콜드브루: 진한 커피 갈색, 커피콩·잎 그림; 원본 병 착색·내부 기포 완화, 크림 라벨 합성; Pour 입구 좌표 고정. | 1.0000 |
| ColdBrewBottlePour.png | 1000×800 | SodaBottlePour.png | 콜드브루: 진한 커피 갈색, 커피콩·잎 그림; 원본 병 착색·내부 기포 완화, 크림 라벨 합성; Pour 입구 좌표 고정. | 1.0000 |
| ColdBrewStream0.png | 72×192 | SodaStream0.png | 대응 SodaStream과 같은 8프레임·알파·배치, RGB만 반투명 커피 갈색으로 변환. | 1.0000 |
| ColdBrewStream1.png | 72×192 | SodaStream1.png | 대응 SodaStream과 같은 8프레임·알파·배치, RGB만 반투명 커피 갈색으로 변환. | 1.0000 |
| ColdBrewStream2.png | 72×192 | SodaStream2.png | 대응 SodaStream과 같은 8프레임·알파·배치, RGB만 반투명 커피 갈색으로 변환. | 1.0000 |
| ColdBrewStream3.png | 72×192 | SodaStream3.png | 대응 SodaStream과 같은 8프레임·알파·배치, RGB만 반투명 커피 갈색으로 변환. | 1.0000 |
| ColdBrewStream4.png | 72×192 | SodaStream4.png | 대응 SodaStream과 같은 8프레임·알파·배치, RGB만 반투명 커피 갈색으로 변환. | 1.0000 |
| ColdBrewStream5.png | 72×192 | SodaStream5.png | 대응 SodaStream과 같은 8프레임·알파·배치, RGB만 반투명 커피 갈색으로 변환. | 1.0000 |
| ColdBrewStream6.png | 72×192 | SodaStream6.png | 대응 SodaStream과 같은 8프레임·알파·배치, RGB만 반투명 커피 갈색으로 변환. | 1.0000 |
| ColdBrewStream7.png | 72×192 | SodaStream7.png | 대응 SodaStream과 같은 8프레임·알파·배치, RGB만 반투명 커피 갈색으로 변환. | 1.0000 |
| SyrupDripNeutral0.png | 72×192 | SyrupDrip0.png | 대응 SyrupDrip의 모양·알파 보존, RGB #CDD0D1~#FFFFFF 회백색으로 중립화. 곱셈 착색용. | 1.0000 |
| SyrupDripNeutral1.png | 72×192 | SyrupDrip1.png | 대응 SyrupDrip의 모양·알파 보존, RGB #CDD0D1~#FFFFFF 회백색으로 중립화. 곱셈 착색용. | 1.0000 |
| SyrupDripNeutral2.png | 72×192 | SyrupDrip2.png | 대응 SyrupDrip의 모양·알파 보존, RGB #CDD0D1~#FFFFFF 회백색으로 중립화. 곱셈 착색용. | 1.0000 |
| SyrupDripNeutral3.png | 72×192 | SyrupDrip3.png | 대응 SyrupDrip의 모양·알파 보존, RGB #CDD0D1~#FFFFFF 회백색으로 중립화. 곱셈 착색용. | 1.0000 |
| PowderFall0.png | 72×192 | 신규 | 밝은 회백색 미세 분말 낙하 4프레임 시트에서 분할. 생성 헤이즈 제거 후 72×192 정렬; 0 시작, 1 낙하, 2 아래 도달, 3 작은 수면 퍼짐. 곱셈 착색용. | 해당 없음 |
| PowderFall1.png | 72×192 | 신규 | 밝은 회백색 미세 분말 낙하 4프레임 시트에서 분할. 생성 헤이즈 제거 후 72×192 정렬; 0 시작, 1 낙하, 2 아래 도달, 3 작은 수면 퍼짐. 곱셈 착색용. | 해당 없음 |
| PowderFall2.png | 72×192 | 신규 | 밝은 회백색 미세 분말 낙하 4프레임 시트에서 분할. 생성 헤이즈 제거 후 72×192 정렬; 0 시작, 1 낙하, 2 아래 도달, 3 작은 수면 퍼짐. 곱셈 착색용. | 해당 없음 |
| PowderFall3.png | 72×192 | 신규 | 밝은 회백색 미세 분말 낙하 4프레임 시트에서 분할. 생성 헤이즈 제거 후 72×192 정렬; 0 시작, 1 낙하, 2 아래 도달, 3 작은 수면 퍼짐. 곱셈 착색용. | 해당 없음 |

### 좌표·배치 보고

좌표는 기존 2026-11-12 **배치 / 배치 2차**를 그대로 따른다. 원본 좌표는 PNG 왼쪽 위 기준, 창 좌표는 1100×700 기준이다.

| 요소 | PNG 크기 / 원본 기준점 | 창 배치 |
|---|---|---|
| 펌프 7종 × 2상태 | 1000×800, 눌림 출구 (936,192), 원본 펌프 머리 픽셀 보존 | Tool (260,84,500,400), 눌림 출구 (728,180) |
| 청 3종·말차·시나몬 × 2상태 | 1000×800, 숟가락 잡는 점 (428,116), 병 바닥 y792 | Tool (260,84,500,400), 잡는 점 (474,142), CheongGrab (446,104,56,86) |
| 숟가락 5종 Full | 640×160, 잡는 점 (44,80) | 마우스−(22,40), 표시 320×80 |
| 숟가락 5종 Pour | 640×320, 낙하 접점 약 (608,306) | (428,78,320,160), 창 접점 약 (732,231) |
| 티백 상자 2종 | 1000×800, 원본 티백 포장 위치 유지 | Tool (260,84,500,400), TeaGrab (378,188,98,72) |
| 콜드브루 정지·붓기 | 1000×800, 붓기 출구 기준점 (940,300) | Tool (260,84,500,400), 붓기 출구 (730,234) |
| 콜드브루 줄기 | 72×192 ×8, 기존 SodaStream 알파·위상 그대로 | (712,234,36,67) ICE / h106 HOT |
| 중립 시럽 방울·분말 | 72×192 ×4씩, 중심 x36, 하단 수면 퍼짐 | 숟가락용 (714,231,36,70) ICE / h109 HOT. 펌프용 기존 Stream_Pump 배치 사용 |

- 창 전체를 1.3배 표시할 때 기존 문서처럼 부모 변환으로 확대한다. PNG 캔버스·잡는 점을 따로 잘라 쓰거나 재중앙 정렬하지 않는다.
- 기존 그림과 50:50 겹침 + 차이 픽셀을 분홍색으로 강조한 `OverlayDifferences.png`, `Tools.png`, `Spoons.png`, `Effects.png`, `Validation.json`을 저장소 밖 아래 임시 폴더에 저장했다. 알파 50쌍과 조작부 RGB 보호영역 34개가 일치했다.
- 검수 폴더: `C:/Users/k9425/AppData/Local/Temp/claude/bd37fc10698b196c/1ac9cc50-e1f2-4923-a674-160ca3239d3d/scratchpad/codex/drinktools-b`. `Validation.json`에는 각 파일의 원본·크기·알파 bbox·차이 bbox·IoU·보호영역 검사·기존 PNG 해시가 있다.

### Unity 적용 및 주의점

- 최종 검사: 요청 파일명 54개·RGBA·완전 투명 픽셀 RGB=0·기존 PNG 53개 해시·알파 50쌍·조작부 보호영역 34개 모두 통과. `bash .github/scripts/check-repo.sh`도 추적 파일 1993개 기준 통과했다. 새 PNG는 아직 미추적 파일이므로 `.meta` 동반 검사는 Unity 임포트 후 확인한다.
- `PreviewAll.png`는 임시 폴더의 실제 1100×700 배치 합성 4종 모음이다. 블루 시럽·딸기청·말차·콜드브루를 원본 패널·컵·저울 위에 겹쳐 출구와 낙하점이 컵 안에 연결됨을 확인했다. 검수용 재료색 곱셈과 컵은 최종 도구 PNG에 포함하지 않는다.
- 추가 콜드브루 유리 원화 생성은 지연되어 중단하고 미채택했다. 납품한 병은 기존 SodaBottle의 원본 기하에 커피색·기포 완화·생성 라벨 삽화를 합성한 버전이다.
- 작업 종료 시 새 PNG 옆에 Unity의 자동 임포트로 생성된 `.meta`가 관찰됐다. 에이전트는 `.meta`를 직접 작성하거나 수정하지 않았다.

1. Unity **6000.6.4f1**로 돌아가 새 PNG 54개를 임포트하여 `.meta`를 자동 생성한다.
2. Sprite (2D and UI), Single, **Bilinear**, Mip Maps 끔, Alpha Is Transparency 켬, Max Size 2048, Mesh Full Rect로 확인한다.
3. 코드 연결 담당자가 재료별 파일명을 연결하고 기존 배치·잡는 점을 유지한다. 이 작업은 코드 연결을 포함하지 않는다.
4. Play에서 펌프 정지↔눌림, 청·말차·시나몬 숟가락 잡기→Full→Pour→복귀, 콜드브루 입구→줄기 연결을 HOT/ICE 각각 확인한다. 중립 방울·분말에는 런타임에서 재료색을 곱한다.

### 생성 원화 대응

생성 원화는 아래 경로에 보존하고, 최종 합성 PNG만 Assets에 저장했다. 바닐라 첫 병 편집은 기하를 직접 채택하지 않았으며 별도 투명 삽화를 라벨에 합성했다.

| 원화 키 | 내장 image_gen 저장 원본 |
|---|---|
| vanilla | `C:\Users\k9425\.codex\generated_images\01a1e957-2735-7260-b8f9-95c9a2fba968\exec-683d66d7-cb7c-4438-a790-8b6aa842a1de.png` |
| vanillainsert | `C:\Users\k9425\.codex\generated_images\01a1e957-2735-7260-b8f9-95c9a2fba968\exec-c4186452-ef99-4700-afc8-fe1c1360e8be.png` |
| plain | `C:\Users\k9425\.codex\generated_images\01a1e957-2735-7260-b8f9-95c9a2fba968\exec-33d207f7-ddbb-474f-81d6-eb3b95af0f0f.png` |
| caramel | `C:\Users\k9425\.codex\generated_images\01a1e957-2735-7260-b8f9-95c9a2fba968\exec-a4d3848b-90d2-4926-a987-8ec57638397e.png` |
| hazelnut | `C:\Users\k9425\.codex\generated_images\01a1e957-2735-7260-b8f9-95c9a2fba968\exec-6700d218-e1e6-451d-be28-a81477832b9e.png` |
| chocolate | `C:\Users\k9425\.codex\generated_images\01a1e957-2735-7260-b8f9-95c9a2fba968\exec-596b4061-b667-4af0-93d0-1703dc28813d.png` |
| blue | `C:\Users\k9425\.codex\generated_images\01a1e957-2735-7260-b8f9-95c9a2fba968\exec-d9dbae8f-ea72-4518-a022-a1943d19b6e0.png` |
| condensed | `C:\Users\k9425\.codex\generated_images\01a1e957-2735-7260-b8f9-95c9a2fba968\exec-2f3352a6-ba68-4d13-8dee-ac4806c08f13.png` |
| strawberry | `C:\Users\k9425\.codex\generated_images\01a1e957-2735-7260-b8f9-95c9a2fba968\exec-f5679d2b-8413-4bc3-a31f-879bf740aa52.png` |
| grapefruit | `C:\Users\k9425\.codex\generated_images\01a1e957-2735-7260-b8f9-95c9a2fba968\exec-d0b2b650-37fe-42cf-a15a-da93ae0d1c98.png` |
| yuja | `C:\Users\k9425\.codex\generated_images\01a1e957-2735-7260-b8f9-95c9a2fba968\exec-bf90b966-704b-4367-a661-c550a83b379d.png` |
| matcha | `C:\Users\k9425\.codex\generated_images\01a1e957-2735-7260-b8f9-95c9a2fba968\exec-3585b255-55d2-49f7-8a40-8ef58d5e61eb.png` |
| cinnamon | `C:\Users\k9425\.codex\generated_images\01a1e957-2735-7260-b8f9-95c9a2fba968\exec-2ec989ae-51d4-4ceb-81ff-cb0de5c45945.png` |
| coldbrew | `C:\Users\k9425\.codex\generated_images\01a1e957-2735-7260-b8f9-95c9a2fba968\exec-4f4e914a-4917-4ef8-926a-8ec131f64d7a.png` |
| chamomile | `C:\Users\k9425\.codex\generated_images\01a1e957-2735-7260-b8f9-95c9a2fba968\exec-1ad46ec9-ae07-400a-9991-66b0ed471ddb.png` |
| earlgrey | `C:\Users\k9425\.codex\generated_images\01a1e957-2735-7260-b8f9-95c9a2fba968\exec-a21f3ee7-c94a-4d18-8668-aeb92eb6f070.png` |
| matchajar | `C:\Users\k9425\.codex\generated_images\01a1e957-2735-7260-b8f9-95c9a2fba968\exec-8c6f83ab-b431-47a0-98da-02a6b70ec28b.png` |
| cinnamonjar | `C:\Users\k9425\.codex\generated_images\01a1e957-2735-7260-b8f9-95c9a2fba968\exec-47a1e3e7-6fc3-4c10-a806-fb7690b1c4d2.png` |
| strawberryjar | `C:\Users\k9425\.codex\generated_images\01a1e957-2735-7260-b8f9-95c9a2fba968\exec-a4d3f56c-cd35-4984-9cd0-83834d665e13.png` |
| powderfall | `C:\Users\k9425\.codex\generated_images\01a1e957-2735-7260-b8f9-95c9a2fba968\exec-cbf71911-3cc9-4715-9bf5-7e8774b2ce3e.png` |
| matchafull | `C:\Users\k9425\.codex\generated_images\01a1e957-2735-7260-b8f9-95c9a2fba968\exec-c82c4f80-d4d6-4426-a0f0-5b7c71484257.png` |
| matchapour | `C:\Users\k9425\.codex\generated_images\01a1e957-2735-7260-b8f9-95c9a2fba968\exec-dc53e19d-2c2f-4994-be1e-aad1962915c4.png` |
| cinnamonfull | `C:\Users\k9425\.codex\generated_images\01a1e957-2735-7260-b8f9-95c9a2fba968\exec-c16e3db0-a98f-4b11-9591-c5e3a74b54e3.png` |
| cinnamonpour | `C:\Users\k9425\.codex\generated_images\01a1e957-2735-7260-b8f9-95c9a2fba968\exec-070f748a-234d-49fd-bf07-7d6eeaa2a275.png` |
| strawberryfull | `C:\Users\k9425\.codex\generated_images\01a1e957-2735-7260-b8f9-95c9a2fba968\exec-0e87ac14-cb21-49de-9c21-6c448733db74.png` |
| strawberrypour | `C:\Users\k9425\.codex\generated_images\01a1e957-2735-7260-b8f9-95c9a2fba968\exec-44caf482-a7bb-4493-98e9-a4163820d7b7.png` |


## 2026-11-18 레몬청 (`cheong_lemon`) 추가

- 라벨 수정(2026-11-18): `CheongJarCheongLemon.png`·`CheongJarCheongLemonOpen.png`에 내장 `image_gen.imagegen`으로 “유자청·딸기청·자몽청 라벨과 같은 작은 레몬 삽화 위/글자 아래 구성, 정확한 한글 레몬청, 병·숟가락·캔버스 유지” 편집 후 System.Drawing으로 원본 종이에 합성하고 기존과 같은 `Jua-Regular.ttf` 42px·`#380F00`·중앙 x252·글자 상단 y609로 “레몬청”을 조판했다. 철자 육안 확인, 두 파일 1000×800·전체 알파·라벨 밖 픽셀 보존, `.meta` 생성·수정 없음.
- 도구: OpenAI 내장 `image_gen.imagegen` 파일별 개별 편집, Python 3 / Pillow 정렬·마스킹·색상 조정·알파 검사. CLI/API 대체 사용 없음.
- 스타일 참조: `CheongJarCheongYuja.png`, `CheongJarCheongYujaOpen.png`, `SpoonCheongYujaFull.png`, `SpoonCheongYujaPour.png`(각 대응 편집·기하 기준). 공용 원본 `CheongJar.png`, `CheongJarOpen.png`, `SpoonFull.png`, `SpoonPour.png`; `docs/ART_STYLE.md`의 작업 창 예외.
- 공통 프롬프트: “Use case: precise-object-edit. Replace ONLY golden yuja preserve with brighter paler lemon yellow #F3E25A syrup and thin circular lemon slices with white pith rings and radial segments. Same soft painted technique. True transparent alpha background, no letters, no checkerboard, no watermark. Do not crop, recenter, enlarge, move, or redesign any object.” 도트 문구보다 부드러운 원본 작업 창 기법을 우선한다.
- 방법: 기존 CheongYuja 행처럼 생성 원화를 원본 내용물 내부 마스크에 합성하고 원본 알파를 바이트 단위로 복원했다. 기준색 **#F3E25A** 계열로 조정하며 조명·유리·흰 속껍질 음영을 보존한다. 원본 숟가락 손잡이·실루엣·바닥·낙하 끝 좌표를 유지한다. 이번 요청대로 글자를 넣지 않고 기존 유자청 글자는 공용 원본의 빈 라벨로 지워 생성 레몬 삽화만 합성했다. 병 두 상태는 y420 아래 RGB를 공유한다.

| 파일 | 크기 | 스타일·기하 참조 / 개별 프롬프트·방법 | 알파 IoU |
|---|---|---|---:|
| CheongJarCheongLemon.png | 1000×800 | CheongJarCheongYuja.png (공용 CheongJar.png). “Preserve jar shape size location rim base, all spoon pixels and transparency. Remove all Korean text from cream label and replace label illustration with a lemon and lemon cross section.” 내용물·삽화 합성, 원본 숟가락 보존. | 1.0000 |
| CheongJarCheongLemonOpen.png | 1000×800 | CheongJarCheongYujaOpen.png (공용 CheongJarOpen.png). “Jar with NO spoon. Preserve jar shape size location rim base and transparency. Remove all Korean text from cream label and replace label illustration with a lemon and lemon cross section.” 숟가락 없는 원본 알파, y420 아래 몸체 공유. | 1.0000 |
| SpoonCheongLemonFull.png | 640×160 | SpoonCheongYujaFull.png (공용 SpoonFull.png). “Preserve every metal handle pixel, silver rim, silhouette, position and transparency. Change ONLY spoon contents into glossy lemon preserve, thin round lemon cross sections with white pith rings and radial pulp patterns, not diced fruit.” 내용물 bbox 정렬·내부 마스킹, 손잡이 보존. | 1.0000 |
| SpoonCheongLemonPour.png | 640×320 | SpoonCheongYujaPour.png (공용 SpoonPour.png). “Preserve every metal handle pixel, silver rim, silhouette, position and transparency including syrup drop endpoint. Change ONLY spoon contents and flowing syrup into glossy lemon preserve, thin round lemon cross sections with white pith rings and radial pulp patterns, not diced fruit.” 원본 기울기·낙하 끝·손잡이 보존. | 1.0000 |

### 생성 원본 및 검수

- `CheongJarCheongLemon.png`: `C:\Users\k9425\.codex\generated_images\01a1eec7-150b-7282-b3ef-ba15a944d660\exec-d83c3a86-ee90-430f-a25a-9ab6bbf9742d.png`.
- `CheongJarCheongLemonOpen.png`: `C:\Users\k9425\.codex\generated_images\01a1eec7-150b-7282-b3ef-ba15a944d660\exec-9be3403e-a0a3-4cce-9704-3b54956dc8c8.png`.
- `SpoonCheongLemonFull.png`: `C:\Users\k9425\.codex\generated_images\01a1eec7-150b-7282-b3ef-ba15a944d660\exec-b4f78303-1bef-4416-8a64-64080614fd11.png`.
- `SpoonCheongLemonPour.png`: `C:\Users\k9425\.codex\generated_images\01a1eec7-150b-7282-b3ef-ba15a944d660\exec-a2b7f7f5-7d31-4752-973a-c0abbf555a45.png`.

- 크기·RGBA·투명 배경, 유자청 대응 4쌍의 전체 알파 값·bbox 동일, 위치 차이 **0px**. 손잡이·병에 꽂힌 숟가락 보호영역 RGB와 두 병 y420 아래 RGB 검사. 글자·체커보드·워터마크 없음. 기존 PNG SHA-256 보존 검사.
- 검수 자료·실제 전체 프롬프트·후처리 스크립트: 저장소 밖 `C:/Users/k9425/AppData/Local/Temp/claude/bd37fc10698b196c/3c877158-9d17-4156-bff5-e3db1a17f799/scratchpad/lemon/manifest.json`, `build.py`, `Validation.json`, `Preview.png`. `.meta`·코드·씬·프리팹·에셋 직접 생성·수정 없음. 새 ADR 없음.
- Unity 6000.6.4f1에서 자동 임포트해 `.meta`를 생성한다. Sprite / Single / **Bilinear** / Mip Maps 끔 / Alpha Is Transparency 켬 / Max Size2048. 기존 캔버스·좌표·피벗으로 연결한 뒤 Play에서 병 전환·잡기·붓기를 확인한다. 코드 연결은 포함하지 않는다.
- 작업 종료 시 Unity 자동 임포트로 새 PNG 옆 .meta가 생성된 것을 관찰했다. 에이전트는 .meta를 직접 생성·수정하지 않았다.


## 2026-12-01 젓기 스푼

- 도구: OpenAI 내장 `image_gen.imagegen` 파일별 원화 생성, Python 3 / Pillow 알파 경계 크롭·Lanczos 정렬·Jua 조판·합성 검수. CLI/API 대체 사용 없음.
- 스타일 참조: 이 폴더 `Panel.png`, `SpoonFull.png`, `PumpBottleSyrupCaramel.png`, `PumpBottleSyrupChocolate.png`, `../DrinkRoom/BigCupCeramic.png`, `BigCupPlastic.png`, `CompleteButton.png`, `EmptyButton.png`. 기기 창 예외의 부드러운 비도트 일러스트·Bilinear를 적용했다.
- 공통 프롬프트: “Production Unity isolated sprite for cozy Korean cafe; premium soft painted 2D illustration, smooth non-pixel contours, soft upper left light, neutral stainless steel, warm cream and pale oak; not photo, not pixel art; true transparent background.”

| 파일 | 원본 PNG 크기 | 파일별 프롬프트 / 후처리 |
|---|---|---|
| StirSpoon.png | 600×96 | “ONLY ONE stainless steel long bar stirring spoon / muddler, lying perfectly horizontal. Small oval empty spoon bowl at LEFT end, thin long straight silver handle extending RIGHT, rounded terminal at far RIGHT. Entire object visible. Soft brushed steel reflections matching SpoonFull. No contents, hands, surface, text or other utensils.” 원화 알파 경계 크롭, 584×80으로 정렬, 사방 8px 여백. 스푼 머리 왼쪽·손잡이 끝 오른쪽. |
| StirRest.png | 440×80 | “ONLY ONE small low elongated wooden spoon rest, pale warm oak, one shallow long groove, horizontal, low elevated perspective matching cafe countertop, rounded edges, refined soft painted wood grain. No spoon, text or objects.” 알파 경계 크롭, 428×68 정렬, 사방 6px 여백. |
| HintStir.png | 904×72 | 저장소 Jua 폰트로 “스푼을 끌어 컵 안에서 빙글빙글 저어요”. 다크 커피 #380F00 + 크림 #FAEAC2 외곽선. S 라벨 글자·외곽선 영역 높이56px(채움52px·외곽선각2px), 사방 여백8px. 철자 육안 확인. |

모두 RGBA, 표시 크기 2배. 알파12 미만 헤이즈와 완전 투명 픽셀 RGB를 정리했다. 기존 PNG 수정 없음.

### 최종 배치 (1100×700, 왼쪽 위 기준)

요청한 (890,520)에 300×48 스푼을 놓으면 오른쪽이 창 밖으로 90px 나가므로 아래 위치로 조정했다. 컵·저울 위치는 기존 그대로다. 빌더를 읽기 전용으로 확인했으며 현재 재료 작업 창에는 하단 완성/비우기 버튼이 없고 닫기 버튼만 있다. 상위 음료 제조실 버튼은 팝업 뒤에 위치한다.

| 요소 | x | y | 표시 w×h | 비고 |
|---|---:|---:|---|---|
| Panel (기존) | 0 | 0 | 1100×700 | 기존 작업대 |
| Tool (기존) | 260 | 84 | 500×400 | 미리보기는 TeaBox |
| Cup (기존) | 616 | 164 | 256×320 | HOT/ICE 각각 검수 |
| WeightPlate (기존) | 594 | 445 | 300×105 | 저울 영역 하단 y550 |
| StirRest | 790 | 570 | 220×40 | 스푼 손잡이를 받침; 의도한 겹침 |
| StirSpoon | 750 | 558 | 300×48 | 저울 영역과 8px 간격, 오른쪽 끝1050 |
| HintStir | 60 | 600 | 452×36 | 스푼·받침과 가로 분리 |
| Close 예약 (기존) | 1000 | 36 | 64×64 | 교차 없음 |

레이어: Panel → WeightPlate → Tool → Cup → StirRest → StirSpoon → HintStir → 기존 Close. 창 전체 1.3배 변환 시 표의 위치·크기도 함께 변환한다. 눕힌 스푼의 손잡이 잡기 권장점은 이미지 표시 로컬 (270,24), 원본 (540,48). 왼쪽 머리가 아래로 가도록 화면 좌표 기준 **반시계 90도** 회전하면 세워진다. 이는 아트 연결 안내이며 코드·동작을 구현하지 않았다.

### 원화·미리보기·검수

- 원화 폴더: `C:/Users/k9425/.codex/generated_images/01a22fbe-5c35-7922-b565-87ebc1fe26a5/`.
- StirSpoon: `exec-ad95faf5-ff90-4980-a08d-37970fea6fdc.png`.
- StirRest: `exec-059bc563-08e9-4cad-810e-8ebfd755720e.png`.
- 저장소 밖 임시 폴더: `C:/Users/k9425/AppData/Local/Temp/CafeTimeSyrupArt20261201/`.
- `PreviewStirCeramic.png`, `PreviewStirPlastic.png`: 각각1100×700, 기존 Tool/Cup/WeightPlate/Close 영역 + 새 스푼·받침·안내 합성. 컵·저울·닫기와 교차하지 않고 창 안에 들어옴을 확인했다. 스푼과 받침은 의도적으로 겹친다.
- `LabelsCheck.png`: 한글 검수. `build_assets.py`: 후처리·미리보기 합성. `Validation.json`: 새 PNG 전체 크기·RGBA·해시.
- 코드·씬·프리팹·.meta·docs 및 SteamRoom 수정 없음. 새 ADR 없음.
- Unity **6000.6.4f1**에서 새 PNG를 임포트해 `.meta`를 자동 생성한다. Sprite / Single / **Bilinear** / Mip Maps 끔 / Alpha Is Transparency 켬 / Max Size2048 / Mesh Full Rect. 연결 담당자가 표의 좌표를 적용하고 머리가 아래로 가는 회전과 HOT/ICE 컵 안의 젓기를 Play에서 확인한다.

- ?? ??: `bash .github/scripts/check-repo.sh` ?? ?? 0, ?? ?? 2,700? ?? ??. ?? PNG 16? ?? ??(RGBA, ?? ??255??? ?? ??, ? ? ?? ???????, HOT ? ?? #FFE8C4, ?? RGB0, ????4? 1100?700)? ????. ? ??? `.meta`? Unity ????? ????.

## 젓기 소용돌이 (2026-12-13)

- 도구: OpenAI `image_gen.imagegen`으로 투명한 크림색 물결의 회화적 질감을 시안화하고, Windows System.Drawing으로 좌표·회전·알파를 정확히 후처리하여 PNG 16장을 제작했다. 생성 시안의 거친 외곽은 사용하지 않았다.
- 스타일 참조: 같은 폴더의 `StirSpoon.png`, `../DrinkRoom/BigCupCeramicMixing.png`, `../DrinkRoom/BigCupPlasticMixing.png`. 부드러운 음료 셰이딩과 크림색 하이라이트에 맞췄다.
- 공통 프롬프트: “Production Unity overlay for a cozy Korean cafe game; only two to three delicate tapered cream-white semi-transparent swirl strands and a faint edge glint on a truly transparent 512×640 canvas; soft painted liquid highlights; no drink fill, cup, outline, text, or background; a flattened surface ellipse viewed obliquely; one evenly sampled counterclockwise revolution across eight frames.”
- 공통 후처리: 컵별 타원 비율에 맞춰 곡선을 납작하게 변환하고 각 프레임을 반시계 방향 45°씩 회전했다. 도자기는 중심 (238,350), 반지름 (116,43), 플라스틱은 중심 (247,280), 반지름 (128,25)를 적용했다. 바깥쪽은 부드럽게 감쇠시키고 타원 외부는 알파 0으로 마스킹했다. 최대 알파는 140/255(약 0.55)다.

| 파일 | 파일별 프롬프트·후처리 |
|---|---|
| StirSwirlCeramic0.png | 도자기 음료 면의 기준 소용돌이, 시작 각도 0°. 타원 마스킹. |
| StirSwirlCeramic1.png | 도자기 기준 곡선을 반시계 45° 회전. 타원 마스킹. |
| StirSwirlCeramic2.png | 도자기 기준 곡선을 반시계 90° 회전. 타원 마스킹. |
| StirSwirlCeramic3.png | 도자기 기준 곡선을 반시계 135° 회전. 타원 마스킹. |
| StirSwirlCeramic4.png | 도자기 기준 곡선을 반시계 180° 회전. 타원 마스킹. |
| StirSwirlCeramic5.png | 도자기 기준 곡선을 반시계 225° 회전. 타원 마스킹. |
| StirSwirlCeramic6.png | 도자기 기준 곡선을 반시계 270° 회전. 타원 마스킹. |
| StirSwirlCeramic7.png | 도자기 기준 곡선을 반시계 315° 회전. 다음 0번과 연결. |
| StirSwirlPlastic0.png | 플라스틱 컵의 낮은 음료 면에 맞춘 기준 소용돌이, 시작 각도 0°. 타원 마스킹. |
| StirSwirlPlastic1.png | 플라스틱 기준 곡선을 반시계 45° 회전. 타원 마스킹. |
| StirSwirlPlastic2.png | 플라스틱 기준 곡선을 반시계 90° 회전. 타원 마스킹. |
| StirSwirlPlastic3.png | 플라스틱 기준 곡선을 반시계 135° 회전. 타원 마스킹. |
| StirSwirlPlastic4.png | 플라스틱 기준 곡선을 반시계 180° 회전. 타원 마스킹. |
| StirSwirlPlastic5.png | 플라스틱 기준 곡선을 반시계 225° 회전. 타원 마스킹. |
| StirSwirlPlastic6.png | 플라스틱 기준 곡선을 반시계 270° 회전. 타원 마스킹. |
| StirSwirlPlastic7.png | 플라스틱 기준 곡선을 반시계 315° 회전. 다음 0번과 연결. |

- 검수: 16장 모두 512×640 RGBA, 최대 알파 140. 컵 그림 위에 각각 합성한 16개 미리보기를 저장소 밖 `%TEMP%/CafeTimeSwirlPreview20261213/`에 만들고 확인했다. 두 컵 모두 타원 밖 유색 픽셀 0, 과도한 채색 없음. 회전 각도 간격은 일정한 45°이며 7번 다음 0번도 같은 간격이다.
- Unity 6000.6.4f1에서 임포트해 `.meta`를 자동 생성하고 Sprite / Single / Bilinear / Mip Maps 끔 / Alpha Is Transparency 켬으로 확인한다.
## 젓기 물결 고리 (2026-12-14)

- 파일: `StirRipple.png` 한 장. 스푼 대가 음료 면에 들어가는 위치에 겹쳐 쓰는 작은 타원형 물결 고리다.
- 도구: OpenAI 내장 `image_gen.imagegen`으로 투명 물결 시안을 생성하고, PowerShell / System.Drawing으로 크기·형태·알파를 후처리했다.
- 스타일 참조: 같은 폴더의 `StirSwirlCeramic0.png`, `../DrinkRoom/BigCupCeramicMixing.png`. 부드러운 일러스트 셰이딩과 따뜻한 차 색 위의 크림색 반사광을 맞췄다.
- 프롬프트: “차를 젓는 롱 스푼이 음료 면에 들어가는 자리에 놓일, 위에서 비스듬히 본 납작하고 가는 타원형 물결 고리 하나. 가운데는 투명하게 비우고, 크림·흰색 반투명 하이라이트와 매우 옅은 갈색 그림자만 사용. 배경은 완전 투명. 컵·음료 채움·스푼·글자·도트 표현 없음.” 완전한 고리와 가는 선을 강조해 재생성했다.
- 후처리: 생성된 물결의 색감을 바탕으로 128×48 RGBA에 타원 고리와 옅은 안쪽 호를 정리했다. 최대 알파 153/255(약 0.6), 중심 알파 0, 바깥 경계는 투명하다. 고리의 유효 범위는 x 8~119, y 6~41이다.
- 검수: `../DrinkRoom/BigCupCeramicMixing.png`의 음료 면 안 세 위치에 64×24로 줄여 합성하고 `%TEMP%/CafeTimeStirRipple20261214/PreviewCeramic.png`에 저장해 확인했다. 차 위에서 고리는 읽히되 음료를 가리지 않고, 중심은 비어 있다. PNG는 128×48, RGBA로 확인했다.