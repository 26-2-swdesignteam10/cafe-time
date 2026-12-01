# 진상 손님 대응 버튼 (ADR-0058)

## 2026-12-02

- 도구: Python / Pillow + `Assets/_Project/Art/Fonts/Jua-Regular.ttf` 조판. AI 이미지 생성은 쓰지 않았다.
- 스타일 참조: `Assets/_Project/Art/UI/GroupOrder/AcceptButton.png`, `DeclineButton.png` (같은 대화창의 수락/거절 버튼과 같은 모양).

| 파일 | 문구 | 만든 방법 | 크기 |
|---|---|---|---|
| RemakeButton.png | 다시 만들기 | `GroupOrder/AcceptButton.png` 의 글자 영역(x 330~1420, y 225~520)을 줄마다 깨끗한 크림색(x 285~320 중앙값)으로 덮고, Jua 150px `#380F00` 로 가운데 조판. 오른쪽 잎 장식은 유지 | 2060×763 |
| ApologizeButton.png | 사과하기 | `GroupOrder/DeclineButton.png` 에 같은 방법 | 2060×763 |
| RefuseButton.png | 거절하기 | `GroupOrder/DeclineButton.png` 에 같은 방법 | 2060×763 |

- 글자 크기: '다시 만들기'가 다섯 글자라 수락/거절(170px)보다 작은 150px 로 셋을 맞췄다.
- 검수: 완성 PNG에서 한글 철자와 잘림을 눈으로 확인했다. 원본 GroupOrder 그림은 수정하지 않았다.
- 임포트: HUD 도트 그림이라 `CafeUiBuilder` 가 Point 필터로 임포트한다.
