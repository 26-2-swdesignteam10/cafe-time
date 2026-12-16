# 구간 보스 캐릭터 제작 기록

제작일: 2026-12-17

## 도구·참조

- 생성: OpenAI 내장 image_gen. API/CLI 생성은 사용하지 않았다.
- 후처리: Python 3, Pillow, NumPy. 원본과 임시 검수 이미지는 저장소 밖 임시 폴더 및 내장 도구의 generated_images에 있다.
- 스타일·포즈 참조: ../Customers/Customer1SourceSheet.png, ../Customers/Customer1Portrait.png. Customer1Down/Sit/SitLeft의 알파 경계도 측정했다.
- 제작 방식: ../Customers/Generation.md, ../Staff/Generation.md. 기존 인물은 구도와 비율만 참조하며 외형을 재사용하지 않았다.
- 적용 규격: docs/ART_STYLE.md. 이 작업에서는 docs/와 ADR을 수정하지 않았다.

## 분리·정규화

- 생성 시트는 3열×4행. 1행 Down 3장, 2행 Up 3장, 3행 Left 3장, 4행 정면 앉기·측면 앉기·빈 칸이다.
- 셀을 분리하고 알파 128 이상을 255, 나머지를 0으로 정리했다. 투명 RGB는 (0,0,0)이다.
- 불투명 경계를 최근접 보간으로 높이 180px(정면 앉기 166px), 최대 폭 116px에 맞추고 가로 중앙에 배치했다. 발바닥 마지막 픽셀 y=187. 서기·걷기·측면 앉기 머리 위 y=8, 정면 앉기 y=22로 Customer1과 맞췄다.
- 같은 방향 걷기 프레임의 상단 88행은 서기 프레임으로 고정했다. 팔과 다리의 생성된 서로 다른 걸음을 유지했다.
- 생성된 측면 앉기는 오른쪽 방향이므로 좌우 반전하여 SitLeft를 만들었다. 사령관 SitLeft 상단 88행은 Left와 같게 맞춰 생성본에서 누락된 안대와 흉터를 복원했다.
- Right/Right1/Right2는 각각 Left/Left1/Left2의 RGBA 전체 좌우 반전이다. SitRight도 SitLeft의 정확한 반전이다. 요청한 미러 규칙에 따라 안대·시계·가방 등 비대칭 요소도 함께 반전된다.
- Portrait는 머리·어깨를 모두 포함한 버스트를 종횡비 유지·최근접 보간으로 320×320, 위 y=15·아래 경계 y=307 내에 정규화했다.
- 원본 시트 및 검수용 시트는 저장소에 저장하지 않았다.

## 실제 생성 프롬프트

### Boss5 이동·앉기 원화

아래 프롬프트가 `Boss5Down.png`, `Boss5Down1.png`, `Boss5Down2.png`, `Boss5Up.png`, `Boss5Up1.png`, `Boss5Up2.png`, `Boss5Left.png`, `Boss5Left1.png`, `Boss5Left2.png`, `Boss5Right.png`, `Boss5Right1.png`, `Boss5Right2.png`, `Boss5Sit.png`, `Boss5SitLeft.png`, `Boss5SitRight.png` 전체의 원화에 적용된다. 프레임별 분리·미러·머리 고정은 위 후처리 절을 따른다.

```text
Production Unity sprites for a cozy Korean pixel art cafe game. Crisp stepped pixel outlines; warm walnut, honey gold and cream palette; transparent backgrounds; fully visible edges with padding. Use case: stylized-concept. Create one production sprite animation sheet, EXACT 3 columns x4 rows, equal cells, portrait canvas aspect 1:2. Reference Customer1SourceSheet supplies ONLY style, head/body ratio and pose layout, NOT identity. Heads about 45% of standing height. Thick dark coffee stepped outlines and 2-3 flat shade blocks, upper-left lighting. Row 1 DOWN: front idle, walk left foot forward, walk right foot forward. Row 2 UP: back idle, back walk left foot forward, back walk right foot forward. Row 3 LEFT: strict screen-left profile idle, left walk stride A, left walk opposite stride B. Row 4: front SEATED on invisible chair, LEFT-facing seated profile, final cell EMPTY. Seated knees bent 90 degrees, hands on lap, NO furniture. Same head scale and torso proportions across all poses. Feet never cropped. Target each cell 128x192, crown y8 shoes y187, front seated crown y22, profile seated crown y8 with bent legs. Wide shoulders but full silhouette within each cell, generous transparent gutters, no text, no grid lines, no shadows, no background. Sunglasses stay covering eyes in ALL map frames. Subject: An original arrogant middle-aged Korean woman, enormous voluminous plum-purple permed hair, large dark sunglasses, leopard print tan fur coat, heavy gold necklace, big gold earrings, red lipstick, luxurious burgundy handbag with NO logo. Unique boss identity, never copy the reference customer's face or clothes.
```

