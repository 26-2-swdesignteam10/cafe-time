# 주방 장애물·정찰 드론 생성 기록

- 제작일: 2026-12-16
- 도구: OpenAI 내장 `image_gen.imagegen`(파일별 개별 생성 5회, 드론 프레임 편집 1회), Python 3 / Pillow(최근접 축소·팔레트 정리·알파 정리·프레임 합성·픽셀 검사). CLI/API 생성은 사용하지 않았다.
- 스타일 참조: `../StationIceMaker.png`, `../StationCupShelf.png`, `../Table.png`. 세 파일을 직접 열고 생성 호출의 `referenced_image_paths`로 제공했다. Drone1의 편집 참조는 생성한 Drone0 원화다.
- 기준 문서: 저장소 `AGENTS.md`, `docs/ART_STYLE.md`(5·12장), 상위 `../Generation.md`의 맵 오브젝트 공통 프롬프트·규격. 기존 빈티지 레트로 스타일을 따르며 새 ADR은 없다.
- 용도: 주방 바닥 위의 1칸 장애물 및 전장 구간을 왕복할 드론의 2프레임 이미지. 씬 연결·충돌·이동·재생 코드는 포함하지 않는다.

## 공통 프롬프트

다음 공통 프롬프트에 파일별 지시를 그대로 덧붙였다(Drone1은 아래의 편집 프롬프트만 사용).

```text
Production Unity sprites for a cozy Korean pixel art cafe game. Crisp stepped pixel outlines; warm walnut, honey gold and cream palette; transparent backgrounds; fully visible edges with padding. Use case: stylized-concept. Input images STYLE REFERENCES ONLY: StationIceMaker.png for camera and pixel outline, StationCupShelf.png and Table.png for palette and flat shading. ONE isolated world sprite. Orthographic front-facing top-down 3/4 RPG camera, front face visible, see roughly one third depth of tops, verticals vertical, front horizontal edges horizontal, NOT isometric diamond. Top-left lighting. Dark coffee #380F00 stepped outline 3-4 pixels at final 128px scale. 2-3 discrete flat shade blocks, no blur, gradients, texture noise, dithering or antialiasing. Palette cream #FAEAC2 #FCF0CA #F7DCA5, walnut #90471B #5D2608 #B5652B, honey/brass #B8892E #E3B65A, warm neutral gray and muted olive as subject needs. No text, letters, numbers, logos, labels, scenery, floor, ground shadow or extra props. True transparent RGBA. Complete object, centered horizontally, base at bottom safe padding, minimum 4px final padding. Readable at small size, simple solid silhouette. 
```

## 파일별 프롬프트

### OfficeBoxes.png

```text
OfficeBoxes.png target canvas128x160. A floor obstacle pile of EXACTLY THREE cardboard document archive boxes stacked compactly, two lower boxes and one upper box, with a few blank cream paper sheets poking out from under the upper lid. Warm kraft cardboard, simple folded lid edges and small dark handle slots. No printed markings, no loose papers outside pile. Tall compact pile occupying almost all portrait canvas, clear broad front faces.
```

- 생성 원본: `C:/Users/k9425/.codex/generated_images/01a27e15-348d-7373-a6f0-bfc5e4812704/exec-8d251083-e335-465c-a8cd-51d427c7cd5a.png`.

### Copier.png

```text
Copier.png target128x160. ONE small floor-standing office photocopier, cream and warm gray cabinet, wide dark gray scanner lid on top, small sloped control panel with blank dark screen and a few plain buttons, one side paper output tray holding a few blank cream sheets, two clear front paper drawers and short feet. Compact tall shape with broad flat horizontal front edges, portrait overall silhouette. No desk, stand, writing or cables.
```

- 생성 원본: `C:/Users/k9425/.codex/generated_images/01a27e15-348d-7373-a6f0-bfc5e4812704/exec-cc10aa51-5cc6-4dc6-84c4-aa77fa710734.png`.

### Sandbags.png

