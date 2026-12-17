# DAY 6~10 회사 카페 생성 기록

- 생성일: 2026-12-17
- 도구: 내장 image_gen(원화), Python 3 / Pillow / NumPy(최근접 크기 정규화, 알파 임계값 160, 투명 RGB 0, 외곽·바닥선·색상 파생 및 비교 검수).
- 스타일 참조: `Assets/_Project/Art/Sprites/Cafe/`의 동일 이름 원본 31장. 원본을 읽기 전용으로 모은 임시 `reference.png`를 모든 image_gen 호출의 referenced_image_paths로 제공했다.
- 참조 시트: `C:/Users/k9425/AppData/Local/Temp/cafe-theme/reference.png`.
- 요청에 따른 테마 팔레트: 청회색·스틸 블루·밝은 회색·크림·밝은 오크·머스터드. 원본과 같은 계단형 외곽선과 좌상단 광원. 글자·숫자·로고 없음.
- 생성 요청 28회: 최종 채택 원화 26장 + 카운터/벽등 재생성 전 폐기 원화 2장. 좌우 의자·창 시간대·조명 On 파생 5장은 Pillow로 같은 픽셀 구조를 공유하도록 만들었다.
- 모든 최종 PNG는 RGBA, 알파 0/255이며 투명 픽셀 RGB는 0. 타일 9장과 창문은 완전 불투명. 장식의 닫힌 투명 구멍은 외부 flood fill 검사 후 인접 불투명 색으로 메웠다.
- 최종 파일만 이 폴더 및 Decor/에 신규 저장. 원본, 코드, 씬, 프리팹, .asset, .meta, docs/ 수정 없음. 커밋 및 저장소 검사 스크립트 실행 없음.

## 검수

- 31장 모두 원본과 캔버스 크기 및 마지막 불투명 픽셀 y 일치. 가구 8장 모두 원본과 전체 폭 및 좌우 범위 일치.
- 테이블 상판 y44~123의 불투명 영역은 원본과 0px 차이. 원본 쟁반(0.82배)과 번호표를 동일한 바닥 기준 위치에 올려 육안 확인했다.
- ChairRight는 ChairLeft의 정확한 좌우 반전. 의자 좌판은 원본의 색상 구간과 비교해 위 기록의 높이로 맞췄다.
- 창문은 한 원화에서 색만 파생했으며 창틀·구름·건물 위치와 알파가 같다.
- 펜던트 On/Off 차이는 전구 90px뿐이다. 벽등 차이는 하단 LED 발광면만이며, 원본 On/Off 바닥선 차이 5px도 이 발광면에서 유지한다.
- 9개 타일을 각각 4×4 반복해 직접 열어 확인했다. 바·카운터 가로 경계, 화분 세로 경계, 위/아래 벽의 접합 픽셀 일치 검사 통과. 벽 몰딩과 문은 용도상 반복에 의한 형태가 보이는 것이 정상이며, 실제 두 줄 벽 조합도 별도로 확인했다.
- 실제 맵형 비교 이미지: `C:/Users/k9425/AppData/Local/Temp/cafe-theme/office_map.png` (4096×1450). 왼쪽 원본, 오른쪽 회사 카페. 128px 단위의 같은 배치에 바닥·두 줄 벽·창문·장식·카운터·테이블/의자·바·부스를 합성했다. 원본 기기·쟁반·번호표·주인공도 함께 표시했다.
- 반복 검수: `C:/Users/k9425/AppData/Local/Temp/cafe-theme/tile_repeat.png` (1536×1620).
- 확대 육안 검수: 잘림, 배경 잔여물, 가구 방향, 테이블 위 오버레이와의 정합, 캐릭터/기기 대비를 확인했다. 새 캐릭터를 만드는 작업은 아니며 검수에는 기존 주인공을 그대로 사용했다.
- 남은 확인: Unity 임포트 및 실제 게임 렌더링. .meta 생성과 씬 연결은 이 작업에 포함하지 않았다. 요청대로 저장소 전체 검사 스크립트는 실행하지 않았다.

## 파일별 크기·바닥선 비교

| 파일 | 크기(px) | 원본 마지막 불투명 y | 새 그림 마지막 불투명 y | 결과 |
|---|---|---|---|---|
| `Floor.png` | 128×128 | 127 | 127 | 통과 |
| `FloorKitchen.png` | 128×128 | 127 | 127 | 통과 |
| `Wall.png` | 128×128 | 127 | 127 | 통과 |
| `WallPlain.png` | 128×128 | 127 | 127 | 통과 |
| `WallKitchen.png` | 128×128 | 127 | 127 | 통과 |
| `WallKitchenUpper.png` | 128×128 | 127 | 127 | 통과 |
| `WallTop.png` | 128×128 | 127 | 127 | 통과 |
| `Counter.png` | 128×128 | 127 | 127 | 통과 |
| `Door.png` | 128×128 | 127 | 127 | 통과 |
| `BarSegment.png` | 128×160 | 155 | 155 | 통과 |
| `PlanterSegment.png` | 128×128 | 127 | 127 | 통과 |
| `Stool.png` | 96×128 | 123 | 123 | 통과 |
| `ChairLeft.png` | 96×128 | 123 | 123 | 통과 |
| `ChairRight.png` | 96×128 | 123 | 123 | 통과 |
| `ChairFront.png` | 96×128 | 123 | 123 | 통과 |
| `Table.png` | 256×192 | 187 | 187 | 통과 |
| `Booth.png` | 336×256 | 251 | 251 | 통과 |
| `WindowHallMorning.png` | 256×160 | 159 | 159 | 통과 |
| `WindowHallNoon.png` | 256×160 | 159 | 159 | 통과 |
| `WindowHallSunset.png` | 256×160 | 159 | 159 | 통과 |
| `Decor/Chalkboard.png` | 256×192 | 187 | 187 | 통과 |
| `Decor/PosterCoffee.png` | 128×176 | 171 | 171 | 통과 |
| `Decor/FrameBotanical.png` | 96×128 | 123 | 123 | 통과 |
| `Decor/WallClock.png` | 96×96 | 91 | 91 | 통과 |
| `Decor/KitchenShelf.png` | 256×96 | 91 | 91 | 통과 |
| `Decor/PendantLampOff.png` | 96×224 | 213 | 213 | 통과 |
| `Decor/PendantLampOn.png` | 96×224 | 213 | 213 | 통과 |
| `Decor/WallSconceOff.png` | 64×96 | 85 | 85 | 통과 |
| `Decor/WallSconceOn.png` | 64×96 | 90 | 90 | 통과 |
| `Decor/VineTop.png` | 256×96 | 91 | 91 | 통과 |
| `Decor/VineHang.png` | 128×256 | 251 | 251 | 통과 |

