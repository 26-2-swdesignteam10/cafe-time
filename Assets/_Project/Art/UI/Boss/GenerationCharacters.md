# 구간 보스 컷인·Hit 캐릭터 제작 기록

제작일: 2026-12-17

## 도구와 참조

- 생성·인물 유지 편집: OpenAI 내장 image_gen, 모든 호출에 transparent_background=true. API/CLI 생성은 사용하지 않았다.
- 후처리: Python 3 + Pillow + NumPy. 캔버스 크기 정리(최근접 보간), 알파 128 기준 0/255 이진화, 투명 픽셀 RGB (0,0,0).
- 인물 외형 참조: 각 Boss5/Boss10/Boss15의 새 생성 이동 시트(원본은 저장소 밖). 최종 맵 프레임은 ../../Sprites/Bosses/. 기존 손님/직원/주인공의 외형을 복제하지 않았다.
- 상세 도트 밀도 참조: ../../Story/Portraits/Determined.png. 얼굴과 복장은 참조하지 않았다.
- 규격·스타일 문서: docs/ART_STYLE.md. 문서는 읽기만 했다.
- CutIn 초안의 상단·소매 잘림을 확인하여 image_gen 편집으로 화면을 넓히고 전체 실루엣을 복원했다. 이 보정본을 각 Hit의 유일한 인물·복장·구도 입력으로 사용했다.
- 다른 작업의 Generation.md와 UI PNG에는 손대지 않고 이 파일에만 기록한다.

## 실제 파일별 생성·편집 프롬프트

### Boss5CutIn.png

초기 생성 — 입력 1: 해당 보스 이동 시트(인물 외형), 입력 2: Determined.png(화풍만).

```text
Production Unity sprites for a cozy Korean pixel art cafe game. Crisp stepped pixel outlines; warm walnut, honey gold and cream palette; transparent backgrounds; fully visible edges with padding. Use case: illustration-story. ONE transparent fighting-game boss entrance cut-in illustration, portrait aspect 9:10, intended final 900x1000 RGBA. Input 1 ONLY character identity, hair colors and costume from sprite sheet; translate into MATURE ADULT anatomy, realistic imposing adult face, NOT chibi, NOT kawaii. Input 2 ONLY detailed pixel illustration density, carefully stepped outlines, hair strands and fabric folds from story portrait; do not copy heroine. Waist-up upper body, standing on right side of game screen, three-quarter turned toward screen LEFT, eyes looking sharply screen LEFT at the player. Dramatic LOW camera angle, dynamic intimidating pose, heavy graphic shadows and strong RED RIMLIGHT on body edges only. Transparent isolated character, NO background, NO effects outside silhouette, NO text, no logos, no borders. All hair, hat, shoulders, hands and lateral cape edges fully inside canvas with >=35px top and side margin at final size. Torso naturally cropped THROUGH waist at exact canvas bottom, solid torso runs off bottom, NO rounded floating cutout. Keep head large enough to read but ADULT anatomy. Occupy near-full height, silhouette centered around x500. Subject: An original arrogant middle-aged Korean woman, enormous voluminous plum-purple permed hair, large dark sunglasses, leopard print tan fur coat, heavy gold necklace, big gold earrings, red lipstick, luxurious burgundy handbag with NO logo. Unique boss identity, never copy the reference customer's face or clothes. Sunglasses lowered slightly on nose, sharp narrowed eyes visible above sunglasses. Chin lifted with sneering red lips, one hand pinches glasses at temple, other arm holds logo-free handbag.
```

최종 구도 보정 — 입력: 같은 보스의 컷인 초안.

```text
Edit the provided boss cut-in. Keep EXACT same character identity, age, hair, face, outfit, accessories, pose, expression, leftward gaze, detailed pixel illustration and red rimlight. ONLY repair framing: zoom camera OUT so ENTIRE hair/hat and ALL lateral sleeve/cape outlines are visible. Add LARGE TRANSPARENT margins top and both sides, at least 10% canvas each. Reconstruct the complete previously clipped silhouette. Character occupies central 75% width and 85% height. Waist still extends continuously to bottom edge; ONLY bottom torso is cropped, not sides or top. Canvas portrait 9:10, transparent alpha. No backdrop, text, extra symbols or objects. An original arrogant middle-aged Korean woman, enormous voluminous plum-purple permed hair, large dark sunglasses, leopard print tan fur coat, heavy gold necklace, big gold earrings, red lipstick, luxurious burgundy handbag with NO logo. Unique boss identity, never copy the reference customer's face or clothes.
```

