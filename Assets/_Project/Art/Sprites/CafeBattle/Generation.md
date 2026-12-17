# DAY 11~15 전장 카페 맵 에셋 생성 기록

- 날짜: 2026-12-17
- 도구: OpenAI 내장 `image_gen.imagegen` (개별 이미지 생성/원본 참조 편집), Python 3 + Pillow + NumPy (최근접 크기 조정, 배치/상판/좌판 정렬, 팔레트와 알파 정리, 반복 경계, 검사·합성). CLI/API 이미지 생성 사용 안 함.
- 스타일·배치 참조: `../Cafe/`의 동일 이름 PNG와 `../Cafe/Decor/`의 동일 이름 PNG. 첫 Floor 생성에는 원본 31장 연락판을 전달했고 나머지는 개별 동일 이름 원본을 전달했다.
- 규격 근거: 사용자의 이번 작업 지시, AGENTS.md, docs/ART_STYLE.md, ADR 목록 및 ADR-0079. 기존 Cafe 원본은 읽기만 했다.
- 팔레트: 올리브·카키·모래색·낡은 나무·쇠 회색, 랜턴 호박색과 빛바랜 빨강. 좌상단 광원과 계단형 도트 외곽선을 유지했다.
- 산출물: PNG 31장 + 이 Generation.md. 새 .meta, 코드, 씬, 프리팹, .asset, docs 문서, 커밋 없음. 저장소 전체 검사 스크립트는 요청대로 실행하지 않았다. ADR 추가·변경 없음.

## 공통 후처리

생성 원본은 Codex 기본 generated_images 경로에 남아 있으며, 작업 스크립트·시안·검수 이미지는 저장소 밖 `C:/Users/k9425/AppData/Local/Temp/cafe-theme/`에 둔다. 투명 이미지의 알파 임계값은 128, 최종 알파는 0/255, 투명 픽셀 RGB는 (0,0,0)이다. 타일 9장과 창문은 완전 불투명이다. 생성 이미지의 주변 투명 여백을 제거한 뒤 원본 점유 상자에 최근접 방식으로 맞췄다. 크기 정리 뒤 약40색으로 미세 색 변화를 줄이고, 반복 경계는 작은 가장자리 띠에서 정리했다. 바닥·벽은 대비 0.70, 색 강도 0.80으로 낮췄다. 벽 두 줄의 천막색은 맞추고 공유 경계를 같게 했다. 장식 내부의 폐쇄된 투명 구멍은 불투명 어두운 재질색으로 채웠다.

## 파일 목록·원본 비교

점유 상자는 [왼쪽, 위, 오른쪽 제외, 아래 제외]이며 바닥선은 마지막 불투명 픽셀 y다. 아래 31장 모두 원본과 캔버스·점유 상자·바닥선이 같다.

| 파일 | 크기 | 점유 상자 | 바닥선 y |
|---|---|---|---|
| Floor.png | 128×128 | [0, 0, 128, 128] | 127 |
| FloorKitchen.png | 128×128 | [0, 0, 128, 128] | 127 |
| Wall.png | 128×128 | [0, 0, 128, 128] | 127 |
| WallPlain.png | 128×128 | [0, 0, 128, 128] | 127 |
| WallKitchen.png | 128×128 | [0, 0, 128, 128] | 127 |
| WallKitchenUpper.png | 128×128 | [0, 0, 128, 128] | 127 |
| WallTop.png | 128×128 | [0, 0, 128, 128] | 127 |
| Counter.png | 128×128 | [0, 0, 128, 128] | 127 |
| Door.png | 128×128 | [0, 0, 128, 128] | 127 |
| BarSegment.png | 128×160 | [0, 4, 128, 156] | 155 |
| PlanterSegment.png | 128×128 | [4, 0, 124, 128] | 127 |
| Stool.png | 96×128 | [4, 4, 92, 124] | 123 |
| ChairLeft.png | 96×128 | [4, 4, 92, 124] | 123 |
| ChairRight.png | 96×128 | [4, 4, 92, 124] | 123 |
| ChairFront.png | 96×128 | [4, 4, 92, 124] | 123 |
| Table.png | 256×192 | [4, 44, 252, 188] | 187 |
| Booth.png | 336×256 | [4, 4, 332, 252] | 251 |
| WindowHallMorning.png | 256×160 | [0, 0, 256, 160] | 159 |
| WindowHallNoon.png | 256×160 | [0, 0, 256, 160] | 159 |
| WindowHallSunset.png | 256×160 | [0, 0, 256, 160] | 159 |
| Decor/Chalkboard.png | 256×192 | [4, 28, 252, 188] | 187 |
| Decor/PosterCoffee.png | 128×176 | [9, 4, 119, 172] | 171 |
| Decor/FrameBotanical.png | 96×128 | [10, 4, 85, 124] | 123 |
| Decor/WallClock.png | 96×96 | [4, 4, 92, 92] | 91 |
| Decor/KitchenShelf.png | 256×96 | [14, 4, 242, 92] | 91 |
| Decor/PendantLampOff.png | 96×224 | [15, 0, 81, 214] | 213 |
| Decor/PendantLampOn.png | 96×224 | [15, 0, 81, 214] | 213 |
| Decor/WallSconceOff.png | 64×96 | [10, 10, 54, 86] | 85 |
| Decor/WallSconceOn.png | 64×96 | [5, 10, 56, 91] | 90 |
| Decor/VineTop.png | 256×96 | [0, 4, 256, 92] | 91 |
| Decor/VineHang.png | 128×256 | [10, 4, 118, 252] | 251 |

## 파일별 실제 프롬프트·처리

다음 블록은 내장 도구에 전달한 실제 최종 프롬프트 전문이다. 파생 5장은 별도 호출 없이 위 기준 이미지에서 처리한 사실을 명시했다.

### Floor.png

```text
Production Unity sprites for a cozy Korean pixel art cafe game. Crisp stepped pixel outlines; warm walnut, honey gold and cream palette; transparent backgrounds; fully visible edges with padding. Use case: style-transfer. Edit target: original Floor tile in reference contact sheet, first tile. Create ONLY ONE square seamless opaque floor texture, not a sheet. Theme DAY 11-15 cozy battlefield tent cafe: pale weathered wooden planks laid over compact sandy earth, olive khaki sand muted warm brown palette. Low contrast, small 2-4 pixel chunky stepped marks, no gradients no realistic texture. Same straight orthographic floor view, NOT isometric. Edge-to-edge texture, fully opaque, no border, no shadows from objects, horizontally and vertically repeating. No text numbers flags logos weapons or people. Output a square tile that will be nearest-neighbor reduced to 128x128.
```

생성 원본: `C:/Users/k9425/.codex/generated_images/01a2806e-debe-7240-83b3-b054c40b0e0d/exec-78593675-1045-42e9-9df3-a90ad77c13b9.png`.

후처리·검수: 원본 캔버스·점유 상자·바닥선 정렬. 최종 연락판과 맵 조합에서 형태·배경 잔여물·테마와 배치를 확인했다.

### FloorKitchen.png