## 파일별 실제 프롬프트 및 후처리

아래 인용문은 실제 도구에 전달한 전체 prompt이며, 파생 파일은 사용한 원화와 실제 변환을 별도로 적었다.

### Floor.png

```text
Production Unity sprites for a cozy Korean pixel art cafe game. Crisp stepped pixel outlines; warm walnut, honey gold and cream palette; transparent backgrounds; fully visible edges with padding. Override palette for DAY 6-10 company lobby cafe: pale blue gray, steel blue, light gray, cream, light oak, mustard accents. Generate ONE square Floor seamless fully opaque tile, intended 128x128, very low contrast pale blue gray carpet tiles, subtle block pixel fabric flecks, no border, no perspective, no objects, no text or numbers. Match reference chunky stepped pixel clusters and upper left lighting. Opposite edges must tile seamlessly. Input reference is style only.
```

후처리: 생성된 4×4 미리보기의 좌상단 1칸을 취하고 크기 정규화. 청회색과 72% 혼합해 명암을 낮춤. 양방향 경계 정리.

### FloorKitchen.png

```text
Production Unity sprites for a cozy Korean pixel art cafe game. Crisp stepped pixel outlines; warm walnut, honey gold and cream palette; transparent backgrounds; fully visible edges with padding. Theme override: warm modern company lobby cafe, pale blue-gray, steel blue, light gray, cream, light oak, mustard accents. Match reference chunky pixel clusters, 2-3 flat shading steps, dark stepped outlines, upper left light, cute warm cafe mood. No text, numbers, logos, flags, watermark, antialiasing, gradients or photorealism. Render ONE asset only, fill intended canvas and keep specified geometry. Reference sheet is style and positioning reference, do not reproduce the sheet. ONE seamless square flat top-down tile: pale gray and desaturated blue-gray checkerboard, exactly two by two 64px squares in a 128x128 canvas. Low contrast, no borders.
```

후처리: 밝은 회색/청회색 2×2 체크. 최근접 보간 128×128.

### Wall.png

```text
Production Unity sprites for a cozy Korean pixel art cafe game. Crisp stepped pixel outlines; warm walnut, honey gold and cream palette; transparent backgrounds; fully visible edges with padding. Theme override: warm modern company lobby cafe, pale blue-gray, steel blue, light gray, cream, light oak, mustard accents. Match reference chunky pixel clusters, 2-3 flat shading steps, dark stepped outlines, upper left light, cute warm cafe mood. No text, numbers, logos, flags, watermark, antialiasing, gradients or photorealism. Render ONE asset only, fill intended canvas and keep specified geometry. Reference sheet is style and positioning reference, do not reproduce the sheet. ONE square 128x128 lower wall tile. Cream light gray smooth office wall upper 108px, steel blue baseboard bottom 20px. Flat frontal orthographic, horizontally seamless. No furniture.
```

후처리: 프레임 가장자리를 자르고 가운데 열을 가로로 연장해 수직 테두리 제거. 하단 몰딩 보존. 위 벽 접합 색 일치.

### WallPlain.png

```text
Production Unity sprites for a cozy Korean pixel art cafe game. Crisp stepped pixel outlines; warm walnut, honey gold and cream palette; transparent backgrounds; fully visible edges with padding. Theme override: warm modern company lobby cafe, pale blue-gray, steel blue, light gray, cream, light oak, mustard accents. Match reference chunky pixel clusters, 2-3 flat shading steps, dark stepped outlines, upper left light, cute warm cafe mood. No text, numbers, logos, flags, watermark, antialiasing, gradients or photorealism. Render ONE asset only, fill intended canvas and keep specified geometry. Reference sheet is style and positioning reference, do not reproduce the sheet. ONE square 128x128 upper wall tile. Cream light gray smooth office wall lower 108px, slim steel blue ceiling molding top 20px. Flat frontal, horizontally seamless. Bottom edge plain cream matching lower wall top.
```

후처리: 프레임 가장자리를 자르고 가운데 열을 연장해 귀퉁이 반사광과 수직 테두리 제거. 상단 몰딩 보존. 아래 벽 접합 색 일치.

### WallKitchen.png

```text
Production Unity sprites for a cozy Korean pixel art cafe game. Crisp stepped pixel outlines; warm walnut, honey gold and cream palette; transparent backgrounds; fully visible edges with padding. Theme override: warm modern company lobby cafe, pale blue-gray, steel blue, light gray, cream, light oak, mustard accents. Match reference chunky pixel clusters, 2-3 flat shading steps, dark stepped outlines, upper left light, cute warm cafe mood. No text, numbers, logos, flags, watermark, antialiasing, gradients or photorealism. Render ONE asset only, fill intended canvas and keep specified geometry. Reference sheet is style and positioning reference, do not reproduce the sheet. ONE square 128x128 lower kitchen wall tile. White and pale sky blue small subway tiles, steel blue baseboard bottom 16px. Horizontal grout ends match tile boundaries. Flat frontal, horizontally seamless.
```

후처리: 흰색·하늘색 타일, 전체 대비 40% 완화. 가로 경계와 윗줄 연결부 정리.

### WallKitchenUpper.png

