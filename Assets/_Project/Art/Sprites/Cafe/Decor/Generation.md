# 빈티지 레트로 카페 장식·조명

- 생성 도구: OpenAI 내장 image_gen (파일별 개별 생성·편집). 마무리: Python/Pillow의 최근접 축소, 알파·팔레트 정리, 원본 픽셀 보존 합성. 칠판 한글은 Pillow/Jua 조판.
- 스타일 참조: `Assets/_Project/Art/Title/CafeInterior.png`(색·분위기·덩굴·조명), `Assets/_Project/Art/Sprites/Cafe/StationEspresso.png`(외곽선·시점).
- 사용자 요청의 빈티지 레트로 팔레트를 적용했다. 기존 Cafe 바로 아래 파일, docs, 코드, 씬, 프리팹, .asset, .meta는 수정하지 않았다.
- PNG를 한 장씩 생성·저장·검수한 뒤 다음 파일로 진행했다. 아래 크기는 최종 크기다.

## 공통 프롬프트

Production Unity sprites for a cozy Korean pixel art cafe game. Crisp stepped pixel outlines; warm walnut, honey gold and cream palette; transparent backgrounds; fully visible edges with padding. ONE isolated vintage retro cafe decoration, transparent RGBA, no wall/background/shadow, no text/logos/brands. Reference CafeInterior for mood/colors, StationEspresso for clean stepped 3-4px final outlines. 2-3 FLAT shades, NO blur/gradient, no fine noisy texture. Palette #380F00 outline, walnut #5D2608 #90471B #B5652B, cream #FAEAC2 #FCF0CA #F7DCA5, green #2F5D46 #3E7A5A #5E9B78, burgundy #6E1E24 #8E2E33 #B04A4A, brass #B8892E #E3B65A. Top left light, wall objects front view, other objects orthographic 3/4 RPG, no isometric. 

## 공통 규격·처리

1칸=128px. 벽 장식은 정면, 선반은 3/4 탑다운 RPG 시점, 왼쪽 위 광원. 투명 RGBA PNG, 일반 오브젝트는 사방 최소 4px 투명 여백 및 하단 중앙 배치. 펜던트 줄은 명시된 요구에 따라 상단에 닿고, VineTop은 반복을 위해 좌우 줄기가 경계에 닿는다. 이 두 접점은 여백 규칙의 예외로 처리했다.

생성 원본은 알파 128 기준으로 오브젝트를 분리해 최근접 축소하고 20~24색으로 정리했다. Off와 일반 장식 알파는 0/255이며, On의 후광만 알파 40/65/90을 사용한다. 반투명 안티앨리어싱·블러·연속 그라데이션은 사용하지 않는다. 덩굴 잎은 지정 초록 3색으로 정리했다.

## 파일별 프롬프트·검수

### PendantLampOff.png — 64×224

- 프롬프트: VERY long straight thin black cord starts at top center down to small green enamel dome near bottom; brass bottom rim, dark underside, cream OFF bulb. No ceiling canopy, no emission. Reserve bottom transparent space for future light. Crisp pixel art.
- 정리: 44×202 본체를 x=10, y=0에 배치했다. 상단 줄 접점 외 투명 여백 확보.
- 검수: RGBA 64×224, 알파 0/255. 긴 줄, 초록 법랑 갓, 황동 테두리, 크림 전구, 어두운 안쪽 육안 확인.

### PendantLampOn.png — 64×224

- 프롬프트: Edit exact OFF sprite to ON; preserve exact canvas, cord, green shade, brass rim geometry and positions. Bright yellow bulb and lit underside; short 3 hard stepped translucent yellow glow tiers, alpha 40/65/90. No blur or gradient.
- 정리: 생성본의 발광부를 최종 좌표에 맞춰 정리·합성하고 원본 줄·갓 픽셀을 보존했다. 전구와 갓 안쪽만 밝게 바꿨다.
- 검수: RGBA 64×224, 투명 배경, 알파 0/40/65/90/255. Off/On 불투명 실루엣 차이 0픽셀. y<193 줄·갓 본체 RGBA 차이 0픽셀. 점등본의 짧은 노랑 빛과 여백 육안 확인.

