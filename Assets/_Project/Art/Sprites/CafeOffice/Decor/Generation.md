# 회사 카페 장식 생성 기록

공통 규격과 전체 비교 결과는 [상위 Generation.md](../Generation.md)를 참고한다. 도구: 내장 image_gen + Python/Pillow/NumPy. 스타일 참조: 원본 `Cafe/Decor/` 동일 이름 에셋이 포함된 임시 reference.png. 아래는 파일별 실제 전체 프롬프트다.

### Chalkboard.png

```text
Production Unity sprites for a cozy Korean pixel art cafe game. Crisp stepped pixel outlines; warm walnut, honey gold and cream palette; transparent backgrounds; fully visible edges with padding. Theme override: warm modern company lobby cafe, pale blue-gray, steel blue, light gray, cream, light oak, mustard accents. Match reference chunky pixel clusters, 2-3 flat shading steps, dark stepped outlines, upper left light, cute warm cafe mood. No text, numbers, logos, flags, watermark, antialiasing, gradients or photorealism. Render ONE asset only, fill intended canvas and keep specified geometry. Reference sheet is style and positioning reference, do not reproduce the sheet. ONE 256x192 wide office whiteboard bounds x4..251 y28..187, steel blue frame, cream-white opaque face, colorful simple line chart and vertical bar chart, three mustard and pale blue sticky notes. Charts have NO letters, numbers or labels. No pseudo writing or scribbles. Thin tray at bottom. Transparent exterior.
```

후처리: 원본 불투명 영역의 외곽 범위에 최근접 보간으로 배치. 알파 이진화 및 투명 RGB 0 정리.

### PosterCoffee.png

```text
Production Unity sprites for a cozy Korean pixel art cafe game. Crisp stepped pixel outlines; warm walnut, honey gold and cream palette; transparent backgrounds; fully visible edges with padding. Theme override: warm modern company lobby cafe, pale blue-gray, steel blue, light gray, cream, light oak, mustard accents. Match reference chunky pixel clusters, 2-3 flat shading steps, dark stepped outlines, upper left light, cute warm cafe mood. No text, numbers, logos, flags, watermark, antialiasing, gradients or photorealism. Render ONE asset only, fill intended canvas and keep specified geometry. Reference sheet is style and positioning reference, do not reproduce the sheet. ONE 128x176 narrow office cafe poster in light oak frame, bounds x9..118 y4..171. Cream paper with appealing large blue ceramic coffee cup and mustard geometric sun graphic. No text, numbers, lettering or branding.
```

후처리: 원본 불투명 영역의 외곽 범위에 최근접 보간으로 배치. 알파 이진화 및 투명 RGB 0 정리.

### FrameBotanical.png

```text
Production Unity sprites for a cozy Korean pixel art cafe game. Crisp stepped pixel outlines; warm walnut, honey gold and cream palette; transparent backgrounds; fully visible edges with padding. Theme override: warm modern company lobby cafe, pale blue-gray, steel blue, light gray, cream, light oak, mustard accents. Match reference chunky pixel clusters, 2-3 flat shading steps, dark stepped outlines, upper left light, cute warm cafe mood. No text, numbers, logos, flags, watermark, antialiasing, gradients or photorealism. Render ONE asset only, fill intended canvas and keep specified geometry. Reference sheet is style and positioning reference, do not reproduce the sheet. ONE 96x128 small office award certificate framed in steel and oak, bounds x10..84 y4..123. Cream opaque paper with mustard rosette ribbon medal and small blue square emblem, purely pictorial without text, numbers or simulated writing.
```

후처리: 원본 불투명 영역의 외곽 범위에 최근접 보간으로 배치. 알파 이진화 및 투명 RGB 0 정리.

### WallClock.png

```text
Production Unity sprites for a cozy Korean pixel art cafe game. Crisp stepped pixel outlines; warm walnut, honey gold and cream palette; transparent backgrounds; fully visible edges with padding. Theme override: warm modern company lobby cafe, pale blue-gray, steel blue, light gray, cream, light oak, mustard accents. Match reference chunky pixel clusters, 2-3 flat shading steps, dark stepped outlines, upper left light, cute warm cafe mood. No text, numbers, logos, flags, watermark, antialiasing, gradients or photorealism. Render ONE asset only, fill intended canvas and keep specified geometry. Reference sheet is style and positioning reference, do not reproduce the sheet. ONE 96x96 simple round office wall clock bounds x4..91 y4..91, blue steel frame cream face, simple rectangular hour ticks, two dark hands. Absolutely no numbers, words or logo.
```

후처리: 원본 불투명 영역의 외곽 범위에 최근접 보간으로 배치. 알파 이진화 및 투명 RGB 0 정리.

### KitchenShelf.png

