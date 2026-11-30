# ConstructionInvestmentTests.cs

발주 예치와 완공·취소 자금

[대분류](../../../%EC%8A%A4%ED%81%AC%EB%A6%BD%ED%8A%B8%20%EB%8C%80%EB%B6%84%EB%A5%98.md) · [원본 C#](../../../../Assets/Tests/EditMode/ConstructionInvestmentTests.cs) · [관련 기능](../../../EditMode%20%ED%85%8C%EC%8A%A4%ED%8A%B8%20%C2%B7%20%EA%B1%B4%EC%84%A4%EA%B3%BC%20%EC%A0%80%EC%9E%A5.md)

## 클래스와 형식

[[#ConstructionInvestmentTests]] · [[#ConstructionInvestmentTests.FundedConstruction]]

## ConstructionInvestmentTests

| 함수 | 접근 |
| --- | --- |
| [[#ClearConstructionGlobals]] | `public` |
| [[#PlaceAndProgress_PaysConstructionFeeAndCapitalizesCompletedBuilding]] | `public` |
| [[#Materials_GateStartLimitProgressAndAreConsumedExactlyAtCompletion]] | `public` |
| [[#RepeatingMaterialRatio_NeverConsumesMoreThanWasAcquired]] | `public` |
| [[#InvalidManhours_DoNotChangeProgressPaymentOrConsumption]] | `public` |
| [[#FailedProgressPayment_PreservesProgressMaterialsAndBuildingState]] | `public` |
| [[#ContractSnapshot_IsUnaffectedByLaterRecipeMutation]] | `public` |
| [[#FractionalProgress_PaysCumulativeFloorAndFinalRemainder]] | `public` |
| [[#FailedIntermediatePayment_DoesNotStartOrConsumeMaterials]] | `public` |
| [[#OwnerChangesBeforeCompletion_PreservesFeeCapitalAndLevel]] | `public` |
| [[#UnregisteredCompletionAccount_PreventsFinalFeeAsWellAsCapitalTransfer]] | `public` |
| [[#AcquisitionPreparation_RejectsRequirementOverflowWithoutMutatingLedger]] | `public` |
| [[#DifferentOwnerExistingBuilding_RejectsUpgradeBeforeEscrowCreation]] | `public` |
| [[#CombinedEscrowOverflow_IsRejectedWithoutCreatingAMandate]] | `public` |
| [[#NationPlacement_RejectsRecipeMadeInvalidAfterInitialization]] | `public` |
| [[#RequestedMandate_CancellationRefundsItsEntireEscrow]] | `public` |
| [[#ZeroCapitalPlacement_RegistersAnEmptyEscrowWithoutTransferringMoney]] | `public` |
| [[#InsufficientCapital_CreatesNoMandateOrMaterialReservation]] | `public` |
| [[#Upgrade_TransfersOneRecipeCapitalToTheExistingBuilding]] | `public` |
| [[#StaticDictionary]] | `private` |

### ClearConstructionGlobals

Clear Construction Globals 테스트 보조 작업을 처리한다.

- **입력** 없음
- **출력** 없음

### PlaceAndProgress_PaysConstructionFeeAndCapitalizesCompletedBuilding

Pays Construction Fee And Capitalizes Completed Building 동작을 검증한다.

- **입력** 없음
- **출력** 반환값 없음. NUnit이 단언 성공 여부를 기록

### Materials_GateStartLimitProgressAndAreConsumedExactlyAtCompletion

Gate Start Limit Progress And Are Consumed Exactly At Completion 동작을 검증한다.

- **입력** 없음
- **출력** 반환값 없음. NUnit이 단언 성공 여부를 기록

### RepeatingMaterialRatio_NeverConsumesMoreThanWasAcquired

Never Consumes More Than Was Acquired 동작을 검증한다.

- **입력** 없음
- **출력** 반환값 없음. NUnit이 단언 성공 여부를 기록

### InvalidManhours_DoNotChangeProgressPaymentOrConsumption

Do Not Change Progress Payment Or Consumption 동작을 검증한다. NUnit이 선언된 입력 사례마다 같은 검증을 실행한다.

- **입력** `double manhours` — 테스트 계약에 요구하거나 적용할 공수
- **출력** 반환값 없음. NUnit이 단언 성공 여부를 기록

### FailedProgressPayment_PreservesProgressMaterialsAndBuildingState

Preserves Progress Materials And Building State 동작을 검증한다.

- **입력** 없음
- **출력** 반환값 없음. NUnit이 단언 성공 여부를 기록

### ContractSnapshot_IsUnaffectedByLaterRecipeMutation

Is Unaffected By Later Recipe Mutation 동작을 검증한다.

- **입력** 없음
- **출력** 반환값 없음. NUnit이 단언 성공 여부를 기록

### FractionalProgress_PaysCumulativeFloorAndFinalRemainder

Pays Cumulative Floor And Final Remainder 동작을 검증한다.

- **입력** 없음
- **출력** 반환값 없음. NUnit이 단언 성공 여부를 기록

### FailedIntermediatePayment_DoesNotStartOrConsumeMaterials

Does Not Start Or Consume Materials 동작을 검증한다.

- **입력** 없음
- **출력** 반환값 없음. NUnit이 단언 성공 여부를 기록

### OwnerChangesBeforeCompletion_PreservesFeeCapitalAndLevel

Preserves Fee Capital And Level 동작을 검증한다.

- **입력** 없음
- **출력** 반환값 없음. NUnit이 단언 성공 여부를 기록

### UnregisteredCompletionAccount_PreventsFinalFeeAsWellAsCapitalTransfer

Prevents Final Fee As Well As Capital Transfer 동작을 검증한다.

- **입력** 없음
- **출력** 반환값 없음. NUnit이 단언 성공 여부를 기록

### AcquisitionPreparation_RejectsRequirementOverflowWithoutMutatingLedger

Rejects Requirement Overflow Without Mutating Ledger 동작을 검증한다.

- **입력** 없음
- **출력** 반환값 없음. NUnit이 단언 성공 여부를 기록

### DifferentOwnerExistingBuilding_RejectsUpgradeBeforeEscrowCreation

Rejects Upgrade Before Escrow Creation 동작을 검증한다.

- **입력** 없음
- **출력** 반환값 없음. NUnit이 단언 성공 여부를 기록

### CombinedEscrowOverflow_IsRejectedWithoutCreatingAMandate

Is Rejected Without Creating AMandate 동작을 검증한다.

- **입력** 없음
- **출력** 반환값 없음. NUnit이 단언 성공 여부를 기록

### NationPlacement_RejectsRecipeMadeInvalidAfterInitialization

Rejects Recipe Made Invalid After Initialization 동작을 검증한다.

- **입력** 없음
- **출력** 반환값 없음. NUnit이 단언 성공 여부를 기록

### RequestedMandate_CancellationRefundsItsEntireEscrow

Cancellation Refunds Its Entire Escrow 동작을 검증한다.

- **입력** 없음
- **출력** 반환값 없음. NUnit이 단언 성공 여부를 기록

### ZeroCapitalPlacement_RegistersAnEmptyEscrowWithoutTransferringMoney

Registers An Empty Escrow Without Transferring Money 동작을 검증한다.

- **입력** 없음
- **출력** 반환값 없음. NUnit이 단언 성공 여부를 기록

### InsufficientCapital_CreatesNoMandateOrMaterialReservation

Creates No Mandate Or Material Reservation 동작을 검증한다.

- **입력** 없음
- **출력** 반환값 없음. NUnit이 단언 성공 여부를 기록

### Upgrade_TransfersOneRecipeCapitalToTheExistingBuilding

Transfers One Recipe Capital To The Existing Building 동작을 검증한다.

- **입력** 없음
- **출력** 반환값 없음. NUnit이 단언 성공 여부를 기록

### StaticDictionary

테스트에서 접근할 정적 카탈로그 사전을 조회한다.

- **입력** `string fieldName` — 리플렉션으로 접근할 필드 이름
- **출력** `IDictionary` — 이름으로 조회한 전역 정적 사전

## ConstructionInvestmentTests.FundedConstruction

| 함수 | 접근 |
| --- | --- |
| [[#FundedConstruction (생성자)]] | `private` |
| [[#Create]] | `public` |
| [[#Place]] | `public` |
| [[#EscrowBalance]] | `public` |
| [[#Progress]] | `public` |
| [[#Apply]] | `public` |
| [[#TryAcquire]] | `public` |
| [[#Acquire]] | `public` |
| [[#MaterialAmount]] | `public` |
| [[#DrainEscrow]] | `public` |
| [[#MutateRecipe]] | `public` |
| [[#SetExistingBuildingOwner]] | `public` |

### FundedConstruction (생성자)

비교나 실행에 쓸 테스트 데이터를 초기화한다.

- **입력**
  - `object nation` — 조회·갱신·설정할 대상 국가
  - `object target` — 변경·등록하거나 경계를 읽을 대상
  - `object buildingType` — 생성·조회·발주할 건물 유형 정의
  - `object company` — 계약을 배정 또는 해제할 건설회사
  - `object ledger` — 해당 계좌와 거래를 소유하는 통화 원장
  - `string requiredMaterial` — 테스트 계약에서 요구하는 자재 이름
- **출력** 생성한 `FundedConstruction` 인스턴스

### Create

Create 테스트 보조 작업을 처리한다.

- **입력**
  - `long investorBalance` — 테스트 발주자의 시작 계좌 잔액
  - `long initialCapital` — 테스트 건물 또는 레시피의 초기 운영자금
  - `int timeToBuild` — 테스트 레시피의 필요 건설 공수
  - `long constructionFee` — 계약에 설정할 고정 공사대금 (기본값 `0L`)
  - `bool withCompany` — 테스트 월드에 건설회사를 추가할지 여부 (기본값 `true`)
  - `int existingLevel` — 증설 전 대상 건물의 레벨 (기본값 `0`)
  - `string requiredMaterial` — 테스트 계약에서 요구하는 자재 이름 (기본값 `null`)
  - `int materialStock` — 시장에 등록할 테스트 건설 자재 재고량 (기본값 `0`)
  - `int startMaterialBasisPoints` — 착공에 필요한 품목별 확보율(bp) (기본값 `3000`)
  - `Dictionary<string, int> requiredMaterials` — 품목별 테스트 계약 자재 필요량 (기본값 `null`)
- **출력** `FundedConstruction` — 테스트에 필요한 구매자·시장·지역 또는 건설 발주 상태

### Place

Place 테스트 보조 작업을 처리한다.

- **입력** 없음
- **출력** `object` — 발주 경로를 호출해 받은 테스트 계약

### EscrowBalance

Escrow Balance 테스트 보조 작업을 처리한다.

- **입력** `object mandate` — 발주 또는 진행 중인 건설 계약
- **출력** `long` — 계약 예치 계좌의 현재 잔액

### Progress

Progress 테스트 보조 작업을 처리한다.

- **입력** `double manhours` — 테스트 계약에 요구하거나 적용할 공수
- **출력** 없음

### Apply

Apply 테스트 보조 작업을 처리한다.

- **입력** `object mandate` — 발주 또는 진행 중인 건설 계약 · `double manhours` — 테스트 계약에 요구하거나 적용할 공수
- **출력** `double` — 계약이 실제로 소모한 공수

### TryAcquire

Acquire 테스트에서 해당 작업을 호출

- **입력** `object mandate` — 발주 또는 진행 중인 건설 계약 · `long spending` — 자재 구매로 지출했거나 지출할 금액 · `params (string Name, long Amount)[] materials` — 연결된 렌더러의 재질 배열
- **출력** `bool` — 개요의 작업이나 검사에 성공하면 `true`, 아니면 `false`

### Acquire

Acquire 조건을 검사한다.

- **입력** `object mandate` — 발주 또는 진행 중인 건설 계약 · `long spending` — 자재 구매로 지출했거나 지출할 금액 · `params (string Name, long Amount)[] materials` — 연결된 렌더러의 재질 배열
- **출력** 없음

### MaterialAmount

Material Amount 테스트 보조 작업을 처리한다.

- **입력** `object mandate` — 발주 또는 진행 중인 건설 계약 · `string ledgerName` — 테스트 원장을 구분할 통화권 이름 · `string material` — 부족하거나 공급할 테스트 시공 자재명
- **출력** `long` — 지정 계약의 자재 장부에서 읽은 품목 수량

### DrainEscrow

Drain Escrow 조건을 검사한다.

- **입력** `object mandate` — 발주 또는 진행 중인 건설 계약 · `long amount` — 이체·구매·표시할 금액 또는 수량
- **출력** 없음

### MutateRecipe

`items[requirement.Key]`을 갱신한다.

- **입력**
  - `int timeToBuild` — 테스트 레시피의 필요 건설 공수
  - `long initialCapital` — 테스트 건물 또는 레시피의 초기 운영자금
  - `long constructionFee` — 계약에 설정할 고정 공사대금
  - `int startMaterialBasisPoints` — 착공에 필요한 품목별 확보율(bp)
  - `Dictionary<string, int> requiredMaterials` — 품목별 테스트 계약 자재 필요량
- **출력** 없음

### SetExistingBuildingOwner

Existing Building Owner 테스트 값 설정

- **입력** `object owner` — 해당 상태 또는 계획을 소유하는 객체
- **출력** 없음