```text
Production Unity sprites for a cozy Korean pixel art cafe game. Crisp stepped pixel outlines; warm walnut, honey gold and cream palette; transparent backgrounds; fully visible edges with padding. Use case: style-transfer. Create ONE replacement sprite for the supplied original image, preserving its camera, silhouette proportions, visual occupied bounds, chunky 2-4px stepped pixel clusters and dark 2px outlines at final game resolution. 3/4 view and upper-left lighting where relevant. DAY 11-15 theme: cozy friendly toy-soldier battlefield tent cafe, olive green khaki sandy beige weathered wood warm gray, amber lantern accents and faded red. Still welcoming and clearly a CAFE. No text, numerals, real flags, brands, weapons, people, gore, corpses, violence, photorealism, smooth shading or excessive detail. Opaque 128x128 seamless floor tile: four 64x64 alternating muted olive and sandy metal floor plates with small corner rivets. Low contrast. Flat orthographic top view, edge-to-edge, no border, no drop shadow.
```

생성 원본: `C:/Users/k9425/.codex/generated_images/01a2806e-debe-7240-83b3-b054c40b0e0d/exec-fa480c39-c309-4f94-ab31-746da7c535a2.png`.

후처리·검수: 원본 캔버스·점유 상자·바닥선 정렬. 최종 연락판과 맵 조합에서 형태·배경 잔여물·테마와 배치를 확인했다.

### Wall.png

```text
Production Unity sprites for a cozy Korean pixel art cafe game. Crisp stepped pixel outlines; warm walnut, honey gold and cream palette; transparent backgrounds; fully visible edges with padding. Use case: style-transfer. Create ONE replacement sprite for the supplied original image, preserving its camera, silhouette proportions, visual occupied bounds, chunky 2-4px stepped pixel clusters and dark 2px outlines at final game resolution. 3/4 view and upper-left lighting where relevant. DAY 11-15 theme: cozy friendly toy-soldier battlefield tent cafe, olive green khaki sandy beige weathered wood warm gray, amber lantern accents and faded red. Still welcoming and clearly a CAFE. No text, numerals, real flags, brands, weapons, people, gore, corpses, violence, photorealism, smooth shading or excessive detail. Opaque 128x128 wall LOWER row, front view. Upper half muted khaki tent canvas, bottom half weathered pale wood boards backed with stacked sandbags; gentle low contrast. Horizontal repeat, flat khaki at top edge to meet WallPlain below edge. No side borders.
```

생성 원본: `C:/Users/k9425/.codex/generated_images/01a2806e-debe-7240-83b3-b054c40b0e0d/exec-b7331893-3c82-4ba4-b92e-55a509c2fde4.png`.

후처리·검수: 원본 캔버스·점유 상자·바닥선 정렬. 최종 연락판과 맵 조합에서 형태·배경 잔여물·테마와 배치를 확인했다.

### WallPlain.png

```text
Production Unity sprites for a cozy Korean pixel art cafe game. Crisp stepped pixel outlines; warm walnut, honey gold and cream palette; transparent backgrounds; fully visible edges with padding. TECHNICAL TILE TEXTURE ONLY, NOT A SCENE OR DECORATED OBJECT. Opaque 128x128 wall UPPER row front view. Khaki tent canvas with slight chunky folds and seams, olive-brown wooden beam in top 24px, flat pale khaki bottom edge meeting lower wall. Horizontal repeat, no side borders, low contrast. Strictly ONLY bare construction MATERIALS: wood, olive iron, khaki cloth. NO lamps, NO signs, NO badges, NO symbols, NO bunting, NO cups, NO emblems, NO objects on top, NO plants, NO bows, NO decorative trim, NO awnings, NO hanging accessories, NO text, NO frame down left/right. Completely bare plain undecorated repeating building texture. Match source pixel scale, upper-left lighting, quiet low-contrast palette. Fill entire tile area with bare material; keep reference profile.
```

생성 원본: `C:\Users\k9425\.codex\generated_images\01a2806e-debe-7240-83b3-b054c40b0e0d\exec-0f10f70e-53b6-4af0-af4e-0f84dfe328d6.png`.

후처리·검수: 불필요한 간판·랜턴·깃발장식 시안을 폐기하고 빈 천막 천으로 재생성. Wall의 천막색으로 색조를 맞추고 접합 12px 정리.

### WallKitchen.png

```text
Production Unity sprites for a cozy Korean pixel art cafe game. Crisp stepped pixel outlines; warm walnut, honey gold and cream palette; transparent backgrounds; fully visible edges with padding. TECHNICAL TILE TEXTURE ONLY, NOT A SCENE OR DECORATED OBJECT. Opaque 128x128 kitchen wall LOWER row front view, riveted muted olive steel plates below khaki tent canvas, sandy baseboard at bottom, calm low contrast, horizontal repeat no side borders, top edge khaki canvas. Strictly ONLY bare construction MATERIALS: wood, olive iron, khaki cloth. NO lamps, NO signs, NO badges, NO symbols, NO bunting, NO cups, NO emblems, NO objects on top, NO plants, NO bows, NO decorative trim, NO awnings, NO hanging accessories, NO text, NO frame down left/right. Completely bare plain undecorated repeating building texture. Match source pixel scale, upper-left lighting, quiet low-contrast palette. Fill entire tile area with bare material; keep reference profile.
```

생성 원본: `C:\Users\k9425\.codex\generated_images\01a2806e-debe-7240-83b3-b054c40b0e0d\exec-84bfaa9b-b40a-4868-bb48-a96ab3db1667.png`.

후처리·검수: 불필요한 간판·랜턴 시안을 폐기하고 빈 천막 천·올리브 철판으로 재생성.

### WallKitchenUpper.png

```text
Production Unity sprites for a cozy Korean pixel art cafe game. Crisp stepped pixel outlines; warm walnut, honey gold and cream palette; transparent backgrounds; fully visible edges with padding. TECHNICAL TILE TEXTURE ONLY, NOT A SCENE OR DECORATED OBJECT. Opaque 128x128 kitchen wall UPPER row front view, khaki tent fabric and narrow riveted olive metal reinforcement at top; bottom edge plain khaki fabric to meet lower wall. Calm low contrast, horizontal repeat no side borders. Strictly ONLY bare construction MATERIALS: wood, olive iron, khaki cloth. NO lamps, NO signs, NO badges, NO symbols, NO bunting, NO cups, NO emblems, NO objects on top, NO plants, NO bows, NO decorative trim, NO awnings, NO hanging accessories, NO text, NO frame down left/right. Completely bare plain undecorated repeating building texture. Match source pixel scale, upper-left lighting, quiet low-contrast palette. Fill entire tile area with bare material; keep reference profile.
```

생성 원본: `C:\Users\k9425\.codex\generated_images\01a2806e-debe-7240-83b3-b054c40b0e0d\exec-033c5ecf-00e4-4c4a-ae53-80165cbed42f.png`.

후처리·검수: 불필요한 장식 시안을 폐기하고 리벳 보강대와 빈 천막 천으로 재생성. 아래 줄 천막색과 맞추고 접합 12px 정리.

### WallTop.png