```text
Production Unity sprites for a cozy Korean pixel art cafe game. Crisp stepped pixel outlines; warm walnut, honey gold and cream palette; transparent backgrounds; fully visible edges with padding. Theme override: warm modern company lobby cafe, pale blue-gray, steel blue, light gray, cream, light oak, mustard accents. Match reference chunky pixel clusters, 2-3 flat shading steps, dark stepped outlines, upper left light, cute warm cafe mood. No text, numbers, logos, flags, watermark, antialiasing, gradients or photorealism. Render ONE asset only, fill intended canvas and keep specified geometry. Reference sheet is style and positioning reference, do not reproduce the sheet. ONE square 128x128 upper kitchen wall tile. White and pale sky blue small subway tiles, steel blue ceiling molding top 16px. Flat frontal, horizontally seamless. Lower edge small tiles.
```

후처리: 흰색·하늘색 타일, 전체 대비 40% 완화. 가로 경계와 아랫줄 연결부 정리.

### WallTop.png

```text
Production Unity sprites for a cozy Korean pixel art cafe game. Crisp stepped pixel outlines; warm walnut, honey gold and cream palette; transparent backgrounds; fully visible edges with padding. Theme override: warm modern company lobby cafe, pale blue-gray, steel blue, light gray, cream, light oak, mustard accents. Match reference chunky pixel clusters, 2-3 flat shading steps, dark stepped outlines, upper left light, cute warm cafe mood. No text, numbers, logos, flags, watermark, antialiasing, gradients or photorealism. Render ONE asset only, fill intended canvas and keep specified geometry. Reference sheet is style and positioning reference, do not reproduce the sheet. ONE square seamless 128x128 texture of dark navy-gray steel wall top, restrained subtle stepped pixel surface detail. Fully filled flat square. No frame.
```

후처리: 원화 중앙의 남회색 스틸 면 일부를 취해 128×128 정규화. 양방향 경계 정리.

### Counter.png

```text
Production Unity sprites for a cozy Korean pixel art cafe game. Crisp stepped pixel outlines; warm walnut, honey gold and cream palette; transparent backgrounds; fully visible edges with padding. Theme override: warm modern company lobby cafe, pale blue-gray, steel blue, light gray, cream, light oak, mustard accents. Match reference chunky pixel clusters, 2-3 flat shading steps, dark stepped outlines, upper left light, cute warm cafe mood. No text, numbers, logos, flags, watermark, antialiasing, gradients or photorealism. Render ONE asset only, fill intended canvas and keep specified geometry. Reference sheet is style and positioning reference, do not reproduce the sheet. Regenerate as a FULL BLEED square texture tile, NOT an isolated object. The ENTIRE canvas is the counter surface. NO background of any kind, NO checkerboard, NO transparent area, NO outer edges or end caps. Light oak surface fills y0..34 of 128px, continuous blue-gray panel front y35..127. Topdown oak top stripe 27 percent height. Perfect straight horizontal stripes reaching left and right canvas edges, low contrast panel subdivisions. Flat front pixel texture.
```

후처리: 첫 원화는 독립 가구와 체크 배경이 생성되어 폐기. 재생성 원화 상판을 y0~34, 패널을 y35~127로 분리 정규화. 가로 경계 정리.

### Door.png

```text
Production Unity sprites for a cozy Korean pixel art cafe game. Crisp stepped pixel outlines; warm walnut, honey gold and cream palette; transparent backgrounds; fully visible edges with padding. Theme override: warm modern company lobby cafe, pale blue-gray, steel blue, light gray, cream, light oak, mustard accents. Match reference chunky pixel clusters, 2-3 flat shading steps, dark stepped outlines, upper left light, cute warm cafe mood. No text, numbers, logos, flags, watermark, antialiasing, gradients or photorealism. Render ONE asset only, fill intended canvas and keep specified geometry. Reference sheet is style and positioning reference, do not reproduce the sheet. ONE square fully opaque 128x128 office revolving-glass entrance door impression, steel blue frame, pale blue glass reflections, central steel upright and subtle curved revolving canopy. Front orthographic, cute cozy office cafe entrance, no text.
```

후처리: 원본 불투명 영역의 외곽 범위에 최근접 보간으로 배치. 알파 이진화 및 투명 RGB 0 정리.

### BarSegment.png

```text
Production Unity sprites for a cozy Korean pixel art cafe game. Crisp stepped pixel outlines; warm walnut, honey gold and cream palette; transparent backgrounds; fully visible edges with padding. Theme override: warm modern company lobby cafe, pale blue-gray, steel blue, light gray, cream, light oak, mustard accents. Match reference chunky pixel clusters, 2-3 flat shading steps, dark stepped outlines, upper left light, cute warm cafe mood. No text, numbers, logos, flags, watermark, antialiasing, gradients or photorealism. Render ONE asset only, fill intended canvas and keep specified geometry. Reference sheet is style and positioning reference, do not reproduce the sheet. ONE cafe bar segment 128x160. Same reference bar geometry: top-down slanted oak worktop upper 64px and blue-gray paneled front below. Full canvas width. Horizontal repeat without end caps. Steel trim. Object silhouette bounds x0..127 y4..155 on transparent canvas.
```

후처리: 원화 중앙 가로 구간을 사용해 상판 사선 끝캡 제거. x0~127, y4~155에 배치. 가로 경계 일치. 나머지 투명.

### PlanterSegment.png

```text
Production Unity sprites for a cozy Korean pixel art cafe game. Crisp stepped pixel outlines; warm walnut, honey gold and cream palette; transparent backgrounds; fully visible edges with padding. Theme override: warm modern company lobby cafe, pale blue-gray, steel blue, light gray, cream, light oak, mustard accents. Match reference chunky pixel clusters, 2-3 flat shading steps, dark stepped outlines, upper left light, cute warm cafe mood. No text, numbers, logos, flags, watermark, antialiasing, gradients or photorealism. Render ONE asset only, fill intended canvas and keep specified geometry. Reference sheet is style and positioning reference, do not reproduce the sheet. ONE top-down vertical partition planter 128x128, narrow steel-blue rectangular trough with orderly leafy green office plants, light oak trim. Continuous vertically repeating divider reaching top and bottom, width x4..123. No flowers. Opaque solid planter interior, no transparent interior holes.
```

후처리: 원화 중앙의 연속된 화분·식물 구간을 취해 x4~123, y0~127에 배치. 세로 경계 일치.

### Stool.png