### Boss5Portrait.png

```text
Production Unity sprites for a cozy Korean pixel art cafe game. Crisp stepped pixel outlines; warm walnut, honey gold and cream palette; transparent backgrounds; fully visible edges with padding. Use case: stylized-concept. ONE square transparent 320x320 target game portrait, head shoulders and upper chest bust, generous transparent top and side padding, entire hair and both shoulders visible. Reference 1 is ONLY character identity from the animation sheet. Reference 2 Customer1Portrait is ONLY bust framing, large-head proportions, crisp chunky stepped pixel clusters and dark coffee outline. Same boss hair, face and clothes as reference 1; NOT the customer. No floor, backdrop, shadow, text, logo or UI. Subject: An original arrogant middle-aged Korean woman, enormous voluminous plum-purple permed hair, large dark sunglasses, leopard print tan fur coat, heavy gold necklace, big gold earrings, red lipstick, luxurious burgundy handbag with NO logo. Unique boss identity, never copy the reference customer's face or clothes. Sunglasses fully cover eyes.
```

### Boss10 이동·앉기 원화

아래 프롬프트가 `Boss10Down.png`, `Boss10Down1.png`, `Boss10Down2.png`, `Boss10Up.png`, `Boss10Up1.png`, `Boss10Up2.png`, `Boss10Left.png`, `Boss10Left1.png`, `Boss10Left2.png`, `Boss10Right.png`, `Boss10Right1.png`, `Boss10Right2.png`, `Boss10Sit.png`, `Boss10SitLeft.png`, `Boss10SitRight.png` 전체의 원화에 적용된다. 프레임별 분리·미러·머리 고정은 위 후처리 절을 따른다.

```text
Production Unity sprites for a cozy Korean pixel art cafe game. Crisp stepped pixel outlines; warm walnut, honey gold and cream palette; transparent backgrounds; fully visible edges with padding. Use case: stylized-concept. Create one production sprite animation sheet, EXACT 3 columns x4 rows, equal cells, portrait canvas aspect 1:2. Reference Customer1SourceSheet supplies ONLY style, head/body ratio and pose layout, NOT identity. Heads about 45% of standing height. Thick dark coffee stepped outlines and 2-3 flat shade blocks, upper-left lighting. Row 1 DOWN: front idle, walk left foot forward, walk right foot forward. Row 2 UP: back idle, back walk left foot forward, back walk right foot forward. Row 3 LEFT: strict screen-left profile idle, left walk stride A, left walk opposite stride B. Row 4: front SEATED on invisible chair, LEFT-facing seated profile, final cell EMPTY. Seated knees bent 90 degrees, hands on lap, NO furniture. Same head scale and torso proportions across all poses. Feet never cropped. Target each cell 128x192, crown y8 shoes y187, front seated crown y22, profile seated crown y8 with bent legs. Wide shoulders but full silhouette within each cell, generous transparent gutters, no text, no grid lines, no shadows, no background. Subject: An original imposing broad heavyset Korean chairman in his 60s, swept-back SILVER hair, dark thick eyebrows, thick dark gray mustache, navy PINSTRIPE THREE-PIECE suit including waistcoat, gold necktie, gold wristwatch, black dress shoes. Boisterous confident but intimidating face. Unique boss identity.
```

### Boss10Portrait.png

```text
Production Unity sprites for a cozy Korean pixel art cafe game. Crisp stepped pixel outlines; warm walnut, honey gold and cream palette; transparent backgrounds; fully visible edges with padding. Use case: stylized-concept. ONE square transparent 320x320 target game portrait, head shoulders and upper chest bust, generous transparent top and side padding, entire hair and both shoulders visible. Reference 1 is ONLY character identity from the animation sheet. Reference 2 Customer1Portrait is ONLY bust framing, large-head proportions, crisp chunky stepped pixel clusters and dark coffee outline. Same boss hair, face and clothes as reference 1; NOT the customer. No floor, backdrop, shadow, text, logo or UI. Subject: An original imposing broad heavyset Korean chairman in his 60s, swept-back SILVER hair, dark thick eyebrows, thick dark gray mustache, navy PINSTRIPE THREE-PIECE suit including waistcoat, gold necktie, gold wristwatch, black dress shoes. Boisterous confident but intimidating face. Unique boss identity.
```

