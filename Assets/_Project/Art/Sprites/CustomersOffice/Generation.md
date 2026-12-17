# 손님 Office 테마 복장 제작 기록

제작일: 2026-12-17

## 도구·참조

- 생성·편집: OpenAI 내장 image_gen, 투명 배경 요청. API/CLI는 사용하지 않았다.
- 후처리·검증: Python 3, Pillow, NumPy. 스크립트와 모든 중간 시트는 저장소 밖 `C:/Users/k9425/AppData/Local/Temp/cafe-theme/`에 두었다.
- 매 손님 생성 시 `../Customers/CustomerNSourceSheet.png`와 `../Customers/CustomerNPortrait.png`를 실제 이미지 입력으로 사용했다. 기존 인물의 복장만 편집했다.
- 규격·정규화 참조: `docs/ART_STYLE.md`, `../Customers/Generation.md`, `../Bosses/Generation.md`. 참조 문서와 원본은 수정하지 않았다.
- 옆면 앉기는 실제 사용 중인 `Customer1~4SitRight.png`를 2열×2행으로 합친 임시 참조를 추가 입력했다. 생성된 각 Office 이동 시트는 복장 참조로만 입력했다.

## 분리·정규화

- 이동 원화는 3열×4행: Down 3장 / Up 3장 / Left 3장 / Sit, SitRight, 빈 칸. 원화 시트는 이 폴더에 저장하지 않았다.
- 셀의 불투명 경계를 해당 원본 PNG의 경계 크기로 최근접 변환하고, 원본의 정확한 x/y에 배치했다. 고정된 공통 경계로 일괄 축소하지 않았다.
- 원본의 알파 점유 마스크 전체를 유지했다. 생성 복장을 덮고 마스크 안의 작은 빈 틈만 인접 불투명 색으로 연장했다. 모든 이미지에서 원본과 알파 마스크가 픽셀 단위로 같다.
- 알파 128 이상은 255, 나머지는 0. 알파 0 픽셀의 RGBA는 (0,0,0,0). 최종 PNG는 모두 RGBA이다.
- 이동·측면 앉기 상단 90행과 정면 앉기 상단 104행을 원본으로 복원해 얼굴·머리·나이·크기를 보존했다. Customer3은 생성된 진주 귀걸이와 귓불 연결에 필요한 밝은 픽셀을 예외로 합성했다.
- 걷기 상단 90행은 같은 방향 서기 프레임과 완전히 같다. 하단의 두 걸음은 서로 다르며 재생 순서 1·서기·2·서기를 유지한다.
- Right/Right1/Right2 = Left/Left1/Left2의 RGBA 전체 반전. SitLeft = SitRight의 전체 반전. 비대칭 장신구도 원본 미러 규칙을 따른다.
- 옆면 앉기 최초 정규화에서 손·무릎 경계의 짙은 잔여물을 발견하여, 실제 개별 원본 포즈로 다시 생성했다. Customer1의 옆면 앉기는 원본 몸·손 포즈에 생성된 넥타이·사원증 영역을 합성하고 바지 색을 남색으로 정리해 경계와 손의 위치를 보존했다.
- 초상화는 320×320, 원본별 경계와 아래 끝을 유지한다. 얼굴 보존 행은 Customer1 212행, Customer2 207행, Customer3 211행, Customer4 210행이다. 목 아래 복장은 생성본을 사용해 기존 후드·스웨터 색이 남지 않게 했다.
- 원본 초상화 2·3·4는 이미 아래 끝 y=319까지 닿는 버스트다. 같은 사용 위치를 유지하기 위해 이 구도를 그대로 보존했다.

## 실제 프롬프트 및 파일 대응

### Customer1 이동·앉기 원화

대상 파일: `Customer1Down.png`, `Customer1Down1.png`, `Customer1Down2.png`, `Customer1Up.png`, `Customer1Up1.png`, `Customer1Up2.png`, `Customer1Left.png`, `Customer1Left1.png`, `Customer1Left2.png`, `Customer1Sit.png`, `Customer1SitRight.png`, `Customer1Right.png`, `Customer1Right1.png`, `Customer1Right2.png`, `Customer1SitLeft.png`.

