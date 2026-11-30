# MarketPriceTests.cs

가격 상한과 주간 가격 압력

[대분류](../../../%EC%8A%A4%ED%81%AC%EB%A6%BD%ED%8A%B8%20%EB%8C%80%EB%B6%84%EB%A5%98.md) · [원본 C#](../../../../Assets/Tests/EditMode/MarketPriceTests.cs) · [관련 기능](../../../EditMode%20%ED%85%8C%EC%8A%A4%ED%8A%B8%20%C2%B7%20%EA%B2%BD%EC%A0%9C%EC%99%80%20%EC%8B%9C%EC%9E%A5.md)

## 클래스와 형식

[[#MarketPriceTests]] · [[#MarketPriceTests.ProductStateSnapshot]] · [[#MarketPriceTests.InventoryLotSnapshot]]

## MarketPriceTests

| 함수 | 접근 |
| --- | --- |
| [[#CalculateMaximumBid_UsesConfiguredCeilingAndAffordableInt64Budget]] | `public` |
| [[#CalculateNextPrice_LargePricesSaturateWithoutWrapping]] | `public` |
| [[#CalculateNextPrice_HandlesEmptyAndOneSidedMarkets]] | `public` |
| [[#MarketPriceSettings_RejectsValuesOutsideBasisPointBounds]] | `public` |
| [[#GlobalMarketPriceSettings_UsesConfiguredDefaults]] | `public` |
| [[#CalculateNextPrice_UsesFractionalDemandToStockRatio]] | `public` |
| [[#CalculateNextPrice_NeverDropsBelowOne]] | `public` |
| [[#CalculateNextPrice_RejectsNonFiniteElasticity]] | `public` |
| [[#CalculateNextPrice_ClampsWeeklyChangeToTwentyFivePercent]] | `public` |
| [[#ProductState_BeginWeek_ResetsWeeklyMarketStateAndRecordsReferencePrice]] | `public` |
| [[#ProductState_CommitClearingStatistics_PreservesActualDemandMeaning]] | `public` |
| [[#ProductState_CommitClearingStatistics_RejectsSoldQuantityDifferentFromActualSales]] | `public` |
| [[#ProductState_CommitClearingStatistics_RejectsSalesBeyondAvailableStockWithoutMutation]] | `public` |
| [[#Calculate]] | `private` |
| [[#AssertConstructorRejects]] | `private` |
| [[#Snapshot]] | `private` |
| [[#InventoryLots]] | `private` |

### CalculateMaximumBid_UsesConfiguredCeilingAndAffordableInt64Budget

Uses Configured Ceiling And Affordable Int64 Budget 동작을 검증한다.

- **입력**
  - `int reference` — 기대 가격 계산에 사용하는 비교 기준 단가
  - `int quantity` — 주문·출고·추가할 상품 수량
  - `long budget` — 주문에 사용할 금액 또는 화면이 편집하는 예산 정책
  - `int expected` — 검증에서 기대하는 정수값
- **출력** 반환값 없음. NUnit이 단언 성공 여부를 기록

### CalculateNextPrice_LargePricesSaturateWithoutWrapping

Large Prices Saturate Without Wrapping 동작을 검증한다.

- **입력**
  - `int previous` — 비교 기준값 또는 복원할 이전 전역 상태
  - `int demand` — 상품에 설정하거나 비교할 수요량
  - `int stock` — 개별 상품에 설정하거나 비교할 보유 수량
  - `int expected` — 검증에서 기대하는 정수값
- **출력** 반환값 없음. NUnit이 단언 성공 여부를 기록

### CalculateNextPrice_HandlesEmptyAndOneSidedMarkets

Handles Empty And One Sided Markets 동작을 검증한다. NUnit이 선언된 입력 사례마다 같은 검증을 실행한다.

- **입력**
  - `int previous` — 비교 기준값 또는 복원할 이전 전역 상태
  - `int demand` — 상품에 설정하거나 비교할 수요량
  - `int stock` — 개별 상품에 설정하거나 비교할 보유 수량
  - `int expected` — 검증에서 기대하는 정수값
- **출력** 반환값 없음. NUnit이 단언 성공 여부를 기록

### MarketPriceSettings_RejectsValuesOutsideBasisPointBounds

Rejects Values Outside Basis Point Bounds 동작을 검증한다.

- **입력** 없음
- **출력** 반환값 없음. NUnit이 단언 성공 여부를 기록

### GlobalMarketPriceSettings_UsesConfiguredDefaults

Uses Configured Defaults 동작을 검증한다.

- **입력** 없음
- **출력** 반환값 없음. NUnit이 단언 성공 여부를 기록

### CalculateNextPrice_UsesFractionalDemandToStockRatio

Uses Fractional Demand To Stock Ratio 동작을 검증한다.

- **입력** 없음
- **출력** 반환값 없음. NUnit이 단언 성공 여부를 기록

### CalculateNextPrice_NeverDropsBelowOne

Never Drops Below One 동작을 검증한다.

- **입력** 없음
- **출력** 반환값 없음. NUnit이 단언 성공 여부를 기록

### CalculateNextPrice_RejectsNonFiniteElasticity

Rejects Non Finite Elasticity 동작을 검증한다. NUnit이 선언된 입력 사례마다 같은 검증을 실행한다.

- **입력** `float elasticity` — 수급 변화에 대한 가격 민감도
- **출력** 반환값 없음. NUnit이 단언 성공 여부를 기록

### CalculateNextPrice_ClampsWeeklyChangeToTwentyFivePercent

Clamps Weekly Change To Twenty Five Percent 동작을 검증한다.

- **입력** 없음
- **출력** 반환값 없음. NUnit이 단언 성공 여부를 기록

### ProductState_BeginWeek_ResetsWeeklyMarketStateAndRecordsReferencePrice

Begin Week · Resets Weekly Market State And Records Reference Price 동작을 검증한다.

- **입력** 없음
- **출력** 반환값 없음. NUnit이 단언 성공 여부를 기록

### ProductState_CommitClearingStatistics_PreservesActualDemandMeaning

Commit Clearing Statistics · Preserves Actual Demand Meaning 동작을 검증한다.

- **입력** 없음
- **출력** 반환값 없음. NUnit이 단언 성공 여부를 기록

### ProductState_CommitClearingStatistics_RejectsSoldQuantityDifferentFromActualSales

Commit Clearing Statistics · Rejects Sold Quantity Different From Actual Sales 동작을 검증한다.

- **입력** 없음
- **출력** 반환값 없음. NUnit이 단언 성공 여부를 기록

### ProductState_CommitClearingStatistics_RejectsSalesBeyondAvailableStockWithoutMutation

Commit Clearing Statistics · Rejects Sales Beyond Available Stock Without Mutation 동작을 검증한다.

- **입력** 없음
- **출력** 반환값 없음. NUnit이 단언 성공 여부를 기록

### Calculate

Calculate 조건을 검사한다.

- **입력**
  - `int previousPrice` — 이번 주 시작 기준가격
  - `int requestedDemand` — 유효한 예산 예약을 갖춘 전체 주문 수량
  - `int availableStock` — 체결에 쓸 수 있는 상품 재고 수량
  - `float elasticity` — 수급 변화에 대한 가격 민감도
  - `object settings` — 시장 가격 한도나 외곽선 패스를 정하는 설정
- **출력** `int` — 입력 가격·수급 조건을 적용해 계산한 다음 가격

### AssertConstructorRejects

Constructor Rejects 기대 조건 검사

- **입력** `int smoothingBasisPoints` — 수급 기반 목표가격을 반영하는 비율(bp) · `int maxWeeklyChangeBasisPoints` — 기준가격의 주간 변화 한도(bp) · `string parameterName` — 오류에 들어갈 이름을 확인할 매개변수
- **출력** 없음

### Snapshot

실패 후 상태와 비교할 스냅샷을 보관한다.

- **입력** `object product` — 거래·가격·재고를 처리할 상품 상태
- **출력** `ProductStateSnapshot` — 이후 검증에서 비교할 스냅샷

### InventoryLots

Inventory Lots 테스트 보조 작업을 처리한다.

- **입력** `object product` — 거래·가격·재고를 처리할 상품 상태
- **출력** `IReadOnlyList<InventoryLotSnapshot>` — 공급자 계좌별 재고 수량을 기록한 비교 목록

## MarketPriceTests.ProductStateSnapshot

| 함수 | 접근 |
| --- | --- |
| [[#ProductStateSnapshot (생성자)]] | `public` |
| [[#Equals (other)]] | `public` |
| [[#GetHashCode (인수 없음)]] | `public` |

### ProductStateSnapshot (생성자)

비교나 실행에 쓸 테스트 데이터를 초기화한다.

- **입력**
  - `string productName` — 조회하거나 주문할 상품명
  - `int stock` — 개별 상품에 설정하거나 비교할 보유 수량
  - `int price` — 상품에 설정하거나 비교할 테스트 기준 단가
  - `int lastPrice` — 테스트 상품의 이전 기준가격
  - `int lastDemand` — 비교하거나 복원할 실제 체결 수요
  - `int lastSupply` — 비교하거나 복원할 이번 주 신규 공급량
  - `int requestedDemand` — 유효한 예산 예약을 갖춘 전체 주문 수량
  - `int unmetDemand` — 테스트에서 비교할 미체결 유효 주문량
  - `int lastClearingPrice` — 테스트 상품의 마지막 체결 단가
  - `float elasticity` — 수급 변화에 대한 가격 민감도
  - `IReadOnlyList<InventoryLotSnapshot> inventoryLots` — 비교할 공급자별 재고 묶음 스냅샷
- **출력** 생성한 `ProductStateSnapshot` 인스턴스

### Equals (other)

Equals 테스트 보조 작업을 처리한다.

- **입력** `object other` — 현재 값과 비교할 같은 종류의 키 또는 상태
- **출력** `bool` — 지정한 비교 기준에서 같으면 `true`, 다르면 `false`

### GetHashCode (인수 없음)

Hash Code 테스트 값 조회

- **입력** 없음
- **출력** `int` — 스냅샷의 비교 필드로 계산한 해시 코드

## MarketPriceTests.InventoryLotSnapshot

| 함수 | 접근 |
| --- | --- |
| [[#InventoryLotSnapshot (생성자)]] | `public` |
| [[#InventoryLotSnapshot.Equals (other)]] | `public` |
| [[#InventoryLotSnapshot.GetHashCode (인수 없음)]] | `public` |

### InventoryLotSnapshot (생성자)

비교나 실행에 쓸 테스트 데이터를 초기화한다.

- **입력** `object supplier` — 재고를 소유하고 판매대금을 받을 공급자 계좌 · `int quantity` — 주문·출고·추가할 상품 수량
- **출력** 생성한 `InventoryLotSnapshot` 인스턴스

### InventoryLotSnapshot.Equals (other)

Equals 테스트 보조 작업을 처리한다.

- **입력** `object other` — 현재 값과 비교할 같은 종류의 키 또는 상태
- **출력** `bool` — 지정한 비교 기준에서 같으면 `true`, 다르면 `false`

### InventoryLotSnapshot.GetHashCode (인수 없음)

Hash Code 테스트 값 조회

- **입력** 없음
- **출력** `int` — 스냅샷의 비교 필드로 계산한 해시 코드