### Boss5Hit.png

인물 유지 편집 — 입력: 위 구도 보정이 끝난 Boss5CutIn 원화.

```text
Use case: identity-preserve. Edit THIS boss cut-in into its matching HIT REACTION illustration. Keep exactly SAME person, face anatomy and age, same hair, same complete costume and accessories, SAME portrait canvas and TRANSPARENT background, same scale and almost identical position. Preserve detailed stepped pixel illustration and red rimlight. Only change facial expression to visibly startled and flustered by unexpectedly DELICIOUS coffee: wide open eyes, raised eyebrows, surprised open mouth, two small sweat drops near temple; upper body leans BACK slightly about 5 degrees, head shifts at most 30px, hands tense in surprise while retaining accessories. This is a comedic emotional surprise, NOT physical injury. NO blood, NO new wounds, NO impact, NO drink cup added, NO effects or text. Keep sunglasses lowered and held by same hand, surprised eyes visible ABOVE frames, same handbag and leopard coat. Maintain LARGE transparent top and side margins, complete hair/hat, hands, sleeves and cape. ONLY waist/torso runs through bottom edge, keep bottom anchored with no floating edge. Match the input almost exactly in silhouette size. Subject identity: An original arrogant middle-aged Korean woman, enormous voluminous plum-purple permed hair, large dark sunglasses, leopard print tan fur coat, heavy gold necklace, big gold earrings, red lipstick, luxurious burgundy handbag with NO logo. Unique boss identity, never copy the reference customer's face or clothes.
```

### Boss10CutIn.png

초기 생성 — 입력 1: 해당 보스 이동 시트(인물 외형), 입력 2: Determined.png(화풍만).

```text
Production Unity sprites for a cozy Korean pixel art cafe game. Crisp stepped pixel outlines; warm walnut, honey gold and cream palette; transparent backgrounds; fully visible edges with padding. Use case: illustration-story. ONE transparent fighting-game boss entrance cut-in illustration, portrait aspect 9:10, intended final 900x1000 RGBA. Input 1 ONLY character identity, hair colors and costume from sprite sheet; translate into MATURE ADULT anatomy, realistic imposing adult face, NOT chibi, NOT kawaii. Input 2 ONLY detailed pixel illustration density, carefully stepped outlines, hair strands and fabric folds from story portrait; do not copy heroine. Waist-up upper body, standing on right side of game screen, three-quarter turned toward screen LEFT, eyes looking sharply screen LEFT at the player. Dramatic LOW camera angle, dynamic intimidating pose, heavy graphic shadows and strong RED RIMLIGHT on body edges only. Transparent isolated character, NO background, NO effects outside silhouette, NO text, no logos, no borders. All hair, hat, shoulders, hands and lateral cape edges fully inside canvas with >=35px top and side margin at final size. Torso naturally cropped THROUGH waist at exact canvas bottom, solid torso runs off bottom, NO rounded floating cutout. Keep head large enough to read but ADULT anatomy. Occupy near-full height, silhouette centered around x500. Subject: An original imposing broad heavyset Korean chairman in his 60s, swept-back SILVER hair, dark thick eyebrows, thick dark gray mustache, navy PINSTRIPE THREE-PIECE suit including waistcoat, gold necktie, gold wristwatch, black dress shoes. Boisterous confident but intimidating face. Unique boss identity. Broad barrel chest and thick neck, forceful hearty booming laugh showing teeth, intense narrowing eyes. One hand adjusts gold tie, other hand at waist displaying gold watch.
```

최종 구도 보정 — 입력: 같은 보스의 컷인 초안.

```text
Edit the provided boss cut-in. Keep EXACT same character identity, age, hair, face, outfit, accessories, pose, expression, leftward gaze, detailed pixel illustration and red rimlight. ONLY repair framing: zoom camera OUT so ENTIRE hair/hat and ALL lateral sleeve/cape outlines are visible. Add LARGE TRANSPARENT margins top and both sides, at least 10% canvas each. Reconstruct the complete previously clipped silhouette. Character occupies central 75% width and 85% height. Waist still extends continuously to bottom edge; ONLY bottom torso is cropped, not sides or top. Canvas portrait 9:10, transparent alpha. No backdrop, text, extra symbols or objects. An original imposing broad heavyset Korean chairman in his 60s, swept-back SILVER hair, dark thick eyebrows, thick dark gray mustache, navy PINSTRIPE THREE-PIECE suit including waistcoat, gold necktie, gold wristwatch, black dress shoes. Boisterous confident but intimidating face. Unique boss identity.
```

