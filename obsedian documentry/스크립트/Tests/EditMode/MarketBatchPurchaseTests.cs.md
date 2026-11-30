# MarketBatchPurchaseTests.cs

다수 구매자·상품의 배치 정산과 원자성

[대분류](../../../%EC%8A%A4%ED%81%AC%EB%A6%BD%ED%8A%B8%20%EB%8C%80%EB%B6%84%EB%A5%98.md) · [원본 C#](../../../../Assets/Tests/EditMode/MarketBatchPurchaseTests.cs) · [관련 기능](../../../EditMode%20%ED%85%8C%EC%8A%A4%ED%8A%B8%20%C2%B7%20%EA%B2%BD%EC%A0%9C%EC%99%80%20%EC%8B%9C%EC%9E%A5.md)

## 클래스와 형식

[[#MarketBatchPurchaseTests]] · [[#MarketBatchPurchaseTests.BatchContext]] · [[#MarketBatchPurchaseTests.BatchSnapshot]] · [[#MarketBatchPurchaseTests.ProductSnapshot]]

## MarketBatchPurchaseTests

| 함수 | 접근 |
| --- | --- |
| [[#EmptyBatch_DoesNotSucceed]] | `public` |
| [[#MarketBuyerRequest_BlankRequestIdIsRejected]] | `public` |
| [[#MarketBuyerRequest_MissingBuyerIsRejected]] | `public` |
| [[#MarketBuyerRequest_MissingProductIsRejected]] | `public` |
| [[#MarketBuyerRequest_NonPositiveQuantityIsRejected]] | `public` |
| [[#TryPurchaseBatch_TwoBuyersPurchaseOneProductAtomically]] | `public` |
| [[#TryPurchaseBatch_WhenSecondBuyerCannotAffordRequestChangesNothing]] | `public` |
| [[#TryPurchaseBatch_UsesProductTotalWhenCalculatingTax]] | `public` |
| [[#TryPurchaseBatch_UsesUniformExplicitPriceForBuyerSellerAndTax]] | `public` |
| [[#TryPurchaseBatch_MixedPricesForOneProductChangeNothing]] | `public` |
| [[#TryPurchaseBatch_WhenSupplierBelongsToAnotherLedgerChangesNothing]] | `public` |
| [[#TryPurchaseBatch_WhenBuyerBelongsToAnotherLedgerChangesNothing]] | `public` |
| [[#TryPurchaseBatch_DuplicateRequestIdChangesNothing]] | `public` |
| [[#TryPurchaseBatch_CombinedRequestsExceedingStockChangeNothing]] | `public` |
| [[#TryPurchaseBatch_OneBuyerCannotSplitUnaffordableTotalAcrossRequests]] | `public` |
| [[#TryPurchaseBatch_SaleIncomeDoesNotIncreaseBuyerAffordability]] | `public` |
| [[#TryPurchaseBatch_WhenLastDemandWouldOverflowChangesNothing]] | `public` |
| [[#TryPurchaseBatch_WhenTaxCalculationOverflowsChangesNothing]] | `public` |
| [[#TryPurchaseBatch_NonPositivePriceChangesNothing]] | `public` |
| [[#CreateContext]] | `private` |
| [[#AddAccount]] | `private` |
| [[#NewProduct]] | `private` |
| [[#Request (requestId, buyer, product, quantity)]] | `private` |
| [[#Request (requestId, buyer, product, quantity, unitPrice)]] | `private` |
| [[#Requests]] | `private` |
| [[#TryPurchaseBatch]] | `private` |
| [[#Snapshot]] | `private` |
| [[#SnapshotProduct]] | `private` |
| [[#AssertUnchanged]] | `private` |
| [[#AssertConstructorRejects]] | `private` |
| [[#Seal]] | `private` |
| [[#TransactionCount]] | `private` |
| [[#Balance]] | `private` |
| [[#GetInt]] | `private` |
| [[#GetLong]] | `private` |
| [[#New]] | `private` |
| [[#Call (instance, name, arguments)]] | `private` |
| [[#MarketBatchPurchaseTests.Call (instance, name, arguments)]] | `private` |

### EmptyBatch_DoesNotSucceed

Does Not Succeed 동작을 검증한다.

- **입력** 없음
- **출력** 반환값 없음. NUnit이 단언 성공 여부를 기록

### MarketBuyerRequest_BlankRequestIdIsRejected

Blank Request Id Is Rejected 동작을 검증한다.

- **입력** 없음
- **출력** 반환값 없음. NUnit이 단언 성공 여부를 기록

### MarketBuyerRequest_MissingBuyerIsRejected

Missing Buyer Is Rejected 동작을 검증한다.

- **입력** 없음
- **출력** 반환값 없음. NUnit이 단언 성공 여부를 기록

### MarketBuyerRequest_MissingProductIsRejected

Missing Product Is Rejected 동작을 검증한다.

- **입력** 없음
- **출력** 반환값 없음. NUnit이 단언 성공 여부를 기록

### MarketBuyerRequest_NonPositiveQuantityIsRejected

Non Positive Quantity Is Rejected 동작을 검증한다. NUnit이 선언된 입력 사례마다 같은 검증을 실행한다.

- **입력** `int quantity` — 주문·출고·추가할 상품 수량
- **출력** 반환값 없음. NUnit이 단언 성공 여부를 기록

### TryPurchaseBatch_TwoBuyersPurchaseOneProductAtomically

Two Buyers Purchase One Product Atomically 동작을 검증한다.

- **입력** 없음
- **출력** 반환값 없음. NUnit이 단언 성공 여부를 기록

### TryPurchaseBatch_WhenSecondBuyerCannotAffordRequestChangesNothing

When Second Buyer Cannot Afford Request Changes Nothing 동작을 검증한다.

- **입력** 없음
- **출력** 반환값 없음. NUnit이 단언 성공 여부를 기록

### TryPurchaseBatch_UsesProductTotalWhenCalculatingTax

Uses Product Total When Calculating Tax 동작을 검증한다.

- **입력** 없음
- **출력** 반환값 없음. NUnit이 단언 성공 여부를 기록

### TryPurchaseBatch_UsesUniformExplicitPriceForBuyerSellerAndTax

Uses Uniform Explicit Price For Buyer Seller And Tax 동작을 검증한다.

- **입력** 없음
- **출력** 반환값 없음. NUnit이 단언 성공 여부를 기록

### TryPurchaseBatch_MixedPricesForOneProductChangeNothing

Mixed Prices For One Product Change Nothing 동작을 검증한다.

- **입력** 없음
- **출력** 반환값 없음. NUnit이 단언 성공 여부를 기록

### TryPurchaseBatch_WhenSupplierBelongsToAnotherLedgerChangesNothing

When Supplier Belongs To Another Ledger Changes Nothing 동작을 검증한다.

- **입력** 없음
- **출력** 반환값 없음. NUnit이 단언 성공 여부를 기록

### TryPurchaseBatch_WhenBuyerBelongsToAnotherLedgerChangesNothing

When Buyer Belongs To Another Ledger Changes Nothing 동작을 검증한다.

- **입력** 없음
- **출력** 반환값 없음. NUnit이 단언 성공 여부를 기록

### TryPurchaseBatch_DuplicateRequestIdChangesNothing

Duplicate Request Id Changes Nothing 동작을 검증한다.

- **입력** 없음
- **출력** 반환값 없음. NUnit이 단언 성공 여부를 기록

### TryPurchaseBatch_CombinedRequestsExceedingStockChangeNothing

Combined Requests Exceeding Stock Change Nothing 동작을 검증한다.

- **입력** 없음
- **출력** 반환값 없음. NUnit이 단언 성공 여부를 기록

### TryPurchaseBatch_OneBuyerCannotSplitUnaffordableTotalAcrossRequests

One Buyer Cannot Split Unaffordable Total Across Requests 동작을 검증한다.

- **입력** 없음
- **출력** 반환값 없음. NUnit이 단언 성공 여부를 기록

### TryPurchaseBatch_SaleIncomeDoesNotIncreaseBuyerAffordability

Sale Income Does Not Increase Buyer Affordability 동작을 검증한다.

- **입력** 없음
- **출력** 반환값 없음. NUnit이 단언 성공 여부를 기록

### TryPurchaseBatch_WhenLastDemandWouldOverflowChangesNothing

When Last Demand Would Overflow Changes Nothing 동작을 검증한다.

- **입력** 없음
- **출력** 반환값 없음. NUnit이 단언 성공 여부를 기록

### TryPurchaseBatch_WhenTaxCalculationOverflowsChangesNothing

When Tax Calculation Overflows Changes Nothing 동작을 검증한다.

- **입력** 없음
- **출력** 반환값 없음. NUnit이 단언 성공 여부를 기록

### TryPurchaseBatch_NonPositivePriceChangesNothing

Non Positive Price Changes Nothing 동작을 검증한다.

- **입력** 없음
- **출력** 반환값 없음. NUnit이 단언 성공 여부를 기록

### CreateContext

Context 테스트 데이터 구성

- **입력**
  - `long buyerABalance` — 첫 번째 구매자의 시작 잔액 (기본값 `100L`)
  - `long buyerBBalance` — 두 번째 구매자의 시작 잔액 (기본값 `100L`)
  - `string prefix` — 테스트 ID·이름에 붙일 구분 접두사 (기본값 `"domestic"`)
  - `int salesTaxBasisPoints` — 장부에 설정할 테스트 판매세율(bp) (기본값 `0`)
- **출력** `BatchContext` — 계좌·시장·지역 등 테스트에 필요한 상태를 준비한 객체

### AddAccount

Account 테스트 대상에 추가

- **입력** `BatchContext context` — 테스트 시나리오에서 공유하는 구매자·시장·원장 등의 상태 · `string id` — 객체를 식별하는 정수 또는 문자열 · `long balance` — 테스트 계좌의 시작 또는 검증 대상 잔액
- **출력** `object` — 테스트 원장에 추가한 계좌

### NewProduct

Product 테스트 인스턴스 생성

- **입력** `string name` — 대상 객체의 이름 또는 조회 키 · `int price` — 상품에 설정하거나 비교할 테스트 기준 단가 · `params (object Supplier, int Quantity)[] lots` — 판매자 계좌와 보유 수량 쌍들의 배열
- **출력** `object` — 초기 가격과 재고를 준비한 상품 상태

### Request (requestId, buyer, product, quantity)

`New("MarketBuyerRequest", requestId, buyer, product, quantity)` 값을 반환한다.

- **입력**
  - `string requestId` — 구매 요청의 고유 ID
  - `object buyer` — 구매 대금을 지불할 계좌
  - `object product` — 거래·가격·재고를 처리할 상품 상태
  - `int quantity` — 주문·출고·추가할 상품 수량
- **출력** `object` — 구매자·상품과 수량을 담은 테스트 구매 요청

### Request (requestId, buyer, product, quantity, unitPrice)

Request 테스트 보조 작업을 처리한다.

- **입력**
  - `string requestId` — 구매 요청의 고유 ID
  - `object buyer` — 구매 대금을 지불할 계좌
  - `object product` — 거래·가격·재고를 처리할 상품 상태
  - `int quantity` — 주문·출고·추가할 상품 수량
  - `int unitPrice` — 거래 또는 가격 계산에 적용하는 상품 한 단위의 금액
- **출력** `object` — 구매자·상품과 수량을 담은 테스트 구매 요청

### Requests

`(IList)TestEconomyFactory.ListOf("MarketBuyerRequest", requests)` 값을 반환한다.

- **입력** `params object[] requests` — 한 거래 단위로 처리할 복수 상품 또는 구매자 요청
- **출력** `IList` — 정산 메서드에 전달할 런타임 구매 요청 목록

### TryPurchaseBatch

Purchase Batch 테스트에서 해당 작업을 호출

- **입력** `IList requests` — 한 거래 단위로 처리할 복수 상품 또는 구매자 요청 · `object ledger` — 해당 계좌와 거래를 소유하는 통화 원장
- **출력** `bool` — 개요의 작업이나 검사에 성공하면 `true`, 아니면 `false`

### Snapshot

실패 후 상태와 비교할 스냅샷을 보관한다.

- **입력** `BatchContext context` — 테스트 시나리오에서 공유하는 구매자·시장·원장 등의 상태 · `object[] accounts` — 비교하거나 등록할 계좌 목록 · `params object[] products` — 상품명별 상태 또는 대상 상품 이름 목록
- **출력** `BatchSnapshot` — 이후 검증에서 비교할 스냅샷

### SnapshotProduct

Product 비교할 현재 값을 기록

- **입력** `object product` — 거래·가격·재고를 처리할 상품 상태
- **출력** `ProductSnapshot` — 이후 검증에서 비교할 스냅샷

### AssertUnchanged

현재 상태가 이전 스냅샷과 같은지 검사한다.

- **입력**
  - `BatchSnapshot before` — 변경 전 비교용 상태 스냅샷
  - `BatchContext context` — 테스트 시나리오에서 공유하는 구매자·시장·원장 등의 상태
  - `object[] accounts` — 비교하거나 등록할 계좌 목록
  - `params object[] products` — 상품명별 상태 또는 대상 상품 이름 목록
- **출력** 없음

### AssertConstructorRejects

Constructor Rejects 기대 조건 검사

- **입력**
  - `string requestId` — 구매 요청의 고유 ID
  - `object buyer` — 구매 대금을 지불할 계좌
  - `object product` — 거래·가격·재고를 처리할 상품 상태
  - `int quantity` — 주문·출고·추가할 상품 수량
  - `Type expectedException` — 발생을 기대하는 예외 형식
- **출력** 없음

### Seal

`Call(context.Ledger, "SealInitialization")` 값을 반환한다.

- **입력** `BatchContext context` — 테스트 시나리오에서 공유하는 구매자·시장·원장 등의 상태
- **출력** 없음

### TransactionCount

원장의 거래 기록 개수를 읽는다.

- **입력** `object ledger` — 해당 계좌와 거래를 소유하는 통화 원장
- **출력** `int` — 테스트에서 기대값과 비교할 거래 기록 수

### Balance

계좌의 잔액을 읽는다.

- **입력** `object account` — 등록·검사·조회할 화폐 계좌
- **출력** `long` — 테스트에서 기대값과 비교할 계좌 잔액

### GetInt

Int 테스트 값 조회

- **입력** `object instance` — 검사하거나 리플렉션으로 호출할 테스트 객체 · `string name` — 대상 객체의 이름 또는 조회 키
- **출력** `int` — 지정한 객체나 형식에서 리플렉션으로 읽은 값

### GetLong

Long 테스트 값 조회

- **입력** `object instance` — 검사하거나 리플렉션으로 호출할 테스트 객체 · `string name` — 대상 객체의 이름 또는 조회 키
- **출력** `long` — 지정한 객체나 형식에서 리플렉션으로 읽은 값

### New

`ReflectionTestHelpers.New(name, arguments)` 값을 반환한다.

- **입력** `string name` — 대상 객체의 이름 또는 조회 키 · `params object[] arguments` — 리플렉션으로 전달할 순서대로 나열한 함수 인수
- **출력** `object` — 지정한 형식과 생성자 인수로 생성한 테스트 객체

### Call (instance, name, arguments)

지정한 인스턴스 메서드를 리플렉션으로 호출한다.

- **입력**
  - `T` — 호출자가 지정하는 제네릭 형식
  - `object instance` — 검사하거나 리플렉션으로 호출할 테스트 객체
  - `string name` — 대상 객체의 이름 또는 조회 키
  - `params object[] arguments` — 리플렉션으로 전달할 순서대로 나열한 함수 인수
- **출력** `T` — 리플렉션으로 호출한 메서드의 반환값

### MarketBatchPurchaseTests.Call (instance, name, arguments)

지정한 인스턴스 메서드를 리플렉션으로 호출한다.

- **입력** `object instance` — 검사하거나 리플렉션으로 호출할 테스트 객체 · `string name` — 대상 객체의 이름 또는 조회 키 · `params object[] arguments` — 리플렉션으로 전달할 순서대로 나열한 함수 인수
- **출력** `object` — 리플렉션으로 호출한 메서드의 반환값

## MarketBatchPurchaseTests.BatchContext

| 함수 | 접근 |
| --- | --- |
| [[#BatchContext (생성자)]] | `public` |

### BatchContext (생성자)

비교나 실행에 쓸 테스트 데이터를 초기화한다.

- **입력**
  - `object ledger` — 해당 계좌와 거래를 소유하는 통화 원장
  - `object treasury` — 국가 또는 지역 원장의 금고 계좌
  - `object buyerA` — 첫 번째 구매자 계좌
  - `object buyerB` — 두 번째 구매자 계좌
- **출력** 생성한 `BatchContext` 인스턴스

## MarketBatchPurchaseTests.BatchSnapshot

| 함수 | 접근 |
| --- | --- |
| [[#BatchSnapshot (생성자)]] | `public` |

### BatchSnapshot (생성자)

비교나 실행에 쓸 테스트 데이터를 초기화한다.

- **입력**
  - `long[] accountBalances` — 테스트가 비교할 계좌별 잔액 배열
  - `ProductSnapshot[] products` — 상품명별 상태 또는 대상 상품 이름 목록
  - `long moneySupply` — 원장 상태에 기록하거나 비교할 총화폐량
  - `long weeklyTaxRevenue` — 테스트 원장에 기록하거나 비교할 주간 판매세
  - `int transactionCount` — 비교하거나 저장할 원장의 거래 기록 수
- **출력** 생성한 `BatchSnapshot` 인스턴스

## MarketBatchPurchaseTests.ProductSnapshot

| 함수 | 접근 |
| --- | --- |
| [[#ProductSnapshot (생성자)]] | `public` |
| [[#Equals]] | `public` |
| [[#GetHashCode]] | `public` |

### ProductSnapshot (생성자)

비교나 실행에 쓸 테스트 데이터를 초기화한다.

- **입력** `int stock` — 개별 상품에 설정하거나 비교할 보유 수량 · `int lastDemand` — 비교하거나 복원할 실제 체결 수요 · `int lastSupply` — 비교하거나 복원할 이번 주 신규 공급량
- **출력** 생성한 `ProductSnapshot` 인스턴스

### Equals

Equals 테스트 보조 작업을 처리한다.

- **입력** `object other` — 현재 값과 비교할 같은 종류의 키 또는 상태
- **출력** `bool` — 지정한 비교 기준에서 같으면 `true`, 다르면 `false`

### GetHashCode

Hash Code 테스트 값 조회

- **입력** 없음
- **출력** `int` — 스냅샷의 비교 필드로 계산한 해시 코드
