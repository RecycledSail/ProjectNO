# MarketOrder.cs

경매 주문·개별 체결 데이터와 수령 준비·확정 계약을 정의한다.

[대분류](../../../%EC%8A%A4%ED%81%AC%EB%A6%BD%ED%8A%B8%20%EB%8C%80%EB%B6%84%EB%A5%98.md) · [원본 C#](../../../../Assets/Scripts/Class/MarketOrder.cs) · [관련 기능](../../../%EA%B5%AD%EA%B0%80%20%EA%B3%B5%EC%9C%A0%EC%8B%9C%EC%9E%A5%20%EA%B2%BD%EB%A7%A4%EC%99%80%20%EA%B0%80%EA%B2%A9%20%ED%98%95%EC%84%B1.md)

## 클래스와 형식

[[#IMarketOrderRecipient (인터페이스)]] · [[#IPreparedMarketReceipt (인터페이스)]] · [[#MarketOrder]] · [[#MarketOrderFill]]

## IMarketOrderRecipient (인터페이스)

구매자별로 도착할 체결 수량을 검증하고 수령 계획을 만든다.

| 함수 | 접근 |
| --- | --- |
| [[#TryPrepareReceipt]] | 인터페이스 |

### TryPrepareReceipt

주문 수령자가 체결 반영을 사전 검증하는 인터페이스다.

- **입력** `IReadOnlyList<MarketOrderFill> fills` — 체결된 주문과 수량·단가의 목록
- **출력** `bool` — 개요의 작업이나 검사에 성공하면 `true`, 아니면 `false` · `out IPreparedMarketReceipt receipt` — 정산이 성공한 뒤 수령자가 확정할 수령 객체

## IPreparedMarketReceipt (인터페이스)

정산 성공 후 준비한 수령 계획을 확정한다.

| 함수 | 접근 |
| --- | --- |
| [[#Commit]] | 인터페이스 |

### Commit

준비한 수령을 확정하는 인터페이스다.

- **입력** 없음
- **출력** 없음

## MarketOrder

예약 예산과 최소 체결 수량을 가진 구매 주문.

| 함수 | 접근 |
| --- | --- |
| [[#MarketOrder (생성자)]] | `public` |

### MarketOrder (생성자)

구매자, 품목, 수량, 입찰가, 예약 예산과 수령자를 묶는다.

- **입력**
  - `string id` — 객체를 식별하는 정수 또는 문자열
  - `MoneyAccount buyer` — 구매 대금을 지불할 계좌
  - `ProductState product` — 거래·가격·재고를 처리할 상품 상태
  - `int quantity` — 주문·출고·추가할 상품 수량
  - `int maximumUnitPrice` — 구매자가 부담할 수 있는 상품 한 단위의 최고가
  - `long reservedBudget` — 해당 주문에 묶어 둔 최대 지출액
  - `int minimumFill` — 유효한 체결로 인정할 최소 수량
  - `IMarketOrderRecipient recipient` — 정산 후 체결 물량을 받을 수령자
- **출력** 생성한 `MarketOrder` 인스턴스

## MarketOrderFill

한 주문의 실제 체결 수량·단가·비용.

| 함수 | 접근 |
| --- | --- |
| [[#MarketOrderFill (생성자)]] | `public` |

### MarketOrderFill (생성자)

주문의 체결 수량과 단가에서 총 구매 금액을 계산해 보관한다.

- **입력** `MarketOrder order` — 처리하거나 수령자에 연결할 시장 주문 · `int quantity` — 주문·출고·추가할 상품 수량 · `int unitPrice` — 거래 또는 가격 계산에 적용하는 상품 한 단위의 금액
- **출력** 생성한 `MarketOrderFill` 인스턴스