```text
Sandbags.png target128x128. ONE tile-wide low sandbag wall, EXACTLY TWO staggered tiers, three plump tan canvas sandbags on lower row and two on upper row. Broad horizontally oriented bags with rounded stepped corners, simple seam and pinched tied ends, warm muted khaki tan and cream, solid stacked wall silhouette. Low sturdy floor obstacle. Clear top surfaces, front edge horizontal; no tall tower, no extra bags, no sand spill, weapons, emblems or ground.
```

- 생성 원본: `C:/Users/k9425/.codex/generated_images/01a27e15-348d-7373-a6f0-bfc5e4812704/exec-cd8f8ca0-cadc-40b8-940d-dea147246e1f.png`.

### AmmoCrate.png

```text
AmmoCrate.png target128x128. ONE closed squat military olive-green wooden ammunition storage crate, sturdy broad rectangular box, clear wooden plank construction, reinforced rim and two vertical wood battens on front, simple small brass latch and side handle. One plain cream diamond geometric marking on front instead of text. Muted olive green #69734B #889064 #454E36, warm wood accents, dark coffee outline. Cute cozy nonthreatening game prop. NO exposed ammunition, weapons, warning symbols, writing or logos. Front is broad and horizontal with top visible, compact one-tile floor obstacle.
```

- 생성 원본: `C:/Users/k9425/.codex/generated_images/01a27e15-348d-7373-a6f0-bfc5e4812704/exec-94cf3213-f5cc-4074-a052-a103d238c6d7.png`.

### Drone0.png

```text
Drone0.png target128x128 frame0 of a 2-frame propeller animation. ONE small cute nonthreatening unarmed reconnaissance quadcopter hovering in air. Rounded warm gray central body with muted military olive top plate, four short diagonal arms, EXACTLY FOUR clearly separate small propellers, one on each corner, compact gray two-blade propellers oriented horizontally in frame0. One tiny red status light on front; small dark round camera lens on lower front. Front-facing orthographic 3/4 RPG view, top visible. Four rotors and body form a compact wide silhouette. NO weapons, face, eyes, antenna, landing platform, motion blur, speed lines, rotor discs, ground, floor or shadow. IMPORTANT final lower quarter y96..127 is COMPLETELY EMPTY transparent, whole drone within x4..123 and y4..95. Same dark coffee stepped outline as references; simple discrete gray/olive shades, no soft lighting.
```

- 생성 원본: `C:/Users/k9425/.codex/generated_images/01a27e15-348d-7373-a6f0-bfc5e4812704/exec-fd22ff3a-11e0-4f0c-8eea-64fe96a214a3.png`.

### Drone1.png

```text
Use case: precise-object-edit. Edit target is the provided Drone0 image. Produce Drone1, second animation frame. Change ONLY the four pairs of gray propeller blades: rotate each horizontal two-blade propeller to a narrow DIAGONAL orientation about45 degrees in its own horizontal rotor plane; still exactly FOUR two-blade rotors, no blur. Keep each hub center exactly fixed. Preserve the entire body, lens, arms, olive top, warm gray colors, tiny red light, outlines, lighting, overall canvas, background transparency and drone position PIXEL-IDENTICAL. Do not redraw or move any non-blade pixels. No additional details. Same cute front-facing orthographic3/4 pixel sprite. Empty lower quarter and no ground shadow.
```

- 생성 원본: `C:/Users/k9425/.codex/generated_images/01a27e15-348d-7373-a6f0-bfc5e4812704/exec-95d5a13f-27b5-47c9-8fcb-51c41d3b148f.png`.

## 최종 크기·배치

1칸=128px. PNG/RGBA, 알파0/255, 투명 픽셀 RGB0. 좌표는 왼쪽 위 원점이며 경계의 right/bottom은 미포함이다. 종횡비를 유지하므로 여백은 사방 **최소4px**이며 낮은 물체는 상단 여백이 더 넓다. 바닥 장애물은 바닥 접점이 캔버스 하단에서4px 위인 아래쪽 가운데 기준이다.

