# Battle 손님 테마 복장 생성 기록

제작일: 2026-12-17

## 도구·참조

- 생성: OpenAI 내장 `image_gen`, 인물별 시트 1회·초상화 1회, 총 8회. API/CLI 미사용.
- 정리: Python 3, Pillow, NumPy. 임시 스크립트·검증 기록은 저장소 밖 `C:/Users/k9425/AppData/Local/Temp/cafe-theme/`에 보관했다.
- 각 인물의 생성 입력: `../Customers/CustomerNSourceSheet.png`와 `../Customers/CustomerNPortrait.png`. 시트 호출은 시트→초상화 순서, 초상화 호출은 초상화→시트 순서다. N은 해당 손님 번호(1~4).
- 최종 정렬·얼굴 보존 참조: 같은 이름의 `../Customers/CustomerN*.png`.
- 제작 기준: `docs/ART_STYLE.md`, `../Customers/Generation.md`, `../Bosses/Generation.md`의 분리·정규화 절. 기존 파일과 docs, 코드, 씬, 프리팹, .asset, .meta는 수정하지 않았다. ADR 변경 없음.

## 분리·정규화

- 시트 3열×4행을 분리했다. Down/Up/Left의 서기·걷기1·걷기2, 정면 앉기, 오른쪽 앉기를 사용한다. 빈 칸은 폐기한다. 생성 원본 시트는 이 폴더에 저장하지 않는다.
- 각 셀의 불투명 영역을 최근접 보간으로 원본 개별 파일의 bbox에 맞춰 배치했다. 캔버스, 머리 위 y, 가로 경계, 바닥선을 파일별 원본과 비교했다.
- Customer1~3 동작 프레임의 위 90행은 해당 원본으로 복원하여 얼굴·머리를 보존했다. 정면 앉기는 생성본 머리·몸 비율 차이 때문에 몸통을 별도로 맞추고 원본 상단을 Customer1 106행, Customer2 112행, Customer3 104행까지 복원했다.
- Customer4는 헤드셋이 머리 영역에 추가되므로 생성 편집본을 사용했다. 정면 앉기는 원본 상단 110행과 생성본의 헤드셋 색 영역을 합성했다. 안경·밤색 곱슬머리·나이·체형을 원본과 육안 비교했다.
- 같은 방향 걷기1·2의 위 90행은 테마 서기 프레임의 동일 픽셀로 고정했다. 걷는 팔다리의 순서는 원본 시트의 순서를 유지했다. 재생 순서: 1·서기·2·서기.
- Right/Right1/Right2는 대응 Left의 RGBA 전체 반전이며 SitLeft는 SitRight의 전체 반전이다. 비대칭 장비도 함께 반전된다.
- 초상화는 원본 bbox로 최근접 정규화했다. Customer1~3의 위 210행은 원본으로 복원했고, Customer4는 헤드셋을 포함한 편집본을 유지했다.
- 모든 PNG는 RGBA, 알파 128 이상을 255·그 외는 0으로 이진화했다. 투명 픽셀의 RGB는 (0,0,0)이다.

## 파일별 실제 생성 프롬프트

아래 시트 프롬프트는 각 번호의 15개 동작 PNG에 공통으로 적용된다. 개별 파일과 셀의 대응은 다음과 같다.

| 파일 접미사 | 원화 셀 / 후처리 |
|---|---|
| Down, Down1, Down2 | 1행 1~3열 |
| Up, Up1, Up2 | 2행 1~3열 |
| Left, Left1, Left2 | 3행 1~3열 |
| Right, Right1, Right2 | 대응 Left의 전체 반전 |
| Sit | 4행 1열, 원본 얼굴 및 몸통 높이 보정 |
| SitRight | 4행 2열 |
| SitLeft | SitRight의 전체 반전 |
| Portrait | 해당 번호의 별도 초상화 프롬프트 |

### Customer1 동작 15장

대상 파일: `Customer1Down.png`, `Customer1Down1.png`, `Customer1Down2.png`, `Customer1Up.png`, `Customer1Up1.png`, `Customer1Up2.png`, `Customer1Left.png`, `Customer1Left1.png`, `Customer1Left2.png`, `Customer1Right.png`, `Customer1Right1.png`, `Customer1Right2.png`, `Customer1Sit.png`, `Customer1SitLeft.png`, `Customer1SitRight.png`

