Generated with Python / Pillow (Jua 조판), local material restoration, and built-in ImageGen where noted. Style reference: existing sprites in this folder.


## 2026-11-12 Jua 재조판 (ADR-0026)

- 도구: Python / Pillow의 Jua-Regular.ttf 조판(4배 안티앨리어싱, Lanczos 축소). 바탕이 필요한 파일은 주변 재질 표본 복원 또는 NumPy 확산 인페인트를 사용했다. 글리프를 1px 굵게 만들거나 최근접 보간하는 도트 처리는 하지 않았다.
- 스타일 참조: 이 폴더의 작업 직전 PNG, `Assets/_Project/Art/Fonts/Jua-Regular.ttf`, `docs/ART_STYLE.md` 4장, 승인 ADR-0026. 기존 Galmuri11 조판·AI 글자 설명은 이 절로 대체하며, 과거 기록은 삭제하지 않았다.
- 문구·공백·문장부호는 작업 직전 실제 PNG와 생성 기록을 대조했다. 고정 문구만 재조판하고 가변 게임 값은 새로 넣지 않았다. 글자 없는 그림·아이콘·이미 제거된 패널 제목은 그대로 보존했다.
- Jua에 없는 가운뎃점(`·`)은 같은 Jua의 마침표 글리프를 가운데 높이에 배치했다. 다른 폰트의 글리프를 섞지 않았다.
- `TitleSignText.png`: 내장 ImageGen으로 글자 없는 중앙 종이 바탕을 복원한 후 그 영역만 원본에 합성했다. 원래 목재·로프·잎·커피잔·커피콩·금선·알파는 보존했다. Jua의 짙은 갈색 채움과 크림·골드 이중 외곽선으로 간판 분위기를 유지했다.

| 파일 | 고정 문구 | 채움 높이 | 채움색 | 외곽선 | 처리 방식 | 캔버스 (전 → 후) |
|---|---|---:|---|---|---|---|
| MenuHowTo.png | 게임 설명 | 197px | #380F00 | 없음 | 주변 재질 표본으로 글자 영역 국소 복원 + Pillow Jua 조판 | 2119×742 |
| MenuQuit.png | 게임 종료 | 207px | #380F00 | 없음 | 주변 재질 표본으로 글자 영역 국소 복원 + Pillow Jua 조판 | 2119×742 |
| MenuRanking.png | 랭킹 | 206px | #380F00 | 없음 | 주변 재질 표본으로 글자 영역 국소 복원 + Pillow Jua 조판 | 2119×742 |
| MenuSettings.png | 설정 | 222px | #380F00 | 없음 | 주변 재질 표본으로 글자 영역 국소 복원 + Pillow Jua 조판 | 2117×743 |
| MenuStart.png | 게임 시작 | 205px | #380F00 | 없음 | 주변 재질 표본으로 글자 영역 국소 복원 + Pillow Jua 조판 | 2119×742 |
| TitleSignText.png | 카페타임 | 188px | #50240E | #FCF0CA 9px + #B58449 13px | ImageGen 중앙 바탕 인페인트 + Pillow Jua 조판 | 2172×724 |

- 검수: 완성 PNG에서 한글 철자·공백·문장부호와 잘림을 눈으로 확인했다. 그림 포함 PNG는 지정 글자 영역 밖의 RGBA가 원본과 일치하고 알파·캔버스 크기가 동일한지 검사했다. 투명 라벨의 높이는 모두 유지했다. `.meta`, 코드, 씬, 프리팹, `.asset`, `docs/`는 수정하지 않았다. Unity에서 재임포트한 뒤 실제 표시 크기의 가독성과 라벨 폭 증가에 따른 배치를 확인해야 한다.
- 내장 ImageGen 편집 프롬프트 요약: “Remove ONLY the existing central Korean letters and their outlines; restore continuous matching parchment/sage material. Preserve original silhouette, framing, ornaments, highlights, layout and transparent exterior. No new text; blank base for exact Jua typesetting.”

- `TitleSignText.png` 내장 ImageGen 실제 편집 프롬프트: “Use case: precise-object-edit. Create a text-free restoration of this exact existing Korean cafe game sign sprite. Remove ONLY the five large central Korean letters 카페타임 and their cream/gold outlines. Inpaint the erased letter area as continuous warm ivory parchment matching surrounding subtle texture and shading. Keep entire sign silhouette, position, canvas aspect ratio, wood borders, hanging straps, ivy, coffee cup at top, coffee beans, leaves, sparkles and gold divider beneath text unchanged. Preserve genuine transparent exterior. NO new text, no extra details. This is a blank base for exact Jua font composition later.”
- 인페인트 바탕 원본: `C:/Users/k9425/.codex/generated_images/01a1cecf-f5f9-7c41-8144-696f513874a7/exec-f0056cc3-085e-433c-b3c0-d863b1ec27f7.png`. 최종 PNG에는 필요한 글자 영역만 사용했다.

## 2026-12-03 타이틀 배경 애니메이션 효과

