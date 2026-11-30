# BuildingProductionEconomyTests.cs

노동·재고 한도에 따른 건물 생산

[대분류](../../../%EC%8A%A4%ED%81%AC%EB%A6%BD%ED%8A%B8%20%EB%8C%80%EB%B6%84%EB%A5%98.md) · [원본 C#](../../../../Assets/Tests/EditMode/BuildingProductionEconomyTests.cs) · [관련 기능](../../../EditMode%20%ED%85%8C%EC%8A%A4%ED%8A%B8%20%C2%B7%20%EA%B2%BD%EC%A0%9C%EC%99%80%20%EC%8B%9C%EC%9E%A5.md)

## 클래스와 형식

[[#BuildingProductionEconomyTests]] · [[#BuildingProductionEconomyTests.ProductionContext]]

## BuildingProductionEconomyTests

| 함수 | 접근 |
| --- | --- |
| [[#RemoveTestRecipe]] | `public` |
| [[#ProduceGoodsWeekly_WithMarketStockButEmptyInputInventoryProducesNothingAndChangesNoSettlementState]] | `public` |
| [[#ProduceGoodsWeekly_WithMissingComplementaryStoredInputLeavesAllInputsAndOutputUnchanged]] | `public` |
| [[#ProduceGoodsWeekly_ConsumesCompleteStoredRecipeAndLeavesRemainders]] | `public` |
| [[#ProduceGoodsWeekly_WithUnrepresentableOutputQuantityPreservesStoredInputs]] | `public` |
| [[#ProduceGoodsWeekly_WithZeroInputsRetainsContinuousProduction]] | `public` |
| [[#ProduceGoodsWeekly_InputRecipeUsesExactIntegerLaborCapacityAtLongBoundary]] | `public` |
| [[#CreateContext]] | `private` |
| [[#AddSeller]] | `private` |
| [[#RestoreInputs]] | `private` |
| [[#InputQuantities]] | `private` |
| [[#AddProduct]] | `private` |
| [[#Products]] | `private` |
| [[#LotQuantities]] | `private` |
| [[#AccountId]] | `private` |
| [[#Balance]] | `private` |
| [[#TransactionCount]] | `private` |
| [[#GetInt]] | `private` |
| [[#GetLong]] | `private` |
| [[#Call]] | `private` |

### RemoveTestRecipe

Test Recipe 테스트 상태에서 제거

- **입력** 없음
- **출력** 없음

### ProduceGoodsWeekly_WithMarketStockButEmptyInputInventoryProducesNothingAndChangesNoSettlementState

With Market Stock But Empty Input Inventory Produces Nothing And Changes No Settlement State 동작을 검증한다.

- **입력** 없음
- **출력** 반환값 없음. NUnit이 단언 성공 여부를 기록

### ProduceGoodsWeekly_WithMissingComplementaryStoredInputLeavesAllInputsAndOutputUnchanged

With Missing Complementary Stored Input Leaves All Inputs And Output Unchanged 동작을 검증한다.

- **입력** 없음
- **출력** 반환값 없음. NUnit이 단언 성공 여부를 기록

### ProduceGoodsWeekly_ConsumesCompleteStoredRecipeAndLeavesRemainders

Consumes Complete Stored Recipe And Leaves Remainders 동작을 검증한다.

- **입력** 없음
- **출력** 반환값 없음. NUnit이 단언 성공 여부를 기록

### ProduceGoodsWeekly_WithUnrepresentableOutputQuantityPreservesStoredInputs

With Unrepresentable Output Quantity Preserves Stored Inputs 동작을 검증한다.

- **입력** 없음
- **출력** 반환값 없음. NUnit이 단언 성공 여부를 기록

### ProduceGoodsWeekly_WithZeroInputsRetainsContinuousProduction

With Zero Inputs Retains Continuous Production 동작을 검증한다.

- **입력** 없음
- **출력** 반환값 없음. NUnit이 단언 성공 여부를 기록

### ProduceGoodsWeekly_InputRecipeUsesExactIntegerLaborCapacityAtLongBoundary

Input Recipe Uses Exact Integer Labor Capacity At Long Boundary 동작을 검증한다.

- **입력** 없음
- **출력** 반환값 없음. NUnit이 단언 성공 여부를 기록

### CreateContext

Context 테스트 데이터 구성

- **입력**
  - `Dictionary<string, int> requiredItems` — 품목별 테스트 투입재 필요량
  - `Dictionary<string, int> producedItems` — 테스트 레시피의 품목별 산출 수량
  - `long initialCapital` — 테스트 건물 또는 레시피의 초기 운영자금 (기본값 `10L`)
  - `long currentWorkers` — 초기화 시 배정할 현재 노동자 수 (기본값 `2L`)
  - `long workerNeeded` — 해당 건물 한 레벨에 필요한 노동자 수 (기본값 `1L`)
- **출력** `ProductionContext` — 계좌·시장·지역 등 테스트에 필요한 상태를 준비한 객체

### AddSeller

Seller 테스트 대상에 추가

- **입력** `ProductionContext context` — 테스트 시나리오에서 공유하는 구매자·시장·원장 등의 상태 · `string id` — 객체를 식별하는 정수 또는 문자열
- **출력** `object` — 원장에 등록한 테스트 판매자 계좌

### RestoreInputs

Inputs 테스트와 공유한 값 복원

- **입력** `object building` — 처리 대상 지역 건물 · `IReadOnlyDictionary<string, long> quantities` — 품목 또는 주문별 반영 대상 수량
- **출력** 없음

### InputQuantities

Input Quantities 테스트 보조 작업을 처리한다.

- **입력** `object building` — 처리 대상 지역 건물
- **출력** `Dictionary<string, long>` — 건물 투입재 품목별 재고 수량 사전

### AddProduct

Product 테스트 대상에 추가

- **입력**
  - `ProductionContext context` — 테스트 시나리오에서 공유하는 구매자·시장·원장 등의 상태
  - `string name` — 대상 객체의 이름 또는 조회 키
  - `int price` — 상품에 설정하거나 비교할 테스트 기준 단가
  - `object supplier` — 재고를 소유하고 판매대금을 받을 공급자 계좌
  - `int quantity` — 주문·출고·추가할 상품 수량
- **출력** `object` — 해당 시장에 등록한 상품 상태

### Products

Products 테스트 보조 작업을 처리한다.

- **입력** `ProductionContext context` — 테스트 시나리오에서 공유하는 구매자·시장·원장 등의 상태
- **출력** `IDictionary` — 시장의 상품명별 상품 상태 사전

### LotQuantities

Lot Quantities 테스트 보조 작업을 처리한다.

- **입력** `object product` — 거래·가격·재고를 처리할 상품 상태
- **출력** `Dictionary<string, int>` — 공급자 계좌 ID별 상품 재고 수량 사전

### AccountId

계좌의 식별자를 읽는다.

- **입력** `object owner` — 해당 상태 또는 계획을 소유하는 객체
- **출력** `string` — 대상 주민 또는 계좌의 문자열 ID

### Balance

계좌의 잔액을 읽는다.

- **입력** `object owner` — 해당 상태 또는 계획을 소유하는 객체
- **출력** `long` — 테스트에서 기대값과 비교할 계좌 잔액

### TransactionCount

원장의 거래 기록 개수를 읽는다.

- **입력** `object ledger` — 해당 계좌와 거래를 소유하는 통화 원장
- **출력** `int` — 테스트에서 기대값과 비교할 거래 기록 수

### GetInt

Int 테스트 값 조회

- **입력** `object instance` — 검사하거나 리플렉션으로 호출할 테스트 객체 · `string member` — 리플렉션으로 접근할 멤버 이름
- **출력** `int` — 지정한 객체나 형식에서 리플렉션으로 읽은 값

### GetLong

Long 테스트 값 조회

- **입력** `object instance` — 검사하거나 리플렉션으로 호출할 테스트 객체 · `string member` — 리플렉션으로 접근할 멤버 이름
- **출력** `long` — 지정한 객체나 형식에서 리플렉션으로 읽은 값

### Call

지정한 인스턴스 메서드를 리플렉션으로 호출한다.

- **입력** `object instance` — 검사하거나 리플렉션으로 호출할 테스트 객체 · `string method` — 호출할 메서드 정보 또는 메서드 이름 · `params object[] arguments` — 리플렉션으로 전달할 순서대로 나열한 함수 인수
- **출력** `object` — 리플렉션으로 호출한 메서드의 반환값

## BuildingProductionEconomyTests.ProductionContext

| 함수 | 접근 |
| --- | --- |
| [[#ProductionContext (생성자)]] | `public` |

### ProductionContext (생성자)

비교나 실행에 쓸 테스트 데이터를 초기화한다.

- **입력**
  - `object nation` — 조회·갱신·설정할 대상 국가
  - `object province` — 처리·표시할 지역 참조 또는 이름
  - `object market` — 상품을 담는 시장 객체 또는 상품 상태 사전
  - `object building` — 처리 대상 지역 건물
  - `object ledger` — 해당 계좌와 거래를 소유하는 통화 원장
- **출력** 생성한 `ProductionContext` 인스턴스