```text
Production Unity sprites for a cozy Korean pixel art cafe game. Crisp stepped pixel outlines; warm walnut, honey gold and cream palette; transparent backgrounds; fully visible edges with padding. Use case: identity-preserve. Edit reference 1 sprite sheet ONLY CLOTHING. Reference 2 portrait locks identity. Preserve EXACT same person, face, hair shape/color, age, body build, head size, every pose and cell layout. EXACT 3 columns x 4 rows, same as input: row1 front idle/walkA/walkB; row2 back idle/walkA/walkB; row3 LEFT idle/walkA/walkB; row4 front seated, RIGHT seated, EMPTY. All full figures with generous transparent gutters, no furniture or ground shadows. Cute toy-soldier field costume, peaceful and friendly. No helmets, hats, weapons, text, logos, actual national or military insignia, red crosses or medical emblems. Keep hair fully visible. 2-3 flat shades, stepped pixel edges. Change only outfit to: olive combat jacket and olive trousers, simple brown boots, brown canteen strap hanging around neck with a small olive canteen on chest. Keep neat black swept hair and friendly man's face.
```

### Customer1Portrait.png

```text
Production Unity sprites for a cozy Korean pixel art cafe game. Crisp stepped pixel outlines; warm walnut, honey gold and cream palette; transparent backgrounds; fully visible edges with padding. Use case: identity-preserve. Edit reference 1 portrait ONLY clothing. Keep EXACT same face, eyes, expression, hair shape/color, age, earrings/glasses, head position and size, silhouette of shoulders, bust crop and all margins. Reference 2 sheet is the SAME person's identity. Transparent background, chunky pixel art exactly matching portrait reference, 2-3 flat shade blocks, no antialiasing. No text, logos, weapons, helmets, hats, actual military/national insignia, crosses or medical emblems. Cute peaceful toy-soldier field outfit: olive field jacket with utility pockets, brown canteen strap hanging around neck and small olive canteen on chest.
```

### Customer2 동작 15장

대상 파일: `Customer2Down.png`, `Customer2Down1.png`, `Customer2Down2.png`, `Customer2Up.png`, `Customer2Up1.png`, `Customer2Up2.png`, `Customer2Left.png`, `Customer2Left1.png`, `Customer2Left2.png`, `Customer2Right.png`, `Customer2Right1.png`, `Customer2Right2.png`, `Customer2Sit.png`, `Customer2SitLeft.png`, `Customer2SitRight.png`

```text
Production Unity sprites for a cozy Korean pixel art cafe game. Crisp stepped pixel outlines; warm walnut, honey gold and cream palette; transparent backgrounds; fully visible edges with padding. Use case: identity-preserve. Edit reference 1 sprite sheet ONLY CLOTHING. Reference 2 portrait locks identity. Preserve EXACT same person, face, hair shape/color, age, body build, head size, every pose and cell layout. EXACT 3 columns x 4 rows, same as input: row1 front idle/walkA/walkB; row2 back idle/walkA/walkB; row3 LEFT idle/walkA/walkB; row4 front seated, RIGHT seated, EMPTY. All full figures with generous transparent gutters, no furniture or ground shadows. Cute toy-soldier field costume, peaceful and friendly. No helmets, hats, weapons, text, logos, actual national or military insignia, red crosses or medical emblems. Keep hair fully visible. 2-3 flat shades, stepped pixel edges. Change only outfit to: khaki combat jacket and khaki trousers, yellow scarf around neck, brown backpack with straps, simple brown boots. Keep the exact young woman and high chestnut ponytail with yellow hair tie.
```

### Customer2Portrait.png

```text
Production Unity sprites for a cozy Korean pixel art cafe game. Crisp stepped pixel outlines; warm walnut, honey gold and cream palette; transparent backgrounds; fully visible edges with padding. Use case: identity-preserve. Edit reference 1 portrait ONLY clothing. Keep EXACT same face, eyes, expression, hair shape/color, age, earrings/glasses, head position and size, silhouette of shoulders, bust crop and all margins. Reference 2 sheet is the SAME person's identity. Transparent background, chunky pixel art exactly matching portrait reference, 2-3 flat shade blocks, no antialiasing. No text, logos, weapons, helmets, hats, actual military/national insignia, crosses or medical emblems. Cute peaceful toy-soldier field outfit: khaki field jacket, YELLOW scarf around neck, brown backpack straps. Keep chestnut high ponytail and yellow hair tie.
```

