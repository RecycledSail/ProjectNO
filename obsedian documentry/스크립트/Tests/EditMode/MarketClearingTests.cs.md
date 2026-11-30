# MarketClearingTests.cs

단일가격 청산과 경계 주문 배분·정산

[대분류](../../../%EC%8A%A4%ED%81%AC%EB%A6%BD%ED%8A%B8%20%EB%8C%80%EB%B6%84%EB%A5%98.md) · [원본 C#](../../../../Assets/Tests/EditMode/MarketClearingTests.cs) · [관련 기능](../../../EditMode%20%ED%85%8C%EC%8A%A4%ED%8A%B8%20%C2%B7%20%EA%B2%BD%EC%A0%9C%EC%99%80%20%EC%8B%9C%EC%9E%A5.md)

## 클래스와 형식

[[#MarketClearingTests]] · [[#MarketClearingRecipientProxy]] · [[#SingleEnumerationListProxy]]

## MarketClearingTests

| 함수 | 접근 |
| --- | --- |
| [[#SetUp]] | `public` |
| [[#TryPlan_FullSupplyUsesReferencePriceAndCapturesUnorderedProduct]] | `public` |
| [[#TryPlan_ShortageUsesMarginalBidAndProRatesBoundaryTieWithoutMutation]] | `public` |
| [[#TryPlan_HigherBidsExcludeLowerBidsAndUseLastWinningBid]] | `public` |
| [[#TryPlan_BelowReferenceBidsDoNotCompeteOrForceShortage]] | `public` |
| [[#TryPlan_BoundaryRemainderUsesOrdinalIds]] | `public` |
| [[#TryPlan_MinimumFillDropsInvalidSharesAndRedistributesWithinBoundary]] | `public` |
| [[#TryPlan_MinimumFillRedistributionNeverExceedsRemainingOrderQuantity]] | `public` |
| [[#TryPlan_AllBoundaryOrdersBelowMinimumProduceNoFills]] | `public` |
| [[#TryPlan_ZeroStockAndNoOrdersHaveReferenceClearingPrice]] | `public` |
| [[#TryPlan_IsInvariantUnderOrderProductAndSupplierInsertionOrder]] | `public` |
| [[#TryPlan_StructuralFailureChangesNothing]] | `public` |
| [[#TryPlan_AggregateReservationAboveBuyerBalanceFailsWithoutMutation]] | `public` |
| [[#TryPlan_ReservationOverflowReturnsFalse]] | `public` |
| [[#TryPlan_DemandOverflowReturnsFalseWithoutMutation]] | `public` |
| [[#MarketOrder_RejectsInvalidOrUnfundedValues]] | `public` |
| [[#MarketOrder_UsesInt64ForQuantityPriceProduct]] | `public` |
| [[#PlanAndReceiptCollectionsAreReadOnlyAndPreparationDoesNotCommit]] | `public` |
| [[#PrepareReceipts_EnumeratesFillsOnceWhenGroupingRecipients]] | `public` |
| [[#PrepareReceipts_RejectsFailedOrNullPreparationWithoutCommitting]] | `public` |
| [[#TrySettle_UsesClearingPriceThenCommitsReceiptsBeforeStatistics]] | `public` |
| [[#TrySettle_ReceiptPreparationFailureLeavesSettlementAndStatisticsUntouched]] | `public` |
| [[#TrySettle_PriorLegacyPurchaseRejectsBeforeAnySettlementMutation]] | `public` |
| [[#TrySettle_StaleProductPlanRejectsBeforeAnySettlementMutation]] | `public` |
| [[#AssertRejectedWithoutMutation]] | `private` |
| [[#Order]] | `private` |
| [[#Account]] | `private` |
| [[#Recipient]] | `private` |
| [[#Supply]] | `private` |
| [[#Plan]] | `private` |
| [[#TryPlan]] | `private` |
| [[#Items]] | `private` |
| [[#Number]] | `private` |
| [[#Balance]] | `private` |
| [[#FillSummary]] | `private` |
| [[#Result]] | `private` |
| [[#AssertResult]] | `private` |
| [[#SeedStatistics]] | `private` |
| [[#Snapshot]] | `private` |

### SetUp

테스트 전 데이터와 원래 값을 준비한다.

- **입력** 없음
- **출력** 없음

### TryPlan_FullSupplyUsesReferencePriceAndCapturesUnorderedProduct

Full Supply Uses Reference Price And Captures Unordered Product 동작을 검증한다.

- **입력** 없음
- **출력** 반환값 없음. NUnit이 단언 성공 여부를 기록

### TryPlan_ShortageUsesMarginalBidAndProRatesBoundaryTieWithoutMutation

Shortage Uses Marginal Bid And Pro Rates Boundary Tie Without Mutation 동작을 검증한다.

- **입력** 없음
- **출력** 반환값 없음. NUnit이 단언 성공 여부를 기록

### TryPlan_HigherBidsExcludeLowerBidsAndUseLastWinningBid

Higher Bids Exclude Lower Bids And Use Last Winning Bid 동작을 검증한다.

- **입력** 없음
- **출력** 반환값 없음. NUnit이 단언 성공 여부를 기록

### TryPlan_BelowReferenceBidsDoNotCompeteOrForceShortage

Below Reference Bids Do Not Compete Or Force Shortage 동작을 검증한다.

- **입력** 없음
- **출력** 반환값 없음. NUnit이 단언 성공 여부를 기록

### TryPlan_BoundaryRemainderUsesOrdinalIds

Boundary Remainder Uses Ordinal Ids 동작을 검증한다.

- **입력** 없음
- **출력** 반환값 없음. NUnit이 단언 성공 여부를 기록

### TryPlan_MinimumFillDropsInvalidSharesAndRedistributesWithinBoundary

Minimum Fill Drops Invalid Shares And Redistributes Within Boundary 동작을 검증한다.

- **입력** 없음
- **출력** 반환값 없음. NUnit이 단언 성공 여부를 기록

### TryPlan_MinimumFillRedistributionNeverExceedsRemainingOrderQuantity

Minimum Fill Redistribution Never Exceeds Remaining Order Quantity 동작을 검증한다.

- **입력** 없음
- **출력** 반환값 없음. NUnit이 단언 성공 여부를 기록

### TryPlan_AllBoundaryOrdersBelowMinimumProduceNoFills

All Boundary Orders Below Minimum Produce No Fills 동작을 검증한다.

- **입력** 없음
- **출력** 반환값 없음. NUnit이 단언 성공 여부를 기록

### TryPlan_ZeroStockAndNoOrdersHaveReferenceClearingPrice

Zero Stock And No Orders Have Reference Clearing Price 동작을 검증한다.

- **입력** 없음
- **출력** 반환값 없음. NUnit이 단언 성공 여부를 기록

### TryPlan_IsInvariantUnderOrderProductAndSupplierInsertionOrder

Is Invariant Under Order Product And Supplier Insertion Order 동작을 검증한다.

- **입력** 없음
- **출력** 반환값 없음. NUnit이 단언 성공 여부를 기록

### TryPlan_StructuralFailureChangesNothing

Structural Failure Changes Nothing 동작을 검증한다.

- **입력** `string failure` — 거부를 유도할 실패 조건
- **출력** 반환값 없음. NUnit이 단언 성공 여부를 기록

### TryPlan_AggregateReservationAboveBuyerBalanceFailsWithoutMutation

Aggregate Reservation Above Buyer Balance Fails Without Mutation 동작을 검증한다.

- **입력** 없음
- **출력** 반환값 없음. NUnit이 단언 성공 여부를 기록

### TryPlan_ReservationOverflowReturnsFalse

Reservation Overflow Returns False 동작을 검증한다.

- **입력** 없음
- **출력** 반환값 없음. NUnit이 단언 성공 여부를 기록

### TryPlan_DemandOverflowReturnsFalseWithoutMutation

Demand Overflow Returns False Without Mutation 동작을 검증한다.

- **입력** 없음
- **출력** 반환값 없음. NUnit이 단언 성공 여부를 기록

### MarketOrder_RejectsInvalidOrUnfundedValues

Rejects Invalid Or Unfunded Values 동작을 검증한다.

- **입력** `string invalid` — 실패 검증을 위해 주입할 비정상 조건
- **출력** 반환값 없음. NUnit이 단언 성공 여부를 기록

### MarketOrder_UsesInt64ForQuantityPriceProduct

Uses Int64 For Quantity Price Product 동작을 검증한다.

- **입력** 없음
- **출력** 반환값 없음. NUnit이 단언 성공 여부를 기록

### PlanAndReceiptCollectionsAreReadOnlyAndPreparationDoesNotCommit

Plan And Receipt Collections Are Read Only And Preparation Does Not Commit 동작을 검증한다.

- **입력** 없음
- **출력** 반환값 없음. NUnit이 단언 성공 여부를 기록

### PrepareReceipts_EnumeratesFillsOnceWhenGroupingRecipients

Enumerates Fills Once When Grouping Recipients 동작을 검증한다.

- **입력** 없음
- **출력** 반환값 없음. NUnit이 단언 성공 여부를 기록

### PrepareReceipts_RejectsFailedOrNullPreparationWithoutCommitting

Rejects Failed Or Null Preparation Without Committing 동작을 검증한다. NUnit이 선언된 입력 사례마다 같은 검증을 실행한다.

- **입력** `bool nullReceipt` — 수령 준비가 빈 수령 객체를 돌려주는 상황인지 여부
- **출력** 반환값 없음. NUnit이 단언 성공 여부를 기록

### TrySettle_UsesClearingPriceThenCommitsReceiptsBeforeStatistics

Uses Clearing Price Then Commits Receipts Before Statistics 동작을 검증한다.

- **입력** 없음
- **출력** 반환값 없음. NUnit이 단언 성공 여부를 기록

### TrySettle_ReceiptPreparationFailureLeavesSettlementAndStatisticsUntouched

Receipt Preparation Failure Leaves Settlement And Statistics Untouched 동작을 검증한다.

- **입력** 없음
- **출력** 반환값 없음. NUnit이 단언 성공 여부를 기록

### TrySettle_PriorLegacyPurchaseRejectsBeforeAnySettlementMutation

Prior Legacy Purchase Rejects Before Any Settlement Mutation 동작을 검증한다.

- **입력** 없음
- **출력** 반환값 없음. NUnit이 단언 성공 여부를 기록

### TrySettle_StaleProductPlanRejectsBeforeAnySettlementMutation

Stale Product Plan Rejects Before Any Settlement Mutation 동작을 검증한다.

- **입력** `string change` — 복원 거부 검증을 위해 적용할 변경 사례
- **출력** 반환값 없음. NUnit이 단언 성공 여부를 기록

### AssertRejectedWithoutMutation

Rejected Without Mutation 기대 조건 검사

- **입력** `object plan` — 검증·적용할 청산·정책·초기화 계획 · `MarketClearingRecipientProxy recipient` — 정산 후 체결 물량을 받을 수령자 · `string before` — 변경 전 비교용 상태 스냅샷
- **출력** 없음

### Order

Order 테스트 보조 작업을 처리한다.

- **입력**
  - `string id` — 객체를 식별하는 정수 또는 문자열
  - `int quantity` — 주문·출고·추가할 상품 수량
  - `int price` — 상품에 설정하거나 비교할 테스트 기준 단가
  - `int minimum` — 테스트 주문에 설정할 최소 체결 수량 (기본값 `1`)
  - `long? budget` — 주문에 사용할 금액 또는 화면이 편집하는 예산 정책 (기본값 `null`)
  - `object account` — 등록·검사·조회할 화폐 계좌 (기본값 `null`)
  - `object item` — 처리할 개별 컬렉션 항목 또는 상품명 (기본값 `null`)
  - `object recipient` — 정산 후 체결 물량을 받을 수령자 (기본값 `null`)
- **출력** `object` — 시장의 주문 계획 테스트에 전달할 구매 주문

### Account

`ReflectionTestHelpers.New("MoneyAccount", id, balance)` 값을 반환한다.

- **입력** `string id` — 객체를 식별하는 정수 또는 문자열 · `long balance` — 테스트 계좌의 시작 또는 검증 대상 잔액
- **출력** `object` — 생성한 테스트 화폐 계좌

### Recipient

`proxy` 값을 반환한다.

- **입력** `string id` — 객체를 식별하는 정수 또는 문자열
- **출력** `object` — 가짜 체결 수령자의 리플렉션 프록시

### Supply

Supply 테스트 보조 작업을 처리한다.

- **입력** `int amount` — 이체·구매·표시할 금액 또는 수량
- **출력** 없음

### Plan

Plan 조건을 검사한다.

- **입력** `object[] orders` — 청산 계획 또는 수령 검증에 사용하는 시장 주문 목록 · `object[] products` — 상품명별 상태 또는 대상 상품 이름 목록 (기본값 `null`)
- **출력** `object` — 검증할 상품별 청산 및 정산 계획

### TryPlan

Plan 테스트에서 해당 작업을 호출

- **입력** `object[] orders` — 청산 계획 또는 수령 검증에 사용하는 시장 주문 목록 · `object[] products` — 상품명별 상태 또는 대상 상품 이름 목록
- **출력**
  - `bool` — 개요의 작업이나 검사에 성공하면 `true`, 아니면 `false`
  - `out object plan` — 검증·적용할 청산·정책·초기화 계획
  - `out string error` — 검증이나 정산에 실패한 구체적인 사유

### Items

Items 테스트 보조 작업을 처리한다.

- **입력** `object plan` — 검증·적용할 청산·정책·초기화 계획 · `string property` — 조회할 프로퍼티명 또는 시작 보유 자산
- **출력** `IEnumerable<object>` — 입력 컬렉션 또는 해당 멤버를 객체 목록으로 변환한 결과

### Number

`(int)ReflectionTestHelpers.Get(obj, name)` 값을 반환한다.

- **입력** `object obj` — 동등성 비교에 사용하는 임의 객체 · `string name` — 대상 객체의 이름 또는 조회 키
- **출력** `int` — 읽어 온 정수형 테스트 멤버 값

### Balance

계좌의 잔액을 읽는다.

- **입력** `object account` — 등록·검사·조회할 화폐 계좌
- **출력** `long` — 테스트에서 기대값과 비교할 계좌 잔액

### FillSummary

Fill Summary 테스트 보조 작업을 처리한다.

- **입력** `object plan` — 검증·적용할 청산·정책·초기화 계획
- **출력** `string[]` — 체결마다 주문 ID·수량·단가를 기록한 문자열 배열

### Result

Result 테스트 보조 작업을 처리한다.

- **입력** `object plan` — 검증·적용할 청산·정책·초기화 계획 · `object item` — 처리할 개별 컬렉션 항목 또는 상품명
- **출력** `object` — 지정 상품에 해당하는 청산 결과

### AssertResult

Result 기대 조건 검사

- **입력**
  - `object result` — 검증할 정산 또는 계획 결과
  - `int requested` — 요청으로 들어온 상품 수량
  - `int sold` — 이번 주에 실제로 체결된 수량
  - `int available` — 현재 배분하거나 구매에 사용할 수 있는 양
  - `int price` — 상품에 설정하거나 비교할 테스트 기준 단가
  - `int next` — 새 재고 내용 또는 경계 추적의 다음 정점
- **출력** 없음

### SeedStatistics

Seed Statistics 테스트 보조 작업을 처리한다.

- **입력** 없음
- **출력** 없음

### Snapshot

실패 후 상태와 비교할 스냅샷을 보관한다.

- **입력** 없음
- **출력** `string` — 이후 검증에서 비교할 스냅샷

## MarketClearingRecipientProxy

| 함수 | 접근 |
| --- | --- |
| [[#Invoke (method, args)]] | `protected` |

### Invoke (method, args)

Invoke 테스트 보조 작업을 처리한다.

- **입력** `MethodInfo method` — 호출할 메서드 정보 또는 메서드 이름 · `object[] args` — 리플렉션으로 전달할 순서대로 나열한 함수 인수
- **출력** `object` — 리플렉션으로 호출한 메서드의 반환값

## SingleEnumerationListProxy

| 함수 | 접근 |
| --- | --- |
| [[#SingleEnumerationListProxy.Invoke (method, args)]] | `protected` |

### SingleEnumerationListProxy.Invoke (method, args)

Invoke 테스트 보조 작업을 처리한다.

- **입력** `MethodInfo method` — 호출할 메서드 정보 또는 메서드 이름 · `object[] args` — 리플렉션으로 전달할 순서대로 나열한 함수 인수
- **출력** `object` — 리플렉션으로 호출한 메서드의 반환값
