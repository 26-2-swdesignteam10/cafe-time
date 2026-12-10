Generated with OpenAI built-in ImageGen + Python 3 / Pillow (2026-11-04 후처리). Style reference: ../Pos/Panel.png, ../Stations/PickupPanel.png, ../Stations/PickupSlot.png, ../Pos/ConfirmButton.png, ../Pos/DeleteButton.png, ../CafeHud/ToastNoCustomer.png, ../../Icons/Items/HotCoffee.png, ../../Sprites/Cafe/StationEspresso.png, ../Quit/Message.png, ../Espresso/Panel.png.

Prompt set: Production Unity sprites for a cozy Korean pixel art cafe game. Crisp stepped pixel outlines; warm walnut, honey gold and cream palette; transparent backgrounds; fully visible edges with padding. Bold single-line Korean pixel lettering, exact text, flat fill and outline colors.

## 2026-11-04 최종 보정 — SFR-052~055

최종 외곽 보정: 알파 이진화만으로 남는 어두운 재질 번짐은 재질 마스크와 계단형 부품 실루엣으로 제거했다. 세 믹서기에 동일한 실루엣 및 4px 커피색 경계를 적용하고 손잡이 구멍을 투명하게 유지했다. 뚜껑 오른쪽의 작은 색상 잡음을 단색 호두나무로 정리했다. 모든 출력의 완전 투명 픽셀은 RGB도 0으로 초기화했다. 공통 외형은 캔버스 중앙에 배치했다.

- Panel.png: 3200×1800, “쉐이크 제조실”. 프레임·금테·제목·콩 보존, 크림 내부 번짐을 #FAEAC2 / alpha 255로 교체.
- BlenderEmpty.png: 560×840. 내장 ImageGen으로 빈 믹서기 재생성 후 NEAREST 리사이즈 및 알파 임계값 128 이진화로 외곽 번짐 제거. 손잡이 구멍도 투명.
  - 수정 프롬프트: Production Unity sprites for a cozy Korean pixel art cafe game. Crisp stepped pixel outlines; warm walnut, honey gold and cream palette; transparent backgrounds; fully visible edges with padding. Use case: precise-object-edit. Clean this exact EMPTY blender sprite: remove ALL blurry brown halo outside machine, make silhouette edges crisp square stepped pixels with dark coffee #380F00 outline. Preserve exact front view shape, lid, right handle, EMPTY jar, amber control knob, base and colors, no text. Only one centered blender with transparent background and transparent handle hole; no cast shadow, no glow. Keep pixel geometry and same proportions. Target 560x840 portrait sprite.
- BlenderFilled.png: 560×840. 기존 생성된 딸기 원액·우유·얼음의 병 내부만 공통 외형에 마스크 합성. 뚜껑·손잡이·노브·본체 및 알파는 BlenderEmpty와 동일.
- BlenderBlended.png: 560×840. 기존 생성된 파스텔 분홍 스무디의 병 내부만 같은 외형에 합성. 세 상태의 외형·위치·알파 일치.
- BlendButton.png: 440×160, 허니 앰버 “갈기”. 사방 8px 투명 여백.
- PourButton.png: 440×160, 허니 앰버 “붓기”. 사방 8px 투명 여백.
- CupSpot.png: 440×140, 정면의 빈 코르크 받침. 사방 8px 투명 여백.
- LabelBase.png: “원액”, 글자 획 높이 56px.
- LabelMilk.png: “우유”, 글자 획 높이 56px.
- LabelCupSpot.png: “커피잔 자리”, 글자 획 높이 56px.
- Hint.png: 단일 행 “원액을 누르고, 얼음 스쿱을 믹서기로 끌어 넣으세요”, 글자 획 높이 56px. 쉼표와 공백 보존.

후처리: 라벨 획 마스크 → NEAREST → #380F00 글자 / #FCF0CA 3px 외곽선 → 외곽선 경계부터 사방 8px 투명 여백. PNG는 RGBA, 알파 0/255. 글자 높이는 외곽선 제외 기준이다. 한글 음절·쉼표·공백·단일 행을 눈으로 확인했다. .meta는 생성·수정하지 않았다.

---

Generated with built-in ImageGen. Style reference: ../Pos/Panel.png, ../Stations/PickupPanel.png, ../Stations/PickupSlot.png, ../Pos/PayButton.png, ../Pos/ConfirmButton.png, ../Pos/DeleteButton.png, ../CafeHud/ToastNoCustomer.png, ../../Icons/Items/HotCoffee.png, ../../Sprites/Cafe/StationEspresso.png, ../Quit/Message.png.

Prompt set: Production Unity sprites for a cozy Korean pixel art cafe game. Crisp stepped pixel outlines; warm walnut, honey gold and cream palette; transparent backgrounds; fully visible edges with padding. Use case: ui-mockup. ONE isolated sprite, no extra objects or words. Match supplied STYLE reference, dark coffee #380F00 stepped outlines, 2-3 flat shade blocks, light top-left. 

???: 2026-11-04. SFR-044~055. ?? ?? ?? ???? ?? ???? ???. ?? ? ??? ???? ?? ??? ?? ? ?? ?? ??? ????? ?? ??? ????. ?? ?? ?? ?? ??? ?? ???? ???.

- Panel.png: Canvas 3200x1800 PNG. Walnut framed cream panel, exact painted title "??? ???" (? ? ? SPACE ? ? ?) at top center inside frame, two small beans. Rest of cream interior completely empty opaque flat #FAEAC2. Do NOT cut out cream interior. Transparent ONLY outside wood. Even 16px padding.
- BlenderEmpty.png: Canvas 560x840 PNG. ONE countertop blender, front orthographic view. Clear EMPTY glass jar with dark walnut lid and right handle, dark walnut/coffee motor base with honey amber unlettered round control. Jar, lid, base fixed shape centered, even 16px transparent padding. Glass subtle pale cream tint with block highlights, no text or measurement marks. Same pixel scale as reference device, 8px dark coffee outline. NO fruit milk ice yet.
- BlenderFilled.png: Edit ONLY jar contents: add chunky strawberry fruit puree at bottom, cream milk middle layer, chunky pale ice cubes above. Keep identical blender shape, lid, right handle, base, control knob, position and proportions. Remove all glow/shadows outside machine, outside silhouette MUST fully transparent. No text. Canvas 560x840.
- BlenderBlended.png: Edit ONLY jar contents: fill jar to 75 percent with smooth pastel pink blended smoothie, flat 2-3 shade blocks and a pale top surface. Keep identical blender shape, lid, right handle, base, control knob, position and proportions. Remove all glow/shadows outside machine, outside silhouette MUST fully transparent. No text. Canvas 560x840.
- BlendButton.png: Canvas 440x160 PNG. Honey amber primary beveled button, exact text "??" (? ?) dark coffee bold pixel letters centered. No ornaments or icons. Even 8px transparent margin.
- PourButton.png: Canvas 440x160 PNG. Honey amber primary beveled button, exact text "??" (? ?) dark coffee bold pixel letters centered. No ornaments or icons. Even 8px transparent margin.
- CupSpot.png: Canvas 440x140 PNG. ONE round cork coaster/mat viewed from FRONT, flattened shallow oval top with tiny visible thickness. Warm cork tan gold flat 2-3 shade blocks, dark coffee crisp pixel outline ~8px. Empty, no cup no text no decorations. Centered with 8px even transparent padding.
- LabelBase.png: LABEL ONLY exact Korean text "??". Single line with exact spaces and punctuation, text-only, no ornaments, no panel/button/background. Bold pixel Korean lettering, glyph body 56px tall S size, dark coffee #380F00 solid fill, cream #FCF0CA 3px outline. All syllables uniform height, spaced legibly, 8px transparent padding tightly around lettering. No bevel/shadows/texture, crisp stepped pixels. Spell every syllable exactly.
- LabelMilk.png: LABEL ONLY exact Korean text "??". Single line with exact spaces and punctuation, text-only, no ornaments, no panel/button/background. Bold pixel Korean lettering, glyph body 56px tall S size, dark coffee #380F00 solid fill, cream #FCF0CA 3px outline. All syllables uniform height, spaced legibly, 8px transparent padding tightly around lettering. No bevel/shadows/texture, crisp stepped pixels. Spell every syllable exactly.
- LabelCupSpot.png: LABEL ONLY exact Korean text "??? ??". Single line with exact spaces and punctuation, text-only, no ornaments, no panel/button/background. Bold pixel Korean lettering, glyph body 56px tall S size, dark coffee #380F00 solid fill, cream #FCF0CA 3px outline. All syllables uniform height, spaced legibly, 8px transparent padding tightly around lettering. No bevel/shadows/texture, crisp stepped pixels. Spell every syllable exactly.
- Hint.png: Text ONLY exact Korean sentence "??? ???, ?? ??? ???? ?? ????". Crucial: include visible COMMA immediately after ???, followed by one space. Maintain visible SPACES between words. Every glyph 56px high, dark coffee fill cream 3px outline, bold pixel font. Single horizontal line. No other symbols. Transparent. Crop tightly with 8px padding.