```text
Production Unity sprites for a cozy Korean pixel art cafe game. Crisp stepped pixel outlines; warm walnut, honey gold and cream palette; transparent backgrounds; fully visible edges with padding. Theme override: warm modern company lobby cafe, pale blue-gray, steel blue, light gray, cream, light oak, mustard accents. Match reference chunky pixel clusters, 2-3 flat shading steps, dark stepped outlines, upper left light, cute warm cafe mood. No text, numbers, logos, flags, watermark, antialiasing, gradients or photorealism. Render ONE asset only, fill intended canvas and keep specified geometry. Reference sheet is style and positioning reference, do not reproduce the sheet. ONE 96x128 bar stool, blue fabric padded round seat, four slim steel legs without wheels. Three-quarter view matching reference stool. Seat at y4..42, feet at y123, overall x4..91.
```

후처리: 원본 범위 x4~91, y4~123. 좌판 기준 y4~41로 높이를 맞추고 다리를 재정규화.

### ChairLeft.png

```text
Production Unity sprites for a cozy Korean pixel art cafe game. Crisp stepped pixel outlines; warm walnut, honey gold and cream palette; transparent backgrounds; fully visible edges with padding. Theme override: warm modern company lobby cafe, pale blue-gray, steel blue, light gray, cream, light oak, mustard accents. Match reference chunky pixel clusters, 2-3 flat shading steps, dark stepped outlines, upper left light, cute warm cafe mood. No text, numbers, logos, flags, watermark, antialiasing, gradients or photorealism. Render ONE asset only, fill intended canvas and keep specified geometry. Reference sheet is style and positioning reference, do not reproduce the sheet. ONE 96x128 office cafe guest chair facing RIGHT in three-quarter view just like reference ChairLeft: backrest at left, seat center/right, blue fabric upholstered solid rectangular rounded back, blue padded seat y52..80, steel four legs without wheels. Bounds x4..91 y4..123. No armrests.
```

후처리: 원본 범위 x4~91, y4~123. 생성 좌판 구간 y51~80을 원본 기준 y52~72로 맞춤. 다리 위치 및 바닥선 보존.

### ChairRight.png

원화: `ChairLeft.png`. Pillow ImageOps.mirror(ChairLeft). 픽셀 단위 좌우 반전. 추가 image_gen 호출 없음.

실제 생성 프롬프트는 해당 원화 항목과 같다. 이 파일만을 위한 생성 호출은 하지 않았다.

후처리: 원본 불투명 영역의 외곽 범위에 최근접 보간으로 배치. 알파 이진화 및 투명 RGB 0 정리.

### ChairFront.png

```text
Production Unity sprites for a cozy Korean pixel art cafe game. Crisp stepped pixel outlines; warm walnut, honey gold and cream palette; transparent backgrounds; fully visible edges with padding. Theme override: warm modern company lobby cafe, pale blue-gray, steel blue, light gray, cream, light oak, mustard accents. Match reference chunky pixel clusters, 2-3 flat shading steps, dark stepped outlines, upper left light, cute warm cafe mood. No text, numbers, logos, flags, watermark, antialiasing, gradients or photorealism. Render ONE asset only, fill intended canvas and keep specified geometry. Reference sheet is style and positioning reference, do not reproduce the sheet. ONE 96x128 office cafe guest chair frontal view. Solid rounded rectangular blue fabric backrest above, blue padded seat y60..84, four steel legs without wheels. Bounds x4..91 y4..123.
```

후처리: 원본 범위 x4~91, y4~123. 생성 좌판 구간 y63~86을 원본 기준 y53~76으로 맞춤. 다리 위치 및 바닥선 보존.

### Table.png

```text
Production Unity sprites for a cozy Korean pixel art cafe game. Crisp stepped pixel outlines; warm walnut, honey gold and cream palette; transparent backgrounds; fully visible edges with padding. Theme override: warm modern company lobby cafe, pale blue-gray, steel blue, light gray, cream, light oak, mustard accents. Match reference chunky pixel clusters, 2-3 flat shading steps, dark stepped outlines, upper left light, cute warm cafe mood. No text, numbers, logos, flags, watermark, antialiasing, gradients or photorealism. Render ONE asset only, fill intended canvas and keep specified geometry. Reference sheet is style and positioning reference, do not reproduce the sheet. ONE 256x192 light oak cafe meeting table, rectangular trapezoid top in three-quarter view. CRITICAL exact reference geometry: tabletop upper edge from (35,44) to (220,44), broad front edge from (4,108) to (251,108), rim ends y120. Four steel legs terminate y187. Transparent padding top 44px. No items on table, no drawers. Match reference footprint and surface plane precisely.
```

후처리: 원본 상판 y44~123의 행별 알파 외곽을 그대로 기준으로 새 오크 상판을 재매핑. 해당 80개 행에서 불투명 영역 XOR 차이 0px. 다리는 y124~187로 정규화. 전체 x4~251, y44~187.

### Booth.png

```text
Production Unity sprites for a cozy Korean pixel art cafe game. Crisp stepped pixel outlines; warm walnut, honey gold and cream palette; transparent backgrounds; fully visible edges with padding. Theme override: warm modern company lobby cafe, pale blue-gray, steel blue, light gray, cream, light oak, mustard accents. Match reference chunky pixel clusters, 2-3 flat shading steps, dark stepped outlines, upper left light, cute warm cafe mood. No text, numbers, logos, flags, watermark, antialiasing, gradients or photorealism. Render ONE asset only, fill intended canvas and keep specified geometry. Reference sheet is style and positioning reference, do not reproduce the sheet. ONE 336x256 blue upholstered cafe booth and small round oak table beside it, exact reference layout: small round pedestal table on left x4..134, booth on right x140..331 with tall backrest on far right reaching y4, seat at y140..200, feet at y251. Steel legs, blue fabric, mustard small piping. Transparent background.
```

후처리: 원본 범위 x4~331, y4~251로 정규화. 왼쪽 원형 테이블과 오른쪽 높은 부스 방향 유지.

### WindowHallMorning.png

원화: `WindowHallNoon.png`. 동일 낮 원화의 6개 창 내부 청색 계열에 RGB scale [1.02,1.02,1.0], offset [7,7,0]을 적용. 창틀·풍경 좌표·알파 유지. 추가 image_gen 호출 없음.

