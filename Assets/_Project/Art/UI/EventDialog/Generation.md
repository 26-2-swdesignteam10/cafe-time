# 영업 중 이벤트 대화창 아트

## 2026-12-17

- 도구: 내장 `image_gen` (파일별 개별 생성), Python 3 / Pillow 12.3.0 / NumPy. 이미지 생성 후 Pillow로 크기·공통 외곽·색상·알파를 정리했다. CLI/API 생성은 사용하지 않았다.
- 스타일 참조: `Assets/_Project/Art/UI/Quit/PanelBlank.png`, `Assets/_Project/Art/UI/CafeHud/SpeechPanel.png`, `Assets/_Project/Art/Sprites/Customers/Customer1Portrait.png`~`Customer4Portrait.png`. 네 초상화 모두 직접 열어 확인했다. `evt_now.png`는 기존 배치 확인용으로만 보았다.
- image_gen 입력 참조: Panel은 PanelBlank, 리본·카드는 PanelBlank + Customer1Portrait, NameTag·SpeechBubble·NextArrow는 SpeechPanel + PanelBlank. 초상화는 새로 그리지 않고 원본을 검수 합성에만 사용했다.
- 테마 강조색: 인플루언서 코랄 분홍 `#D76366`, 불만 어두운 빨강 `#802B2B`, 단체 주문 스틸 블루 `#375C76`, 점심 러시 주황 `#C05B1F`, 단골 보라 `#674877`. 공통 재료는 호두나무·크림·황동이다.
- 패널·리본·이름표·말풍선·화살표는 바깥 투명. 카드는 전체 불투명이다. 제목·이름·대사는 이미지에 넣지 않았다.

### 실제 전달 프롬프트

아래는 축약하지 않은 파일별 실제 프롬프트다. 카드만 `transparent_background=false`, 나머지는 `true`로 요청했다.

#### Panel.png — 1200×560

```text
Production Unity sprites for a cozy Korean pixel art cafe game. Crisp stepped pixel outlines; warm walnut, honey gold and cream palette; transparent backgrounds; fully visible edges with padding. Use case: stylized-concept. Create ONE blank event dialogue panel, wide 1200x560 proportions. Reference Quit/PanelBlank.png for walnut and brass style ONLY; REMOVE the green sign entirely. Straight rectangular rich dark walnut frame approximately 36px thick, small brass corner brackets and thin brass inner rule, opaque warm cream paper interior with extremely faint sparse paper texture. No sign, no lettering, no symbols inside, no props. Pixel steps about 3px at intended 1200px width. Frame fills canvas with just 4px transparent outer padding, no large blank margins, no cast shadow beyond canvas. Flat front facing UI, precise parallel sides, entire frame visible.
```

#### RibbonInfluencer.png — 640×112

```text
Production Unity sprites for a cozy Korean pixel art cafe game. Crisp stepped pixel outlines; warm walnut, honey gold and cream palette; transparent backgrounds; fully visible edges with padding. Use case: stylized-concept. Match the supplied cafe references, flat front-facing high quality pixel UI, 2-3 shade blocks, no gradients, no letters, numbers, words or watermark. ONE horizontal title ribbon, intended canvas 640x112. coral pink cloth ribbon, identical classic straight band silhouette with small dovetail folded tails at both ends, thin dark walnut pixel outline and narrow gold edge piping. Icon: a small cream and brass camera icon entirely confined to x70-150, y24-86. Main strip from x160 to590 must be nearly solid coral pink, absolutely blank to receive cream title lettering later. No round badge behind icon. Fill almost entire canvas, 4px padding. Crisp approximately 3px pixel steps at intended size. Transparent outside.
```

#### CardInfluencer.png — 320×400

```text
Production Unity sprites for a cozy Korean pixel art cafe game. Crisp stepped pixel outlines; warm walnut, honey gold and cream palette; transparent backgrounds; fully visible edges with padding. Use case: stylized-concept. Match the supplied cafe references, flat front-facing high quality pixel UI, 2-3 shade blocks, no gradients, no letters, numbers, words or watermark. ONE portrait BACKGROUND card, intended exact proportions 320x400. Opaque rectangular polaroid style frame, uniform cream frame 14px thick with fine walnut and brass edge. Full card image is opaque including its corners. Interior: dusty pink background, small camera upper left, studio lamp upper right, hearts and sparkles across top. Cute restrained miniature environmental storytelling. NO people in foreground, NO portrait, NO lettering. Important objects only in top y14-90 and narrow sides x14-48 or x274-306. Reserve center lower region x50-270 y95-386 for a portrait to be added later; use quiet low contrast flat background there, no important objects. Background should remain soft and subordinate to portrait faces, but clean hard pixel art edges about 3px blocks at 320px size. Straight rectangular frame fills whole image.
```

