# WeeklyMarketSimulation.cs

주민·공장·건설 주문의 예산을 통합하고 시장별 주간 경매를 실행한다.

[대분류](../../../%EC%8A%A4%ED%81%AC%EB%A6%BD%ED%8A%B8%20%EB%8C%80%EB%B6%84%EB%A5%98.md) · [원본 C#](../../../../Assets/Scripts/Class/WeeklyMarketSimulation.cs) · [관련 기능](../../../%EA%B5%AD%EA%B0%80%20%EA%B3%B5%EC%9C%A0%EC%8B%9C%EC%9E%A5%20%EA%B2%BD%EB%A7%A4%EC%99%80%20%EA%B0%80%EA%B2%A9%20%ED%98%95%EC%84%B1.md)

## 클래스와 형식

[[#WeeklyMarketReport]] · [[#WeeklyMarketSimulation]] · [[#WeeklyMarketSimulation.MarketBatch]] · [[#WeeklyMarketSimulation.ReferenceComparer]]

## WeeklyMarketReport

| 함수 | 접근 |
| --- | --- |
| [[#WeeklyMarketReport (생성자)]] | `internal` |

### WeeklyMarketReport (생성자)

성공·실패 시장과 주문 수, 실행 시간 통계를 보관한다.

- **입력**
  - `IEnumerable<string> successfulMarketIds` — 해당 주에 정상 처리한 시장 ID 목록
  - `IEnumerable<string> failedMarketIds` — 이번 주 처리에서 실패한 시장 ID
  - `int orderCount` — 수집 또는 집계한 시장 주문 수
  - `int sortedOrderCount` — 청산 업무에서 정렬한 주문 수
  - `long elapsedTicks` — 벤치마크 또는 처리에 걸린 계측기 틱
- **출력** 생성한 `WeeklyMarketReport` 인스턴스

## WeeklyMarketSimulation

| 함수 | 접근 |
| --- | --- |
| [[#Process]] | `public` |
| [[#CollectPopulationOrders]] | `private` |
| [[#CollectFactoryOrders]] | `private` |
| [[#CollectConstructionOrders]] | `private` |
| [[#StartingBudgets]] | `private` |
| [[#AddStartingBudget]] | `private` |
| [[#AddSaturated]] | `private` |
| [[#TryGetBatch]] | `private` |
| [[#RegisterMarket]] | `private` |
| [[#MarkFailed]] | `private` |
| [[#ExpectedAccessId]] | `private` |
| [[#CanonicalNations]] | `private` |
| [[#CanonicalProvinces]] | `private` |
| [[#IsStructuralFailure]] | `private` |

### Process

주민·공장·건설 순서로 주문 예산을 예약하고 시장별로 청산한다. 한 시장의 구조적 실패를 보고서에 기록하고 다른 시장은 계속 처리한다.

- **입력**
  - `IEnumerable<Nation> nations` — 일괄 처리 또는 초기화할 국가 목록
  - `IEnumerable<Province> provinces` — 전체 또는 일괄 처리 대상 지역 목록
  - `ISet<Province> paidProvinces` — 해당 주 임금 정산에 성공한 지역 목록
  - `EconomicEngine economicEngine` — 주민 주문을 수집하는 경제 엔진
  - `MarketPriceSettings settings` — 경매 기준 단가와 다음 주 가격에 적용할 상한·평활화 설정
- **출력** `WeeklyMarketReport` — 성공·실패 시장 ID, 주문 수, 정렬 수와 처리 시간을 담은 보고서

### CollectPopulationOrders

민족집단이 접근할 수 있는 시장으로 식량 주문을 전달한다.

- **입력**
  - `IEnumerable<Province> provinces` — 전체 또는 일괄 처리 대상 지역 목록
  - `IReadOnlyDictionary<Province, MarketAccessContext> accessByProvince` — 지역별로 확인된 접근 시장 정보
  - `IReadOnlyDictionary<Dictionary<string, ProductState>, MarketBatch> markets` — 상품 사전의 참조별로 묶은 시장 배치 사전
  - `IDictionary<MoneyAccount, long> remainingBudgets` — 구매자별로 아직 주문에 예약할 수 있는 금액 사전
  - `EconomicEngine economicEngine` — 주민 주문을 수집하는 경제 엔진
  - `MarketPriceSettings settings` — 경매 기준 단가와 다음 주 가격에 적용할 상한·평활화 설정
- **출력** 없음

### CollectFactoryOrders

일반 건물의 주문을 해당 시장 배치에 추가한다.

- **입력**
  - `IEnumerable<Province> provinces` — 전체 또는 일괄 처리 대상 지역 목록
  - `IReadOnlyDictionary<Province, MarketAccessContext> accessByProvince` — 지역별로 확인된 접근 시장 정보
  - `IReadOnlyDictionary<Dictionary<string, ProductState>, MarketBatch> markets` — 상품 사전의 참조별로 묶은 시장 배치 사전
  - `IDictionary<MoneyAccount, long> remainingBudgets` — 구매자별로 아직 주문에 예약할 수 있는 금액 사전
  - `ISet<Province> paidProvinces` — 해당 주 임금 정산에 성공한 지역 목록
  - `MarketPriceSettings settings` — 경매 기준 단가와 다음 주 가격에 적용할 상한·평활화 설정
- **출력** 없음

### CollectConstructionOrders

활성 계약을 시장별로 분류해 자재 주문을 추가한다.

- **입력**
  - `IEnumerable<ConstructionMandate> projects` — 시장에서 자재 구매를 처리할 프로젝트 목록
  - `IReadOnlyDictionary<Province, MarketAccessContext> accessByProvince` — 지역별로 확인된 접근 시장 정보
  - `IReadOnlyDictionary<Dictionary<string, ProductState>, MarketBatch> markets` — 상품 사전의 참조별로 묶은 시장 배치 사전
  - `IDictionary<MoneyAccount, long> remainingBudgets` — 구매자별로 아직 주문에 예약할 수 있는 금액 사전
  - `ISet<string> directFailures` — 주문 수집 중 이미 실패로 표시된 시장 ID 집합
  - `MarketPriceSettings settings` — 경매 기준 단가와 다음 주 가격에 적용할 상한·평활화 설정
- **출력** 없음

### StartingBudgets

주문 전 구매자 시작 잔액을 계좌별로 모은다.

- **입력** `IEnumerable<Nation> nations` — 일괄 처리 또는 초기화할 국가 목록 · `IEnumerable<Province> provinces` — 전체 또는 일괄 처리 대상 지역 목록 · `IEnumerable<ConstructionMandate> projects` — 시장에서 자재 구매를 처리할 프로젝트 목록
- **출력** `Dictionary<MoneyAccount, long>` — 주문 수집 시작 시점의 구매자별 잔액 사전

### AddStartingBudget

시장 간에 공유할 계좌의 시작 잔액을 등록한다.

- **입력** `IDictionary<MoneyAccount, long> budgets` — 계좌별로 아직 예약할 수 있는 예산 사전 · `MoneyAccount account` — 등록·검사·조회할 화폐 계좌
- **출력** 없음

### AddSaturated

수를 상한을 넘지 않도록 합산한다.

- **입력** `int left` — 비교할 첫 번째 값 · `int right` — 비교할 두 번째 값
- **출력** `int` — 상한 범위 안에서 합친 정수값

### TryGetBatch

시장 접근 정보를 해당 시장 배치와 대조한다.

- **입력** `Province province` — 처리·표시할 지역 참조 또는 이름 · `IReadOnlyDictionary<Province, MarketAccessContext> accessByProvince` — 지역별로 확인된 접근 시장 정보 · `IReadOnlyDictionary<Dictionary<string, ProductState>, MarketBatch> markets` — 상품 사전의 참조별로 묶은 시장 배치 사전
- **출력**
  - `bool` — 개요의 작업이나 검사에 성공하면 `true`, 아니면 `false`
  - `out MarketAccessContext access` — 시장 ID·상품 사전·원장을 담은 시장 접근 정보
  - `out MarketBatch market` — 한 시장의 주문·수령자를 모은 처리 묶음

### RegisterMarket

유효한 시장과 원장을 배치에 등록한다.

- **입력**
  - `IDictionary<Dictionary<string, ProductState>, MarketBatch> markets` — 상품 사전의 참조별로 묶은 시장 배치 사전
  - `string stableId` — 입력 순서와 무관하게 대상을 구분하는 ID
  - `Dictionary<string, ProductState> products` — 상품명별 상태 또는 대상 상품 이름 목록
  - `MoneyLedger ledger` — 해당 계좌와 거래를 소유하는 통화 원장
- **출력** 없음

### MarkFailed

시장의 구조적 실패를 기록한다.

- **입력** `MarketBatch market` — 한 시장의 주문·수령자를 모은 처리 묶음 · `ISet<string> failed` — 실패 ID를 모으는 집합
- **출력** 없음

### ExpectedAccessId

지역의 수도 연결 상태로 예상 시장 ID를 정한다.

- **입력** `Province province` — 처리·표시할 지역 참조 또는 이름
- **출력** `string` — 연결 상태로 예상한 국가 또는 지역 시장 ID

### CanonicalNations

국가를 고유하고 안정적인 순서로 정렬한다.

- **입력** `IEnumerable<Nation> nations` — 일괄 처리 또는 초기화할 국가 목록
- **출력** `List<Nation>` — 중복·빈 참조를 정리해 안정적으로 정렬한 국가 목록

### CanonicalProvinces

지역을 고유하고 안정적인 순서로 정렬한다.

- **입력** `IEnumerable<Province> provinces` — 전체 또는 일괄 처리 대상 지역 목록
- **출력** `List<Province>` — 중복·빈 참조를 정리해 안정적으로 정렬한 지역 목록

### IsStructuralFailure

시장 처리 오류가 격리할 구조적 문제인지 판별한다.

- **입력** `Exception exception` — 실패 원인을 제공하는 예외 객체
- **출력** `bool` — 조건을 충족하면 `true`, 그렇지 않으면 `false`

## WeeklyMarketSimulation.MarketBatch

| 함수 | 접근 |
| --- | --- |
| [[#MarketBatch (생성자)]] | `public` |
| [[#Register]] | `public` |
| [[#Fail]] | `public` |

### MarketBatch (생성자)

시장 ID별 주문과 수령자를 모을 배치를 만든다.

- **입력** `Dictionary<string, ProductState> products` — 상품명별 상태 또는 대상 상품 이름 목록 · `MoneyLedger ledger` — 해당 계좌와 거래를 소유하는 통화 원장
- **출력** 생성한 `MarketBatch` 인스턴스

### Register

일치하는 시장 접근 정보를 배치에 연결한다.

- **입력** `string stableId` — 입력 순서와 무관하게 대상을 구분하는 ID · `MoneyLedger ledger` — 해당 계좌와 거래를 소유하는 통화 원장
- **출력** 없음

### Fail

배치에 시장 실패 사유를 기록한다.

- **입력** 없음
- **출력** 없음

## WeeklyMarketSimulation.ReferenceComparer

| 함수 | 접근 |
| --- | --- |
| [[#Equals]] | `public` |
| [[#GetHashCode]] | `public` |

### Equals

시장 묶음 키가 같은 시장과 원장을 가리키는지 검사한다.

- **입력** `T left` — 비교할 첫 번째 값 · `T right` — 비교할 두 번째 값
- **출력** `bool` — 지정한 비교 기준에서 같으면 `true`, 다르면 `false`

### GetHashCode

시장 묶음 키의 참조를 바탕으로 해시를 계산한다.

- **입력** `T value` — 검증·변환·할당할 값
- **출력** `int` — 동등성 기준에 맞춘 해시 코드