실제 생성 프롬프트는 해당 원화 항목과 같다. 이 파일만을 위한 생성 호출은 하지 않았다.

후처리: 원본 불투명 영역의 외곽 범위에 최근접 보간으로 배치. 알파 이진화 및 투명 RGB 0 정리.

### WindowHallNoon.png

```text
Production Unity sprites for a cozy Korean pixel art cafe game. Crisp stepped pixel outlines; warm walnut, honey gold and cream palette; transparent backgrounds; fully visible edges with padding. Theme override: warm modern company lobby cafe, pale blue-gray, steel blue, light gray, cream, light oak, mustard accents. Match reference chunky pixel clusters, 2-3 flat shading steps, dark stepped outlines, upper left light, cute warm cafe mood. No text, numbers, logos, flags, watermark, antialiasing, gradients or photorealism. Render ONE asset only, fill intended canvas and keep specified geometry. Reference sheet is style and positioning reference, do not reproduce the sheet. ONE 256x160 completely filled rectangular cafe window, steel blue and light oak frame flush to all edges, three columns and two rows of panes matching reference. Outside is clear bright cyan midday sky with blocky cream clouds and modern city skyline office towers, not trees. Flat frontal view, same skyline across panes. No letters or logos. No exterior scene outside rectangle.
```

후처리: 원본 불투명 영역의 외곽 범위에 최근접 보간으로 배치. 알파 이진화 및 투명 RGB 0 정리.

### WindowHallSunset.png

원화: `WindowHallNoon.png`. 동일 낮 원화의 6개 창 내부 청색 계열에 RGB scale [0.74,0.61,0.72], offset [100,33,42]를 적용해 보라·분홍 노을로 전환. 창틀·풍경 좌표·알파 유지. 추가 image_gen 호출 없음.

실제 생성 프롬프트는 해당 원화 항목과 같다. 이 파일만을 위한 생성 호출은 하지 않았다.

후처리: 원본 불투명 영역의 외곽 범위에 최근접 보간으로 배치. 알파 이진화 및 투명 RGB 0 정리.

## 재생성하여 폐기한 원화의 실제 프롬프트

### Counter (폐기)

```text
Production Unity sprites for a cozy Korean pixel art cafe game. Crisp stepped pixel outlines; warm walnut, honey gold and cream palette; transparent backgrounds; fully visible edges with padding. Theme override: warm modern company lobby cafe, pale blue-gray, steel blue, light gray, cream, light oak, mustard accents. Match reference chunky pixel clusters, 2-3 flat shading steps, dark stepped outlines, upper left light, cute warm cafe mood. No text, numbers, logos, flags, watermark, antialiasing, gradients or photorealism. Render ONE asset only, fill intended canvas and keep specified geometry. Reference sheet is style and positioning reference, do not reproduce the sheet. ONE square horizontally seamless cafe counter tile 128x128, light oak countertop top 35px, pale blue-gray vertical front panels below, slim steel blue base. Frontal view. Edges join continuously, no end caps.
```

### Decor/WallSconceOff (폐기)

```text
Production Unity sprites for a cozy Korean pixel art cafe game. Crisp stepped pixel outlines; warm walnut, honey gold and cream palette; transparent backgrounds; fully visible edges with padding. Theme override: warm modern company lobby cafe, pale blue-gray, steel blue, light gray, cream, light oak, mustard accents. Match reference chunky pixel clusters, 2-3 flat shading steps, dark stepped outlines, upper left light, cute warm cafe mood. No text, numbers, logos, flags, watermark, antialiasing, gradients or photorealism. Render ONE asset only, fill intended canvas and keep specified geometry. Reference sheet is style and positioning reference, do not reproduce the sheet. ONE 64x96 modern office wall sconce. Steel blue narrow vertical wall mounting plate at upper center, small projecting arm to left-center, flat cream diffuser below. Bounds x10..53 y10..85. Bulb center near (30,77), lower diffuser edge y85. OFF no glow. No transparent holes inside lamp.
```


## 모던 수정 (2026-12-17)

- 사용자 피드백: "회사 테마가 아주 살짝 밝다. 모던한 느낌을 더 주고 싶다." 조명은 코드에서 약 6% 낮춘 상태라는 요청을 반영해 그림 전체를 과도하게 어둡게 하지 않았다.
- 도구: 내장 image_gen 개별 원화 12회, Python 3 / Pillow / NumPy. CLI 이미지 생성 및 외부 이미지 사용 없음. PendantLampOn은 Off 원화의 발광부만 파생했다.
- 참조: 수정 전 `CafeOffice_v1`의 동일 이름 에셋과 원본 `Assets/_Project/Art/Sprites/Cafe/`의 같은 이름 이미지. image_gen에는 수정 전 지정 에셋 13장을 모은 `C:/Users/k9425/AppData/Local/Temp/cafe-theme/office_inputs.png`를 스타일·기하 참조로 제공했다. 전체 맵 `mOffice_v1.png`를 먼저 열어 배치와 밝기를 확인했다.
- 팔레트: 중립 회색 콘크리트, 밝은 쿨그레이 벽, 차콜·무광 블랙 금속, 절제된 월넛. 기존 스틸 블루 좌석은 유지. Counter/BarSegment/Table 목재는 공통 팔레트 `#29201B #493427 #654A38 #775841 #8B694D #977557 #A78563`으로 정규화했다.
- 후처리: 흰 외부 여백 제거, 원본 캔버스 및 불투명 외곽 범위로 최근접 정규화, 알파 0/255 및 투명 픽셀 RGBA 0. 타일 줄눈·몰딩 및 반복 경계를 정리했다. 생성 결과의 과한 타일 대비와 끝단 외곽선을 줄였다. Table은 원본 상판 마스크와 다리 픽셀 위치를 사용했다. 원화의 색과 질감은 재료별로 정규화했다.

### 검수