### Customer3 동작 15장

대상 파일: `Customer3Down.png`, `Customer3Down1.png`, `Customer3Down2.png`, `Customer3Up.png`, `Customer3Up1.png`, `Customer3Up2.png`, `Customer3Left.png`, `Customer3Left1.png`, `Customer3Left2.png`, `Customer3Right.png`, `Customer3Right1.png`, `Customer3Right2.png`, `Customer3Sit.png`, `Customer3SitLeft.png`, `Customer3SitRight.png`

```text
Production Unity sprites for a cozy Korean pixel art cafe game. Crisp stepped pixel outlines; warm walnut, honey gold and cream palette; transparent backgrounds; fully visible edges with padding. Use case: identity-preserve. Edit reference 1 sprite sheet ONLY CLOTHING. Reference 2 portrait locks identity. Preserve EXACT same person, face, hair shape/color, age, body build, head size, every pose and cell layout. EXACT 3 columns x 4 rows, same as input: row1 front idle/walkA/walkB; row2 back idle/walkA/walkB; row3 LEFT idle/walkA/walkB; row4 front seated, RIGHT seated, EMPTY. All full figures with generous transparent gutters, no furniture or ground shadows. Cute toy-soldier field costume, peaceful and friendly. No helmets, hats, weapons, text, logos, actual national or military insignia, red crosses or medical emblems. Keep hair fully visible. 2-3 flat shades, stepped pixel edges. Change only outfit to: khaki field medic long coat over dark skirt, purple scarf at neck, brown sensible shoes. No medical symbol of any kind. Keep the exact elderly woman, gray low bun, pearl earrings and gentle age lines.
```

### Customer3Portrait.png

```text
Production Unity sprites for a cozy Korean pixel art cafe game. Crisp stepped pixel outlines; warm walnut, honey gold and cream palette; transparent backgrounds; fully visible edges with padding. Use case: identity-preserve. Edit reference 1 portrait ONLY clothing. Keep EXACT same face, eyes, expression, hair shape/color, age, earrings/glasses, head position and size, silhouette of shoulders, bust crop and all margins. Reference 2 sheet is the SAME person's identity. Transparent background, chunky pixel art exactly matching portrait reference, 2-3 flat shade blocks, no antialiasing. No text, logos, weapons, helmets, hats, actual military/national insignia, crosses or medical emblems. Cute peaceful toy-soldier field outfit: khaki field medic coat, PURPLE scarf at neck, no symbols. Keep gray low bun and pearl earrings.
```

### Customer4 동작 15장

대상 파일: `Customer4Down.png`, `Customer4Down1.png`, `Customer4Down2.png`, `Customer4Up.png`, `Customer4Up1.png`, `Customer4Up2.png`, `Customer4Left.png`, `Customer4Left1.png`, `Customer4Left2.png`, `Customer4Right.png`, `Customer4Right1.png`, `Customer4Right2.png`, `Customer4Sit.png`, `Customer4SitLeft.png`, `Customer4SitRight.png`

```text
Production Unity sprites for a cozy Korean pixel art cafe game. Crisp stepped pixel outlines; warm walnut, honey gold and cream palette; transparent backgrounds; fully visible edges with padding. Use case: identity-preserve. Edit reference 1 sprite sheet ONLY CLOTHING. Reference 2 portrait locks identity. Preserve EXACT same person, face, hair shape/color, age, body build, head size, every pose and cell layout. EXACT 3 columns x 4 rows, same as input: row1 front idle/walkA/walkB; row2 back idle/walkA/walkB; row3 LEFT idle/walkA/walkB; row4 front seated, RIGHT seated, EMPTY. All full figures with generous transparent gutters, no furniture or ground shadows. Cute toy-soldier field costume, peaceful and friendly. No helmets, hats, weapons, text, logos, actual national or military insignia, red crosses or medical emblems. Keep hair fully visible. 2-3 flat shades, stepped pixel edges. Change only outfit to: olive communications uniform with utility pockets, dark brown boots, small brown/olive headset earpiece and thin microphone beside cheek. KEEP round glasses and all chestnut curls visible; no hat.
```

### Customer4Portrait.png