### WallSconceOff.png — 64×96

- 프롬프트: ONE front facing wall sconce: oval brass wall mounting plate, short brass elbow arm, cream frosted bell-shaped glass shade. Switched OFF, no glow, no wall, compact clear silhouette; reserve padding for future halo.
- 검수: RGBA 64×96, 알파 0/255, 사방 최소 10px 투명 여백. 황동 팔·장착판·크림 유리 갓 육안 확인.

### WallSconceOn.png — 64×96

- 프롬프트: Edit exact OFF sprite to ON; preserve brass plate, arm, rim, glass geometry and positions. Bright creamy yellow glass, 3 hard stepped translucent yellow halo tiers, alpha 40/65/90. Keep brass unchanged. No blur or gradient.
- 정리: 생성본에 생긴 부드러운 후광을 제거했다. 원본 유리 마스크의 계단식 확장으로 알파 40/65/90 후광을 정리하고 유리색만 밝게 바꿨다.
- 검수: RGBA 64×96, 투명 배경. Off/On 불투명 실루엣 차이 0픽셀, 유리 외 본체(황동 포함) RGBA 차이 0픽셀. 알파 0/40/65/90/255, 사방 최소 4px 여백. 점등 유리·후광 육안 확인.

### Chalkboard.png — 256×192

- 파일별 프롬프트(공통 프롬프트와 함께 사용): ONE front-facing dark walnut framed chalkboard, board #2B3A33. TOP THIRD MUST BE COMPLETELY EMPTY solid board, no text; Korean heading will be typeset later. BELOW y=70 chalk doodles only: steaming coffee cup in middle, exactly 3 coffee beans, a tiny heart and little stars. Ivory and pale yellow chalk. Wide rectangular wood frame with simple beveled stepped edges. No letters/numbers/prices.
- 내용: 상단 여백이 있는 호두나무 액자 칠판, 아래에 김 나는 잔·원두 3알·별·하트. 상단 문구는 생성하지 않고 Jua로 후조판.
- 검수: RGBA, 지정 크기, 투명 배경, 알파 0/255. 사방 최소 4px 투명 여백.
- 글자 처리: `Assets/_Project/Art/Fonts/Jua-Regular.ttf`, 폰트 크기 33px, 실제 글자 높이 28px. Pillow로 **오늘의 커피**를 조판하고 흰색 #FCF0CA·연노랑 #F7DCA5의 작은 색 차로 분필 질감을 냈다. 텍스트 안티앨리어싱은 임계값으로 정리해 반투명 테두리가 없다.
- 철자 검수: 코드포인트 U+C624 U+B298 U+C758 U+0020 U+CEE4 U+D53C 일치. 최종 PNG에서 **오늘의 커피** 다섯 글자와 띄어쓰기를 육안 확인했다. 김 나는 잔·원두 3알·별·하트 확인. 가격·숫자 없음.

### PosterCoffee.png — 128×176

- 파일별 프롬프트(공통 프롬프트와 함께 사용): ONE front facing retro coffee poster in dark walnut rectangular frame. Cream paper, large steaming ceramic coffee cup centered, coffee beans below, bold burgundy and deep green horizontal graphic bands. ZERO text, letters, numbers or pseudo typography. Simple vintage screenprint design in crisp large pixel blocks.
- 내용: 호두나무 액자, 크림 종이, 큰 커피잔·김·원두, 버건디·초록 띠. 글자 없음.
- 검수: RGBA, 지정 크기, 투명 배경, 알파 0/255. 사방 최소 4px 투명 여백.
- 요청한 구성과 글자·숫자·로고 없음 육안 확인.

### FrameBotanical.png — 96×128