| 파일 | 크기(px) | 불투명 경계(left,top,right,bottom) | 좌/상/우/하 여백(px) |
|---|---|---|---|
| OfficeBoxes.png | 128×160 | (4,6,124,156) | 4/6/4/4 |
| Copier.png | 128×160 | (10,4,117,156) | 10/4/11/4 |
| Sandbags.png | 128×128 | (4,85,124,124) | 4/85/4/4 |
| AmmoCrate.png | 128×128 | (4,40,124,124) | 4/40/4/4 |
| Drone0.png | 128×128 | (4,22,124,96) | 4/22/4/32 |
| Drone1.png | 128×128 | (9,17,118,96) | 9/17/10/32 |

## 후처리

1. 생성 원화의 알파128 이상을 불투명으로 이진화했다. 미세한 반투명 바깥 잡픽셀을 제외하고 실체 경계를 잘랐다.
2. 디더링 없이 고정24색으로 양자화해 계단 외곽선·명암 블록을 정리했다. 팔레트: `#380F00 #5D2608 #90471B #B5652B #C99556 #DEB675 #F7DCA5 #FAEAC2 #FCF0CA #B8892E #E3B65A #454E36 #69734B #889064 #A5AD7A #24262A #606268 #7C838A #A3A9AF #C9CDD1 #A6998B #776B61 #A3261B #E3462F`. 기존 커피·나무·크림·황동에 요청된 국방색·회색·빨간 표시등을 함께 사용한다.
3. 장애물은 실체 경계에 동일 배율의 최근접 보간을 적용했다. 내용 크기: 상자120×150, 복사기107×152, 모래주머니120×39, 탄약 상자120×84. 모두 가로 가운데·하단4px 기준에 배치했다. 복사기 상판 y4~28의 국방색으로 잘못 양자화된 회색 잔무늬와 중간 회색을 `#606268`로 통합해 넓은 명암 면을 정리했다. 하이라이트·실루엣은 보존했다.
4. 드론 편집 원화는 날개 이외에도 미세한 차이가 있어, Drone0 원본 위에 네 프로펠러의 날개 영역만 마스크 합성했다. 중심 허브·축은 Drone0에서 보존했다. 몸체·렌즈·암·빨간 불빛은 동일하다. 공통 원화 경계(76,136,1178,858)를120×79로 최근접 축소하고 두 장 모두(4,17)에 배치했다. 각 프레임을 따로 크롭하거나 재중앙 정렬하지 않았다.
5. 드론 두 장은 하단 y96~127을 완전히 투명하게 비워 부유 공간32px을 확보했다. 그림자·잔상은 없다. 날개 방향에 따른 실루엣 차이로 프레임별 여백이 다르지만 몸체 위치·크기는 같다.
6. 완전 투명 픽셀의 RGB를0으로 정리했다. 원화는 기본 생성 경로에 보존하고, 최종 PNG6장과 이 문서만 저장소에 추가했다.

## 검수·Unity 후속 확인

- 저장본6장 직접 열어 세 상자와 삐져나온 서류, 복사기 종이 트레이, 모래주머니2단, 국방색 상자 무늬, 드론 프로펠러4개와 빨간 불빛을 확인했다. 글자·로고·바닥·외부 그림자가 없다.
- 크기·RGBA·알파0/255·투명 RGB0·사방 최소4px 여백 검사 통과. 드론 하단32px 완전 투명 검사 통과. 두 프레임의 변경은 프로펠러 마스크 내부로만 한정되며 몸체 위치 이동이 없다.
- 사용자 지시에 따라 `check-repo.sh`는 실행하지 않았다. 코드·씬·프리팹·`.asset`·`.meta`는 만들거나 수정하지 않았다. 기존 작업 변경을 보존했으며 커밋·push는 하지 않았다.
- Unity6000.6.4f1에서 새 폴더와 PNG를 임포트하여 `.meta`를 자동 생성한다. Sprite(2D and UI)/Single/Point/PPU128/Bottom Center/Mip Maps 끔/Alpha Is Transparency 켬을 확인한다. 맵 크기·바닥 접점·드론2프레임 재생은 에디터에서 확인해야 한다.