?? ???: ?? ?? ??? ??? ??, ??? ?? ??, ?? ??? ? ????, ?? ? ??? ?? ??? ?? ??. .meta? Unity?? ????.


## 2026-11-11 패널 제목·커피콩 제거

- 도구: Python 3 / Pillow. 단순 지우기·채우기 후처리이며 새 원화 생성은 없다.
- 스타일 참조: 이 폴더의 기존 `Panel.png`, `docs/ART_STYLE.md`. ADR-0019(승인)의 기기 창 제목 제거 요청을 적용했다. 새 ADR은 없다.
- `Panel.png` 작업 지시: “상단 중앙의 기존 제목과 양옆 커피콩만 지우고 주변 크림 바탕으로 이음매 없이 복원한다. 원래 프레임·금테·나머지 픽셀·캔버스 크기·알파를 보존한다.”
- 후처리: 원본 px 기준 사각형 `(686, 194, 2516, 419)`(오른쪽·아래 끝 제외) 안에서만 수정했다. 주변과 같은 불투명 크림 #FAEAC2로 채웠다. 이 사각형 밖 RGBA 픽셀이 원본과 완전히 일치하는지 검사했다. 전체 알파와 파일 크기도 원본과 같다.
- 결과: Panel.png — 3200×1800px. 지운 제목 외 새 글자는 없다.
- `.meta`, 코드, 씬, 프리팹, 에셋 정의는 수정하지 않았다. 픽업대·퇴식구 패널은 수정하지 않았다.


## 2026-11-12 Jua 재조판 (ADR-0026)

- 도구: Python / Pillow의 Jua-Regular.ttf 조판(4배 안티앨리어싱, Lanczos 축소). 바탕이 필요한 파일은 주변 재질 표본 복원 또는 NumPy 확산 인페인트를 사용했다. 글리프를 1px 굵게 만들거나 최근접 보간하는 도트 처리는 하지 않았다.
- 스타일 참조: 이 폴더의 작업 직전 PNG, `Assets/_Project/Art/Fonts/Jua-Regular.ttf`, `docs/ART_STYLE.md` 4장, 승인 ADR-0026. 기존 Galmuri11 조판·AI 글자 설명은 이 절로 대체하며, 과거 기록은 삭제하지 않았다.
- 문구·공백·문장부호는 작업 직전 실제 PNG와 생성 기록을 대조했다. 고정 문구만 재조판하고 가변 게임 값은 새로 넣지 않았다. 글자 없는 그림·아이콘·이미 제거된 패널 제목은 그대로 보존했다.
- Jua에 없는 가운뎃점(`·`)은 같은 Jua의 마침표 글리프를 가운데 높이에 배치했다. 다른 폰트의 글리프를 섞지 않았다.
- 투명 라벨의 채움 높이는 S 56 / M 72 / L 96px이며, 원래 캔버스 높이와 최소 8px 투명 여백을 유지했다. 기존 높이 72px인 외곽선 라벨은 채움 50px, 높이 48px인 라벨은 채움 36px·외곽선 2px·상하 여백 4px로 기존 캔버스 높이를 우선했다. `Pos/TabDessert.png`의 높이 76px는 채움 56px·외곽선 3px·상하 여백 7px다. 해당하는 파일만 아래 표의 규격 예외가 적용된다. 폭이 부족한 라벨은 폭만 늘렸다.

| 파일 | 고정 문구 | 채움 높이 | 채움색 | 외곽선 | 처리 방식 | 캔버스 (전 → 후) |
|---|---|---:|---|---|---|---|
| Hint.png | 원액을 누르고, 얼음 스쿱을 믹서기로 끌어 넣으세요 | 56px | #380F00 | #FCF0CA 3px | Pillow Jua 4배 안티앨리어싱 조판 | 886×78 → **1280×78 (폭 확대)** |
| LabelBase.png | 원액 | 56px | #380F00 | #FCF0CA 3px | Pillow Jua 4배 안티앨리어싱 조판 | 140×78 |
| LabelCupSpot.png | 커피잔 자리 | 56px | #380F00 | #FCF0CA 3px | Pillow Jua 4배 안티앨리어싱 조판 | 335×78 |
| LabelMilk.png | 우유 | 56px | #380F00 | #FCF0CA 3px | Pillow Jua 4배 안티앨리어싱 조판 | 132×78 |
| BlendButton.png | 갈기 | 72px | #380F00 | 없음 | 주변 픽셀 확산 인페인트로 옛 글자·외곽선 마스크 복원 + Pillow Jua 조판 | 440×160 |
| PourButton.png | 붓기 | 72px | #380F00 | 없음 | 주변 픽셀 확산 인페인트로 옛 글자·외곽선 마스크 복원 + Pillow Jua 조판 | 440×160 |

- 검수: 완성 PNG에서 한글 철자·공백·문장부호와 잘림을 눈으로 확인했다. 그림 포함 PNG는 지정 글자 영역 밖의 RGBA가 원본과 일치하고 알파·캔버스 크기가 동일한지 검사했다. 투명 라벨의 높이는 모두 유지했다. `.meta`, 코드, 씬, 프리팹, `.asset`, `docs/`는 수정하지 않았다. Unity에서 재임포트한 뒤 실제 표시 크기의 가독성과 라벨 폭 증가에 따른 배치를 확인해야 한다.


## 2026-11-12 쉐이크 제조실 일러스트 리디자인

이 절이 위의 과거 도트 규격·배치·문구보다 우선한다. **그림과 제안 배치만** 제작했으며 코드·씬에는 적용하지 않았다. 사용자 지정 동작은 승인 ADR-0029, 게임 폰트는 승인 ADR-0026을 따른다. 새 ADR은 없다.

- 도구: OpenAI 내장 `image_gen.imagegen` 원화 생성, 붓기 줄기 배경 제거 편집. Python 3 / Pillow로 투명 여백 크롭, Lanczos 크기 조정, 공통 캔버스 정렬, 생성 원화의 손잡이 재사용, 유리 전면 분리, 내용물 행별 재표본화·공통 마스킹, 애니메이션 시트 분할, Jua 조판, 미리보기 합성·검증.
- 스타일 참조: `docs/ART_STYLE.md` 1장 **기기 작업 창 일러스트 예외**, `../Water/Panel.png`, `../Water/HotZone.png`, `../Water/Generation.md`, `../DrinkTools/Generation.md`, `../DrinkRoom/Generation.md`, `../DrinkRoom/BigCupCeramic.png`, `../DrinkRoom/BigCupPlastic.png`. 부드러운 일러스트 / Bilinear 대상이며 도트 처리하지 않았다.
- 색 참조: `../DrinkResult/SmoothieStrawberry.png`의 붉은 분홍, `SmoothieMango.png`의 황금 노랑, `SmoothieHallabong.png`의 주황, `SmoothieMelon.png`의 연두, `CookieShake.png`의 크림 바탕+검은 쿠키 가루. Plain은 탁한 연한 크림색이다.
- 공통 프롬프트: “Production Unity isolated sprite, premium soft painted 2D cafe illustration matching reference Water machine and existing cups. Smooth clean charcoal contours, neutral brushed stainless steel, muted sage enamel, light oak, warm greige, soft upper-left illumination. Not pixel art, not photographic. Fully visible edges with padding, actual transparent background, no hands, no branding, no text or digits.” 아래 개별 지시를 함께 사용했다.
- 고정 글자는 `../../Fonts/Jua-Regular.ttf`로 4배 안티앨리어싱 조판 후 Lanczos 축소했다. 라벨 채움 높이 56px, 다크 커피 `#380F00` / 크림 `#FCF0CA` 3px 외곽선 / 외곽선 밖 사방 8px. 버튼 채움 높이 64px, 크림 채움 / 커피 3px 외곽선이다. 문구·띄어쓰기·마침표·느낌표를 실제 PNG에서 확인했다. LCD 가변 글자는 넣지 않았다.
- 기존 실행 원본 폴더 `C:/Users/k9425/.codex/generated_images/01a1cecf-f5f9-7c41-8144-696f513874a7/`를 확인했다. `exec-d4023f99-f7ff-41e1-9aee-5490c8a315b7.png`는 글자 없는 세이지 버튼이므로 재사용했다. `exec-f0056cc3-085e-433c-b3c0-d863b1ec27f7.png`는 도트 간판으로 이번 스타일·용도와 달라 사용하지 않았다. 쉐이크 부품 원화는 이 폴더에 없어 새로 생성했다.

### 파일별 프롬프트·후처리