입력 순서: `../Customers/Customer1SourceSheet.png`, `../Customers/Customer1Portrait.png`.

```text
Production Unity sprites for a cozy Korean pixel art cafe game. Crisp stepped pixel outlines; warm walnut, honey gold and cream palette; transparent backgrounds; fully visible edges with padding. Use case: identity-preserve. Edit image 1, the existing 3 columns x4 rows sprite sheet, preserving its exact grid, poses, head locations, silhouettes, proportions, shoes locations and animation order. Image 2 is the SAME person's portrait, identity reference only. Keep all faces, hair, skin, hands and head size unchanged. Row1 front idle, walk A, walk B. Row2 back idle, walk A, walk B. Row3 LEFT profile idle, walk A, walk B. Row4 front seated, RIGHT-facing seated, empty. Transparent background, no labels, letters, symbols, shadows, grid or props. Do not crop any sprite. Customer1: the SAME young man with the SAME swept dark hair, face, age and body. Change ONLY clothes to dark navy business suit, cream shirt, loose blue necktie, blue office lanyard with blank pale ID card. Brown dress shoes.
```

### Customer1Portrait.png

입력 순서: `../Customers/Customer1Portrait.png`, `../Customers/Customer1SourceSheet.png`.

```text
Production Unity sprites for a cozy Korean pixel art cafe game. Crisp stepped pixel outlines; warm walnut, honey gold and cream palette; transparent backgrounds; fully visible edges with padding. Use case: identity-preserve. Edit image 1, the original square portrait. Image 2 is identity and costume silhouette reference. Change ONLY the clothing below the chin. Preserve EXACT original canvas, head pixels, face, eyes, smile, hair, head location and head size; keep original chest-up framing, shoulders and lower boundary. No hands. True transparent background, no text, letters, logos, effects or shadow. Customer1: the SAME young man with the SAME swept dark hair, face, age and body. Change ONLY clothes to dark navy business suit, cream shirt, loose blue necktie, blue office lanyard with blank pale ID card. Brown dress shoes.
```

### Customer2 이동·앉기 원화

대상 파일: `Customer2Down.png`, `Customer2Down1.png`, `Customer2Down2.png`, `Customer2Up.png`, `Customer2Up1.png`, `Customer2Up2.png`, `Customer2Left.png`, `Customer2Left1.png`, `Customer2Left2.png`, `Customer2Sit.png`, `Customer2SitRight.png`, `Customer2Right.png`, `Customer2Right1.png`, `Customer2Right2.png`, `Customer2SitLeft.png`.

입력 순서: `../Customers/Customer2SourceSheet.png`, `../Customers/Customer2Portrait.png`.

```text
Production Unity sprites for a cozy Korean pixel art cafe game. Crisp stepped pixel outlines; warm walnut, honey gold and cream palette; transparent backgrounds; fully visible edges with padding. Use case: identity-preserve. Edit image 1, the existing 3 columns x4 rows sprite sheet, preserving its exact grid, poses, head locations, silhouettes, proportions, shoes locations and animation order. Image 2 is the SAME person's portrait, identity reference only. Keep all faces, hair, skin, hands and head size unchanged. Row1 front idle, walk A, walk B. Row2 back idle, walk A, walk B. Row3 LEFT profile idle, walk A, walk B. Row4 front seated, RIGHT-facing seated, empty. Transparent background, no labels, letters, symbols, shadows, grid or props. Do not crop any sprite. Customer2: the SAME young woman with the SAME brown ponytail, yellow hair tie, face, age and body. Change ONLY clothes to white blouse, beige business blazer, dark trousers, blank office ID on lanyard; young intern feeling. Remove backpack and hoodie completely. Preserve ponytail including long lower locks.
```

### Customer2Portrait.png

입력 순서: `../Customers/Customer2Portrait.png`, `../Customers/Customer2SourceSheet.png`.