- 도구: 내장 ImageGen (CLI 미사용), Python / Pillow / NumPy 후처리 및 원본 덩굴 마스킹.
- 스타일 참조: `Assets/_Project/Art/Title/CafeInterior.png`, 창가 데이지, 들보 덩굴, 따뜻한 호박색 햇빛. 원본은 읽기만 했으며 SHA-256 동일성을 확인했다.
- 생성물: `Fx/Steam.png` 128×256, `Fx/Dust.png` 32×32, `Fx/Petal.png` 64×64, `Fx/LampGlow.png` 256×256, `Fx/Vine1.png` 48×173, `Fx/Vine2.png` 51×106, `Fx/Vine3.png` 45×91.
- 후처리: 생성 효과는 지정 크기로 축소했다. 김은 생성 알파 최소 밀도 0.60과 S자 횡단 가우시안·상하 sin 감쇠를 적용하고 최고 알파를 179로 정규화했다. 먼지·조명은 생성 알파를 반경별 평균하고 외곽 감쇠 후 지정 RGB 및 최고 알파 255/153으로 정규화했다. 꽃잎은 유효 영역을 52px 범위에 축소한 후 64×64 투명 캔버스 중앙에 배치했다. 모든 투명 픽셀 RGB는 0이다.
- `Fx/Vine1.png`~`Fx/Vine3.png`: 생성·재그리기·리샘플링 없이 원본 픽셀을 직접 추출했다. 수동 영역 지정과 잎·줄기의 색 분리, 미세 고립점 제거로 배경을 투명화했다. 알파는 0/255, 원본 RGB 보존, 여백 없는 크롭. 화분과 겹친 네 번째 후보는 제외했다.
- `Fx/Layout.json`: 원본 1672×941 왼쪽 위 좌표, 커피잔 입구 2개, 전구 중심 3개, 햇빛·꽃잎 영역, 덩굴 rect·pivot.
- 검사: 덩굴 RGB 불일치 각 0개, 개별·동시 원본 합성 차이 0픽셀. 크기·최대 알파·효과의 바깥 변 투명·크롭·pivot을 검사했다. 상세 좌표와 수치는 [Fx/Result.md](Fx/Result.md)에 기록했다. Unity 임포트 및 실제 움직임 확인은 해당 보고서 순서로 진행한다. .meta는 직접 만들지 않았다. ADR 변경 없음.

- `Fx/Steam.png` 실제 내장 ImageGen 프롬프트:

  > Production Unity sprites for a cozy Korean pixel art cafe game. Crisp stepped pixel outlines; warm walnut, honey gold and cream palette; transparent backgrounds; fully visible edges with padding. Use case: stylized-concept. Reference image is ONLY style reference, do not reproduce room. Make one isolated effect sprite, no text, no other objects, genuine transparent RGBA. One slender soft S-shaped wisp of rising coffee steam, ivory-white to cream, gently feathered translucency maximum alpha about 70 percent. Vertical 1:2 canvas composition, generous clear margin on sides, top and bottom taper gradually to zero alpha. Single continuous wisp, not several curls or smoke cloud. Intended final 128x256, displayed 30x60.

- `Fx/Dust.png` 실제 내장 ImageGen 프롬프트:

  > Production Unity sprites for a cozy Korean pixel art cafe game. Crisp stepped pixel outlines; warm walnut, honey gold and cream palette; transparent backgrounds; fully visible edges with padding. Use case: stylized-concept. Reference image is ONLY style reference, do not reproduce room. Make one isolated effect sprite, no text, no other objects, genuine transparent RGBA. One single radially symmetric small circular sunlit dust glow point centered on square canvas. Warm white #FFF4D6 bright center, smooth radial alpha falloff to fully transparent well before all canvas edges. No star spikes, no ring, no texture, no other dots. Intended final 32x32 displayed 4 to 8 pixels.

- `Fx/Petal.png` 실제 내장 ImageGen 프롬프트:

  > Production Unity sprites for a cozy Korean pixel art cafe game. Crisp stepped pixel outlines; warm walnut, honey gold and cream palette; transparent backgrounds; fully visible edges with padding. Use case: stylized-concept. Reference image is ONLY style reference, do not reproduce room. Make one isolated effect sprite, no text, no other objects, genuine transparent RGBA. One small detached white daisy petal matching the daisies beside the left window in reference. Slender gently curved oblong cream-white petal, softly rounded broad tip and tapered pale yellow base, very thin subtly dark warm outline with stepped pixel silhouette, simple 2 to 3 shade blocks. Diagonal on square canvas, fully visible with transparent margins. Intended final 64x64 displayed about 14px. No flower center, no stem, no other petals.

- `Fx/LampGlow.png` 실제 내장 ImageGen 프롬프트:

  > Production Unity sprites for a cozy Korean pixel art cafe game. Crisp stepped pixel outlines; warm walnut, honey gold and cream palette; transparent backgrounds; fully visible edges with padding. Use case: stylized-concept. Reference image is ONLY style reference, do not reproduce room. Make one isolated effect sprite, no text, no other objects, genuine transparent RGBA. One single radially symmetric circular warm pendant bulb light halo. Constant warm yellow #FFE3A0 hue, center maximum alpha about 60 percent, smooth radial transparency gradient fading to exactly zero before all edges. Square canvas, centered, no actual bulb or lamp fixture, no ring, no star spikes, no texture. Intended final 256x256.