| 파일 | 개별 프롬프트 / 후처리 | 최종 PNG 크기 |
|---|---|---|
| Panel.png | “Empty cafe kitchen workbench, 16:9; warm greige wall, light oak counter, slim rounded walnut frame and gold inset. Shallow raised shelf on LEFT half, spacious empty CENTER blender zone and RIGHT cup zone, empty upper-right. No objects, text, buttons or close icon.” 3200×1800으로 조정. 안쪽은 불투명, 둥근 모서리 바깥만 투명. | 3200×1800 |
| JarStrawberry.png | “Open squat wide cylindrical glass ingredient tub, strawberry puree rosy red-pink #e86c80, cream label with ripe strawberry illustration only, no scoop, lid or text.” 원화 실체를 공통 경계 x12..228, y104..312로 정렬. | 240×320 |
| JarMango.png | 같은 통, golden yellow mango #ffbe20, 망고 조각 그림 라벨. | 240×320 |
| JarHallabong.png | 같은 통, warm orange hallabong #f99b19, 꼭지가 볼록한 감귤·잎 그림 라벨. | 240×320 |
| JarMelon.png | 같은 통, pale yellow-green melon #b7d56d, 멜론 조각 그림 라벨. | 240×320 |
| JarCookie.png | 같은 통, ivory cookies-and-cream #e6d4c3 + dark cookie flecks, 검은 쿠키 그림 라벨. | 240×320 |
| ScoopInJar.png | 별도 생성 없음. ScoopStrawberry 원화의 실제 나무 손잡이·은색 자루만 크롭, 국자 머리·원액 제외, 회전해 공통 통 캔버스에 배치. 손잡이 끝은 위쪽, 자루 아래 끝은 통 입구 안쪽. | 240×320 |
| ScoopStrawberry.png | “One horizontal stainless ingredient ladle, wooden handle END on LEFT, deep bowl on RIGHT heaped with rosy pink strawberry puree and small fruit chunks. No hands, jars, falling drops or text.” 공통 손잡이 잡는 점으로 정렬. | 560×240 |
| ScoopMango.png | 같은 국자, golden yellow mango puree with mango chunks. | 560×240 |
| ScoopHallabong.png | 같은 국자, warm orange citrus puree with pulp segments. | 560×240 |
| ScoopMelon.png | 같은 국자, pale yellow-green melon puree with melon chunks. | 560×240 |
| ScoopCookie.png | 같은 국자, ivory cookies-and-cream puree with dark crushed cookie flecks. | 560×240 |
| BlenderBase.png | “ONE blender MOTOR BASE only, brushed stainless upper housing, sage lower housing, thin oak feet, dark top socket, front center large BLANK pale sage-grey rectangular LCD. No pitcher, lid, letters or digits.” 원본 지정 경계를 608×328로 조정해 (16,16)에 배치. | 640×360 |
| BlenderJar.png | “ONE empty OPEN glass blender pitcher only, no base or lid. Broad elliptical mouth, small RIGHT pouring spout, right handle, grey measurement ticks without digits, thick bottom and dark docking collar. Very transparent central glass, reflections along edges.” 원본 `(70,70)-(1135,1265)`를 664×744로 조정해 (28,20)에 배치. 전면 영역을 분리하고 내부 알파를 낮춰 빈 용기 뒤 배경이 비친다. | 720×780 |
| BlenderJarFront.png | 같은 생성 용기의 전면 유리·눈금·하이라이트만 분리. 내용물 앞에 놓아 유리 반사가 보인다. 공통 전면 마스크에 원본 알파의 62% 적용, 배경을 채우지 않음. | 720×780 |
| BlenderLid.png | 용기 입구를 참조해 “ONLY detached sage blender lid with charcoal sealing rim and central silver knob; seal the referenced mouth including right spout. No pitcher, base or text.” 뚜껑만 558×128로 조정해 용기와 같은 캔버스 (12,0)에 배치. | 720×780 |
| ChunkyStrawberry/Mango/Hallabong/Melon/Cookie/Plain.png | 맛별 **별도 생성 6장**. “Unblended ingredient fill TEXTURE ONLY, visible fruit chunks / cookie chunks, angular ice, cream milk layers and pooled puree. Flat top, full tapered mass bottom to top; NO glass, reflection, outline, container or garnish.” Plain은 우유와 얼음만. 각 행의 실제 질감 부분을 공통 내부 윤곽에 재표본화하여 위부터 아래까지 모두 채움. | 각각 390×474 |
| SmoothStrawberry/Mango/Hallabong/Melon/Cookie/Plain.png | 맛별 **별도 생성 6장**. “Fully blended thick silky smoothie fill TEXTURE ONLY, reference flavor color, tiny air bubbles, flat straight top, full tapered mass. NO glass, reflections, garnish or container.” Cookie는 연한 크림 바탕+작은 검은 가루, Plain은 탁한 연한 크림. Chunky와 동일한 공통 윤곽·크기. | 각각 390×474 |
| BlendWhirl0.png~BlendWhirl3.png | “Four equal-column animation sheet, sparse translucent WHITE/very pale grey twisting vortex ribbons and small droplets, four clockwise phases, no food, jar, glass, outline, text or backdrop.” 4등분하여 공통 내용물 크기로 정렬하고 내부 마스크 적용, 원본 알파 36%로 줄여 내용물이 비친다. | 각각 390×474 |
| SmoothieStream0.png~SmoothieStream3.png | “Four equal-column animation sheet of thick continuous viscous WHITE to PALE GREY smoothie streams, fixed center-top/center-bottom anchors, tiny bottom ripple, traveling creamy glints, no color, cup, jar or backdrop.” 첫 원화의 배경 헤이즈를 내장 ImageGen으로 제거 편집: “REMOVE all translucent background BETWEEN and OUTSIDE the streams, actual zero-alpha negative space; preserve four opaque light-grey streams, white highlights and bottom ripple.” 4등분·회색 변환·공통 크기. | 각각 96×360 |
| CupCoaster.png | “ONE empty shallow oval cork coaster, warm tan fine cork texture, slim sage enamel rim, no cup or text, no exterior shadow.” 실체를 544×124로 조정해 사방 8px 여백. | 560×140 |
| BlendButton.png | 기존 글자 없는 세이지·오크 버튼 원화 재사용, 424×144 실체와 사방 8px 여백, Jua `갈기`. | 440×160 |
| BlendButtonPressed.png | 같은 바탕·같은 캔버스, 눌림 상태는 재질 명도 82%, 실체 높이 132px·아래로 12px, 글자는 아래로 6px. Jua `갈기`. | 440×160 |
| PourButton.png | 같은 세이지·오크 버튼 바탕에 Jua `붓기`. | 440×160 |
| LabelBase.png | Jua `원액`, 라벨 공통 규격. | 133×78 |
| LabelMilk.png | Jua `우유`, 라벨 공통 규격. | 124×77 |
| LabelCupSpot.png | Jua `커피잔 자리`, 라벨 공통 규격. | 316×78 |
| Hint.png | Jua `국자와 우유 팩을 믹서기로 끌어 넣으세요. 얼음은 스쿱으로!`, 한 줄, 다크 커피+크림 외곽선. | 1464×78 |

- 통의 바닥 경계는 모두 PNG y312, 아래 투명 여백 8px. 다섯 통과 ScoopInJar는 **동일한 전체 캔버스**를 사용하고 투명 여백을 잘라 배치하지 않는다.
- 가득 뜬 국자 5종의 잡는 점: **원본 (30,100)px**, 표시 280×120에서 **(15,50)px**. 손잡이 왼쪽 끝의 잡는 영역이다. 마우스가 (mx,my)이면 전체 표시 rect는 **(mx−15,my−50,280,120)**. Unity의 정규화 pivot은 **(30/560,1−100/240) = (0.053571,0.583333)**이다. 국자 머리는 오른쪽 약 원본 (465,110), 표시 (232.5,55)에 있으나 사용자가 지정한 놓기 판정은 **마우스 좌표**를 사용한다. 별도 머리 위치 보정은 하지 않는다.
- 내용물의 공통 윤곽은 원본 좌표 **(0,0)→(389,0)→(339,473)→(50,473)**, 모든 맛·상태에서 동일하다. 최대 눈금에서 바닥까지 꽉 채운다. 중앙이 불투명하고 유리 반사·눈금은 포함하지 않는다. `Image Type=Filled, Fill Method=Vertical, Fill Origin=Bottom`으로 **크기·위치를 고정하고 fillAmount만 변경**한다. 60% 예시는 원본 위쪽 40%를 가린 상태다.
- BlenderJar/Front/Lid는 720×780 전체 캔버스를 같은 rect에 놓는다. Front의 투명 여백을 제거하면 유리·눈금이 어긋난다. Contents/Whirl도 공통 390×474 전체 캔버스 그대로 배치한다.
- 재사용: 정지·기울인 우유 팩과 MilkStream0~7은 `../DrinkTools/` 원본 그대로, ICE/HOT 빈 컵은 `../DrinkRoom/BigCupPlastic.png` / `BigCupCeramic.png` 원본 그대로 사용한다. 재사용 파일은 수정하지 않았다. 얼음 스쿱은 기존 그림을 사용하며 새로 만들지 않았다.
- **미사용**: 기존 `BlenderEmpty.png`, `BlenderFilled.png`, `BlenderBlended.png`, `CupSpot.png`. 삭제하지 않았다. 옛 단일 믹서기는 분리된 Base/Jar/Contents/Front/Lid로, 옛 CupSpot은 CupCoaster와 기존 큰 컵으로 대체한다.

### 배치 (2026-11-12)