```text
Production Unity sprites for a cozy Korean pixel art cafe game. Crisp stepped pixel outlines; warm walnut, honey gold and cream palette; transparent backgrounds; fully visible edges with padding. Use case: identity-preserve. Edit image 1, the original square portrait. Image 2 is identity and costume silhouette reference. Change ONLY the clothing below the chin. Preserve EXACT original canvas, head pixels, face, eyes, smile, hair, head location and head size; keep original chest-up framing, shoulders and lower boundary. No hands. True transparent background, no text, letters, logos, effects or shadow. Customer2: the SAME young woman with the SAME brown ponytail, yellow hair tie, face, age and body. Change ONLY clothes to white blouse, beige business blazer, dark trousers, blank office ID on lanyard; young intern feeling. Remove backpack and hoodie completely. Preserve ponytail including long lower locks.
```

### Customer3 이동·앉기 원화

대상 파일: `Customer3Down.png`, `Customer3Down1.png`, `Customer3Down2.png`, `Customer3Up.png`, `Customer3Up1.png`, `Customer3Up2.png`, `Customer3Left.png`, `Customer3Left1.png`, `Customer3Left2.png`, `Customer3Sit.png`, `Customer3SitRight.png`, `Customer3Right.png`, `Customer3Right1.png`, `Customer3Right2.png`, `Customer3SitLeft.png`.

입력 순서: `../Customers/Customer3SourceSheet.png`, `../Customers/Customer3Portrait.png`.

```text
Production Unity sprites for a cozy Korean pixel art cafe game. Crisp stepped pixel outlines; warm walnut, honey gold and cream palette; transparent backgrounds; fully visible edges with padding. Use case: identity-preserve. Edit image 1, the existing 3 columns x4 rows sprite sheet, preserving its exact grid, poses, head locations, silhouettes, proportions, shoes locations and animation order. Image 2 is the SAME person's portrait, identity reference only. Keep all faces, hair, skin, hands and head size unchanged. Row1 front idle, walk A, walk B. Row2 back idle, walk A, walk B. Row3 LEFT profile idle, walk A, walk B. Row4 front seated, RIGHT-facing seated, empty. Transparent background, no labels, letters, symbols, shadows, grid or props. Do not crop any sprite. Customer3: the SAME elderly woman with the SAME silver low bun, age lines, face and body. Change ONLY clothes to elegant gray executive skirt suit over cream blouse, purple neck scarf and pearl earrings. Preserve her elderly age, brown shoes, skirt silhouette.
```

### Customer3Portrait.png

입력 순서: `../Customers/Customer3Portrait.png`, `../Customers/Customer3SourceSheet.png`.

```text
Production Unity sprites for a cozy Korean pixel art cafe game. Crisp stepped pixel outlines; warm walnut, honey gold and cream palette; transparent backgrounds; fully visible edges with padding. Use case: identity-preserve. Edit image 1, the original square portrait. Image 2 is identity and costume silhouette reference. Change ONLY the clothing below the chin. Preserve EXACT original canvas, head pixels, face, eyes, smile, hair, head location and head size; keep original chest-up framing, shoulders and lower boundary. No hands. True transparent background, no text, letters, logos, effects or shadow. Customer3: the SAME elderly woman with the SAME silver low bun, age lines, face and body. Change ONLY clothes to elegant gray executive skirt suit over cream blouse, purple neck scarf and pearl earrings. Preserve her elderly age, brown shoes, skirt silhouette.
```

### Customer4 이동·앉기 원화

대상 파일: `Customer4Down.png`, `Customer4Down1.png`, `Customer4Down2.png`, `Customer4Up.png`, `Customer4Up1.png`, `Customer4Up2.png`, `Customer4Left.png`, `Customer4Left1.png`, `Customer4Left2.png`, `Customer4Sit.png`, `Customer4SitRight.png`, `Customer4Right.png`, `Customer4Right1.png`, `Customer4Right2.png`, `Customer4SitLeft.png`.

입력 순서: `../Customers/Customer4SourceSheet.png`, `../Customers/Customer4Portrait.png`.

