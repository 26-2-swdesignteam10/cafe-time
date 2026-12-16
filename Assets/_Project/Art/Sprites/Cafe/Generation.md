Generated with OpenAI built-in image_gen (내장 이미지 생성 도구). Style reference: Assets/_Project/Art/Title/CafeInterior.png, docs/ART_STYLE.md.

Prompt set: Production Unity sprites for a cozy Korean pixel art cafe game. Crisp stepped pixel outlines; warm walnut, honey gold and cream palette; transparent backgrounds; fully visible edges with padding. Use case: stylized-concept. Reference image is ONLY for colors/mood/materials, not composition or amount of detail. ONE isolated world sprite. Consistent orthographic top-down 3/4 RPG camera: front face visible, see roughly one third depth of tops, verticals stay vertical, horizontal front edges horizontal (NOT isometric diamond). Top-left lighting. Dark coffee #380F00 outline about 4 pixels at target size, clean stepped pixel edges, 2-3 shade blocks, no blur or gradients. Palette cream #FAEAC2 #FCF0CA #F7DCA5 honey #C57D1F #F1C97D walnut #90471B #5D2608. Metals warm cream-gray, glass pale desaturated blue. No text, letters, logos, labels, ground, background, drop shadows or extra props. Fill the requested canvas aspect ratio with about 4px transparent padding, centered horizontally, feet/base at bottom padding. All details readable at final small size, avoid microtexture.

스케일: **1 tile = 128 px** = 1 Unity unit. 최종 PNG는 RGBA이며 파일별 지정 크기를 사용한다. 오브젝트는 하단 중앙 배치를 기준으로 사방 4px 투명 여백을 두었다. 타일 4종은 완전 불투명이다. 이미지에는 글자를 넣지 않았다.

- Floor.png (128×128): Seamless warm honey wood plank floor, horizontal planks; fully opaque, no outline, repeat on all four edges.
- Wall.png (128×128): ONE square interior WALL TILE FRONT VIEW, cream plaster upper two thirds, walnut wainscoting bottom third. Fully opaque edge-to-edge tile, no outside outline. Seamless horizontally AND vertically: edge rows must match, make a fine cream separator at the bottom boundary that continues into the next plaster tile. Simple wood panels and a honey chair rail. Do not draw room, floor or perspective.
- Counter.png (128×128): ONE square seamlessly horizontally repeatable service COUNTER TILE. Straight front view. Warm honey wood counter top visible across top 30px, walnut paneled counter front below. Fully opaque edge to edge. No outer outline. No devices or accessories. Horizontal edges match perfectly.
- Door.png (128×128): ONE square fully opaque door tile, one half of double GLASS cafe entrance door, straight front view. Walnut rectangular frame, glass warm pale blue reflecting cream highlights, small brass vertical handle. No outside scene. Two IDENTICAL copies placed side by side must look like cafe double doors. Fill all edges.
- Table.png (256×192): Small SQUARE honey-wood cafe table for four, EMPTY top, four walnut legs. Footprint 2 x 1.5 tiles, final canvas 256x192. Broad square top shown in orthographic 3/4 view, not round, not dining table elongated rectangle.
- ChairLeft.png (96×128): ONE wooden cafe chair FACING RIGHT, used on LEFT of table. Side three-quarter view clearly right-facing seat, backrest on LEFT, front of seat on RIGHT. Honey seat, walnut slatted back and legs. Final canvas 96x128.
- StationCupShelf.png (224×192): Floor-standing OPEN walnut cup shelf with two shelves filled with stacked white ceramic cups and clear plastic cups; sturdy base. No hanging ornaments. Final canvas 224x192.
- StationEspresso.png (256×192): Two-group stainless commercial espresso machine with walnut accents ON SMALL WALNUT CABINET, grinder on LEFT, two portafilters, drip tray. Floor standing station. Final canvas 256x192.
- StationIceMaker.png (192×192): Compact floor-standing stainless ice maker, square body with a front door window showing pale blue ice cubes, small lower vent, four short feet. Final canvas 192x192.
- StationWater.png (160×192): Compact cream and stainless water purifier / hot water dispenser on a SMALL WALNUT STAND, two short taps over drip tray. No text. Floor-standing station final canvas 160x192.
- StationDrinkBar.png (288×192): Floor standing walnut drink PREP COUNTER with honey worktop, small scale, syrup pump bottles, milk carton, tea boxes. All containers unlettered. Balanced uncluttered workstation. Final canvas 288x192.
- StationShakeBar.png (288×192): Floor standing compact walnut BLENDER STATION with honey worktop, TWO clear blender jugs on cream motor bases, fruit puree packs with no text. Final canvas 288x192.
- StationDishwash.png (352×192): Floor standing wide stainless SINK unit on walnut base cabinet, curved faucet, sink basin on LEFT, drying rack with ceramic cups on RIGHT. Final canvas 352x192.
- StationTowel.png (192×160): ONE compact walnut wall-mounted TOWEL RACK with a folded cream cloth draped over horizontal bar, small spray bottle on shallow shelf. Transparent background including behind frame. No floor or wall. Final canvas 192x160.
- StationPos.png (160×160): COUNTERTOP DEVICE ONLY: POS terminal with dark green blank tilted screen, small walnut base and separate compact card reader beside it. No supporting service counter, no table, no cabinet. Final canvas 160x160.
- StationPickup.png (320×160): COUNTERTOP OBJECT ONLY: low open walnut PICKUP SHELF with small brass bell and empty pickup tray, no text. Wide compact two-level shelf. Do not draw supporting counter, floor or cabinet. Final canvas 320x160.
- StationDessertCase.png (288×160): COUNTERTOP DEVICE ONLY: low rectangular GLASS DESSERT SHOWCASE with walnut trim, strawberry cake slice, golden croissants and cookies inside on two shelves. Glass box clearly encloses pastries, pale blue subtle flat glass highlights. No supporting counter, cabinet or floor. Final canvas 288x160.
- StationTrayReturn.png (288×160): COUNTERTOP OBJECT ONLY: open walnut TRAY RETURN shelf/window with rectangular opening and stack of brown trays, compact wide frame and low bottom lip. No supporting service counter, no cabinet, no wall or floor. Final canvas 288x160.
- ChairRight.png (96×128): ChairLeft.png를 정확히 좌우 반전. 형태·픽셀·여백을 동일하게 유지했다. 좌우 반전 요구에 따라 조명 명암도 함께 반전된다.

재생성 프롬프트와 수정 사항:

- Table.png: `EXACTLY ONE TABLE ALONE. Empty square honey wood tabletop and four walnut legs ONLY. NO CHAIRS ANYWHERE. The table seats four but DO NOT DRAW ANY CHAIRS.` 의자가 함께 생성된 첫 결과를 폐기했다.
- Door.png: `EXACTLY ONE SINGLE LEAF DOOR filling a square texture canvas. ONE glass pane in ONE walnut door frame with ONE brass handle on the right. Not a pair. No center mullion, no second door. Full bleed walnut frame touches all four image boundaries, NO margins, NO exterior wall, NO white border. Entire image fully opaque.` 여백이 있는 결과와 문 두 짝이 함께 그려진 결과를 폐기했다. 최종본은 한 짝이며 같은 타일 두 장을 옆으로 반복할 수 있다.
- StationDrinkBar.png: `STRICT INVENTORY: only a low walnut cabinet and honey top, ONE digital scale with blank display, THREE syrup pump bottles, ONE milk carton and TWO tea boxes. NO espresso machine, NO blender, NO plants, NO leaves, NO upper shelving, NO jars, NO cups, NO decorations.` 불필요한 기기·식물·상부 선반을 제외하고 재생성했다.
- StationShakeBar.png: `STRICT INVENTORY: low walnut cabinet with honey worktop, TWO blenders with clear jugs, THREE fruit puree pouches unlettered. NOTHING ELSE. NO plants, NO leaves, NO upper shelving, NO jars, NO bowls, NO decorations, no cups.` 추가 장식을 제외하고 재생성했다.
- StationTowel.png: `STRICT INVENTORY ONLY ONE walnut rack, ONE folded cream cloth draped neatly over bar, ONE small spray bottle. NO plants, NO leaves, NO vines, NO flowers, NO other objects or decorations.` 식물 장식을 제외하고 재생성했다.

최종 규격 정리:

- 생성된 PNG의 알파 영역을 잘라 지정 종횡비와 크기에 맞췄다. 최근접 보간과 오브젝트 24색·타일 20색 양자화로 작은 크기에서도 픽셀 경계와 명암 블록이 유지되도록 정리했다. 오브젝트 알파는 0 또는 255로 정리했다.
- 오브젝트의 불투명 바운딩 박스는 `(4, 4, width-4, height-4)`이다. ChairRight는 최종 ChairLeft를 반전해 저장했다.
- Floor와 Wall은 가로·세로, Counter와 Door는 가로 반대편 경계 픽셀을 일치시켰다. Wall은 각 타일 아래 1/3의 목재 패널이 세로로 반복되며, 아래 경계에는 크림색 이음선을 둔다.
- 금속·유리·음식에 한해 따뜻한 회색, 옅은 청회색, 딸기색 보조색을 사용했다.

검증 결과:

- 요청된 19개 PNG 모두 지정 크기 일치. 타일 4종 알파 255, 오브젝트 15종 투명 배경 및 4px 여백 확인.
- Floor/Wall 가로·세로, Counter/Door 가로 반대편 경계의 다른 픽셀 수: 0.
- 전체 콘택트 시트와 3×3 타일 반복 이미지를 만들어 육안 검토했다. 테이블·출입문·제조대·수건 선반의 구성 오류는 재생성했다. 검토용 이미지는 최종 에셋에서 제외했다.
- 기존 `.meta`, `Square.png`, `*Tile.asset`은 수정하지 않았다. 씬·프리팹·스크립트는 수정하지 않았다.
- `bash .github/scripts/check-repo.sh`: 기존 `Assets/_Project/Prefabs/OpenPrep.meta`에 대해 `.meta만 있고 원본이 없음` 오류 1건으로 실패. 이번 작업과 무관한 기존 추적 상태이므로 변경하지 않았다. 새 에셋의 `.meta`는 Unity가 임포트할 때 생성해야 한다.

Unity 확인 순서:

1. Unity 6000.6.4f1 에디터로 돌아가 새 PNG와 이 문서를 임포트한다. `.meta`는 에디터가 생성하게 한다.
2. 새 스프라이트는 Sprite (2D and UI), Single, Pixels Per Unit 128, Point 필터, Mip Maps 끔, Alpha Is Transparency 켬, Pivot Bottom Center를 확인한다. 기존 타일의 임포트 설정과 `.meta`는 이번 작업에서 변경하지 않았다.
3. Cafe 씬에서 타일 반복과 오브젝트 크기를 확인한다. 새 가구·기기의 씬 연결은 이번 이미지 제작 작업 범위에 포함하지 않았다.


## 2026-11-04 — 기기 상태 말풍선과 테이블 쟁반

Generated with OpenAI built-in image_gen (내장 이미지 생성 도구). Style reference: Assets/_Project/Art/Sprites/Cafe/Table.png; Assets/_Project/Art/Sprites/Cafe/StationEspresso.png.

Prompt set: Production Unity sprites for a cozy Korean pixel art cafe game. Crisp stepped pixel outlines; warm walnut, honey gold and cream palette; transparent backgrounds; fully visible edges with padding. Use case: style-transfer. ONE isolated world sprite, no sheet, no labels or text. Match reference pixel art, 2-3 flat shade blocks, no blur, no gradients. Dark coffee #380F00 stepped outline 3-4px at FINAL small size. Palette cream #FCF0CA #FAEAC2 #F7DCA5, walnut #90471B #5D2608, honey #C57D1F. Upper-left light. Transparent RGBA background, even 4px final transparent padding. 

- WorkDone.png (96×96): ONE round cream speech bubble, short bottom-center tail, dark coffee outline, subtle honey-cream bevel; large clear GREEN CHECK MARK centered inside. NO letters. Exact FINAL canvas 96x96 pixels, NOT doubled. Design readable at this small size.
- WorkBubble.png (96×96): ONE round cream speech bubble, short bottom-center tail, dark coffee outline, subtle honey-cream bevel; small simple walnut-and-honey HOURGLASS with sand centered inside. Identical bubble family to WorkDone. Exact FINAL canvas 96x96 pixels, NOT doubled. Design readable at this small size.
- CleanRequest.png (96×96): ONE round cream speech bubble, short bottom-center tail, dark coffee outline, subtle honey-cream bevel; folded light-blue cleaning CLOTH with one cream-gold four-point SPARKLE inside. Identical bubble family to WorkDone. Exact FINAL canvas 96x96 pixels, NOT doubled. Design readable at this small size.
- TrayOnTable.png (160×112): ONE brown walnut rectangular tray containing two used cups (one cream ceramic, one clear plastic), one crumpled cream napkin and one cream dessert plate with crumbs. Orthographic top-down 3/4 cafe map view matching Table.png tabletop and StationEspresso, horizontal front edge horizontal, vertical cup sides vertical, not isometric diamond. Top-left light. NO table, legs, furniture, background or shadow. Compact low tray fully visible. Exact FINAL canvas 160x112 pixels, NOT doubled. Design readable at this small size.

최종 규격 및 검수:

- 상태 말풍선 3종은 각각 96×96, TrayOnTable은 160×112 RGBA PNG이다. 투명 배경이며 글자는 없다.
- 생성 원본의 알파 128 이상 영역을 기준으로 종횡비를 유지해 최근접 보간으로 축소했다. 최종 캔버스에서 최소 4px 여백을 확보하고 중앙 정렬했다. 알파는 0/255, 투명 픽셀 RGB는 0으로 정리했다.
- 초록 체크, 모래시계, 파란 천과 반짝임을 최종 크기에서 육안으로 확인했다. 쟁반에는 사용한 컵 2개·구겨진 냅킨·부스러기가 있는 접시가 있으며, 기존 Table과 같은 수평 앞면의 3/4 시점을 확인했다.
- 체크에는 초록색, 청소 천에는 옅은 파란색 보조색을 사용했다. 기존 월드 스프라이트와 .meta는 변경하지 않았다.
- Unity 6000.6.4f1에서 임포트해 .meta를 생성한다. Sprite (2D and UI), Single, PPU 128, Point 필터, Mip Maps 끔, Alpha Is Transparency 켬, Bottom Center Pivot을 확인한다. 실제 씬에서 말풍선 위치와 쟁반 배치를 확인한다. 씬 연결과 스크립트 변경은 포함하지 않았다.



## 모던 스타일 시안 (ADR-0016)

Wall.png(WallModern), Floor.png(FloorHall), FloorKitchen.png, StationEspresso.png 를 아래 기록대로 교체했다. 나머지 그림은 아직 이전 스타일이다.

Generated with OpenAI built-in image_gen (내장 이미지 생성 도구). Style reference: Assets/_Project/Art/Sprites/Cafe/StationEspresso.png, Wall.png, Floor.png (시점·구도·크기 비율만 참고).

Prompt set: Use case: stylized-concept. Production Unity 2D cafe game sprite, NEW clean modern minimalist pixel-art direction. High resolution drawing with deliberate crisp stepped pixel edges, only 2-3 discrete flat shade blocks per material, no blur, gradients, antialiasing, dithering, noise or painterly texture. Warm white, pale oak, neutral matte gray, stainless steel and matte black. Sage green is the only allowed accent color and is optional, used sparingly. No walnut, honey gold, brown outlines, ornament, lettering, logos, labels, watermark, ground shadows or extra props. 