#### RibbonComplaint.png — 640×112

```text
Production Unity sprites for a cozy Korean pixel art cafe game. Crisp stepped pixel outlines; warm walnut, honey gold and cream palette; transparent backgrounds; fully visible edges with padding. Use case: stylized-concept. Match the supplied cafe references, flat front-facing high quality pixel UI, 2-3 shade blocks, no gradients, no letters, numbers, words or watermark. ONE horizontal title ribbon, intended canvas 640x112. dark muted red cloth ribbon, identical classic straight band silhouette with small dovetail folded tails at both ends, thin dark walnut pixel outline and narrow gold edge piping. Icon: a small cream angry steam puff and lightning icon entirely confined to x70-150, y24-86. Main strip from x160 to590 must be nearly solid dark muted red, absolutely blank to receive cream title lettering later. No round badge behind icon. Fill almost entire canvas, 4px padding. Crisp approximately 3px pixel steps at intended size. Transparent outside.
```

#### CardComplaint.png — 320×400

```text
Production Unity sprites for a cozy Korean pixel art cafe game. Crisp stepped pixel outlines; warm walnut, honey gold and cream palette; transparent backgrounds; fully visible edges with padding. Use case: stylized-concept. Match the supplied cafe references, flat front-facing high quality pixel UI, 2-3 shade blocks, no gradients, no letters, numbers, words or watermark. ONE portrait BACKGROUND card, intended exact proportions 320x400. Opaque rectangular polaroid style frame, uniform cream frame 14px thick with fine walnut and brass edge. Full card image is opaque including its corners. Interior: dusty red background, grumpy little storm cloud upper right and subtle focus rays along upper and side edges. Cute restrained miniature environmental storytelling. NO people in foreground, NO portrait, NO lettering. Important objects only in top y14-90 and narrow sides x14-48 or x274-306. Reserve center lower region x50-270 y95-386 for a portrait to be added later; use quiet low contrast flat background there, no important objects. Background should remain soft and subordinate to portrait faces, but clean hard pixel art edges about 3px blocks at 320px size. Straight rectangular frame fills whole image.
```

#### RibbonGroupOrder.png — 640×112

```text
Production Unity sprites for a cozy Korean pixel art cafe game. Crisp stepped pixel outlines; warm walnut, honey gold and cream palette; transparent backgrounds; fully visible edges with padding. Use case: stylized-concept. Match the supplied cafe references, flat front-facing high quality pixel UI, 2-3 shade blocks, no gradients, no letters, numbers, words or watermark. ONE horizontal title ribbon, intended canvas 640x112. steel blue cloth ribbon, identical classic straight band silhouette with small dovetail folded tails at both ends, thin dark walnut pixel outline and narrow gold edge piping. Icon: a small cream tray carrying several coffee cups icon entirely confined to x70-150, y24-86. Main strip from x160 to590 must be nearly solid steel blue, absolutely blank to receive cream title lettering later. No round badge behind icon. Fill almost entire canvas, 4px padding. Crisp approximately 3px pixel steps at intended size. Transparent outside.
```

#### CardGroupOrder.png — 320×400

```text
Production Unity sprites for a cozy Korean pixel art cafe game. Crisp stepped pixel outlines; warm walnut, honey gold and cream palette; transparent backgrounds; fully visible edges with padding. Use case: stylized-concept. Match the supplied cafe references, flat front-facing high quality pixel UI, 2-3 shade blocks, no gradients, no letters, numbers, words or watermark. ONE portrait BACKGROUND card, intended exact proportions 320x400. Opaque rectangular polaroid style frame, uniform cream frame 14px thick with fine walnut and brass edge. Full card image is opaque including its corners. Interior: low contrast blue office meeting room background, upper window and meeting board with no writing, takeaway cup cartons along side edges. Cute restrained miniature environmental storytelling. NO people in foreground, NO portrait, NO lettering. Important objects only in top y14-90 and narrow sides x14-48 or x274-306. Reserve center lower region x50-270 y95-386 for a portrait to be added later; use quiet low contrast flat background there, no important objects. Background should remain soft and subordinate to portrait faces, but clean hard pixel art edges about 3px blocks at 320px size. Straight rectangular frame fills whole image.
```