```text
Production Unity sprites for a cozy Korean pixel art cafe game. Crisp stepped pixel outlines; warm walnut, honey gold and cream palette; transparent backgrounds; fully visible edges with padding. Use case: identity-preserve. Edit reference 1 portrait ONLY clothing. Keep EXACT same face, eyes, expression, hair shape/color, age, earrings/glasses, head position and size, silhouette of shoulders, bust crop and all margins. Reference 2 sheet is the SAME person's identity. Transparent background, chunky pixel art exactly matching portrait reference, 2-3 flat shade blocks, no antialiasing. No text, logos, weapons, helmets, hats, actual military/national insignia, crosses or medical emblems. Cute peaceful toy-soldier field outfit: olive communications field jacket with pockets, small brown/olive headset and thin microphone beside cheek. Keep round brown glasses and chestnut curls fully visible.
```

## 파일별 비교 검사

bbox는 (왼쪽, 위, 오른쪽 미포함, 아래 미포함)이다. 아래 64개 파일은 **원본과 캔버스 크기·bbox·마지막 불투명 y가 모두 같다**. 원본 64장 SHA-256도 작업 시작 기록과 같음을 확인했다.

| 파일 | 크기 | 원본과 같은 bbox | 마지막 불투명 y |
|---|---|---|---|
| `Customer1Down.png` | 128×192 | (20, 8, 109, 188) | 187 |
| `Customer1Down1.png` | 128×192 | (20, 8, 109, 188) | 187 |
| `Customer1Down2.png` | 128×192 | (20, 8, 109, 188) | 187 |
| `Customer1Left.png` | 128×192 | (16, 8, 112, 188) | 187 |
| `Customer1Left1.png` | 128×192 | (10, 8, 112, 188) | 187 |
| `Customer1Left2.png` | 128×192 | (11, 8, 112, 188) | 187 |
| `Customer1Portrait.png` | 320×320 | (57, 15, 264, 307) | 306 |
| `Customer1Right.png` | 128×192 | (16, 8, 112, 188) | 187 |
| `Customer1Right1.png` | 128×192 | (16, 8, 118, 188) | 187 |
| `Customer1Right2.png` | 128×192 | (16, 8, 117, 188) | 187 |
| `Customer1Sit.png` | 128×192 | (18, 22, 109, 188) | 187 |
| `Customer1SitLeft.png` | 128×192 | (11, 8, 111, 188) | 187 |
| `Customer1SitRight.png` | 128×192 | (17, 8, 117, 188) | 187 |
| `Customer1Up.png` | 128×192 | (20, 8, 109, 188) | 187 |
| `Customer1Up1.png` | 128×192 | (20, 8, 109, 188) | 187 |
| `Customer1Up2.png` | 128×192 | (20, 8, 109, 188) | 187 |
| `Customer2Down.png` | 128×192 | (18, 8, 109, 188) | 187 |
| `Customer2Down1.png` | 128×192 | (18, 8, 109, 188) | 187 |
| `Customer2Down2.png` | 128×192 | (18, 8, 109, 188) | 187 |
| `Customer2Left.png` | 128×192 | (14, 8, 113, 188) | 187 |
| `Customer2Left1.png` | 128×192 | (8, 8, 113, 188) | 187 |
| `Customer2Left2.png` | 128×192 | (9, 8, 113, 188) | 187 |
| `Customer2Portrait.png` | 320×320 | (66, 16, 259, 320) | 319 |
| `Customer2Right.png` | 128×192 | (15, 8, 114, 188) | 187 |
| `Customer2Right1.png` | 128×192 | (15, 8, 120, 188) | 187 |
| `Customer2Right2.png` | 128×192 | (15, 8, 119, 188) | 187 |
| `Customer2Sit.png` | 128×192 | (18, 22, 111, 188) | 187 |
| `Customer2SitLeft.png` | 128×192 | (11, 8, 116, 188) | 187 |
| `Customer2SitRight.png` | 128×192 | (12, 8, 117, 188) | 187 |
| `Customer2Up.png` | 128×192 | (20, 8, 107, 188) | 187 |
| `Customer2Up1.png` | 128×192 | (20, 8, 107, 188) | 187 |
| `Customer2Up2.png` | 128×192 | (20, 8, 107, 188) | 187 |
| `Customer3Down.png` | 128×192 | (19, 8, 109, 188) | 187 |
| `Customer3Down1.png` | 128×192 | (19, 8, 109, 188) | 187 |
| `Customer3Down2.png` | 128×192 | (19, 8, 109, 188) | 187 |
| `Customer3Left.png` | 128×192 | (17, 8, 111, 188) | 187 |
| `Customer3Left1.png` | 128×192 | (7, 8, 111, 188) | 187 |
| `Customer3Left2.png` | 128×192 | (7, 8, 111, 188) | 187 |
| `Customer3Portrait.png` | 320×320 | (56, 16, 264, 320) | 319 |
| `Customer3Right.png` | 128×192 | (17, 8, 111, 188) | 187 |
| `Customer3Right1.png` | 128×192 | (17, 8, 121, 188) | 187 |
| `Customer3Right2.png` | 128×192 | (17, 8, 121, 188) | 187 |
| `Customer3Sit.png` | 128×192 | (20, 22, 108, 188) | 187 |
| `Customer3SitLeft.png` | 128×192 | (15, 8, 109, 188) | 187 |
| `Customer3SitRight.png` | 128×192 | (19, 8, 113, 188) | 187 |
| `Customer3Up.png` | 128×192 | (18, 8, 109, 188) | 187 |
| `Customer3Up1.png` | 128×192 | (18, 8, 109, 188) | 187 |
| `Customer3Up2.png` | 128×192 | (18, 8, 109, 188) | 187 |
| `Customer4Down.png` | 128×192 | (18, 8, 109, 188) | 187 |
| `Customer4Down1.png` | 128×192 | (18, 8, 109, 188) | 187 |
| `Customer4Down2.png` | 128×192 | (18, 8, 109, 188) | 187 |
| `Customer4Left.png` | 128×192 | (16, 8, 111, 188) | 187 |
| `Customer4Left1.png` | 128×192 | (14, 8, 111, 188) | 187 |
| `Customer4Left2.png` | 128×192 | (14, 8, 111, 188) | 187 |
| `Customer4Portrait.png` | 320×320 | (56, 15, 263, 320) | 319 |
| `Customer4Right.png` | 128×192 | (17, 8, 112, 188) | 187 |
| `Customer4Right1.png` | 128×192 | (17, 8, 114, 188) | 187 |
| `Customer4Right2.png` | 128×192 | (17, 8, 114, 188) | 187 |
| `Customer4Sit.png` | 128×192 | (18, 22, 109, 188) | 187 |
| `Customer4SitLeft.png` | 128×192 | (16, 8, 111, 188) | 187 |
| `Customer4SitRight.png` | 128×192 | (17, 8, 112, 188) | 187 |
| `Customer4Up.png` | 128×192 | (18, 8, 110, 188) | 187 |
| `Customer4Up1.png` | 128×192 | (18, 8, 110, 188) | 187 |
| `Customer4Up2.png` | 128×192 | (18, 8, 110, 188) | 187 |