- 파일별 프롬프트(공통 프롬프트와 함께 사용): ONE front facing botanical print, THIN brass rectangular frame, cream paper. Elegant detailed botanical study of ONE branching green leafy stem with few paired leaves in 3 green flat tones, readable pixel silhouette, no text, labels or numbers. No flowers, no pot.
- 내용: 얇은 황동 액자, 크림 바탕, 초록 3톤 잎과 가지 식물 세밀화. 글자 없음.
- 검수: RGBA, 지정 크기, 투명 배경, 알파 0/255. 사방 최소 4px 투명 여백.
- 요청한 구성과 글자·숫자·로고 없음 육안 확인.

### WallClock.png — 96×96

- 파일별 프롬프트(공통 프롬프트와 함께 사용): ONE front facing ROUND vintage wall clock. Thick dark walnut circular stepped pixel rim, cream dial, 12 bold brass hour tick marks with NO NUMERALS. Exactly two dark coffee hands, hour pointing to 10, minute pointing to 2 (10:10). No second hand. Elegant symmetrical round form. No text.
- 내용: 둥근 호두나무 테두리, 크림 문자판, 숫자 없는 12눈금, 시침 10·분침 2 방향(10시 10분).
- 검수: RGBA, 지정 크기, 투명 배경, 알파 0/255. 사방 최소 4px 투명 여백.
- 숫자 없는 12눈금, 시침은 10 방향·분침은 2 방향의 10시 10분, 둥근 호두나무 테두리와 크림 문자판을 육안 확인했다.

### VineTop.png — 256×96

- 파일별 프롬프트(공통 프롬프트와 함께 사용): ONE horizontally tileable hanging vine border, final 256x96. NO molding or wood, ONLY greenery. Main horizontal vine stem connects left/right image boundary at SAME y=14 with identical thickness, straight in last 12px each side. Cascading irregular tendrils below, varying heights, green leaves 2-3 flat tones, a few tiny cream flowers. Fill full width, top/bottom 4px padding. Seamless repeat horizontally, no end caps, no pot.
- 내용: 가로 반복 덩굴, 좌우 같은 높이의 줄기, 아래로 불규칙하게 늘어진 잎, 작은 크림 꽃 몇 개. 목재·화분 없음.
- 검수: RGBA, 지정 크기, 투명 배경, 알파 0/255. 상하 4px 여백, 좌우 줄기 이음부는 경계에 닿음.
- 이음 처리·검수: 최종 좌우 4열을 같은 줄기 단면으로 정리했다. x=0과 x=255의 96개 RGBA 픽셀 차이 **0**. 양 끝 불투명 줄기 높이 y=16~20으로 일치. 잎은 초록 #2F5D46/#3E7A5A/#5E9B78, 아래 길이는 불규칙하며 크림 꽃 몇 개를 확인했다.

### VineHang.png — 128×256

- 파일별 프롬프트(공통 프롬프트와 함께 사용): ONE long vertical hanging vine bunch attached to top of divider (divider NOT visible). Dense thick cluster at top, many green leaves, 3 green shade blocks; loose slender tendrils tapering down toward single thin tip at bottom. Long irregular trailing silhouette. No pot/wood/wall. Final 128x256, 4px transparent padding.
- 내용: 칸막이 위에 걸린 긴 덩굴 다발, 상단 풍성·하단 가늘게, 초록 3톤. 화분·칸막이 본체 없음.
- 검수: RGBA, 지정 크기, 투명 배경, 알파 0/255. 사방 최소 4px 투명 여백.
- 상단이 두껍고 아래로 갈수록 가늘어지는 실루엣, 화분·칸막이 본체 없음, 초록 3톤을 육안 확인했다.

### KitchenShelf.png — 256×96

