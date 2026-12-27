# ADR-0088: Unity를 6000.7.1f1(6.7 LTS)로 올린다

- 상태: 승인
- 날짜: 2026-12-28
- 관련 명세: SFR-074

## 맥락

[ADR-0002](0002-unity-version-and-stack.md)에서 에디터 버전을 6000.6.4f1로 고정했다.
Unity 6.7이 LTS로 나와, LTS 버전을 쓰기 위해 올리기로 했다.

ADR-0002는 업그레이드를 팀 합의 후 진행하도록 정했지만, 이번에는 사전 합의 없이 저장소 담당자의 결정으로 진행한다. 팀원에게는 머지할 때 아래 "팀원이 할 일"을 알린다.

## 결정

- 에디터 버전을 **6000.7.1f1** 로 고정한다. 팀원 전원이 같은 버전을 쓴다.
- 패키지는 6.7이 프로젝트를 열 때 자동으로 맞춘 버전을 쓴다 (URP 17.7.0, Input System 6.7.0, uGUI 2.7.0 등, `Packages/manifest.json`).
- 6.7이 새로 만드는 `ProjectSettings/PackageManager.policy` 를 커밋한다.
- URP 2D, Input System, 기준 해상도 1920x1080은 ADR-0002 그대로 유지한다.

## 검토한 대안

- 6000.6.4f1 유지: 다시 설치할 필요는 없지만 LTS 버전이 아니다.

## 결과

- 6.7에서 스크립트 컴파일과 Windows 빌드가 성공했다. 스크립트, 씬, 프리팹은 바꾸지 않았다.
- `FindObjectsSortMode`, `FindFirstObjectByType`, `AssetDatabase.ImportPackage` 사용 부분에 지원 중단 예정 경고(CS0618)가 나온다. 동작에는 문제가 없어 이번에는 고치지 않는다.
- Windows 빌드 폴더에 `vcruntime140.dll`, `msvcp140.dll` 같은 VC 런타임 파일이 함께 생긴다. 배포할 때 빼지 않는다.
- 다음 버전 업그레이드도 한 사람이 별도 PR로 진행하고 새 ADR을 쓴다. 팀 합의를 먼저 받는 원칙은 유지한다.

### 팀원이 할 일

1. Unity Hub에서 **6000.7.1f1** 을 설치한다.
2. 작업 중인 변경을 커밋한 뒤 `main` 을 받아 6000.7.1f1로 연다. 첫 실행은 다시 임포트하느라 오래 걸린다.
3. [README의 Smart Merge 명령](../../README.md)을 다시 실행한다. 병합 도구 경로에 Unity 버전이 들어 있다.
