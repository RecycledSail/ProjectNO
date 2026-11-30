# ConstructionContractTests.cs

계약 조건·소유권·공정 정산

[대분류](../../../%EC%8A%A4%ED%81%AC%EB%A6%BD%ED%8A%B8%20%EB%8C%80%EB%B6%84%EB%A5%98.md) · [원본 C#](../../../../Assets/Tests/EditMode/ConstructionContractTests.cs) · [관련 기능](../../../EditMode%20%ED%85%8C%EC%8A%A4%ED%8A%B8%20%C2%B7%20%EA%B1%B4%EC%84%A4%EA%B3%BC%20%EC%A0%80%EC%9E%A5.md)

## 클래스와 형식

[[#ConstructionContractTests]] · [[#ConstructionContractTests.RecipeWrapper]] · [[#ConstructionContractTests.RecipeData]] · [[#CancellationTestContext]]

## ConstructionContractTests

| 함수 | 접근 |
| --- | --- |
| [[#RemoveLoadedTestRecipe]] | `public` |
| [[#NewRecipe_DefaultsToThirtyPercentStartThreshold]] | `public` |
| [[#LoadBuildingRecipes_MapsExplicitConstructionContractSettings]] | `public` |
| [[#LoadBuildingRecipes_MissingConstructionSettingsUseCompatibleDefaults]] | `public` |
| [[#LoadBuildingRecipes_NegativeConstructionFeeIsRejectedBeforeRegistration]] | `public` |
| [[#LoadBuildingRecipes_StartMaterialThresholdOutsideContractRangeIsRejected]] | `public` |
| [[#LoadBuildingRecipes_NonpositiveRequiredMaterialIsRejected]] | `public` |
| [[#LoadBuildingRecipes_NonpositiveManhoursIsRejected]] | `public` |
| [[#ResourceRecipes_UsePositiveAuthoredFeesMatchingInitialTuning]] | `public` |
| [[#LegacyMandates_CaptureDistinctStableIdentifiers]] | `public` |
| [[#Cancellation_HalfProgressReturnsOnlyUnusedInvestorStockAndRemainingEscrowOnce]] | `public` |
| [[#Cancellation_InvalidReturnPreservesEveryMaterialAndAccount]] | `public` |
| [[#Cancellation_UsesCurrentConnectedMarketAfterConnectionChanges]] | `public` |
| [[#Cancellation_ZeroEscrowStillValidatesInvestorRegistration]] | `public` |
| [[#LoadRecipe]] | `private` |
| [[#AssertRecipeRejected]] | `private` |
| [[#Recipes]] | `private` |

### RemoveLoadedTestRecipe

Loaded Test Recipe 테스트 상태에서 제거

- **입력** 없음
- **출력** 없음

### NewRecipe_DefaultsToThirtyPercentStartThreshold

Defaults To Thirty Percent Start Threshold 동작을 검증한다.

- **입력** 없음
- **출력** 반환값 없음. NUnit이 단언 성공 여부를 기록

### LoadBuildingRecipes_MapsExplicitConstructionContractSettings

Maps Explicit Construction Contract Settings 동작을 검증한다.

- **입력** 없음
- **출력** 반환값 없음. NUnit이 단언 성공 여부를 기록

### LoadBuildingRecipes_MissingConstructionSettingsUseCompatibleDefaults

Missing Construction Settings Use Compatible Defaults 동작을 검증한다.

- **입력** 없음
- **출력** 반환값 없음. NUnit이 단언 성공 여부를 기록

### LoadBuildingRecipes_NegativeConstructionFeeIsRejectedBeforeRegistration

Negative Construction Fee Is Rejected Before Registration 동작을 검증한다.

- **입력** 없음
- **출력** 반환값 없음. NUnit이 단언 성공 여부를 기록

### LoadBuildingRecipes_StartMaterialThresholdOutsideContractRangeIsRejected

Start Material Threshold Outside Contract Range Is Rejected 동작을 검증한다. NUnit이 선언된 입력 사례마다 같은 검증을 실행한다.

- **입력** `int basisPoints` — 테스트에 사용할 비율(bp)
- **출력** 반환값 없음. NUnit이 단언 성공 여부를 기록

### LoadBuildingRecipes_NonpositiveRequiredMaterialIsRejected

Nonpositive Required Material Is Rejected 동작을 검증한다.

- **입력** 없음
- **출력** 반환값 없음. NUnit이 단언 성공 여부를 기록

### LoadBuildingRecipes_NonpositiveManhoursIsRejected

Nonpositive Manhours Is Rejected 동작을 검증한다.

- **입력** 없음
- **출력** 반환값 없음. NUnit이 단언 성공 여부를 기록

### ResourceRecipes_UsePositiveAuthoredFeesMatchingInitialTuning

Use Positive Authored Fees Matching Initial Tuning 동작을 검증한다.

- **입력** 없음
- **출력** 반환값 없음. NUnit이 단언 성공 여부를 기록

### LegacyMandates_CaptureDistinctStableIdentifiers

Capture Distinct Stable Identifiers 동작을 검증한다.

- **입력** 없음
- **출력** 반환값 없음. NUnit이 단언 성공 여부를 기록

### Cancellation_HalfProgressReturnsOnlyUnusedInvestorStockAndRemainingEscrowOnce

Half Progress Returns Only Unused Investor Stock And Remaining Escrow Once 동작을 검증한다.

- **입력** 없음
- **출력** 반환값 없음. NUnit이 단언 성공 여부를 기록

### Cancellation_InvalidReturnPreservesEveryMaterialAndAccount

Invalid Return Preserves Every Material And Account 동작을 검증한다.

- **입력** `string invalid` — 실패 검증을 위해 주입할 비정상 조건
- **출력** 반환값 없음. NUnit이 단언 성공 여부를 기록

### Cancellation_UsesCurrentConnectedMarketAfterConnectionChanges

Uses Current Connected Market After Connection Changes 동작을 검증한다.

- **입력** 없음
- **출력** 반환값 없음. NUnit이 단언 성공 여부를 기록

### Cancellation_ZeroEscrowStillValidatesInvestorRegistration

Zero Escrow Still Validates Investor Registration 동작을 검증한다. NUnit이 선언된 입력 사례마다 같은 검증을 실행한다.

- **입력** `bool foreignInvestor` — 발주자 계좌가 다른 원장에 속하는 상황인지 여부
- **출력** 반환값 없음. NUnit이 단언 성공 여부를 기록

### LoadRecipe

Load Recipe 조건을 검사한다.

- **입력** `string json` — 역직렬화하거나 쓰기에 사용할 테스트 JSON 본문
- **출력** 없음

### AssertRecipeRejected

Recipe Rejected 기대 조건 검사

- **입력** `string json` — 역직렬화하거나 쓰기에 사용할 테스트 JSON 본문
- **출력** `InvalidOperationException` — 테스트로 발생을 확인한 예외 인스턴스

### Recipes

Recipes 테스트 보조 작업을 처리한다.

- **입력** 없음
- **출력** `IDictionary` — 테스트가 사용하는 전역 건설 레시피 사전

## ConstructionContractTests.RecipeWrapper

주요 멤버 `buildingrecipes`

## ConstructionContractTests.RecipeData

주요 멤버 `TimeToBuild`, `constructionFee`

## CancellationTestContext

| 함수 | 접근 |
| --- | --- |
| [[#CancellationTestContext (생성자)]] | `internal` |
| [[#BuyAndProgress]] | `internal` |
| [[#ReplaceInvestor]] | `internal` |
| [[#Cancel]] | `internal` |
| [[#Balance]] | `internal` |
| [[#Amount]] | `internal` |
| [[#Lot]] | `internal` |
| [[#Audit]] | `internal` |
| [[#Snapshot]] | `internal` |

### CancellationTestContext (생성자)

비교나 실행에 쓸 테스트 데이터를 초기화한다.

- **입력** `bool materials` — 연결된 렌더러의 재질 배열 (기본값 `true`) · `long capital` — 건물 또는 계약에 제공할 시작 운영자금 (기본값 `300L`) · `long fee` — 테스트 계약에 설정할 공사대금 (기본값 `100L`)
- **출력** 생성한 `CancellationTestContext` 인스턴스

### BuyAndProgress

Buy And Progress 조건을 검사한다.

- **입력** 없음
- **출력** 없음

### ReplaceInvestor

Replace Investor 테스트 보조 작업을 처리한다.

- **입력** `object investor` — 발주 비용을 부담하며 완공 후 소유권을 받는 주체
- **출력** 없음

### Cancel

`ReflectionTestHelpers.Call<bool>(Mandate, "Cancel")` 값을 반환한다.

- **입력** 없음
- **출력** `bool` — 조건을 충족하면 `true`, 그렇지 않으면 `false`

### Balance

계좌의 잔액을 읽는다.

- **입력** `object account` — 등록·검사·조회할 화폐 계좌
- **출력** `long` — 테스트에서 기대값과 비교할 계좌 잔액

### Amount

Amount 테스트 보조 작업을 처리한다.

- **입력** `string field` — 리플렉션으로 접근하거나 검증할 필드 이름 · `string item` — 처리할 개별 컬렉션 항목 또는 상품명
- **출력** `long` — 해당 계약 자재 장부에서 읽은 품목 수량

### Lot

Lot 테스트 보조 작업을 처리한다.

- **입력** `object product` — 거래·가격·재고를 처리할 상품 상태 · `object supplier` — 재고를 소유하고 판매대금을 받을 공급자 계좌
- **출력** `int` — 지정 공급자가 소유한 재고 수량. 로트가 없으면 0

### Audit

Audit 조건을 검사한다.

- **입력** 없음
- **출력** 없음

### Snapshot

실패 후 상태와 비교할 스냅샷을 보관한다.

- **입력** 없음
- **출력** `string` — 이후 검증에서 비교할 스냅샷