```text
Production Unity sprites for a cozy Korean pixel art cafe game. Crisp stepped pixel outlines; warm walnut, honey gold and cream palette; transparent backgrounds; fully visible edges with padding. Use case: style-transfer. Create ONE replacement sprite for the supplied original image, preserving its camera, silhouette proportions, visual occupied bounds, chunky 2-4px stepped pixel clusters and dark 2px outlines at final game resolution. 3/4 view and upper-left lighting where relevant. DAY 11-15 theme: cozy friendly toy-soldier battlefield tent cafe, olive green khaki sandy beige weathered wood warm gray, amber lantern accents and faded red. Still welcoming and clearly a CAFE. No text, numerals, real flags, brands, weapons, people, gore, corpses, violence, photorealism, smooth shading or excessive detail. Opaque 128x128 fully seamless dark olive brown wood wall top face texture, horizontal beams and modest chunky grain. Flat top view edge to edge no border, low detail, low contrast.
```

생성 원본: `C:/Users/k9425/.codex/generated_images/01a2806e-debe-7240-83b3-b054c40b0e0d/exec-67d17ab1-56d4-488d-a23c-4c73e454c3d8.png`.

후처리·검수: 원본 캔버스·점유 상자·바닥선 정렬. 최종 연락판과 맵 조합에서 형태·배경 잔여물·테마와 배치를 확인했다.

### Counter.png

```text
Production Unity sprites for a cozy Korean pixel art cafe game. Crisp stepped pixel outlines; warm walnut, honey gold and cream palette; transparent backgrounds; fully visible edges with padding. TECHNICAL TILE TEXTURE ONLY, NOT A SCENE OR DECORATED OBJECT. Opaque 128x128 counter tile front view. EXACT original geometry: upper 35px is horizontal worn warm ammo-crate wooden countertop, lower 93px muted olive metal front panel with rivets and wood bracing. Repeats horizontally with no side frame, straight top and bottom edges. Strictly ONLY bare construction MATERIALS: wood, olive iron, khaki cloth. NO lamps, NO signs, NO badges, NO symbols, NO bunting, NO cups, NO emblems, NO objects on top, NO plants, NO bows, NO decorative trim, NO awnings, NO hanging accessories, NO text, NO frame down left/right. Completely bare plain undecorated repeating building texture. Match source pixel scale, upper-left lighting, quiet low-contrast palette. Fill entire tile area with bare material; keep reference profile.
```

생성 원본: `C:\Users\k9425\.codex\generated_images\01a2806e-debe-7240-83b3-b054c40b0e0d\exec-aa52ff2a-5581-4cad-8733-13e312712e0f.png`.

후처리·검수: 불필요한 간판·랜턴·깃발장식 시안을 폐기하고 빈 나무 상판·올리브 철판으로 재생성. 상판 약35px, 좌우 경계 동일.

### Door.png

```text
Production Unity sprites for a cozy Korean pixel art cafe game. Crisp stepped pixel outlines; warm walnut, honey gold and cream palette; transparent backgrounds; fully visible edges with padding. Make ONE fully opaque SQUARE 128x128 tile of a closed simple wood door in a tent wall. The brown rectangular door jamb touches ALL FOUR CANVAS EDGES, absolutely NO white corners or exterior backdrop. Olive khaki tent fabric fills every space around the solid rectangular door. NO curled awning scrolls. Front view. Wood slat door, khaki flap tied at sides, olive hinges and small amber handle. All pixels of the square belong to the door or the cloth wall. Upper-left lighting, warm olive khaki sand wood steel gray palette. No text, numbers, actual flags, brands or weapons.
```

생성 원본: `C:\Users\k9425\.codex\generated_images\01a2806e-debe-7240-83b3-b054c40b0e0d\exec-217db8cb-e168-40e8-a12e-77a7bc919161.png`.

후처리·검수: 1차 시안의 흰 모서리를 폐기하고 사각 문틀·천막 벽이 캔버스를 가득 채우도록 재생성. 완전 불투명.

### BarSegment.png

```text
Production Unity sprites for a cozy Korean pixel art cafe game. Crisp stepped pixel outlines; warm walnut, honey gold and cream palette; transparent backgrounds; fully visible edges with padding. TECHNICAL TILE TEXTURE ONLY, NOT A SCENE OR DECORATED OBJECT. Transparent 128x160 cafe window bar segment. EXACT original full-width rectangular profile: occupied x0..127 y4..155, upper tabletop extends y4..64, lower straight front to y155. Warm ammo-crate wooden counter top and olive steel paneled front with rivets. Side edges seamless horizontally, no side legs or end cap. No perspective rotation. Strictly ONLY bare construction MATERIALS: wood, olive iron, khaki cloth. NO lamps, NO signs, NO badges, NO symbols, NO bunting, NO cups, NO emblems, NO objects on top, NO plants, NO bows, NO decorative trim, NO awnings, NO hanging accessories, NO text, NO frame down left/right. Completely bare plain undecorated repeating building texture. Match source pixel scale, upper-left lighting, quiet low-contrast palette. Fill entire tile area with bare material; keep reference profile.
```

생성 원본: `C:\Users\k9425\.codex\generated_images\01a2806e-debe-7240-83b3-b054c40b0e0d\exec-9733c4b5-8863-4333-a1ec-ca96bb56ee72.png`.

후처리·검수: 원본 점유 [0,128)×[4,156) 고정. 상판 y4~63, 정면 패널을 올리브색으로 정리. 좌우 경계 RGBA 동일.

### PlanterSegment.png

```text
Production Unity sprites for a cozy Korean pixel art cafe game. Crisp stepped pixel outlines; warm walnut, honey gold and cream palette; transparent backgrounds; fully visible edges with padding. Use case: style-transfer. Create ONE replacement sprite for the supplied original image, preserving its camera, silhouette proportions, visual occupied bounds, chunky 2-4px stepped pixel clusters and dark 2px outlines at final game resolution. 3/4 view and upper-left lighting where relevant. DAY 11-15 theme: cozy friendly toy-soldier battlefield tent cafe, olive green khaki sandy beige weathered wood warm gray, amber lantern accents and faded red. Still welcoming and clearly a CAFE. No text, numerals, real flags, brands, weapons, people, gore, corpses, violence, photorealism, smooth shading or excessive detail. Transparent 128x128 vertical divider segment viewed from above at same original angle, occupied x4..123 y0..127. Replace plants with closely packed stacked khaki sandbags inside narrow olive wooden side rails, full continuous strip top to bottom. Must repeat vertically, no end caps. No plants.
```

생성 원본: `C:/Users/k9425/.codex/generated_images/01a2806e-debe-7240-83b3-b054c40b0e0d/exec-ab9c3a5e-5d55-4841-aef2-5f69b432370a.png`.

후처리·검수: 원본 점유 [4,124)×[0,128) 고정. 모래주머니·양쪽 레일, 위아래 경계 RGBA 동일.

### Stool.png