```text
Production Unity sprites for a cozy Korean pixel art cafe game. Crisp stepped pixel outlines; warm walnut, honey gold and cream palette; transparent backgrounds; fully visible edges with padding. Use case: identity-preserve. Edit image 1, the existing 3 columns x4 rows sprite sheet, preserving its exact grid, poses, head locations, silhouettes, proportions, shoes locations and animation order. Image 2 is the SAME person's portrait, identity reference only. Keep all faces, hair, skin, hands and head size unchanged. Row1 front idle, walk A, walk B. Row2 back idle, walk A, walk B. Row3 LEFT profile idle, walk A, walk B. Row4 front seated, RIGHT-facing seated, empty. Transparent background, no labels, letters, symbols, shadows, grid or props. Do not crop any sprite. Customer4: the SAME young man with the SAME curly chestnut hair and round brown glasses, face, age and body. Change ONLY clothes to sky blue collared shirt, olive knit sleeveless vest, dark trousers and blank office ID on lanyard; software developer feeling.
```

### Customer4Portrait.png

입력 순서: `../Customers/Customer4Portrait.png`, `../Customers/Customer4SourceSheet.png`.

```text
Production Unity sprites for a cozy Korean pixel art cafe game. Crisp stepped pixel outlines; warm walnut, honey gold and cream palette; transparent backgrounds; fully visible edges with padding. Use case: identity-preserve. Edit image 1, the original square portrait. Image 2 is identity and costume silhouette reference. Change ONLY the clothing below the chin. Preserve EXACT original canvas, head pixels, face, eyes, smile, hair, head location and head size; keep original chest-up framing, shoulders and lower boundary. No hands. True transparent background, no text, letters, logos, effects or shadow. Customer4: the SAME young man with the SAME curly chestnut hair and round brown glasses, face, age and body. Change ONLY clothes to sky blue collared shirt, olive knit sleeveless vest, dark trousers and blank office ID on lanyard; software developer feeling.
```

### 측면 앉기 추가 편집

대상: `Customer1SitLeft.png`, `Customer1SitRight.png`, `Customer2SitLeft.png`, `Customer2SitRight.png`, `Customer3SitLeft.png`, `Customer3SitRight.png`, `Customer4SitLeft.png`, `Customer4SitRight.png`.

입력 순서: 임시 `office-seated-reference.png`(원본 SitRight 4장, 좌상 1/우상 2/좌하 3/우하 4), 생성된 Customer1/2/3/4 Office 이동 시트.

```text
Production Unity sprites for a cozy Korean pixel art cafe game. Crisp stepped pixel outlines; warm walnut, honey gold and cream palette; transparent backgrounds; fully visible edges with padding. Use case: identity-preserve. Edit ONLY the clothes in image 1, a 2 columns x2 rows sheet of FOUR different existing customers sitting toward screen RIGHT. Preserve this EXACT image layout, every person's head position, head size, face, hair, hands resting on thighs, hip, knee and feet pixel coordinates and body silhouettes. Do NOT enlarge torso or move hands or knees. The original tiny seated poses are required exactly. Images 2 through 5 show their already approved Office clothes, use ONLY these CLOTHES as reference, ignore their poses. Top left=Customer1, top right=Customer2, bottom left=Customer3, bottom right=Customer4. Customer1: the SAME young man with the SAME swept dark hair, face, age and body. Change ONLY clothes to dark navy business suit, cream shirt, loose blue necktie, blue office lanyard with blank pale ID card. Brown dress shoes. Customer2: the SAME young woman with the SAME brown ponytail, yellow hair tie, face, age and body. Change ONLY clothes to white blouse, beige business blazer, dark trousers, blank office ID on lanyard; young intern feeling. Remove backpack and hoodie completely. Preserve ponytail including long lower locks. Customer3: the SAME elderly woman with the SAME silver low bun, age lines, face and body. Change ONLY clothes to elegant gray executive skirt suit over cream blouse, purple neck scarf and pearl earrings. Preserve her elderly age, brown shoes, skirt silhouette. Customer4: the SAME young man with the SAME curly chestnut hair and round brown glasses, face, age and body. Change ONLY clothes to sky blue collared shirt, olive knit sleeveless vest, dark trousers and blank office ID on lanyard; software developer feeling. Transparent background, no shadows, no chair, no text, no labels. Keep every pose and the entire canvas exactly aligned with image 1. All knees must remain exactly where they currently are.
```