```text
Production Unity sprites for a cozy Korean pixel art cafe game. Crisp stepped pixel outlines; warm walnut, honey gold and cream palette; transparent backgrounds; fully visible edges with padding. Theme override: warm modern company lobby cafe, pale blue-gray, steel blue, light gray, cream, light oak, mustard accents. Match reference chunky pixel clusters, 2-3 flat shading steps, dark stepped outlines, upper left light, cute warm cafe mood. No text, numbers, logos, flags, watermark, antialiasing, gradients or photorealism. Render ONE asset only, fill intended canvas and keep specified geometry. Reference sheet is style and positioning reference, do not reproduce the sheet. ONE 256x96 light oak wall shelf on steel brackets with three blue-gray office file binders with blank spines and two ceramic coffee mugs, one mustard, one blue. Bounds x14..241 y4..91. No labels or text. Match reference shelf bottom height.
```

후처리: 원본 불투명 영역의 외곽 범위에 최근접 보간으로 배치. 알파 이진화 및 투명 RGB 0 정리.

### PendantLampOff.png

```text
Production Unity sprites for a cozy Korean pixel art cafe game. Crisp stepped pixel outlines; warm walnut, honey gold and cream palette; transparent backgrounds; fully visible edges with padding. Theme override: warm modern company lobby cafe, pale blue-gray, steel blue, light gray, cream, light oak, mustard accents. Match reference chunky pixel clusters, 2-3 flat shading steps, dark stepped outlines, upper left light, cute warm cafe mood. No text, numbers, logos, flags, watermark, antialiasing, gradients or photorealism. Render ONE asset only, fill intended canvas and keep specified geometry. Reference sheet is style and positioning reference, do not reproduce the sheet. ONE 96x224 ceiling pendant. A thin straight steel blue cable at x48 starts y0 and descends to y170, shallow flat steel blue office pendant shade x15..80 y176..202, small cream bulb center (48,207), bottom y213. No glow, lamp OFF. Transparent background outside object, no detached shadows. Exact reference cable and bulb placement.
```

후처리: 원본 x15~80, y0~213에 정규화. 전선이 맨 위에서 내려오고 전구는 하단 중앙에 유지.

### PendantLampOn.png

원화: `Decor/PendantLampOff.png`. 동일 Off 원화에서 x39~57, y205 이상인 따뜻한 전구 픽셀 90개만 RGB [255,235,159]로 변경. 줄·갓·금속부·알파는 동일. 추가 image_gen 호출 없음.

실제 생성 프롬프트는 해당 원화 항목과 같다. 이 파일만을 위한 생성 호출은 하지 않았다.

후처리: 원본 불투명 영역의 외곽 범위에 최근접 보간으로 배치. 알파 이진화 및 투명 RGB 0 정리.

### WallSconceOff.png

```text
Production Unity sprites for a cozy Korean pixel art cafe game. Crisp stepped pixel outlines; warm walnut, honey gold and cream palette; transparent backgrounds; fully visible edges with padding. Theme override: warm modern company lobby cafe, pale blue-gray, steel blue, light gray, cream, light oak, mustard accents. Match reference chunky pixel clusters, 2-3 flat shading steps, dark stepped outlines, upper left light, cute warm cafe mood. No text, numbers, logos, flags, watermark, antialiasing, gradients or photorealism. Render ONE asset only, fill intended canvas and keep specified geometry. Reference sheet is style and positioning reference, do not reproduce the sheet. Regenerate ONE minimalist modern office wall light, NOT a vintage bell or lantern. A slim vertical steel blue rounded rectangular wall plate, short straight steel arm, shallow flat horizontal rectangular cream LED diffuser at bottom center. No brass, no ornate fittings. Bulb region lower part, no glow. Transparent background. Intended 64x96 bounds x10..53 y10..85. Contemporary warm cafe fixture.
```

후처리: 첫 원화의 종 모양 전통 벽등을 폐기하고 납작한 직사각 LED 발광면이 있는 현대 벽등으로 재생성. 원본 x10~53, y10~85로 정규화.

### WallSconceOn.png

원화: `Decor/WallSconceOff.png`. 동일 Off 원화의 y73 이상 따뜻한 LED 발광면만 [255,235,159]로 변경. 원본 On 바닥선 y90을 보존하기 위해 중앙 LED 발광면을 x24~39, y86~90까지 연장. 브래킷·금속부는 동일. 추가 image_gen 호출 없음.

실제 생성 프롬프트는 해당 원화 항목과 같다. 이 파일만을 위한 생성 호출은 하지 않았다.

후처리: 원본 불투명 영역의 외곽 범위에 최근접 보간으로 배치. 알파 이진화 및 투명 RGB 0 정리.

### VineTop.png

```text
Production Unity sprites for a cozy Korean pixel art cafe game. Crisp stepped pixel outlines; warm walnut, honey gold and cream palette; transparent backgrounds; fully visible edges with padding. Theme override: warm modern company lobby cafe, pale blue-gray, steel blue, light gray, cream, light oak, mustard accents. Match reference chunky pixel clusters, 2-3 flat shading steps, dark stepped outlines, upper left light, cute warm cafe mood. No text, numbers, logos, flags, watermark, antialiasing, gradients or photorealism. Render ONE asset only, fill intended canvas and keep specified geometry. Reference sheet is style and positioning reference, do not reproduce the sheet. ONE 256x96 tidy hanging office pothos foliage ceiling trim, horizontal vine across top y4, several small orderly leaf clusters hanging down to y91, fills width x0..255, muted green and steel blue shadows. No flowers, no pot, no background, no transparent holes enclosed inside leaves.
```