```text
Production Unity sprites for a cozy Korean pixel art cafe game. Crisp stepped pixel outlines; warm walnut, honey gold and cream palette; transparent backgrounds; fully visible edges with padding. Use case: style-transfer. Create ONE replacement sprite for the supplied original image, preserving its camera, silhouette proportions, visual occupied bounds, chunky 2-4px stepped pixel clusters and dark 2px outlines at final game resolution. 3/4 view and upper-left lighting where relevant. DAY 11-15 theme: cozy friendly toy-soldier battlefield tent cafe, olive green khaki sandy beige weathered wood warm gray, amber lantern accents and faded red. Still welcoming and clearly a CAFE. No text, numerals, real flags, brands, weapons, people, gore, corpses, violence, photorealism, smooth shading or excessive detail. Transparent 96x128 sprite, occupied x4..91 y4..123. Cute short warm-gray olive steel drum barrel cafe stool, faded red circular padded top, same original oval seat top at y4..43, straight cylindrical body to floor y123, cozy upcycled military cafe. No text on drum.
```

생성 원본: `C:/Users/k9425/.codex/generated_images/01a2806e-debe-7240-83b3-b054c40b0e0d/exec-0aa1b018-9461-4766-878f-8d3cf1dce2b9.png`.

후처리·검수: 좌판 부분 크기 조정으로 최대 폭 시작 y21 = 원본 y21. 드럼통 본체·붉은 쿠션, 바닥 y123.

### ChairLeft.png

```text
Production Unity sprites for a cozy Korean pixel art cafe game. Crisp stepped pixel outlines; warm walnut, honey gold and cream palette; transparent backgrounds; fully visible edges with padding. Use case: style-transfer. Create ONE replacement sprite for the supplied original image, preserving its camera, silhouette proportions, visual occupied bounds, chunky 2-4px stepped pixel clusters and dark 2px outlines at final game resolution. 3/4 view and upper-left lighting where relevant. DAY 11-15 theme: cozy friendly toy-soldier battlefield tent cafe, olive green khaki sandy beige weathered wood warm gray, amber lantern accents and faded red. Still welcoming and clearly a CAFE. No text, numerals, real flags, brands, weapons, people, gore, corpses, violence, photorealism, smooth shading or excessive detail. Transparent 96x128 sprite occupied x4..91 y4..123. Replace original chair with folding khaki canvas field chair with olive metal X legs. Keep exact original orientation, backrest on LEFT, seat facing RIGHT. Backrest top y4, oval-ish rectangular perspective canvas seat y56..84, feet bottom y123. Same overall width, no arms, silhouette should read cafe chair, not tall throne.
```

생성 원본: `C:/Users/k9425/.codex/generated_images/01a2806e-debe-7240-83b3-b054c40b0e0d/exec-b128842a-c087-43d2-9cda-e256fab3f0bc.png`.

후처리·검수: 좌판의 최대 폭 시작 y63 = 원본 y63. 바닥 y123, 전체 폭88px.

### ChairRight.png

ChairLeft 완성본의 좌우 반전. 별도 image_gen 호출 없음. 전체 RGBA가 정확한 반전인지 검사했다.

후처리·검수: 원본 캔버스·점유 상자·바닥선 정렬. 최종 연락판과 맵 조합에서 형태·배경 잔여물·테마와 배치를 확인했다.

### ChairFront.png

```text
Production Unity sprites for a cozy Korean pixel art cafe game. Crisp stepped pixel outlines; warm walnut, honey gold and cream palette; transparent backgrounds; fully visible edges with padding. Use case: style-transfer. Create ONE replacement sprite for the supplied original image, preserving its camera, silhouette proportions, visual occupied bounds, chunky 2-4px stepped pixel clusters and dark 2px outlines at final game resolution. 3/4 view and upper-left lighting where relevant. DAY 11-15 theme: cozy friendly toy-soldier battlefield tent cafe, olive green khaki sandy beige weathered wood warm gray, amber lantern accents and faded red. Still welcoming and clearly a CAFE. No text, numerals, real flags, brands, weapons, people, gore, corpses, violence, photorealism, smooth shading or excessive detail. Transparent 96x128 sprite occupied x4..91 y4..123. Front-view khaki canvas folding field chair with olive steel X legs, symmetric, keep original backrest top y4 and original seat y56..84, feet bottom y123. Seat clear and broad, no arms.
```

생성 원본: `C:/Users/k9425/.codex/generated_images/01a2806e-debe-7240-83b3-b054c40b0e0d/exec-0808c27c-b624-4ade-a74e-6fc23ac7a696.png`.

후처리·검수: 상하 부분 크기를 조정하여 좌판 최대 폭 시작 y67 = 원본 y67. 바닥 y123, 전체 폭88px.

### Table.png

```text
Production Unity sprites for a cozy Korean pixel art cafe game. Crisp stepped pixel outlines; warm walnut, honey gold and cream palette; transparent backgrounds; fully visible edges with padding. Use case: style-transfer. Create ONE replacement sprite for the supplied original image, preserving its camera, silhouette proportions, visual occupied bounds, chunky 2-4px stepped pixel clusters and dark 2px outlines at final game resolution. 3/4 view and upper-left lighting where relevant. DAY 11-15 theme: cozy friendly toy-soldier battlefield tent cafe, olive green khaki sandy beige weathered wood warm gray, amber lantern accents and faded red. Still welcoming and clearly a CAFE. No text, numerals, real flags, brands, weapons, people, gore, corpses, violence, photorealism, smooth shading or excessive detail. Transparent 256x192 replacement table sprite. CRITICAL preserve original EXACT trapezoidal SQUARE tabletop polygon, corners approximately (36,44),(220,44),(251,111),(4,111); tabletop thickness down to y123. Keep original four legs to y187, total occupied x4..251 y44..187, large empty transparent space above y44. Warm ammo crate wooden tabletop with subtle plank braces, rough log legs. NOTHING on tabletop. NOT round, NOT isometric diamond, do not raise surface. Same perspective as original.
```

생성 원본: `C:/Users/k9425/.codex/generated_images/01a2806e-debe-7240-83b3-b054c40b0e0d/exec-e89f28e2-264a-429a-ae89-bfcded5ba299.png`.

후처리·검수: 생성 상판·하부를 나누어 최근접 크기 조정. 원본 y44~123의 상판 알파 마스크를 그대로 고정(차이 0px). 빈 상판 확인. 바닥 y187.

### Booth.png

```text
Production Unity sprites for a cozy Korean pixel art cafe game. Crisp stepped pixel outlines; warm walnut, honey gold and cream palette; transparent backgrounds; fully visible edges with padding. Use case: style-transfer. Create ONE replacement sprite for the supplied original image, preserving its camera, silhouette proportions, visual occupied bounds, chunky 2-4px stepped pixel clusters and dark 2px outlines at final game resolution. 3/4 view and upper-left lighting where relevant. DAY 11-15 theme: cozy friendly toy-soldier battlefield tent cafe, olive green khaki sandy beige weathered wood warm gray, amber lantern accents and faded red. Still welcoming and clearly a CAFE. No text, numerals, real flags, brands, weapons, people, gore, corpses, violence, photorealism, smooth shading or excessive detail. Transparent 336x256 sprite occupied x4..331 y4..251. EXACT same composition as original: small ROUND wood pedestal cafe table at LEFT x4..139, low olive canvas upholstered booth bench at RIGHT x148..331, tall bench back on right edge top y4, sitting surface near y145, feet y251. Warm worn wood frame, khaki piping, small faded red stitch accents. Keep tall back facing left and table visible.
```

