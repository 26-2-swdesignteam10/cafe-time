# 단체 주문 이벤트 UI (ADR-0042)

## 2026-11-19

- 도구: Python / Pillow + `Assets/_Project/Art/Fonts/Jua-Regular.ttf` 조판. AI 이미지 생성은 쓰지 않았다.
- 스타일 참조: `Assets/_Project/Art/UI/Quit/Yes.png`, `No.png` (대화창 패널은 `Quit/Panel.png` 를 그대로 쓴다), 기존 라벨 규격(docs/ART_STYLE.md 4장).

| 파일 | 문구 | 만든 방법 | 크기 |
|---|---|---|---|
| AcceptButton.png | 수락 | `Quit/Yes.png` 의 아이콘·글자 영역(x 330~1420, y 225~520)을 줄마다 깨끗한 크림색(x 285~320 중앙값)으로 덮고, Jua 170px `#380F00` 로 가운데 조판. 오른쪽 잎 장식은 유지 | 2060×763 |
| DeclineButton.png | 거절 | `Quit/No.png` 에 같은 방법(x 330~1640) | 2060×763 |
| LabelGroupOrder.png | 단체 주문 | 투명 라벨. 채움 `#380F00` 50px, `#FCF0CA` 외곽선 3px, 여백 8px | 228×72 |

- 검수: 완성 PNG에서 한글 철자와 잘림을 눈으로 확인했다. 원본 Quit 그림은 수정하지 않았다.
- 임포트: HUD 도트 그림이라 `CafeUiBuilder` 가 Point 필터로 임포트한다.


## 2026-12-17 — 이벤트 대화창 버튼 재제작

- 도구: 내장 `image_gen`으로 각 버튼을 개별 생성, Python / Pillow로 공통 틀·규격·색상·알파 정리 및 프로젝트 `Assets/_Project/Art/Fonts/Jua-Regular.ttf` 조판. 기존 다섯 버튼 교체는 사용자의 명시적 예외 허용에 따른다.
- 실제 image_gen 입력 참조: `Assets/_Project/Art/UI/CafeHud/SpeechPanel.png`, `Assets/_Project/Art/UI/Quit/PanelBlank.png`. `transparent_background=true`.
- 다섯 버튼 모두 생성된 DeclineButton의 호두나무·황동 베벨 틀과 같은 알파 실루엣을 공유한다. 각 생성 원본의 아이콘을 분리하여 사용했다. 녹색·베이지 갈색·노랑 주황·붉은 갈색 면을 단색으로 정리하고 생성 결과의 불필요한 내부 투명 흔적을 채웠다.
- 최종 크기는 모두 2060×763, 그림 경계는 (40,40)~(2020,723)으로 사방 여백 40px다. Jua 최대 360px, 글자 영역 (570,150)~(1910,590), 크림 채움과 진갈색 10px 외곽선으로 조판했다. 긴 문구는 해당 폭에 맞춰 축소했다.
- 알파 128 기준 이진화(0/255), 투명 RGB 0. 원본은 image_gen 기본 생성 위치에 보존하고 보조 스크립트와 합성 검수 이미지는 저장소 밖 임시 폴더에만 두었다.

### AcceptButton.png — 수락

실제 생성 프롬프트(생성 단계에는 글자 없음, 최종 문구는 Jua 조판):

```text
undefinedONE empty wide rounded rectangular bevelled cafe choice button, intended 2060x763, visible artwork bounds x40-2020 y40-723, fills canvas nearly edge to edge, same shape for the five choices. Rich walnut outer edge and thin brass trim, sage forest green flat inset face, bright thin upper bevel and dark lower bevel. a cream check mark icon on left confined to x150-490 y200-540. Entire area x570-1900 y150-590 must be nearly solid sage forest green and EMPTY to typeset large Korean lettering later. No text or extra ornament. Transparent exterior, no shadow beyond bounds. Pixel edges scaled so blocks appear 2-3px at displayed 320x118 size. No photorealism, no smooth gradients.
```

### DeclineButton.png — 거절

실제 생성 프롬프트(생성 단계에는 글자 없음, 최종 문구는 Jua 조판):

```text
undefinedONE empty wide rounded rectangular bevelled cafe choice button, intended 2060x763, visible artwork bounds x40-2020 y40-723, fills canvas nearly edge to edge, same shape for the five choices. Rich walnut outer edge and thin brass trim, muted beige brown flat inset face, bright thin upper bevel and dark lower bevel. a dark brown X icon on left confined to x150-490 y200-540. Entire area x570-1900 y150-590 must be nearly solid muted beige brown and EMPTY to typeset large Korean lettering later. No text or extra ornament. Transparent exterior, no shadow beyond bounds. Pixel edges scaled so blocks appear 2-3px at displayed 320x118 size. No photorealism, no smooth gradients.
```

- 검수: 최종 인플루언서·단체 주문·불만 손님 합성 화면을 직접 열어 320×118 및 240×89 표시 크기의 한글 철자·가독성·아이콘·잘림을 확인했다. 수락 / 거절 / 다시 만들기 / 사과하기 / 거절하기 철자가 정확하다. 다른 기존 파일은 교체하지 않았다. 새 대화창 배치와 전체 검수 기록은 `../EventDialog/Generation.md` 참조. 실제 Unity 연결·임포트·화면 검수는 남아 있다.
