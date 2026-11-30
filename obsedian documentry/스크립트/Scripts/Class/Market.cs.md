# Market.cs

지역·국가의 상품 상태와 공급자별 재고, 가격 및 거래 통계를 관리한다.

[대분류](../../../%EC%8A%A4%ED%81%AC%EB%A6%BD%ED%8A%B8%20%EB%8C%80%EB%B6%84%EB%A5%98.md) · [원본 C#](../../../../Assets/Scripts/Class/Market.cs) · [관련 기능](../../../%ED%99%94%ED%8F%90%20%EC%88%9C%ED%99%98%20%EB%B0%8F%20%EA%B2%BD%EC%A0%9C%20%EC%8B%9C%EC%8A%A4%ED%85%9C%20%EA%B5%AC%ED%98%84%20%ED%98%84%ED%99%A9.md)

## 클래스와 형식

[[#Market]] · [[#ProvinceMarket]] · [[#NationMarket]] · [[#ProductState]] · [[#ProductState.PreparedClearingStatistics]]

## Market

국가와 지역이 공통으로 쓰는 시장 기반 형식.

## ProvinceMarket

한 지역의 상품 상태를 유지하고 상품별 기준가격을 갱신한다.

| 함수 | 접근 |
| --- | --- |
| [[#ProvinceMarket (생성자)]] | `public` |
| [[#AddProduct (productName, basePrice)]] | `public` |
| [[#UpdatePrices (인수 없음)]] | `public` |

### ProvinceMarket (생성자)

입력값으로 인스턴스의 시작 상태를 설정한다.

- **입력** `string provinceName` — 지도·카탈로그에서 찾을 지역 이름
- **출력** 생성한 `ProvinceMarket` 인스턴스

### AddProduct (productName, basePrice)

지역 시장에 상품 상태를 등록한다.

- **입력** `string productName` — 조회하거나 주문할 상품명 · `int basePrice` — 상품이 처음 등록될 때 설정할 기준 단가
- **출력** 없음

### UpdatePrices (인수 없음)

지역 시장의 상품별 다음 기준가격을 계산한다.

- **입력** 없음
- **출력** 없음

## NationMarket

국가 공유시장의 상품 상태를 유지하고 상품별 기준가격을 갱신한다.

| 함수 | 접근 |
| --- | --- |
| [[#NationMarket (생성자)]] | `public` |
| [[#NationMarket.AddProduct (productName, basePrice)]] | `public` |
| [[#NationMarket.UpdatePrices (인수 없음)]] | `public` |

### NationMarket (생성자)

입력값으로 인스턴스의 시작 상태를 설정한다.

- **입력** `string nationName` — 표시하거나 조회할 국가 이름
- **출력** 생성한 `NationMarket` 인스턴스

### NationMarket.AddProduct (productName, basePrice)

국가 시장에 상품 상태를 등록한다.

- **입력** `string productName` — 조회하거나 주문할 상품명 · `int basePrice` — 상품이 처음 등록될 때 설정할 기준 단가
- **출력** 없음

### NationMarket.UpdatePrices (인수 없음)

국가 시장의 상품별 다음 기준가격을 계산한다.

- **입력** 없음
- **출력** 없음

## ProductState

상품의 가격·수요·공급 통계와 공급자별 재고를 묶는다.

| 함수 | 접근 |
| --- | --- |
| [[#ProductState (생성자)]] | `public` |
| [[#BeginWeek]] | `public` |
| [[#CommitClearingStatistics]] | `public` |
| [[#ApplyClearingStatistics]] | `private` |
| [[#AddSupply]] | `public` |
| [[#CanReceiveSupply]] | `internal` |
| [[#PlanSale]] | `public` |
| [[#CommitSale]] | `public` |
| [[#CanCommitPurchase]] | `internal` |
| [[#CommitPurchase]] | `internal` |
| [[#TransferAllStockTo]] | `public` |

### ProductState (생성자)

입력값으로 인스턴스의 시작 상태를 설정한다.

- **입력** `string name` — 대상 객체의 이름 또는 조회 키 · `int basePrice` — 상품이 처음 등록될 때 설정할 기준 단가
- **출력** 생성한 `ProductState` 인스턴스

### BeginWeek

기존 가격을 저장하고 한 주의 통계를 초기화한다.

- **입력** 없음
- **출력** 없음

### CommitClearingStatistics

체결·요청 수요와 청산가를 기록한다.

- **입력**
  - `int requested` — 요청으로 들어온 상품 수량
  - `int sold` — 이번 주에 실제로 체결된 수량
  - `int available` — 현재 배분하거나 구매에 사용할 수 있는 양
  - `int clearingPrice` — 해당 상품의 공통 경매 체결 단가
  - `MarketPriceSettings settings` — 경매 기준 단가와 다음 주 가격에 적용할 상한·평활화 설정
- **출력** 없음

### ApplyClearingStatistics

검증된 청산 통계와 다음 기준가격을 반영한다.

- **입력**
  - `int requested` — 요청으로 들어온 상품 수량
  - `int unmet` — 이번 주 요청 중 체결하지 못한 상품 수량
  - `int clearingPrice` — 해당 상품의 공통 경매 체결 단가
  - `int nextPrice` — 갱신한 다음 주 상품 기준가격
  - `object nextRevision` — 변경 완료 후 재고 계획에 연결할 버전 토큰
- **출력** 없음

### AddSupply

공급자 소유 재고와 주간 새 공급량을 기록한다.

- **입력** `MoneyAccount supplier` — 재고를 소유하고 판매대금을 받을 공급자 계좌 · `int amount` — 이체·구매·표시할 금액 또는 수량
- **출력** 없음

### CanReceiveSupply

지정 공급자와 수량을 상품 재고에 추가할 수 있는지 검사한다.

- **입력** `MoneyAccount supplier` — 재고를 소유하고 판매대금을 받을 공급자 계좌 · `int amount` — 이체·구매·표시할 금액 또는 수량 · `MoneyLedger ledger` — 해당 계좌와 거래를 소유하는 통화 원장
- **출력** `bool` — 조건을 충족하면 `true`, 그렇지 않으면 `false`

### PlanSale

재고에서 주문 수량을 충족할 판매자별 분량을 계획한다.

- **입력** `int amount` — 이체·구매·표시할 금액 또는 수량
- **출력** `IReadOnlyList<SupplierSale>` — 공급자별로 빼야 할 판매 수량의 목록

### CommitSale

준비된 판매 계획으로 공급자별 재고를 차감한다.

- **입력** `IReadOnlyList<SupplierSale> sale` — 판매자 계좌별로 차감할 물량 계획
- **출력** 없음

### CanCommitPurchase

재고와 수요 통계가 구매 결과를 반영할 수 있는지 검사한다.

- **입력** `IReadOnlyList<SupplierSale> sale` — 판매자 계좌별로 차감할 물량 계획
- **출력** `bool` — 조건을 충족하면 `true`, 그렇지 않으면 `false`

### CommitPurchase

재고 차감과 주간 판매 수량을 반영한다.

- **입력** `IReadOnlyList<SupplierSale> sale` — 판매자 계좌별로 차감할 물량 계획
- **출력** 없음

### TransferAllStockTo

판매자별 재고를 다른 상품 상태로 옮긴다.

- **입력** `ProductState destination` — 공급자별 재고가 이동할 대상 상품 상태
- **출력** 없음

## ProductState.PreparedClearingStatistics

청산을 계획한 시점의 가격·재고 상태와 확정할 통계를 보관한다.

| 함수 | 접근 |
| --- | --- |
| [[#PreparedClearingStatistics (생성자)]] | `internal` |
| [[#Commit]] | `internal` |
| [[#Capture]] | `private` |

### PreparedClearingStatistics (생성자)

확정 전 주간 거래 통계와 가격을 보관한다.

- **입력**
  - `ProductState product` — 거래·가격·재고를 처리할 상품 상태
  - `int requested` — 요청으로 들어온 상품 수량
  - `int sold` — 이번 주에 실제로 체결된 수량
  - `int available` — 현재 배분하거나 구매에 사용할 수 있는 양
  - `int clearingPrice` — 해당 상품의 공통 경매 체결 단가
  - `int nextPrice` — 갱신한 다음 주 상품 기준가격
- **출력** 생성한 `PreparedClearingStatistics` 인스턴스

### Commit

준비된 주간 가격과 거래 통계를 적용한다.

- **입력** 없음
- **출력** 없음

### Capture

상품의 현재 재고·가격·통계 스냅샷을 만든다.

- **입력** `ProductState value` — 검증·변환·할당할 값
- **출력** `(string, int, int, int, int, int, int, int, float)` — 복사한 저장 데이터 또는 당시 상태 스냅샷