생성 원본: `C:/Users/k9425/.codex/generated_images/01a2806e-debe-7240-83b3-b054c40b0e0d/exec-c4524f31-1947-4c74-af7f-886c904fef51.png`.

후처리·검수: 원본 캔버스·점유 상자·바닥선 정렬. 최종 연락판과 맵 조합에서 형태·배경 잔여물·테마와 배치를 확인했다.

### WindowHallMorning.png

```text
Production Unity sprites for a cozy Korean pixel art cafe game. Crisp stepped pixel outlines; warm walnut, honey gold and cream palette; transparent backgrounds; fully visible edges with padding. Make ONE fully opaque 256x160 reinforced wood window sprite. Keep original frame layout three columns and two rows, pixel for pixel style. Through ALL SIX PANES show ONLY sky, blocky small clouds, FAR DISTANT empty olive sand hills, a thin barbed wire fence across bottom and two distant soft gray smoke columns. Entire scene behind window is FAR AWAY. NO tents, no buildings, no cafe, no furniture, no lanterns, no objects or plants or people. Soft warm morning sky, chunky step pixel style. Frame reaches all four edges. Upper-left lighting, warm olive khaki sand wood steel gray palette. No text, numbers, actual flags, brands or weapons.
```

생성 원본: `C:\Users\k9425\.codex\generated_images\01a2806e-debe-7240-83b3-b054c40b0e0d\exec-620c7e13-d0ed-4439-98d8-029d688cc88c.png`.

후처리·검수: 불필요한 근거리 천막 시안을 폐기하고 먼 언덕·철조망·연기·하늘만 있는 풍경으로 재생성. 나머지 두 시간대의 단일 기준.

### WindowHallNoon.png

WindowHallMorning의 풍경 픽셀만 RGB × (0.88, 1.03, 1.16) + (0, 3, 8)로 치환. 창틀 픽셀은 고정. 별도 생성 호출 없음.

후처리·검수: 원본 캔버스·점유 상자·바닥선 정렬. 최종 연락판과 맵 조합에서 형태·배경 잔여물·테마와 배치를 확인했다.

### WindowHallSunset.png

WindowHallMorning의 풍경 픽셀만 RGB × (1.05, 0.77, 0.86) + (15, 0, 10)로 치환. 창틀 픽셀은 고정. 별도 생성 호출 없음.

후처리·검수: 원본 캔버스·점유 상자·바닥선 정렬. 최종 연락판과 맵 조합에서 형태·배경 잔여물·테마와 배치를 확인했다.

### Decor/Chalkboard.png

```text
Production Unity sprites for a cozy Korean pixel art cafe game. Crisp stepped pixel outlines; warm walnut, honey gold and cream palette; transparent backgrounds; fully visible edges with padding. Use case: style-transfer. Create ONE replacement sprite for the supplied original image, preserving its camera, silhouette proportions, visual occupied bounds, chunky 2-4px stepped pixel clusters and dark 2px outlines at final game resolution. 3/4 view and upper-left lighting where relevant. DAY 11-15 theme: cozy friendly toy-soldier battlefield tent cafe, olive green khaki sandy beige weathered wood warm gray, amber lantern accents and faded red. Still welcoming and clearly a CAFE. No text, numerals, real flags, brands, weapons, people, gore, corpses, violence, photorealism, smooth shading or excessive detail. Transparent 256x192 sprite occupied x4..251 y28..187, preserve original board rectangle and thick wood frame. Replace content with friendly field cafe tactical map in olive chalkboard, sandy hill contour lines, THREE simple arrows and coffee bean markers, tiny cup symbol. Absolutely NO writing, pseudo-writing, letters or numbers, no weapon symbols. Entire inside of board opaque.
```

생성 원본: `C:/Users/k9425/.codex/generated_images/01a2806e-debe-7240-83b3-b054c40b0e0d/exec-4feabe2e-c149-4325-b432-162ddf9d8f1b.png`.

후처리·검수: 원본 캔버스·점유 상자·바닥선 정렬. 최종 개별 연락판에서 테마·잘림·배경 잔여물·글자 없음 확인. 장식 내부는 완전 불투명이다.

### Decor/PosterCoffee.png

```text
Production Unity sprites for a cozy Korean pixel art cafe game. Crisp stepped pixel outlines; warm walnut, honey gold and cream palette; transparent backgrounds; fully visible edges with padding. Use case: style-transfer. Create ONE replacement sprite for the supplied original image, preserving its camera, silhouette proportions, visual occupied bounds, chunky 2-4px stepped pixel clusters and dark 2px outlines at final game resolution. 3/4 view and upper-left lighting where relevant. DAY 11-15 theme: cozy friendly toy-soldier battlefield tent cafe, olive green khaki sandy beige weathered wood warm gray, amber lantern accents and faded red. Still welcoming and clearly a CAFE. No text, numerals, real flags, brands, weapons, people, gore, corpses, violence, photorealism, smooth shading or excessive detail. Transparent 128x176 sprite occupied x9..118 y4..171. Vintage recruitment-style poster but only a large charming steaming coffee cup with olive sunburst and faded red geometric bands on cream paper in wooden frame. No people and absolutely no writing, numbers, letters, national insignia. Poster interior fully opaque.
```

생성 원본: `C:/Users/k9425/.codex/generated_images/01a2806e-debe-7240-83b3-b054c40b0e0d/exec-79d75122-219b-4e9a-9b8f-2ce7dfa1a601.png`.

후처리·검수: 원본 캔버스·점유 상자·바닥선 정렬. 최종 개별 연락판에서 테마·잘림·배경 잔여물·글자 없음 확인. 장식 내부는 완전 불투명이다.

### Decor/FrameBotanical.png

```text
Production Unity sprites for a cozy Korean pixel art cafe game. Crisp stepped pixel outlines; warm walnut, honey gold and cream palette; transparent backgrounds; fully visible edges with padding. Use case: style-transfer. Create ONE replacement sprite for the supplied original image, preserving its camera, silhouette proportions, visual occupied bounds, chunky 2-4px stepped pixel clusters and dark 2px outlines at final game resolution. 3/4 view and upper-left lighting where relevant. DAY 11-15 theme: cozy friendly toy-soldier battlefield tent cafe, olive green khaki sandy beige weathered wood warm gray, amber lantern accents and faded red. Still welcoming and clearly a CAFE. No text, numerals, real flags, brands, weapons, people, gore, corpses, violence, photorealism, smooth shading or excessive detail. Transparent 96x128 sprite occupied x10..84 y4..123. Small wooden display frame on sandy cream backing, centered coffee-bean-shaped bronze medal with faded red and khaki ribbon. No botanical plant, no star insignia, no text or numbers. Interior fully opaque.
```

생성 원본: `C:/Users/k9425/.codex/generated_images/01a2806e-debe-7240-83b3-b054c40b0e0d/exec-d0dc9917-4121-4e7a-8e87-b3f4254f1215.png`.

후처리·검수: 원본 캔버스·점유 상자·바닥선 정렬. 최종 개별 연락판에서 테마·잘림·배경 잔여물·글자 없음 확인. 장식 내부는 완전 불투명이다.

