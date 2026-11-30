# MarketInventoryTests.cs

공급자별 시장 재고와 판매 비례 배분

[대분류](../../../%EC%8A%A4%ED%81%AC%EB%A6%BD%ED%8A%B8%20%EB%8C%80%EB%B6%84%EB%A5%98.md) · [원본 C#](../../../../Assets/Tests/EditMode/MarketInventoryTests.cs) · [관련 기능](../../../EditMode%20%ED%85%8C%EC%8A%A4%ED%8A%B8%20%C2%B7%20%EA%B2%BD%EC%A0%9C%EC%99%80%20%EC%8B%9C%EC%9E%A5.md)

## MarketInventoryTests

| 함수 | 접근 |
| --- | --- |
| [[#ProductState_PlanAndCommitSale_PreservesSupplierLotsAndReconcilesStock]] | `public` |
| [[#ProductState_PlanSale_AssignsEqualFractionalRemainderBySupplierAccountId]] | `public` |
| [[#ProductState_CommitSale_RejectsStalePlanWithoutMutatingAnyLot]] | `public` |
| [[#ProductState_CommitSale_RejectsForgedNonProportionalAllocationWithoutMutation]] | `public` |
| [[#ProductState_CommitSale_RejectsPlanStaleAfterInventoryChangesWithoutMutation]] | `public` |
| [[#ProductState_AddSupply_RejectsInvalidLotsWithoutMutation]] | `public` |
| [[#ProductState_TransferAllStockTo_MovesEverySupplierLotAndClearsSource]] | `public` |
| [[#Province_ProduceGoodsWeekly_AttributesBasicFoodToPopulationsWithoutChangingMoney]] | `public` |
| [[#AddPopulation]] | `private` |
| [[#Call]] | `private` |
| [[#Items]] | `private` |
| [[#SaleQuantities]] | `private` |
| [[#LotQuantities]] | `private` |
| [[#AccountId]] | `private` |
| [[#AccountBalance]] | `private` |
| [[#AssertReconciled]] | `private` |

### ProductState_PlanAndCommitSale_PreservesSupplierLotsAndReconcilesStock

Plan And Commit Sale · Preserves Supplier Lots And Reconciles Stock 동작을 검증한다.

- **입력** 없음
- **출력** 반환값 없음. NUnit이 단언 성공 여부를 기록

### ProductState_PlanSale_AssignsEqualFractionalRemainderBySupplierAccountId

Plan Sale · Assigns Equal Fractional Remainder By Supplier Account Id 동작을 검증한다.

- **입력** 없음
- **출력** 반환값 없음. NUnit이 단언 성공 여부를 기록

### ProductState_CommitSale_RejectsStalePlanWithoutMutatingAnyLot

Commit Sale · Rejects Stale Plan Without Mutating Any Lot 동작을 검증한다.

- **입력** 없음
- **출력** 반환값 없음. NUnit이 단언 성공 여부를 기록

### ProductState_CommitSale_RejectsForgedNonProportionalAllocationWithoutMutation

Commit Sale · Rejects Forged Non Proportional Allocation Without Mutation 동작을 검증한다.

- **입력** 없음
- **출력** 반환값 없음. NUnit이 단언 성공 여부를 기록

### ProductState_CommitSale_RejectsPlanStaleAfterInventoryChangesWithoutMutation

Commit Sale · Rejects Plan Stale After Inventory Changes Without Mutation 동작을 검증한다.

- **입력** 없음
- **출력** 반환값 없음. NUnit이 단언 성공 여부를 기록

### ProductState_AddSupply_RejectsInvalidLotsWithoutMutation

Add Supply · Rejects Invalid Lots Without Mutation 동작을 검증한다.

- **입력** 없음
- **출력** 반환값 없음. NUnit이 단언 성공 여부를 기록

### ProductState_TransferAllStockTo_MovesEverySupplierLotAndClearsSource

Transfer All Stock To · Moves Every Supplier Lot And Clears Source 동작을 검증한다.

- **입력** 없음
- **출력** 반환값 없음. NUnit이 단언 성공 여부를 기록

### Province_ProduceGoodsWeekly_AttributesBasicFoodToPopulationsWithoutChangingMoney

Produce Goods Weekly · Attributes Basic Food To Populations Without Changing Money 동작을 검증한다.

- **입력** 없음
- **출력** 반환값 없음. NUnit이 단언 성공 여부를 기록

### AddPopulation

Population 테스트 대상에 추가

- **입력**
  - `object province` — 처리·표시할 지역 참조 또는 이름
  - `string cultureName` — 테스트 집단에 줄 문화 이름
  - `int count` — 입력 데이터 수 또는 검사할 UI 수량 표시 컴포넌트
  - `long balance` — 테스트 계좌의 시작 또는 검증 대상 잔액
- **출력** `object` — 지역에 추가한 테스트 민족집단

### Call

지정한 인스턴스 메서드를 리플렉션으로 호출한다.

- **입력** `object instance` — 검사하거나 리플렉션으로 호출할 테스트 객체 · `string name` — 대상 객체의 이름 또는 조회 키 · `params object[] arguments` — 리플렉션으로 전달할 순서대로 나열한 함수 인수
- **출력** `object` — 리플렉션으로 호출한 메서드의 반환값

### Items

`((IEnumerable)value).Cast<object>().ToList()` 값을 반환한다.

- **입력** `object value` — 검증·변환·할당할 값
- **출력** `IReadOnlyList<object>` — 입력 컬렉션 또는 해당 멤버를 객체 목록으로 변환한 결과

### SaleQuantities

Sale Quantities 테스트 보조 작업을 처리한다.

- **입력** `IEnumerable<object> sale` — 판매자 계좌별로 차감할 물량 계획
- **출력** `Dictionary<string, int>` — 공급자 ID로 조회할 수 있는 판매 분량 사전

### LotQuantities

Lot Quantities 테스트 보조 작업을 처리한다.

- **입력** `object product` — 거래·가격·재고를 처리할 상품 상태
- **출력** `Dictionary<string, int>` — 공급자 계좌 ID별 상품 재고 수량 사전

### AccountId

계좌의 식별자를 읽는다.

- **입력** `object populationOrAccount` — 계좌 ID를 읽을 주민 또는 계좌
- **출력** `string` — 대상 주민 또는 계좌의 문자열 ID

### AccountBalance

경제 주체 계좌의 잔액을 읽는다.

- **입력** `object population` — 주민 민족집단 또는 분대 인원수
- **출력** `long` — 테스트에서 기대값과 비교할 계좌 잔액

### AssertReconciled

Reconciled 기대 조건 검사

- **입력** `object product` — 거래·가격·재고를 처리할 상품 상태 · `int expectedStock` — 검증에서 기대하는 재고량
- **출력** 없음