- 지정 PNG 13장 모두 원본 Cafe와 캔버스, 불투명 외곽 범위(좌우 폭 포함), 마지막 불투명 y 일치. Table 상판 y44~123 불투명 마스크 차이 0px. 원본 쟁반을 같은 기준 위치(0.82배, 테이블 기준 +0.53칸)에 합성해 직접 확인했다.
- 모든 PNG 알파는 0/255, 투명 픽셀 RGB 0. Floor 평균 sRGB 가중 명도는 이전 회사 판보다 7.37% 감소. FloorKitchen은 홀보다 평균 약 24/255 어두운 저대비 회색이며 체커를 제거했다.
- Floor/FloorKitchen 양방향, Counter/BarSegment 및 벽·선반 가로, PlanterSegment 세로 경계 픽셀 일치. WallKitchenUpper 아래 경계와 WallKitchen 위 경계 픽셀 일치. 큰 직사각 패널의 세로 줄눈 위치도 동일하다.
- PendantLampOn/Off는 알파와 금속·전선 픽셀이 동일하며, y203~213의 발광부 159px RGB만 다르다.
- 지정된 mock.py Office 명령으로 `C:/Users/k9425/AppData/Local/Temp/cafe-theme/mOffice.png`를 다시 합성해 직접 열었다. 캐릭터·기기·의자가 바닥에서 구분되며, 목재·차콜 전면·식물 칸막이의 반복에 어색한 끊김이 없는지 확인했다. 확대 이미지 `modern_20261217/detail.png`와 반복 이미지 `modern_20261217/repeat.png`도 직접 열어 잘림, 배경 잔여물, 쟁반 정합과 조명을 검수했다. 캐릭터는 새로 그리지 않았고 기존 인물이 그대로 사용됐다.
- 지정 PNG 13장과 이 폴더 및 Decor의 Generation.md 외에 변경 없음. 지정 목록 밖 CafeOffice 파일 70개(.meta, *Tile.asset 포함)는 CafeOffice_v1 백업과 바이트 일치 확인. 코드·씬·프리팹·docs/ 수정, 커밋, git 상태 변경 명령 및 check-repo.sh 실행 없음.
- 남은 확인: Unity 6000.6.4f1에서 기존 PNG 재임포트 후 실제 조명·정렬을 Play 모드에서 확인해야 한다. 변경 허용 목록 밖의 WallPlain, 부스·스툴·창문·기기 등은 기존 색과 형태를 유지했다. 합성 이미지에서는 새 바닥·벽·가구와의 가독성 문제를 발견하지 않았다.
- 검증 보고서와 임시 스크립트는 모두 저장소 밖 `C:/Users/k9425/AppData/Local/Temp/cafe-theme/modern_20261217/`에 있다.

### 수정 파일 규격

| 파일 | 크기(px) | 마지막 불투명 y |
|---|---|---|
| `Floor.png` | 128×128 | 127 |
| `FloorKitchen.png` | 128×128 | 127 |
| `WallKitchen.png` | 128×128 | 127 |
| `WallKitchenUpper.png` | 128×128 | 127 |
| `Wall.png` | 128×128 | 127 |
| `WallTop.png` | 128×128 | 127 |
| `Counter.png` | 128×128 | 127 |
| `BarSegment.png` | 128×160 | 155 |
| `Table.png` | 256×192 | 187 |
| `Decor/PendantLampOff.png` | 96×224 | 213 |
| `Decor/VineTop.png` | 256×96 | 91 |
| `PlanterSegment.png` | 128×128 | 127 |
| `Decor/PendantLampOn.png` | 96×224 | 213 |

### 실제 생성 프롬프트

#### Floor.png

```text
Production Unity sprites for a cozy Korean pixel art cafe game. Crisp stepped pixel outlines; warm walnut, honey gold and cream palette; transparent backgrounds; fully visible edges with padding. Theme override: contemporary company lobby lounge cafe, restrained neutral medium gray concrete, light cool gray walls, charcoal matte black metal, subdued walnut wood palette #654A38 #806047 #967456, existing steel blue seats remain accents. Match supplied sprite reference sheet pixel cluster thickness, dark stepped outlines, 2-3 flat shading steps, upper left lighting and 3/4 game perspective. No text, symbols, numbers, logos, watermark, gradients, antialiasing or photorealism. Generate ONLY the named single sprite, not the reference sheet. Preserve reference canvas proportions, occupied position, silhouette width and baseline. ONE 128x128 fully opaque seamless polished concrete large square tile, neutral gray, only 7 percent darker than reference blue gray Floor. Extremely faint thin grout at outer border; very subtle flat pixel mottling, minimal texture. Not blue. No checkerboard.
```

#### FloorKitchen.png

```text
Production Unity sprites for a cozy Korean pixel art cafe game. Crisp stepped pixel outlines; warm walnut, honey gold and cream palette; transparent backgrounds; fully visible edges with padding. Theme override: contemporary company lobby lounge cafe, restrained neutral medium gray concrete, light cool gray walls, charcoal matte black metal, subdued walnut wood palette #654A38 #806047 #967456, existing steel blue seats remain accents. Match supplied sprite reference sheet pixel cluster thickness, dark stepped outlines, 2-3 flat shading steps, upper left lighting and 3/4 game perspective. No text, symbols, numbers, logos, watermark, gradients, antialiasing or photorealism. Generate ONLY the named single sprite, not the reference sheet. Preserve reference canvas proportions, occupied position, silhouette width and baseline. ONE 128x128 fully opaque seamless large matte charcoal-gray square kitchen tile. Remove checkerboard completely. Medium gray slightly darker than hall floor but light enough dark brown appliances clearly stand out. Very low contrast thin grout and extremely subtle pixel texture. Not near black.
```

#### WallKitchen.png

```text
Production Unity sprites for a cozy Korean pixel art cafe game. Crisp stepped pixel outlines; warm walnut, honey gold and cream palette; transparent backgrounds; fully visible edges with padding. Theme override: contemporary company lobby lounge cafe, restrained neutral medium gray concrete, light cool gray walls, charcoal matte black metal, subdued walnut wood palette #654A38 #806047 #967456, existing steel blue seats remain accents. Match supplied sprite reference sheet pixel cluster thickness, dark stepped outlines, 2-3 flat shading steps, upper left lighting and 3/4 game perspective. No text, symbols, numbers, logos, watermark, gradients, antialiasing or photorealism. Generate ONLY the named single sprite, not the reference sheet. Preserve reference canvas proportions, occupied position, silhouette width and baseline. ONE 128x128 fully opaque wall tile, large light cool gray rectangular ceramic panels in straight aligned stack bond, NOT staggered subway brick. Rectangles 128 wide and 64 high, very faint thin grout at y0 and64. Bottom y120..127 thin charcoal skirting. No top molding. Horizontal seamless repeat.
```