### Decor/WallClock.png

```text
Production Unity sprites for a cozy Korean pixel art cafe game. Crisp stepped pixel outlines; warm walnut, honey gold and cream palette; transparent backgrounds; fully visible edges with padding. Use case: style-transfer. Create ONE replacement sprite for the supplied original image, preserving its camera, silhouette proportions, visual occupied bounds, chunky 2-4px stepped pixel clusters and dark 2px outlines at final game resolution. 3/4 view and upper-left lighting where relevant. DAY 11-15 theme: cozy friendly toy-soldier battlefield tent cafe, olive green khaki sandy beige weathered wood warm gray, amber lantern accents and faded red. Still welcoming and clearly a CAFE. No text, numerals, real flags, brands, weapons, people, gore, corpses, violence, photorealism, smooth shading or excessive detail. Transparent 96x96 sprite occupied x4..91 y4..91. Round chunky olive steel military wall clock, sandy cream dial with ONLY simple tick marks, two warm black hands, tiny rivets. NO numerals letters brands. Clock dial fully opaque.
```

생성 원본: `C:/Users/k9425/.codex/generated_images/01a2806e-debe-7240-83b3-b054c40b0e0d/exec-238c397a-632e-4fbc-9927-11691aed0e2e.png`.

후처리·검수: 원본 캔버스·점유 상자·바닥선 정렬. 최종 개별 연락판에서 테마·잘림·배경 잔여물·글자 없음 확인. 장식 내부는 완전 불투명이다.

### Decor/KitchenShelf.png

```text
Production Unity sprites for a cozy Korean pixel art cafe game. Crisp stepped pixel outlines; warm walnut, honey gold and cream palette; transparent backgrounds; fully visible edges with padding. Use case: style-transfer. Create ONE replacement sprite for the supplied original image, preserving its camera, silhouette proportions, visual occupied bounds, chunky 2-4px stepped pixel clusters and dark 2px outlines at final game resolution. 3/4 view and upper-left lighting where relevant. DAY 11-15 theme: cozy friendly toy-soldier battlefield tent cafe, olive green khaki sandy beige weathered wood warm gray, amber lantern accents and faded red. Still welcoming and clearly a CAFE. No text, numerals, real flags, brands, weapons, people, gore, corpses, violence, photorealism, smooth shading or excessive detail. Transparent 256x96 sprite occupied x14..241 y4..91. Same original long wooden wall shelf, upper items and small brackets below. Friendly unlabelled olive canned food tins, khaki canteen, cream and faded red ceramic mugs. No plants, no text logos or digits. All items closed solid, no transparent holes in handles (dark solid handle centers).
```

생성 원본: `C:/Users/k9425/.codex/generated_images/01a2806e-debe-7240-83b3-b054c40b0e0d/exec-7faf8288-3408-49c9-b4d4-51ffa5fe16d8.png`.

후처리·검수: 원본 캔버스·점유 상자·바닥선 정렬. 최종 개별 연락판에서 테마·잘림·배경 잔여물·글자 없음 확인. 장식 내부는 완전 불투명이다.

### Decor/PendantLampOff.png

```text
Production Unity sprites for a cozy Korean pixel art cafe game. Crisp stepped pixel outlines; warm walnut, honey gold and cream palette; transparent backgrounds; fully visible edges with padding. Use case: style-transfer. Create ONE replacement sprite for the supplied original image, preserving its camera, silhouette proportions, visual occupied bounds, chunky 2-4px stepped pixel clusters and dark 2px outlines at final game resolution. 3/4 view and upper-left lighting where relevant. DAY 11-15 theme: cozy friendly toy-soldier battlefield tent cafe, olive green khaki sandy beige weathered wood warm gray, amber lantern accents and faded red. Still welcoming and clearly a CAFE. No text, numerals, real flags, brands, weapons, people, gore, corpses, violence, photorealism, smooth shading or excessive detail. Transparent 96x224 sprite. CRITICAL thin hanging cord centered x48 begins at y0 and ends around y154; small squat suspended military lantern body ONLY within x15..80 y154..213, original bulb centered x48 y202. Keep original very long cord and small bottom fixture proportions. Olive iron lantern hood, warm steel protective casing, OFF bulb glass beige dim. All glass solid opaque, no transparent cage holes. Actual transparent background outside cord and fixture.
```

생성 원본: `C:/Users/k9425/.codex/generated_images/01a2806e-debe-7240-83b3-b054c40b0e0d/exec-a04b58c5-b71e-484c-8d39-e795a9a1c5c3.png`.

후처리·검수: 줄 y0 시작. 등기구 y146~213, 유리/전구는 y198~211에 맞춰 원본 전구 중심 y205 부근 정렬. 바닥 y213.

### Decor/PendantLampOn.png

PendantLampOff의 전구 영역 [36,61)×[198,212) 안 밝은 유리색만 호박색으로 점등. 별도 생성 호출 없음. 실제 변경 범위 [36,60)×[198,211).

후처리·검수: 원본 캔버스·점유 상자·바닥선 정렬. 최종 개별 연락판에서 테마·잘림·배경 잔여물·글자 없음 확인. 장식 내부는 완전 불투명이다.

### Decor/WallSconceOff.png

```text
Production Unity sprites for a cozy Korean pixel art cafe game. Crisp stepped pixel outlines; warm walnut, honey gold and cream palette; transparent backgrounds; fully visible edges with padding. Use case: style-transfer. Create ONE replacement sprite for the supplied original image, preserving its camera, silhouette proportions, visual occupied bounds, chunky 2-4px stepped pixel clusters and dark 2px outlines at final game resolution. 3/4 view and upper-left lighting where relevant. DAY 11-15 theme: cozy friendly toy-soldier battlefield tent cafe, olive green khaki sandy beige weathered wood warm gray, amber lantern accents and faded red. Still welcoming and clearly a CAFE. No text, numerals, real flags, brands, weapons, people, gore, corpses, violence, photorealism, smooth shading or excessive detail. Transparent 64x96 sprite occupied x10..53 y10..85. Small wall mounted olive army lantern, bracket attached upper-right, warm metal casing and dim cream OFF glass, lamp bulb centered around x30 y70, same position as original. Glass opaque, no transparent holes inside lantern. No external light halo.
```

생성 원본: `C:/Users/k9425/.codex/generated_images/01a2806e-debe-7240-83b3-b054c40b0e0d/exec-09c80049-4287-42bc-9c41-800d6026262e.png`.

후처리·검수: 원본 캔버스·점유 상자·바닥선 정렬. 최종 개별 연락판에서 테마·잘림·배경 잔여물·글자 없음 확인. 장식 내부는 완전 불투명이다.

### Decor/WallSconceOn.png

WallSconceOff의 전구 [23,39)×[77,86) 색만 점등하고 원본 On의 전구 발광 외형을 y70 아래에서 반영. 별도 생성 호출 없음. 원본 On과 Off의 외곽/바닥선이 달라 각각을 유지했다. 변경 범위 [5,56)×[70,91), 그 밖 본체 동일.