### Boss15 이동·앉기 원화

아래 프롬프트가 `Boss15Down.png`, `Boss15Down1.png`, `Boss15Down2.png`, `Boss15Up.png`, `Boss15Up1.png`, `Boss15Up2.png`, `Boss15Left.png`, `Boss15Left1.png`, `Boss15Left2.png`, `Boss15Right.png`, `Boss15Right1.png`, `Boss15Right2.png`, `Boss15Sit.png`, `Boss15SitLeft.png`, `Boss15SitRight.png` 전체의 원화에 적용된다. 프레임별 분리·미러·머리 고정은 위 후처리 절을 따른다.

```text
Production Unity sprites for a cozy Korean pixel art cafe game. Crisp stepped pixel outlines; warm walnut, honey gold and cream palette; transparent backgrounds; fully visible edges with padding. Use case: stylized-concept. Create one production sprite animation sheet, EXACT 3 columns x4 rows, equal cells, portrait canvas aspect 1:2. Reference Customer1SourceSheet supplies ONLY style, head/body ratio and pose layout, NOT identity. Heads about 45% of standing height. Thick dark coffee stepped outlines and 2-3 flat shade blocks, upper-left lighting. Row 1 DOWN: front idle, walk left foot forward, walk right foot forward. Row 2 UP: back idle, back walk left foot forward, back walk right foot forward. Row 3 LEFT: strict screen-left profile idle, left walk stride A, left walk opposite stride B. Row 4: front SEATED on invisible chair, LEFT-facing seated profile, final cell EMPTY. Seated knees bent 90 degrees, hands on lap, NO furniture. Same head scale and torso proportions across all poses. Feet never cropped. Target each cell 128x192, crown y8 shoes y187, front seated crown y22, profile seated crown y8 with bent legs. Wide shoulders but full silhouette within each cell, generous transparent gutters, no text, no grid lines, no shadows, no background. Subject: An original tall cold military commander, black peaked cap with ONE gold COFFEE BEAN badge, dark olive long military coat, gold epaulettes, red cape, black eyepatch covering anatomical LEFT eye and a healed thin cheek scar below that eye. Black boots. NO weapon, NO real national military or political symbols. Unique boss identity.
```

### Boss15Portrait.png

```text
Production Unity sprites for a cozy Korean pixel art cafe game. Crisp stepped pixel outlines; warm walnut, honey gold and cream palette; transparent backgrounds; fully visible edges with padding. Use case: stylized-concept. ONE square transparent 320x320 target game portrait, head shoulders and upper chest bust, generous transparent top and side padding, entire hair and both shoulders visible. Reference 1 is ONLY character identity from the animation sheet. Reference 2 Customer1Portrait is ONLY bust framing, large-head proportions, crisp chunky stepped pixel clusters and dark coffee outline. Same boss hair, face and clothes as reference 1; NOT the customer. No floor, backdrop, shadow, text, logo or UI. Subject: An original tall cold military commander, black peaked cap with ONE gold COFFEE BEAN badge, dark olive long military coat, gold epaulettes, red cape, black eyepatch covering anatomical LEFT eye and a healed thin cheek scar below that eye. Black boots. NO weapon, NO real national military or political symbols. Unique boss identity.
```

## 파일별 검수