- 파일별 프롬프트(공통 프롬프트와 함께 사용): ONE walnut kitchen wall shelf with TWO brass brackets, short shallow top seen in orthographic 3/4 RPG perspective. On shelf EXACTLY: TWO clear glass jars (one filled coffee beans, one sugar), ONE small potted green plant, TWO ceramic mugs (cream and deep green). Jars no labels. Everything fits final wide 256x96 canvas. Simple clean big pixel details, no wall, no text, no other shelf tiers.
- 내용: 황동 받침대 2개의 호두나무 선반, 원두·설탕 유리병 각 1개, 작은 화분 1개, 머그 2개. 라벨·글자 없음.
- 검수: RGBA, 지정 크기, 투명 배경, 알파 0/255. 사방 최소 4px 투명 여백.

- 주방 선반 구성 검수: 원두 유리병 1개·설탕 유리병 1개·작은 화분 1개·머그 2개·황동 받침대 2개를 확인했다. 라벨·글자 없음.

## 최종 자동 검사

- PNG 11장 모두 지정 크기와 RGBA 모드 일치, 투명 배경 확인.
- Off 및 일반 장식 알파 0/255, On 알파 0/40/65/90/255 확인.
- 펜던트 상단 접점·VineTop 좌우 이음부를 제외한 사방 4px 여백 검사 통과.
- PendantLamp/WallSconce 각각 Off·On 불투명 픽셀 마스크 차이 0.
- VineTop 좌우 경계 RGBA 차이 0, 3장 가로 반복 미리보기에서 줄기 이음 육안 확인. 미리보기는 검사 후 삭제했다.
- 칠판 한글 Jua 조판·코드포인트·최종 이미지 철자 확인 완료.

## Unity 확인 순서

1. Unity 6000.6.4f1 에디터로 돌아가 Decor 폴더를 임포트한다. 새 PNG·폴더·기록 문서의 .meta는 Unity가 생성하게 한다.
2. PNG는 Sprite (2D and UI), Single, PPU 128, Point (no filter), Mip Maps 끔, Alpha Is Transparency 켬을 확인한다.
3. 기본 Pivot은 Bottom Center로 두고, 걸린 물건의 실제 장착 위치는 상단 중앙 접점을 참고한다. On/Off는 같은 Transform과 Pivot으로 교체해 본체가 움직이지 않는지 확인한다.
4. VineTop을 가로로 연속 배치해 이음과 크기를 확인한다. 씬 연결·배치·임포트 설정 편집은 이번 이미지 작업에 포함하지 않았다.

ADR 추가·변경 없음. 저장소의 동시 작업 변경은 이번 작업에서 편집하지 않았다.

- 주방 선반 구성 검수: 원두 유리병 1개·설탕 유리병 1개·작은 화분 1개·머그 2개·황동 받침대 2개 확인. 라벨·글자 없음.

## 저장소 전체 검사 결과

`bash .github/scripts/check-repo.sh`: **통과 (파일 3161개)**, 종료 코드 0. 12분 이상 걸렸으나 프로세스 중단 전에 정상 종료한 결과를 확인했다. 이 스크립트는 git 추적 파일을 검사하므로 새 에셋의 최종 .meta 검사는 Unity 임포트 후 별도로 필요하다. 새 PNG의 크기·알파·여백·조명 짝·덩굴 이음 검사는 위 개별 검사로 확인했다.


## 2026-12-07 펜던트 1.5배

- 도구: OpenAI 내장 `image_gen.imagegen` (Off/On 개별 편집), PowerShell/.NET System.Drawing (최근접 크기 조정·좌표 고정·팔레트 정리), Python/Pillow (읽기 전용 크기·알파·실루엣·전구 위치 검사).
- 스타일 참조: 기존 PendantLampOff/On의 초록 돔·황동 소켓/테두리·크림 전구 디자인, 1차 Table·Counter·Booth·StationPickup·BarSegment의 재질·외곽선·명암. 생성에는 기존 Off와 Table·Counter를 전달하고, On에는 완성 Off를 전달한다.
- 공통 프롬프트: Production Unity vintage retro cafe pixel sprite, transparent96×224, dark coffee #380F00 stepped outlines, 2–3 flat shade blocks, green #2F5D46 #3E7A5A #5E9B78, brass #B8892E #E3B65A, cream #FAEAC2 #F7DCA5, top-left light. No blur, gradients, dithering, ceiling canopy, text, logos or background. Cord starts at top center; enlarge original shade/socket/bulb to66×68 at x15,y146, bottom y214, leaving10px padding. Shorter cord. Off/On keep exact same geometry.

