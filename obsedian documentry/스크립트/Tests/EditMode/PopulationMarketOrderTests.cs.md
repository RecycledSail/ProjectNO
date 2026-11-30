# PopulationMarketOrderTests.cs

민족집단 식량 주문, 예산과 수령

[대분류](../../../%EC%8A%A4%ED%81%AC%EB%A6%BD%ED%8A%B8%20%EB%8C%80%EB%B6%84%EB%A5%98.md) · [원본 C#](../../../../Assets/Tests/EditMode/PopulationMarketOrderTests.cs) · [관련 기능](../../../EditMode%20%ED%85%8C%EC%8A%A4%ED%8A%B8%20%C2%B7%20%EA%B2%BD%EC%A0%9C%EC%99%80%20%EC%8B%9C%EC%9E%A5.md)

## 클래스와 형식

[[#PopulationMarketOrderTests]] · [[#PopulationMarketOrderTests.Context]]

## PopulationMarketOrderTests

| 함수 | 접근 |
| --- | --- |
| [[#CollectFoodOrders_ConfiguredTenPercentCapLimitsBidAndReservation]] | `public` |
| [[#CollectFoodOrders_ChoosesLowestPriceThenHighestStockThenNameWithoutMutation]] | `public` |
| [[#FoodRecipients_CompeteByBidAndEachUpdatesLivingStandardOnce]] | `public` |
| [[#CollectFoodOrders_ReturnsEveryPopulationRecipientForZeroOutcomes]] | `public` |
| [[#CollectFoodOrders_ProducesAZeroFillRecipientWhenNoFoodDefinitionExists]] | `public` |
| [[#CollectFoodOrders_UsesExactMarketAccessProductIdentityForConnectedAndIsolatedMarkets]] | `public` |
| [[#FoodRecipient_RejectsForeignOrdersAndZeroReceiptSupersedesEarlierReceipt]] | `public` |
| [[#FoodRecipient_CommitsPositiveAndZeroReceiptsExactlyOnceAndIgnoresStaleReceipt]] | `public` |
| [[#Collect]] | `private` |
| [[#Resolve]] | `private` |
| [[#Plan]] | `private` |
| [[#Settle]] | `private` |
| [[#TryPrepare]] | `private` |
| [[#Commit]] | `private` |
| [[#Items]] | `private` |
| [[#Get]] | `private` |
| [[#Set]] | `private` |
| [[#Balance]] | `private` |

### CollectFoodOrders_ConfiguredTenPercentCapLimitsBidAndReservation

Configured Ten Percent Cap Limits Bid And Reservation 동작을 검증한다.

- **입력** 없음
- **출력** 반환값 없음. NUnit이 단언 성공 여부를 기록

### CollectFoodOrders_ChoosesLowestPriceThenHighestStockThenNameWithoutMutation

Chooses Lowest Price Then Highest Stock Then Name Without Mutation 동작을 검증한다.

- **입력** 없음
- **출력** 반환값 없음. NUnit이 단언 성공 여부를 기록

### FoodRecipients_CompeteByBidAndEachUpdatesLivingStandardOnce

Compete By Bid And Each Updates Living Standard Once 동작을 검증한다.

- **입력** 없음
- **출력** 반환값 없음. NUnit이 단언 성공 여부를 기록

### CollectFoodOrders_ReturnsEveryPopulationRecipientForZeroOutcomes

Returns Every Population Recipient For Zero Outcomes 동작을 검증한다.

- **입력** 없음
- **출력** 반환값 없음. NUnit이 단언 성공 여부를 기록

### CollectFoodOrders_ProducesAZeroFillRecipientWhenNoFoodDefinitionExists

Produces AZero Fill Recipient When No Food Definition Exists 동작을 검증한다.

- **입력** 없음
- **출력** 반환값 없음. NUnit이 단언 성공 여부를 기록

### CollectFoodOrders_UsesExactMarketAccessProductIdentityForConnectedAndIsolatedMarkets

Uses Exact Market Access Product Identity For Connected And Isolated Markets 동작을 검증한다.

- **입력** 없음
- **출력** 반환값 없음. NUnit이 단언 성공 여부를 기록

### FoodRecipient_RejectsForeignOrdersAndZeroReceiptSupersedesEarlierReceipt

Rejects Foreign Orders And Zero Receipt Supersedes Earlier Receipt 동작을 검증한다.

- **입력** 없음
- **출력** 반환값 없음. NUnit이 단언 성공 여부를 기록

### FoodRecipient_CommitsPositiveAndZeroReceiptsExactlyOnceAndIgnoresStaleReceipt

Commits Positive And Zero Receipts Exactly Once And Ignores Stale Receipt 동작을 검증한다.

- **입력** 없음
- **출력** 반환값 없음. NUnit이 단언 성공 여부를 기록

### Collect

Collect 조건을 검사한다.

- **입력** `Context context` — 테스트 시나리오에서 공유하는 구매자·시장·원장 등의 상태 · `object access` — 시장 ID·상품 사전·원장을 담은 시장 접근 정보 (기본값 `null`) · `object settings` — 시장 가격 한도나 외곽선 패스를 정하는 설정 (기본값 `null`)
- **출력** `object` — 조달에서 수집한 자재 주문 목록

### Resolve

Resolve 조건을 검사한다.

- **입력** `object province` — 처리·표시할 지역 참조 또는 이름
- **출력** `object` — 지역의 시장 접근 결과

### Plan

Plan 조건을 검사한다.

- **입력** `Context context` — 테스트 시나리오에서 공유하는 구매자·시장·원장 등의 상태 · `IReadOnlyList<object> orders` — 청산 계획 또는 수령 검증에 사용하는 시장 주문 목록
- **출력** `object` — 검증할 상품별 청산 및 정산 계획

### Settle

Settle 테스트 보조 작업을 처리한다.

- **입력** `object plan` — 검증·적용할 청산·정책·초기화 계획 · `object ledger` — 해당 계좌와 거래를 소유하는 통화 원장 · `IReadOnlyList<object> recipients` — 체결 수령을 검증할 시장 수령자 목록
- **출력** `bool` — 개요의 작업이나 검사에 성공하면 `true`, 아니면 `false`

### TryPrepare

Prepare 테스트에서 해당 작업을 호출

- **입력** `object recipient` — 정산 후 체결 물량을 받을 수령자 · `object fills` — 체결된 주문과 수량·단가의 목록
- **출력** `bool` — 개요의 작업이나 검사에 성공하면 `true`, 아니면 `false` · `out object receipt` — 검증을 통과해 확정 대기 중인 수령 계획

### Commit

Commit 테스트 보조 작업을 처리한다.

- **입력** `object receipt` — 검증을 통과해 확정 대기 중인 수령 계획
- **출력** 없음

### Items

Items 테스트 보조 작업을 처리한다.

- **입력** `object source` — 자재 이전 또는 잔액 계산의 출발 대상 · `string property` — 조회할 프로퍼티명 또는 시작 보유 자산
- **출력** `IReadOnlyList<object>` — 입력 컬렉션 또는 해당 멤버를 객체 목록으로 변환한 결과

### Get

`ReflectionTestHelpers.Get(instance, member)` 값을 반환한다.

- **입력** `object instance` — 검사하거나 리플렉션으로 호출할 테스트 객체 · `string member` — 리플렉션으로 접근할 멤버 이름
- **출력** `object` — 지정한 객체나 형식에서 리플렉션으로 읽은 값

### Set

`ReflectionTestHelpers.Set(instance, member, value)` 값을 반환한다.

- **입력** `object instance` — 검사하거나 리플렉션으로 호출할 테스트 객체 · `string member` — 리플렉션으로 접근할 멤버 이름 · `object value` — 검증·변환·할당할 값
- **출력** 없음

### Balance

계좌의 잔액을 읽는다.

- **입력** `object populationOrAccount` — 계좌 ID를 읽을 주민 또는 계좌
- **출력** `long` — 테스트에서 기대값과 비교할 계좌 잔액

## PopulationMarketOrderTests.Context

| 함수 | 접근 |
| --- | --- |
| [[#Context (생성자)]] | `public` |
| [[#AddPopulation]] | `public` |
| [[#AddProduct]] | `public` |
| [[#AddNationalProduct]] | `public` |
| [[#SetFoods]] | `public` |
| [[#Initialize]] | `public` |
| [[#Snapshot]] | `public` |
| [[#Dispose]] | `public` |

### Context (생성자)

비교나 실행에 쓸 테스트 데이터를 초기화한다.

- **입력** 없음
- **출력** 생성한 `Context` 인스턴스

### AddPopulation

Population 테스트 대상에 추가

- **입력**
  - `string cultureName` — 테스트 집단에 줄 문화 이름
  - `int count` — 입력 데이터 수 또는 검사할 UI 수량 표시 컴포넌트
  - `long balance` — 테스트 계좌의 시작 또는 검증 대상 잔액
  - `double livingStandard` — 테스트 집단에 설정할 초기 생활수준
- **출력** `object` — 지역에 추가한 테스트 민족집단

### AddProduct

Product 테스트 대상에 추가

- **입력** `string name` — 대상 객체의 이름 또는 조회 키 · `int price` — 상품에 설정하거나 비교할 테스트 기준 단가 · `int stock` — 개별 상품에 설정하거나 비교할 보유 수량
- **출력** `object` — 해당 시장에 등록한 상품 상태

### AddNationalProduct

National Product 테스트 대상에 추가

- **입력** `string name` — 대상 객체의 이름 또는 조회 키 · `int price` — 상품에 설정하거나 비교할 테스트 기준 단가 · `int stock` — 개별 상품에 설정하거나 비교할 보유 수량
- **출력** `object` — 국가 시장에 등록한 상품 상태

### SetFoods

Foods 테스트 값 설정

- **입력** `params string[] names` — 준비하거나 비교할 이름 목록
- **출력** 없음

### Initialize

Initialize 조건을 검사한다.

- **입력** 없음
- **출력** 없음

### Snapshot

실패 후 상태와 비교할 스냅샷을 보관한다.

- **입력** `object population` — 주민 민족집단 또는 분대 인원수
- **출력** `string` — 이후 검증에서 비교할 스냅샷

### Dispose

테스트에 사용한 리소스를 정리한다.

- **입력** 없음
- **출력** 없음
