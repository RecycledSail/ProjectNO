# MarketClearingEngine.cs

상품별 단일가격 경매를 계획하고 시장 단위로 수령·정산·가격을 확정한다.

[대분류](../../../%EC%8A%A4%ED%81%AC%EB%A6%BD%ED%8A%B8%20%EB%8C%80%EB%B6%84%EB%A5%98.md) · [원본 C#](../../../../Assets/Scripts/Class/MarketClearingEngine.cs) · [관련 기능](../../../%EA%B5%AD%EA%B0%80%20%EA%B3%B5%EC%9C%A0%EC%8B%9C%EC%9E%A5%20%EA%B2%BD%EB%A7%A4%EC%99%80%20%EA%B0%80%EA%B2%A9%20%ED%98%95%EC%84%B1.md)

## 클래스와 형식

[[#MarketProductClearingResult]] · [[#MarketClearingPlan]] · [[#MarketClearingPlan.RecipientReferenceComparer]] · [[#MarketClearingEngine]]

## MarketProductClearingResult

| 함수 | 접근 |
| --- | --- |
| [[#MarketProductClearingResult (생성자)]] | `internal` |

### MarketProductClearingResult (생성자)

상품의 입찰 정렬, 수요, 단가 및 체결 결과를 저장한다.

- **입력**
  - `ProductState product` — 거래·가격·재고를 처리할 상품 상태
  - `int requestedDemand` — 유효한 예산 예약을 갖춘 전체 주문 수량
  - `int soldQuantity` — 상품 재고에서 판매로 차감할 수량
  - `int availableStock` — 체결에 쓸 수 있는 상품 재고 수량
  - `int clearingPrice` — 해당 상품의 공통 경매 체결 단가
  - `int nextPrice` — 갱신한 다음 주 상품 기준가격
- **출력** 생성한 `MarketProductClearingResult` 인스턴스

## MarketClearingPlan

| 함수 | 접근 |
| --- | --- |
| [[#MarketClearingPlan (생성자)]] | `internal` |
| [[#PrepareReceipts]] | `public` |
| [[#TrySettle]] | `public` |
| [[#Fail (message, error)]] | `private` |

### MarketClearingPlan (생성자)

상품별 청산 결과와 시장 정산에 필요한 통계를 묶는다.

- **입력**
  - `IEnumerable<MarketOrderFill> fills` — 체결된 주문과 수량·단가의 목록
  - `IEnumerable<MarketProductClearingResult> productResults` — 해당 시장의 상품별 청산 결과
  - `IEnumerable<IMarketOrderRecipient> recipients` — 체결 수령을 검증할 시장 수령자 목록
  - `MarketPriceSettings settings` — 경매 기준 단가와 다음 주 가격에 적용할 상한·평활화 설정
  - `int sortedOrderCount` — 청산 업무에서 정렬한 주문 수
- **출력** 생성한 `MarketClearingPlan` 인스턴스

### PrepareReceipts

체결을 수령자별로 묶고 각 수령 계획을 검증한다.

- **입력** `IEnumerable<IMarketOrderRecipient> additionalRecipients` — 주문에 붙은 수령자 외에 함께 검증할 수령자
- **출력** `bool` — 개요의 작업이나 검사에 성공하면 `true`, 아니면 `false` · `out IReadOnlyList<IPreparedMarketReceipt> receipts` — 시장 정산 후 확정할 수령 계획 목록

### TrySettle

수령 계획을 준비하고 현재 재고·통계가 여전히 유효한지 확인한다. 구매 대금을 정산한 뒤 수령과 상품별 주간 통계를 확정한다.

- **입력** `MoneyLedger ledger` — 해당 계좌와 거래를 소유하는 통화 원장 · `IEnumerable<IMarketOrderRecipient> additionalRecipients` — 주문에 붙은 수령자 외에 함께 검증할 수령자
- **출력** `bool` — 배치 구매 정산과 수령·상품 통계 적용까지 완료했으면 `true`. · `out string error` — 검증이나 정산에 실패한 구체적인 사유

### Fail (message, error)

실패 사유를 전달하고 정산 실패를 반환한다.

- **입력** `string message` — 예외·툴팁·대화창에 전달할 문구
- **출력** `bool` — 실패를 나타내는 `false` · `out string error` — 검증이나 정산에 실패한 구체적인 사유

## MarketClearingPlan.RecipientReferenceComparer

| 함수 | 접근 |
| --- | --- |
| [[#Equals]] | `public` |
| [[#GetHashCode]] | `public` |

### Equals

비교 대상 수령자 키가 같은 객체 조합인지 확인한다.

- **입력** `IMarketOrderRecipient left` — 비교할 첫 번째 값 · `IMarketOrderRecipient right` — 비교할 두 번째 값
- **출력** `bool` — 지정한 비교 기준에서 같으면 `true`, 다르면 `false`

### GetHashCode

수령자 키의 참조를 바탕으로 해시를 계산한다.

- **입력** `IMarketOrderRecipient recipient` — 정산 후 체결 물량을 받을 수령자
- **출력** `int` — 동등성 기준에 맞춘 해시 코드

## MarketClearingEngine

| 함수 | 접근 |
| --- | --- |
| [[#TryPlan]] | `public` |
| [[#AllocateBoundary]] | `private` |
| [[#MarketClearingEngine.Fail (message, error)]] | `private` |

### TryPlan

상품과 계좌의 소속, 주문 ID와 예약 예산을 검증한 뒤 품목마다 공통 체결가와 배분량을 만든다. 계산 결과는 정산용 계획에만 기록된다.

- **입력**
  - `IReadOnlyList<MarketOrder> orders` — 같은 시장에서 모은 체결 후보 주문 목록
  - `IReadOnlyCollection<ProductState> marketProducts` — 동일 시장에 속한 상품 상태 목록
  - `MoneyLedger ledger` — 해당 계좌와 거래를 소유하는 통화 원장
  - `MarketPriceSettings settings` — 경매 기준 단가와 다음 주 가격에 적용할 상한·평활화 설정
- **출력**
  - `bool` — 해당 시장의 계획을 계산했으면 `true`. 검증 실패면 `false`.
  - `out MarketClearingPlan plan` — 상품별 공통 단가와 배분량을 묶은 정산 준비 계획
  - `out string error` — 시장 또는 주문 검증 실패 메시지

### AllocateBoundary

같은 가격의 주문끼리 신청 수량 비율로 배분한다. 최소 체결량을 충족하지 못한 주문을 제외하고 남은 수량을 다시 나눈다.

- **입력** `List<MarketOrder> boundary` — 같은 한계 입찰가에서 남은 공급을 배분받는 주문 · `int available` — 현재 배분하거나 구매에 사용할 수 있는 양 · `IDictionary<MarketOrder, int> quantities` — 품목 또는 주문별 반영 대상 수량
- **출력** 없음

### MarketClearingEngine.Fail (message, error)

실패 사유를 전달하고 청산 계획 실패를 반환한다.

- **입력** `string message` — 예외·툴팁·대화창에 전달할 문구
- **출력** `bool` — 실패를 나타내는 `false` · `out string error` — 검증이나 정산에 실패한 구체적인 사유
