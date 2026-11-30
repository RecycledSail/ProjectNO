# NeutralProvinceLedgerTests.cs

중립 지역 원장과 국가 편입

[대분류](../../../%EC%8A%A4%ED%81%AC%EB%A6%BD%ED%8A%B8%20%EB%8C%80%EB%B6%84%EB%A5%98.md) · [원본 C#](../../../../Assets/Tests/EditMode/NeutralProvinceLedgerTests.cs) · [관련 기능](../../../EditMode%20%ED%85%8C%EC%8A%A4%ED%8A%B8%20%C2%B7%20%EA%B2%BD%EC%A0%9C%EC%99%80%20%EC%8B%9C%EC%9E%A5.md)

## 클래스와 형식

[[#NeutralProvinceLedgerTests]] · [[#NeutralProvinceLedgerTests.NeutralInventoryContext]] · [[#NeutralProvinceLedgerTests.NeutralFundedMandate]]

## NeutralProvinceLedgerTests

| 함수 | 접근 |
| --- | --- |
| [[#Absorption_RejectsActiveContractWithNonMigratingParty]] | `public` |
| [[#Absorption_PreservesReturnedInvestorLotsAndActiveEscrow]] | `public` |
| [[#AbsorbNeutralProvince_MigratesCombinedSupplyWithoutChangingActorBalances]] | `public` |
| [[#AbsorbNeutralProvince_ForeignMarketLotOwnerLeavesAllStateUnchanged]] | `public` |
| [[#AbsorbNeutralProvince_LocalTreasuryMarketLotOwnerLeavesAllStateUnchanged]] | `public` |
| [[#AbsorbNeutralProvince_UnregisteredMarketLotOwnerLeavesAllStateUnchanged]] | `public` |
| [[#AddProvinces_InitializedNeutralProvinceRequiresAbsorption]] | `public` |
| [[#AbsorbNeutralProvince_ForeignActorAccountLeavesAllStateUnchanged]] | `public` |
| [[#AbsorbNeutralProvince_MigratesFundedActiveMandateEscrowWithoutChangingSupply]] | `public` |
| [[#AbsorbNeutralProvince_AfterMandateCancellationHasNoTerminalEscrowAccount]] | `public` |
| [[#AbsorbNeutralProvince_AfterMandateCompletionHasNoTerminalEscrowAccount]] | `public` |
| [[#Initialize]] | `private` |
| [[#ConfigureFundedRecipe]] | `private` |
| [[#TryAbsorb]] | `private` |
| [[#AddMarketLot]] | `private` |
| [[#LotQuantity]] | `private` |
| [[#TransactionCount]] | `private` |
| [[#AssertAbsorptionRejectedWithoutMutation]] | `private` |

### Absorption_RejectsActiveContractWithNonMigratingParty

Rejects Active Contract With Non Migrating Party 동작을 검증한다. NUnit이 선언된 입력 사례마다 같은 검증을 실행한다.

- **입력** `string invalid` — 실패 검증을 위해 주입할 비정상 조건
- **출력** 반환값 없음. NUnit이 단언 성공 여부를 기록

### Absorption_PreservesReturnedInvestorLotsAndActiveEscrow

Preserves Returned Investor Lots And Active Escrow 동작을 검증한다. NUnit이 선언된 입력 사례마다 같은 검증을 실행한다.

- **입력** `bool cancelBeforeMigration` — 지역 통화 이전 전에 계약을 취소할지 여부
- **출력** 반환값 없음. NUnit이 단언 성공 여부를 기록

### AbsorbNeutralProvince_MigratesCombinedSupplyWithoutChangingActorBalances

Migrates Combined Supply Without Changing Actor Balances 동작을 검증한다.

- **입력** 없음
- **출력** 반환값 없음. NUnit이 단언 성공 여부를 기록

### AbsorbNeutralProvince_ForeignMarketLotOwnerLeavesAllStateUnchanged

Foreign Market Lot Owner Leaves All State Unchanged 동작을 검증한다.

- **입력** 없음
- **출력** 반환값 없음. NUnit이 단언 성공 여부를 기록

### AbsorbNeutralProvince_LocalTreasuryMarketLotOwnerLeavesAllStateUnchanged

Local Treasury Market Lot Owner Leaves All State Unchanged 동작을 검증한다.

- **입력** 없음
- **출력** 반환값 없음. NUnit이 단언 성공 여부를 기록

### AbsorbNeutralProvince_UnregisteredMarketLotOwnerLeavesAllStateUnchanged

Unregistered Market Lot Owner Leaves All State Unchanged 동작을 검증한다.

- **입력** 없음
- **출력** 반환값 없음. NUnit이 단언 성공 여부를 기록

### AddProvinces_InitializedNeutralProvinceRequiresAbsorption

Initialized Neutral Province Requires Absorption 동작을 검증한다.

- **입력** 없음
- **출력** 반환값 없음. NUnit이 단언 성공 여부를 기록

### AbsorbNeutralProvince_ForeignActorAccountLeavesAllStateUnchanged

Foreign Actor Account Leaves All State Unchanged 동작을 검증한다.

- **입력** 없음
- **출력** 반환값 없음. NUnit이 단언 성공 여부를 기록

### AbsorbNeutralProvince_MigratesFundedActiveMandateEscrowWithoutChangingSupply

Migrates Funded Active Mandate Escrow Without Changing Supply 동작을 검증한다.

- **입력** 없음
- **출력** 반환값 없음. NUnit이 단언 성공 여부를 기록

### AbsorbNeutralProvince_AfterMandateCancellationHasNoTerminalEscrowAccount

After Mandate Cancellation Has No Terminal Escrow Account 동작을 검증한다.

- **입력** 없음
- **출력** 반환값 없음. NUnit이 단언 성공 여부를 기록

### AbsorbNeutralProvince_AfterMandateCompletionHasNoTerminalEscrowAccount

After Mandate Completion Has No Terminal Escrow Account 동작을 검증한다.

- **입력** 없음
- **출력** 반환값 없음. NUnit이 단언 성공 여부를 기록

### Initialize

Initialize 테스트 보조 작업을 처리한다.

- **입력** `object nation` — 조회·갱신·설정할 대상 국가 · `object province` — 처리·표시할 지역 참조 또는 이름
- **출력** 없음

### ConfigureFundedRecipe

`((IDictionary)ReflectionTestHelpers.Find("GlobalVariables").GetField( "BUILDING_RECIPE", BindingFlags.Static &#124; BindingFlags.Public).GetValue(null))["WheatField"]`을 갱신한다.

- **입력** 없음
- **출력** 없음

### TryAbsorb

Absorb 테스트에서 해당 작업을 호출

- **입력** `object province` — 처리·표시할 지역 참조 또는 이름 · `object nation` — 조회·갱신·설정할 대상 국가
- **출력** `bool` — 개요의 작업이나 검사에 성공하면 `true`, 아니면 `false` · `out string error` — 검증이나 정산에 실패한 구체적인 사유

### AddMarketLot

Market Lot 테스트 대상에 추가

- **입력** `object province` — 처리·표시할 지역 참조 또는 이름 · `object supplier` — 재고를 소유하고 판매대금을 받을 공급자 계좌 · `int quantity` — 주문·출고·추가할 상품 수량
- **출력** `object` — 공급자 재고를 추가한 상품 상태

### LotQuantity

Lot Quantity 테스트 보조 작업을 처리한다.

- **입력** `object product` — 거래·가격·재고를 처리할 상품 상태 · `object supplier` — 재고를 소유하고 판매대금을 받을 공급자 계좌
- **출력** `int` — 해당 계좌의 판매용 로트 수량. 없으면 0

### TransactionCount

원장의 거래 기록 개수를 읽는다.

- **입력** `object ledger` — 해당 계좌와 거래를 소유하는 통화 원장
- **출력** `int` — 테스트에서 기대값과 비교할 거래 기록 수

### AssertAbsorptionRejectedWithoutMutation

Absorption Rejected Without Mutation 기대 조건 검사

- **입력**
  - `NeutralInventoryContext context` — 테스트 시나리오에서 공유하는 구매자·시장·원장 등의 상태
  - `object product` — 거래·가격·재고를 처리할 상품 상태
  - `object supplier` — 재고를 소유하고 판매대금을 받을 공급자 계좌
  - `object expectedSupplierLedger` — 상품 공급자 계좌를 소유해야 하는 원장
  - `string expectedError` — 검증에서 기대하는 오류 설명
- **출력** 없음

## NeutralProvinceLedgerTests.NeutralInventoryContext

| 함수 | 접근 |
| --- | --- |
| [[#NeutralInventoryContext (생성자)]] | `private` |
| [[#Create (인수 없음)]] | `public` |

### NeutralInventoryContext (생성자)

비교나 실행에 쓸 테스트 데이터를 초기화한다.

- **입력**
  - `object nation` — 조회·갱신·설정할 대상 국가
  - `object province` — 처리·표시할 지역 참조 또는 이름
  - `object population` — 주민 민족집단 또는 분대 인원수
  - `object nationalLedger` — 테스트 국가의 통화 원장
  - `object localLedger` — 테스트 지역의 자체 원장
  - `object nationalTreasury` — 테스트 국가 원장의 금고 계좌
  - `object localTreasury` — 테스트 지역 원장의 금고 계좌
- **출력** 생성한 `NeutralInventoryContext` 인스턴스

### Create (인수 없음)

Create 테스트 보조 작업을 처리한다.

- **입력** 없음
- **출력** `NeutralInventoryContext` — 테스트에 필요한 구매자·시장·지역 또는 건설 발주 상태

## NeutralProvinceLedgerTests.NeutralFundedMandate

| 함수 | 접근 |
| --- | --- |
| [[#NeutralFundedMandate (생성자)]] | `private` |
| [[#NeutralFundedMandate.Create (인수 없음)]] | `public` |

### NeutralFundedMandate (생성자)

비교나 실행에 쓸 테스트 데이터를 초기화한다.

- **입력**
  - `object nation` — 조회·갱신·설정할 대상 국가
  - `object province` — 처리·표시할 지역 참조 또는 이름
  - `object localLedger` — 테스트 지역의 자체 원장
  - `object escrow` — 계약의 공사비와 운영자금을 보관하는 예치 계좌
  - `object mandate` — 발주 또는 진행 중인 건설 계약
- **출력** 생성한 `NeutralFundedMandate` 인스턴스

### NeutralFundedMandate.Create (인수 없음)

Create 조건을 검사한다.

- **입력** 없음
- **출력** `NeutralFundedMandate` — 테스트에 필요한 구매자·시장·지역 또는 건설 발주 상태