후처리·검수: 원본 캔버스·점유 상자·바닥선 정렬. 최종 개별 연락판에서 테마·잘림·배경 잔여물·글자 없음 확인. 장식 내부는 완전 불투명이다.

### Decor/VineTop.png

```text
Production Unity sprites for a cozy Korean pixel art cafe game. Crisp stepped pixel outlines; warm walnut, honey gold and cream palette; transparent backgrounds; fully visible edges with padding. Use case: style-transfer. Create ONE replacement sprite for the supplied original image, preserving its camera, silhouette proportions, visual occupied bounds, chunky 2-4px stepped pixel clusters and dark 2px outlines at final game resolution. 3/4 view and upper-left lighting where relevant. DAY 11-15 theme: cozy friendly toy-soldier battlefield tent cafe, olive green khaki sandy beige weathered wood warm gray, amber lantern accents and faded red. Still welcoming and clearly a CAFE. No text, numerals, real flags, brands, weapons, people, gore, corpses, violence, photorealism, smooth shading or excessive detail. Transparent 256x96 sprite occupied x0..255 y4..91. Replace vine with hanging camouflage net draped from top across full width, irregular short hanging scallops, khaki olive sandy fabric patches and dark drawn net strands. Net is SOLID opaque fabric silhouette with dark painted mesh, NEVER transparent holes. Top support at y4, hanging down to y91. Cozy chunky pixel style.
```

생성 원본: `C:/Users/k9425/.codex/generated_images/01a2806e-debe-7240-83b3-b054c40b0e0d/exec-af3fe541-70d9-418f-b798-8fee34e01deb.png`.

후처리·검수: 원본 캔버스·점유 상자·바닥선 정렬. 최종 개별 연락판에서 테마·잘림·배경 잔여물·글자 없음 확인. 장식 내부는 완전 불투명이다.

### Decor/VineHang.png

```text
Production Unity sprites for a cozy Korean pixel art cafe game. Crisp stepped pixel outlines; warm walnut, honey gold and cream palette; transparent backgrounds; fully visible edges with padding. Use case: style-transfer. Create ONE replacement sprite for the supplied original image, preserving its camera, silhouette proportions, visual occupied bounds, chunky 2-4px stepped pixel clusters and dark 2px outlines at final game resolution. 3/4 view and upper-left lighting where relevant. DAY 11-15 theme: cozy friendly toy-soldier battlefield tent cafe, olive green khaki sandy beige weathered wood warm gray, amber lantern accents and faded red. Still welcoming and clearly a CAFE. No text, numerals, real flags, brands, weapons, people, gore, corpses, violence, photorealism, smooth shading or excessive detail. Transparent 128x256 sprite occupied x10..117 y4..251. Long hanging camouflage net from top, broad folded khaki olive patchwork fabric upper area narrowing to hanging tail at bottom. Net is opaque cloth with dark painted mesh lines, NO transparent holes inside net, only outside silhouette transparent. Same vertical proportions as original hanging vine.
```

생성 원본: `C:/Users/k9425/.codex/generated_images/01a2806e-debe-7240-83b3-b054c40b0e0d/exec-d423d6c0-64cf-446b-a240-7beb58a79fa8.png`.

후처리·검수: 원본 캔버스·점유 상자·바닥선 정렬. 최종 개별 연락판에서 테마·잘림·배경 잔여물·글자 없음 확인. 장식 내부는 완전 불투명이다.

## 폐기한 1차 시안 프롬프트

다음 7개 파일은 검수 후 재생성했다. 폐기 시안은 저장소에 넣지 않았다.

### BarSegment.png — 폐기 시안

```text
Production Unity sprites for a cozy Korean pixel art cafe game. Crisp stepped pixel outlines; warm walnut, honey gold and cream palette; transparent backgrounds; fully visible edges with padding. Use case: style-transfer. Create ONE replacement sprite for the supplied original image, preserving its camera, silhouette proportions, visual occupied bounds, chunky 2-4px stepped pixel clusters and dark 2px outlines at final game resolution. 3/4 view and upper-left lighting where relevant. DAY 11-15 theme: cozy friendly toy-soldier battlefield tent cafe, olive green khaki sandy beige weathered wood warm gray, amber lantern accents and faded red. Still welcoming and clearly a CAFE. No text, numerals, real flags, brands, weapons, people, gore, corpses, violence, photorealism, smooth shading or excessive detail. Transparent 128x160 cafe window bar segment. EXACT original full-width rectangular profile: occupied x0..127 y4..155, upper tabletop extends y4..64, lower straight front to y155. Warm ammo-crate wooden counter top and olive steel paneled front with rivets. Side edges seamless horizontally, no side legs or end cap. No perspective rotation.
```

### Counter.png — 폐기 시안

```text
Production Unity sprites for a cozy Korean pixel art cafe game. Crisp stepped pixel outlines; warm walnut, honey gold and cream palette; transparent backgrounds; fully visible edges with padding. Use case: style-transfer. Create ONE replacement sprite for the supplied original image, preserving its camera, silhouette proportions, visual occupied bounds, chunky 2-4px stepped pixel clusters and dark 2px outlines at final game resolution. 3/4 view and upper-left lighting where relevant. DAY 11-15 theme: cozy friendly toy-soldier battlefield tent cafe, olive green khaki sandy beige weathered wood warm gray, amber lantern accents and faded red. Still welcoming and clearly a CAFE. No text, numerals, real flags, brands, weapons, people, gore, corpses, violence, photorealism, smooth shading or excessive detail. Opaque 128x128 counter tile front view. EXACT original geometry: upper 35px is horizontal worn warm ammo-crate wooden countertop, lower 93px muted olive metal front panel with rivets and wood bracing. Repeats horizontally with no side frame, straight top and bottom edges.
```

### Door.png — 폐기 시안

```text
Production Unity sprites for a cozy Korean pixel art cafe game. Crisp stepped pixel outlines; warm walnut, honey gold and cream palette; transparent backgrounds; fully visible edges with padding. Use case: style-transfer. Create ONE replacement sprite for the supplied original image, preserving its camera, silhouette proportions, visual occupied bounds, chunky 2-4px stepped pixel clusters and dark 2px outlines at final game resolution. 3/4 view and upper-left lighting where relevant. DAY 11-15 theme: cozy friendly toy-soldier battlefield tent cafe, olive green khaki sandy beige weathered wood warm gray, amber lantern accents and faded red. Still welcoming and clearly a CAFE. No text, numerals, real flags, brands, weapons, people, gore, corpses, violence, photorealism, smooth shading or excessive detail. Opaque 128x128 square entrance door tile in exactly original front view rectangular frame. A warm wooden door surrounded by rolled khaki tent flaps, olive iron hinges, tiny amber handle, coffee-bean emblem without words. Door closed, no transparent holes, no window needed.
```

### WallKitchen.png — 폐기 시안

