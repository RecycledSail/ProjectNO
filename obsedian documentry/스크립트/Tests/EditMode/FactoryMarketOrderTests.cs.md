# FactoryMarketOrderTests.cs

공장 투입재 주문과 수령

[대분류](../../../%EC%8A%A4%ED%81%AC%EB%A6%BD%ED%8A%B8%20%EB%8C%80%EB%B6%84%EB%A5%98.md) · [원본 C#](../../../../Assets/Tests/EditMode/FactoryMarketOrderTests.cs) · [관련 기능](../../../EditMode%20%ED%85%8C%EC%8A%A4%ED%8A%B8%20%C2%B7%20%EA%B2%BD%EC%A0%9C%EC%99%80%20%EC%8B%9C%EC%9E%A5.md)

## 클래스와 형식

[[#FactoryMarketOrderTests]] · [[#FactoryMarketOrderTests.Context]]

## FactoryMarketOrderTests

| 함수 | 접근 |
| --- | --- |
| [[#RemoveTestRecipes]] | `public` |
| [[#Collect_ConfiguredTenPercentCapLimitsBidAndReservation]] | `public` |
| [[#Collect_MultiInputFactoryRequestsOnlyNextWeekShortfall]] | `public` |
| [[#Collect_SplitsSharedBudgetByShortfallReferenceCostAndRetainsRemainder]] | `public` |
| [[#Collect_ExcludesUnpaidOrIneligibleBuildings]] | `public` |
| [[#Recipient_AggregatesPartialFillsAndZeroFillsAreNoOps]] | `public` |
| [[#Recipient_ZeroFillPreflightSupersedesAnEarlierReceiptWithoutChangingInventory]] | `public` |
| [[#Recipient_RejectsForeignAndUnemittedOrdersWithoutPreparingInput]] | `public` |
| [[#Collect_DuplicateEligibleBuildingLeavesBudgetsAndBuildingsUnchanged]] | `public` |
| [[#Collect]] | `private` |
| [[#TryPrepare]] | `private` |
| [[#Commit]] | `private` |
| [[#RestoreInputs]] | `private` |
| [[#InputQuantities]] | `private` |
| [[#Get]] | `private` |
| [[#Set]] | `private` |

### RemoveTestRecipes

Test Recipes 테스트 상태에서 제거

- **입력** 없음
- **출력** 없음

### Collect_ConfiguredTenPercentCapLimitsBidAndReservation

Configured Ten Percent Cap Limits Bid And Reservation 동작을 검증한다.

- **입력** 없음
- **출력** 반환값 없음. NUnit이 단언 성공 여부를 기록

### Collect_MultiInputFactoryRequestsOnlyNextWeekShortfall

Multi Input Factory Requests Only Next Week Shortfall 동작을 검증한다.

- **입력** 없음
- **출력** 반환값 없음. NUnit이 단언 성공 여부를 기록

### Collect_SplitsSharedBudgetByShortfallReferenceCostAndRetainsRemainder

Splits Shared Budget By Shortfall Reference Cost And Retains Remainder 동작을 검증한다.

- **입력** 없음
- **출력** 반환값 없음. NUnit이 단언 성공 여부를 기록

### Collect_ExcludesUnpaidOrIneligibleBuildings

Excludes Unpaid Or Ineligible Buildings 동작을 검증한다.

- **입력**
  - `bool payrollPaid` — 해당 주 임금 정산에 성공했는지 여부
  - `long workers` — 건물에 초기 설정하거나 검증할 노동자 수
  - `bool hasInputs` — 공장에 투입재 요구량을 설정할지 여부
  - `bool constructionCompany` — 테스트 건물의 건설회사 여부 또는 회사 인스턴스
- **출력** 반환값 없음. NUnit이 단언 성공 여부를 기록

### Recipient_AggregatesPartialFillsAndZeroFillsAreNoOps

Aggregates Partial Fills And Zero Fills Are No Ops 동작을 검증한다.

- **입력** 없음
- **출력** 반환값 없음. NUnit이 단언 성공 여부를 기록

### Recipient_ZeroFillPreflightSupersedesAnEarlierReceiptWithoutChangingInventory

Zero Fill Preflight Supersedes An Earlier Receipt Without Changing Inventory 동작을 검증한다.

- **입력** 없음
- **출력** 반환값 없음. NUnit이 단언 성공 여부를 기록

### Recipient_RejectsForeignAndUnemittedOrdersWithoutPreparingInput

Rejects Foreign And Unemitted Orders Without Preparing Input 동작을 검증한다.

- **입력** 없음
- **출력** 반환값 없음. NUnit이 단언 성공 여부를 기록

### Collect_DuplicateEligibleBuildingLeavesBudgetsAndBuildingsUnchanged

Duplicate Eligible Building Leaves Budgets And Buildings Unchanged 동작을 검증한다.

- **입력** 없음
- **출력** 반환값 없음. NUnit이 단언 성공 여부를 기록

### Collect

Collect 조건을 검사한다.

- **입력** `Context context` — 테스트 시나리오에서 공유하는 구매자·시장·원장 등의 상태 · `bool payrollPaid` — 해당 주 임금 정산에 성공했는지 여부 · `object settings` — 시장 가격 한도나 외곽선 패스를 정하는 설정 (기본값 `null`)
- **출력** `IReadOnlyList<object>` — 조달에서 수집한 자재 주문 목록

### TryPrepare

Prepare 테스트에서 해당 작업을 호출

- **입력** `object recipient` — 정산 후 체결 물량을 받을 수령자 · `object fills` — 체결된 주문과 수량·단가의 목록
- **출력** `bool` — 개요의 작업이나 검사에 성공하면 `true`, 아니면 `false` · `out object receipt` — 검증을 통과해 확정 대기 중인 수령 계획

### Commit

Commit 테스트 보조 작업을 처리한다.

- **입력** `object receipt` — 검증을 통과해 확정 대기 중인 수령 계획
- **출력** 없음

### RestoreInputs

Inputs 테스트와 공유한 값 복원

- **입력** `object building` — 처리 대상 지역 건물 · `IReadOnlyDictionary<string, long> quantities` — 품목 또는 주문별 반영 대상 수량
- **출력** 없음

### InputQuantities

Input Quantities 테스트 보조 작업을 처리한다.

- **입력** `object building` — 처리 대상 지역 건물
- **출력** `Dictionary<string, long>` — 건물 투입재 품목별 재고 수량 사전

### Get

`ReflectionTestHelpers.Get(instance, member)` 값을 반환한다.

- **입력** `object instance` — 검사하거나 리플렉션으로 호출할 테스트 객체 · `string member` — 리플렉션으로 접근할 멤버 이름
- **출력** `object` — 지정한 객체나 형식에서 리플렉션으로 읽은 값

### Set

`ReflectionTestHelpers.Set(instance, member, value)` 값을 반환한다.

- **입력** `object instance` — 검사하거나 리플렉션으로 호출할 테스트 객체 · `string member` — 리플렉션으로 접근할 멤버 이름 · `object value` — 검증·변환·할당할 값
- **출력** 없음

## FactoryMarketOrderTests.Context

| 함수 | 접근 |
| --- | --- |
| [[#Context (생성자)]] | `public` |
| [[#AddFactory]] | `public` |
| [[#AddProduct]] | `public` |
| [[#DuplicateParticipant]] | `public` |
| [[#Initialize]] | `public` |

### Context (생성자)

비교나 실행에 쓸 테스트 데이터를 초기화한다.

- **입력** `long initialCapital` — 테스트 건물 또는 레시피의 초기 운영자금 · `IList recipeNames` — 테스트 정리 때 복구할 건설 레시피 이름 목록
- **출력** 생성한 `Context` 인스턴스

### AddFactory

Factory 테스트 대상에 추가

- **입력**
  - `string suffix` — 테스트 ID·이름의 구분에 붙일 접미사
  - `long workers` — 건물에 초기 설정하거나 검증할 노동자 수
  - `long workerNeeded` — 해당 건물 한 레벨에 필요한 노동자 수
  - `Dictionary<string, int> inputs` — 품목별 생산 투입재 필요량
  - `bool constructionCompany` — 테스트 건물의 건설회사 여부 또는 회사 인스턴스 (기본값 `false`)
- **출력** `object` — 테스트 지역에 레시피와 함께 추가한 공장

### AddProduct

Product 테스트 대상에 추가

- **입력** `string name` — 대상 객체의 이름 또는 조회 키 · `int price` — 상품에 설정하거나 비교할 테스트 기준 단가
- **출력** `object` — 해당 시장에 등록한 상품 상태

### DuplicateParticipant

Duplicate Participant 테스트 보조 작업을 처리한다.

- **입력** `object building` — 처리 대상 지역 건물
- **출력** 없음

### Initialize

Initialize 조건을 검사한다.

- **입력** 없음
- **출력** 없음
