# EconomicEngine.cs

주민 식량 주문과 체결 수령을 준비하며 직접 구매 방식도 제공한다.

[대분류](../../../%EC%8A%A4%ED%81%AC%EB%A6%BD%ED%8A%B8%20%EB%8C%80%EB%B6%84%EB%A5%98.md) · [원본 C#](../../../../Assets/Scripts/Class/EconomicEngine.cs) · [관련 기능](../../../%EA%B5%AD%EA%B0%80%20%EA%B3%B5%EC%9C%A0%EC%8B%9C%EC%9E%A5%20%EA%B2%BD%EB%A7%A4%EC%99%80%20%EA%B0%80%EA%B2%A9%20%ED%98%95%EC%84%B1.md)

## 클래스와 형식

[[#EconomicEngine]] · [[#EconomicEngine.FoodOrderDraft]] · [[#EconomicEngine.PopulationFoodRecipient]] · [[#EconomicEngine.PopulationFoodRecipient.FoodReceipt]] · [[#PopulationMarketOrderBatch]]

## EconomicEngine

| 함수 | 접근 |
| --- | --- |
| [[#CollectFoodOrders (province, access, remainingBudgets)]] | `public` |
| [[#CollectFoodOrders (province, access, remainingBudgets, settings)]] | `public` |
| [[#ConsumeFoodsWeekly]] | `public` |
| [[#CalculateTotalFoodsNeedsFromNationMarket]] | `public` |
| [[#CalculateTotalFoodsNeeds]] | `public` |
| [[#ConsumeFoodFromMarket]] | `private` |
| [[#PurchaseCategoryForPopulation]] | `private` |
| [[#HasUniquePopulationParticipants]] | `private` |
| [[#ValidateMarketProducts]] | `private` |
| [[#ChooseFood]] | `private` |
| [[#QuantityToOrder]] | `private` |
| [[#FoodOrderId]] | `private` |
| [[#Escape]] | `private` |

### CollectFoodOrders (province, access, remainingBudgets)

가격, 재고, 상품 이름으로 주문할 식량 하나를 정한다. 필요량과 구매자의 남은 예산으로 주문을 제한하고 체결 수령자를 준비한다.

- **입력** `Province province` — 처리·표시할 지역 참조 또는 이름 · `MarketAccessContext access` — 시장 ID·상품 사전·원장을 담은 시장 접근 정보 · `IDictionary<MoneyAccount, long> remainingBudgets` — 주민 계좌별 가용 예산. 유효 식량 주문의 예약액만큼 갱신된다.
- **출력** `PopulationMarketOrderBatch` — 이번 주 주민 식량 주문과 대응 수령자 목록

### CollectFoodOrders (province, access, remainingBudgets, settings)

가격, 재고, 상품 이름으로 주문할 식량 하나를 정한다. 필요량과 구매자의 남은 예산으로 주문을 제한하고 체결 수령자를 준비한다.

- **입력**
  - `Province province` — 처리·표시할 지역 참조 또는 이름
  - `MarketAccessContext access` — 시장 ID·상품 사전·원장을 담은 시장 접근 정보
  - `IDictionary<MoneyAccount, long> remainingBudgets` — 주민 계좌별 가용 예산. 유효 식량 주문의 예약액만큼 갱신된다.
  - `MarketPriceSettings settings` — 경매 기준 단가와 다음 주 가격에 적용할 상한·평활화 설정
- **출력** `PopulationMarketOrderBatch` — 이번 주 주민 식량 주문과 대응 수령자 목록

### ConsumeFoodsWeekly

수도 연결 여부에 맞는 시장에서 주민 식량을 직접 구매한다.

- **입력** `Province province` — 처리·표시할 지역 참조 또는 이름 · `bool isConnectedToCapital` — 해당 지역이 수도로 도로 연결됐는지 여부
- **출력** 없음

### CalculateTotalFoodsNeedsFromNationMarket

국가 시장에서 주민 식량을 직접 구매한다.

- **입력** `Province province` — 처리·표시할 지역 참조 또는 이름
- **출력** 없음

### CalculateTotalFoodsNeeds

지역 시장에서 주민 식량을 직접 구매한다.

- **입력** `Province province` — 처리·표시할 지역 참조 또는 이름
- **출력** 없음

### ConsumeFoodFromMarket

식량 카테고리의 상품을 주민별로 구매하고 소비량을 적용한다.

- **입력** `Province province` — 처리·표시할 지역 참조 또는 이름 · `IDictionary<string, ProductState> market` — 상품을 담는 시장 객체 또는 상품 상태 사전
- **출력** 없음

### PurchaseCategoryForPopulation

필요량과 잔액이 허용하는 여러 상품의 직접 구매를 시도한다.

- **입력**
  - `ProvinceEthnicPop pop` — 주민 민족집단 또는 그 집단의 저장 데이터
  - `IReadOnlyList<string> products` — 구매 후보에 포함할 상품명 목록
  - `int needed` — 해당 집단의 아직 필요한 소비 수량
  - `IDictionary<string, ProductState> market` — 상품을 담는 시장 객체 또는 상품 상태 사전
- **출력** `int` — 해당 소비 단계에서 실제 구매한 수량

### HasUniquePopulationParticipants

주민 객체와 계좌 ID의 중복 및 원장 소유권을 검사한다.

- **입력** `IReadOnlyList<ProvinceEthnicPop> populations` — 주민 주문 참여 자격을 검사할 민족집단 목록 · `Province province` — 처리·표시할 지역 참조 또는 이름 · `MoneyLedger ledger` — 해당 계좌와 거래를 소유하는 통화 원장
- **출력** `bool` — 조건을 충족하면 `true`, 그렇지 않으면 `false`

### ValidateMarketProducts

상품 키와 상태의 일치 및 중복 여부를 검사한다.

- **입력** `Dictionary<string, ProductState> products` — 상품명별 상태 또는 대상 상품 이름 목록
- **출력** 없음

### ChooseFood

유효한 식량을 가격·재고·이름 순으로 비교해 선택한다.

- **입력** `IReadOnlyList<string> foodNames` — 식량 카테고리에 등록된 상품명 목록 · `Dictionary<string, ProductState> products` — 상품명별 상태 또는 대상 상품 이름 목록
- **출력** `ProductState` — 주민이 주문할 선택 상품. 후보가 없으면 `null`

### QuantityToOrder

식량 필요량과 가용 예산으로 주문 수량을 제한한다.

- **입력** `ProvinceEthnicPop population` — 주민 민족집단 또는 분대 인원수 · `ProductState product` — 거래·가격·재고를 처리할 상품 상태 · `long availableBudget` — 주문에 예약할 수 있는 잔액
- **출력** `int` — 필요량과 예산을 반영한 주문 수량

### FoodOrderId

시장 접근 ID, 계좌, 품목을 조합해 주문 식별자를 만든다.

- **입력** `string accessId` — 접근 시장의 안정적인 식별자 · `string accountId` — 계좌의 고유 문자열 ID · `string productName` — 조회하거나 주문할 상품명
- **출력** `string` — 시장·계좌·식량을 조합한 주문 ID

### Escape

문자열 앞에 길이를 붙인다.

- **입력** `string value` — 검증·변환·할당할 값
- **출력** `string` — 길이 접두사가 붙은 식별자 구성요소

## EconomicEngine.FoodOrderDraft

| 함수 | 접근 |
| --- | --- |
| [[#FoodOrderDraft (생성자)]] | `public` |

### FoodOrderDraft (생성자)

주민 주문 후보의 수량·한도가·예약액·수령자를 보관한다.

- **입력**
  - `string id` — 객체를 식별하는 정수 또는 문자열
  - `MoneyAccount buyer` — 구매 대금을 지불할 계좌
  - `ProductState product` — 거래·가격·재고를 처리할 상품 상태
  - `int quantity` — 주문·출고·추가할 상품 수량
  - `int maximumUnitPrice` — 구매자가 부담할 수 있는 상품 한 단위의 최고가
  - `long reservedBudget` — 해당 주문에 묶어 둔 최대 지출액
  - `PopulationFoodRecipient recipient` — 정산 후 체결 물량을 받을 수령자
- **출력** 생성한 `FoodOrderDraft` 인스턴스

## EconomicEngine.PopulationFoodRecipient

| 함수 | 접근 |
| --- | --- |
| [[#PopulationFoodRecipient (생성자)]] | `public` |
| [[#AddOrder]] | `internal` |
| [[#TryPrepareReceipt]] | `public` |
| [[#Commit (token, purchased)]] | `private` |
| [[#NextToken]] | `private` |

### PopulationFoodRecipient (생성자)

민족집단의 시장 수령 객체를 생성한다.

- **입력** `ProvinceEthnicPop population` — 주민 민족집단 또는 분대 인원수 · `string accessId` — 접근 시장의 안정적인 식별자
- **출력** 생성한 `PopulationFoodRecipient` 인스턴스

### AddOrder

수령자가 가지고 있는 주문과 해당 상품을 연결한다.

- **입력** `MarketOrder order` — 처리하거나 수령자에 연결할 시장 주문
- **출력** 없음

### TryPrepareReceipt

해당 수령자의 유효 체결 수량을 계산하고 수령을 준비한다.

- **입력** `IReadOnlyList<MarketOrderFill> fills` — 체결된 주문과 수량·단가의 목록
- **출력** `bool` — 개요의 작업이나 검사에 성공하면 `true`, 아니면 `false` · `out IPreparedMarketReceipt receipt` — 정산이 성공한 뒤 수령자가 확정할 수령 객체

### Commit (token, purchased)

준비 토큰이 유효할 때 식량 소비 결과를 적용한다.

- **입력** `long token` — 수령 준비의 재사용을 방지하는 토큰 · `int purchased` — 시장 구매로 확정된 수량
- **출력** 없음

### NextToken

준비 식별자를 증가시키고 최댓값에서는 1로 되돌린다.

- **입력** `long token` — 수령 준비의 재사용을 방지하는 토큰
- **출력** `long` — 다음 수령 준비에 사용할 토큰

## EconomicEngine.PopulationFoodRecipient.FoodReceipt

| 함수 | 접근 |
| --- | --- |
| [[#FoodReceipt (생성자)]] | `public` |
| [[#Commit (인수 없음)]] | `public` |

### FoodReceipt (생성자)

수령할 인구집단과 승인된 식량 수량을 묶는다.

- **입력** `PopulationFoodRecipient recipient` — 정산 후 체결 물량을 받을 수령자 · `long token` — 수령 준비의 재사용을 방지하는 토큰 · `int purchased` — 시장 구매로 확정된 수량
- **출력** 생성한 `FoodReceipt` 인스턴스

### Commit (인수 없음)

준비된 주민 식량 수령을 한 번 적용한다.

- **입력** 없음
- **출력** 없음

## PopulationMarketOrderBatch

| 함수 | 접근 |
| --- | --- |
| [[#PopulationMarketOrderBatch (생성자)]] | `public` |

### PopulationMarketOrderBatch (생성자)

주문과 수령자 목록을 읽기 전용으로 보관한다.

- **입력** `IEnumerable<MarketOrder> orders` — 청산 계획 또는 수령 검증에 사용하는 시장 주문 목록 · `IEnumerable<IMarketOrderRecipient> recipients` — 체결 수령을 검증할 시장 수령자 목록
- **출력** 생성한 `PopulationMarketOrderBatch` 인스턴스