## 파일별 최종 검사

경계는 (왼쪽, 위, 오른쪽 제외, 아래 제외). 아래 끝은 마지막 불투명 픽셀 y이다. 전 파일의 크기·경계·알파 마스크는 동명 원본과 일치한다.

| 파일 | 크기(px) | 알파 경계 | 아래 끝 y |
|---|---|---|---|
| `Customer1Down.png` | 128×192 | (20, 8, 109, 188) | 187 |
| `Customer1Down1.png` | 128×192 | (20, 8, 109, 188) | 187 |
| `Customer1Down2.png` | 128×192 | (20, 8, 109, 188) | 187 |
| `Customer1Up.png` | 128×192 | (20, 8, 109, 188) | 187 |
| `Customer1Up1.png` | 128×192 | (20, 8, 109, 188) | 187 |
| `Customer1Up2.png` | 128×192 | (20, 8, 109, 188) | 187 |
| `Customer1Left.png` | 128×192 | (16, 8, 112, 188) | 187 |
| `Customer1Left1.png` | 128×192 | (10, 8, 112, 188) | 187 |
| `Customer1Left2.png` | 128×192 | (11, 8, 112, 188) | 187 |
| `Customer1Sit.png` | 128×192 | (18, 22, 109, 188) | 187 |
| `Customer1SitRight.png` | 128×192 | (17, 8, 117, 188) | 187 |
| `Customer1Right.png` | 128×192 | (16, 8, 112, 188) | 187 |
| `Customer1Right1.png` | 128×192 | (16, 8, 118, 188) | 187 |
| `Customer1Right2.png` | 128×192 | (16, 8, 117, 188) | 187 |
| `Customer1SitLeft.png` | 128×192 | (11, 8, 111, 188) | 187 |
| `Customer1Portrait.png` | 320×320 | (57, 15, 264, 307) | 306 |
| `Customer2Down.png` | 128×192 | (18, 8, 109, 188) | 187 |
| `Customer2Down1.png` | 128×192 | (18, 8, 109, 188) | 187 |
| `Customer2Down2.png` | 128×192 | (18, 8, 109, 188) | 187 |
| `Customer2Up.png` | 128×192 | (20, 8, 107, 188) | 187 |
| `Customer2Up1.png` | 128×192 | (20, 8, 107, 188) | 187 |
| `Customer2Up2.png` | 128×192 | (20, 8, 107, 188) | 187 |
| `Customer2Left.png` | 128×192 | (14, 8, 113, 188) | 187 |
| `Customer2Left1.png` | 128×192 | (8, 8, 113, 188) | 187 |
| `Customer2Left2.png` | 128×192 | (9, 8, 113, 188) | 187 |
| `Customer2Sit.png` | 128×192 | (18, 22, 111, 188) | 187 |
| `Customer2SitRight.png` | 128×192 | (12, 8, 117, 188) | 187 |
| `Customer2Right.png` | 128×192 | (15, 8, 114, 188) | 187 |
| `Customer2Right1.png` | 128×192 | (15, 8, 120, 188) | 187 |
| `Customer2Right2.png` | 128×192 | (15, 8, 119, 188) | 187 |
| `Customer2SitLeft.png` | 128×192 | (11, 8, 116, 188) | 187 |
| `Customer2Portrait.png` | 320×320 | (66, 16, 259, 320) | 319 |
| `Customer3Down.png` | 128×192 | (19, 8, 109, 188) | 187 |
| `Customer3Down1.png` | 128×192 | (19, 8, 109, 188) | 187 |
| `Customer3Down2.png` | 128×192 | (19, 8, 109, 188) | 187 |
| `Customer3Up.png` | 128×192 | (18, 8, 109, 188) | 187 |
| `Customer3Up1.png` | 128×192 | (18, 8, 109, 188) | 187 |
| `Customer3Up2.png` | 128×192 | (18, 8, 109, 188) | 187 |
| `Customer3Left.png` | 128×192 | (17, 8, 111, 188) | 187 |
| `Customer3Left1.png` | 128×192 | (7, 8, 111, 188) | 187 |
| `Customer3Left2.png` | 128×192 | (7, 8, 111, 188) | 187 |
| `Customer3Sit.png` | 128×192 | (20, 22, 108, 188) | 187 |
| `Customer3SitRight.png` | 128×192 | (19, 8, 113, 188) | 187 |
| `Customer3Right.png` | 128×192 | (17, 8, 111, 188) | 187 |
| `Customer3Right1.png` | 128×192 | (17, 8, 121, 188) | 187 |
| `Customer3Right2.png` | 128×192 | (17, 8, 121, 188) | 187 |
| `Customer3SitLeft.png` | 128×192 | (15, 8, 109, 188) | 187 |
| `Customer3Portrait.png` | 320×320 | (56, 16, 264, 320) | 319 |
| `Customer4Down.png` | 128×192 | (18, 8, 109, 188) | 187 |
| `Customer4Down1.png` | 128×192 | (18, 8, 109, 188) | 187 |
| `Customer4Down2.png` | 128×192 | (18, 8, 109, 188) | 187 |
| `Customer4Up.png` | 128×192 | (18, 8, 110, 188) | 187 |
| `Customer4Up1.png` | 128×192 | (18, 8, 110, 188) | 187 |
| `Customer4Up2.png` | 128×192 | (18, 8, 110, 188) | 187 |
| `Customer4Left.png` | 128×192 | (16, 8, 111, 188) | 187 |
| `Customer4Left1.png` | 128×192 | (14, 8, 111, 188) | 187 |
| `Customer4Left2.png` | 128×192 | (14, 8, 111, 188) | 187 |
| `Customer4Sit.png` | 128×192 | (18, 22, 109, 188) | 187 |
| `Customer4SitRight.png` | 128×192 | (17, 8, 112, 188) | 187 |
| `Customer4Right.png` | 128×192 | (17, 8, 112, 188) | 187 |
| `Customer4Right1.png` | 128×192 | (17, 8, 114, 188) | 187 |
| `Customer4Right2.png` | 128×192 | (17, 8, 114, 188) | 187 |
| `Customer4SitLeft.png` | 128×192 | (16, 8, 111, 188) | 187 |
| `Customer4Portrait.png` | 320×320 | (56, 15, 263, 320) | 319 |

