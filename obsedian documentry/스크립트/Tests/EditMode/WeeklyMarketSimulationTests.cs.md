# WeeklyMarketSimulationTests.cs

주간 시장의 통합 주문과 실패 격리

[대분류](../../../%EC%8A%A4%ED%81%AC%EB%A6%BD%ED%8A%B8%20%EB%8C%80%EB%B6%84%EB%A5%98.md) · [원본 C#](../../../../Assets/Tests/EditMode/WeeklyMarketSimulationTests.cs) · [관련 기능](../../../EditMode%20%ED%85%8C%EC%8A%A4%ED%8A%B8%20%C2%B7%20%EA%B2%BD%EC%A0%9C%EC%99%80%20%EC%8B%9C%EC%9E%A5.md)

## 클래스와 형식

[[#WeeklyMarketSimulationTests]] · [[#WeeklyMarketSimulationTests.TestWorld]] · [[#WeeklyMarketSimulationTests.SharedOutcome]]

## WeeklyMarketSimulationTests

| 함수 | 접근 |
| --- | --- |
| [[#SetUp]] | `public` |
| [[#TearDown]] | `public` |
| [[#Process_ConfiguredTenPercentCapReachesEveryCollector]] | `public` |
| [[#Process_FailedPlannerDoesNotReportUnperformedBidSorts]] | `public` |
| [[#Process_ResidentsFactoriesAndConstructionClearOneSharedProductWithoutOrderBias]] | `public` |
| [[#Process_IsolatedMarketFailureDoesNotRollbackSuccessfulNationalMarket]] | `public` |
| [[#Process_ConstructionCanBuyMaterialProducedEarlierInTheSameWeek]] | `public` |
| [[#Process_FactoryPurchasesBecomeInputsForNextWeeksProduction]] | `public` |
| [[#Process_ZeroStockDemandStillFinalizesUpwardPricePressure]] | `public` |
| [[#Process_OneAccountCannotReserveItsStartingBalanceInTwoMarkets]] | `public` |
| [[#Process_MaterialFreeConstructionStillProgressesAfterEmptyMarketClearing]] | `public` |
| [[#RunSharedWorld]] | `private` |
| [[#SaveRecipe]] | `private` |
| [[#SnapshotProductAndPopulation]] | `private` |
| [[#ReportIds]] | `private` |
| [[#Inventory]] | `private` |
| [[#Material]] | `private` |
| [[#Get]] | `private` |
| [[#Set]] | `private` |
| [[#StaticDictionary]] | `private` |

### SetUp

테스트 전 데이터와 원래 값을 준비한다.

- **입력** 없음
- **출력** 없음

### TearDown

테스트에 사용한 상태를 정리하고 원래 값을 복원한다.

- **입력** 없음
- **출력** 없음

### Process_ConfiguredTenPercentCapReachesEveryCollector

Configured Ten Percent Cap Reaches Every Collector 동작을 검증한다.

- **입력** 없음
- **출력** 반환값 없음. NUnit이 단언 성공 여부를 기록

### Process_FailedPlannerDoesNotReportUnperformedBidSorts

Failed Planner Does Not Report Unperformed Bid Sorts 동작을 검증한다.

- **입력** 없음
- **출력** 반환값 없음. NUnit이 단언 성공 여부를 기록

### Process_ResidentsFactoriesAndConstructionClearOneSharedProductWithoutOrderBias

Residents Factories And Construction Clear One Shared Product Without Order Bias 동작을 검증한다.

- **입력** 없음
- **출력** 반환값 없음. NUnit이 단언 성공 여부를 기록

### Process_IsolatedMarketFailureDoesNotRollbackSuccessfulNationalMarket

Isolated Market Failure Does Not Rollback Successful National Market 동작을 검증한다.

- **입력** 없음
- **출력** 반환값 없음. NUnit이 단언 성공 여부를 기록

### Process_ConstructionCanBuyMaterialProducedEarlierInTheSameWeek

Construction Can Buy Material Produced Earlier In The Same Week 동작을 검증한다.

- **입력** 없음
- **출력** 반환값 없음. NUnit이 단언 성공 여부를 기록

### Process_FactoryPurchasesBecomeInputsForNextWeeksProduction

Factory Purchases Become Inputs For Next Weeks Production 동작을 검증한다.

- **입력** 없음
- **출력** 반환값 없음. NUnit이 단언 성공 여부를 기록

### Process_ZeroStockDemandStillFinalizesUpwardPricePressure

Zero Stock Demand Still Finalizes Upward Price Pressure 동작을 검증한다.

- **입력** 없음
- **출력** 반환값 없음. NUnit이 단언 성공 여부를 기록

### Process_OneAccountCannotReserveItsStartingBalanceInTwoMarkets

One Account Cannot Reserve Its Starting Balance In Two Markets 동작을 검증한다.

- **입력** 없음
- **출력** 반환값 없음. NUnit이 단언 성공 여부를 기록

### Process_MaterialFreeConstructionStillProgressesAfterEmptyMarketClearing

Material Free Construction Still Progresses After Empty Market Clearing 동작을 검증한다.

- **입력** 없음
- **출력** 반환값 없음. NUnit이 단언 성공 여부를 기록

### RunSharedWorld

Run Shared World 테스트 보조 작업을 처리한다.

- **입력** `bool reverse` — 입력 순서를 역순으로 바꾸어 실행할지 여부
- **출력** `SharedOutcome` — 시장 실행 뒤 비교할 상태와 처리 통계

### SaveRecipe

Recipe 복원할 값 보관

- **입력** `string name` — 대상 객체의 이름 또는 조회 키
- **출력** 없음

### SnapshotProductAndPopulation

Product And Population 비교할 현재 값을 기록

- **입력** `object product` — 거래·가격·재고를 처리할 상품 상태 · `object population` — 주민 민족집단 또는 분대 인원수
- **출력** `string` — 이후 검증에서 비교할 스냅샷

### ReportIds

Report Ids 테스트 보조 작업을 처리한다.

- **입력** `object report` — 주간 시장 처리에서 얻은 보고서 · `string member` — 리플렉션으로 접근할 멤버 이름
- **출력** `IReadOnlyList<string>` — 주간 보고서에서 가져온 성공 또는 실패 시장 ID 목록

### Inventory

`inventory.TryGetValue(product, out long quantity) ? quantity : 0L` 값을 반환한다.

- **입력** `object building` — 처리 대상 지역 건물 · `string product` — 거래·가격·재고를 처리할 상품 상태
- **출력** `long` — 건물의 투입재 전체 또는 지정 품목 보유량

### Material

Material 테스트 보조 작업을 처리한다.

- **입력** `object project` — 주문을 준비 중인 건설 프로젝트 · `string product` — 거래·가격·재고를 처리할 상품 상태
- **출력** `long` — 계약에 현재 확보된 해당 자재의 양

### Get

`ReflectionTestHelpers.Get(instance, member)` 값을 반환한다.

- **입력** `object instance` — 검사하거나 리플렉션으로 호출할 테스트 객체 · `string member` — 리플렉션으로 접근할 멤버 이름
- **출력** `object` — 지정한 객체나 형식에서 리플렉션으로 읽은 값

### Set

`ReflectionTestHelpers.Set(instance, member, value)` 값을 반환한다.

- **입력** `object instance` — 검사하거나 리플렉션으로 호출할 테스트 객체 · `string member` — 리플렉션으로 접근할 멤버 이름 · `object value` — 검증·변환·할당할 값
- **출력** 없음

### StaticDictionary

테스트에서 접근할 정적 카탈로그 사전을 조회한다.

- **입력** `string name` — 대상 객체의 이름 또는 조회 키
- **출력** `IDictionary` — 이름으로 조회한 전역 정적 사전

## WeeklyMarketSimulationTests.TestWorld

| 함수 | 접근 |
| --- | --- |
| [[#TestWorld (생성자)]] | `public` |
| [[#AddPopulation]] | `public` |
| [[#AddFactory]] | `public` |
| [[#AddProducer]] | `public` |
| [[#AddConstructionCompany]] | `public` |
| [[#Initialize]] | `public` |
| [[#PlaceProject]] | `public` |
| [[#AddNationalProduct]] | `public` |
| [[#AddLocalProduct]] | `public` |
| [[#LocalProduct]] | `public` |
| [[#HasLocalProduct]] | `public` |
| [[#Produce]] | `public` |
| [[#Process]] | `public` |
| [[#Progress]] | `public` |
| [[#AssertAudit]] | `public` |
| [[#Dispose]] | `public` |
| [[#AddProduct]] | `private` |
| [[#NewBuildingType]] | `private` |
| [[#InstallRecipe]] | `private` |
| [[#CreateProvinceSet]] | `private` |

### TestWorld (생성자)

비교나 실행에 쓸 테스트 데이터를 초기화한다.

- **입력** `string nationName` — 표시하거나 조회할 국가 이름 · `params bool[] connectedProvinces` — 각 테스트 지역의 수도 연결 여부 배열
- **출력** 생성한 `TestWorld` 인스턴스

### AddPopulation

Population 테스트 대상에 추가

- **입력**
  - `int provinceIndex` — 테스트 지역 배열에서 선택할 위치
  - `string cultureName` — 테스트 집단에 줄 문화 이름
  - `int count` — 입력 데이터 수 또는 검사할 UI 수량 표시 컴포넌트
  - `long balance` — 테스트 계좌의 시작 또는 검증 대상 잔액
  - `double livingStandard` — 테스트 집단에 설정할 초기 생활수준
- **출력** `object` — 지역에 추가한 테스트 민족집단

### AddFactory

Factory 테스트 대상에 추가

- **입력**
  - `int provinceIndex` — 테스트 지역 배열에서 선택할 위치
  - `string typeName` — 건물이나 리플렉션 대상 형식의 이름
  - `string input` — 공장 생산에 필요한 테스트 투입재 이름
  - `string output` — 공장의 테스트 산출 상품명
  - `int quantity` — 주문·출고·추가할 상품 수량
  - `long capital` — 건물 또는 계약에 제공할 시작 운영자금
- **출력** `object` — 테스트 지역에 레시피와 함께 추가한 공장

### AddProducer

Producer 테스트 대상에 추가

- **입력**
  - `int provinceIndex` — 테스트 지역 배열에서 선택할 위치
  - `string typeName` — 건물이나 리플렉션 대상 형식의 이름
  - `string output` — 공장의 테스트 산출 상품명
  - `int quantity` — 주문·출고·추가할 상품 수량
  - `long capital` — 건물 또는 계약에 제공할 시작 운영자금
- **출력** `object` — 연결한 테스트 생산 건물

### AddConstructionCompany

Construction Company 테스트 대상에 추가

- **입력** `int provinceIndex` — 테스트 지역 배열에서 선택할 위치 · `string typeName` — 건물이나 리플렉션 대상 형식의 이름 · `long capital` — 건물 또는 계약에 제공할 시작 운영자금
- **출력** `object` — 테스트 지역에 추가한 건설회사

### Initialize

Initialize 조건을 검사한다.

- **입력** 없음
- **출력** 없음

### PlaceProject

Place Project 조건을 검사한다.

- **입력**
  - `int provinceIndex` — 테스트 지역 배열에서 선택할 위치
  - `string typeName` — 건물이나 리플렉션 대상 형식의 이름
  - `int time` — 테스트 레시피에 필요한 건설 시간 설정
  - `params (string Name, int Quantity)[] materials` — 연결된 렌더러의 재질 배열
- **출력** `object` — 시나리오에 발주한 검증 대상 공사 계약

### AddNationalProduct

National Product 테스트 대상에 추가

- **입력**
  - `string name` — 대상 객체의 이름 또는 조회 키
  - `int price` — 상품에 설정하거나 비교할 테스트 기준 단가
  - `int stock` — 개별 상품에 설정하거나 비교할 보유 수량
  - `object supplier` — 재고를 소유하고 판매대금을 받을 공급자 계좌 (기본값 `null`)
- **출력** `object` — 국가 시장에 등록한 상품 상태

### AddLocalProduct

Local Product 테스트 대상에 추가

- **입력**
  - `int provinceIndex` — 테스트 지역 배열에서 선택할 위치
  - `string name` — 대상 객체의 이름 또는 조회 키
  - `int price` — 상품에 설정하거나 비교할 테스트 기준 단가
  - `int stock` — 개별 상품에 설정하거나 비교할 보유 수량
  - `object supplier` — 재고를 소유하고 판매대금을 받을 공급자 계좌 (기본값 `null`)
- **출력** `object` — 지역 시장에 등록한 상품 상태

### LocalProduct

Local Product 테스트 보조 작업을 처리한다.

- **입력** `int provinceIndex` — 테스트 지역 배열에서 선택할 위치 · `string name` — 대상 객체의 이름 또는 조회 키
- **출력** `object` — 지정 지역 시장에서 조회한 상품 상태

### HasLocalProduct

Local Product 테스트 조건 확인

- **입력** `int provinceIndex` — 테스트 지역 배열에서 선택할 위치 · `string name` — 대상 객체의 이름 또는 조회 키
- **출력** `bool` — 조건을 충족하면 `true`, 그렇지 않으면 `false`

### Produce

Produce 테스트 보조 작업을 처리한다.

- **입력** `int provinceIndex` — 테스트 지역 배열에서 선택할 위치
- **출력** 없음

### Process

Process 조건을 검사한다.

- **입력** `bool reverse` — 입력 순서를 역순으로 바꾸어 실행할지 여부 · `object settings` — 시장 가격 한도나 외곽선 패스를 정하는 설정 (기본값 `null`)
- **출력** `object` — 테스트 시장을 처리한 주간 보고서

### Progress

Progress 테스트 보조 작업을 처리한다.

- **입력** `double hours` — 계약에 적용할 테스트 공수
- **출력** 없음

### AssertAudit

통화 원장의 감사 성공을 검사한다.

- **입력** 없음
- **출력** 없음

### Dispose

테스트에 사용한 리소스를 정리한다.

- **입력** 없음
- **출력** 없음

### AddProduct

Product 테스트 대상에 추가

- **입력**
  - `object market` — 상품을 담는 시장 객체 또는 상품 상태 사전
  - `string name` — 대상 객체의 이름 또는 조회 키
  - `int price` — 상품에 설정하거나 비교할 테스트 기준 단가
  - `int stock` — 개별 상품에 설정하거나 비교할 보유 수량
  - `object supplier` — 재고를 소유하고 판매대금을 받을 공급자 계좌
- **출력** `object` — 해당 시장에 등록한 상품 상태

### NewBuildingType

Building Type 테스트 인스턴스 생성

- **입력** `string name` — 대상 객체의 이름 또는 조회 키 · `long workerNeeded` — 해당 건물 한 레벨에 필요한 노동자 수
- **출력** `object` — 테스트용 건물 유형 정의

### InstallRecipe

Recipe 테스트 정의 등록

- **입력** `string name` — 대상 객체의 이름 또는 조회 키 · `long initialCapital` — 테스트 건물 또는 레시피의 초기 운영자금 · `int time` — 테스트 레시피에 필요한 건설 시간 설정
- **출력** `object` — 전역 테스트 카탈로그에 설치한 레시피

### CreateProvinceSet

Province Set 테스트 데이터 구성

- **입력** `object[] values` — 합산·변환·적용할 값들의 목록
- **출력** `object` — 지정한 지역들로 동적으로 만든 집합

## WeeklyMarketSimulationTests.SharedOutcome

| 함수 | 접근 |
| --- | --- |
| [[#SharedOutcome (생성자)]] | `public` |

### SharedOutcome (생성자)

비교나 실행에 쓸 테스트 데이터를 초기화한다.

- **입력**
  - `string state` — 결정성 비교를 위해 기록한 현재 테스트 상태
  - `int orderCount` — 수집 또는 집계한 시장 주문 수
  - `int sortedOrderCount` — 청산 업무에서 정렬한 주문 수
  - `long elapsedTicks` — 벤치마크 또는 처리에 걸린 계측기 틱
  - `IReadOnlyList<string> successfulMarkets` — 처리가 성공했거나 성공해야 하는 시장 ID 목록
  - `IReadOnlyList<string> failedMarkets` — 실패해야 하거나 실제 실패한 시장 ID 목록
- **출력** 생성한 `SharedOutcome` 인스턴스