#### WallKitchenUpper.png

```text
Production Unity sprites for a cozy Korean pixel art cafe game. Crisp stepped pixel outlines; warm walnut, honey gold and cream palette; transparent backgrounds; fully visible edges with padding. Theme override: contemporary company lobby lounge cafe, restrained neutral medium gray concrete, light cool gray walls, charcoal matte black metal, subdued walnut wood palette #654A38 #806047 #967456, existing steel blue seats remain accents. Match supplied sprite reference sheet pixel cluster thickness, dark stepped outlines, 2-3 flat shading steps, upper left lighting and 3/4 game perspective. No text, symbols, numbers, logos, watermark, gradients, antialiasing or photorealism. Generate ONLY the named single sprite, not the reference sheet. Preserve reference canvas proportions, occupied position, silhouette width and baseline. ONE 128x128 fully opaque matching upper kitchen wall tile: large light cool gray rectangular ceramic panels in straight aligned stack bond, NOT staggered subway brick. Rectangles 128 wide and64 high, faint grout y0 and64. Top y0..7 restrained charcoal cap molding, bottom continues panels without skirting. Same panel fill as WallKitchen, seamless horizontal and lower seam to WallKitchen.
```

#### Wall.png

```text
Production Unity sprites for a cozy Korean pixel art cafe game. Crisp stepped pixel outlines; warm walnut, honey gold and cream palette; transparent backgrounds; fully visible edges with padding. Theme override: contemporary company lobby lounge cafe, restrained neutral medium gray concrete, light cool gray walls, charcoal matte black metal, subdued walnut wood palette #654A38 #806047 #967456, existing steel blue seats remain accents. Match supplied sprite reference sheet pixel cluster thickness, dark stepped outlines, 2-3 flat shading steps, upper left lighting and 3/4 game perspective. No text, symbols, numbers, logos, watermark, gradients, antialiasing or photorealism. Generate ONLY the named single sprite, not the reference sheet. Preserve reference canvas proportions, occupied position, silhouette width and baseline. ONE 128x128 fully opaque flat light cool gray wall replacing reference cream. Neutral slightly cool #D5D9DA main face y0..111, lower thin charcoal skirting y112..127 with minimal upper-left edge highlight. Seamless horizontal repetition. No panels, ornament or texture.
```

#### WallTop.png

```text
Production Unity sprites for a cozy Korean pixel art cafe game. Crisp stepped pixel outlines; warm walnut, honey gold and cream palette; transparent backgrounds; fully visible edges with padding. Theme override: contemporary company lobby lounge cafe, restrained neutral medium gray concrete, light cool gray walls, charcoal matte black metal, subdued walnut wood palette #654A38 #806047 #967456, existing steel blue seats remain accents. Match supplied sprite reference sheet pixel cluster thickness, dark stepped outlines, 2-3 flat shading steps, upper left lighting and 3/4 game perspective. No text, symbols, numbers, logos, watermark, gradients, antialiasing or photorealism. Generate ONLY the named single sprite, not the reference sheet. Preserve reference canvas proportions, occupied position, silhouette width and baseline. ONE 128x128 fully opaque matte charcoal architectural wall top / border tile, large quiet flat charcoal plane #30363C with restrained subtle stepped tonal edge on left. Simpler and more neutral than reference blue boundary. Seamless repeating border. No wood.
```

#### Counter.png

```text
Production Unity sprites for a cozy Korean pixel art cafe game. Crisp stepped pixel outlines; warm walnut, honey gold and cream palette; transparent backgrounds; fully visible edges with padding. Theme override: contemporary company lobby lounge cafe, restrained neutral medium gray concrete, light cool gray walls, charcoal matte black metal, subdued walnut wood palette #654A38 #806047 #967456, existing steel blue seats remain accents. Match supplied sprite reference sheet pixel cluster thickness, dark stepped outlines, 2-3 flat shading steps, upper left lighting and 3/4 game perspective. No text, symbols, numbers, logos, watermark, gradients, antialiasing or photorealism. Generate ONLY the named single sprite, not the reference sheet. Preserve reference canvas proportions, occupied position, silhouette width and baseline. ONE 128x128 fully opaque counter segment. Subdued walnut horizontal countertop y0..35, thin black edge y36..39. Charcoal vertical narrow slats y40..127 with restrained highlight. No orange wood. Slats evenly spaced period16 pixels, horizontally repeatable. No left or right end caps.
```

#### BarSegment.png

```text
Production Unity sprites for a cozy Korean pixel art cafe game. Crisp stepped pixel outlines; warm walnut, honey gold and cream palette; transparent backgrounds; fully visible edges with padding. Theme override: contemporary company lobby lounge cafe, restrained neutral medium gray concrete, light cool gray walls, charcoal matte black metal, subdued walnut wood palette #654A38 #806047 #967456, existing steel blue seats remain accents. Match supplied sprite reference sheet pixel cluster thickness, dark stepped outlines, 2-3 flat shading steps, upper left lighting and 3/4 game perspective. No text, symbols, numbers, logos, watermark, gradients, antialiasing or photorealism. Generate ONLY the named single sprite, not the reference sheet. Preserve reference canvas proportions, occupied position, silhouette width and baseline. ONE 128x160 bar front segment, transparent rows0..3 and156..159, opaque across whole width x0..127 y4..155. Subdued walnut countertop y4..59, thin black edge y60..67; charcoal vertical slat front y68..151; thin charcoal bottom trim y152..155. Exact same walnut palette as Counter and Table. Horizontal seamless continuation, no end caps.
```

#### Table.png