창 **1600×900, 왼쪽 위 (0,0), x 오른쪽+, y 아래쪽+**, 단위는 **표시 px**, x/y는 투명 여백을 포함한 전체 캔버스의 왼쪽 위다. 신규 PNG는 표시 크기의 2배다. 재사용 우유 1000×800은 이 창에서 400×320으로 표시한다. 실제 코드 적용은 별도다.

| 요소 | x | y | w | h | 기준점·용도 |
|---|---:|---:|---:|---:|---|
| Panel | 0 | 0 | 1600 | 900 | 3200×1800 → 절반 표시 |
| Jar1 | 32 | 285 | 120 | 160 | JarStrawberry; ScoopInJar도 같은 rect |
| Jar2 | 152 | 285 | 120 | 160 | JarMango; ScoopInJar도 같은 rect |
| Jar3 | 272 | 285 | 120 | 160 | JarHallabong; ScoopInJar도 같은 rect |
| Jar4 | 392 | 285 | 120 | 160 | JarMelon; ScoopInJar도 같은 rect |
| Jar5 | 512 | 285 | 120 | 160 | JarCookie; ScoopInJar도 같은 rect |
| Milk | 125 | 430 | 400 | 320 | DrinkTools/MilkCarton.png 전체 1000×800, 0.4배 |
| MilkPour | 480 | 85 | 400 | 320 | DrinkTools/MilkCartonPour.png 전체 1000×800, 0.4배; 출구 (840,221) |
| MilkStream | 822 | 221 | 36 | 200 | DrinkTools/MilkStream0~7; (840,221) → 딸기60% 내부 (840,421) |
| BlenderBase | 765 | 560 | 320 | 180 | 640×360, 위쪽 소켓에 Jar 바닥 안착 |
| Weight | 847 | 626 | 164 | 39 | LCD 가변 글자 영역, TMP 중앙 정렬, PNG에는 비워 둠 |
| Jar | 750 | 205 | 360 | 390 | BlenderJar, BlenderJarFront, BlenderLid 공통 rect |
| Contents | 805 | 313 | 195 | 237 | Jar 기준 상대 (55,108,195,237); 최대 눈금=위끝 y313 |
| Cup | 1190 | 370 | 256 | 320 | BigCupPlastic / BigCupCeramic 전체512×640 → 256×320 |
| Coaster | 1178 | 660 | 280 | 70 | CupCoaster, 컵보다 먼저 그림 |
| BlendButton | 695 | 758 | 220 | 80 | 누르는 동안 BlendButtonPressed로 같은 rect 전환 |
| PourButton | 945 | 758 | 220 | 80 | 붓기 |
| Progress | 695 | 844 | 470 | 24 | 공용 게이지, 높이24 고정 |
| SmoothieStream | 1312 | 337 | 48 | 180 | PourPose에서 사용, 중심 위 (1336,337) → 컵 안 (1336,517) |
| LabelBase | 296.75 | 185 | 66.5 | 39 | Jua 고정 라벨 |
| LabelMilk | 249 | 753 | 62 | 38.5 | Jua 고정 라벨 |
| LabelCupSpot | 1239 | 710 | 158 | 39 | Jua 고정 라벨 |
| Hint | 434 | 55 | 732 | 39 | 우유 팩 따르기 자세보다 위쪽; 안내 문구 전체 한 줄 |

| Close 예약 | 1500 | 36 | 64 | 64 | 별도 기존 닫기 버튼, Panel에는 굽지 않음 |
| Tooltip 예약 | 36 | 224 | 596 | 54 | 통 위 여백, 짧은 재료 이름·설명 표시용 |
| ScoopInJar1~5 | Jar1~5와 같음 | Jar1~5와 같음 | 120 | 160 | 각 통의 rect에 공용 덧그림 |
| Lid | 750 | 205 | 360 | 390 | BlenderLid, Jar와 동일 |
| JarFront | 750 | 205 | 360 | 390 | BlenderJarFront, Jar와 동일 |
| Whirl | 805 | 313 | 195 | 237 | Contents와 동일, 같은 fillAmount로 자름 |
| JarPivot | 0.45 | 0.12 | — | — | Jar 내부 정규화, 아래쪽 y=0 |
| PourPose | 1030 | 390 | — | — | Jar pivot의 창 위치, 회전 −60° (반시계+) |

- **JarPivot**: Jar rect 안 정규화 **(0.45,0.12)**, 아래쪽 y=0. 원본 (324,686.4), 표시 (162,343.2), 정지 상태 창 좌표 **(912,548.2)**. 용기 손잡이·Contents·Front·Lid·Whirl을 같은 부모 아래 두고 함께 이동·회전한다. BlenderBase는 남는다.
- **Lid / JarFront**: Jar와 동일한 **(750,205,360,390)**. **Whirl**: Contents와 동일한 **(805,313,195,237)**, 내용물 위·Front 아래. 현재 내용물 fillAmount에 맞춰 Whirl도 같은 영역으로 잘라 빈 공간에 소용돌이가 나타나지 않게 한다.
- **레이어 순서**: Panel → Coaster → BlenderBase → 원액 통 → ScoopInJar → Milk → Cup → BlenderJar(뒤판·입구·손잡이·바닥) → Contents → Whirl → BlenderJarFront(전면 유리·눈금) → MilkStream → MilkPour → Lid → 라벨·버튼·Progress·Weight → Tooltip → Close. 우유 붓기에는 Lid를 숨긴다. 갈 때만 Lid와 Whirl을 표시한다. 끄는 동안 해당 통의 ScoopInJar만 숨기고 가득 뜬 Scoop을 마우스 위 레이어에 표시한다.
- **MilkStream 높이**는 내용물 높이에 따라 바꾼다. 60% 예시에서 수면은 `313+237×0.4=407.8`, 줄기는 그보다 약13px 아래인 y421에서 끝난다. 최대 내용물일 때는 h105 정도로 줄여 y326에서 끝내고, 빈 상태는 바닥 부근까지 늘린다. 우유 팩 출구 (900,340)×0.4+(480,85)=(840,221)는 고정한다. 우유를 놓으면 정지 rect로 복귀한다.
- **PourPose**: 용기의 **pivot 창 위치 (1030,390)**, **회전 −60°**(반시계+, 즉 오른쪽으로60° 기울임). 미리보기는 정지 Jar 자식인 내용물·Front까지 같은 변환을 적용했다. 이때 SmoothieStream rect **(1312,337,48,180)**, 위쪽을 용기 입구 안쪽에 조금 겹쳐서 접점을 숨기고 아래 파문은 ICE 컵 안쪽 y517에 둔다. 줄기는 용기보다 먼저 그리고 cup보다 뒤로 보내지 않는다. 용기와 함께 줄기 자체를 회전하지 않는다. HOT 컵은 입구가 더 낮으므로 끝점을 안쪽 약 y565로 늘리는 h228을 권장한다(시작점 동일). 실제 컵 타입에 맞춰 확인한다.
- 컵의 공통 바닥은 `370+632×0.5=686`, Coaster 윗면의 타원 내부에 놓인다. 도자기 잔도 같은 256×320 rect로 표시하며 손잡이·받침 포함 전체 그림을 보존한다.
- 원액 통 바닥 y441이 선반 위에 닿는다. 통의 실제 그림은 y337부터, 손잡이는 약 y291부터다. Tooltip 예약 y224..278은 손잡이 위에 있으며 원액 라벨 y185..224와 겹치지 않는다. 툴팁은 좌우 화면 밖으로 나가지 않게 예약 폭 안에서 위치를 제한한다.
- 애니메이션 순서: Whirl / SmoothieStream 모두 **0→1→2→3→0**, 검수용 권장 프레임당 0.1초(10fps). MilkStream은 기존0~7 규격을 재사용한다. 이는 에셋 검수값이며 게임 밸런스를 변경하지 않았다. 실제 동작 시간은 코드 담당자가 기존 데이터에 연결한다.

### 미리보기·검수·Unity 임포트

Assets 밖 스크래치 폴더:

`C:/Users/k9425/AppData/Local/Temp/claude/bd37fc10698b196c/fec95591-d3a3-47b1-89d7-0c4e1896d871/scratchpad/shake-20261112`