#### RibbonLunchRush.png — 640×112

```text
Production Unity sprites for a cozy Korean pixel art cafe game. Crisp stepped pixel outlines; warm walnut, honey gold and cream palette; transparent backgrounds; fully visible edges with padding. Use case: stylized-concept. Match the supplied cafe references, flat front-facing high quality pixel UI, 2-3 shade blocks, no gradients, no letters, numbers, words or watermark. ONE horizontal title ribbon, intended canvas 640x112. warm burnt orange cloth ribbon, identical classic straight band silhouette with small dovetail folded tails at both ends, thin dark walnut pixel outline and narrow gold edge piping. Icon: a small cream and brass clock icon without numbers entirely confined to x70-150, y24-86. Main strip from x160 to590 must be nearly solid warm burnt orange, absolutely blank to receive cream title lettering later. No round badge behind icon. Fill almost entire canvas, 4px padding. Crisp approximately 3px pixel steps at intended size. Transparent outside.
```

#### CardLunchRush.png — 320×400

```text
Production Unity sprites for a cozy Korean pixel art cafe game. Crisp stepped pixel outlines; warm walnut, honey gold and cream palette; transparent backgrounds; fully visible edges with padding. Use case: stylized-concept. Match the supplied cafe references, flat front-facing high quality pixel UI, 2-3 shade blocks, no gradients, no letters, numbers, words or watermark. ONE portrait BACKGROUND card, intended exact proportions 320x400. Opaque rectangular polaroid style frame, uniform cream frame 14px thick with fine walnut and brass edge. Full card image is opaque including its corners. Interior: low contrast apricot orange cafe background, wall clock at top center without numbers, soft flat subdued silhouettes of people queuing along side edges. Cute restrained miniature environmental storytelling. NO people in foreground, NO portrait, NO lettering. Important objects only in top y14-90 and narrow sides x14-48 or x274-306. Reserve center lower region x50-270 y95-386 for a portrait to be added later; use quiet low contrast flat background there, no important objects. Background should remain soft and subordinate to portrait faces, but clean hard pixel art edges about 3px blocks at 320px size. Straight rectangular frame fills whole image.
```

#### RibbonRegularBoss.png — 640×112

```text
Production Unity sprites for a cozy Korean pixel art cafe game. Crisp stepped pixel outlines; warm walnut, honey gold and cream palette; transparent backgrounds; fully visible edges with padding. Use case: stylized-concept. Match the supplied cafe references, flat front-facing high quality pixel UI, 2-3 shade blocks, no gradients, no letters, numbers, words or watermark. ONE horizontal title ribbon, intended canvas 640x112. muted plum purple cloth ribbon, identical classic straight band silhouette with small dovetail folded tails at both ends, thin dark walnut pixel outline and narrow gold edge piping. Icon: a small cream coffee cup with a gold star icon entirely confined to x70-150, y24-86. Main strip from x160 to590 must be nearly solid muted plum purple, absolutely blank to receive cream title lettering later. No round badge behind icon. Fill almost entire canvas, 4px padding. Crisp approximately 3px pixel steps at intended size. Transparent outside.
```

#### CardRegularBoss.png — 320×400

```text
Production Unity sprites for a cozy Korean pixel art cafe game. Crisp stepped pixel outlines; warm walnut, honey gold and cream palette; transparent backgrounds; fully visible edges with padding. Use case: stylized-concept. Match the supplied cafe references, flat front-facing high quality pixel UI, 2-3 shade blocks, no gradients, no letters, numbers, words or watermark. ONE portrait BACKGROUND card, intended exact proportions 320x400. Opaque rectangular polaroid style frame, uniform cream frame 14px thick with fine walnut and brass edge. Full card image is opaque including its corners. Interior: low contrast lavender cozy cafe booth background, warm little pendant in top corner, blank coffee loyalty stamp card with star shapes at top opposite corner. Cute restrained miniature environmental storytelling. NO people in foreground, NO portrait, NO lettering. Important objects only in top y14-90 and narrow sides x14-48 or x274-306. Reserve center lower region x50-270 y95-386 for a portrait to be added later; use quiet low contrast flat background there, no important objects. Background should remain soft and subordinate to portrait faces, but clean hard pixel art edges about 3px blocks at 320px size. Straight rectangular frame fills whole image.
```

#### NameTag.png — 300×56