```text
Production Unity sprites for a cozy Korean pixel art cafe game. Crisp stepped pixel outlines; warm walnut, honey gold and cream palette; transparent backgrounds; fully visible edges with padding. Use case: style-transfer. Create ONE replacement sprite for the supplied original image, preserving its camera, silhouette proportions, visual occupied bounds, chunky 2-4px stepped pixel clusters and dark 2px outlines at final game resolution. 3/4 view and upper-left lighting where relevant. DAY 11-15 theme: cozy friendly toy-soldier battlefield tent cafe, olive green khaki sandy beige weathered wood warm gray, amber lantern accents and faded red. Still welcoming and clearly a CAFE. No text, numerals, real flags, brands, weapons, people, gore, corpses, violence, photorealism, smooth shading or excessive detail. Opaque 128x128 kitchen wall LOWER row front view, riveted muted olive steel plates below khaki tent canvas, sandy baseboard at bottom, calm low contrast, horizontal repeat no side borders, top edge khaki canvas.
```

### WallKitchenUpper.png — 폐기 시안

```text
Production Unity sprites for a cozy Korean pixel art cafe game. Crisp stepped pixel outlines; warm walnut, honey gold and cream palette; transparent backgrounds; fully visible edges with padding. Use case: style-transfer. Create ONE replacement sprite for the supplied original image, preserving its camera, silhouette proportions, visual occupied bounds, chunky 2-4px stepped pixel clusters and dark 2px outlines at final game resolution. 3/4 view and upper-left lighting where relevant. DAY 11-15 theme: cozy friendly toy-soldier battlefield tent cafe, olive green khaki sandy beige weathered wood warm gray, amber lantern accents and faded red. Still welcoming and clearly a CAFE. No text, numerals, real flags, brands, weapons, people, gore, corpses, violence, photorealism, smooth shading or excessive detail. Opaque 128x128 kitchen wall UPPER row front view, khaki tent fabric and narrow riveted olive metal reinforcement at top; bottom edge plain khaki fabric to meet lower wall. Calm low contrast, horizontal repeat no side borders.
```

### WallPlain.png — 폐기 시안

```text
Production Unity sprites for a cozy Korean pixel art cafe game. Crisp stepped pixel outlines; warm walnut, honey gold and cream palette; transparent backgrounds; fully visible edges with padding. Use case: style-transfer. Create ONE replacement sprite for the supplied original image, preserving its camera, silhouette proportions, visual occupied bounds, chunky 2-4px stepped pixel clusters and dark 2px outlines at final game resolution. 3/4 view and upper-left lighting where relevant. DAY 11-15 theme: cozy friendly toy-soldier battlefield tent cafe, olive green khaki sandy beige weathered wood warm gray, amber lantern accents and faded red. Still welcoming and clearly a CAFE. No text, numerals, real flags, brands, weapons, people, gore, corpses, violence, photorealism, smooth shading or excessive detail. Opaque 128x128 wall UPPER row front view. Khaki tent canvas with slight chunky folds and seams, olive-brown wooden beam in top 24px, flat pale khaki bottom edge meeting lower wall. Horizontal repeat, no side borders, low contrast.
```

### WindowHallMorning.png — 폐기 시안

```text
Production Unity sprites for a cozy Korean pixel art cafe game. Crisp stepped pixel outlines; warm walnut, honey gold and cream palette; transparent backgrounds; fully visible edges with padding. Use case: style-transfer. Create ONE replacement sprite for the supplied original image, preserving its camera, silhouette proportions, visual occupied bounds, chunky 2-4px stepped pixel clusters and dark 2px outlines at final game resolution. 3/4 view and upper-left lighting where relevant. DAY 11-15 theme: cozy friendly toy-soldier battlefield tent cafe, olive green khaki sandy beige weathered wood warm gray, amber lantern accents and faded red. Still welcoming and clearly a CAFE. No text, numerals, real flags, brands, weapons, people, gore, corpses, violence, photorealism, smooth shading or excessive detail. Opaque 256x160 window sprite same original entire-canvas rectangle, reinforced warm wooden frame with identical three columns and two rows of panes. Outside: peaceful distant sandy olive hills, tiny fence with barbed wire silhouette, two soft gray faraway smoke columns, pale warm morning sky and small blocky clouds. Cozy safe interior viewpoint. No plant pot, no figures, no flags. Thick stepped pixel art, no text.
```

## 최종 검수

- Python 비교: PNG 31/31 크기·RGBA·원본 점유 상자·바닥선 일치, 알파0/255 및 투명 RGB0 통과. 불투명 타일9/9 통과.
- 가로 반복 경계: Floor, FloorKitchen, WallTop, Wall, WallPlain, WallKitchen, WallKitchenUpper, Counter, BarSegment의 양끝 RGBA 차이0.
- 세로 반복 경계: Floor, FloorKitchen, WallTop, PlanterSegment의 양끝 RGBA 차이0. 홀/주방 두 줄 벽 접합2쌍 차이0.
- Table y44~123 상판 마스크 차이0px. ChairLeft/Front/Stool 좌판 최대 폭 시작 y는 원본과 각각63/67/21로 일치. ChairRight는 ChairLeft 전체 RGBA의 정확한 좌우 반전.
- Window 3장의 창틀 픽셀 차이0. 같은 픽셀 위치에서 풍경색만 바꿨다. Pendant On/Off는 줄·갓·본체가 동일하며 전구만 바꿨다. WallSconce는 원본의 On 전구 발광 영역 때문에 Off보다 외곽이 크며, 원본별 바닥선85/90을 각각 유지했다. 본체는 동일하다.
- 장식11장의 폐쇄된 투명 구멍0. 가장자리 잘림·배경 잔여물·문자·숫자·상표·실제 국기·폭력 표현 없음 육안 확인. 이번 산출물에는 새 인물 이미지가 없다. 맵의 플레이어는 원본을 그대로 사용했다.
- 타일9종을 각각4×4로 합성한 `repeat_4x4.png`와 두 줄 벽/바/칸막이 반복 `joins.png`를 직접 열어 확인했다.
- `battle_map.png` (3712×4144): 같은29×16 타일 맵 좌표·PPU128을 사용한 원본(위)/전장(아래) 비교. CafeSceneBuilder 읽기 전용 참조: Dx3/Dy1, Bottom Center 기준, 창문·벽장식·카운터·테이블9개와 의자·바·부스4개, 원본 기기·번호표·쟁반·플레이어를 함께 합성했다. 쟁반이 상판에 놓이는 위치, 가구 바닥선, 캐릭터·기기와 바닥/벽 대비를 직접 확인했다. Unity 렌더링을 실행한 결과는 아니며 정렬 확인용 Pillow 합성이다.
- 검수 파일: `C:/Users/k9425/AppData/Local/Temp/cafe-theme/battle_map.png`, `repeat_4x4.png`, `joins.png`, `processed_contact.png`, 수치 보고 `validation.json`.

## 남은 확인

알려진 이미지 규격 문제는 없다. Unity 실기 임포트·Play 테스트는 하지 않았다. Unity6000.6.4f1에서 새 파일을 임포트해 .meta를 Unity가 생성하게 하고, Sprite Single / PPU128 / Point / Mip Maps 끔 / Alpha Is Transparency 켬 / 타일은 Center, 나머지는 Bottom Center 기준을 확인한다. 씬 배치·기존 빌더 실행은 다른 작업과 충돌할 수 있으므로 이 아트 작업에서는 수행하지 않았다.