- `LayoutEmpty.png`: 1600×900, 빈 믹서기·정지 우유·ICE 컵.
- `LayoutMilk.png`: 1600×900, 딸기 Chunky **60%** + 기울인 우유 팩 + 기존 MilkStream. LCD `120g`는 검수 합성 전용이다.
- `LayoutPour.png`: 1600×900, PourPose 회전·이동 적용, 딸기 Smooth 내용물 + 회색 줄기를 분홍 `#ed8494`로 곱해 컵 안에 붓는 자세. 컵·팩은 재사용 원본이다.
- `LidContact.png`: 뚜껑·최대 내용물·눈금·소용돌이 접촉 확대. `AssetsReview.jpg`: 납품44장 모음. `BlendWhirlLoop.gif`, `SmoothieStreamLoop.gif`: 루프 프레임 비교용 재생. `Layout.json`은 위 배치와 동일한 좌표이며 `Manifest.json`, `Validation.json`은 규격·투명도·보존 확인용이다.
- 전체 합성3장과 에셋 모음을 눈으로 확인했다. 통 바닥·공용 국자·용기/본체 접점·내용물60%·유리 반사·뚜껑 맞물림·팩 출구/용기 내부·기울인 용기/줄기/컵 접점을 확인했다. 각 루프는 프레임별 모양과 공통 접점·크기를 확인했다. 글자 `갈기`, `붓기`, `원액`, `우유`, `커피잔 자리`, 전체 안내 문구의 철자와 공백을 확인했다.
- 신규44장 PNG는 RGBA, 모든 공통 캔버스 및 내용물 윤곽이 일치한다. 줄기는 회색만 사용하고 소용돌이는 반투명이다. 재사용 원본과 보호 파일(`.meta`, `.cs`, `.unity`, `.prefab`, `.asset`)은 직접 생성·수정하지 않았다. 기존 미사용 PNG도 삭제하지 않았다.
- 검증 결과: `Validation.json` 전체 통과, 보호 파일 1,096개 해시 일치. `bash .github/scripts/check-repo.sh` **통과 (추적 파일 1814개)**. 새 PNG 37장의 `.meta`는 Unity 임포트 전이므로 생성하지 않았다. 이 검사는 추적 파일 기준이어서 새 미추적 PNG의 `.meta`는 임포트 후 별도 확인해야 한다.
- Unity **6000.6.4f1**로 돌아가 임포트하여 **새 PNG의 .meta는 Unity가 자동 생성**하도록 한다. Sprite (2D and UI) / Single / **Bilinear** / Mip Maps 끔 / Alpha Is Transparency 켬 / Mesh Full Rect. Panel은 Max Size **4096**, 나머지2048. 기존 PNG의 `.meta`를 수정하지 않았으므로 기존 Panel·버튼·라벨도 이 설정을 Unity에서 확인한다.
- 코드 담당자는 위 표·레이어·pivot으로 연결한 뒤 Play에서 국자 숨김/복귀, 우유 출구·수면 접점, 세로 fill, 누르고 있는 동안 Lid/Whirl, 붓기 회전과 줄기 색, HOT/ICE 컵, 닫기·툴팁 공간을 확인한다. 이번 작업은 에디터 실행이나 씬 반영을 포함하지 않는다.

### 선택한 생성 원본 대응

새 원본은 `C:/Users/k9425/.codex/generated_images/01a1cf27-18de-74b2-8c19-eeda46b30928/`에 보존했다. 시트 분할·유리 전면 분리·국자 손잡이 추출은 위 표와 같다. 원화는 삭제하지 않았다.

| 최종 파일 / 시트 | 원본 |
|---|---|
| BlenderBase | `exec-e092e167-c0c2-41e4-a57f-f965d06f8ca8.png` |
| Panel | `exec-61d8c081-5877-4f1c-82df-8845892a1d4a.png` |
| BlenderJar | `exec-d2fdbf4f-b875-4613-a2a7-1ecb07a358f5.png` |
| CupCoaster | `exec-13d49334-958b-4083-a33a-600244ccb16c.png` |
| JarStrawberry | `exec-5618c737-645e-40b5-8b4d-6bc8d12d62c0.png` |
| JarMango | `exec-99e4b88b-2d77-4402-8387-1d24cfdbc714.png` |
| JarHallabong | `exec-b2d5fa5e-e029-4d62-bcd9-e93e41e36a16.png` |
| JarMelon | `exec-6c496a95-d613-499f-bebc-a9b9ae548da6.png` |
| JarCookie | `exec-81cc5df2-96b3-40ba-b2d0-1da3efe82c65.png` |
| ScoopStrawberry | `exec-cc230c96-8ac4-4ab4-8f33-045d62a01740.png` |
| ScoopMango | `exec-fa585f39-7b83-40d4-9ee0-c35334185c29.png` |
| ScoopHallabong | `exec-c5f4cf87-b197-4318-8202-6b283b834b18.png` |
| ScoopMelon | `exec-a0fd12dc-b58e-495e-8cf0-d7f24aa9b4f6.png` |
| ScoopCookie | `exec-e8d32d9b-0be0-4412-9398-180c3737654b.png` |
| ChunkyStrawberry | `exec-181cef76-0120-4481-a22b-613920d8fdcc.png` |
| ChunkyMango | `exec-80ed4e29-8917-4f18-98e3-83a79911dc1d.png` |
| ChunkyHallabong | `exec-e2946ae4-9015-4ea1-99a0-38d06624263a.png` |
| ChunkyMelon | `exec-8849bb1f-62f0-4047-a7b5-902beb0f644b.png` |
| ChunkyCookie | `exec-a81a4746-b1b8-4a62-b940-558919bd6997.png` |
| ChunkyPlain | `exec-0a9a7b2a-3d4b-4d66-a485-9d31c2e6fe53.png` |
| SmoothStrawberry | `exec-a9b469c5-3bce-48e9-9d87-35655d186bfa.png` |
| SmoothMango | `exec-aafaed50-aa04-4f0f-88ba-e3bfaa816f93.png` |
| SmoothHallabong | `exec-f80dfc32-a0d0-48c7-b011-4ac8b5d347df.png` |
| SmoothMelon | `exec-eb994a84-87ff-4180-86e3-03cc3d64ab6c.png` |
| SmoothCookie | `exec-95a3b682-18e9-4df0-b8fd-5ace0d84e447.png` |
| SmoothPlain | `exec-a7a776fe-0bd4-48cf-b263-a45c005cc9dd.png` |
| BlenderLid | `exec-e51c877c-a17a-4f06-958a-ba0fc52df642.png` |
| BlendWhirlSheet | `exec-67928887-87cc-42be-9a74-9cc074d5d600.png` |
| SmoothieStreamSheet | `exec-db4270e8-e6b7-4a50-879e-ad5bf48c0ed5.png` |
| BlendButton / BlendButtonPressed / PourButton | 앞서 지정한 기존 폴더 `exec-d4023f99-f7ff-41e1-9aee-5490c8a315b7.png` 재사용 |

### 우유 팩 배치 수정 (2026-11-17)

정지 우유 팩이 원액 통보다 지나치게 크고 벽 선반을 뚫으며 카운터 앞 모서리에 걸쳐 보이는 문제를 줄이기 위한 배치안이다. 위 「배치 (2026-11-12)」 중 Milk와 LabelMilk는 아래 값을 우선한다. 좌표계는 창 1600×900, 왼쪽 위 (0,0), y 아래쪽+, 단위는 표시 px이며 전체 PNG 캔버스의 투명 여백을 유지한다. Grab만 Milk rect 왼쪽 위 기준 상대 좌표이고, milkPivot은 Unity 정규화 좌표(아래쪽 y=0)다. 디자인 문서와 Pillow 합성만 갱신했으며 코드·씬에는 아직 적용하지 않았다.

| 항목 | 새 값 | 이유 |
|---|---|---|
| Milk rect (x,y,w,h) | **(240,506,220,176)** | 원본 1000×800을 가로·세로 모두 0.22배로 표시한다. 기존 표시 크기의 55%이며, 실제 팩은 약 86.46×162.8로 원액 통 실체 108×104와 어울리는 크기다. 실제 경계는 창 (255.4,517.44)–(341.86,680.24)다. 팩 상단은 선반 앞면 아래에 있고 양쪽 받침과도 떨어지며, 통·믹서기와 겹치지 않는다. 바닥 y680.24는 상판 안쪽으로, 앞 모서리 약 y730보다 약50px 뒤에 놓인다. |
| Grab rect (상대 x,y,w,h) | **(15.4,52.8,86.46,121.44)** | 원본 몸통 영역 (70,240)–(463,792)를 0.22배로 환산했다. 팩 몸통을 덮고 오른쪽의 넓은 투명 여백을 제외한다. 창 좌표는 (255.4,558.8,86.46,121.44)다. |
| milkPivot (정규화 x,y) | **(107/400, 1−170/320) = (0.2675,0.46875)**, 유지 | 기존 400×320 표시에서의 잡는 점 (107,170)은 원본 (267.5,425)에 해당한다. 균일 축소 후에도 같은 몸통 지점을 가리키므로 정규화 값은 유지한다. 새 표시 rect 안에서는 왼쪽 위 기준 (58.85,93.5)이며 Grab 안에 있다. |
| LabelMilk rect (x,y,w,h) | **(267.63,690,62,38.5)** | 실제 팩 경계의 가로 중심 x298.63에 라벨 중심을 맞춘다. 팩 바닥과 약9.76px 간격을 두고 바로 아래에 놓으며 라벨 하단 y728.5까지 상판 영역에 둔다. 크기는 유지한다. |

