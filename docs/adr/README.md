# ADR 목록

설계 결정 기록(Architecture Decision Record). 작성 방법은 [ADR-0001](0001-record-architecture-decisions.md)과 [template.md](template.md)를 본다.

새 ADR 만들기 (번호와 아래 목록 추가가 자동):

```bash
bash docs/adr/new-adr.sh "결정 제목" english-file-slug
```

상태가 바뀌면 파일의 `- 상태:` 줄과 아래 표를 함께 고친다. **표는 이 파일의 마지막에 둔다** (스크립트가 끝에 줄을 추가함).

| 번호 | 제목 | 상태 |
|---|---|---|
| [0001](0001-record-architecture-decisions.md) | 설계 결정을 ADR로 기록한다 | 승인 |
| [0002](0002-unity-version-and-stack.md) | Unity 6000.6.4f1 + URP 2D + Input System을 사용한다 | 대체됨 (ADR-0088 에디터 버전 부분) |
| [0003](0003-folder-and-namespace-rules.md) | 기능별 폴더 + 폴더 이름 = namespace, Core는 단방향 의존 | 승인 |
| [0004](0004-popup-base-class.md) | 모든 팝업·기기 화면은 Popup 베이스 클래스를 상속한다 | 승인 |
| [0005](0005-json-save-after-settlement.md) | 진행 데이터는 JSON 파일 하나에, 하루 정산 후에만 저장한다 | 승인 |
| [0006](0006-editor-builder-scripts-for-ui.md) | UI 씬·프리팹의 초기 배치는 에디터 빌더 스크립트로 만든다 | 승인 |
| [0007](0007-scene-conflict-prevention.md) | 씬 충돌은 프리팹 분리 + Smart Merge + 동시 수정 금지로 막는다 | 승인 |
| [0008](0008-ai-generated-art-assets.md) | UI·아트 에셋은 AI 이미지 생성으로 만들고 생성 기록을 남긴다 | 승인 |
| [0009](0009-balance-values-in-scriptableobject.md) | 밸런스 수치는 GameBalance ScriptableObject 하나에 모은다 | 승인 (구현 예정) |
| [0010](0010-inventory-base-units.md) | 재료 재고는 기본 단위(g·개·회)로 저장한다 | 대체됨 (ADR-0056) |
| [0011](0011-day-cycle-scene-flow.md) | 하루 사이클의 씬 흐름과 영업 결과 전달 방식 | 제안 |
| [0012](0012-branch-protection-policy.md) | main 브랜치는 PR 필수, 리뷰 승인은 선택, Repo check는 필수로 한다 | 승인 |
| [0013](0013-business-loop-structure.md) | 영업 루프 구조와 임시 제조실 | 제안 |
| [0014](0014-device-stations-and-item-model.md) | 기기 화면, 물건 모델, 레시피 판정 구조 | 제안 |
| [0015](0015-espresso-shot-integration.md) | 에스프레소 머신은 팀원의 EspressoShot 구현으로 통합한다 | 제안 |
| [0016](0016-cafe-map-layout-and-modern-style.md) | 카페 맵을 주방 축소 배치와 모던 스타일로 바꾼다 | 대체됨 (ADR-0070 스타일 부분) |
| [0017](0017-order-list-modal-and-recipe-book.md) | 상단 주문표를 주문 내역 버튼·모달로 바꾸고 레시피북을 둔다 | 대체됨 (ADR-0018 픽업대 배정 부분, ADR-0019 레시피 카드 배치 부분) |
| [0018](0018-pickup-trays-per-order.md) | 픽업대는 주문마다 트레이를 두고 서빙 버튼으로 내보낸다 | 대체됨 (ADR-0030 베이커리 부분, ADR-0040 서빙 버튼 부분) |
| [0019](0019-recipe-toggle-scoop-return-station-headers.md) | 레시피북 온도 선택, 빈 스쿱 자동 반납, 기기 창 제목·안내 문구 제거 | 승인 |
| [0020](0020-ten-minute-day-and-difficulty-table.md) | 하루 영업을 약 10분으로 줄이고 DAY별 난이도 표를 둔다 | 대체됨 (ADR-0021, 하루 시간 부분) |
| [0021](0021-seven-minute-day.md) | 하루 영업을 약 7분으로 더 줄인다 | 승인 |
| [0022](0022-pickup-fifo-penalty.md) | 픽업대에서 선입선출을 어기면 감점한다 | 대체됨 (ADR-0077) |
| [0023](0023-hide-hud-stock.md) | 영업 HUD 에 재료 재고를 표시하지 않는다 | 대체됨 (ADR-0056) |
| [0024](0024-drink-ingredient-tool-windows.md) | 음료 제조실 재료는 재료별 작업 창에서 넣는다 | 대체됨 (ADR-0028 청·티백 조작 부분, ADR-0035 펌프 조작 부분) |
| [0025](0025-customers-and-chairs-no-collision.md) | 손님과 의자는 플레이어와 충돌하지 않는다 | 승인 |
| [0026](0026-game-font-jua.md) | 게임 폰트를 Jua로 변경 | 승인 |
| [0027](0027-drink-result-stamp.md) | 음료 판정 결과는 완성품 그림과 완성도 도장으로 보여 준다 | 승인 |
| [0028](0028-cheong-spoon-and-tea-steep-drag.md) | 청은 숟가락을 끌어 넣고 티백은 물 담긴 컵에 끌어 담근다 | 승인 |
| [0029](0029-shake-room-drag-and-hold-blend.md) | 쉐이크 제조실은 끌어 넣고 누르고 있는 동안 갈며, 포스기는 실제 단말기 화풍으로 바꾼다 | 대체됨 (ADR-0036 뚜껑 부분, ADR-0059 누르고 있기 부분) |
| [0030](0030-bakery-self-service.md) | 베이커리 8종과 손님 직접 픽업·계산 방식 | 대체됨 (ADR-0031 포스기 입력 부분, ADR-0032 진열장 위치·팝업 부분) |
| [0031](0031-bakery-manual-pos.md) | 베이커리는 손님 대사를 보고 포스기에 직접 입력한다 | 승인 |
| [0032](0032-lower-bakery-showcase.md) | 손님은 아래쪽 큰 베이커리 진열대에서 직접 픽업한다 | 승인 |
| [0033](0033-compact-front-counter.md) | 행주 걸이를 오른쪽으로 옮기고 기존 받침대 한 칸을 제거한다 | 승인 |
| [0034](0034-bakery-shelf-stock-display.md) | 빵 진열대는 재고만큼 작은 빵을 칸마다 늘어놓고 홀 세로를 채운다 | 대체됨 (ADR-0056) |
| [0035](0035-pump-drag-press.md) | 시럽·연유 펌프는 머리를 아래로 끌어 누른다 | 승인 |
| [0036](0036-blender-lid-step.md) | 믹서기 뚜껑은 끌어다 덮어야 갈 수 있고, 열어야 넣고 부을 수 있다 | 승인 |
| [0037](0037-cup-contents-layers.md) | 컵 내용물을 재료 층으로 겹쳐 그리기 | 승인 |
| [0038](0038-menu-revamp-fixed-temperature-four-slots.md) | 메뉴 개편, 온도 고정 음료, 손 칸 4개, 재료별 작업 창 그림 | 대체됨 (ADR-0041 콜드브루 ICE 고정 부분) |
| [0039](0039-hud-day-image-no-rent.md) | 영업 HUD에서 임대료를 빼고 DAY 그림·원 표기·평판 숫자를 쓴다 | 승인 |
| [0040](0040-pickup-bell-call.md) | 픽업대 진동벨 번호 호출로 서빙 | 대체됨 (ADR-0077) |
| [0041](0041-cold-brew-hot-temperature-pictures.md) | 콜드브루 HOT 추가, 포스기 카드 그림을 HOT/ICE 에 맞춰 바꾼다 | 승인 |
| [0042](0042-group-order-event.md) | DAY 4 단체 주문은 영업 중 대화창으로 수락하고 픽업대 마감 주문으로 처리한다 | 제안 |
| [0043](0043-restore-shot-recipes.md) | 샷이 빠진 커피 레시피는 에셋 동기화 때 코드 레시피로 복구한다 | 제안 |
| [0044](0044-close-at-six.md) | 영업 종료를 18:00, 입장 마감을 17:30으로 당긴다 | 대체됨 (ADR-0055) |
| [0045](0045-random-bell-numbers.md) | 진동벨 번호를 1~30 중 무작위로 준다 | 승인 |
| [0046](0046-steamed-milk.md) | HOT 우유 메뉴는 스팀 피처로 데운 우유를 쓴다 | 승인 |
| [0047](0047-remove-running.md) | 달리기 기능을 없앤다 | 승인 |
| [0048](0048-influencer-visit-event.md) | DAY 6 인플루언서는 영업 중 대화창으로 대표 메뉴 촬영을 요청하고, 결과로 평판과 다음 날부터의 손님 수가 바뀐다 | 제안 |
| [0049](0049-regular-customers.md) | 단골손님은 DAY 7부터 매일 혼자 와서 늘 마시는 음료를 주문하고, 세 번째 방문부터는 메뉴를 말하지 않는다 | 제안 |
| [0050](0050-lunch-rush-event.md) | DAY 11 점심시간 러시는 정해진 시간 동안 손님이 몰려와 대부분 ICE 아메리카노를 주문하고 금방 떠난다 | 제안 |
| [0051](0051-group-order-reservation.md) | DAY 14 에 다음 날 단체 주문 예약을 받고, 수락하면 DAY 15 에 단체 주문이 들어온다 | 대체됨 (ADR-0080) |
| [0052](0052-carry-dirty-dishes-by-hand.md) | 퇴식구의 잔·접시는 손으로 운반해 설거지실 설거지 대기 바구니에 넣는다 | 승인 |
| [0053](0053-show-served-items-on-map.md) | 서빙한 음료·베이커리를 맵의 픽업대 카운터와 손님 테이블 위에 그림으로 보여 준다 | 승인 |
| [0054](0054-audio-manager-prefab-builder.md) | AudioManager 는 빌더가 만든 프리팹으로 두고, 씬 빌더가 그 프리팹을 넣는다 | 승인 |
| [0055](0055-close-after-last-customer.md) | 영업은 21시 마감, 20시 입장 마감으로 하고, 남은 손님을 다 보내야 하루가 끝나며 마감을 넘기면 감점한다 | 승인 |
| [0056](0056-remove-ingredient-stock.md) | 재료 재고를 없애고 오픈 준비의 재료 구매를 장비·알바생 화면으로 바꾼다 | 대체됨 (ADR-0074 임대료 값 부분) |
| [0057](0057-equipment-upgrades-and-staff.md) | 장비 업그레이드와 하루 단위 알바생 고용을 도입한다 | 대체됨 (ADR-0073 장비 효과·가격·일당 부분) |
| [0058](0058-complaint-customer-event.md) | DAY 8 진상 손님은 음료를 받은 뒤 대접 결과에 맞는 불만을 말하고, 다시 만들기·사과하기·거절하기 중 대응을 고른다 | 승인 |
| [0059](0059-drink-order-steam-art.md) | 음료 넣는 순서와 마무리(토핑·젓기·시럽 아트·거품)를 판정에 반영하고, 스팀 거품·라떼아트·자동 믹서기를 도입한다 | 대체됨 (ADR-0060 라떼아트 부분, ADR-0062 스티밍 화면·조작 부분, ADR-0064 거품량 판정) |
| [0060](0060-latte-art-window.md) | 라떼아트를 스팀 창에서 분리해 실제 붓기 순서를 재현하는 별도 창으로 만든다 | 대체됨 (ADR-0065 화면 구성·조작 부분) |
| [0061](0061-day-one-skip-and-dish-carry-over.md) | 첫날은 오픈 준비를 건너뛰고, 못 씻은 설거지 거리는 다음 날로 넘긴다 | 승인 |
| [0062](0062-steam-top-view-whirl.md) | 우유 스티밍을 위에서 내려다본 피처로 바꾸고, 노즐 위치로 소용돌이와 거품 결을 정한다 | 대체됨 (ADR-0063 화면 구성·우유 붓기 부분, ADR-0064 거품 결 판정) |
| [0063](0063-steam-tall-pitcher-carton-pour.md) | 스팀 피처를 좁고 길게 비스듬히 보이고, 노즐 담김은 표면 위 노즐 길이로, 우유는 우유팩을 끌어 붓는다 | 대체됨 (ADR-0066 피처 이동 범위·우유팩 판정 부분) |
| [0064](0064-remove-steam-foam.md) | 스팀 우유의 거품량·거품 결을 없애고 온도만 판정하며, 카푸치노 스팀 우유는 라떼와 같게 한다 | 승인 |
| [0065](0065-simple-latte-art-window.md) | 라떼아트 창을 위에서 본 잔 하나로 단순화하고, 붓는 동안 흔들었는지로만 하트·로제타를 정한다 | 대체됨 (ADR-0066 안내 글자·무늬 위치 부분) |
| [0066](0066-free-pitcher-latte-guide.md) | 스팀 피처는 창 어디든 끌고 우유팩은 겹치면 붓고, 라떼아트는 오른쪽 예시 가이드와 붓는 자리를 따라 자라는 무늬로 보여 준다 | 승인 |
| [0067](0067-guidebook-and-practice-tutorial.md) | 게임 설명을 넘겨 보는 가이드북으로 바꾸고, 저장하지 않는 연습 튜토리얼을 둔다 | 대체됨 (ADR-0086 가이드북 화면 부분) |
| [0068](0068-ranking-server.md) | 랭킹은 직접 만든 Node 서버에 엔딩 최종 수익을 기기별 최고 기록으로 올린다 | 제안 |
| [0069](0069-ranking-server-deploy.md) | 랭킹 서버를 Render 무료 웹 서비스와 Turso DB 로 원격 배포한다 | 승인 |
| [0070](0070-cafe-map-vintage-retro.md) | 카페 맵을 빈티지 레트로 스타일로 다시 그리고 벽 장식과 저녁 조명을 더한다 | 승인 |
| [0071](0071-unify-close-and-primary-buttons.md) | 닫기 버튼과 주요 버튼 색 통일 | 승인 |
| [0072](0072-title-modal-vintage-retro.md) | 타이틀·일시정지 모달 빈티지 레트로 통일 | 승인 |
| [0073](0073-balance-patch-upgrades-wages.md) | 장비 효과·가격과 알바생 일당, 엔딩 04 기준을 다시 맞춘다 | 대체됨 (ADR-0074 장비 효과·알바생 맡는 일 부분, ADR-0075 엔딩 04 기준 부분) |
| [0074](0074-rebalance-equipment-staff-drinks.md) | 시작 자금 0원과 임대료, 제빙기 업그레이드 제외, 장비 효과와 알바생 업무 재조정 | 대체됨 (ADR-0077 알바생 업무 부분) |
| [0075](0075-reputation-effects-equipment-profit.md) | 평판의 손님 수·팁 효과, 장비 가치를 포함한 최종 수익, DAY 1 오픈 준비 생략 | 승인 |
| [0076](0076-screen-fit-graphics-settings.md) | 화면 비율 맞춤, 백그라운드 실행, 그래픽 설정 탭 | 승인 |
| [0077](0077-table-serving-and-staff-roles.md) | 진동벨을 없애고 쟁반째 테이블로 서빙하며, 알바생 업무를 청소·서빙·음료로 바꾼다 | 승인 |
| [0078](0078-menu-unlock-and-drink-options.md) | 메뉴 DAY별 해금과 음료 주문 옵션 | 승인 |
| [0079](0079-chapter-maps-and-kitchen-layouts.md) | 구간별 카페 맵과 DAY별 주방 배치·장애물 | 승인 |
| [0080](0080-daily-random-events.md) | DAY 3부터 매일 랜덤 이벤트 하나와 까다로운 단골(중간보스) | 승인 |
| [0081](0081-chapter-bosses.md) | DAY 5·10·15 구간 보스전 | 대체됨 (ADR-0087 사령관 고장 간격 부분) |
| [0082](0082-force-close-at-22.md) | 22시가 되면 손님이 남아 있어도 영업을 강제로 끝낸다 | 승인 |
| [0083](0083-chapter-theme-art.md) | 구간 테마 그림·음악 | 승인 |
| [0084](0084-regular-boss-guarantee.md) | 까다로운 단골(중간보스)은 한 게임에 한 번은 나온다 | 제안 |
| [0085](0085-rebindable-keys.md) | 단축키를 설정에서 바꿀 수 있게 한다 | 승인 |
| [0086](0086-comic-guidebook.md) | 게임 설명을 네 컷 만화책으로 바꾼다 | 승인 |
| [0087](0087-ease-day15-boss.md) | DAY 15 사령관 난이도 완화 | 승인 |
| [0088](0088-upgrade-unity-6-7.md) | Unity를 6000.7.1f1(6.7 LTS)로 올린다 | 승인 |
