# ConstructionProcurementTests.cs

건설 시장 주문·자재 확보와 실패 처리

[대분류](../../../%EC%8A%A4%ED%81%AC%EB%A6%BD%ED%8A%B8%20%EB%8C%80%EB%B6%84%EB%A5%98.md) · [원본 C#](../../../../Assets/Tests/EditMode/ConstructionProcurementTests.cs) · [관련 기능](../../../EditMode%20%ED%85%8C%EC%8A%A4%ED%8A%B8%20%C2%B7%20%EA%B1%B4%EC%84%A4%EA%B3%BC%20%EC%A0%80%EC%9E%A5.md)

## 클래스와 형식

[[#ConstructionProcurementTests]] · [[#ConstructionProcurementTests.Context]]

## ConstructionProcurementTests

| 함수 | 접근 |
| --- | --- |
| [[#ClearRecipes]] | `public` |
| [[#CollectOrders_ConfiguredTenPercentCapLimitsBidAndReservation]] | `public` |
| [[#CollectOrders_ReservesInvestorBudgetAcrossProjectsAndMaterials]] | `public` |
| [[#CollectOrders_UsesCapturedAccessAfterProvinceAccessDrifts]] | `public` |
| [[#Recipient_OnePreparedReceiptCommitsAllProjectMaterialsAndSpending]] | `public` |
| [[#Recipient_SupersededReceiptsCommitWithoutThrowingAndOnlyCurrentReceiptApplies]] | `public` |
| [[#Recipient_InvalidatedContractReceiptCommitDoesNotThrowOrApplyMaterials]] | `public` |
| [[#SharedNationalStock_IsSplitAcrossProvincesIndependentOfInputOrder]] | `public` |
| [[#OneStockRemainder_GoesToStableProjectId]] | `public` |
| [[#SameInvestor_BudgetIsWeightedAcrossProjectsAndItemsBeforeStockAllocation]] | `public` |
| [[#DifferentInvestors_HaveIndependentGrossBudgets]] | `public` |
| [[#PriceIncrease_ReducesAffordableQuantityWithoutChangingRequirement]] | `public` |
| [[#UnaffordableOrUnavailableMaterials_WaitSuccessfullyWithoutMutation]] | `public` |
| [[#MissingMaterial_IsExcludedFromBudgetButRetainedInContract]] | `public` |
| [[#ScarceItemBudget_IsNotRedistributedAfterStockAllocation]] | `public` |
| [[#FractionalProjectBudgets_RetainUnallocatedCurrency]] | `public` |
| [[#ProjectAndProductNamesContainingSeparators_DoNotCollideInBatch]] | `public` |
| [[#EmptyBatchAndMaterialFreeProject_AreSuccessfulNoOps]] | `public` |
| [[#InvalidBatch_LeavesEveryProjectMoneyAndMarketUnchanged]] | `public` |
| [[#PriorAcquisition_IsCumulativeAndNeverPurchasedAgain]] | `public` |
| [[#IsolatedProvince_UsesItsLocalMarket]] | `public` |
| [[#Get]] | `private` |
| [[#Set]] | `private` |
| [[#Amount]] | `private` |
| [[#OrderSummary]] | `private` |
| [[#PrepareReceipt]] | `private` |
| [[#CommitReceipt]] | `private` |
| [[#Acquire]] | `private` |

### ClearRecipes

Clear Recipes 테스트 보조 작업을 처리한다.

- **입력** 없음
- **출력** 없음

### CollectOrders_ConfiguredTenPercentCapLimitsBidAndReservation

Configured Ten Percent Cap Limits Bid And Reservation 동작을 검증한다.

- **입력** 없음
- **출력** 반환값 없음. NUnit이 단언 성공 여부를 기록

### CollectOrders_ReservesInvestorBudgetAcrossProjectsAndMaterials

Reserves Investor Budget Across Projects And Materials 동작을 검증한다.

- **입력** 없음
- **출력** 반환값 없음. NUnit이 단언 성공 여부를 기록

### CollectOrders_UsesCapturedAccessAfterProvinceAccessDrifts

Uses Captured Access After Province Access Drifts 동작을 검증한다.

- **입력** 없음
- **출력** 반환값 없음. NUnit이 단언 성공 여부를 기록

### Recipient_OnePreparedReceiptCommitsAllProjectMaterialsAndSpending

One Prepared Receipt Commits All Project Materials And Spending 동작을 검증한다.

- **입력** 없음
- **출력** 반환값 없음. NUnit이 단언 성공 여부를 기록

### Recipient_SupersededReceiptsCommitWithoutThrowingAndOnlyCurrentReceiptApplies

Superseded Receipts Commit Without Throwing And Only Current Receipt Applies 동작을 검증한다.

- **입력** 없음
- **출력** 반환값 없음. NUnit이 단언 성공 여부를 기록

### Recipient_InvalidatedContractReceiptCommitDoesNotThrowOrApplyMaterials

Invalidated Contract Receipt Commit Does Not Throw Or Apply Materials 동작을 검증한다.

- **입력** 없음
- **출력** 반환값 없음. NUnit이 단언 성공 여부를 기록

### SharedNationalStock_IsSplitAcrossProvincesIndependentOfInputOrder

Is Split Across Provinces Independent Of Input Order 동작을 검증한다. NUnit이 선언된 입력 사례마다 같은 검증을 실행한다.

- **입력** `bool reverse` — 입력 순서를 역순으로 바꾸어 실행할지 여부
- **출력** 반환값 없음. NUnit이 단언 성공 여부를 기록

### OneStockRemainder_GoesToStableProjectId

Goes To Stable Project Id 동작을 검증한다. NUnit이 선언된 입력 사례마다 같은 검증을 실행한다.

- **입력** `bool reverse` — 입력 순서를 역순으로 바꾸어 실행할지 여부
- **출력** 반환값 없음. NUnit이 단언 성공 여부를 기록

### SameInvestor_BudgetIsWeightedAcrossProjectsAndItemsBeforeStockAllocation

Budget Is Weighted Across Projects And Items Before Stock Allocation 동작을 검증한다.

- **입력** 없음
- **출력** 반환값 없음. NUnit이 단언 성공 여부를 기록

### DifferentInvestors_HaveIndependentGrossBudgets

Have Independent Gross Budgets 동작을 검증한다.

- **입력** 없음
- **출력** 반환값 없음. NUnit이 단언 성공 여부를 기록

### PriceIncrease_ReducesAffordableQuantityWithoutChangingRequirement

Reduces Affordable Quantity Without Changing Requirement 동작을 검증한다.

- **입력** 없음
- **출력** 반환값 없음. NUnit이 단언 성공 여부를 기록

### UnaffordableOrUnavailableMaterials_WaitSuccessfullyWithoutMutation

Wait Successfully Without Mutation 동작을 검증한다. NUnit이 선언된 입력 사례마다 같은 검증을 실행한다.

- **입력** `long balance` — 테스트 계좌의 시작 또는 검증 대상 잔액 · `int price` — 상품에 설정하거나 비교할 테스트 기준 단가 · `int stock` — 개별 상품에 설정하거나 비교할 보유 수량
- **출력** 반환값 없음. NUnit이 단언 성공 여부를 기록

### MissingMaterial_IsExcludedFromBudgetButRetainedInContract

Is Excluded From Budget But Retained In Contract 동작을 검증한다.

- **입력** 없음
- **출력** 반환값 없음. NUnit이 단언 성공 여부를 기록

### ScarceItemBudget_IsNotRedistributedAfterStockAllocation

Is Not Redistributed After Stock Allocation 동작을 검증한다.

- **입력** 없음
- **출력** 반환값 없음. NUnit이 단언 성공 여부를 기록

### FractionalProjectBudgets_RetainUnallocatedCurrency

Retain Unallocated Currency 동작을 검증한다.

- **입력** 없음
- **출력** 반환값 없음. NUnit이 단언 성공 여부를 기록

### ProjectAndProductNamesContainingSeparators_DoNotCollideInBatch

Do Not Collide In Batch 동작을 검증한다.

- **입력** 없음
- **출력** 반환값 없음. NUnit이 단언 성공 여부를 기록

### EmptyBatchAndMaterialFreeProject_AreSuccessfulNoOps

Are Successful No Ops 동작을 검증한다.

- **입력** 없음
- **출력** 반환값 없음. NUnit이 단언 성공 여부를 기록

### InvalidBatch_LeavesEveryProjectMoneyAndMarketUnchanged

Leaves Every Project Money And Market Unchanged 동작을 검증한다.

- **입력** `string invalid` — 실패 검증을 위해 주입할 비정상 조건
- **출력** 반환값 없음. NUnit이 단언 성공 여부를 기록

### PriorAcquisition_IsCumulativeAndNeverPurchasedAgain

Is Cumulative And Never Purchased Again 동작을 검증한다.

- **입력** 없음
- **출력** 반환값 없음. NUnit이 단언 성공 여부를 기록

### IsolatedProvince_UsesItsLocalMarket

Uses Its Local Market 동작을 검증한다.

- **입력** 없음
- **출력** 반환값 없음. NUnit이 단언 성공 여부를 기록

### Get

`ReflectionTestHelpers.Get(o, name)` 값을 반환한다.

- **입력** `object o` — 리플렉션으로 읽거나 저장할 테스트 객체 · `string name` — 대상 객체의 이름 또는 조회 키
- **출력** `object` — 지정한 객체나 형식에서 리플렉션으로 읽은 값

### Set

`ReflectionTestHelpers.Set(o, name, value)` 값을 반환한다.

- **입력** `object o` — 리플렉션으로 읽거나 저장할 테스트 객체 · `string name` — 대상 객체의 이름 또는 조회 키 · `object value` — 검증·변환·할당할 값
- **출력** 없음

### Amount

Amount 테스트 보조 작업을 처리한다.

- **입력** `object project` — 주문을 준비 중인 건설 프로젝트 · `string item` — 처리할 개별 컬렉션 항목 또는 상품명
- **출력** `long` — 해당 계약 자재 장부에서 읽은 품목 수량

### OrderSummary

Order Summary 테스트 보조 작업을 처리한다.

- **입력** `object order` — 처리하거나 수령자에 연결할 시장 주문
- **출력** `string` — 주문의 ID·수량·최대 단가·예약 예산 요약 문자열

### PrepareReceipt

Prepare Receipt 조건을 검사한다.

- **입력** `object recipient` — 정산 후 체결 물량을 받을 수령자 · `object fills` — 체결된 주문과 수량·단가의 목록
- **출력** `object` — 체결 수령을 검증한 뒤 준비한 수령 계획

### CommitReceipt

`receipt.GetType().GetMethod("Commit").Invoke(receipt, null)` 값을 반환한다.

- **입력** `object receipt` — 검증을 통과해 확정 대기 중인 수령 계획
- **출력** 없음

### Acquire

Acquire 조건을 검사한다.

- **입력** `object project` — 주문을 준비 중인 건설 프로젝트 · `long spending` — 자재 구매로 지출했거나 지출할 금액 · `params (string Name, long Amount)[] items` — 이름과 수량을 가진 복수의 테스트 품목
- **출력** 없음

## ConstructionProcurementTests.Context

| 함수 | 접근 |
| --- | --- |
| [[#Context (생성자)]] | `public` |
| [[#Register]] | `private` |
| [[#Investor]] | `public` |
| [[#Product]] | `public` |
| [[#Project]] | `public` |
| [[#ProjectFor]] | `public` |
| [[#Seal]] | `public` |
| [[#Process]] | `public` |
| [[#Collect]] | `public` |
| [[#CaptureAccess]] | `public` |
| [[#CollectWithAccess]] | `public` |
| [[#CollectWithSettings (settings, budgets, project)]] | `public` |
| [[#CollectWithSettings (settings, budgets, projects, access)]] | `private` |
| [[#Snapshot]] | `public` |

### Context (생성자)

비교나 실행에 쓸 테스트 데이터를 초기화한다.

- **입력** `long balance` — 테스트 계좌의 시작 또는 검증 대상 잔액
- **출력** 생성한 `Context` 인스턴스

### Register

Register 조건을 검사한다.

- **입력** `object account` — 등록·검사·조회할 화폐 계좌
- **출력** 없음

### Investor

`investor` 값을 반환한다.

- **입력** `string id` — 객체를 식별하는 정수 또는 문자열 · `long balance` — 테스트 계좌의 시작 또는 검증 대상 잔액
- **출력** `object` — 계약을 발주할 투자 계좌를 가진 테스트 주체

### Product

`product` 값을 반환한다.

- **입력**
  - `string name` — 대상 객체의 이름 또는 조회 키
  - `int price` — 상품에 설정하거나 비교할 테스트 기준 단가
  - `int stock` — 개별 상품에 설정하거나 비교할 보유 수량
  - `object supplier` — 재고를 소유하고 판매대금을 받을 공급자 계좌 (기본값 `null`)
- **출력** `object` — 생성하거나 조회한 테스트 상품의 가격·재고 상태

### Project

`ProjectFor(Nation, id, items)` 값을 반환한다.

- **입력** `string id` — 객체를 식별하는 정수 또는 문자열 · `params (string Name, int Amount)[] items` — 이름과 수량을 가진 복수의 테스트 품목
- **출력** `object` — 테스트 발주자에게 연결된 공사 계약

### ProjectFor

Project For 테스트 보조 작업을 처리한다.

- **입력** `object investor` — 발주 비용을 부담하며 완공 후 소유권을 받는 주체 · `string id` — 객체를 식별하는 정수 또는 문자열 · `params (string Name, int Amount)[] items` — 이름과 수량을 가진 복수의 테스트 품목
- **출력** `object` — 지정한 투자자와 필요 자재로 만든 테스트 공사 계약

### Seal

`InitialTransactions`을 갱신한다.

- **입력** 없음
- **출력** 없음

### Process

Process 조건을 검사한다.

- **입력** `params object[] projects` — 시장에서 자재 구매를 처리할 프로젝트 목록
- **출력** `bool` — 개요의 작업이나 검사에 성공하면 `true`, 아니면 `false`

### Collect

`CollectWithAccess(CaptureAccess(), out budgets, projects)` 값을 반환한다.

- **입력** `params object[] projects` — 시장에서 자재 구매를 처리할 프로젝트 목록
- **출력** `IReadOnlyList<object>` — 조달에서 수집한 자재 주문 목록 · `out IDictionary budgets` — 계좌별로 아직 예약할 수 있는 예산 사전

### CaptureAccess

Access 비교할 현재 값을 기록

- **입력** 없음
- **출력** `object` — 테스트 시장 ID·상품·원장으로 구성한 시장 접근 정보

### CollectWithAccess

`CollectWithSettings(null, out budgets, projects, access)` 값을 반환한다.

- **입력** `object access` — 시장 ID·상품 사전·원장을 담은 시장 접근 정보 · `params object[] projects` — 시장에서 자재 구매를 처리할 프로젝트 목록
- **출력** `IReadOnlyList<object>` — 지정 시장 접근 정보로 수집한 자재 주문 목록 · `out IDictionary budgets` — 계좌별로 아직 예약할 수 있는 예산 사전

### CollectWithSettings (settings, budgets, project)

Collect With Settings 테스트 보조 작업을 처리한다.

- **입력** `object settings` — 시장 가격 한도나 외곽선 패스를 정하는 설정 · `object project` — 주문을 준비 중인 건설 프로젝트
- **출력** `IReadOnlyList<object>` — 가격 설정을 적용해 수집한 자재 주문 목록 · `out IDictionary budgets` — 계좌별로 아직 예약할 수 있는 예산 사전

### CollectWithSettings (settings, budgets, projects, access)

Collect With Settings 조건을 검사한다.

- **입력** `object settings` — 시장 가격 한도나 외곽선 패스를 정하는 설정 · `object[] projects` — 시장에서 자재 구매를 처리할 프로젝트 목록 · `object access` — 시장 ID·상품 사전·원장을 담은 시장 접근 정보
- **출력** `IReadOnlyList<object>` — 가격 설정을 적용해 수집한 자재 주문 목록 · `out IDictionary budgets` — 계좌별로 아직 예약할 수 있는 예산 사전

### Snapshot

실패 후 상태와 비교할 스냅샷을 보관한다.

- **입력** `params object[] projects` — 시장에서 자재 구매를 처리할 프로젝트 목록
- **출력** `string` — 이후 검증에서 비교할 스냅샷