## 육안 검수와 남은 확인

- 전체 원본/테마 프레임 비교 시트를 직접 열었고, 정면 앉기 및 초상화는 별도 확대 비교로 재검수했다. 동일 인물의 얼굴·머리·나이·체형, 머리·발의 잘림, 배경 잔여물을 확인했다. 정면 앉기에서 발견한 얼굴 경계 어긋남은 원본 얼굴 합성으로 보정했다.
- 수통과 목 끈, 노란 스카프와 배낭, 보라 스카프와 카키 코트, 안경과 헤드셋을 확인했다. 무기·철모·글자·실제 국가/군 표식·적십자 표식 없음.
- 자동 검사: 60장 128×192 + 초상화 4장 320×320, 원본별 bbox·바닥선 일치, RGBA·이진 알파·투명 RGB 0, 좌우 전체 반전, 걷기 상단 90행 고정.
- 검수 시트: `C:/Users/k9425/AppData/Local/Temp/cafe-theme/customers_Battle.png` (1920×3136, 원본과 테마를 인물별로 나란히 비교). 이 파일은 검수용이며 게임 에셋이 아니다.
- 남은 확인: Unity 6000.6.4f1에서 임포트 후 Point 필터·PPU 128·아래 가운데 피벗과 실제 걷기/의자/포스기 표시를 확인해야 한다. 코드·씬·임포트 설정을 바꾸지 않아 이 폴더의 자동 연결 여부와 실제 게임 배치는 확인하지 않았다.
- 요청에 따라 저장소 검사 스크립트, git add/checkout/commit은 실행하지 않았다. .meta는 만들지 않았다.
