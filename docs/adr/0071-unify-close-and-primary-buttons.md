# ADR-0071: 닫기 버튼과 주요 버튼 색 통일

- 상태: 승인
- 날짜: 2026-12-07
- 관련 명세: 없음 (UI 일관성)

## 맥락

2026-12-07 전체 디자인 점검에서 화면마다 닫기(X) 버튼이 3종류(기기 창 초록 동그라미 `Stations/Close`, 주문 내역·레시피 진한 나무 네모 `OrderBook/CloseButton`, 타이틀 팝업 크림 도트 `Settings/Close`)였고, 주요 버튼 색도 가이드의 허니 앰버와 세이지 그린(POS 결제·확인, 진동벨, 물 받기, 샷 분쇄·추출, 업그레이드)이 섞여 있었다. 사용자가 둘 다 하나로 통일하기로 했다.

## 결정

- 모든 창의 닫기 버튼은 `Art/UI/Settings/Close.png`(크림 도트 X) 하나를 쓴다. `CafeUiBuilder.CloseIcon` 이 이 그림을 가리키고, 예전 X 그림 3종 중 나머지 둘은 지운다.
- 주요 버튼 색은 허니 앰버로 통일한다. 세이지 그린 주요 버튼 8개(`Pos/PayButton`, `Pos/ReceiptConfirmButton`, `Stations/BellButton`, `Water/WaterButton`, `ShotRoom/ExtractButton`, `ShotRoom/GrindButton`, `Upgrade/ButtonPrimary`, `Upgrade/StartButton`)는 모양·글자를 그대로 두고 색만 앰버로 바꾼다.
- 상태 표시(진동벨 `CalledBadge`, 업그레이드 탭 `TabOn`)는 버튼이 아니라 바꾸지 않는다.

## 검토한 대안

- 진한 나무 네모 X로 통일: 새 레트로 맵과 잘 어울리지만 사용자가 크림 도트 X를 골랐다.
- 세이지 그린으로 통일: 바꿀 그림이 더 많고 가이드(허니 앰버)를 고쳐야 한다.
- 그림체 묶음별로 색을 나눔(도트 = 주황, 일러스트 = 초록): 규칙이 둘이 되어 다시 섞이기 쉽다.

## 결과

- 화면을 오가도 닫기·주요 동작 버튼이 같은 모양·색이라 알아보기 쉽다.
- 부드러운 일러스트 기기 창 위에 도트 X가 올라가 그림체가 조금 다르다. 사용자가 감수하기로 했다.
- 새 창을 만들 때 X 그림을 새로 그리지 않고, 주요 버튼은 허니 앰버로 만든다 (docs/ART_STYLE.md 3장).
