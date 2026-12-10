# 스토리 UI 생성 기록

## 2026-12-10 — DayBadge.png

- 도구: OpenAI 내장 `image_gen` (투명 배경 생성 및 수정).
- 스타일 참조:
  - `Assets/_Project/Art/UI/Ending/TextBox.png`: 짙은 월넛 내부, 얇은 허니 골드 안쪽 선, 계단식 모서리.
  - `Assets/_Project/Art/UI/CafeHud/BannerClosed.png`: 따뜻한 나무 프레임 팔레트.
  - `Assets/_Project/Art/UI/CafeHud/Day15.png`: 기존 DAY UI 계열.
- 파일: `DayBadge.png`, 640×200px, RGBA PNG. 외부 투명, 내부 불투명. 글자는 포함하지 않으며, 중앙에 Unity TextMeshPro로 크림색 약 60px `DAY N`을 표시한다.

### 생성 프롬프트

```text
Production Unity sprites for a cozy Korean pixel art cafe game. Crisp stepped pixel outlines; warm walnut, honey gold and cream palette; transparent backgrounds; fully visible edges with padding.
Use case: stylized-concept.
Create ONE new empty decorative day badge, a small ribbon-like wooden cafe plaque for the top center of a story scene, final intended size around 640x200 pixels (3.2:1 wide composition). Use the provided local reference images only as style references: Ending/TextBox.png for the dark walnut flat inset, thin honey-gold inner border and stepped corners; CafeHud/BannerClosed.png for warm wood edge colors, and Day15.png for the surrounding UI family. Do not copy any text from the references.
Front-on, perfectly horizontal symmetrical plaque, crisp stepped/cut-in corners and short modest ribbon-like wooden side ends, subtle 2-3 flat-tone beveled warm wood frame, dark coffee outer outline, one thin honey-gold inset border. Keep silhouette compact with balanced small transparent margin all around, no hanging cords. The central text-safe area must be a completely plain UNIFORM SOLID DARK WALNUT #5D2608, fully opaque, at least 380x100 pixels at final 640x200 size and centered exactly on the canvas. No gradients, grain, noise, highlights, patterns, icons or decorations anywhere within that central text-safe area. Cream 60px TextMeshPro DAY 15 will be added by Unity later; DO NOT DRAW ANY TEXT, LETTERS, NUMBERS OR PLACEHOLDERS. Exterior genuinely transparent alpha, interior completely opaque. Restrained design consistent with the reference TextBox, no leaves or flowers, no checkerboard painted into image, no background, no cast shadow outside silhouette, no watermark. Deliver just the empty badge image.
```

### 중앙 단색 수정 프롬프트

```text
Edit this empty wooden ribbon plaque. Preserve frame, thin gold inset line, stepped corners, ribbon ends, no text, and transparent exterior. Change ONLY the entire dark brown inset bounded by the gold line: replace every pixel of that inset with one perfectly uniform flat solid dark walnut fill #5D2608, opaque alpha 255. Absolutely NO gradient, NO vignette, NO shadow, NO grain, NO lighting inside the gold border; it must look like a flat digital paint bucket fill. Keep wood bevel shading confined outside the gold line. Transparent background. Output a wide 3.2:1 composition with only a small even margin around the plaque. No letters or numbers.
```

- 후처리: System.Drawing으로 금색 선 내부의 연결된 갈색 영역을 불투명 `#5D2608`로 균일하게 정규화하고, 투명 여백을 정리한 뒤 Nearest Neighbor로 640×200px로 맞췄다. 중앙 380×100px의 단색 영역을 검증했다. `.meta`는 직접 만들지 않고 Unity 임포트로 생성한다.