```text
undefinedONE blank horizontal nameplate intended 300x56, thin brass and dark walnut bevelled rim, flat dark chocolate brown interior, fully blank for cream name lettering later, tiny square brass nail at either end. Rectangular subtly stepped corners. 2px padding transparent outside, fills canvas. No icons.
```

#### SpeechBubble.png — 728×200

```text
undefinedONE dialogue speech bubble intended 728x200, bright ivory flat unpatterned interior, thin warm brown outline 3px thick. Body rectangle from x20 to724 y4 to196, slightly stepped corners. Small LEFT POINTING tail at left edge near y90, extends only 18px to left (x2), triangle about 24px high, aiming at a portrait to left. Keep text area x32-696 y22-178 perfectly flat ivory with no texture or ornaments. Transparent outside, near full canvas, no wood thick frame.
```

#### NextArrow.png — 32×24

```text
undefinedONE tiny downward triangle next-dialogue indicator, intended 32x24, dark warm walnut outline, golden cream fill, crisp stepped pixel silhouette. A simple downward arrowhead, no stem, no decorations, transparent outside, occupy x3-29 y3-21.
```

### 후처리

- 생성 원본의 알파 128 이상을 255, 나머지를 0으로 정리하고, 알파 0인 픽셀의 RGB를 모두 0으로 만들었다. 투명 여백을 자른 뒤 지정 규격에 Nearest로 맞췄다. 패널 여백 3px, 리본 3px, 이름표·말풍선·화살표 2px다.
- 리본 다섯 장은 생성된 RibbonInfluencer의 공통 실루엣·황동선을 공유한다. 테마 색상으로 정리하고, 각자 생성한 아이콘을 x65~158 / y14~90 영역에 분리 합성했다. 제목 영역 x160~582 / y14~87은 단색이다. 생성된 파랑 리본의 중앙 불필요한 투명 흔적도 이 과정에서 제거했다.
- 카드 다섯 장은 생성된 CardInfluencer의 바깥 14px 테두리를 공유한다. 각각의 실내 배경·소품을 유지하고 알파를 전부 255로 만들었다.
- Panel은 간판 없이 크림 종이와 호두나무·황동 틀만 있다. 내부 텍스처는 매우 옅게 유지했다. SpeechBubble의 글자 영역은 무늬 없는 아이보리이며 왼쪽 꼬리는 약 18px다.

### 검수

- 다섯 화면을 Pillow로 합성하고 전부 직접 열어 육안 확인했다: `C:/Users/k9425/AppData/Local/Temp/cafe-theme/evt_Influencer.png`, `evt_Complaint.png`, `evt_GroupOrder.png`, `evt_LunchRush.png`, `evt_RegularBoss.png` (각 1920×1080).
- 배경은 `mOffice.png`를 1920×1080에 맞추고 밝기 30%로 낮췄다. 패널 좌상단은 (360,280), 각 요소는 사용자가 지정한 상대 좌표를 그대로 사용했다. Card → 원본 Portrait 순서로 합성했으며 초상화 아래에 프레임을 추가로 덧씌우지 않았다.
- 제목 Jua 44px 크림, 이름 Jua 28px 크림, 대사 Jua 28px 갈색으로 예시를 올렸다. 제목과 아이콘, 이름과 대사, 버튼 간 겹침이 없고 얼굴·소품이 잘리지 않는다. 머리·옷·표정은 기존 초상화와 동일하다. Customer1의 원본 하단 투명 여백 13px는 카드의 아래 14px 테두리에 맞아 떨어진다. 나머지 인물의 하단은 테두리 앞에 붙는다.
- 다섯 카드 배경은 얼굴보다 대비가 낮으며, 투명 에셋 바깥에 배경 잔여물은 보이지 않았다. 19개 최종 PNG 모두 지정 크기·RGBA·알파 0/255·투명 RGB 0을 검사했다. 카드 알파는 모두 255이며 패널·이름표·말풍선 내부도 불투명이다. 리본과 버튼은 각각 다섯 장의 알파 실루엣이 동일하다.
- 남은 확인: 실제 Unity UI에 신규 에셋을 연결하고 Point 필터·임포트 크기·실제 대사의 줄바꿈을 확인해야 한다. 이 작업은 아트만 만들었으며 코드·씬·프리팹·asset·meta·docs를 수정하지 않았다. Unity에서 새 파일을 임포트하여 meta를 생성해야 한다. 저장소 검사 스크립트·커밋·git 상태 변경 명령은 실행하지 않았다.