### Boss10Hit.png

인물 유지 편집 — 입력: 위 구도 보정이 끝난 Boss10CutIn 원화.

```text
Use case: identity-preserve. Edit THIS boss cut-in into its matching HIT REACTION illustration. Keep exactly SAME person, face anatomy and age, same hair, same complete costume and accessories, SAME portrait canvas and TRANSPARENT background, same scale and almost identical position. Preserve detailed stepped pixel illustration and red rimlight. Only change facial expression to visibly startled and flustered by unexpectedly DELICIOUS coffee: wide open eyes, raised eyebrows, surprised open mouth, two small sweat drops near temple; upper body leans BACK slightly about 5 degrees, head shifts at most 30px, hands tense in surprise while retaining accessories. This is a comedic emotional surprise, NOT physical injury. NO blood, NO new wounds, NO impact, NO drink cup added, NO effects or text. Maintain LARGE transparent top and side margins, complete hair/hat, hands, sleeves and cape. ONLY waist/torso runs through bottom edge, keep bottom anchored with no floating edge. Match the input almost exactly in silhouette size. Subject identity: An original imposing broad heavyset Korean chairman in his 60s, swept-back SILVER hair, dark thick eyebrows, thick dark gray mustache, navy PINSTRIPE THREE-PIECE suit including waistcoat, gold necktie, gold wristwatch, black dress shoes. Boisterous confident but intimidating face. Unique boss identity.
```

### Boss15CutIn.png

초기 생성 — 입력 1: 해당 보스 이동 시트(인물 외형), 입력 2: Determined.png(화풍만).

```text
Production Unity sprites for a cozy Korean pixel art cafe game. Crisp stepped pixel outlines; warm walnut, honey gold and cream palette; transparent backgrounds; fully visible edges with padding. Use case: illustration-story. ONE transparent fighting-game boss entrance cut-in illustration, portrait aspect 9:10, intended final 900x1000 RGBA. Input 1 ONLY character identity, hair colors and costume from sprite sheet; translate into MATURE ADULT anatomy, realistic imposing adult face, NOT chibi, NOT kawaii. Input 2 ONLY detailed pixel illustration density, carefully stepped outlines, hair strands and fabric folds from story portrait; do not copy heroine. Waist-up upper body, standing on right side of game screen, three-quarter turned toward screen LEFT, eyes looking sharply screen LEFT at the player. Dramatic LOW camera angle, dynamic intimidating pose, heavy graphic shadows and strong RED RIMLIGHT on body edges only. Transparent isolated character, NO background, NO effects outside silhouette, NO text, no logos, no borders. All hair, hat, shoulders, hands and lateral cape edges fully inside canvas with >=35px top and side margin at final size. Torso naturally cropped THROUGH waist at exact canvas bottom, solid torso runs off bottom, NO rounded floating cutout. Keep head large enough to read but ADULT anatomy. Occupy near-full height, silhouette centered around x500. Subject: An original tall cold military commander, black peaked cap with ONE gold COFFEE BEAN badge, dark olive long military coat, gold epaulettes, red cape, black eyepatch covering anatomical LEFT eye and a healed thin cheek scar below that eye. Black boots. NO weapon, NO real national military or political symbols. Unique boss identity. Mature angular adult commander age around 45, cold piercing visible eye and stern mouth. One gloved hand pulls cape collar, red cape flows within canvas. Cap badge is oval coffee bean with diagonal seam, no other emblems.
```

최종 구도 보정 — 입력: 같은 보스의 컷인 초안.

```text
Edit the provided boss cut-in. Keep EXACT same character identity, age, hair, face, outfit, accessories, pose, expression, leftward gaze, detailed pixel illustration and red rimlight. ONLY repair framing: zoom camera OUT so ENTIRE hair/hat and ALL lateral sleeve/cape outlines are visible. Add LARGE TRANSPARENT margins top and both sides, at least 10% canvas each. Reconstruct the complete previously clipped silhouette. Character occupies central 75% width and 85% height. Waist still extends continuously to bottom edge; ONLY bottom torso is cropped, not sides or top. Canvas portrait 9:10, transparent alpha. No backdrop, text, extra symbols or objects. An original tall cold military commander, black peaked cap with ONE gold COFFEE BEAN badge, dark olive long military coat, gold epaulettes, red cape, black eyepatch covering anatomical LEFT eye and a healed thin cheek scar below that eye. Black boots. NO weapon, NO real national military or political symbols. Unique boss identity.
```

