# ConstructionProcurement.cs

프로젝트의 부족 자재를 시장 주문으로 바꾸고 체결 자재를 인수한다.

[대분류](../../../%EC%8A%A4%ED%81%AC%EB%A6%BD%ED%8A%B8%20%EB%8C%80%EB%B6%84%EB%A5%98.md) · [원본 C#](../../../../Assets/Scripts/Class/ConstructionProcurement.cs) · [관련 기능](../../../%EA%B1%B4%EC%84%A4%20%EC%9E%90%EC%9E%AC%20%EC%A1%B0%EB%8B%AC%EA%B3%BC%20%EA%B3%B5%EC%82%AC%EB%8C%80%EA%B8%88.md)

## 클래스와 형식

[[#ConstructionProcurement]] · [[#ConstructionProcurement.BuyerPlan]] · [[#ConstructionProcurement.ProjectPlan]] · [[#ConstructionProcurement.ItemPlan]] · [[#ConstructionProcurement.ProjectRecipient]] · [[#ConstructionProcurement.ProjectReceipt]]

## ConstructionProcurement

| 함수 | 접근 |
| --- | --- |
| [[#CollectOrders (mandates, access, remainingBudgets)]] | `public` |
| [[#CollectOrders (mandates, access, remainingBudgets, settings)]] | `public` |
| [[#TryProcessMarket]] | `public` |
| [[#ValidateProducts]] | `private` |
| [[#OrderId]] | `private` |
| [[#FloorShare]] | `private` |

### CollectOrders (mandates, access, remainingBudgets)

전역 시장 가격 설정으로 자재 주문을 모은다.

- **입력** `IReadOnlyList<ConstructionMandate> mandates` — 처리할 계약 목록 또는 계약 ID별 조회 사전 · `MarketAccessContext access` — 시장 ID·상품 사전·원장을 담은 시장 접근 정보 · `IDictionary<MoneyAccount, long> remainingBudgets` — 발주자 계좌마다 아직 배정하지 않은 예산. 주문 예약분만큼 갱신된다.
- **출력** `IReadOnlyList<MarketOrder>` — 발주자별 예산 예약이 반영된 건설 자재 주문 목록

### CollectOrders (mandates, access, remainingBudgets, settings)

발주자 예산을 부족 자재에 배분하고 프로젝트별 주문을 생성한다.

- **입력**
  - `IReadOnlyList<ConstructionMandate> mandates` — 처리할 계약 목록 또는 계약 ID별 조회 사전
  - `MarketAccessContext access` — 시장 ID·상품 사전·원장을 담은 시장 접근 정보
  - `IDictionary<MoneyAccount, long> remainingBudgets` — 발주자 계좌마다 아직 배정하지 않은 예산. 주문 예약분만큼 갱신된다.
  - `MarketPriceSettings settings` — 경매 기준 단가와 다음 주 가격에 적용할 상한·평활화 설정
- **출력** `IReadOnlyList<MarketOrder>` — 발주자별 예산 예약이 반영된 건설 자재 주문 목록

### TryProcessMarket

시장 한 곳의 계약 주문을 모아 청산·정산한다.

- **입력** `IReadOnlyList<ConstructionMandate> mandates` — 처리할 계약 목록 또는 계약 ID별 조회 사전 · `Dictionary<string, ProductState> products` — 상품명별 상태 또는 대상 상품 이름 목록 · `MoneyLedger ledger` — 해당 계좌와 거래를 소유하는 통화 원장
- **출력** `bool` — 개요의 작업이나 검사에 성공하면 `true`, 아니면 `false`

### ValidateProducts

시장의 상품 키와 상품 상태가 일치하는지 검증한다.

- **입력** `Dictionary<string, ProductState> products` — 상품명별 상태 또는 대상 상품 이름 목록
- **출력** 없음

### OrderId

프로젝트와 상품으로 길이 접두사가 있는 주문 식별자를 만든다.

- **입력** `string projectId` — 주문 식별자를 구성할 프로젝트 ID · `string productName` — 조회하거나 주문할 상품명
- **출력** `string` — 주문의 계좌·프로젝트·상품 구성요소를 조합한 충돌 방지 식별자

### FloorShare

가중치에 따른 예산 몫을 내림한다.

- **입력** `long total` — 배분하거나 집계할 값의 총합 · `long weight` — 이 항목이 차지하는 배분 가중치 · `long totalWeight` — 비례 배분에 사용할 가중치 합계
- **출력** `long` — 비례 배분에서 이 항목이 얻는 내림 정수 몫

## ConstructionProcurement.BuyerPlan

| 함수 | 접근 |
| --- | --- |
| [[#BuyerPlan (생성자)]] | `public` |

### BuyerPlan (생성자)

구매자 계좌와 시작 예산을 보관한다.

- **입력** `MoneyAccount account` — 등록·검사·조회할 화폐 계좌 · `long startingBudget` — 수집을 시작할 때 구매자가 가진 가용 예산
- **출력** 생성한 `BuyerPlan` 인스턴스

## ConstructionProcurement.ProjectPlan

| 함수 | 접근 |
| --- | --- |
| [[#ProjectPlan (생성자)]] | `public` |

### ProjectPlan (생성자)

계약에 해당하는 주문 수령자를 준비한다.

- **입력** `ConstructionMandate mandate` — 발주 또는 진행 중인 건설 계약
- **출력** 생성한 `ProjectPlan` 인스턴스

## ConstructionProcurement.ItemPlan

| 함수 | 접근 |
| --- | --- |
| [[#ItemPlan (생성자)]] | `public` |

### ItemPlan (생성자)

계약 품목의 부족 수량과 평가액을 보관한다.

- **입력**
  - `ProjectPlan project` — 주문을 준비 중인 건설 프로젝트
  - `ProductState product` — 거래·가격·재고를 처리할 상품 상태
  - `long remaining` — 이 주문에서 자재를 더 확보해야 하는 수량
  - `long valuation` — 자재 주문의 비용 평가액
- **출력** 생성한 `ItemPlan` 인스턴스

## ConstructionProcurement.ProjectRecipient

| 함수 | 접근 |
| --- | --- |
| [[#ProjectRecipient (생성자)]] | `public` |
| [[#TryPrepareReceipt]] | `public` |

### ProjectRecipient (생성자)

계약별로 체결을 수령할 객체를 생성한다.

- **입력** `ConstructionMandate mandate` — 발주 또는 진행 중인 건설 계약
- **출력** 생성한 `ProjectRecipient` 인스턴스

### TryPrepareReceipt

해당 계약의 체결 수량과 비용을 합산해 수령을 준비한다.

- **입력** `IReadOnlyList<MarketOrderFill> fills` — 체결된 주문과 수량·단가의 목록
- **출력** `bool` — 개요의 작업이나 검사에 성공하면 `true`, 아니면 `false` · `out IPreparedMarketReceipt receipt` — 정산이 성공한 뒤 수령자가 확정할 수령 객체

## ConstructionProcurement.ProjectReceipt

| 함수 | 접근 |
| --- | --- |
| [[#ProjectReceipt (생성자)]] | `public` |
| [[#Commit]] | `public` |

### ProjectReceipt (생성자)

계약과 준비된 자재 수령 계획을 묶는다.

- **입력** `ConstructionMandate mandate` — 발주 또는 진행 중인 건설 계약 · `ConstructionMaterials.Acquisition acquisition` — 품목별 확보량과 지출을 확정할 자재 수령 계획
- **출력** 생성한 `ProjectReceipt` 인스턴스

### Commit

프로젝트의 준비된 자재 인수를 한 번 확정한다.

- **입력** 없음
- **출력** 없음