- WallModern.png: ONE seamless square warm-white painted wall texture, full bleed fully opaque. Target 128x128 pixels. Very plain almost solid warm white (#F1EFE8), at most a few extremely subtle flat warm-white pixel blocks. NO panels, trim, baseboard, stripes, brick, grain, lighting gradient or borders. Must seamlessly repeat in BOTH axes, especially stacked TWO tiles high on map top wall, with no visible seam or recurring motif. All four edges same warm white, no outline, uniform illumination. Texture only, no room or perspective.
- FloorHall.png: ONE seamless square light natural oak floor texture, full bleed fully opaque. Target 128x128 pixels. Broad horizontal straight pale oak planks with extremely low contrast thin joints, sparse straight restrained pixel wood grain. Calm clean pale beige oak, NOT orange, yellow or walnut. Three or four broad plank courses with staggered end joints that wrap perfectly across boundaries. Seamless horizontally AND vertically. No outline, no bevel, no tile border, no shadow, no objects, no perspective, uniform illumination. Flat top-down texture only.
- FloorKitchen.png: ONE seamless square matte light neutral gray ceramic floor tile texture, full bleed fully opaque. Target 128x128 pixels. Simple restrained square gray tiles with narrow medium-gray grout, straight horizontal and vertical aligned orthogonal grid, four tile cells across and four down. Each ceramic cell essentially solid flat gray, slight 2-tone variation only, no speckles, no bevels, no glossy highlights, no diagonal geometry. Grout wraps precisely across all FOUR edges, periodic seamless in BOTH axes. No outline, no outer border, no objects, no perspective, uniform illumination. Flat top-down texture only.
- StationEspresso.png: ONE isolated floor-standing espresso station sprite. EXACT final aspect ratio 256x192 (4:3). One TWO-GROUP commercial stainless steel and matte black espresso machine, TWO portafilters and drip tray, ONE grinder on LEFT, both on ONE low straight rectangular matte black and stainless cabinet. No cups, no beans outside hopper, no decorative objects, no wood anywhere. Small sage-green control light only if needed. Clean straight squared modern forms. Orthographic front-facing 3/4 RPG view: front clearly visible, see roughly one third depth of tops, verticals vertical, horizontal front edges horizontal, NOT isometric diamond and NOT side facing product shot. Upper-left lighting using 2-3 discrete flat tones, no cast shadow. Thin charcoal #2B2B2B outline 2-3px per 128px tile, crisp stepped corners. Broad low proportions comparable to a 2 tile wide by 1.5 tile high station. Entire cabinet base visible. GENUINELY TRANSPARENT BACKGROUND, alpha not checkerboard drawing, no ground, wall or floor. Center horizontally, fit entire object with exactly 4px transparent padding on each side at final size; base sits at y187 with 4px bottom padding. No text or logos even on controls.

## 적용 범위

- 2026-11-05, 카페 맵 새 스타일의 1단계 시안. 사용자가 승인한 모던 미니멀 방향을 적용했다. 기존 ART_STYLE.md 1~2장의 콘셉트와 팔레트는 적용하지 않았다.
- 5장의 PNG/RGBA, 명명, 128px/칸, 3/4 시점·왼쪽 위 조명 규격과 7장의 생성 기록 형식을 따른다. 저장 위치와 개별 이미지 크기는 사용자가 지정한 이번 시안 규격이 우선한다.
- 저장소는 읽기만 했다. Assets, .meta, 씬, 프리팹, 코드, ADR은 변경하지 않았다. 기존 codex_log.txt는 보존했다.

## 파일별 수정 사항

- WallModern.png (128×128): 생성 원본을 최근접 보간으로 축소한 뒤 대표 웜 화이트 1색으로 정리했다. 원본의 매우 미세한 색 변화를 없애 가로·세로 반복과 두 칸 높이 적층에서 띠·패턴이 생기지 않게 했다. 불투명, 외곽선 없음.
- FloorHall.png (128×128): 생성 원본을 최근접 보간으로 축소, 디더링 없이 4색(목재 3색 + 이음선)으로 정리했다. 수평 판재 이음선은 32px 주기, 경계 양쪽 각 1px로 맞췄고 반대편 경계 픽셀을 일치시켰다. 불투명, 외곽선 없음.
- FloorKitchen.png (128×128): 생성 원본을 최근접 보간으로 축소, 회색 2색으로 정리했다. 생성된 줄눈을 32px 주기로 맞추고 각 경계 양쪽 1px를 줄눈으로 정렬했다. 3×3 중간 검토에서 보인 양자화 얼룩은 3×3 중앙값 필터로 제거하고 줄눈 경계를 재확인했다. 최종 이미지에는 그라데이션과 흐림이 없다. 불투명, 외곽선 없음.
- StationEspresso.png (256×192): 생성 원본의 알파 128 이상 영역을 기준으로 잘랐다. 좌우·상하 4px 여백을 모두 충족하도록 내용 영역을 248×184로 최근접 보간 축소했다. 원본 내용 비율 대비 가로 비율이 약 11.5% 넓어지는 보정이 있다. 바닥면은 y=187, 불투명 바운딩 박스는 (4,4,252,188), 아래쪽 가운데 기준이다. 원본 크기에서 9×9 중앙값 필터로 미세 색 노이즈를 줄이고, 차콜·금속 회색·커피색·세이지 9색 고정 팔레트로 디더링 없이 정리한 뒤 5×5 중앙값 필터와 최근접 축소를 적용했다. 알파는 0/255, 투명 픽셀의 RGB는 0. 세이지는 작은 기기 표시등에만 썼다. 외곽선은 최종 크기에서 대체로 2px이며 계단식 모서리를 유지했다. 외부 투영 그림자, 바닥, 추가 소품, 글자는 없다.

## 검토 이미지와 확인 결과

- CheckWallModern.png, CheckFloorHall.png, CheckFloorKitchen.png: 각각 해당 최종 타일의 3×3 반복 이미지, 384×384 RGBA PNG. 최종 파일을 반복 배치했으며 검토 이미지 자체를 따로 수정하지 않았다.
- 세 반복 이미지를 직접 열어 육안 확인했다. 벽에는 반복 띠가 없고 홀의 판재는 이어진다. 주방 줄눈은 경계에서 정렬되며, 중간 검토의 미세 얼룩을 수정한 뒤 다시 확인했다.
- 지정 크기, RGBA, 타일 알파 255, 머신 알파 0/255, 사방 4px 여백과 하단 정렬, 타일 반대편 경계 일치를 실제 PNG 픽셀로 검사했다.
- 파일 용량: WallModern.png 395B, FloorHall.png 6,872B, FloorKitchen.png 523B, StationEspresso.png 5,504B. 검토 이미지의 9개 구획이 최종 타일 픽셀과 각각 일치하는 것도 확인했다.
- `bash .github/scripts/check-repo.sh`: 검사 통과 (파일 1353개). 작업 전후 `git status --porcelain` 결과가 동일하다.
- 생성 원본은 Sources/에 별도 보존했다. 원본은 최종 크기·알파 규격의 검수 대상이 아니며 Unity용 파일은 시안 폴더 바로 아래 4개 PNG다.
- 마음에 걸리는 점: 홀 바닥의 나뭇결은 넓은 맵에서 반복감이 남을 수 있다. 머신은 여백을 맞추기 위한 가로 비율 보정이 있으므로 실제 맵에서 크기감을 확인할 필요가 있다. 이번 단계는 시안이므로 Unity 임포트와 씬 연결은 하지 않았다.



## 모던 스타일 전체 맵 그림 (ADR-0016)

이 폴더의 맵 그림을 아래 기록대로 교체·추가했다. 스타일 기준은 StationEspresso.png 이다.

Generated with OpenAI built-in image_gen (내장 이미지 생성 도구). Style reference: `Assets/_Project/Art/Sprites/Cafe/StationEspresso.png`.

크기 참조: `Assets/_Project/Art/Sprites/Player/PlayerDown0.png` (128×192). 기존 같은 이름의 카페 그림은 기기 종류·구성 확인에만 사용했다. 기준 이미지와 기존 그림 콘택트 시트를 직접 열어 확인했다.

Prompt set: Use case: style-transfer. Create ONE production sprite for a Unity modern minimalist cafe map, using the reference espresso station ONLY as strict rendering style reference, not subject. Match its crisp stepped pixel edges, thin charcoal outline ~2px at 128px scale, broad clean shapes, 2-3 discrete flat shades per material, matte gray stainless steel, matte black, warm white and pale low-saturation natural oak. Sage green only accent except natural food colors. No gradients, blur, antialiasing, dither, grain noise, text, numerals, logos, ground shadows, floor, scenery or unrequested props. Orthographic front-facing three-quarter RPG view, horizontal front edges horizontal, verticals vertical, top visible, NOT isometric. Light upper-left. Truly transparent background. Design natively for requested aspect ratio, never stretch. Entire object visible, centered, 4px safe padding at final resolution, base at bottom padding. Restrained simple geometry like reference, readable at small final size. 

## 적용 범위

2026-11-05. 요청 목록 26개 PNG를 이 폴더에 저장했다. 저장소와 Assets는 읽기만 했다. ADR 변경 및 Unity 임포트·씬 연결은 하지 않았다. ART_STYLE 1장 맵 예외와 ADR-0016의 모던 스타일을 적용했다. 아래 파일별 지시가 공통 프롬프트와 충돌하면 파일별 지시가 우선한다.

## 파일별 프롬프트와 수정 사항

- **Wall.png (128×128)**: TILE EXCEPTION: fully opaque edge-to-edge warm white wall, no outline or padding. Flat FRONT view, no perspective. Bottom exactly 16/128 height dark charcoal baseboard. Otherwise plain warm white with no texture. Seamless horizontal repeat, left and right edges identical. Will stack two tiles high. 실제 호출에 `Target canvas 128x128 pixels.`를 덧붙였다.
  - 수정: 생성 원본의 미세 명암을 제거해 웜 화이트 #F3F1E9, 하단 16px 차콜 #292B2A 두 블록으로 정리했다. 가로 경계를 일치시켰다. 세로 반복 대상은 아니며, 두 칸 쌓으면 가운데에도 굽도리가 나타난다.
- **Floor.png (128×128)**: TILE EXCEPTION: fully opaque edge-to-edge top-down seamless natural pale desaturated oak floor, not apricot, not orange. Four broad horizontal planks, extremely sparse quiet grain, very subtle seams, no outline, no padding. Repeat seamlessly horizontally and vertically, opposite edges match. No perspective. 실제 호출에 `Target canvas 128x128 pixels.`를 덧붙였다.
  - 수정: 최근접 축소 후 원본에서 4색 팔레트를 추출해 디더링 없이 정리하고 가로·세로 반대편 경계를 일치시켰다. 옅은 나뭇결의 반복감은 남는다.
- **FloorKitchen.png (128×128)**: TILE EXCEPTION: fully opaque edge-to-edge seamless very light matte neutral gray kitchen floor, exactly TWO BY TWO LARGE square tiles, subtle thin pale gray grout. No outline, padding, gradient, speckles, bevel or perspective. Seamless horizontal and vertical repeat. Brighter than medium gray. 실제 호출에 `Target canvas 128x128 pixels.`를 덧붙였다.
  - 수정: 최근접 축소 후 회색 2색(212/233)으로 정리했다. 원본의 큰 2×2 구성과 연한 줄눈을 유지하고 양방향 경계를 일치시켰다.
- **Counter.png (128×128)**: TILE EXCEPTION: fully opaque edge-to-edge square repeating SERVICE COUNTER texture, straight FRONT view. Upper 30/128 height a pale light oak countertop, lower remainder matte black flat front panel. Quiet flat shades, no decorative panels, no legs or objects. No outside outline or padding. Seamless horizontal repeat. 실제 호출에 `Target canvas 128x128 pixels.`를 덧붙였다.
  - 수정: 생성 원본 가장자리의 불필요한 검은 테두리를 잘라 제거한 뒤 축소했다. 상판은 약 30px, 하부는 무광 차콜. 가로 경계를 일치시켰다.
- **Door.png (128×128)**: TILE EXCEPTION: fully opaque edge-to-edge square ONE SINGLE glass door leaf, charcoal frame touching all four edges, pale neutral glass with just 2 flat angular reflection shapes, ONE vertical dark handle on right side. NO second leaf. Horizontal repeat two copies form entrance. No exterior scenery, outline beyond frame, padding or transparency. 실제 호출에 `Target canvas 128x128 pixels.`를 덧붙였다.
  - 수정: 생성된 문 바깥 흰 여백을 프레임까지 잘랐다. 한 짝·오른쪽 손잡이를 유지하고 가로 경계를 일치시켰다.
- **StationDishwash.png (192×192)**: Final 192x192 square. Floor-standing compact STAINLESS STEEL SINK CABINET, sink basin on left, curved faucet, drying rack with three white cups on right. Low matte black/stainless cabinet base. ONLY these objects. 실제 호출에 `Target canvas 192x192 pixels.`를 덧붙였다.
  - 수정: 생성 알파를 128에서 이진화하고 내용 영역을 크롭했다. 종횡비를 보존해 최근접 보간으로 축소한 뒤 하단 중앙에 배치했다. 색상 잡음을 줄이고 제한된 무채색·오크·세이지·음식색 팔레트로 디더링 없이 정리했다.
- **StationShakeBar.png (160×192)**: Final 160x192 portrait. Narrow low matte black/stainless cabinet supporting ONE blender with transparent jug and THREE unlettered fruit puree pouches. Simple silhouettes, no other equipment or props. 실제 호출에 `Target canvas 160x192 pixels.`를 덧붙였다.
  - 수정: 생성 알파를 128에서 이진화하고 내용 영역을 크롭했다. 종횡비를 보존해 최근접 보간으로 축소한 뒤 하단 중앙에 배치했다. 색상 잡음을 줄이고 제한된 무채색·오크·세이지·음식색 팔레트로 디더링 없이 정리했다.
- **StationIceMaker.png (128×192)**: Final 128x192 narrow portrait. Floor-standing stainless ice maker, rectangular front window showing several chunky white/pale gray ice cubes, small lower ventilation slots, short feet. No stand or other objects. 실제 호출에 `Target canvas 128x192 pixels.`를 덧붙였다.
  - 수정: 생성 알파를 128에서 이진화하고 내용 영역을 크롭했다. 종횡비를 보존해 최근접 보간으로 축소한 뒤 하단 중앙에 배치했다. 색상 잡음을 줄이고 제한된 무채색·오크·세이지·음식색 팔레트로 디더링 없이 정리했다.
- **StationCupShelf.png (128×192)**: Final 128x192 narrow portrait. Tall slim matte black OPEN FRAME shelf, three shelves holding white ceramic cups and clear plastic cups. Clear simple silhouettes, no doors or wood. 실제 호출에 `Target canvas 128x192 pixels.`를 덧붙였다.
  - 수정: 생성 알파를 128에서 이진화하고 내용 영역을 크롭했다. 종횡비를 보존해 최근접 보간으로 축소한 뒤 하단 중앙에 배치했다. 색상 잡음을 줄이고 제한된 무채색·오크·세이지·음식색 팔레트로 디더링 없이 정리했다.
- **StationDrinkBar.png (160×192)**: Final 160x192 portrait. Low matte black/stainless cabinet with ONE small digital scale, THREE syrup pump bottles, ONE milk carton, TWO tea boxes on top. No lettering. No blender, espresso machine, upper shelves, plants or extra props. 실제 호출에 `Target canvas 160x192 pixels.`를 덧붙였다.
  - 수정: 처음에는 너무 넓고 낮게 나와 재생성했다. 높은 장 버전에서 발생한 문짝의 투명 구멍은 image_gen 수정으로 제거했으나, 최종적으로 낮은 1문 캐비닛과 큰 병 구성으로 다시 생성했다. 앞선 버전은 Sources/의 First, Previous, Tall 접미사 파일에 보관했다.
- **StationWater.png (128×192)**: Final 128x192 narrow portrait. Compact warm white and stainless water purifier with TWO taps and drip tray, resting on low matte black pedestal stand. No cups, bottle or additional props. 실제 호출에 `Target canvas 128x192 pixels.`를 덧붙였다.
  - 수정: 생성 알파를 128에서 이진화하고 내용 영역을 크롭했다. 종횡비를 보존해 최근접 보간으로 축소한 뒤 하단 중앙에 배치했다. 색상 잡음을 줄이고 제한된 무채색·오크·세이지·음식색 팔레트로 디더링 없이 정리했다.
- **StationTowel.png (128×128)**: Final 128x128 square. COUNTERTOP OBJECTS ONLY: small matte black rack with ONE neatly folded warm white cloth hanging over bar and ONE sage spray bottle beside it. No supporting counter, base cabinet, plants or extra accessories. 실제 호출에 `Target canvas 128x128 pixels.`를 덧붙였다.
  - 수정: 생성 알파를 128에서 이진화하고 내용 영역을 크롭했다. 종횡비를 보존해 최근접 보간으로 축소한 뒤 하단 중앙에 배치했다. 색상 잡음을 줄이고 제한된 무채색·오크·세이지·음식색 팔레트로 디더링 없이 정리했다.
- **StationDessertCase.png (128×128)**: Final 128x128 square. COUNTERTOP ONLY, compact small glass dessert display case with thin matte black frame, ONE slice of cream cake and a few cookies on two shelves. No supporting counter or cabinet. Glass in flat pale gray highlight blocks, no continuous gradients. 실제 호출에 `Target canvas 128x128 pixels.`를 덧붙였다.
  - 수정: 생성 알파를 128에서 이진화하고 내용 영역을 크롭했다. 종횡비를 보존해 최근접 보간으로 축소한 뒤 하단 중앙에 배치했다. 색상 잡음을 줄이고 제한된 무채색·오크·세이지·음식색 팔레트로 디더링 없이 정리했다.
- **StationPos.png (160×128)**: Final 160x128 landscape. COUNTERTOP OBJECTS ONLY: POS terminal, large completely blank dark screen in thin matte black frame on short stand, separate compact card reader on right. No text, numbers, counter, cabinet or support furniture. 실제 호출에 `Target canvas 160x128 pixels.`를 덧붙였다.
  - 수정: 생성 알파를 128에서 이진화하고 내용 영역을 크롭했다. 종횡비를 보존해 최근접 보간으로 축소한 뒤 하단 중앙에 배치했다. 색상 잡음을 줄이고 제한된 무채색·오크·세이지·음식색 팔레트로 디더링 없이 정리했다.
- **StationPickup.png (608×128)**: Final 608x128 EXTREMELY WIDE AND LOW, content aspect ~5:1. A LONG LOW open PICKUP SHELF in pale oak with thin matte black uprights, three open bays spanning full width, ONE matte BLACK service bell at left and THREE EMPTY rectangular pickup trays distributed evenly across long upper surface. Keep all trays empty. Long connected continuous shelf, balanced full-width composition. No cabinet or supporting counter. Need this exact very wide native composition; do not draw a normal shelf then stretch. 실제 호출에 `Target canvas 608x128 pixels.`를 덧붙였다.
  - 수정: 생성 알파를 128에서 이진화하고 내용 영역을 크롭했다. 종횡비를 보존해 최근접 보간으로 축소한 뒤 하단 중앙에 배치했다. 색상 잡음을 줄이고 제한된 무채색·오크·세이지·음식색 팔레트로 디더링 없이 정리했다.
- **StationTrayReturn.png (128×128)**: Final 128x128 square. COUNTERTOP ONLY compact matte black tray return open shelf, rectangular opening and neat stack of pale gray trays. No lettering, wall, cabinet or service counter underneath. 실제 호출에 `Target canvas 128x128 pixels.`를 덧붙였다.
  - 수정: 생성 알파를 128에서 이진화하고 내용 영역을 크롭했다. 종횡비를 보존해 최근접 보간으로 축소한 뒤 하단 중앙에 배치했다. 색상 잡음을 줄이고 제한된 무채색·오크·세이지·음식색 팔레트로 디더링 없이 정리했다.
- **TrayStand.png (128×472)**: Final 128x472 VERY TALL NARROW sprite. A long vertical floor footprint oriented up-down in map, a low narrow matte black stand that supports a tray-return shelf at its far upper end. Long low pale oak top recedes upward in orthographic top-down three-quarter map view, visible long side panels and short feet. Top-down footprint is very tall narrow, NOT a tall tower furniture. No trays or return shelf, just support stand. Native composition 1:3.69. 실제 호출에 `Target canvas 128x472 pixels.`를 덧붙였다.
  - 수정: 첫 결과의 원근 수렴이 커서, 평행한 세로 변의 위에서 보는 낮은 받침으로 재생성했다. 가로 폭을 억지로 늘리지 않아 좌우 여백은 16px이다.
- **BreadShelf.png (336×656)**: Final 336x656 tall portrait. TOP-DOWN VIEW exception: very long vertical rectangular bread display island, viewed from ABOVE, long axis straight vertical, narrow pale oak frame, two columns by FOUR rows of compartments. Compartments contain sliced bread loaves, croissants, donuts, muffins, each clearly identifiable, restrained warm natural food tones. Slim matte black lower base barely visible at bottom. No text, no price labels, no people, no floor, no chairs. Native 1:1.95 footprint. 실제 호출에 `Target canvas 336x656 pixels.`를 덧붙였다.
  - 수정: 생성 알파를 128에서 이진화하고 내용 영역을 크롭했다. 종횡비를 보존해 최근접 보간으로 축소한 뒤 하단 중앙에 배치했다. 색상 잡음을 줄이고 제한된 무채색·오크·세이지·음식색 팔레트로 디더링 없이 정리했다.
- **PlanterSegment.png (128×128)**: Final 128x128 square. REPEATING VERTICAL SEGMENT exception. Top-down three-quarter view of one segment of long narrow matte black rectangular planter divider filled densely with sage green leaves. Planter AND foliage continue through BOTH TOP and BOTTOM image boundaries with NO END CAPS and NO vertical margins. Left and right 4px transparent padding only. Top and bottom edges must match exactly so three copies join vertically. No ground, no shadows. 실제 호출에 `Target canvas 128x128 pixels.`를 덧붙였다.
  - 수정: 첫 결과가 긴 완제품 화분으로 나와 정사각형·조밀한 잎·끝판 없음으로 재생성했다. 비율 유지 축소와 크롭 뒤, 생성된 중앙 64px 높이 조각 및 그 상하 반전 조각을 이어 세로 주기 경계를 만들었다. 좌우 4px, 상하 여백 없음. 반사 대칭에 따른 패턴 반복감은 남는다.
- **BarSegment.png (128×160)**: Final 128x160 portrait. REPEATING HORIZONTAL SEGMENT exception. Window bar table with pale oak top spanning FULL WIDTH edge to edge, thin matte black support/legs below. Continuous identical LEFT and RIGHT boundaries, NO endcaps, NO horizontal margins. Only upper 4px transparent allowed, legs reach bottom edge. No chairs, windows, objects, floor or shadow. Horizontal front edge horizontal, top visible. Will repeat horizontally. 실제 호출에 `Target canvas 128x160 pixels.`를 덧붙였다.
  - 수정: 첫 결과가 넓은 일반 테이블로 나와 중앙 검정 다리 하나를 가진 좁은 바 조각으로 재생성했다. 양 끝 모서리를 크롭하고, 비율 유지 축소 후 상판 끝 열을 가로로 연장해 연결을 정리했다. 위 4px 투명, 좌우·하단 여백 없음.
- **Stool.png (96×128)**: Final 96x128 narrow portrait. ONE small modern bar stool, simple sage green seat and matte black slim legs with footrest. No backrest, no extra props. At 1 tile scale, slim stepped outline. 실제 호출에 `Target canvas 96x128 pixels.`를 덧붙였다.
  - 수정: 생성 알파를 128에서 이진화하고 내용 영역을 크롭했다. 종횡비를 보존해 최근접 보간으로 축소한 뒤 하단 중앙에 배치했다. 색상 잡음을 줄이고 제한된 무채색·오크·세이지·음식색 팔레트로 디더링 없이 정리했다.
- **Booth.png (336×256)**: Final 336x256 landscape. TWO-PERSON BOOTH intended against RIGHT wall. On LEFT one small empty pale oak table with matte black pedestal; on RIGHT ONE sage-green upholstered sofa for two, backrest along right edge. Both clearly visible, no wall, no floor, no dishes, no chairs or people. Camera front-facing three-quarter map view, not isometric. 실제 호출에 `Target canvas 336x256 pixels.`를 덧붙였다.
  - 수정: 생성 알파를 128에서 이진화하고 내용 영역을 크롭했다. 종횡비를 보존해 최근접 보간으로 축소한 뒤 하단 중앙에 배치했다. 색상 잡음을 줄이고 제한된 무채색·오크·세이지·음식색 팔레트로 디더링 없이 정리했다.
- **Table.png (256×192)**: Final 256x192 landscape. ONE four-person SQUARE cafe table ALONE. Empty pale natural oak tabletop, black steel legs. Broad square top, front edge exactly horizontal, top visible in front-facing three-quarter RPG view. NO CHAIRS, no stools, no dishes, no decor, no shadows. 실제 호출에 `Target canvas 256x192 pixels.`를 덧붙였다.
  - 수정: 생성 알파를 128에서 이진화하고 내용 영역을 크롭했다. 종횡비를 보존해 최근접 보간으로 축소한 뒤 하단 중앙에 배치했다. 색상 잡음을 줄이고 제한된 무채색·오크·세이지·음식색 팔레트로 디더링 없이 정리했다.
- **ChairLeft.png (96×128)**: Final 96x128 narrow portrait. ONE modern cafe chair FACING RIGHT, for placing LEFT of table. Backrest on LEFT side, seat and knees point RIGHT. Pale oak seat and backrest, thin matte black frame/legs. Obvious right-facing side-three-quarter view, not front-facing. No table or props. 실제 호출에 `Target canvas 96x128 pixels.`를 덧붙였다.
  - 수정: 생성 알파를 128에서 이진화하고 내용 영역을 크롭했다. 종횡비를 보존해 최근접 보간으로 축소한 뒤 하단 중앙에 배치했다. 색상 잡음을 줄이고 제한된 무채색·오크·세이지·음식색 팔레트로 디더링 없이 정리했다.
- **TrayOnTable.png (160×112)**: Final 160x112 landscape. ONE used matte black rectangular tray with TWO EMPTY cups: one warm white ceramic mug and one empty clear plastic cup. No table, food, napkin, dishes or other props. Top-down front-facing three-quarter view matching table. All rims clearly empty, pale gray flat glass highlights. 실제 호출에 `Target canvas 160x112 pixels.`를 덧붙였다.
  - 수정: 생성 알파를 128에서 이진화하고 내용 영역을 크롭했다. 종횡비를 보존해 최근접 보간으로 축소한 뒤 하단 중앙에 배치했다. 색상 잡음을 줄이고 제한된 무채색·오크·세이지·음식색 팔레트로 디더링 없이 정리했다.
- **ChairRight.png (96×128)**: 최종 ChairLeft.png를 Pillow ImageOps.mirror로 정확히 좌우 반전했다. 별도 생성 호출은 없으며 명암도 함께 반전된다.

## 재생성 지시

- StationDrinkBar 최종 전체 프롬프트: Use case: style-transfer. Create ONE production sprite for a Unity modern minimalist cafe map, using the reference espresso station ONLY as strict rendering style reference, not subject. Match its crisp stepped pixel edges, thin charcoal outline ~2px at 128px scale, broad clean shapes, 2-3 discrete flat shades per material, matte gray stainless steel, matte black, warm white and pale low-saturation natural oak. Sage green only accent except natural food colors. No gradients, blur, antialiasing, dither, grain noise, text, numerals, logos, ground shadows, floor, scenery or unrequested props. Orthographic front-facing three-quarter RPG view, horizontal front edges horizontal, verticals vertical, top visible, NOT isometric. Light upper-left. Truly transparent background. Design natively for requested aspect ratio, never stretch. Entire object visible, centered, 4px safe padding at final resolution, base at bottom padding. Restrained simple geometry like reference, readable at small final size. ONE floor-standing DRINK PREPARATION STATION. Design final content bounding box 152px wide and184px high. Front-facing three-quarter orthographic. Cabinet is NARROW LOW SINGLE-DOOR matte black and stainless cabinet, width152px height85px, entirely in bottom half. Tall syrup bottles and milk carton occupy top99px. On top EXACTLY one compact digital scale, THREE narrow syrup pump bottles tightly grouped, ONE milk carton and TWO small tea boxes beside it. All blank, no text. Equipment height approximately equals cabinet height. NOT a tall wardrobe, NOT a wide two-door cabinet. No long empty metal door panels, no additional shelves. Pale oak only on thin top edge. Crisp flat 2-3tone clean pixel shapes. No texture noise or glow.
- StationDrinkBar 중간 수리: `Repair this exact sprite. The right lower stainless cabinet door has a large unintended dark transparent hole and cloudy halo. Replace the entire right cabinet door surface with solid opaque uniform light gray metal with one simple flat diagonal shadow block. No hole, no glow, no noisy pixels. Keep all equipment, proportions, outline, composition unchanged. Transparent background outside object only. No transparency within cabinet. Crisp stepped pixel art.`
- TrayStand 재생성 추가: `Top-down camera, sides of very long footprint parallel vertical, NOT tapering to narrow distant end. Low floor stand seen mostly from above, not tall tower. Footprint nearly FOUR times longer than width.`
- PlanterSegment 재생성 추가: `ONE SQUARE TILE of dense leaves viewed from directly ABOVE, fill almost ENTIRE square width with planter and leaves, not a tall planter portrait. Frame sides exactly at x4 and x123. No front panel, no endcaps, no blank empty center, foliage fills whole tile. Seamless top-bottom.`
- BarSegment 재생성 추가: `ONE NARROW TALL TILE, content 128 wide x156 tall, NOT wide table. A continuous horizontal wooden bar top spans tile at y4..45 then one narrow black support centered below extending to bottom, both outer edges below tabletop transparent. No corner taper at left/right, no side/end edges. Simple infinite bar tabletop horizontal strip with single leg. No extra horizontal bottom rail.`

## 후처리와 검사

- 생성 전 원본은 Sources/에 보존했다. 일반 오브젝트는 늘리거나 찌그러뜨리지 않았다. 동일 배율 최근접 축소 뒤 투명 캔버스에 배치했다. 반복 조각은 위에 기록한 크롭·주기 연결 처리를 사용했다.
- 최종 26개 모두 지정 크기, RGBA, 알파 0/255를 실제 PNG에서 검사했다. 타일 5개는 알파 255이다. 투명 픽셀 RGB는 0이다.
- 일반 오브젝트 19개 모두 하단 정확히 4px, 나머지 방향 최소 4px 여백이다. **사방 정확히 4px 조건은 충족하지 못했다.** 아래 표는 실제 값이며, 비율 보존을 우선해 남은 공간을 투명하게 두었다.
- 타일 5개와 반복 조각 2개의 지정 방향 반대편 경계 픽셀이 완전히 같다. CheckWall/Floor/FloorKitchen/Counter/Door/PlanterSegment/BarSegment.png를 직접 열어 확인했다. 화분 끝단과 바 상판 연결부의 초기 자국을 수정한 뒤 재검수했다.
- ChairRight의 모든 RGBA 픽셀이 ChairLeft의 좌우 반전과 일치한다.
- Sheet.png는 1:1 크기로 모든 26개와 참조 에스프레소·플레이어를 모았다. 원본과 최종 시트를 직접 확인했고 음료대 및 반복 조각을 재생성했다.
- `bash .github/scripts/check-repo.sh`: 통과 (파일 1353개). 작업 전후 `git status --porcelain` 바이트 일치. 기존 사용자 변경은 그대로 두었다.
- 세부 기계 검사: Validation.json. 재현 스크립트와 프롬프트 목록: Sources/Process.py, Sources/Jobs.json.

## 남은 주의점

파일 누락은 없다. 위의 정확한 4px 여백 조건은 미충족이다. 벽은 요청대로 각 타일 하단에 굽도리가 있어 두 칸 높이 적층 시 중간 띠가 생긴다. 바닥과 화분은 넓게 배치하면 반복 무늬가 보일 수 있다. 빵 진열대는 다른 단순 기기보다 세부 묘사가 많고, 일부 금속 면에는 작은 픽셀 명암 덩어리가 남아 있다. 이 폴더 결과는 Unity에 연결하지 않았으므로 실제 씬의 점유 폭·물리 충돌·앉는 위치는 검증하지 않았다.

## 실제 여백 (왼쪽 / 위 / 오른쪽 / 아래, px)

| 파일 | 여백 |
|---|---|

| StationDishwash.png | 4 / 35 / 4 / 4 |
| StationShakeBar.png | 4 / 41 / 4 / 4 |
| StationIceMaker.png | 8 / 4 / 9 / 4 |
| StationCupShelf.png | 20 / 4 / 21 / 4 |
| StationDrinkBar.png | 13 / 4 / 14 / 4 |
| StationWater.png | 7 / 4 / 8 / 4 |
| StationTowel.png | 4 / 47 / 4 / 4 |
| StationDessertCase.png | 6 / 4 / 6 / 4 |
| StationPos.png | 4 / 26 / 4 / 4 |
| StationPickup.png | 4 / 9 / 4 / 4 |
| StationTrayReturn.png | 4 / 40 / 4 / 4 |
| TrayStand.png | 16 / 4 / 16 / 4 |
| BreadShelf.png | 46 / 4 / 46 / 4 |
| Stool.png | 9 / 4 / 10 / 4 |
| Booth.png | 4 / 37 / 4 / 4 |
| Table.png | 10 / 4 / 11 / 4 |
| ChairLeft.png | 4 / 11 / 4 / 4 |
| TrayOnTable.png | 4 / 31 / 4 / 4 |
| ChairRight.png | 4 / 11 / 4 / 4 |
- **WallPlain.png (128×128)**: 이미지 생성 없이 Pillow로 Wall.png의 벽 색 #F3F1E9(RGBA 243, 241, 233, 255)을 그대로 채운 굽도리 없는 민무늬 타일. 위쪽 벽 윗줄·옆벽용이며 저장 PNG의 128×128 RGBA, 전체 알파 255, 좌우·상하 경계 일치를 실제 검사함.


## 창가 바, 화분, 카운터 수정 (ADR-0016)

Generated with OpenAI built-in image_gen (내장 이미지 생성 도구).

스타일 기준: `C:/Users/k9425/Desktop/cafe-time/Assets/_Project/Art/Sprites/Cafe/StationEspresso.png`.
문제 확인: `../style_v2_preview_game.png`.
기존 공통 프롬프트: `../style_v2/Generation.md`.

2026-11-05. 요청된 3종만 다시 생성했다. 결과와 생성 원본은 이 style_v3 폴더에 저장했으며 저장소 파일, Unity 씬, 에셋 및 ADR은 변경하지 않았다.

## 공통 프롬프트

Use case: style-transfer. Create ONE production pixel art sprite for a Unity modern minimalist cafe map. Use the reference espresso station ONLY as strict rendering style reference, not subject. Match crisp stepped pixel edges, thin charcoal outlines about 2px at final 128px scale, broad clean shapes, 2-3 discrete flat shades per material, pale low-saturation natural oak, matte charcoal, warm white, sage green. No gradients, blur, antialiasing, dither, grain noise, text, numerals, logos, ground shadows, floor, scenery, props. Orthographic front-facing three-quarter RPG view, horizontal edges horizontal, verticals vertical, top visible, NOT isometric. Light upper-left. Design natively for requested aspect ratio. File-specific geometry overrides all generic padding. 

## 파일별 실제 최종 프롬프트

### BarSegment.png

Use case: style-transfer. Create ONE production pixel art sprite for a Unity modern minimalist cafe map. Use the reference espresso station ONLY as strict rendering style reference, not subject. Match crisp stepped pixel edges, thin charcoal outlines about 2px at final 128px scale, broad clean shapes, 2-3 discrete flat shades per material, pale low-saturation natural oak, matte charcoal, warm white, sage green. No gradients, blur, antialiasing, dither, grain noise, text, numerals, logos, ground shadows, floor, scenery, props. Orthographic front-facing three-quarter RPG view, horizontal edges horizontal, verticals vertical, top visible, NOT isometric. Light upper-left. Design natively for requested aspect ratio. File-specific geometry overrides all generic padding. BarSegment.png final target 128x160 portrait. OPAQUE rendering. ONE TILE ONLY of an infinitely long WINDOW BAR TABLE, seamless horizontal repeat. ENTIRE canvas is closed furniture surfaces edge to edge, no background or outside padding. TOP y0..55 (56 of 160px) is a wide pale oak tabletop seen from above. y56..63 is solid oak front lip thickness. y64..159 is a closed continuous pale oak modestly shaded apron panel extending all way to bottom. NO legs, NO feet, NO open space below, NO dividers, NO vertical seams, NO side outline, NO endcaps. Exactly horizontal top/front boundary. Not a complete freestanding cabinet. Quiet broad solid oak planes. NO dramatic lighting or diagonal shadows, absolutely NO gradient: only TWO or THREE FLAT solid colors for oak and a charcoal line. Sparse small wood marks optional. Entire image opaque. Left and right edges join seamlessly. Pixel art not a realistic render.

### PlanterSegment.png

Use case: style-transfer. Create ONE production pixel art sprite for a Unity modern minimalist cafe map. Use the reference espresso station ONLY as strict rendering style reference, not subject. Match crisp stepped pixel edges, thin charcoal outlines about 2px at final 128px scale, broad clean shapes, 2-3 discrete flat shades per material, pale low-saturation natural oak, matte charcoal, warm white, sage green. No gradients, blur, antialiasing, dither, grain noise, text, numerals, logos, ground shadows, floor, scenery, props. Orthographic front-facing three-quarter RPG view, horizontal edges horizontal, verticals vertical, top visible, NOT isometric. Light upper-left. Design natively for requested aspect ratio. File-specific geometry overrides all generic padding. PlanterSegment.png final 128x128. ONE vertically repeating segment of a long planter divider viewed obliquely from above. OPAQUE rendering on plain white canvas (white is padding only). The planter runs vertically across BOTH top and bottom boundaries with NO end caps, no top or bottom margin. At final scale white columns x0..3 and124..127 only, continuous matte black planter side WALLS x4..19 and108..123 (16px each), with a narrow top-facing rim and slightly shaded inner face clearly showing depth. Between walls, a few LARGE broad overlapping sage green leaf clusters in THREE discrete FLAT shades, chunky simple leaves not tiny scattered leaf texture. Leaves have clear light upper surfaces and dark overlapping undersides. Planter should read as solid rectangular raised trough with plants inside, not leaf wallpaper. 2-3 shades only, no texture noise. Top and bottom continue seamlessly. Single square tile only. No front end panel, no floor or shadows.

### Counter.png

Use case: style-transfer. Create ONE production pixel art sprite for a Unity modern minimalist cafe map. Use the reference espresso station ONLY as strict rendering style reference, not subject. Match crisp stepped pixel edges, thin charcoal outlines about 2px at final 128px scale, broad clean shapes, 2-3 discrete flat shades per material, pale low-saturation natural oak, matte charcoal, warm white, sage green. No gradients, blur, antialiasing, dither, grain noise, text, numerals, logos, ground shadows, floor, scenery, props. Orthographic front-facing three-quarter RPG view, horizontal edges horizontal, verticals vertical, top visible, NOT isometric. Light upper-left. Design natively for requested aspect ratio. File-specific geometry overrides all generic padding. Counter.png final target 128x128 square. ONE seamless horizontally repeatable service counter TILE. Fully OPAQUE edge to edge with NO background, NO margins, NO side edges or endcaps. Entire image is furniture surface. Upper exactly 36/128 of image: broad pale natural oak countertop viewed from above with visible thin front lip. Lower portion: LIGHT PALE OAK front facade with subtle vertical wooden panels, broad panels with very thin low contrast seams, NO black front band. Only bottom 6/128 is a thin charcoal toe kick. Very sparse wood marks, quiet clean oak, not orange, not dark brown. Straight horizontal top edge at canvas top, edge-to-edge across full width. No furniture legs, no handles, no doors, no objects. Left and right image edges match invisibly. Do not draw an isolated cabinet: draw only continuous repeatable surface.

## 생성 및 규격 처리

- 각 에셋을 별도 image_gen 호출로 생성했다. 모든 호출에 StationEspresso.png를 referenced_image_paths로 전달했다.
- 최초 BarSegment는 transparent_background=true로 생성했으나 내부 투명 구멍이 생겨 폐기했다. Sources/BarSegmentRejected.png와 Sources/Prompts.json에 이력과 최초 프롬프트를 보관했다. 최종 3종 원본은 불투명으로 생성하고, 사용자 지정 직사각형 여백만 최종 PNG에서 투명 처리했다.
- Sources/의 PNG는 생성 원본 그대로다. Sources/Process.py는 원본을 보존하며 최근접 보간으로만 축소한다. 디더링 없이 오크 3색과 차콜, 세이지 그린 3색과 화분 벽 명암으로 제한해 생성 원본의 미세 그라데이션을 정리했다. 투명 픽셀 RGB는 0이다.
- BarSegment: 생성 원본의 상판·앞면 두께·닫힌 하부 패널을 구간별로 맞췄다. 최종 상판 y4~59는 56px, 앞면 두께 y60~67은 8px, 닫힌 오크 하부는 y68~159다. 다리와 세로 칸 구분이 없다. 여백은 위 4px, 좌우·아래 0px.
- PlanterSegment: 원본 좌우 흰 여백을 잘라 큰 잎과 연속 화분 벽을 사용했다. 밝은 원본 테두리는 차콜로 정리했다. 벽과 테두리 영역은 양쪽 약 16px이며 큰 잎이 안쪽에 겹친다. 좌우 4px는 투명, 위아래 0px. 경계 근처 6px 범위에서 상하를 기존 팔레트로 연결했다. 상하 반사 반복은 사용하지 않았다.
- Counter: 위쪽 흰 여백을 자르고 상판을 36px, 오크 세로 패널을 86px, 얇은 차콜 걸레받이를 6px로 맞췄다. 전체 불투명이다.
- 가로 반복 2종은 끝 열을 시작 열에 맞췄다. 화분은 시작·끝 행이 일치한다. 이미지 안에 글자·숫자·로고는 없다.

## 실제 PNG 검사 및 시각 확인

| 파일 | 크기 | 알파 값 | 내용 경계 (left, top, right, bottom) | 반복 |
|---|---|---|---|---|
| BarSegment.png | 128×160 | 0, 255 | 0, 4, 128, 160 | 가로 |
| PlanterSegment.png | 128×128 | 0, 255 | 4, 0, 124, 128 | 세로 |
| Counter.png | 128×128 | 255 | 0, 0, 128, 128 | 가로 |

저장된 PNG를 다시 읽어 크기·RGBA 모드·알파·여백·반복 방향의 양끝 RGBA 일치를 검사했다. 상세 결과는 Validation.json에 있다.

- CheckBarSegment.png: 가로 5회 반복, 640×160. 직접 열어 상판과 막힌 하부의 연결을 확인했다. 기둥·울타리 형태는 없다.
- CheckPlanterSegment.png: 세로 3회 반복, 128×384. 직접 열어 잎과 벽이 상하에 이어지는지 확인했다. 큰 잎 배치의 주기적 반복은 보인다.
- CheckCounter.png: 가로 5회 반복, 640×128. 직접 열어 상판·밝은 앞판·얇은 걸레받이의 연결을 확인했다. 세로 패널 구분선은 의도된 무늬다.

확인 이미지는 알파를 밝은 중성 배경 위에 합성한 PNG이며 원본 에셋의 알파에는 영향을 주지 않는다. Unity 임포트나 실제 씬 배치는 수행하지 않았다. Point (no filter), mipmap 끔으로 사용하는 기존 규격을 유지한다.


## 벽 재작업 (ADR-0016)

# 벽 그림 v4 생성 기록

- 도구: OpenAI 내장 `image_gen` (5개 파일별 개별 호출). CLI/API는 사용하지 않았다.
- 날짜: 2026-11-05.
- 스타일 참조: `Assets/_Project/Art/Sprites/Cafe/StationEspresso.png`를 직접 열어 확인했다. 창문 호출에는 이미지 파일도 첨부했다. 벽 호출에는 확인한 스타일을 텍스트로 지정했다.
- 구조 참조: `../style_v2_preview_game.png`.
- 공통 프롬프트 참조: `../style_v2/Generation.md`. 모던 미니멀 도트 스타일을 유지하되, 이번 요청의 벽 색·불투명·여백 규격을 우선했다.
- 저장소 파일은 변경하지 않았고 `style_v3`는 읽거나 쓰지 않았다. 이번 결과는 임시 시안이며 ADR 변경과 Unity 연결은 하지 않았다.

## 파일별 실제 프롬프트

### WallPlain.png

```text
Use case: stylized-concept. Production Unity modern minimalist cafe map tile. Match the provided espresso machine style reference only in rendering: crisp restrained pixel art, broad clean flat shapes, discrete matte colors, no gradients, blur, antialiasing, grain, dithering, text, numerals, logo, shadow or props. Tile exception overrides reference object outline and padding: flat straight-on surface, no perspective, no outline, no margins, fully opaque edge-to-edge. Target final canvas 128x128 pixels. WallPlain.png: a uniform quiet warm greige painted wall face, near #D9D4C8. NOT WHITE. Almost single solid color, absolutely no texture, no trim on any edge, no framing. Horizontally seamless, all four edges same greige. This is the UPPER row of a two-row back wall.
```

### Wall.png

```text
Use case: stylized-concept. Production Unity modern minimalist cafe map tile. Match the provided espresso machine style reference only in rendering: crisp restrained pixel art, broad clean flat shapes, discrete matte colors, no gradients, blur, antialiasing, grain, dithering, text, numerals, logo, shadow or props. Tile exception overrides reference object outline and padding: flat straight-on surface, no perspective, no outline, no margins, fully opaque edge-to-edge. Target final canvas 128x128 pixels. Style reference: the espresso sprite previously shown. Wall.png: LOWER hall back-wall row. Upper 118/128 of image is absolutely uniform warm greige #D9D4C8 matching upper wall. Bottom exactly 10/128 image height is one continuous pale low-saturation natural oak baseboard, light tan #CAB58F, no black. It runs flush from left to right edge. Flat two-color game texture, no outline, no vertical joints, no wood grain, no bevel, no highlights. Horizontal repeat left and right edges identical. No trim at top.
```

### WallKitchen.png

```text
Use case: stylized-concept. Production Unity modern minimalist cafe map tile. Match the provided espresso machine style reference only in rendering: crisp restrained pixel art, broad clean flat shapes, discrete matte colors, no gradients, blur, antialiasing, grain, dithering, text, numerals, logo, shadow or props. Tile exception overrides reference object outline and padding: flat straight-on surface, no perspective, no outline, no margins, fully opaque edge-to-edge. Target final canvas 128x128 pixels. WallKitchen.png: LOWER kitchen back-wall row. Near-white matte subway ceramic rectangular tiles with very light gray thin grout. Exactly four equal horizontal courses, each course 32 final pixels high; bricks 64 final pixels wide, offset by 32 final pixels on alternating rows. Straight flat front face. Thin continuous warm charcoal #45413B finishing strip only along top edge, 2 final pixels high. NO dark baseboard at bottom. NO shadows, bevels, gloss or 3D tiles. Horizontally seamless repeating tile, left/right boundary pixel profiles exactly match. Clean large minimal tile pattern. Upper wall above is warm greige #D9D4C8; this tile begins under it.
```

### WallTop.png

```text
Use case: stylized-concept. Production Unity modern minimalist cafe map tile. Match the provided espresso machine style reference only in rendering: crisp restrained pixel art, broad clean flat shapes, discrete matte colors, no gradients, blur, antialiasing, grain, dithering, text, numerals, logo, shadow or props. Tile exception overrides reference object outline and padding: flat straight-on surface, no perspective, no outline, no margins, fully opaque edge-to-edge. Target final canvas 128x128 pixels. WallTop.png: TOP SURFACE ONLY of cafe side walls, bottom wall and kitchen partition. Entire canvas a completely solid DARK WARM CHARCOAL #45413B. Uniform flat color all pixels, no decorations or features. NO wall FRONT face, NO top highlight, NO edge lines, NO border, NO white, NO baseboard, NO noise or lighting. Must repeat seamlessly horizontally AND vertically without visible seams. Pure flat dark charcoal material swatch fills whole square.
```

### WindowHall.png

```text
Use case: style-transfer. Create ONE WindowHall.png production sprite for a Unity modern minimalist cafe map. Use the espresso machine reference as strict rendering style reference ONLY, not subject: crisp stepped pixel edges, broad simple shapes, 2-3 discrete flat shades per material, restrained desaturated palette. ONE horizontal rectangular wall window in straight front elevation, precisely TWO panes split by ONE thin vertical charcoal mullion at center. Thin matte warm charcoal outer frame. Through glass: pale muted blue sky in upper area and quiet sage green leafy tree silhouettes in lower area, simple block shapes, no other scenery. Entire window opaque including panes; ONLY outside frame truly TRANSPARENT alpha 0. Target final canvas 256x160, frame bounding box x4..251 y4..155, exact FOUR final-pixel clear margin on all four sides. Wide rectangular silhouette 248:152, no perspective, no sill protrusions, no bevel, NO SHADOW, NO text, logo, grid, extra mullions, curtains or wall. No gradients, antialiasing, blur, grain, dither or semitransparent pixels. Pixel game art matching reference, no thick black outline. Design for final 256x160 ratio.
```

## 최종 규격 정리

생성 원본은 `Sources/*.png`, 실제 프롬프트와 원본 경로는 `Sources/Jobs.json`, 정리·합성·검사 스크립트는 `Sources/Process.py`에 보존했다. 다음 처리는 Pillow로 수행했다.

- WallPlain: 생성된 거의 단색인 벽 면의 미세한 색 흔들림을 #D9D4C8로 통일. 128×128, 외곽선·여백 없음.
- Wall: 위 118px은 WallPlain과 동일한 #D9D4C8, 하단 10px 오크 굽도리는 #CAB58F로 통일. 검은 굽도리 없음.
- WallKitchen: 생성한 4줄 엇갈린 서브웨이 타일 모양을 최근접 축소하고 무광 타일 #F5F3EF / 줄눈 #E0DED8 / 마감선 #45413B로 정리. 위 마감선은 2px. 좌우 경계 픽셀을 동일하게 맞춤.
- WallTop: 생성된 짙은 윗면을 #45413B 단색으로 통일. 가로·세로 반복 가능.
- WindowHall: 생성 알파를 128 기준으로 이진화해 프레임 경계까지 크롭하고 248×152로 규격 조정한 뒤 256×160 투명 캔버스의 (4,4)에 배치. 생성본의 창 가로세로 비율은 최종 프레임 규격에 맞게 조정했다. 프레임·하늘·나무의 5색 팔레트로 정리해 그라데이션 얼룩 제거. 프레임 내부는 불투명, 프레임 외부는 알파 0. 그림자 없음.

## 합성 및 실제 검사

`CheckWall.png`는 1536×384, 12칸×3줄이며 한 칸은 128px이다. 양 끝 1칸씩은 세 줄 모두 WallTop, 안쪽 왼쪽 5칸은 주방, 오른쪽 5칸은 홀이다. 첫 줄은 WallPlain, 둘째 줄은 각각 WallKitchen/Wall, 셋째 줄은 `../style_v2/FloorKitchen.png`와 `../style_v2/Floor.png` 원본을 가져왔다. 홀 벽 (960,40)에 WindowHall을 합성했다. 정면 벽과 옆벽 윗면, 주방·홀 바닥 경계, 창문을 실제 열어 눈으로 확인했다.

`Validation.json`에 실제 PNG 검사 결과를 기록했다.

- 벽 4종 모두 128×128 RGBA, 전체 알파 255.
- 창문 256×160 RGBA, 알파 값은 0/255만 존재, 사방 여백 정확히 4px.
- 벽 4종 좌우 경계 일치, WallTop 상하 경계 일치.
- WallPlain 하단과 Wall 상단 색 일치. 주방의 경계는 의도한 2px 차콜 마감선으로 구분.
- CheckWall 1536×384 RGBA, 전체 알파 255.

Unity 임포트와 게임 내 배치는 이번 작업 범위에 포함하지 않았다.

저장소 공통 검사: `bash .github/scripts/check-repo.sh` 통과 (파일 1353개).


## PR #8 교체 (2026-11)

Codex(AI 에이전트)로 다시 만들어 교체한 것으로 보인다. 도구 확인과 파일별 프롬프트는 작성자에게 받아 보충한다.

- 교체한 파일: Booth.png, BreadShelf.png, ChairLeft.png, ChairRight.png, Counter.png, Floor.png, PlanterSegment.png, StationCupShelf.png, StationDessertCase.png, StationDishwash.png, StationDrinkBar.png, StationEspresso.png, StationIceMaker.png, StationPickup.png, StationPos.png, StationShakeBar.png, StationTowel.png, StationTrayReturn.png, StationWater.png, Stool.png, Table.png, WindowHall.png

## 2026-11-12 퇴식구를 세로 카운터 하나로 (StationTrayReturn.png, StationTrayReturn1~4.png)

- 요청: 맵의 퇴식구도 픽업대처럼 다가가면 **전체**에 노란 테두리가 씌워지게, 크기·디자인 조정, 쟁반이 쌓였을 때만 접시·쓰레기가 보이게 (창을 열기 전에).
- 예전에는 받침대(`TrayStand.png`, 장식)와 그 위 작은 퇴식구(`StationTrayReturn.png` 128×128)가 따로라 테두리가 위쪽 작은 그림에만 생겼다. 둘을 홀 왼쪽 벽을 따라 세로로 긴 오크 카운터 한 그림으로 합쳤다. `TrayStand.png` 는 더 쓰지 않는다(파일은 남겨 둠).
- 도구: Python 3.13 + Pillow 12 + numpy 2.2 절차적 그림(생성형 이미지 도구 없음). 4배 슈퍼샘플링 후 Lanczos 축소, 맵이 Point 필터라 알파 40 미만은 지웠다. 스크립트 `draw_map_tray.py` 는 Assets 밖 scratchpad 에만 두었다.
- 스타일 참조: `StationPickup.png`(오크 상판 #E7AC72~#BB7744, 진갈색 다리 #2D1F19, 외곽선 #1E120E, 아래 선반), `TrayOnTable.png`(검정 쟁반 위 흰 잔·플라스틱 컵), docs/ART_STYLE.md 1장 카페 맵 예외(모던 미니멀, 차콜 외곽선, 왼쪽 위 빛)와 5장 맵 규격(1칸 = 128px, 기준점 아래 가운데).
- 지시: “위에서 비스듬히 본 세로로 긴 오크 카운터(1칸 × 3.5칸). 윗면에 쟁반 자리 4칸이 옅게 들어가 있고, 앞(아래)쪽에 상판 두께와 진갈색 다리 두 개, 오크 아래 선반. 쟁반은 TrayOnTable 과 같은 검정 쟁반에 남은 커피 자국이 있는 흰 잔, 음료가 조금 남은 플라스틱 컵, 부스러기와 포크가 있는 접시, 빨대, 구겨진 냅킨, 티백을 칸마다 다르게 섞어 담는다. 글자 없음.”

| 파일 | 내용 | 크기 |
|---|---|---|
| StationTrayReturn.png | 빈 카운터 (쟁반 자리 매트 4칸만) | 128×448 |
| StationTrayReturn1.png | 앞쪽 1칸에 쟁반 (잔·플라스틱 컵·빨대·냅킨) | 128×448 |
| StationTrayReturn2.png | + 2번째 칸 (접시·잔·냅킨) | 128×448 |
| StationTrayReturn3.png | + 3번째 칸 (플라스틱 컵 2·빨대·티백) | 128×448 |
| StationTrayReturn4.png | + 4번째 칸 (잔·접시·빨대). 4칸 = `GameBalance.trayReturnSlots` | 128×448 |

- 쟁반 가운데는 그림 위에서 y = 84, 164, 244, 324 px (앞쪽 칸이 324). 다섯 그림 모두 카운터 실루엣이 같아 노란 테두리(`Outlines/StationTrayReturnOutline.png`, 빈 카운터 그림으로 자동 생성)가 어느 상태에서도 맞는다.
- 배치: 아래 가운데 (1.5, 3.2), 1칸 × 3.5칸. 충돌 영역은 예전 받침대와 같은 폭 0.75 × 높이 3.3 이라 퇴식구 앞 통로 폭은 그대로다(ADR-0025). 벽에 붙은 가구라 예전 받침대처럼 캐릭터보다 뒤에 그린다(sortingOrder -1).
- 반납된 쟁반 수에 따라 `TrayReturnView` 가 그림을 바꾼다. 새 PNG 의 `.meta` 는 Unity 가 만든다.


## 빵 진열대 재제작 (2026-11-17)

- 도구: OpenAI 내장 `image_gen` (진열대 최초 생성 + 선반 깊이 수정), Pillow (RGBA·알파 정리, 최근접 크기 조정, 칸 정렬, 팔레트 정리, 실제 픽셀 측정).
- 스타일 참조: 교체 전 `Assets/_Project/Art/Sprites/Cafe/BreadShelf.png` (목재·크림 색과 외곽선), `Assets/_Project/Art/Sprites/Cafe/Booth.png` (맵 가구 시점), `Assets/_Project/Art/Title/CafeInterior.png` (색·분위기). 최초 생성에 세 파일을 직접 전달했고, 수정에는 최초 생성본을 전달했다.
- 이번 요청의 월넛·크림·허니 색을 우선했다. 스케일 1 tile = 128px, 정면 3/4 탑다운, 왼쪽 위 조명. 2열 × 4행, 모든 칸은 비어 있으며 음식·장식·글자가 없다.
- 최종 파일: `BreadShelf.png`, **336×640px RGBA**. 불투명 바운딩 박스는 왼쪽 위 기준 `(4, 4, 332, 636)` (오른쪽·아래 끝 제외). 사방 정확히 4px 투명 여백, 하단 중앙 정렬. 기존 `BreadShelf.png.meta`는 보존했다.

### BreadShelf.png 실제 프롬프트

최초 생성:

```text
Production Unity sprites for a cozy Korean pixel art cafe game. Crisp stepped pixel outlines; warm walnut, honey gold and cream palette; transparent backgrounds; fully visible edges with padding. Use case: style-transfer. Orthographic front-facing 3/4 top-down RPG map view, horizontal front edges horizontal, verticals vertical, NOT isometric. Light upper-left. Crisp pixel art with simple 2-3 flat shade blocks, no gradient, blur, antialiasing, grain, dither, text, logos, plate, ground, shadow or scenery. Image 1 is the existing BreadShelf to remake: preserve its warm wood colors and stepped rendering, REMOVE ALL FOOD. Image 2 Booth is camera/pixel reference; image 3 CafeInterior palette/mood only. ONE very tall narrow walnut bakery display shelf, cream and honey interior. Target canvas 336 x 640 RGBA, 4px transparent margin each side, base reaches bottom margin. EXACTLY TWO COLUMNS and FOUR ROWS = EIGHT EMPTY identical rectangular compartments aligned on a regular grid. Every compartment has clearly visible cream back and deep honey horizontal floor board seen from above, large enough for 3 small pastries across and 2 deep. Compartments are equal width and equal height, horizontal rectangular floor placement surfaces. No food, no trays, no decorations, no glass, no labels. Keep outer shelf proportions 328 wide x632 high. Minimal top rim, sturdy slim walnut frame and central divider. Clearly front-facing 3/4 view consistent with map furniture, no tilted axes.
```

최초 프롬프트 뒤에 다음 지시를 추가하여 최초 생성본의 선반 판 깊이를 수정했다:

```text
CORRECTION to supplied generated shelf: Keep the exact two columns and four rows and warm palette, but each compartment must be a SHALLOW OPEN BAKERY BIN seen from above, not a tall empty bookcase cubby. The visible horizontal honey floor surface must occupy the LOWER TWO THIRDS of EVERY opening, with only upper one third cream back wall. This is essential: large broad floor planes to place 3 pastries across and 2 rows deep. No tall back walls. Eight openings exactly equal size with regular pitch. Keep camera horizontal edges horizontal. Floor planes should have straight horizontal front and rear edges and minimal angled side trim. No food or decoration. Output tall portrait aspect 336:640, not square.
```

### 최종 규격 처리

- 생성본의 알파 128 이상 영역을 불투명으로 정리하고 내용 경계를 잘라 328×632px로 최근접 조정한 뒤, 336×640px 캔버스의 (4,4)에 배치했다.
- 생성된 첫 번째 칸을 기준으로 칸의 크기와 간격을 정규화했다. 왼쪽 위 기준 140×142px 칸 단위를 x=24/172, y=36/178/320/462에 반복 배치했다. 칸 안쪽 뒤판 높이를 줄이고 생성된 선반 판을 세로로 늘려 깊이를 확보했다. 새 소품은 그리지 않았다.
- 미세한 생성 노이즈는 3×3 중앙값 필터와 생성본에서 추출한 12색 고정 팔레트(디더링 없음)로 정리했다. 투명 픽셀 RGB는 0, 알파는 0/255다.
- 칸 안쪽 전체 개구부와 빵 배치 영역은 다르다. 아래 표는 **크림 뒤판, 경사진 뒤쪽 모서리, 짙은 전면 두께와 프레임을 제외한 선반 윗면 안쪽의 직사각형**이다.

### 실제 측정한 칸 좌표

최종 저장 PNG를 다시 읽어 색 경계를 측정했다. 이미지 **왼쪽 아래 (0,0)** 기준, 단위 px. 사각형 범위는 `[x, x+너비) × [y, y+높이)`다. 왼쪽 위 기준 측정 영역은 x=30/178, y=88/230/372/514, 각 128×64px이며, `y = 640 - (위쪽 y + 높이)`로 변환했다. 여덟 영역의 픽셀 내용도 일치한다.

| 칸 | x | y | 너비 | 높이 |
|---|---|---|---|---|
| 1 (행1 왼쪽) | 30 | 488 | 128 | 64 |
| 2 (행1 오른쪽) | 178 | 488 | 128 | 64 |
| 3 (행2 왼쪽) | 30 | 346 | 128 | 64 |
| 4 (행2 오른쪽) | 178 | 346 | 128 | 64 |
| 5 (행3 왼쪽) | 30 | 204 | 128 | 64 |
| 6 (행3 오른쪽) | 178 | 204 | 128 | 64 |
| 7 (행4 왼쪽) | 30 | 62 | 128 | 64 |
| 8 (행4 오른쪽) | 178 | 62 | 128 | 64 |

### 이번 재제작 검증

- 최종 PNG 9개를 다시 읽어 지정 크기, RGBA, 알파 0/255, 여백, 하단 중앙 정렬을 검사했다. 진열대의 여덟 배치 영역은 완전 불투명이며 픽셀 내용이 서로 같다.
- 기존 BreadShelf.png.meta의 SHA-256은 작업 전후 동일하다. 에이전트는 .meta, 씬, 프리팹, .asset, 코드를 생성하거나 수정하지 않았다. 커밋하지 않았다.
- `bash .github/scripts/check-repo.sh`: 통과 (추적 파일 1921개). 이 검사는 추적 파일을 대상으로 하므로 새 파일의 Unity 임포트 확인을 대신하지 않는다.

### Unity 확인

1. Unity 6000.6.4f1로 돌아가 변경 PNG와 새 `Bakery/` 폴더를 임포트한다. 새 파일과 폴더의 `.meta`는 Unity가 생성하게 한다.
2. Sprite (2D and UI), Single, PPU 128, Point (no filter), Mip Maps 끔, Alpha Is Transparency 켬, Pivot Bottom Center를 확인한다.
3. Cafe 씬에서 진열대 크기와 빵 겹침·배치 간격을 확인한다. 48×40px 빵 캔버스를 3×2로 놓을 때는 투명 여백을 겹치고 앞뒤 빵을 일부 겹치는 밀집 배치가 필요하다. 실제 Unity 배치·Play 테스트는 수행하지 않았다.


## 2026-11-17 작업 A — HUD·영수증·픽업대 개편

- 도구: OpenAI 내장 `image_gen.imagegen` 원화 생성/편집 + Python 3.14 / Pillow 후처리. API·CLI 생성은 사용하지 않았다.
- 글자: `Assets/_Project/Art/Fonts/Jua-Regular.ttf`, 3배 조판 후 Lanczos 축소. 이미지에는 고정 문구만 넣었다. 사람 손·워터마크·체커보드는 없으며 외부는 실제 투명 RGBA다.
- 아래는 이 요청에만 적용한 디자인이며 공통 팔레트·다른 화면 규칙은 변경하지 않았다. HUD 두 버튼의 부드러운 스타일은 이번 사용자 명시 요청을 우선했다. 새 ADR과 기존 ADR 변경은 없다.
- 생성 원본은 아래 경로에 보존했다. 후처리 스크립트·Manifest.json·Validation.json·합성 검수 PNG는 저장소 밖 임시 폴더에만 둔다: `C:\Users\k9425\AppData\Local\Temp\claude\bd37fc10698b196c\1ac9cc50-e1f2-4923-a674-160ca3239d3d\scratchpad\codex\art-a-20261117`.

스타일 참조/편집 대상: 작업 전 `StationPickup.png` **608×128**. 기존 맵 도트 스타일·팔레트·벨·카운터·선반·외곽선을 유지했다.

### StationPickup.png 프롬프트·후처리

```text
Use case: precise-object-edit. Edit ONLY the THREE SILVER TRAYS on the supplied 608x128 pixel cafe pickup counter sprite. Remove all three metal trays and their shadows and seamlessly restore natural empty honey oak countertop underneath. Preserve exact canvas aspect, the left call bell pixel for pixel, all existing counter geometry, outline, legs, lower shelf, warm wood palette, pixel art stepped edges, transparency, camera and everything else. No added objects, no text, no watermark, no hands. Empty counter top except original left bell. Keep original outer silhouette and alpha.
```

생성 원본: `C:\Users\k9425\.codex\generated_images\01a1e957-1ee3-7cc2-80d0-185178bf2a84\exec-c31405ed-d9a4-43da-9662-50a788c2e93a.png`

- 내장 이미지 생성기로 트레이를 없앤 시안을 생성해 빈 상판의 외관을 확인했다. 생성본은 벨·다리 형태까지 미세하게 바꾸므로 납품본에는 원본 PNG를 기반으로 Pillow의 **국소 복원**을 적용했다.
- 복원 영역은 원본 왼쪽 위 기준 `(116,15)-(245,53)`, `(273,15)-(402,53)`, `(430,15)-(564,53)` (오른쪽·아래 끝 제외). 세 은색 트레이와 그림자만 제거했다. y15~32는 투명, y33~52는 같은 원본의 깨끗한 상판 x94~110 표본을 가로 반복했다. 상판 테두리까지 이어지게 y33부터 복원했다.
- 위 세 사각형 **밖 RGBA는 원본과 정확히 같다**. 특히 왼쪽 벨 영역 x0~114는 바이트 비교했다. 새 그림자·물건·글자 없음. 기존 전체 캔버스608×128과 알파 외곽 형태를 유지했다(트레이 제거 부분 제외). 나머지 투명 픽셀 RGB도 원본 보존을 위해 정리하지 않았다.
- 최종 PNG 크기·RGBA·실제 투명도와 빈 상판을 직접 확인했다. 맵은 기존 Point(no filter), PPU128, Mip Maps 끔을 유지한다. `.meta`는 수정하지 않았다. Unity 재임포트 후 기존 벨/상판과 맵 클릭 외곽을 확인한다. 새 ADR 없음.

- 마무리 검사: `bash .github/scripts/check-repo.sh` 통과 (추적 파일 1993개). 이 검사는 추적 파일 기준이므로 신규 ReceiptConfirmButton.png의 Unity .meta 생성 확인을 대신하지 않는다. 이번 작업에서는 PNG와 위 Generation.md만 수정했으며 코드·.meta·씬·프리팹·.asset은 수정하지 않았다.

## 2026-11-19 시간대별 창문 3종·Global Light 색 제안

Generated with OpenAI built-in `image_gen.imagegen` (시간대별 색감 시안 편집), PowerShell / .NET System.Drawing (원본 픽셀 마스크 기반 색 치환·실제 스프라이트 조명 합성·검증). Style reference / edit target: `Assets/_Project/Art/Sprites/Cafe/WindowHall.png` (256×160), `docs/ART_STYLE.md`의 카페 맵 스타일.

Prompt set (세 생성 호출에 공통으로 사용):

```text
Production Unity sprites for a cozy Korean pixel art cafe game. Crisp stepped pixel outlines; warm walnut, honey gold and cream palette; transparent backgrounds; fully visible edges with padding. Use case: lighting-weather. Edit target is supplied WindowHall.png, a 256x160 window sprite. Preserve EXACT window frame, central vertical mullion, transparency, all tree silhouettes and every leaf silhouette position, composition and clouds positions. Change ONLY sky colors, cloud light and tree colors. No text, objects or changed outlines. Keep original clean stepped pixel shapes. Output one window only, same 8:5 aspect.
```

- `WindowHallMorning.png`: `Bright crisp clear morning: vivid clean light cyan blue sky, brilliant white clouds, sunlight bright yellow-green tree highlights, cool green tree shadows.`
- `WindowHallNoon.png`: `Calm noon: nearly identical to original pale desaturated blue sky, soft white clouds, muted sage trees. Preserve original palette very closely.`
- `WindowHallSunset.png`: `Sunset: sky from soft violet at top through dusty pink to orange gold at horizon, original cloud shapes warm pale gold with golden edges, original tree silhouettes dark warm olive in backlight. Do not add sun or change tree silhouettes.`

### 생성 시안과 최종 규격 처리

- 생성 시안은 창틀·나무의 미세한 변형이 있어 색감 참고로만 사용했다. 특히 아침 생성 시안의 잘못된 투명 영역은 최종본에 사용하지 않았다. 생성본을 축소해 납품하지 않고, 원본의 하늘·나무·구름 픽셀만 원래 좌표에서 색 치환했다. 생성 원본 폴더: `C:\Users\k9425\.codex\generated_images\01a1ef2e-24f1-7ea1-bba1-03526bdf8a61` (아침 `exec-238749b9-a635-4578-a9bb-91518f62fb76.png`, 낮 `exec-1c3d637e-3987-44d4-8387-98d190499edd.png`, 노을 `exec-6ffc7bb7-a95d-4582-9f39-2e5a9bde0918.png`).
- 최종 PNG는 모두 **256×160 RGBA**다. 리샘플링·이동·크롭 없이 원본 알파 전체와 보호 영역 8,940픽셀의 RGBA를 유지했다. 같은 원본 마스크(하늘 21,250 / 나무 10,421 / 구름 349픽셀)에만 색을 적용하므로 창틀·나무 윤곽과 위치가 교차 페이드 중에도 고정된다. 픽셀 수 합계 40,960이다.
- 마스크는 왼쪽 위 기준 x10~245, y10~149 안쪽에서 x125~130 중앙 창틀을 제외하고 원본 색으로 구분했다. 하늘은 `B-R >= 12, B >= G-1`, 나무는 `G-R >= 9, G-B >= 10, R < 205`, 구름은 RGB 최솟값 > 205이며 그 외는 전부 보호했다. 각 조건은 위에서부터 순서대로 적용했다.
- 아침: 하늘 기준 `#6CCAEC`, 흰 구름 `#FDFEF7`, 나무 명암 기준 `#568B4B`~`#9ABC5E`. 원본 색의 미세 명암도 반영했다.
- 낮: 원본 RGBA를 그대로 복사했다. PNG 압축 데이터는 달라도 디코딩한 모든 픽셀이 같다.
- 노을: 원본 하늘 영역에 약 10px 단위의 단계식 보라 `#9887BB`→분홍 `#E59B9D`→주황 `#FFC27E` 그라데이션을 적용했다. 원본 나무 명암은 따뜻한 올리브 `#4F4F39`~`#756F45`로 바꾸고, 기존 구름 아래쪽에 `#FFD58C` 금빛 가장자리를 넣었다. 해·새 구름·새 실루엣은 추가하지 않았다.
- 원본 `WindowHall.png` SHA-256: `B0E13C78EFF23848D993A9900FDBB7E4D6A7A12C6F1ACFC8B507C65AB1021D97`. 원본은 수정하지 않았다. 새 `.meta`는 생성하지 않았다.

### Global Light 2D 제안

| 시간대 | 색 (sRGB hex) | 강도 | 의도 |
|---|---|---|---|
| 아침 09:00~12:00 | `#FFF5DF` | 1.08 | 밝고 따뜻한 햇빛 |
| 낮 12:00~15:00 | `#FFFBF3` | 1.00 | 거의 중성인 크림빛 |
| 노을 시작 15시 직후 | `#FFE7D2` | 0.98 | 약한 살구빛 |
| 노을 끝 18:00 | `#FFD0B8` | 0.86 | 가장 짙은 따뜻한 노을 |

검수에는 실제 맵의 `Floor.png`, `WallPlain.png`, `Table.png`, `ChairLeft.png`, `StationEspresso.png`, `Booth.png`와 `../Player/PlayerDown0.png`를 사용했다. 모든 시간대에 같은 배치·동일 스프라이트를 사용하고 창문·조명만 바꿨다. sRGB를 선형 RGB로 디코딩해 `spriteLinear × lightLinear × intensity`를 곱하고 sRGB로 재인코딩·클램프했다. 알파는 유지했다. 창문에도 같은 조명을 적용했다. 노을 시작 창문은 낮 85% + 노을 15%, 끝은 노을 100%인 검수용 예시다. 이 비율이나 전환 시각을 코드에 구현하지 않았다.

미리보기·재현 스크립트·검증 결과 저장 위치:

`C:\Users\k9425\AppData\Local\Temp\claude\bd37fc10698b196c\3c877158-9d17-4156-bff5-e3db1a17f799\scratchpad\daylight\`

- `WindowVariants.png`: 아침·낮·노을 창문 비교.
- `LightingComparison.png`: 네 시간대 조명 비교, 색·강도 표기.
- `PreviewMorning.png`, `PreviewNoon.png`, `PreviewSunsetStart.png`, `PreviewSunsetEnd.png`: 시간대별 768×576 PNG.
- `PreviewNeutral.png`: 창문 합성 전 흰색·강도 1 기준 스프라이트 배치.
- `BuildDaylight.ps1`, `Validation.txt`: 후처리·미리보기 재현과 불변 조건 검사.

육안 점검에서 가장 짙은 노을에도 캐릭터 얼굴·가구 외곽·검은 기기의 구분이 유지됐다. 미리보기는 정적 곱셈 근사이며 실제 Unity 렌더링 결과는 아니다. 새 ADR·기존 ADR 변경 없음. 기존 코드·씬·프리팹·`.asset`·`.meta`는 수정하지 않았다.

Unity 확인: Unity **6000.6.4f1**로 돌아가 세 PNG를 임포트하고 Unity가 `.meta`를 생성하도록 한다. Sprite (2D and UI), Single, PPU 128, Point (no filter), Mip Maps 끔, Alpha Is Transparency 켬을 원본과 맞추고 Pivot도 원본과 동일하게 설정한다. 이후 기존 시간대 전환 코드에 연결한 상태에서 창문 6개의 교차 페이드와 노을 끝 캐릭터 가독성을 Play로 확인한다.

마무리 검증: 저장된 PNG를 다시 읽어 모두 256×160 / Format32bppArgb, 알파 차이 0픽셀, 보호 영역 차이 0픽셀을 확인했다. 낮은 전체 차이 0픽셀이며 아침·노을은 각각 마스크 내부 32,020픽셀만 바뀌었다. 원본 SHA-256 동일. `git diff --check` 통과. `bash .github/scripts/check-repo.sh` 통과 (추적 파일 2,281개). 저장소 검사는 추적 파일 기준이므로 새 PNG 세 장의 `.meta` 생성 확인을 대신하지 않는다.


## 2026-12-07 빈티지 레트로 리디자인 (타일·가구·창문)

- 도구: OpenAI 내장 `image_gen.imagegen` (파일별 개별 생성·시간대 색감 시안), PowerShell / .NET System.Drawing (최근접 규격 조정, 제한 팔레트 양자화, 연결 경계·정확한 띠 높이 정리, 반전·동일본 복사, 창문 마스크 색 치환), Python / Pillow (저장 PNG 읽기·픽셀 검증 및 메모리상의 반복 배치 검수). 생성 CLI/API는 사용하지 않았다.
- 스타일 참조: `Assets/_Project/Art/Title/CafeInterior.png`는 색·분위기만, 기존 `StationEspresso.png`는 외곽선·3/4 시점만 참고했다. 가구는 작업 전 같은 이름의 Table, ChairLeft, Booth, BarSegment, PlanterSegment, StationPickup을 구도 참조로 읽었다. 제작 중 완성한 Table·ChairLeft·Counter는 같은 묶음의 재질 참조로 사용했다.
- 이번 사용자의 명시 요청에 따라 기존 모던 맵의 색 대신 아래 빈티지 팔레트를 적용했다. 본 작업에서는 지정 PNG 21개와 이 기록만 썼으며 코드·씬·프리팹·.asset·.meta·docs/는 쓰지 않았다. ADR은 추가·수정하지 않았다. 작업 중 별도로 생긴 코드·docs/ 등의 변경은 건드리지 않았다.
- 생성 원본은 `C:\Users\k9425\.codex\generated_images\01a24f2b-a6d1-7530-8be7-a09e35bbb370\`에 있다. 보고서·검수 스크립트·미리보기 파일을 저장소에 추가하지 않았다.
- 각 파일을 생성 → 규격 조정 → 저장 → 재열기·육안 및 픽셀 검수 순서로 처리했다. 정확한 띠·경계 조건은 같은 파일을 저장한 단계에서 추가 보정했다.

### 공통 프롬프트

```text
Production Unity sprites for a cozy Korean pixel art cafe game.
Use case: style-transfer / stylized-concept. ONE vintage retro cafe asset.
Crisp stepped pixel outlines, dark coffee #380F00 about 3–4px at final scale.
Walnut #5D2608 #90471B #B5652B; cream #FAEAC2 #FCF0CA #F7DCA5;
deep green #2F5D46 #3E7A5A #5E9B78; burgundy #6E1E24 #8E2E33 #B04A4A;
brass #B8892E #E3B65A. Two or three flat shade blocks per material.
No blur, smooth gradients, dithering, text, logos, ground shadows or extra props.
Orthographic front-facing 3/4 top-down RPG camera, top-left light,
horizontal front edges horizontal, not isometric diamond.
One tile = 128px. Objects bottom-centered, four final pixels of safe padding.
Repeat-connection edges override padding. Tiles opaque and full bleed.
Preserve existing canvas, object direction, tabletop height and arrangement.
```

### 파일별 프롬프트·최종 규격

아래 개별 지시를 공통 프롬프트에 더했다. 모든 PNG는 RGBA이다. 좌표는 왼쪽 위 원점이며 범위 끝을 포함한다.

| 파일 | 크기 | 개별 프롬프트·후처리 | 알파·검수 결과 |
|---|---|---|---|
| Floor.png | 128×128 | Dark walnut/cherry herringbone parquet, diagonal interlocking V planks; sparse stepped grain, seamless both axes, no outside outline. 최근접 축소 후 목재 4색으로 정리, 양 방향 끝 경계 정렬. | 완전 불투명. 좌우/상하 차이 0/0픽셀. |
| FloorKitchen.png | 128×128 | Exactly 2×2 checkerboard, 64px squares, cream #F3E3BE and dark brown #4A2A18, a few worn flecks. 3색으로 정리해 생성본의 부드러운 명암 제거. | 완전 불투명. 좌우/상하 차이 128/128픽셀은 정상적인 교대 색. 64px 칸 중심 크림/갈색/갈색/크림 검사 통과. |
| Wall.png | 128×128 | Lower hall wall front elevation: small vertical deep-green glazed tiles with cream grout; bottom exactly22px walnut baseboard plus thin brass line; no top trim. y106~127 걸레받이, y106~107 황동. | 완전 불투명. 좌우 차이 0픽셀. 위쪽은 WallPlain 아래 경계와 동일. |
| WallPlain.png | 128×128 | Upper hall wall: same vertical green tiles; top exactly26px walnut crown moulding; no bottom trim; horizontal seamless. 하단 타일의 16px 폭·32px 높이 패턴을 맞추고 y0~25 몰딩 정리. | 완전 불투명. 좌우 차이 0픽셀. Wall과 수직 접합 차이 0픽셀. |
| WallKitchen.png | 128×128 | Cream horizontal subway bricks64×32, pale beige grout, staggered bond; green14px band at y40, bottom18px walnut baseboard; no top trim. 띠 y40~53, 걸레받이 y110~127로 정리. | 완전 불투명. 좌우 차이 0픽셀. |
| WallKitchenUpper.png | 128×128 | Upper kitchen cream subway wall, top26px crown moulding exactly matching WallPlain, no green band or bottom trim; lower edge continues lower kitchen wall. 최종 몰딩26개 행을 WallPlain에서 동일 복사. | 완전 불투명. 좌우 차이 0픽셀. WallKitchen과 수직 접합 차이 0픽셀. 새 파일이며 .meta는 만들지 않음. |
| WallTop.png | 128×128 | Top surface only of dark walnut beam, subtle sparse horizontal grain, no front face/bevel/border, seamless four edges. #5D2608 #663010 #48200C의 낮은 대비 3색. | 완전 불투명. 좌우/상하 차이 0/0픽셀. |
| Counter.png | 128×128 | Upper exactly30px light walnut top with front-edge highlight, dark walnut vertical grooved lower panels, thin brass bands below top and near bottom; horizontal repeat; no endcaps or props. 상판 y0~29로 구간 보정. | 완전 불투명. 좌우 차이 0픽셀. |
| Door.png | 128×128 | One single walnut entrance leaf, upper two-thirds gridded pale teal glass, one brass vertical handle on right, two identical leaves form entrance. 생성본 바깥 크림 여백을 잘라 문틀이 캔버스를 채우게 조정. | 완전 불투명. 좌우/상하 차이 36/2픽셀. 문은 별도 문짝·문틀 경계가 있는 타일이며 연속 표면처럼 양끝 색을 같게 처리하지 않음. |
| Table.png | 256×192 | Empty square four-person walnut tabletop, black iron legs with brass collars; broad trapezoid top like original, top inside first80px. 상판을 y4~79에 맞추고 다리 구간 조정. | 투명 배경, 알파 0/255. 내용 경계 (4,4,252,188), 사방4px. |
| ChairLeft.png | 96×128 | Right-facing bentwood cafe chair, curved loop walnut backrest on LEFT, burgundy leather seat projects RIGHT; no table or props. | 투명 배경, 알파 0/255. 내용 경계 (4,4,92,124), 사방4px. |
| ChairRight.png | 96×128 | Exact horizontal mirror of final ChairLeft; left-facing. 별도 생성 없이 System.Drawing RotateNoneFlipX. 조명 명암도 요청대로 함께 반전됨. | 투명 배경, 사방4px. ChairLeft 좌우 반전과 전체 RGBA 차이 0픽셀. |
| Booth.png | 336×256 | LEFT small round empty walnut table on brass pedestal; RIGHT burgundy leather booth sofa facing left, tall backrest along right edge with vertical channel tufting, walnut frame. | 투명 배경, 알파 0/255. 내용 경계 (4,4,332,252), 사방4px. |
| Stool.png | 96×128 | Round burgundy leather cushion, brass legs and circular footrest, no backrest, same chair family. | 투명 배경, 알파 0/255. 내용 경계 (4,4,92,124), 사방4px. |
| BarSegment.png | 128×160 | Continuous full-width walnut bar top plus thin brass band and closed vertically grooved lower apron, no legs/endcaps; original tabletop height. 상판 y4~59, 앞모서리 y60~67, 패널 y68~155. | 투명 배경, 알파 0/255. 내용 경계 (0,4,128,156). 좌우 여백0은 반복 연결, 위·아래4px. 좌우 차이 0픽셀. |
| PlanterSegment.png | 128×128 | Top-down square segment of vertical walnut planter, two side rails, no top/bottom endcaps; broad green leaves and a few small cream/dusty-pink flowers. 상하 끝 행 정렬, 상하 반사 패턴은 사용하지 않음. | 투명 배경, 알파 0/255. 내용 경계 (4,0,124,128). 좌우4px, 상하0은 반복 연결. 상하 차이 0픽셀. |
| StationPickup.png | 608×128 | Very wide low walnut open pickup shelf, three open bays, thin brass strip, one brass call bell on LEFT; same original composition, top empty except bell; no trays. | 투명 배경, 알파 0/255. 내용 경계 (4,4,604,124), 사방4px. |
| WindowHall.png | 256×160 | Full-bleed walnut rectangular frame, SIX panes = THREE columns × TWO rows, small center cream pot on sill; flat daytime blue sky, simple clouds, green trees below; no outside margin. 색·재질별 제한 팔레트 정리. | 전체 불투명. 기준 창틀·화분·외부 풍경 좌표 확정. |
| WindowHallMorning.png | 256×160 | Lighting-weather: change only sky/cloud/tree colors to vivid cyan morning #66CBE8 #A2E2EC, cream-white #FFFDF0 clouds, bright green #2E6447 #4C8E55 #80AF63 trees; all geometry fixed. 시안 색감 참고 후 기준본 마스크에서 치환. | 전체 불투명. 보호 영역 18,034픽셀 차이 0, 외부 풍경 22,926픽셀만 변경. |
| WindowHallNoon.png | 256×160 | Exactly identical to WindowHall daytime baseline. 기준 PNG를 그대로 복사, 별도 생성 없음. | 전체 불투명. 전체 40,960픽셀 RGBA·파일 바이트 동일. |
| WindowHallSunset.png | 256×160 | Lighting-weather: only sky/cloud/tree colors; stepped purple→mauve→pink→orange bands, cream clouds with golden lower rim, warm dark olive trees; no sun or new silhouettes. 시안 색감 참고 후 기준본 마스크에서 치환. | 전체 불투명. 보호 영역 18,034픽셀 차이 0, 외부 풍경 22,926픽셀만 변경. |

### 창문 좌표·교차 페이드 검사

- 창틀·창살은 3열×2행으로 네 장이 같다. 이미지 바깥 투명 여백이 없으며 네 장의 알파는 모두 255이다.
- 기준본의 하늘 #84BED0 / #AAD5DD, 나무 #2F5D46 / #3E7A5A / #5E9B78, y111 미만의 구름 #FFF9E4만 색 치환했다. 작은 실내 화분은 x106~151, y111~159 사각형을 보호해 나무색 치환에서 제외했다.
- 바뀔 수 있는 마스크는 22,926픽셀, 창틀·창살·화분 등을 포함하는 보호 영역은 18,034픽셀이다. 네 장에서 보호 영역의 모든 RGBA를 비교해 차이 0픽셀을 확인했다. 이동·리샘플링·새 실루엣 추가 없이 동일 좌표에서만 색을 바꿨다.
- 아침 하늘은 두 청록색, 구름은 #FFFDF0, 외부 나무는 밝은 초록 3색이다. 기준 낮의 반사·구름·나무 모양을 유지한다.
- 노을 하늘은 y36 미만 #8E79AA, y36~59 #B18AB5, y60~83 #D695AC, y84~107 #E8A19E, y108 이상 #F3B37F의 불연속 색 띠이다. 구름은 #F7DCA5이며 기존 구름의 아래쪽2px에만 #E3B65A 가장자리를 넣었다. 해·새 구름은 없다. 나무는 #363E35 / #4D5942 / #6B7450.
- 실내 창틀·화분에는 시간대 색을 굽지 않았다. Global Light 설정과 교차 페이드 코드는 이번 작업에서 수정하지 않았다.

### 검수 방법·한계

- 저장 PNG를 다시 열어 21개 모두 지정 크기·RGBA·알파 0/255를 검사했다. 불투명 타일9개와 창문4개는 전체 알파255, 일반 가구6개는 사방 정확히4px, 반복 가구2개는 연결면을 제외한 방향4px이다.
- 반복 대상의 끝 열·끝 행은 RGBA 튜플로 비교했다. Floor·WallTop 양 방향, Wall·WallPlain·WallKitchen·WallKitchenUpper·Counter·BarSegment 좌우, PlanterSegment 상하 차이0. 상·하 벽 접합 및 두 윗벽 몰딩26개 행도 차이0이다.
- FloorKitchen은 반대편 경계가 같은 색이어야 하는 패턴이 아니다. 같은 열/행의 맞은편 경계 차이128은 정확한 2×2 체커보드에 필요한 교대 관계이며, 모서리·64px 칸 중심·3×3 반복 배치를 함께 확인했다. 반대편 경계를 64px 위상 이동하여 비교하면 좌우/상하 차이가 모두 0픽셀이다. 한 타일에 두 칸씩 있으므로 다음 타일에서도 64px 간격 색 교대가 지속된다.
- 전체 파일은 최종 크기에서 육안으로 열어 구도·방향·여백·벨·빈 상판·단계식 노을을 확인했다. 바닥 반복 미리보기는 메모리에서만 만들었다. 헤링본·화분은 의도된 규칙 패턴이므로 넓은 영역에서 반복감은 남는다.
- ChairRight 정확한 좌우 반전, 기준/낮 창문 전체 동일, 아침/노을 보호 영역 동일 검사는 모두 통과했다.
- Unity에서 실제 배치·앉는 위치·광원·교차 페이드·출입문 두 장 조합은 실행하지 않았다. 이미지 색·경계 검사가 Unity의 최종 화면 검증을 대신하지 않는다.

Unity 확인 순서:

1. Unity **6000.6.4f1**로 돌아가 PNG 재임포트를 기다린다. 새 WallKitchenUpper.png의 .meta는 Unity가 생성하게 한다.
2. 새 윗벽은 Sprite (2D and UI), Single, PPU128, Point(no filter), Mip Maps 끔, 가운데 Pivot을 확인한다. 기존 PNG의 .meta는 그대로 보존했다.
3. 새 주방 윗벽의 타일 에셋 생성·씬 연결은 이 작업에 포함하지 않았다. 연결한 뒤 홀/주방 벽 두 줄의 접합, 가구 크기·착석, 바·화분 연결, 문 두 짝, 네 시간대 창틀 교차 페이드를 Play에서 확인한다.

마무리 검사: PNG 전용 검수 전체 통과, `git diff --check -- Assets/_Project/Art/Sprites/Cafe/Generation.md` 통과. `bash .github/scripts/check-repo.sh`는 약 10분 동안 완료 결과나 오류를 반환하지 않아 Ctrl+C로 종료했다(종료 코드 1은 중단 결과). 공통 저장소 검사는 통과로 기록하지 않으며 재실행이 필요하다. 새 WallKitchenUpper.png의 .meta 생성과 실제 Unity 배치는 별도 에디터 확인 항목이다.

## 2026-12-07 빈티지 레트로 2차 (바닥 밝기·기기·진열대·퇴식구)

- 도구: OpenAI 내장 `image_gen.imagegen` (파일별 편집), PowerShell/.NET System.Drawing (원본 좌표·알파 보존, 최근접 크기 조정, 제한 팔레트 정리), Python/Pillow (읽기 전용 픽셀 검수).
- 스타일 참조: 1차 `Table.png`, `Counter.png`, `Booth.png`, `StationPickup.png`, `BarSegment.png`의 재질·외곽선·명암. 기기별 원본은 물건·소품·구도·실루엣 참조다. 생성 호출에는 해당 원본과 Table·Counter를 직접 전달했다.
- 공통 프롬프트: Production Unity sprite for cozy Korean pixel art cafe. Style-transfer; preserve target silhouette, component layout, bottom-center anchor and original canvas. Orthographic 3/4 top-down RPG, top-left light. Dark coffee #380F00 stepped 3–4px outlines; 2–3 flat shade blocks; walnut #5D2608 #90471B #B5652B, cream #FAEAC2 #FCF0CA #F7DCA5, green #2F5D46 #3E7A5A #5E9B78, brass #B8892E #E3B65A, burgundy #6E1E24 #8E2E33 #B04A4A. No blur, gradients, dithering, text, numerals, logos, scenery or extra props. Transparent background except floor.
- 파일별 생성 후 규격 정리·저장·재열기 검수를 마친 뒤 다음 파일을 작업한다. 코드·씬·프리팹·.asset·.meta·docs/·Outlines/는 수정하지 않는다. 기존 동시 작업 변경도 보존한다.

| 파일 | 크기 | 개별 프롬프트·처리 | 저장본 검수 |
|---|---|---|---|
| Floor.png | 128×128 | Change ONLY colors one tone lighter, bright honey caramel walnut #B5652B #C77B3C #D9965A, grain #9A5422; preserve every original herringbone/joint/grain coordinate, reduce contrast. 생성 시안의 색감만 참고해 원본 4색을 #380F00→#9A5422, #5D2608→#B5652B, #90471B→#C77B3C, #B5652B→#D9965A로 일대일 치환했다. | RGBA, 전체 알파255, 여백0. 원본 무늬의 4개 색 영역 좌표 보존. 좌우·상하 경계 RGBA 차이 각각0픽셀. 밝은 바닥과 진한 가구 구분 육안 확인. |
| StationEspresso.png | 256×192 | LEFT grinder with bean hopper; RIGHT cream/brass two-group espresso machine, steam wands, blank pressure gauge, two cups; deep green recess; same walnut two-door base. | RGBA, 알파0/255, 여백 좌/상/우/하 4/2/4/2px. 원본 알파≥128 실루엣 차이0픽셀. 그라인더·그룹헤드2·스팀봉·압력계·컵 육안 확인. |
| StationDrinkBar.png | 160×192 | Preserve three syrup pump bottles upper left, one blank milk carton upper right, low scale lower left, two short jars lower right; walnut cabinet, brass handle, cream/green enamel. | RGBA, 알파0/255, 여백12/4/12/4px. 원본 알파≥128 실루엣 차이0. 소품 개수·배치와 글자 없음 육안 확인. |
| StationShakeBar.png | 160×192 | Preserve left blender and three fruit bottles on right, low two-door cabinet; green motor/handles, cream glass highlights, walnut doors, brass details. | RGBA, 알파0/255, 여백3/40/3/1px. 원본 알파≥128 실루엣 차이0. 낮은 본체·소품 위치 유지 육안 확인. 원본 크기 유지 요청에 따라 아래 여백1px 보존. |
| StationIceMaker.png | 128×192 | Same tall ice maker: cream beveled top, green control band and lower vents, brass window frame/feet, upper glass bin with pale blue ice cubes. 얼음 식별용 #EFF8FA/#D9EEF7/#9BC9E0만 보조색으로 허용. 생성본의 반투명 갈색 후광은 제거했다. | RGBA, 알파0/255, 여백10/4/10/3px. 원본 알파≥128 실루엣 차이0. 얼음창·하단 환기구6개·크림 법랑 육안 확인. |
| StationWater.png | 128×192 | Same two-tap dispenser; cream upper body, three indicator dots, green recessed bay/pedestal, brass twin taps, cream/brass drip tray. | RGBA, 알파0/255, 여백6/4/6/4px. 원본 알파≥128 실루엣 차이0. 수도꼭지 2개·물받이 위치 유지, 글자 없음 육안 확인. |
| StationCupShelf.png | 128×192 | Tall narrow three-level walnut cup shelf, brass lips; top two stacks of small cream mugs, middle two stacks of larger mugs, bottom two stacks of pale teal plastic cups; preserve elevations. | RGBA, 알파0/255, 여백22/5/22/5px. 원본 알파≥128 실루엣 차이0. 선반3단·각 단 좌우 컵 묶음 유지 육안 확인. |
| StationDessertCase.png | 128×128 | Same two-level glass case, one cream cake slice with orange garnish above and three golden cookies below; walnut frame/base, thin brass trim, pale teal glass and hard cream reflections. | RGBA, 알파0/255, 여백13/11/13/8px. 원본 알파≥128 실루엣 차이0. 케이크·쿠키3개·유리2단 유지 육안 확인. |
| StationDishwash.png | 192×192 | Preserve left basin/gooseneck faucet/lever, right rack with three inverted cream cups, low wide two-door cabinet; cream enamel sink, brass taps/rack/handles, walnut doors. | RGBA, 알파0/255, 여백4/35/4/3px. 원본 알파≥128 실루엣 차이0. 싱크·수도꼭지·컵3개·받침장 구성 육안 확인. |
| StationPos.png | 160×128 | Same left blank monitor on short pedestal, separate narrow right payment terminal; cream enamel casing, brass inner bezel and blank keys, dark green screens/terminal. No cash drawer, text, numerals or logos. 생성본 화면 중심의 투명 부분은 불투명 짙은 초록으로 채웠다. | RGBA, 알파0/255, 여백5/25/5/6px. 원본 알파≥128 실루엣 차이0. 모니터·별도 단말기·무인쇄 키 육안 확인. |
| StationTowel.png | 128×128 | Same left rail with two posts/feet and folded cream towel, separate green spray bottle on right with cream trigger; brass fittings and walnut feet. | RGBA, 알파0/255, 여백3/46/5/4px. 원본 알파≥128 실루엣 차이0. 행주·거치대·분무기 구성 육안 확인. |
| StationTrayReturn.png | 128×448 | Long narrow dark walnut tray-return counter with brass rim/apron band, four empty shallow inset positions at y84/164/244/324, same lower apron/two feet. 생성본 첫 칸을 기준으로 86×64px 블록(x22,y52)을 y52/132/212/292로 정렬했다. | RGBA, 알파0/255, 여백9/9/9/5px. 원본 알파≥128 실루엣 차이0. 빈 칸4개·세로 상판·황동 띠·아래 받침 육안 확인. |
| StationTrayReturn1.png | 128×448 | Same new counter, only front slot y324 filled: coffee-stained handled mug left, pale plastic drink cup right, diagonal burgundy straw, crumpled cream napkin. 생성 시안은 재질·색 참고로 사용하고, 원본 빈 카운터와 상태1의 차분 마스크를 같은 좌표에서 제한 팔레트로 치환해 완성 카운터에 합성했다. | RGBA, 알파0/255, 여백9/9/9/5px. 빈 상태와 전체 알파 차이0픽셀. 앞쪽1칸 내용·배치 유지 육안 확인. |
| StationTrayReturn2.png | 128×448 | State1 plus next slot y244: cream plate/crumbs/fork left, coffee-stained mug right, crumpled napkin upper-left. Same new counter and original coordinates; 생성 시안의 재질을 참고해 원본 상태2 차분 마스크를 제한 팔레트로 합성. | RGBA, 알파0/255, 여백9/9/9/5px. 빈 상태와 전체 알파 차이0픽셀. 앞쪽2칸·내용 순서 유지 육안 확인. |
| StationTrayReturn3.png | 128×448 | State2 plus slot y164: two pale plastic cups, diagonal burgundy straw behind left cup, brown tea bag and cream hanging tag at right; top y84 empty. 생성 시안은 색·재질 참고, 원본 상태3 차분 마스크를 같은 좌표에 제한 팔레트로 합성. | RGBA, 알파0/255, 여백9/9/9/5px. 빈 상태와 전체 알파 차이0픽셀. 앞쪽3칸·컵2개·빨대·티백 유지 육안 확인. |
| StationTrayReturn4.png | 128×448 | State3 plus top slot y84: coffee-stained cream mug left, crumb plate/fork right, diagonal burgundy straw upper-right. All four slots full, original sequence preserved. 생성 시안은 재질 참고, 원본 상태4 차분 마스크를 같은 좌표에 제한 팔레트로 합성. | RGBA, 알파0/255, 여백9/9/9/5px. 빈 상태 대비 1~4의 전체 알파 차이 각각0/0/0/0픽셀. 4칸 내용 순서 육안 확인. |
| BreadShelf.png | 336×640 | Preserve two columns/four empty shallow compartments, dark walnut frame/center post and brass trim, cream backs and light walnut floor. Eight placement rectangles x30/178, top-left y88/230/372/514, each128×64, must be flat opaque #C77B3C. 생성본 첫 칸140×142(x24,y36)을 원본 간격 x24/172,y36/178/320/462로 정렬하고, 구조 프레임을 진한 호두나무로 정리했다. | RGBA, 알파0/255, 사방 정확히4px, 하단 중앙. 왼쪽 아래 기준 x30/178,y488/346/204/62의 8영역 모두 알파255·단색 #C77B3C·픽셀 내용 완전 일치. 빈 칸8개·크림 뒤판·음식/글자 없음 육안 확인. |

### 2차 최종 검수

- 지정 PNG 19장을 저장본에서 다시 열어 크기·RGBA·알파를 검사했다. Floor는 전체 알파255이며 나머지18장은 알파0/255만 사용한다. 투명 픽셀 RGB는0이다.
- 기기10종은 생성본을 원본의 알파≥128 경계에 최근접 정렬하고 그 마스크로 저장했다. 각 파일에서 이 마스크와 최종 알파의 차이는0픽셀이다. 원본의 흐린 가장자리만 이진화했으며 원본 전체 크기·하단 기준·소품 구성을 유지했다. 여백 수치는 표의 좌/상/우/하 순서다.
- Floor의 좌우128픽셀·상하128픽셀 RGBA 비교는 각각 차이0. 원본4색의 영역을 일대일 치환했으므로 무늬·결·이음매 좌표는 변하지 않았다. 가장 어두운 결도 #9A5422로 밝게 조정했다.
- 퇴식구는 다섯 장 모두128×448, 동일한 여백9/9/9/5px. 빈 상태의 알파와 상태1~4의 차이가 각각0픽셀이다. 차분 검사에서 채워진 칸 중심은 상태0 [], 상태1 [324], 상태2 [244,324], 상태3 [164,244,324], 상태4 [84,164,244,324]로 일치한다. 원본 차분 마스크를 이동 없이 합성해 쟁반·잔·접시·컵·냅킨·티백의 순서를 유지했다.
- BreadShelf의 왼쪽 아래 기준 x30/178,y488/346/204/62, 각128×64의 여덟 영역을 직접 잘라 비교했다. 모두 알파255, 단색 RGBA(199,123,60,255), 영역 간 모든 픽셀 내용 일치. 사방4px·하단 중앙 배치도 통과했다.
- 펜던트 두 장96×224, 갓·소켓·전구66×68, 여백15/0/15/10px. 전체 알파 차이0, RGB 변경은 갓 안쪽·전구의 [24,73)×[196,212)로 한정된다. 전구 중심은 캔버스 바닥에서19px. 상세 프롬프트·검수는 `Decor/Generation.md`의 같은 날짜 절에 있다.
- 19장 모두 최종 크기에서 직접 열어 재질·물건 식별·빈 칸·소품 순서·점등을 육안 확인했다. 별도 보고서·검수 스크립트·미리보기를 저장소에 만들지 않았다. 생성 원본은 `C:\Users\k9425\.codex\generated_images\01a24f6e-fcd3-7a21-9a18-03c7a55a17ca\`에 남겨 두었다.
- `bash .github/scripts/check-repo.sh`: 통과(파일3161개), 종료 코드0. Generation.md의 `git diff --check`도 통과했다. 코드·씬·프리팹·.asset·.meta·docs/·Outlines/는 이 작업에서 수정하지 않았고, 기존 동시 작업 변경은 보존했다. ADR 추가·변경 없음. 커밋·push 없음.

Unity 확인 순서:

1. Unity6000.6.4f1로 돌아가 변경 PNG의 재임포트를 기다린다. 파일 이름과 기존 .meta를 유지했으므로 GUID도 유지된다.
2. Cafe 씬에서 바닥과 가구의 밝기 구분, 기기 실루엣·소품, 퇴식구5상태의 공용 강조선, 빵8칸 배치를 확인한다. Outlines는 기존 빌더가 다시 만들게 한다.
3. 펜던트의 확대 크기·상단 줄·하단 위치와 Off/On 전환 시 움직임 없음·실제 광원과의 정렬을 확인한다. Unity Play·실제 조명 검증은 실행하지 않았다.


## 2026-12-07 제빙기 맵 그림 교체

- 도구: OpenAI 내장 `image_gen`, Python 3 / Pillow / NumPy(최근접 규격 정렬, 고정 팔레트·알파 정리, 외곽선 보강, 확대 검수).
- 스타일 참조: 맵1차 레트로 `StationWater.png`, `StationEspresso.png`(직접 열어 계단 외곽선·명암·시점 확인), `../../UI/IceMaker/IceBin.png`(제빙기 형태·재질만 참조), `docs/ART_STYLE.md` 5장·12장.
- 생성 원본: `C:/Users/k9425/.codex/generated_images/01a24fd5-0cc6-7c20-ae51-1b0667d5bfc5/exec-cd1f4c1b-68d5-4360-b9f0-db71d328a975.png`.

| 파일 | 최종 크기 | 파일별 프롬프트·후처리·검수 |
|---|---|---|
| StationIceMaker.png | 128×192 | Production Unity sprites for a cozy Korean pixel art cafe game. Crisp stepped #380F00 outlines3~4px, 2~3 flat shade blocks, top-left light, front-facing orthographic3/4 top-down RPG view. 왼쪽에 폭약100px 스테인리스 업소용 제빙기, #C9CDD1/#A3A9AF/#7C838A 은색 몸체와 #24262A 검정 상판·창틀. 파란 LED #5FA8FF/#9FD2FF와 흰 얼음이 든 큰 유리창, 아래 작은 파란 눈꽃 표시등 하나, 하단 가로 그릴과 짧은 검정 다리. 오른쪽 옆면 위에 폭약20px 넓은 립의 원통 컵이 납작한 고리로 걸리고, 그 안에 세운 스쿱 손잡이가 오른쪽 위로 기울어 나옴. No text, logo, buttons, display, background, ground shadow, blur, gradients, dither or noise. 생성 알파>128 실루엣을118×182 최근접 정렬해(5,5)에 배치하고 바깥쪽1px 다크커피 외곽선 보강. 11색 고정 팔레트·디더링 없음. 최종 RGBA·알파0/255·투명 RGB0, 바운딩 박스[4,124)×[4,188), 사방4px 여백·아래 가운데 기준. 저장본과4배 확대본에서 창·얼음·눈꽃1개·그릴·다리·걸이 컵·기울어진 스쿱을 육안 확인. |

- **맵 창 가운데: 캔버스 왼쪽 아래 기준(x52.5,y124)px.** 파란 창·얼음 영역의 왼쪽 위 기준 경계[16,89)×[41,95), 중심(52.5,68)이다. 창 아래 눈꽃 표시등은 제외했다.
- 관련 팝업 크기: Panel2200×1400, IceBin820×1128, ScoopSpot·ScoopSpotFront 각460×600, ScoopEmpty·ScoopIce 각320×520. 모두 RGBA, 패널은 원본 프레임·알파 유지(차이0), 나머지는 투명 배경·부분 알파 가장자리. 완전 투명 RGB0.
- 팝업은1100×700 창의 왼쪽 위 기준 Panel→IceBin(280,40,410,564)→ScoopSpot(680,230,230,300)→Scoop(720,210,160,260)→ScoopSpotFront(680,230,230,300) 순서로 합성했다. 고리가 본체 오른쪽 가장자리에 걸리고 손잡이·얼음이 컵 위로 보이며 그릇 하단이 전면에 가려지는 것을 두 상태에서 직접 확인했다. 전면은 같은 컵 픽셀에서 분리했고 스쿱 두 장은 얼음 합성 영역 밖 픽셀 차이0·위치 이동0이다. 상세 파일별 프롬프트는 `../../UI/IceMaker/Generation.md` 같은 날짜 절에 있다.
- 저장소 밖 scratchpad: `C:/Users/k9425/AppData/Local/Temp/cafe-ice-20261207/PreviewEmpty.png`, `PreviewIce.png`, `DetailIce.png`, `Map4x.png`(모두 같은 폴더).
- 코드·씬·프리팹·.asset·.meta·docs/·Outlines/는 직접 수정하지 않았다. 기존 동시 작업 변경 보존, 새 ADR 없음, 커밋·push 없음. Unity6000.6.4f1에서 새 ScoopSpotFront.png 임포트와 팝업Bilinear·맵Point/PPU128/Bottom Center를 확인한다. 실제 씬 연결·Play 검증은 실행하지 않았다.

- 최종 검사: `bash .github/scripts/check-repo.sh` 통과(파일3193개, 종료 코드0). `git diff --check` 통과. 파일별 크기·RGBA·투명 RGB0, 프레임·알파 보존, 스쿱 두 상태 위치, 컵 전면 원본 픽셀 일치, 맵 여백 검사를 통과했다.
- 작업 중 `UI/IceMaker/ScoopSpotFront.png.meta`가 외부에서 생성되어 나타났다. 직접 생성·수정·삭제하지 않고 보존했다. 기존 다른 변경도 보존했다.

## 2026-12-09 작업별 완료 말풍선

- 도구: OpenAI 내장 ImageGen(오브젝트별 1회 생성), Python / Pillow / NumPy(원본 말풍선 내부 복원·오브젝트 합성·규격 검증).
- 스타일 참조: `WorkDone.png`의 말풍선 원본과 계단식 도트·다크 커피 외곽선·허니 크림 베벨, 같은 계열의 `WorkBubble.png`, `CleanRequest.png`. 오브젝트 색·명암은 `Assets/_Project/Art/Icons/Items/ShotGlassFull.png`, `WaterCold.png`, `Smoothie.png`, `Plate.png`를 참조했다. ImageGen에는 각 파일의 오브젝트 참조와 `WorkDone.png`를 직접 제공했다(분쇄는 `WorkDone.png`만 제공).
- 용도: 맵에서 공용 `WorkDone.png`를 작업 종류별로 대체하는 완료 표시 에셋이다. 이번 작업은 PNG와 생성 기록만 추가하며 실제 맵 연결은 포함하지 않는다.
- 공통 프롬프트: 아늑한 한국풍 도트 카페 게임용 Unity 스프라이트. 계단식 픽셀 외곽선, 따뜻한 호두나무·허니 골드·크림 팔레트, 투명 배경, 잘리지 않는 온전한 오브젝트. `WorkDone.png`와 같은 굵은 다크 커피 외곽선과 2~3단계 명암 블록, 왼쪽 위 조명. 작은 맵 표시에서도 읽히는 단순한 실루엣. 말풍선은 그리지 않고 내부에 합성할 오브젝트만 중앙에 크게 생성한다. 체크·글자·숫자·외부 그림자·불필요한 장식은 넣지 않는다.

| 파일 | 파일별 프롬프트 | 최종 크기 |
|---|---|---|
| WorkDoneGrind.png | 약간 위에서 본 에스프레소 포터필터 하나. 둥근 은색 금속 바스켓에 갈색 분쇄 커피가 수북하게 쌓이고, 짧고 진한 커피색 손잡이가 왼쪽 아래로 뻗는다. 작은 크기에서 명확하게 보이도록 단순한 형태와 명암을 쓴다. | 96×96 RGBA |
| WorkDoneShot.png | 진한 에스프레소와 황금색 크레마가 담긴 작은 투명 유리 샷잔 하나. `ShotGlassFull.png`는 커피·크레마 색만 참조하고 금속 피처 대신 손잡이·주둥이 없는 유리잔으로 만든다. 약간 위에서 본 정면, 타원형 크레마, 크림색 반사광과 두꺼운 투명 바닥. 눈금·받침·김은 넣지 않는다. | 96×96 RGBA |
| WorkDoneWater.png | 옅은 파란 물이 절반~3분의 2 차 있는 투명 물컵 하나와 오른쪽 위의 파란 물방울 하나. `WaterCold.png`의 물색과 유리 하이라이트를 참조한다. 약간 위에서 본 정면의 아담한 컵, 파란 수면과 밝은 반사광. 손잡이·주둥이·얼음·받침은 넣지 않는다. | 96×96 RGBA |
| WorkDoneBlend.png | 파스텔 분홍 스무디가 든 투명 믹서 용기, 크림·호두나무색 뚜껑, 오른쪽 손잡이, 작은 크림·호두나무색 받침이 있는 믹서기 하나. `Smoothie.png`의 분홍 팔레트를 참조한다. 약간 위에서 본 정면, 작은 크기에서 믹서기임을 알아볼 수 있는 단순한 실루엣. 빨대·브랜드·추가 물건은 넣지 않는다. | 96×96 RGBA |
| WorkDoneDish.png | 약간 위에서 본 깨끗한 크림색 타원 접시 하나와 오른쪽 위의 작은 크림 골드 네 갈래 반짝임 하나. `Plate.png`의 형태·크림색 안쪽 테두리·베이지색 명암을 참조한다. 접시 중앙은 깨끗하게 비우고 음식·부스러기·식기·추가 장식은 넣지 않는다. | 96×96 RGBA |

- 후처리: `WorkDone.png`의 RGBA를 복사한 뒤 체크와 그 가장자리만 마스킹하여 주변 원본 크림색을 경계로 조화 보간했다. 말풍선 실루엣·외곽선·베벨·꼬리·좌표는 원본 픽셀을 그대로 재사용했다. 생성 오브젝트는 알파 128 기준으로 외부 투명 영역을 정리하고 내용 경계를 잘라 종횡비 유지·최근접 보간으로 축소한 뒤, 공통 중심 (48,43)에 배치했다. 최종 알파는 원본 `WorkDone.png`에서 그대로 복사했다.
- 오브젝트 실제 경계 크기: 분쇄 52×49, 샷 45×52, 물 47×52(물방울 포함), 믹서 32×54, 접시 56×43(반짝임 포함). 형태별 종횡비를 유지하면서 약 50px 규모로 맞췄다.
- 검수: 5종 모두 96×96 RGBA, 원본 말풍선과 전체 알파 동일. 크림 내부 외의 말풍선 픽셀 차이 0, 오브젝트의 외곽선·베벨 침범 0을 확인했다. 실제 크기 및 최근접 확대 미리보기에서 분쇄 커피·크레마·파란 물과 물방울·믹서기·깨끗한 접시와 네 갈래 반짝임, 왼쪽 위 조명을 확인했다. 체크·글자·숫자는 없다.
- Unity 후속 확인: Unity 6000.6.4f1에서 새 PNG를 임포트하여 `.meta`를 자동 생성하고, 기존 `WorkDone.png`와 같은 Sprite / Point 설정 및 실제 맵 표시 가독성을 확인한다. `.meta`·코드·씬·프리팹·`.asset`은 직접 수정하지 않았다. ADR 변경 없음.

## 2026-12-09 작업별 완료 말풍선

맵 기기 위 완료 표시를 작업마다 다른 그림으로 바꿨다. 아래 5장이 `WorkDone.png`(초록 체크)를 대체한다 (`CafeSceneBuilder.AddWorkStatus`, docs/ART_STYLE.md 12장).

- 도구: Codex 내장 `image_gen`(말풍선 안 오브젝트 생성) + Python Pillow / NumPy(원본 말풍선 내부 복원·오브젝트 합성·규격 검증).
- 스타일 참조: `WorkDone.png`(말풍선), `Art/Icons/Items/ShotGlassFull.png`, `WaterCold.png`, `Smoothie.png`, `Plate.png`(오브젝트 색·명암).
- 공통 프롬프트: ONE round cream speech bubble, short bottom-center tail, dark coffee outline, subtle honey-cream bevel, exact same bubble silhouette as WorkDone.png; NO check mark, NO letters; one clear object centered inside, large and readable at 96x96; top-left light; all five one set.
- 생성 원본: `C:\Users\k9425\.codex\generated_images\01a25952-4526-7dd3-9e82-4f1a9d9db11b\` (5장)
- 후처리: `WorkDone.png` 의 말풍선 픽셀·알파를 그대로 쓰고 크림 내부의 체크만 지운 뒤 오브젝트를 합성했다. 5장 모두 알파가 `WorkDone.png` 와 픽셀 단위로 같고, 오브젝트가 테두리·베벨을 넘지 않는 것을 확인했다. 글자 없음.
- `WorkDoneGrind.png`: 원두 분쇄 완료. 갈색 원두 가루가 소복이 담긴 포터필터(진한 손잡이, 금속 바스켓). 96×96 RGBA.
- `WorkDoneShot.png`: 샷 추출 완료. 진한 에스프레소 + 황금색 크레마가 담긴 투명 샷잔. 96×96 RGBA.
- `WorkDoneWater.png`: 정수기 물 받기 완료. 파란 물이 담긴 투명 컵 + 오른쪽 위 물방울. 96×96 RGBA.
- `WorkDoneBlend.png`: 믹서기 완료. 뚜껑 덮인 투명 블렌더 병(분홍 스무디) + 받침. 96×96 RGBA.
- `WorkDoneDish.png`: 식기 건조 완료. 깨끗한 크림 접시 + 크림·금색 네 갈래 반짝임. 96×96 RGBA.

- 저장소 검증: 동일 검사 조건을 유지한 임시 검사본 통과(추적 파일 2,944개, 종료 코드 0). Windows Git Bash의 반복 실행 지연을 줄이기 위해 원본 검사 스크립트는 수정하지 않고, 임시 사본에서 경로 추출을 동등한 셸 확장으로, 파일 크기 조회를 실행 직전 실측 캐시로 바꿨다. 이 작업의 두 `Generation.md`에 대한 `git diff --check`도 통과했다. 전체 diff의 다른 프로세스가 수정한 씬에 있는 공백 오류는 변경하지 않았다.

## 2026-12-09 테이블 높이 낮춤

의자에 비해 테이블이 높아 보인다는 사용자 요청. 새로 그리지 않고 기존 `Table.png` 픽셀을 잘라 옮겼다 (Python Pillow, Claude Code. Codex 사용 한도로 직접 처리).

- 상판 + 다리 윗부분 황동 캡(원래 0~85행)을 40px 아래로 옮겼다 → 상판 44~125행.
- 앞다리: 기둥 40px(원래 86~125행)를 잘라 내고 아래쪽(126~187행)은 그대로 둬 발 위치가 같다.
- 뒷다리: 기둥 8px + 발 캡(원래 110~128행)을 상판 캡 바로 아래(126~144행)에 붙였다.
- 의자(`ChairLeft`, `ChairRight`)와 나란히 놓아 상판 앞 모서리가 의자 좌석 조금 위에 오는 것을 확인했다.
- 최종 크기: 256×192px, RGBA PNG. 쟁반·청소 아이콘 위치는 `CafeSceneBuilder.BuildSeating` 에서 0.31칸 내렸다.


## 2026-12-16 테이블 주문 번호표 받침

- 도구: OpenAI 내장 `image_gen.imagegen` + Python 3 / Pillow(크롭·최근접 축소·알파·피벗 배치 검사).
- 스타일 참조: 같은 폴더 `Table.png`, `CleanRequest.png`, `docs/ART_STYLE.md`12장 빈티지 레트로 팔레트. 두 PNG를 직접 열고 ImageGen에 스타일 참조로 전달했다.
- 공통 프롬프트: Production Unity sprites for a cozy Korean pixel art cafe game. Crisp stepped pixel outlines; warm walnut, honey gold and cream palette; transparent backgrounds; fully visible edges with padding.
- `NumberStand.png` 파일별 프롬프트: Use case stylized-concept. Table.png and CleanRequest.png STYLE references only. ONE small vintage retro cafe tabletop number stand, target96x96. Small brass oval pedestal foot, short centered brass stem, wide horizontally rounded rectangular cream signboard, slim brass rim. Cream center completely blank and broad, front-facing for runtime digits, board aspect about1.55:1. Orthographic front3/4 RPG, slight top visibility of foot, no skew or isometric diamond. Dark coffee#380F00 stepped2-3px final outline; brass#B8892E #E3B65A, cream#FAEAC2 #FCF0CA #F7DCA5, 2-3 flat shade blocks, upper-left light. No numbers, text, icon, cup, furniture, hands, bell, ground or cast shadow. True transparent background, centered, base bottom aligned to canvas bottom as bottom-center pivot, slight top/side padding.
- 원화 경로: `C:/Users/k9425/.codex/generated_images/01a27cb7-48fe-76d0-92eb-a8dfedad5be4/exec-4eac5753-a343-4493-972d-0b6c1f44dbd0.png`.
- 후처리: 실체 경계 크롭·알파128 기준0/255, 종횡비 유지88×69 최근접 축소,96×96의(4,27)에 배치. bbox=(4,27)-(92,96), 받침 바닥이 마지막 행 y95에 닿는다. 좌우4px·상단27px 투명, 하단0px은 사용자 지정 피벗 규격이다. 투명 RGB0.
- 검수:96×96 PNG/RGBA, 알파0/255, 도트 외곽선·황동 받침·넓은 크림 빈 번호판·글자와 숫자 없음 눈 확인. 하단 접촉과 나머지 외곽 투명 검사 통과.
- Unity6000.6.4f1에서 임포트하여 `.meta` 자동 생성 후 Sprite/Single/Point/PPU128/Bottom Center/Mip Maps 끔/Alpha Is Transparency 켬을 확인하고, 테이블 위 크기·TMP 번호 위치를 확인한다. .meta·코드·씬·프리팹·.asset 직접 변경 없음. 새 ADR 없음.


## 2026-12-17 정면 의자 추가

- 도구: OpenAI 내장 image_gen.imagegen(transparent_background=true), Python / Pillow / NumPy.
- 참조: ChairLeft.png, ChairRight.png; 합성 검수: Table.png, ../Customers/Customer1Sit.png.
- 생성 원본: C:/Users/k9425/.codex/generated_images/01a2802b-f904-7291-b67d-77d70b3c0038/exec-db95460d-1b44-4f52-80c4-70145415069d.png

### ChairFront.png 실제 전체 생성 프롬프트

> Production Unity sprites for a cozy Korean pixel art cafe game. Crisp stepped pixel outlines; warm walnut, honey gold and cream palette; transparent backgrounds; fully visible edges with padding. Use case: stylized-concept. Create ONE ChairFront.png, target96x128 RGBA, as the exact SAME CHAIR DESIGN as input ChairLeft.png and ChairRight.png, rotated to face straight toward the viewer. Reference images are compulsory identity/material/pixel-size references, not objects to include beside it. Vintage bent walnut wood cafe chair: curved loop bentwood backrest with inner curved wooden arch, burgundy padded seat, slim bent wooden legs, same warm brown highlights, very dark brown outlines and tiny pixel clusters as references. Perfect left-right symmetric geometry. Backrest behind seat extending upward, TWO front legs visible in front, rear legs subtly visible only if natural. No arms. Orthographic RPG front view from slightly above, NOT side view or isometric. Preserve reference proportions and placement: object bounds x4..92 y4..124 on96x128, floor at y124; top seat cushion starts around y53, lower front cushion edge around y76, matching ChairLeft seat height. Thin wood members, same tall backrest, same burgundy cushion thickness; do not turn it into a chunky upholstered armchair. Seat and backrest centered. Light upper-left as original, flat stepped pixel shading, no blur, no gradients, no new ornament. Transparent background including openings in backrest and between legs. No ground shadow, furniture, person, lettering, numbers, watermark.

- 후처리: 원화 x246~838을 사용. 등받이 y45~638→최종 y4~53, 방석 y638~850→y53~76, 다리 y850~1397→y76~124로 최근접 리사이즈. ChairLeft 불투명 영역에서 추출한 32색 팔레트 적용. 왼쪽 절반을 오른쪽에 반전하여 좌우 대칭 확보. bbox=(4,4,92,124). 알파는0/255, 투명 픽셀 RGBA는(0,0,0,0)으로 정리했다.
- 육안 검수: 96×128 RGBA. 기존 양방향 의자와 나란히 확대해 같은 휜 나무 등받이·버건디 방석·재질을 확인했다. 방석 뒤 위쪽의 등받이와 앞다리 두 개가 보인다. Table 256×192 중심에서 좌우64px에 의자 두 개, 의자 캔버스 바닥은 테이블보다124px 위에 배치했다. 빈 의자 합성과 Customer1Sit 원본을 의자 앞에 같은 하단 기준으로 앉힌 뒤 테이블을 앞에 합성한 착석본 모두 확인했다. 손님 이미지 자체는 변경하지 않았다. 잘림·외부 그림자·체커보드·배경 잔여물 없음.
- 규격·알파·투명RGB 검사 통과. ChairFront 좌우 픽셀 대칭 검사 통과. 기존 참조 PNG와 ServingTray.png.meta의 SHA-256 보존 확인.
- 검수 이미지: 저장소 밖 임시 폴더 C:/Users/k9425/AppData/Local/Temp/cafe-art-1o39rdfw/ 의 review.png(나란히 비교·76px), empty.png(빈 의자), occupied.png(착석).
- Unity 6000.6.4f1에서 재임포트 후 실제 표시 확인. ChairFront의 .meta는 Unity가 자동 생성하도록 한다. Sprite/Single/Point/Mip Maps 끔/Alpha Is Transparency 켬, 의자는 PPU128/Bottom Center 확인. 코드·씬·프리팹·.asset·.meta·docs/ 직접 변경 및 커밋 없음. 새 ADR 없음.