### Boss15Hit.png

인물 유지 편집 — 입력: 위 구도 보정이 끝난 Boss15CutIn 원화.

```text
Use case: identity-preserve. Edit THIS boss cut-in into its matching HIT REACTION illustration. Keep exactly SAME person, face anatomy and age, same hair, same complete costume and accessories, SAME portrait canvas and TRANSPARENT background, same scale and almost identical position. Preserve detailed stepped pixel illustration and red rimlight. Only change facial expression to visibly startled and flustered by unexpectedly DELICIOUS coffee: wide open eyes, raised eyebrows, surprised open mouth, two small sweat drops near temple; upper body leans BACK slightly about 5 degrees, head shifts at most 30px, hands tense in surprise while retaining accessories. This is a comedic emotional surprise, NOT physical injury. NO blood, NO new wounds, NO impact, NO drink cup added, NO effects or text. Keep existing OLD HEALED cheek scar and black eyepatch unchanged; visible eye opens wide. Keep original peaked cap coffee bean badge. Maintain LARGE transparent top and side margins, complete hair/hat, hands, sleeves and cape. ONLY waist/torso runs through bottom edge, keep bottom anchored with no floating edge. Match the input almost exactly in silhouette size. Subject identity: An original tall cold military commander, black peaked cap with ONE gold COFFEE BEAN badge, dark olive long military coat, gold epaulettes, red cape, black eyepatch covering anatomical LEFT eye and a healed thin cheek scar below that eye. Black boots. NO weapon, NO real national military or political symbols. Unique boss identity.
```

## 파일별 검수

| 파일 | 크기(px) | 불투명 경계 (왼쪽, 위, 오른쪽 제외, 아래 제외) |
|---|---|---|
| `Boss5CutIn.png` | 900×1000 | (77, 101, 837, 1000) |
| `Boss5Hit.png` | 900×1000 | (74, 99, 864, 1000) |
| `Boss10CutIn.png` | 900×1000 | (77, 91, 838, 1000) |
| `Boss10Hit.png` | 900×1000 | (62, 89, 861, 1000) |
| `Boss15CutIn.png` | 900×1000 | (45, 110, 846, 1000) |
| `Boss15Hit.png` | 900×1000 | (34, 109, 858, 1000) |

## 육안 검수와 남은 확인

- 원화 생성 결과를 개별 확인하고, 최종 PNG 6장을 밝은 중성 배경에 올려 인물별 CutIn/Hit를 나란히 열어 재검수했다.
- Boss5: 동일한 자주색 부풀린 파마, 내려 쓴 선글라스, 날카로운 눈, 호피 퍼 코트, 금목걸이·귀걸이, 빨간 입술, 로고 없는 버건디 핸드백이다.
- Boss10: 동일한 뒤로 넘긴 은발, 짙은 눈썹과 콧수염, 풍채 큰 체형, 남색 핀스트라이프 쓰리피스, 금 넥타이·금시계다.
- Boss15: 동일한 커피콩 금장 정모, 안대·기존 흉터, 짙은 올리브 롱코트 군복, 금 견장, 붉은 망토다. 무기와 실제 국가·군대·정치 상징은 없다.
- 세 쌍 모두 성인 비율의 세부 도트 일러스트다. 낮은 각도·왼쪽을 향한 구도·강한 명암·붉은 림라이트를 유지한다. Hit는 땀방울과 눈·입의 놀란 표정, 약간 뒤로 젖힌 자세이며 새 상처나 피는 없다.
- 짝별 실루엣 크기와 화면 위치가 가깝다. 반응 자세에 따른 소폭 차이는 의도된 것이며 머리·소매·망토의 위/좌우 잘림이나 배경 잔여물은 발견하지 못했다. 아래쪽은 캔버스 바닥에서 잘린다.
- 이미지에 글자·워터마크·브랜드 로고를 넣지 않았다. 원본·임시 시트·검수용 JPEG/PNG는 저장소에 추가하지 않았다.
- 수치 검사: 6장 모두 900×1000 RGBA, 알파 {0,255}, 투명 RGB 0, 위/좌우 여백 및 바닥 y=999 접촉 확인.
- 남은 확인: Unity 6000.6.4f1에서 임포트한 뒤 Point 필터와 실제 UI 배치에서 CutIn/Hit 교체를 확인해야 한다. .meta·코드·씬·프리팹·.asset·docs/ 수정 및 커밋은 하지 않았다.