- 붓기 자세 **MilkPour (480,85,400,320)**와 출구 **(840,221)**, MilkStream의 기존 접점은 유지한다. 정지 팩 크기의 변경을 붓기 자세에 적용하지 않는다.
- 미리보기는 Python 3 / Pillow로 기존 PNG를 Bilinear 표본화해 합성했다. Panel (0,0,1600,900), BlenderBase (765,560,320,180), 원액 통 5개와 각 ScoopInJar (32+120×i,285,120,160; i=0..4), 새 Milk, BlenderJar와 BlenderJarFront (750,205,360,390), LabelBase (296.75,185,66.5,39), 새 LabelMilk 순서다. 두 라벨은 각각 「원액」·「우유」이며, 소수 좌표·크기도 유지했다.
- 합성 화면에서 선반·통·믹서기와의 비겹침, 상판 안쪽의 팩 바닥, 실제 팩 중심 아래의 라벨, 한글 철자를 눈으로 확인했다. Grab과 pivot은 위 수치로 검산했으며 드래그 동작은 Unity에서 별도 적용·검증해야 한다.
- 미리보기(1600×900 RGBA, 저장소 밖): `C:/Users/k9425/AppData/Local/Temp/claude/bd37fc10698b196c/3c877158-9d17-4156-bff5-e3db1a17f799/scratchpad/shake-milk-preview.png`


## 장착 위치·뚜껑 단계 (2026-11-17)

도구: Python 3 / Pillow. 새 원화 생성 없이 기존 픽셀 크롭·Jua 조판·Bilinear 합성만 수행했다. 스타일 참조는 같은 폴더의 `BlenderLid.png`, `LabelMilk.png`, `Hint.png`, `Assets/_Project/Art/Fonts/Jua-Regular.ttf`와 `docs/ART_STYLE.md`다. 아래 값은 「배치 (2026-11-12)」의 해당 항목보다 우선하며, Milk·LabelMilk는 「우유 팩 배치 수정 (2026-11-17)」 값을 유지한다. 코드·씬 적용은 포함하지 않는다.

### 용기 장착 측정

- 이동량은 **d=24px 아래, x=30px 오른쪽**이다. BlenderBase rect **(765,560,320,180)**는 그대로 둔다. 그림 자체는 수정하지 않았다.
- 원본 BlenderJar의 알파 경계는 (36,29)–(686,745), 바닥 받침 중심은 원본 x≈290이다. 기존 표시에서 받침 중심 x≈895, 하단 y≈577.5였다. BlenderBase의 소켓 중심은 원본 x≈320, 창 x≈925이므로 x를 30px 보정했다.
- 본체 중심선에서 소켓 뒤쪽 테두리는 원본 y≈22(창 y≈571), 내부·축은 y≈30..78(창 y≈575..599), 앞쪽 검은 테두리는 y≈80..96(창 y≈600..608)이다. 용기 하단을 **y≈601.5**로 내리면 내부 축을 덮으면서 앞쪽 테두리 안에 들어간다. d=24 합성에서 용기 바닥의 검은 받침과 소켓 테두리가 연속적으로 맞물리는 것을 확인했다.
- Jar·Front·Lid와 자식 Contents·Whirl은 모두 같은 (30,24) 이동을 적용한다. JarPivot 정규화 (0.45,0.12)는 유지하며 정지 창 위치는 **(942,572.2)**가 된다.

### 배치 값

창 1600×900, 왼쪽 위 (0,0), y 아래쪽+, 단위는 표시 px. rect는 투명 여백을 포함한 (x,y,w,h)이며, 신규 PNG는 표시 크기의 2배다.

| 요소 | 값 | 기준·용도 |
|---|---|---|
| BlenderBase | (765,560,320,180), 유지 | 카운터 위 고정 |
| BlenderJar / BlenderJarFront / BlenderLid | **(780,229,360,390)** | 기존 공통 캔버스를 그대로 사용 |
| Contents / Whirl | **(835,337,195,237)** | 용기 기준 상대 (55,108), fill 방식 유지 |
| LidRest | **(470,610,287,72)** | LidLoose 표시; 상판 위 우유와 믹서기 사이 |
| LidGrabOnJar | **(786,229,279,64)** | 이동한 BlenderLid의 알파 경계 (12,0)–(570,128)를 절반으로 환산 |
| LidDrop | **(760,205,335,130)** | 뚜껑·용기 입구 주변의 넉넉한 마우스 놓기 영역 |
| LidPivot | **(276/574, 1−44/144) = (0.480836,0.694444)** | 아래쪽 y=0; 원본 뚜껑 손잡이 부근 (280,36) → Loose (276,44) |
| LabelLid | **(582.5,690,62,39)** | 고정 문구 `뚜껑`; LidRest 중심 x613.5 아래 |
| Hint | **(444.5,55,711,39)** | 중심 (800,74.5) 유지; 표시 너비 732→711 |

- LidRest는 Milk rect 오른쪽 x460과 10px, BlenderBase 왼쪽 x765와 8px 떨어져 있다. 실제 뚜껑 경계는 (474,614)–(753,678)이다. 선반은 이 위치에서 위쪽에 있고, 컵·받침·버튼과도 겹치지 않는다. 뚜껑 하단과 라벨 rect 사이 8px, 두 라벨 Milk/Lid는 y690으로 맞췄다. 기존 그림의 상면 시점은 유지하고 상판 안쪽 배치만으로 해결했다.
- LidPivot의 표시 잡는 점은 Loose 왼쪽 위 기준 **(138,22)**다. 마우스 (mx,my)에 대해 드래그 rect는 **(mx−138,my−22,287,72)**다. LidDrop은 마우스 좌표 기준이다.
- 최초에는 LidRest의 LidLoose만 보인다. 씌우면 Loose는 숨기고 BlenderLid를 Jar 공통 rect에 표시한다. 씌운 뚜껑은 LidGrabOnJar에서 잡아 Loose로 드래그하고, LidRest에 돌려놓으면 벗겨진 상태가 된다. LabelLid는 두 상태에서 자리에 남는다. 기존의 “갈 때만 Lid 표시” 기록은 이 단계로 대체한다. 용기·전면 위에 Lid를 그리고, 드래그 Loose는 일반 기물 위에 표시한다. 실제 상호작용 구현은 이번 작업 범위 밖이다.

### 파일 제작·검수

