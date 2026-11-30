# MarketBatchPurchase.cs

시장 일괄 구매의 구매자, 예산, 상품 요청, 수령 조건을 나타낸다.

[대분류](../../../%EC%8A%A4%ED%81%AC%EB%A6%BD%ED%8A%B8%20%EB%8C%80%EB%B6%84%EB%A5%98.md) · [원본 C#](../../../../Assets/Scripts/Class/MarketBatchPurchase.cs) · [관련 기능](../../../%ED%99%94%ED%8F%90%20%EC%88%9C%ED%99%98%20%EB%B0%8F%20%EA%B2%BD%EC%A0%9C%20%EC%8B%9C%EC%8A%A4%ED%85%9C%20%EA%B5%AC%ED%98%84%20%ED%98%84%ED%99%A9.md)

## MarketBuyerRequest

| 함수 | 접근 |
| --- | --- |
| [[#MarketBuyerRequest (requestId, buyer, product, quantity)]] | `public` |
| [[#MarketBuyerRequest (requestId, buyer, product, quantity, unitPrice)]] | `public` |

### MarketBuyerRequest (requestId, buyer, product, quantity)

구매자 계좌와 요청 제품·예산을 보관한다.

- **입력**
  - `string requestId` — 구매 요청의 고유 ID
  - `MoneyAccount buyer` — 구매 대금을 지불할 계좌
  - `ProductState product` — 거래·가격·재고를 처리할 상품 상태
  - `int quantity` — 주문·출고·추가할 상품 수량
- **출력** 생성한 `MarketBuyerRequest` 인스턴스

### MarketBuyerRequest (requestId, buyer, product, quantity, unitPrice)

확장된 배치 구매 조건과 구매 요청을 보관한다.

- **입력**
  - `string requestId` — 구매 요청의 고유 ID
  - `MoneyAccount buyer` — 구매 대금을 지불할 계좌
  - `ProductState product` — 거래·가격·재고를 처리할 상품 상태
  - `int quantity` — 주문·출고·추가할 상품 수량
  - `int unitPrice` — 거래 또는 가격 계산에 적용하는 상품 한 단위의 금액
- **출력** 생성한 `MarketBuyerRequest` 인스턴스