## 육안 검수·남은 확인

- 원본과 Office를 각 프레임마다 나란히 배치한 전체 비교 시트 및 인물별 확대본을 직접 열어 확인했다.
- 동일한 얼굴·머리·나이·체형, Customer2의 포니테일·노란 머리끈, Customer4의 둥근 안경을 확인했다.
- 남색 정장·파란 넥타이·빈 사원증, 흰 블라우스·베이지 재킷, 회색 정장·보라 스카프·진주 귀걸이, 하늘색 셔츠·올리브 조끼를 확인했다.
- 옆면 앉기와 목 주변을 확대 재검수했다. 기존 후드·배낭의 색, 배경 잔여물, 새로 생긴 머리·발 잘림은 발견하지 못했다. 이미지 속 글자는 없다.
- 자동 검사 통과: 60장 128×192 + 4장 320×320, 알파 0/255, 투명 RGB 0, 원본별 크기·알파 점유 마스크·머리 위·바닥선 일치, 걷기 상단 고정, 두 걸음 차이, 좌우 반전.
- 검수 시트: `C:/Users/k9425/AppData/Local/Temp/cafe-theme/customers_Office.png` (각 쌍 왼쪽 원본 / 오른쪽 Office).
- 남은 확인: Unity 6000.6.4f1에서 임포트 후 실제 테마 연결·걷기 재생·의자 정렬·포스기 초상화 확인. 이 작업은 Unity를 조작하거나 코드·씬·프리팹·.asset·.meta·docs/를 수정/생성하지 않았다.
- 사용자 지시에 따라 check-repo.sh, git add/checkout/commit 등 저장소 상태 변경 명령은 실행하지 않았다.