- **LidLoose.png — 574×144 RGBA**: BlenderLid.png 알파 bbox **(12,0,570,128)**(오른쪽·아래 제외)를 그대로 크롭한 558×128 픽셀을 사방 8px 투명 여백에 넣었다. 리사이즈·재생성·회전·색 보정 없이 원본 RGBA 바이트와 일치함을 검사했다. 표시 287×72.
- **LabelLid.png — 124×78 RGBA**: 정확한 문구 **“뚜껑”**. Jua, 채움 높이56px, #380F00, #FCF0CA 사방3px 외곽선, 사방8px 투명 여백. Jua를 고해상도로 조판하고 채움 높이를 맞춘 뒤 4배 해상도에서 외곽선을 적용하고 Lanczos로 축소했다. 굵기 확장·최근접 도트 처리는 하지 않았다. LabelMilk의 글자 규격을 따르며 최종 캔버스 높이는 표준78px다.
- **Hint.png — 1422×78 RGBA**(기존1464×78 교체): **“재료를 넣고 뚜껑을 덮은 뒤 갈아 주세요. 얼음은 스쿱으로!”**. 같은 Jua 채움56px·다크 커피·크림3px 외곽선·4배 안티앨리어싱 조판이다. 한 줄, 공백8개, 마침표1개, 느낌표1개. 높이39와 중심은 유지하고 표시 너비만711px로 바꿨다.
- 최종 PNG와 두 상태 전체 합성에서 `뚜껑`, `재료를 넣고 뚜껑을 덮은 뒤 갈아 주세요. 얼음은 스쿱으로!` 철자와 잘림을 눈으로 확인했다. 투명 경계·원본 뚜껑 보존·신규 PNG의 2배 배율을 검사했다.
- 미리보기는 저장소 밖 **C:/Users/k9425/AppData/Local/Temp/claude/bd37fc10698b196c/3c877158-9d17-4156-bff5-e3db1a17f799/scratchpad/**에 저장했다. **blender-seated.png**: 기존과 같은 창 (650,150)–(1250,760) 크롭, 600×610. **lid-rest.png**, **lid-on.png**: 각각1600×900 전체 합성. Panel, 원액 통5개와 ScoopInJar, 새 우유 배치, 본체, 이동한 Jar/Front, 컵/받침, 라벨/Hint/버튼을 포함한다. 빈 용기 상태이므로 Contents·Whirl은 숨겼다.
- `.meta`·`.unity`·`.prefab`·`.asset`·코드를 생성하거나 수정하지 않았다. Unity **6000.6.4f1**에서 새 PNG를 임포트하여 `.meta`를 자동 생성하고 Sprite/Single, Bilinear, Mip Maps 끔, Alpha Is Transparency 켬, Full Rect를 확인한다. 배치·드래그·씌우기/벗기기 Play 검증은 코드 연결 후 별도로 필요하다. 새 ADR은 없다.
- 최종 검사: `bash .github/scripts/check-repo.sh` **통과 (추적 파일 1921개)**. 이 검사는 추적 파일 기준이므로 신규 PNG 4장의 `.meta`는 Unity 임포트 후 별도로 확인한다.


## 2026-11-17 바닐라 아이스크림 제조실 4종 (작업 C)

- 도구: OpenAI 내장 `image_gen.imagegen`으로 Mango 기준 파일을 각각 편집 생성, Python 3 / Pillow 알파 정리·기하 정렬·부품 보존·겹침 검수.
- 편집·스타일 기준: `JarMango.png`, `ScoopMango.png`, `ChunkyMango.png`, `SmoothMango.png`, `docs/ART_STYLE.md`. 부드러운 기기 창 일러스트, **Bilinear** 대상.
- `JarVanilla.png` **240×320**: 망고를 바닐라 아이스크림으로, 라벨 그림을 바닐라 꽃·아이스크림으로 교체. 생성 RGB를 행별 기준 영역에 맞춘 뒤 **JarMango 알파를 그대로 복사**. 금속 테두리·바닥의 중성색 픽셀 보존. 위쪽 국자 꽂는 여백 유지.
- `ScoopVanilla.png` **560×240**: 바닐라 아이스크림을 담은 국자. 생성 실체를 기준 bbox에 맞추고 투명 가장자리의 RGB 틈만 같은 행의 가까운 색으로 채운 뒤 **ScoopMango 알파를 그대로 복사**. x<380의 손잡이·자루, x≥380/y≥132의 금속 하부는 기존 RGBA 그대로 보존. 초기 행별 확대의 가로 이음선을 제거하고 확대 재검수.
- `ChunkyVanilla.png` **390×474**: 갈기 전 아이스크림 덩어리·얼음·우유. `SmoothVanilla.png` **390×474**: 간 뒤 작은 공기방울·잔잔한 결의 매끈한 크림색. 두 질감을 행별로 공통 내용물 윤곽에 채우고 **각 Mango 기준 알파를 그대로 복사**. 유리·눈금·용기는 포함하지 않음.
- 공통 전처리: 실제 알파12 미만 헤이즈·작은 분리 잡점 제거, 3px 열기 연산. 최종 알파는 기준 파일 값으로 복원, 완전 투명 RGB=0.
- **붓는 줄기 권장색: `#F3E5CD`**(sRGB). 기존 중성 `SmoothieStream0~3.png` RGB에 곱하고 알파를 유지하는 용도다. 줄기 PNG는 바꾸지 않았다.

### 좌표·동일 기하 검수

PNG 원본 좌상단 (0,0), y 아래쪽+, bbox의 오른쪽·아래 끝 제외.

| 파일 | 원본 실체 bbox | 유지할 기하 |
|---|---|---|
| JarVanilla | (12,104)–(228,312) | 위쪽 y0..103 여백, 공용 ScoopInJar를 전체240×320 캔버스로 겹침 |
| ScoopVanilla | (12,28)–(548,184) | 잡는 점(30,100), 표시280×120의(15,50), pivot=(0.053571,0.583333) |
| ChunkyVanilla | (0,0)–(390,474) | 모서리(0,0)→(389,0)→(339,473)→(50,473) |
| SmoothVanilla | (0,0)–(390,474) | Chunky와 동일 영역 |

- 기준4개와 새 파일을 50% 겹쳐 확인. 각 쌍의 **알파 차이 픽셀 수=0**, bbox·크기 일치. ChunkyVanilla와 SmoothVanilla 알파도 서로 일치.
- 기존 2026-11-17 장착 배치 유지: BlenderJar/Front/Lid=(780,229,360,390), Contents=(835,337,195,237). 용기 기준 상대(55,108), Bottom/Vertical fill 사용.
- 검수에서는 Mango 슬롯 **(152,285,120,160)**에 JarVanilla와 ScoopInJar를 겹쳤다. 크기·국자 자리·바닥 높이 확인용 임시 교체이며 6번째 슬롯이나 씬 배치를 확정한 것이 아니다.
- 드래그 국자 rect=(mx−15,my−50,280,120), 놓기 판정은 기존 마우스 좌표 기준.
- 줄기 참고: ICE=(1312,337,48,180), 붓기 용기 pivot=(1030,390), 회전−60°. 정지 자세에는 줄기를 추가하지 않는다.
- Unity **6000.6.4f1**에서 .meta 자동 생성, Sprite / Single / **Bilinear** / Mip Maps 끔 / Alpha Is Transparency 켬 / Full Rect / Max Size2048. 코드 연결 후 국자 잡기·복귀·내용물 fill·붓기 색 Play 확인. 새 ADR·코드·씬·프리팹·에셋 정의 변경은 없다.

### 파일별 실제 생성 프롬프트와 원본

**JarVanilla.png** — 참조 `JarMango.png`

> Use case: precise-object-edit. Production Unity cafe sprite. Input is edit target and exact soft painted style / geometry reference. Change ONLY yellow mango puree into pale ivory vanilla ice cream, thick softly scooped surface inside the SAME open stainless rimmed cylindrical tub. Replace mango label illustration with vanilla blossom and ivory ice cream scoop, NO lettering. Preserve exact tub silhouette, elliptical opening, rim, bottom, label location and EMPTY transparent space above tub for separate ladle handle. Thin warm contours, soft upper-left light, smooth illustration for Bilinear, NOT pixel art or photo. Fully visible edges, REAL transparent background. NO hands, text, digits, logos, watermark, checkerboard, ground or extra props. Keep original aspect ratio, framing and geometry; only edit ingredient and its identifying label image.

생성 원본: `C:\Users\k9425\.codex\generated_images\01a1e957-2f2c-7ac3-a135-5ea490a79811\exec-c726fbd6-1ecd-4c50-b707-cdff799b7018.png`

**ScoopVanilla.png** — 참조 `ScoopMango.png`

> Use case: precise-object-edit. Production Unity cafe sprite. Input is edit target and exact soft painted style / geometry reference. Change ONLY orange mango puree and cubes into pale ivory vanilla ice cream, roughly scooped pieces and soft ridges, no fruit or yellow chunks. Preserve EXACT horizontal wooden handle on LEFT, metal shaft, ladle bowl on RIGHT, silhouette and placement. No extra scoop tool. Thin warm contours, soft upper-left light, smooth illustration for Bilinear, NOT pixel art or photo. Fully visible edges, REAL transparent background. NO hands, text, digits, logos, watermark, checkerboard, ground or extra props. Keep original aspect ratio, framing and geometry; only edit ingredient and its identifying label image.

생성 원본: `C:\Users\k9425\.codex\generated_images\01a1e957-2f2c-7ac3-a135-5ea490a79811\exec-cc39e40a-d0dc-4ef3-bdbe-6442fda39ae1.png`

**ChunkyVanilla.png** — 참조 `ChunkyMango.png`

> Use case: precise-object-edit. Production Unity cafe sprite. Input is edit target and exact soft painted style / geometry reference. Change ONLY mango fruit chunks into large pale ivory vanilla ice cream chunks/scooped pieces with angular translucent ice cubes and white milk ribbons. This is unblended blender contents TEXTURE ONLY. Preserve EXACT full tapered silhouette and straight full top and bottom; NO container, no glass, no outline, no garnish. Thin warm contours, soft upper-left light, smooth illustration for Bilinear, NOT pixel art or photo. Fully visible edges, REAL transparent background. NO hands, text, digits, logos, watermark, checkerboard, ground or extra props. Keep original aspect ratio, framing and geometry; only edit ingredient and its identifying label image.

생성 원본: `C:\Users\k9425\.codex\generated_images\01a1e957-2f2c-7ac3-a135-5ea490a79811\exec-c3adc5f8-5766-43c0-ac43-34c6d78c70cc.png`

**SmoothVanilla.png** — 참조 `SmoothMango.png`

> Use case: precise-object-edit. Production Unity cafe sprite. Input is edit target and exact soft painted style / geometry reference. Change ONLY yellow mango color into pale warm ivory cream #F3E5CD, fully blended smooth thick vanilla milkshake with tiny air bubbles and very subtle silky ripples. Preserve EXACT full tapered silhouette and straight full top and bottom; NO fruit chunks, no glass, no container, no garnish. Thin warm contours, soft upper-left light, smooth illustration for Bilinear, NOT pixel art or photo. Fully visible edges, REAL transparent background. NO hands, text, digits, logos, watermark, checkerboard, ground or extra props. Keep original aspect ratio, framing and geometry; only edit ingredient and its identifying label image.

생성 원본: `C:\Users\k9425\.codex\generated_images\01a1e957-2f2c-7ac3-a135-5ea490a79811\exec-413e4dea-3039-4d15-8256-f1cca5e510cf.png`

### 최종 검수 자료

검수 PNG는 저장소 밖 `C:/Users/k9425/AppData/Local/Temp/claude/bd37fc10698b196c/1ac9cc50-e1f2-4923-a674-160ca3239d3d/scratchpad/codex/task-c/`에만 저장했다. `AssetsContact.png`는 전체15종, `SilhouetteOverlay.png`는 제조실 원본·신규·겹침·윤곽 비교, `LayoutChunky.png`·`LayoutSmooth.png`는 기존 제조실 배치 합성이다. 실제 크기·bbox·알파 비교는 `validation.json`, 프롬프트·원본 매핑은 `manifest.json`에 기록했다. 원화는 기본 생성 폴더에 보존했다.

최종 PNG를 배경 위에서 눈으로 확인했다. 손·워터마크·체커보드·이미지 글자는 없으며 실제 RGBA 투명 배경이다. .meta·.cs·.unity·.prefab·.asset은 직접 생성·수정하지 않았다.

### 최종 파일별 픽셀 배치

| PNG | 크기 | 실체 bbox (왼쪽,위,오른쪽,아래) |
|---|---|---|
| JarVanilla.png | 240×320 | (12, 104, 228, 312) |
| ScoopVanilla.png | 560×240 | (12, 28, 548, 184) |
| ChunkyVanilla.png | 390×474 | (0, 0, 390, 474) |
| SmoothVanilla.png | 390×474 | (0, 0, 390, 474) |

### 전체 맛 계열 추가 대조

저장소 밖 AllFlavorOverlay.png에서 기존 Strawberry/Mango/Hallabong/Melon/Cookie, 내용물의 Plain까지 각각 바닐라와 50% 겹쳐 확인했다. Chunky/Smooth는 모든 맛의 알파가 바닐라와 완전히 일치한다. 기존 Jar들은 bbox가 같지만 세부 윤곽 알파가 다르고, 기존 Scoop은 맛별 bbox 높이가 y22..184 범위로 다르다. 이번 바닐라는 요청에서 지정한 **Mango 기준과 픽셀 단위로 일치**시켰으며 다른 맛 원본은 수정하지 않았다. 비교 수치는 임시 AllFlavorValidation.json에 기록했다.

최종 저장소 검사: bash .github/scripts/check-repo.sh 통과 (추적 파일 1993개). 이 검사는 추적 파일 기준이며 새 PNG 15개는 Unity 임포트 후 .meta 생성과 임포트 설정을 별도로 확인한다.


## 2026-11-17 작업 F — 위아래 2단 선반

- 최종 검사: `bash .github/scripts/check-repo.sh` 통과 (추적 파일1993개), 작업 문서 `git diff --check` 통과. 새 PNG7개의 .meta 생성·임포트와 실제 Play 검수는 Unity에서 별도로 확인한다.

- 도구: OpenAI 내장 `image_gen.imagegen` 편집 생성 + Python 3 / Pillow 크기 조정·국소 마스크 합성·검수. CLI/API 대체 없음.
- 편집·스타일 참조: 기존 `ShakeRoom/Panel.png`, `docs/ART_STYLE.md`. 부드러운 일러스트·Bilinear, 기존 나무·세이지 브래킷·왼쪽 위 조명에 맞춘 위 선반 1개 추가. 통은 Panel에 굽지 않았다.
- `Panel.png`: 기존과 같은 **3200×1800 RGBA**, 표시1600×900. 생성 원화를 Lanczos로 원본 크기에 맞춘 후 위 선반과 그 주변 그림자만 마스크 합성했다. 전체 알파는 원본 그대로다. 실제 변경 bbox는 원본 **(44,487)–(1287,778)**(우·하 배타), 이 밖 픽셀은 원본과 같다. 아래 선반·카운터·프레임·중앙/오른쪽 벽·기존 조명은 보존했다.

### 선반 좌표 (창 좌상단 원점, 원본 px ÷ 2)

| 선반 | 통 바닥을 놓을 윗면 y | 윗면의 수평 배치 안전 범위 x | 선반 전체 외곽 x (약) |
|---|---:|---|---|
| 위 | **265** (원본530) | **40~600** (원본80~1200) | 22~628 |
| 아래 (기존 보존) | **440** (원본880) | **40~600** (원본80~1200) | 22~628 |

- y265/440은 원근이 있는 윗면 안에서 정한 **정확한 통 바닥 정렬선**이다. 선반 윗면은 깊이를 가지므로 뒤쪽 모서리 전체를 단일 y선으로 해석하지 않는다. 위 선반 뒤쪽 수평 모서리는 약y261, 아래는 약y435다. 양끝 비스듬한 부분을 제외한 안전 범위를 위 표에 적었다.
- 3개씩 검수 배치: 통 전체 rect **(64,109,120,160), (254,109,120,160), (444,109,120,160)** / 아래 **(64,284,120,160), (254,284,120,160), (444,284,120,160)**. 통 PNG 실체 하단y312가 표시156이므로 실제 통 바닥이265/440에 닿는다. `ScoopInJar.png`를 같은 rect로 겹쳤다. 위치는 연결 담당자용이며 코드·씬은 바꾸지 않았다.
- 검수용 `SixJarsLayout.png`에 기존 안내 PNG를 중심x800/y55(글자 중심 약y74)에 얹었다. 위 통·국자와 안내문이 겹치지 않는다. 한글은 기존 안내문 “재료를 넣고 뚜껑을 덮은 뒤 갈아 주세요. 얼음은 스쿱으로!”를 확인했다. 납품 Panel에는 글자를 추가하지 않았다.
- 검수 자료는 저장소 밖 `C:/Users/k9425/AppData/Local/Temp/claude/bd37fc10698b196c/1ac9cc50-e1f2-4923-a674-160ca3239d3d/scratchpad/codex/task-f/`의 `PanelPreview.png`, `SixJarsLayout.png`, `Validation.json`, `Manifest.json`, `build.py`에 있다.
- Unity6000.6.4f1에서 재임포트 후 Sprite/Single/Bilinear/Mip Maps 끔/Alpha Is Transparency 켬/Full Rect/Max Size4096을 확인한다. 3개×2단 배치 연결과 Play 확인은 별도다. 새 ADR·게임 데이터·코드·.meta·씬·프리팹·.asset 변경 없음.

**Panel.png**

- 생성 원본: `C:\Users\k9425\.codex\generated_images\01a1ed3d-1c3d-7672-b46c-190ecf1a7ffd\exec-86685611-a757-489e-98db-8b48772852cc.png`

> Use case: precise-object-edit. EDIT supplied ShakeRoom Panel.png, exact existing scene preserved. Add ONE identical duplicate of the existing left wooden wall shelf ABOVE the original. Target full canvas3200x1800: upper shelf same x44..1256 and same wood slab, sage metal curved brackets and soft shadow as lower shelf. New upper shelf rear top horizontal line y520 and resting plane y530 (display y265 at half scale). Existing lower shelf rear y870 resting y880 MUST remain unchanged. Exact same shelf width and geometry, 350px upward translation. Upper shelf empty (game overlays 3 ingredient tubs on each shelf). Preserve ALL other pixels, warm wall texture, left upper light, counter, frame and lower shelf. No text labels ingredients jars props people watermark checkerboard. Smooth painted illustration for Bilinear. Opaque wall interior and transparent exterior as reference.
## 2026-12-10 버튼 라벨 및 눌림 상태 통일

- 도구: Python 3 / Pillow (Jua TTF 조판, Lanczos 축소, RGBA 검수), NumPy (버튼 표면 명도 조정).
- 참조: `../DrinkRoom/LabelEmpty.png`, `../DrinkRoom/EmptyButton.png`, `../../Fonts/Jua-Regular.ttf`, `docs/ART_STYLE.md`. 기준 이미지는 읽기만 했다.
- 공통 제작 지시: 기존 음료 제조실의 굵은 크림 글자와 진한 갈색 외곽선을 그대로 맞춘 투명 UI 라벨. 한국어 문구를 정확하게 조판하고 작은 투명 여백을 남긴다. 버튼은 같은 윤곽을 유지하며 글자 없이 눌린 표면만 표현한다.
- `LabelBlend.png`: 정확한 문구 **갈기**, 135×80 RGBA. Jua 56px, 크림 `#FCF0CA`, 다크 커피 `#380F00` 외곽선 3px을 4배 해상도로 조판했다. 같은 방식으로 조판한 “비우기”를 기준 이미지의 가시 영역(알파 > 128, 160×62)에 맞추는 공통 배율을 두 라벨에 적용했다. 최종 글자 높이 62px, 위아래 9px, 좌우 10px 여백이다.
- `LabelPour.png`: 정확한 문구 **붓기**, 132×80 RGBA. `LabelBlend.png`와 같은 폰트·배율·색·외곽선·여백. “붓기”의 받침 ㅅ을 포함한 철자를 최종 이미지에서 확인했다.
- `ButtonPressed.png`: 440×160 RGBA. `EmptyButton.png`의 캔버스와 알파를 픽셀 단위로 유지했다. 녹색 표면만 약 8.5% 어둡게 하고 위쪽 안쪽에 최대 약 5.5%의 추가 음영을 주었다. 나무·금색 테두리와 빈 버튼 형태를 보존하며 글자·아이콘은 없다.
- 검수: 세 PNG를 직접 열어 한글 철자·외곽선·잘림·투명 여백·버튼 음영을 확인했다. 버튼의 알파는 기준 이미지와 완전히 동일하다. 투명 픽셀 RGB는 0으로 정리했다. 새 `.meta`는 직접 만들지 않으며 Unity 6000.6.4f1에서 임포트해야 한다. 코드·씬·프리팹·다른 폴더는 수정하지 않았다.