| 파일 | 크기 | 파일별 프롬프트·처리 | 저장본 검수 |
|---|---|---|---|
| PendantLampOff.png | 96×224 | Enlarge original green enamel dome/brass socket/rim/cream OFF bulb to1.5×; dark inner cavity, no glow. 생성본 갓·소켓·전구를 함께 최근접66×68로 정리해(15,146)에 배치, 줄은 x47~49,y0~147. | RGBA, 알파0/255. 여백 좌/상/우/하15/0/15/10px; 상단 줄 접점은 여백 예외. 갓 전체66×68, 아래 끝 y214. 전구 밝은 면 범위[40,57)×[198,212), 중심(48.5,205), 캔버스 바닥에서19px. 확대된 돔·황동·꺼진 전구 육안 확인. |
| PendantLampOn.png | 96×224 | Lighting-only edit of finished Off; keep every silhouette/cord/socket/green dome/brass rim pixel, warm lit bulb #FFF4CB/#FFE6A4/#F7C767 and lit underside, no external halo. 생성 시안의 발광색만 참고해 완성 Off의 전구·안쪽 픽셀만 치환했다. | RGBA, 알파0/255. 여백15/0/15/10px, Off와 전체 알파 차이0픽셀. RGB 변경 범위[24,73)×[196,212), 그 밖의 본체·줄 차이0. 갓66×68·전구 중심(48.5,205), 바닥에서19px로 Off와 같다. 따뜻한 전구·안쪽 점등 육안 확인. |

### 1.5배 펜던트 최종 검수

- 저장본 두 장 모두96×224 RGBA, 알파0/255. 상단 줄은 y0에서 시작하며 상단 접점 외 여백 좌15/우15/하10px이다.
- 갓·소켓·전구의 전체 배치 상자는[15,81)×[146,214), 즉66×68px. Off/On의 전체 알파 차이0픽셀, 줄·소켓·초록 갓·황동 테두리 위치는 같다.
- 전구 밝은 면의 공용 범위[40,57)×[198,212), 중심(48.5,205). 바닥 y224에서 중심까지 **19px**다. On/Off에서 전구가 이동하지 않는다.
- Off/On RGB 변경 범위는[24,73)×[196,212)이며 이 범위 밖의 픽셀 차이는0. 전구·갓 안쪽의 밝기만 바꿨다. 외부 반투명 후광·블러·그라데이션은 없고 두 장 모두 직접 열어 확인했다.
- 같은 작업의 전체19장 PNG 검사 통과. 바닥 네 변 이음매 차이0, 퇴식구5장 알파 차이0, 진열대8개 지정 영역 불투명·단색·내용 동일 검사는 상위 `Generation.md` 2차 절에 기록했다. 저장소 공통 검사도 통과(3161개), 종료 코드0.
- 이미지 생성 원본은 `C:\Users\k9425\.codex\generated_images\01a24f6e-fcd3-7a21-9a18-03c7a55a17ca\`에 남겼다. 지정 PNG와 두 Generation.md 외 파일은 이 작업에서 수정하지 않았다. ADR 추가·변경 없음.

Unity6000.6.4f1에서 재임포트 후 기존 Bottom Center 기준으로 위치·크기를 확인하고, Off/On 교체 시 줄·갓·전구가 움직이지 않는지와 실제 Point Light 중심 정렬을 Play에서 확인한다. 씬·광원·임포트 .meta 설정은 수정하지 않았으며 Unity 실기 검증은 실행하지 않았다.
