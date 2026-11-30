# MarketSettlement.cs

직접 구매와 경매 정산의 결제·세금·재고 반영을 처리한다.

[대분류](../../../%EC%8A%A4%ED%81%AC%EB%A6%BD%ED%8A%B8%20%EB%8C%80%EB%B6%84%EB%A5%98.md) · [원본 C#](../../../../Assets/Scripts/Class/MarketSettlement.cs) · [관련 기능](../../../%ED%99%94%ED%8F%90%20%EC%88%9C%ED%99%98%20%EB%B0%8F%20%EA%B2%BD%EC%A0%9C%20%EC%8B%9C%EC%8A%A4%ED%85%9C%20%EA%B5%AC%ED%98%84%20%ED%98%84%ED%99%A9.md)

## 클래스와 형식

[[#PurchaseRequest]] · [[#PurchaseResult]] · [[#BasketPurchaseResult]] · [[#MarketSettlement]] · [[#MarketSettlement.PlannedPurchase]] · [[#MarketSettlement.PlannedBatchPurchase]]

## PurchaseRequest

| 함수 | 접근 |
| --- | --- |
| [[#PurchaseRequest (생성자)]] | `public` |

### PurchaseRequest (생성자)

구매할 상품과 최대 수량을 묶는다.

- **입력** `ProductState product` — 거래·가격·재고를 처리할 상품 상태 · `int quantity` — 주문·출고·추가할 상품 수량
- **출력** 생성한 `PurchaseRequest` 인스턴스

## PurchaseResult

| 함수 | 접근 |
| --- | --- |
| [[#PurchaseResult (생성자)]] | `internal` |
| [[#Failed (product, requestedQuantity)]] | `internal` |

### PurchaseResult (생성자)

단일 품목 구매의 수량과 지출 결과를 만든다.

- **입력**
  - `bool success` — 요청이나 정산의 성공 여부
  - `ProductState product` — 거래·가격·재고를 처리할 상품 상태
  - `int requestedQuantity` — 구매 요청의 최대 수량
  - `int purchasedQuantity` — 실제 구매로 반영할 상품 수량
  - `long grossAmount` — 구매자가 지급한 총 거래 금액
  - `long taxAmount` — 상품 판매에 부과한 세금
- **출력** 생성한 `PurchaseResult` 인스턴스

### Failed (product, requestedQuantity)

단일 구매 실패 결과를 만든다.

- **입력** `ProductState product` — 거래·가격·재고를 처리할 상품 상태 · `int requestedQuantity` — 구매 요청의 최대 수량
- **출력** `PurchaseResult` — 대금과 체결량이 0인 실패 결과

## BasketPurchaseResult

| 함수 | 접근 |
| --- | --- |
| [[#BasketPurchaseResult (생성자)]] | `internal` |
| [[#Failed (인수 없음)]] | `internal` |

### BasketPurchaseResult (생성자)

묶음 구매의 결과와 구매 내역을 보관한다.

- **입력**
  - `bool success` — 요청이나 정산의 성공 여부
  - `IReadOnlyList<PurchaseResult> purchases` — 일괄 정산에 포함된 개별 구매 결과
  - `long totalPurchasedQuantity` — 배치에서 실제 구매한 수량의 합계
  - `long grossAmount` — 구매자가 지급한 총 거래 금액
  - `long taxAmount` — 상품 판매에 부과한 세금
- **출력** 생성한 `BasketPurchaseResult` 인스턴스

### Failed (인수 없음)

묶음 구매 실패 결과를 만든다.

- **입력** 없음
- **출력** `BasketPurchaseResult` — 대금과 체결량이 0인 실패 결과

## MarketSettlement

| 함수 | 접근 |
| --- | --- |
| [[#TryPurchaseBatch]] | `public` |
| [[#TryPurchase]] | `public` |
| [[#TryPurchaseBasket]] | `public` |
| [[#IsCompleteSalePlan]] | `private` |
| [[#TryPlanProductSale]] | `private` |
| [[#AddDelta]] | `private` |

### TryPurchaseBatch

시장 단위로 재고, 구매자 예산, 세금과 판매자 지급액을 검증한다. 검증된 계좌 배치와 판매 로트를 반영한다.

- **입력** `IReadOnlyList<MarketBuyerRequest> requests` — 한 번에 정산할 복수 구매자와 품목 요청 목록 · `MoneyLedger ledger` — 해당 계좌와 거래를 소유하는 통화 원장
- **출력** `bool` — 개요의 작업이나 검사에 성공하면 `true`, 아니면 `false`

### TryPurchase

단일 상품의 구매 가능 수량을 계산해 정산한다.

- **입력**
  - `ProductState product` — 거래·가격·재고를 처리할 상품 상태
  - `MoneyAccount buyer` — 구매 대금을 지불할 계좌
  - `int requestedQuantity` — 구매 요청의 최대 수량
  - `MoneyLedger ledger` — 해당 계좌와 거래를 소유하는 통화 원장
- **출력** `PurchaseResult` — 상품·신청량·구매량·총액·판매세를 담은 단일 구매 결과

### TryPurchaseBasket

구매자의 전체 예산을 묶음 안에서 공유한다. 전량 조건을 사용하는 요청은 어느 품목이라도 필요한 수량을 채울 수 없으면 전체를 거부한다.

- **입력**
  - `IReadOnlyList<PurchaseRequest> requests` — 한 구매자가 정산할 상품별 요청 목록
  - `MoneyAccount buyer` — 구매 대금을 지불할 계좌
  - `MoneyLedger ledger` — 해당 계좌와 거래를 소유하는 통화 원장
  - `bool requireFullQuantity` — 모든 요청 품목의 수량을 전량 충족해야 하는지 여부 (기본값 `false`)
- **출력** `BasketPurchaseResult` — 품목별 정산 결과와 구매량·금액·세금 합계를 묶은 결과

### IsCompleteSalePlan

공급자별 판매 계획 합계가 구매 수량을 충족하는지 검사한다.

- **입력** `IReadOnlyList<SupplierSale> sale` — 판매자 계좌별로 차감할 물량 계획 · `int quantity` — 주문·출고·추가할 상품 수량
- **출력** `bool` — 조건을 충족하면 `true`, 그렇지 않으면 `false`

### TryPlanProductSale

구매 금액·세금과 공급자별 출고·대금 배분을 준비한다.

- **입력**
  - `ProductState product` — 거래·가격·재고를 처리할 상품 상태
  - `int quantity` — 주문·출고·추가할 상품 수량
  - `int unitPrice` — 거래 또는 가격 계산에 적용하는 상품 한 단위의 금액
  - `MoneyLedger ledger` — 해당 계좌와 거래를 소유하는 통화 원장
- **출력**
  - `bool` — 개요의 작업이나 검사에 성공하면 `true`, 아니면 `false`
  - `out IReadOnlyList<SupplierSale> sale` — 판매자 계좌별로 차감할 물량 계획
  - `out long gross` — 세금을 포함한 총 판매대금
  - `out long tax` — 총 구매대금에 포함된 판매세
  - `out Dictionary<MoneyAccount, long> sellerCredits` — 정산 후 판매자별로 입금할 순금액

### AddDelta

계좌별 순증감 사전에 이체 증감을 합산한다.

- **입력** `IDictionary<MoneyAccount, long> deltas` — 계좌별로 합산한 잔액 증감액 · `MoneyAccount account` — 등록·검사·조회할 화폐 계좌 · `long delta` — 잔액에 더할 증감액
- **출력** 없음

## MarketSettlement.PlannedPurchase

| 함수 | 접근 |
| --- | --- |
| [[#PlannedPurchase (생성자)]] | `public` |

### PlannedPurchase (생성자)

상품별 구매 수량과 정산 계획을 묶는다.

- **입력**
  - `PurchaseRequest request` — 개별 구매 상품과 요청 수량
  - `int quantity` — 주문·출고·추가할 상품 수량
  - `long gross` — 세금을 포함한 총 판매대금
  - `long tax` — 총 구매대금에 포함된 판매세
  - `IReadOnlyList<SupplierSale> sale` — 판매자 계좌별로 차감할 물량 계획
- **출력** 생성한 `PlannedPurchase` 인스턴스

## MarketSettlement.PlannedBatchPurchase

| 함수 | 접근 |
| --- | --- |
| [[#PlannedBatchPurchase (생성자)]] | `public` |

### PlannedBatchPurchase (생성자)

배치에서 바로 확정할 상품·판매 계획을 보관한다.

- **입력** `ProductState product` — 거래·가격·재고를 처리할 상품 상태 · `IReadOnlyList<SupplierSale> sale` — 판매자 계좌별로 차감할 물량 계획
- **출력** 생성한 `PlannedBatchPurchase` 인스턴스