후처리: 원본 불투명 영역의 외곽 범위에 최근접 보간으로 배치. 알파 이진화 및 투명 RGB 0 정리.

### VineHang.png

```text
Production Unity sprites for a cozy Korean pixel art cafe game. Crisp stepped pixel outlines; warm walnut, honey gold and cream palette; transparent backgrounds; fully visible edges with padding. Theme override: warm modern company lobby cafe, pale blue-gray, steel blue, light gray, cream, light oak, mustard accents. Match reference chunky pixel clusters, 2-3 flat shading steps, dark stepped outlines, upper left light, cute warm cafe mood. No text, numbers, logos, flags, watermark, antialiasing, gradients or photorealism. Render ONE asset only, fill intended canvas and keep specified geometry. Reference sheet is style and positioning reference, do not reproduce the sheet. ONE 128x256 office hanging planter with orderly green pothos leaves, small cream hanging pot near upper part, foliage tapers down in a tidy single vine to y251. Bounds x10..117 y4..251. Blue steel support, no flowers. Transparent exterior and solid leaves, no enclosed transparent holes.
```

후처리: 원본 불투명 영역의 외곽 범위에 최근접 보간으로 배치. 알파 이진화 및 투명 RGB 0 정리.


## 모던 수정 (2026-12-17)

공통 도구·참조·팔레트·검수 결과와 전체 규격은 [상위 생성 기록](../Generation.md)의 같은 절에 기록했다. 아래는 장식별 실제 전체 프롬프트다.

### 실제 생성 프롬프트

#### PendantLampOff.png

```text
Production Unity sprites for a cozy Korean pixel art cafe game. Crisp stepped pixel outlines; warm walnut, honey gold and cream palette; transparent backgrounds; fully visible edges with padding. Theme override: contemporary company lobby lounge cafe, restrained neutral medium gray concrete, light cool gray walls, charcoal matte black metal, subdued walnut wood palette #654A38 #806047 #967456, existing steel blue seats remain accents. Match supplied sprite reference sheet pixel cluster thickness, dark stepped outlines, 2-3 flat shading steps, upper left lighting and 3/4 game perspective. No text, symbols, numbers, logos, watermark, gradients, antialiasing or photorealism. Generate ONLY the named single sprite, not the reference sheet. Preserve reference canvas proportions, occupied position, silhouette width and baseline. ONE 96x224 minimal matte black dome pendant. Reference thin straight cable centered x48 starting y0 descending to y174. Simple shallow matte-black dome x15..80 y176..202, underside small frosted neutral gray diffuser centered x48 y203..213. Maximum occupied bounds x15..80 y0..213. OFF state no glow. No gold collar, no ornament, no extra object.
```

#### VineTop.png

```text
Production Unity sprites for a cozy Korean pixel art cafe game. Crisp stepped pixel outlines; warm walnut, honey gold and cream palette; transparent backgrounds; fully visible edges with padding. Theme override: contemporary company lobby lounge cafe, restrained neutral medium gray concrete, light cool gray walls, charcoal matte black metal, subdued walnut wood palette #654A38 #806047 #967456, existing steel blue seats remain accents. Match supplied sprite reference sheet pixel cluster thickness, dark stepped outlines, 2-3 flat shading steps, upper left lighting and 3/4 game perspective. No text, symbols, numbers, logos, watermark, gradients, antialiasing or photorealism. Generate ONLY the named single sprite, not the reference sheet. Preserve reference canvas proportions, occupied position, silhouette width and baseline. ONE 256x96 horizontal thin matte black shelf planter with short tidy green foliage, replacing reference hanging vine. Occupied full width x0..255 y4..91, keep baseline y91. Thin charcoal rectangular shelf planter at y72..91 across width; compact upright leaves y4..71 arranged as orderly low clumps. Muted natural green, no dangling vines, no flowers, no pots on top, no decoration. Transparent exterior. Horizontal repeat should connect shelf at both sides.
```

#### PendantLampOn.png

추가 생성 호출 없음. 실제 원화 프롬프트는 위 PendantLampOff.png와 같다. 같은 Off 원화에서 y203~213 중앙 디퓨저 159px만 `#FFE7A6`으로 변경했다. 전선·갓·알파와 불투명 외곽 범위는 동일하다.

검수: 원본 크기 96×224, 마지막 불투명 y213 유지. VineTop은 256×96, y91 유지. 두 조명과 선반 플랜터를 확대 및 전체 맵에서 직접 열어 배경 잔여물과 잘림이 없음을 확인했다.