| 파일 | 크기 | 알파 경계 (왼쪽, 위, 오른쪽 제외, 아래 제외) |
|---|---|---|
| `Boss5Down.png` | 128×192 | (12, 8, 116, 188) |
| `Boss5Down1.png` | 128×192 | (12, 8, 116, 188) |
| `Boss5Down2.png` | 128×192 | (12, 8, 116, 188) |
| `Boss5Up.png` | 128×192 | (12, 8, 115, 188) |
| `Boss5Up1.png` | 128×192 | (12, 8, 115, 188) |
| `Boss5Up2.png` | 128×192 | (12, 8, 115, 188) |
| `Boss5Left.png` | 128×192 | (14, 8, 113, 188) |
| `Boss5Left1.png` | 128×192 | (12, 8, 113, 188) |
| `Boss5Left2.png` | 128×192 | (11, 8, 113, 188) |
| `Boss5Right.png` | 128×192 | (15, 8, 114, 188) |
| `Boss5Right1.png` | 128×192 | (15, 8, 116, 188) |
| `Boss5Right2.png` | 128×192 | (15, 8, 117, 188) |
| `Boss5Sit.png` | 128×192 | (14, 22, 113, 188) |
| `Boss5SitLeft.png` | 128×192 | (9, 8, 118, 188) |
| `Boss5SitRight.png` | 128×192 | (10, 8, 119, 188) |
| `Boss5Portrait.png` | 320×320 | (34, 15, 286, 307) |
| `Boss10Down.png` | 128×192 | (13, 8, 114, 188) |
| `Boss10Down1.png` | 128×192 | (13, 8, 114, 188) |
| `Boss10Down2.png` | 128×192 | (14, 8, 114, 188) |
| `Boss10Up.png` | 128×192 | (14, 8, 114, 188) |
| `Boss10Up1.png` | 128×192 | (17, 8, 111, 188) |
| `Boss10Up2.png` | 128×192 | (15, 8, 113, 188) |
| `Boss10Left.png` | 128×192 | (22, 8, 106, 188) |
| `Boss10Left1.png` | 128×192 | (11, 8, 117, 188) |
| `Boss10Left2.png` | 128×192 | (10, 8, 118, 188) |
| `Boss10Right.png` | 128×192 | (22, 8, 106, 188) |
| `Boss10Right1.png` | 128×192 | (11, 8, 117, 188) |
| `Boss10Right2.png` | 128×192 | (10, 8, 118, 188) |
| `Boss10Sit.png` | 128×192 | (16, 22, 112, 188) |
| `Boss10SitLeft.png` | 128×192 | (7, 8, 120, 188) |
| `Boss10SitRight.png` | 128×192 | (8, 8, 121, 188) |
| `Boss10Portrait.png` | 320×320 | (17, 15, 302, 307) |
| `Boss15Down.png` | 128×192 | (18, 8, 110, 188) |
| `Boss15Down1.png` | 128×192 | (16, 8, 111, 188) |
| `Boss15Down2.png` | 128×192 | (18, 8, 110, 188) |
| `Boss15Up.png` | 128×192 | (17, 8, 111, 188) |
| `Boss15Up1.png` | 128×192 | (23, 8, 105, 188) |
| `Boss15Up2.png` | 128×192 | (23, 8, 105, 188) |
| `Boss15Left.png` | 128×192 | (19, 8, 108, 188) |
| `Boss15Left1.png` | 128×192 | (12, 8, 116, 188) |
| `Boss15Left2.png` | 128×192 | (12, 8, 115, 188) |
| `Boss15Right.png` | 128×192 | (20, 8, 109, 188) |
| `Boss15Right1.png` | 128×192 | (12, 8, 116, 188) |
| `Boss15Right2.png` | 128×192 | (13, 8, 116, 188) |
| `Boss15Sit.png` | 128×192 | (19, 22, 109, 188) |
| `Boss15SitLeft.png` | 128×192 | (14, 8, 108, 188) |
| `Boss15SitRight.png` | 128×192 | (20, 8, 114, 188) |
| `Boss15Portrait.png` | 320×320 | (54, 15, 265, 307) |

## 육안 검수 결과

- 세 보스의 전체 16장씩을 밝은 중성 배경의 접촉 시트로 열어 확인했다. 머리·옷·장신구가 인물별로 일관되고 일반 손님/직원의 외형과 구분된다.
- 보라 파마·선글라스·호피 코트·금 장신구·가방, 은발·콧수염·핀스트라이프 정장·금 넥타이·시계, 커피콩 정모·안대·흉터·견장·붉은 망토를 확인했다.
- 사령관 측면 앉기는 서기와 나란히 2배 확대하여 안대 복원 및 목 연결을 재검수했다.
- 머리·발·가방·망토의 잘림과 배경 잔여물은 발견하지 못했다. 글자·로고·무기·실제 국가/군대/정치 상징은 없다.
- 수치 검사: 45장 128×192, 초상화 3장 320×320, RGBA, 알파 0/255, 투명 RGB 0, 좌우 미러 일치.
- 남은 확인: Unity 6000.6.4f1에서 임포트하여 Point 필터·PPU 128·아래쪽 중앙 피벗 및 실제 걷기 재생/의자 정렬을 확인한다. 이 작업은 에디터를 실행하거나 .meta를 만들지 않았다.