```text
Production Unity sprites for a cozy Korean pixel art cafe game. Crisp stepped pixel outlines; warm walnut, honey gold and cream palette; transparent backgrounds; fully visible edges with padding. Theme override: contemporary company lobby lounge cafe, restrained neutral medium gray concrete, light cool gray walls, charcoal matte black metal, subdued walnut wood palette #654A38 #806047 #967456, existing steel blue seats remain accents. Match supplied sprite reference sheet pixel cluster thickness, dark stepped outlines, 2-3 flat shading steps, upper left lighting and 3/4 game perspective. No text, symbols, numbers, logos, watermark, gradients, antialiasing or photorealism. Generate ONLY the named single sprite, not the reference sheet. Preserve reference canvas proportions, occupied position, silhouette width and baseline. ONE 256x192 rectangular cafe table, reference trapezoid tabletop bounds x4..251 y44..123, four straight matte black metal legs down to y187. Transparent around. Preserve exact tabletop trapezoid silhouette and all leg positions. Walnut tabletop subdued #654A38 #806047 #967456, very restrained horizontal grain, dark outline. No brass, orange wood, cream or blue legs. Same wood palette as Counter/BarSegment.
```

#### PlanterSegment.png

```text
Production Unity sprites for a cozy Korean pixel art cafe game. Crisp stepped pixel outlines; warm walnut, honey gold and cream palette; transparent backgrounds; fully visible edges with padding. Theme override: contemporary company lobby lounge cafe, restrained neutral medium gray concrete, light cool gray walls, charcoal matte black metal, subdued walnut wood palette #654A38 #806047 #967456, existing steel blue seats remain accents. Match supplied sprite reference sheet pixel cluster thickness, dark stepped outlines, 2-3 flat shading steps, upper left lighting and 3/4 game perspective. No text, symbols, numbers, logos, watermark, gradients, antialiasing or photorealism. Generate ONLY the named single sprite, not the reference sheet. Preserve reference canvas proportions, occupied position, silhouette width and baseline. ONE 128x128 vertical seamless planter partition segment. Occupied bounds x4..123 y0..127, transparent outside. Charcoal planter rails x4..15 and112..123 run uninterrupted top to bottom, tidy small muted green leaves in center dark soil bed, reduced ornament. Foliage repeats seamlessly vertically with no top or bottom cap. No wood, no yellow, no flowers.
```


### ?? ?? ??? ? WallPlain / Booth (2026-12-17)

- ??: Python 3 / Pillow / NumPy? ?? ?? RGB ??. ??? ??? ?? image_gen? ???? ????, ?? ??? ?? ????? ??. ?? ???????? ?? ?? ?? ????.
- ??: ? ??? `Wall.png`, `WallTop.png`, `Table.png`, ?? ? `WallPlain.png`?`Booth.png`, `C:/Users/k9425/AppData/Local/Temp/cafe-theme/CafeOffice_v1/` ??, `Assets/_Project/Art/Sprites/Cafe/` ?? ?? ??. ?? ? `mOffice.png`? ?? ?? ? ??? ??? ?? ??? ????.
- ??? ?? ?? ??(??? ??):
  - `WallPlain.png`: ?? ? ????. ?? ????? ?? ??? Wall.png(????)? ?? ??. Wall.png ? ???? ??? ?? ????? ?? ? ?? ? ??? ???? ??. ? ? ??? ??? Wall/WallTop ? ?? ??? ???. ?? ?? ??? ??.?
  - `Booth.png`: ??? ??? ??? Table.png ? ?? ?? ????, ??? ??? ???. ??? ?? ?? ??? ?? ????. ?? ??? ???. ???? ??? 0px ??.?
- `WallPlain.png`: ?? y14~127? `Wall.png` ?? ?? RGB `#D3D8DA`? ??. ?? ?? y0~13? `WallTop.png` ?? ?? `#2F363D`, y1~6? `Wall.png` ?? `#3A4044`? ????. ?? ?? ?? ? ??? ??, WallPlain ??? ?? Wall ? ?? RGBA? ??? ????.
- `Booth.png`: ?? ??? ?? ?? ??? ??? Table? ?? `#29201B #493427 #654A38 #775841 #8B694D #977557 #A78563`? ?????. ?? ??? sRGB ?? ?? ?? 55/100/150/180/205/230? ????. ??? ?????? Table? ?? `#1A1D1F #272C2F #363C3F #4D5457`? ?? ?? 45/80/115? ?????. ?? ??, ?? ???, ?? ??? ????.

| ?? | ??(px) | ??? ??? y | ?? ???v1 ?? ?? ?? |
|---|---|---|---|
| `WallPlain.png` | 128?128 | 127 | 0px |
| `Booth.png` | 336?256 | 251 | 0px |

- Python ?? ??: ? ?? ?? ?? ???v1?Cafe ??? ???, ??? ??? ??, ??? ??. ?? ?? ? v1 ?? ?? ??? ??? ?? ?? ?? 0px. Booth? Cafe ?? ?? ?? ?? ?? ?? 11,769px? ?? ?? ??? ?? ?? ???? ?? ???? ???? ???. ??? 0/255, ?? ?? RGB? 0??.
- ?? ??: ??? Booth? ??? 3? ??? ?? ?? ?? ??????? ??, ?? ?????, ?? ?????, ?? ? ?? ??? ??? ????. ?? ?? `python C:/Users/k9425/AppData/Local/Temp/cafe-theme/mock.py Office C:/Users/k9425/AppData/Local/Temp/cafe-theme/mOffice.png`? ?? ???? ?? ?? ? ? ?? ? ??? ?? ?? ??? ????. ???? ?? ?? ????.
- ?? ??: `WallPlain.png`, `Booth.png`, ? `Generation.md`? ??. ?? ?? ? ?? ?? SHA-256 ??? ??? ?? ?? ??. ?? PNG?.meta?.asset??????????docs/ ?? ??. ???git ?? ?? ???check-repo.sh ?? ??.
- ?? ???? ?? ?? ????? ???? ??? ? `C:/Users/k9425/AppData/Local/Temp/cafe-theme/office_finish_20261217/`? ????.
- ?? ??: ????? ???? ??? ?? ??. Unity 6000.6.4f1?? PNG ???? ? Play ??? ?? ????? ??? ?? ??.
