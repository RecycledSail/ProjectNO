# FactoryMarketOrders.cs

일반 공장의 레시피·보유량·예산을 기준으로 투입재 주문을 만든다.

[대분류](../../../%EC%8A%A4%ED%81%AC%EB%A6%BD%ED%8A%B8%20%EB%8C%80%EB%B6%84%EB%A5%98.md) · [원본 C#](../../../../Assets/Scripts/Class/FactoryMarketOrders.cs) · [관련 기능](../../../%EA%B5%AD%EA%B0%80%20%EA%B3%B5%EC%9C%A0%EC%8B%9C%EC%9E%A5%20%EA%B2%BD%EB%A7%A4%EC%99%80%20%EA%B0%80%EA%B2%A9%20%ED%98%95%EC%84%B1.md)

## 클래스와 형식

[[#FactoryMarketOrders]] · [[#FactoryMarketOrders.InputPlan]] · [[#FactoryMarketOrders.OrderDraft]] · [[#FactoryMarketOrders.FactoryRecipient]]

## FactoryMarketOrders

| 함수 | 접근 |
| --- | --- |
| [[#Collect (province, access, payrollPaid, remainingBudgets)]] | `public` |
| [[#Collect (province, access, payrollPaid, remainingBudgets, settings)]] | `public` |
| [[#HasUniqueParticipants]] | `private` |
| [[#CanSubmit]] | `private` |
| [[#PlanInputs]] | `private` |
| [[#ValidateProducts]] | `private` |
| [[#FloorShare]] | `private` |
| [[#OrderId]] | `private` |
| [[#Escape]] | `private` |

### Collect (province, access, payrollPaid, remainingBudgets)

현재 보유량을 제외하고 공장 생산에 추가로 필요한 투입재를 구한다. 건설회사와 주문 조건을 충족하지 않는 건물을 건너뛴다.

- **입력**
  - `Province province` — 처리·표시할 지역 참조 또는 이름
  - `MarketAccessContext access` — 시장 ID·상품 사전·원장을 담은 시장 접근 정보
  - `bool payrollPaid` — 해당 주 임금 정산에 성공했는지 여부
  - `IDictionary<MoneyAccount, long> remainingBudgets` — 공장 계좌별 가용 예산. 확정 주문 예약액만큼 갱신된다.
- **출력** `IReadOnlyList<MarketOrder>` — 공장 계좌의 예산 예약이 반영된 투입재 주문 목록

### Collect (province, access, payrollPaid, remainingBudgets, settings)

현재 보유량을 제외하고 공장 생산에 추가로 필요한 투입재를 구한다. 건설회사와 주문 조건을 충족하지 않는 건물을 건너뛴다.

- **입력**
  - `Province province` — 처리·표시할 지역 참조 또는 이름
  - `MarketAccessContext access` — 시장 ID·상품 사전·원장을 담은 시장 접근 정보
  - `bool payrollPaid` — 해당 주 임금 정산에 성공했는지 여부
  - `IDictionary<MoneyAccount, long> remainingBudgets` — 공장 계좌별 가용 예산. 확정 주문 예약액만큼 갱신된다.
  - `MarketPriceSettings settings` — 경매 기준 단가와 다음 주 가격에 적용할 상한·평활화 설정
- **출력** `IReadOnlyList<MarketOrder>` — 공장 계좌의 예산 예약이 반영된 투입재 주문 목록

### HasUniqueParticipants

건물과 계좌가 중복 없이 올바른 시장에 속하는지 검사한다.

- **입력** `IReadOnlyList<Building> participants` — 주문 참여 자격을 검증할 공장 목록
- **출력** `bool` — 조건을 충족하면 `true`, 그렇지 않으면 `false`

### CanSubmit

일반 공장이 투입재 주문을 낼 자격을 확인한다.

- **입력** `Building building` — 처리 대상 지역 건물 · `Province province` — 처리·표시할 지역 참조 또는 이름 · `MoneyLedger ledger` — 해당 계좌와 거래를 소유하는 통화 원장
- **출력** `bool` — 조건을 충족하면 `true`, 그렇지 않으면 `false`

### PlanInputs

직원이 가능한 생산 규모와 보유 재고로 원재료별 부족량을 계산한다.

- **입력** `Building building` — 처리 대상 지역 건물 · `Dictionary<string, ProductState> products` — 상품명별 상태 또는 대상 상품 이름 목록
- **출력** `List<InputPlan>` — 공장의 품목별 부족 수량과 평가액을 기록한 목록

### ValidateProducts

상품 사전의 일관성을 검증한다.

- **입력** `Dictionary<string, ProductState> products` — 상품명별 상태 또는 대상 상품 이름 목록
- **출력** 없음

### FloorShare

가중치에 따른 예산 배분값을 내림한다.

- **입력** `long budget` — 주문에 사용할 금액 또는 화면이 편집하는 예산 정책 · `BigInteger weight` — 이 항목이 차지하는 배분 가중치 · `BigInteger totalWeight` — 비례 배분에 사용할 가중치 합계
- **출력** `long` — 비례 배분에서 이 항목이 얻는 내림 정수 몫

### OrderId

시장·계좌·상품을 조합해 안정적인 주문 식별자를 만든다.

- **입력** `string accountId` — 계좌의 고유 문자열 ID · `string productName` — 조회하거나 주문할 상품명
- **출력** `string` — 주문의 계좌·프로젝트·상품 구성요소를 조합한 충돌 방지 식별자

### Escape

문자열 앞에 길이를 붙인다.

- **입력** `string value` — 검증·변환·할당할 값
- **출력** `string` — 길이 접두사가 붙은 식별자 구성요소

## FactoryMarketOrders.InputPlan

| 함수 | 접근 |
| --- | --- |
| [[#InputPlan (생성자)]] | `public` |

### InputPlan (생성자)

주문 후보 투입재와 필요량·가격 정보를 보관한다.

- **입력** `ProductState product` — 거래·가격·재고를 처리할 상품 상태 · `long shortfall` — 필요한 초기 운영자금에서 부족한 금액 · `BigInteger referenceCost` — 기준가격으로 계산한 품목의 비용
- **출력** 생성한 `InputPlan` 인스턴스

## FactoryMarketOrders.OrderDraft

| 함수 | 접근 |
| --- | --- |
| [[#OrderDraft (생성자)]] | `public` |

### OrderDraft (생성자)

주문 발행 전에 수량·한도가·예약금 및 수령자를 보관한다.

- **입력**
  - `string id` — 객체를 식별하는 정수 또는 문자열
  - `MoneyAccount buyer` — 구매 대금을 지불할 계좌
  - `ProductState product` — 거래·가격·재고를 처리할 상품 상태
  - `int quantity` — 주문·출고·추가할 상품 수량
  - `int maximumUnitPrice` — 구매자가 부담할 수 있는 상품 한 단위의 최고가
  - `long reservedBudget` — 해당 주문에 묶어 둔 최대 지출액
  - `FactoryRecipient recipient` — 정산 후 체결 물량을 받을 수령자
- **출력** 생성한 `OrderDraft` 인스턴스

## FactoryMarketOrders.FactoryRecipient

| 함수 | 접근 |
| --- | --- |
| [[#FactoryRecipient (생성자)]] | `public` |
| [[#AddOrder]] | `internal` |
| [[#TryPrepareReceipt]] | `public` |

### FactoryRecipient (생성자)

공장 한 곳의 원재료 수령자를 생성한다.

- **입력** `Building building` — 처리 대상 지역 건물
- **출력** 생성한 `FactoryRecipient` 인스턴스

### AddOrder

수령자가 인수할 주문을 등록한다.

- **입력** `MarketOrder order` — 처리하거나 수령자에 연결할 시장 주문
- **출력** 없음

### TryPrepareReceipt

체결을 자재별로 합산하고 건물 투입 재고 수령을 준비한다.

- **입력** `IReadOnlyList<MarketOrderFill> fills` — 체결된 주문과 수량·단가의 목록
- **출력** `bool` — 개요의 작업이나 검사에 성공하면 `true`, 아니면 `false` · `out IPreparedMarketReceipt receipt` — 정산이 성공한 뒤 수령자가 확정할 수령 객체
