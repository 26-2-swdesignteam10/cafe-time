

## 2026-12-03 연습 튜토리얼 오버레이 생성 및 완료 보고

- 도구: Python / Pillow 12.3.0. 기존 AI 생성 UI PNG의 베벨·재질 표본 합성, Jua 4배 안티앨리어싱 조판 및 Lanczos 축소, 4px 격자 도트 기하 조립. 새 PNG 7개.
- 스타일 참조: `../Pause/Panel.png`, `../Pause/ContinueButton.png` 계열, `../HowTo/Panel.png`, `../Nickname/StartButton.png`, `../Nickname/CancelButton.png`, `../Settings/Close.png`, `../../Fonts/Jua-Regular.ttf`. 동일 작업의 HowTo 생성 일러스트는 OpenAI 내장 image_gen 사용.
- 공통 스타일 프롬프트: Production Unity sprites for a cozy Korean pixel art cafe game. Crisp stepped pixel outlines; warm walnut, honey gold and cream palette; transparent backgrounds; fully visible edges with padding.
- 고정 한글은 모두 AI 글자 대신 Pillow Jua 조판. 글리프를 도트화하거나 다른 폰트를 섞지 않았다. 가변 본문·게임 값은 이미지에 넣지 않았다.

### 파일별 제작 명세 및 처리

- `GuidePanel.png`: 1120×660. Pause·HowTo 패널의 호두나무 베벨·금색 안쪽 선·계단식 모서리를 참조하여 4px 격자로 조립. 내부는 완전 불투명 `#FAEAC2`. 프레임 두께 40px. 위쪽 안 x=68, y=66에 정확한 제목 “연습 튜토리얼”을 왼쪽 정렬, Jua 채움 높이 56px, `#380F00` + 크림 3px 외곽선으로 조판했다. 본문 x=40~1079, y=148~619는 완전히 비운 단색 크림. 프레임 위 돌출 장식 없음.
- `NextButton.png`: 320×112. 정확한 “다음”, 허니 앰버 베벨. `Nickname/StartButton.png`의 양 끝 베벨과 x=230 빈 재질 열을 재조립하고 높이 비율에 맞게 NEAREST 조정. Jua 크림 채움 높이 40px, 다크 커피 3px 외곽선, 가운데 정렬.
- `FinishButton.png`: 520×112. 같은 앰버 베벨·Jua 처리, 정확한 “튜토리얼 끝내기”, 채움 높이 40px.
- `QuitButton.png`: 280×96. 정확한 “그만하기”. `Nickname/CancelButton.png`의 양 끝 베벨 및 빈 크림 재질 열을 재조립. 밝은 크림 중앙, 호두나무 베벨, 기존 양 끝 작은 장식 보존. Jua 다크 커피 채움 높이 36px·별도 글자 외곽선 없음.
- `PointerArrow.png`: 144×144. 아래를 가리키는 허니 앰버 화살표, 굵은 다크 커피 외곽선, 금색 그림자 및 밝은 하이라이트. 36×36 격자로 폴리곤을 그리고 NEAREST 4배 확대. 투명 배경, 글자 없음.
- `HideHint.png`: LABEL S, 정확한 “H 키: 안내 접기/펴기”. Jua 채움 높이 56px, 다크 커피 `#380F00` + 크림 `#FCF0CA` 3px 외곽선, 알파 경계 밖 사방 투명 여백 8px. 최종 캔버스 555×80.
- `CheckMark.png`: 96×96. 세이지 그린 `#7F9564` 원 + 밝은 세이지 `#B9C89B` 하이라이트 + 흰 체크 + 다크 커피 외곽선. 24×24 격자를 NEAREST 4배 확대. 투명 배경, 글자 없음. 세이지는 완료 표시용 요청 색이며 기존 공용 팔레트 규칙은 변경하지 않았다.

### 완료 결과

모든 파일은 PNG / RGBA다. 패널은 외부 모서리만 투명하며 내부는 알파 255다.

| 파일 | 픽셀 크기 | 투명 배경 | 한글 철자·공백·문장부호 육안 확인 |
|---|---|---|---|
| GuidePanel.png | 1120×660 | 외부 모서리 투명·내부 불투명 | 확인: 연습 튜토리얼 |
| NextButton.png | 320×112 | 외부 투명 | 확인: 다음 |
| FinishButton.png | 520×112 | 외부 투명 | 확인: 튜토리얼 끝내기 |
| QuitButton.png | 280×96 | 외부 투명 | 확인: 그만하기 |
| PointerArrow.png | 144×144 | 외부 투명 | 한글 없음 |
| HideHint.png | 555×80 | 외부 투명 | 확인: H 키: 안내 접기/펴기 |
| CheckMark.png | 96×96 | 외부 투명 | 한글 없음 |

- 검증: 최종 PNG의 한글 철자·띄어쓰기·콜론·슬래시·잘림을 육안으로 대조했다. 지정 크기, RGBA, GuidePanel 본문 전체 `#FAEAC2`·알파 255, HideHint 사방 8px 투명 여백을 픽셀 검사했다.
- Unity 후속 확인: Unity **6000.6.4f1**로 돌아가 자동 임포트하여 새 폴더·PNG·Generation.md의 `.meta`를 생성한다. Sprite (2D and UI), Single, Point (no filter), Mip Maps 끔, Alpha Is Transparency 켬, Max Size 2048. 표시 크기는 PNG의 절반, HideHint는 약 277.5×40이다. 실제 영업 화면 위 본문 가독성·버튼 배치·화살표 위치는 Unity에서 확인한다.
- 범위: 이번 작업은 HowTo 16개 + Tutorial 7개 = PNG 23개와 두 폴더의 Generation.md만 작성했다. `.cs`, 씬, 프리팹, `.asset`, `.meta`, `docs/`는 수정하지 않았다. 기존 작업 트리의 Jua SDF.asset 및 Cafe/Title 씬 변경은 이번 작업 대상이 아니다. 이 에셋 작업에서 추가·변경한 ADR은 없다. 작업 중 별도 코드·ADR 변경도 발견했지만 수정하지 않았다.

- 저장소 공통 검사: `bash .github/scripts/check-repo.sh` 통과(추적 파일 2,999개, 종료 코드 0). 이 검사는 git 추적 파일 기준이므로 새 PNG·폴더의 `.meta` 준비 완료를 의미하지 않는다. 새 `.meta`는 Unity 자동 임포트 후 생성된다. 생성 기록의 `git diff --check`도 통과했다.
