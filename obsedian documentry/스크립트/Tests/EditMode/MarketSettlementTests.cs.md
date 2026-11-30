# MarketSettlementTests.cs

직접 구매의 재고·대금·판매세 정산

[대분류](../../../%EC%8A%A4%ED%81%AC%EB%A6%BD%ED%8A%B8%20%EB%8C%80%EB%B6%84%EB%A5%98.md) · [원본 C#](../../../../Assets/Tests/EditMode/MarketSettlementTests.cs) · [관련 기능](../../../EditMode%20%ED%85%8C%EC%8A%A4%ED%8A%B8%20%C2%B7%20%EA%B2%BD%EC%A0%9C%EC%99%80%20%EC%8B%9C%EC%9E%A5.md)

## 클래스와 형식

[[#MarketSettlementTests]] · [[#MarketSettlementTests.SettlementContext]] · [[#MarketSettlementTests.SettlementSnapshot]] · [[#MarketSettlementTests.ProductSnapshot]]

## MarketSettlementTests

| 함수 | 접근 |
| --- | --- |
| [[#TryPurchase_SettlesGrossTaxAndSellerNetWithoutChangingSupply]] | `public` |
| [[#TryPurchase_ClampsQuantityToAffordableGross]] | `public` |
| [[#TryPurchase_WithZeroStock_ChangesNoSettlementState]] | `public` |
| [[#TryPurchase_WithCrossLedgerSeller_RejectsBeforeAnyMutation]] | `public` |
| [[#TryPurchase_WhenSellerCreditOverflows_ChangesNoSettlementState]] | `public` |
| [[#TryPurchaseBasket_RequireFullQuantityRejectsEntireClampedBasket]] | `public` |
| [[#BeginWeek_ResetsOnlyWeeklyTaxRevenue]] | `public` |
| [[#TryPurchaseBasket_SettlesMultipleProductsAsOneExactBasket]] | `public` |
| [[#TryPurchaseBasket_DuplicateProductRejectsEverythingAtomically]] | `public` |
| [[#TryPurchase_AggregatesBuyerAndTreasuryWhenBothAlsoOwnSellerLots]] | `public` |
| [[#TryPurchase_WhenTaxMultiplicationOverflowsRejectsEverythingAtomically]] | `public` |
| [[#TryPurchase_WhenWeeklyTaxWouldOverflowRejectsEverythingAtomically]] | `public` |
| [[#TryPurchaseBasket_RequireFullQuantityRejectsFundsDrivenClampAtomically]] | `public` |
| [[#CreateContext]] | `private` |
| [[#AddSeller]] | `private` |
| [[#NewProduct]] | `private` |
| [[#Seal]] | `private` |
| [[#TryPurchase]] | `private` |
| [[#Snapshot]] | `private` |
| [[#SnapshotProduct]] | `private` |
| [[#AssertUnchanged]] | `private` |
| [[#AssertProductUnchanged]] | `private` |
| [[#CorruptBalanceForAuditTest]] | `private` |
| [[#TransactionCount]] | `private` |
| [[#Balance]] | `private` |
| [[#GetBool]] | `private` |
| [[#GetInt]] | `private` |
| [[#GetLong]] | `private` |
| [[#New]] | `private` |
| [[#Call (instance, name, arguments)]] | `private` |
| [[#MarketSettlementTests.Call (instance, name, arguments)]] | `private` |
| [[#InvokeStatic]] | `private` |
| [[#ListOf]] | `private` |

### TryPurchase_SettlesGrossTaxAndSellerNetWithoutChangingSupply

Settles Gross Tax And Seller Net Without Changing Supply 동작을 검증한다.

- **입력** 없음
- **출력** 반환값 없음. NUnit이 단언 성공 여부를 기록

### TryPurchase_ClampsQuantityToAffordableGross

Clamps Quantity To Affordable Gross 동작을 검증한다.

- **입력** 없음
- **출력** 반환값 없음. NUnit이 단언 성공 여부를 기록

### TryPurchase_WithZeroStock_ChangesNoSettlementState

With Zero Stock · Changes No Settlement State 동작을 검증한다.

- **입력** 없음
- **출력** 반환값 없음. NUnit이 단언 성공 여부를 기록

### TryPurchase_WithCrossLedgerSeller_RejectsBeforeAnyMutation

With Cross Ledger Seller · Rejects Before Any Mutation 동작을 검증한다.

- **입력** 없음
- **출력** 반환값 없음. NUnit이 단언 성공 여부를 기록

### TryPurchase_WhenSellerCreditOverflows_ChangesNoSettlementState

When Seller Credit Overflows · Changes No Settlement State 동작을 검증한다.

- **입력** 없음
- **출력** 반환값 없음. NUnit이 단언 성공 여부를 기록

### TryPurchaseBasket_RequireFullQuantityRejectsEntireClampedBasket

Require Full Quantity Rejects Entire Clamped Basket 동작을 검증한다.

- **입력** 없음
- **출력** 반환값 없음. NUnit이 단언 성공 여부를 기록

### BeginWeek_ResetsOnlyWeeklyTaxRevenue

Resets Only Weekly Tax Revenue 동작을 검증한다.

- **입력** 없음
- **출력** 반환값 없음. NUnit이 단언 성공 여부를 기록

### TryPurchaseBasket_SettlesMultipleProductsAsOneExactBasket

Settles Multiple Products As One Exact Basket 동작을 검증한다.

- **입력** 없음
- **출력** 반환값 없음. NUnit이 단언 성공 여부를 기록

### TryPurchaseBasket_DuplicateProductRejectsEverythingAtomically

Duplicate Product Rejects Everything Atomically 동작을 검증한다.

- **입력** 없음
- **출력** 반환값 없음. NUnit이 단언 성공 여부를 기록

### TryPurchase_AggregatesBuyerAndTreasuryWhenBothAlsoOwnSellerLots

Aggregates Buyer And Treasury When Both Also Own Seller Lots 동작을 검증한다.

- **입력** 없음
- **출력** 반환값 없음. NUnit이 단언 성공 여부를 기록

### TryPurchase_WhenTaxMultiplicationOverflowsRejectsEverythingAtomically

When Tax Multiplication Overflows Rejects Everything Atomically 동작을 검증한다.

- **입력** 없음
- **출력** 반환값 없음. NUnit이 단언 성공 여부를 기록

### TryPurchase_WhenWeeklyTaxWouldOverflowRejectsEverythingAtomically

When Weekly Tax Would Overflow Rejects Everything Atomically 동작을 검증한다.

- **입력** 없음
- **출력** 반환값 없음. NUnit이 단언 성공 여부를 기록

### TryPurchaseBasket_RequireFullQuantityRejectsFundsDrivenClampAtomically

Require Full Quantity Rejects Funds Driven Clamp Atomically 동작을 검증한다.

- **입력** 없음
- **출력** 반환값 없음. NUnit이 단언 성공 여부를 기록

### CreateContext

Context 테스트 데이터 구성

- **입력** `long buyerBalance` — 테스트 구매자의 시작 잔액 · `string prefix` — 테스트 ID·이름에 붙일 구분 접두사 (기본값 `"domestic"`)
- **출력** `SettlementContext` — 계좌·시장·지역 등 테스트에 필요한 상태를 준비한 객체

### AddSeller

Seller 테스트 대상에 추가

- **입력** `SettlementContext context` — 테스트 시나리오에서 공유하는 구매자·시장·원장 등의 상태 · `string id` — 객체를 식별하는 정수 또는 문자열 · `long balance` — 테스트 계좌의 시작 또는 검증 대상 잔액
- **출력** `object` — 원장에 등록한 테스트 판매자 계좌

### NewProduct

Product 테스트 인스턴스 생성

- **입력** `string name` — 대상 객체의 이름 또는 조회 키 · `int price` — 상품에 설정하거나 비교할 테스트 기준 단가 · `params (object Supplier, int Quantity)[] lots` — 판매자 계좌와 보유 수량 쌍들의 배열
- **출력** `object` — 초기 가격과 재고를 준비한 상품 상태

### Seal

`Call(context.Ledger, "SealInitialization")` 값을 반환한다.

- **입력** `SettlementContext context` — 테스트 시나리오에서 공유하는 구매자·시장·원장 등의 상태
- **출력** 없음

### TryPurchase

Purchase 테스트에서 해당 작업을 호출

- **입력**
  - `object product` — 거래·가격·재고를 처리할 상품 상태
  - `object buyer` — 구매 대금을 지불할 계좌
  - `int quantity` — 주문·출고·추가할 상품 수량
  - `object ledger` — 해당 계좌와 거래를 소유하는 통화 원장
- **출력** `object` — 구매 시도 결과에 담긴 성공 여부와 구매량·금액

### Snapshot

실패 후 상태와 비교할 스냅샷을 보관한다.

- **입력** `SettlementContext context` — 테스트 시나리오에서 공유하는 구매자·시장·원장 등의 상태 · `object product` — 거래·가격·재고를 처리할 상품 상태 · `params object[] sellers` — 테스트 거래에 참가할 판매자 목록
- **출력** `SettlementSnapshot` — 이후 검증에서 비교할 스냅샷

### SnapshotProduct

Product 비교할 현재 값을 기록

- **입력** `object product` — 거래·가격·재고를 처리할 상품 상태
- **출력** `ProductSnapshot` — 이후 검증에서 비교할 스냅샷

### AssertUnchanged

현재 상태가 이전 스냅샷과 같은지 검사한다.

- **입력**
  - `SettlementSnapshot before` — 변경 전 비교용 상태 스냅샷
  - `SettlementContext context` — 테스트 시나리오에서 공유하는 구매자·시장·원장 등의 상태
  - `object product` — 거래·가격·재고를 처리할 상품 상태
  - `params object[] sellers` — 테스트 거래에 참가할 판매자 목록
- **출력** 없음

### AssertProductUnchanged

Product Unchanged 기대 조건 검사

- **입력** `ProductSnapshot before` — 변경 전 비교용 상태 스냅샷 · `object product` — 거래·가격·재고를 처리할 상품 상태
- **출력** 없음

### CorruptBalanceForAuditTest

Corrupt Balance For Audit Test 조건을 검사한다.

- **입력** `object account` — 등록·검사·조회할 화폐 계좌 · `long balance` — 테스트 계좌의 시작 또는 검증 대상 잔액
- **출력** 없음

### TransactionCount

원장의 거래 기록 개수를 읽는다.

- **입력** `object ledger` — 해당 계좌와 거래를 소유하는 통화 원장
- **출력** `int` — 테스트에서 기대값과 비교할 거래 기록 수

### Balance

계좌의 잔액을 읽는다.

- **입력** `object account` — 등록·검사·조회할 화폐 계좌
- **출력** `long` — 테스트에서 기대값과 비교할 계좌 잔액

### GetBool

Bool 테스트 값 조회

- **입력** `object instance` — 검사하거나 리플렉션으로 호출할 테스트 객체 · `string name` — 대상 객체의 이름 또는 조회 키
- **출력** `bool` — 개요의 작업이나 검사에 성공하면 `true`, 아니면 `false`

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

### MarketSettlementTests.Call (instance, name, arguments)

지정한 인스턴스 메서드를 리플렉션으로 호출한다.

- **입력** `object instance` — 검사하거나 리플렉션으로 호출할 테스트 객체 · `string name` — 대상 객체의 이름 또는 조회 키 · `params object[] arguments` — 리플렉션으로 전달할 순서대로 나열한 함수 인수
- **출력** `object` — 리플렉션으로 호출한 메서드의 반환값

### InvokeStatic

지정한 정적 메서드를 리플렉션으로 호출한다.

- **입력** `string typeName` — 건물이나 리플렉션 대상 형식의 이름 · `string methodName` — 리플렉션으로 찾을 메서드 이름 · `params object[] arguments` — 리플렉션으로 전달할 순서대로 나열한 함수 인수
- **출력** `object` — 리플렉션으로 호출한 메서드의 반환값

### ListOf

실행 중 확인한 타입의 제네릭 목록을 구성한다.

- **입력** `string runtimeType` — 리플렉션으로 조회할 런타임 형식 이름 · `params object[] values` — 합산·변환·적용할 값들의 목록
- **출력** `IList` — 런타임에서 지정한 요소 형식의 테스트 목록

## MarketSettlementTests.SettlementContext

| 함수 | 접근 |
| --- | --- |
| [[#SettlementContext (생성자)]] | `public` |

### SettlementContext (생성자)

비교나 실행에 쓸 테스트 데이터를 초기화한다.

- **입력** `object ledger` — 해당 계좌와 거래를 소유하는 통화 원장 · `object treasury` — 국가 또는 지역 원장의 금고 계좌 · `object buyer` — 구매 대금을 지불할 계좌
- **출력** 생성한 `SettlementContext` 인스턴스

## MarketSettlementTests.SettlementSnapshot

| 함수 | 접근 |
| --- | --- |
| [[#SettlementSnapshot (생성자)]] | `public` |

### SettlementSnapshot (생성자)

비교나 실행에 쓸 테스트 데이터를 초기화한다.

- **입력**
  - `long buyerBalance` — 테스트 구매자의 시작 잔액
  - `long treasuryBalance` — 테스트 금고의 시작 또는 비교 대상 잔액
  - `long[] sellerBalances` — 비교할 판매자들의 잔액 배열
  - `ProductSnapshot product` — 거래·가격·재고를 처리할 상품 상태
  - `long weeklyTaxRevenue` — 테스트 원장에 기록하거나 비교할 주간 판매세
  - `int transactionCount` — 비교하거나 저장할 원장의 거래 기록 수
- **출력** 생성한 `SettlementSnapshot` 인스턴스

## MarketSettlementTests.ProductSnapshot

| 함수 | 접근 |
| --- | --- |
| [[#ProductSnapshot (생성자)]] | `public` |

### ProductSnapshot (생성자)

비교나 실행에 쓸 테스트 데이터를 초기화한다.

- **입력** `int stock` — 개별 상품에 설정하거나 비교할 보유 수량 · `int lastDemand` — 비교하거나 복원할 실제 체결 수요 · `int lastSupply` — 비교하거나 복원할 이번 주 신규 공급량
- **출력** 생성한 `ProductSnapshot` 인스턴스
