# EconomicInitializationTests.cs

새 게임 초기 원장·잔액과 운영자금

[대분류](../../../%EC%8A%A4%ED%81%AC%EB%A6%BD%ED%8A%B8%20%EB%8C%80%EB%B6%84%EB%A5%98.md) · [원본 C#](../../../../Assets/Tests/EditMode/EconomicInitializationTests.cs) · [관련 기능](../../../EditMode%20%ED%85%8C%EC%8A%A4%ED%8A%B8%20%C2%B7%20%EA%B2%BD%EC%A0%9C%EC%99%80%20%EC%8B%9C%EC%9E%A5.md)

## 클래스와 형식

[[#EconomicInitializationTests]] · [[#EconomicInitializationTests.ProvinceWrapper]] · [[#EconomicInitializationTests.ProvinceData]] · [[#EconomicInitializationTests.PopulationData]] · [[#EconomicInitializationTests.NationWrapper]] · [[#EconomicInitializationTests.NationData]] · [[#EconomicInitializationTests.BuildingRecipeWrapper]] · [[#EconomicInitializationTests.BuildingRecipeData]] · [[#EconomicInitializationTests.InitialProvinceWrapper]] · [[#EconomicInitializationTests.InitialProvinceData]]

## EconomicInitializationTests

| 함수 | 접근 |
| --- | --- |
| [[#ResourcePopulationValues_AreNonnegativeWithPositiveLivingStandards]] | `public` |
| [[#ResourceNationBalances_AreNonnegative]] | `public` |
| [[#ResourceRecipeCapital_IsPositive]] | `public` |
| [[#ResourceEconomicValues_MatchTheAuthoredUnequalBalancesExactly]] | `public` |
| [[#ResourceProvinceTreasuries_AreZeroForOwnedAndExactForNeutralProvinces]] | `public` |
| [[#LoadNations_NegativeInitialBalanceNamesRecordAndFieldBeforeCreatingAnyAccount]] | `public` |
| [[#LoadProvinces_NegativePopulationPropertyNamesRecordAndFieldBeforeCreatingAnyAccount]] | `public` |
| [[#LoadProvinces_MissingLivingStandardNamesRecordAndFieldBeforeCreatingAnyAccount]] | `public` |
| [[#LoadBuildingRecipes_MissingInitialCapitalNamesRecordAndFieldBeforeRegistration]] | `public` |
| [[#Initialize_CapitalizesStartingBuildingWithoutChangingSupply]] | `public` |
| [[#Initialize_NationalStartingBuildingIsOwnedByItsNation]] | `public` |
| [[#Initialize_NeutralStartingBuildingHasNoOwner]] | `public` |
| [[#Initialize_ThrowsWhenNationTreasuryCannotFundStartingBuildings]] | `public` |
| [[#Initialize_CreatesAuditableNeutralProvinceLedger]] | `public` |
| [[#Initialize_RegistersLevelZeroBuildingWithoutCapitalizingIt]] | `public` |
| [[#Initialize_MissingLateRecipeLeavesNationalActorsRetryable]] | `public` |
| [[#Initialize_InsufficientAggregateFundsLeavesNationalActorsRetryable]] | `public` |
| [[#Initialize_OverflowingCapitalLeavesNationalActorsRetryable]] | `public` |
| [[#Initialize_NonfiniteLivingStandardNamesActorAndLeavesEconomyRetryable]] | `public` |
| [[#Initialize_OwnedProvinceNonzeroLocalTreasuryNamesFieldAndLeavesEconomyRetryable]] | `public` |
| [[#Initialize_NeutralProvinceInsufficientCapitalLeavesEconomyRetryable]] | `public` |
| [[#Initialize_ProvinceOwnedByExcludedNationNamesMissingAuthorityAndLeavesActorsRetryable]] | `public` |
| [[#Initialize]] | `private` |
| [[#AssertInitializationFails]] | `private` |
| [[#Recipes]] | `private` |
| [[#AssertUninitialized]] | `private` |
| [[#ReadResource]] | `private` |
| [[#AssertLoaderRejects]] | `private` |
| [[#RuntimeDictionary]] | `private` |

### ResourcePopulationValues_AreNonnegativeWithPositiveLivingStandards

Are Nonnegative With Positive Living Standards 동작을 검증한다.

- **입력** 없음
- **출력** 반환값 없음. NUnit이 단언 성공 여부를 기록

### ResourceNationBalances_AreNonnegative

Are Nonnegative 동작을 검증한다.

- **입력** 없음
- **출력** 반환값 없음. NUnit이 단언 성공 여부를 기록

### ResourceRecipeCapital_IsPositive

Is Positive 동작을 검증한다.

- **입력** 없음
- **출력** 반환값 없음. NUnit이 단언 성공 여부를 기록

### ResourceEconomicValues_MatchTheAuthoredUnequalBalancesExactly

Match The Authored Unequal Balances Exactly 동작을 검증한다.

- **입력** 없음
- **출력** 반환값 없음. NUnit이 단언 성공 여부를 기록

### ResourceProvinceTreasuries_AreZeroForOwnedAndExactForNeutralProvinces

Are Zero For Owned And Exact For Neutral Provinces 동작을 검증한다.

- **입력** 없음
- **출력** 반환값 없음. NUnit이 단언 성공 여부를 기록

### LoadNations_NegativeInitialBalanceNamesRecordAndFieldBeforeCreatingAnyAccount

Negative Initial Balance Names Record And Field Before Creating Any Account 동작을 검증한다.

- **입력** 없음
- **출력** 반환값 없음. NUnit이 단언 성공 여부를 기록

### LoadProvinces_NegativePopulationPropertyNamesRecordAndFieldBeforeCreatingAnyAccount

Negative Population Property Names Record And Field Before Creating Any Account 동작을 검증한다.

- **입력** 없음
- **출력** 반환값 없음. NUnit이 단언 성공 여부를 기록

### LoadProvinces_MissingLivingStandardNamesRecordAndFieldBeforeCreatingAnyAccount

Missing Living Standard Names Record And Field Before Creating Any Account 동작을 검증한다.

- **입력** 없음
- **출력** 반환값 없음. NUnit이 단언 성공 여부를 기록

### LoadBuildingRecipes_MissingInitialCapitalNamesRecordAndFieldBeforeRegistration

Missing Initial Capital Names Record And Field Before Registration 동작을 검증한다.

- **입력** 없음
- **출력** 반환값 없음. NUnit이 단언 성공 여부를 기록

### Initialize_CapitalizesStartingBuildingWithoutChangingSupply

Capitalizes Starting Building Without Changing Supply 동작을 검증한다.

- **입력** 없음
- **출력** 반환값 없음. NUnit이 단언 성공 여부를 기록

### Initialize_NationalStartingBuildingIsOwnedByItsNation

National Starting Building Is Owned By Its Nation 동작을 검증한다.

- **입력** 없음
- **출력** 반환값 없음. NUnit이 단언 성공 여부를 기록

### Initialize_NeutralStartingBuildingHasNoOwner

Neutral Starting Building Has No Owner 동작을 검증한다.

- **입력** 없음
- **출력** 반환값 없음. NUnit이 단언 성공 여부를 기록

### Initialize_ThrowsWhenNationTreasuryCannotFundStartingBuildings

Throws When Nation Treasury Cannot Fund Starting Buildings 동작을 검증한다.

- **입력** 없음
- **출력** 반환값 없음. NUnit이 단언 성공 여부를 기록

### Initialize_CreatesAuditableNeutralProvinceLedger

Creates Auditable Neutral Province Ledger 동작을 검증한다.

- **입력** 없음
- **출력** 반환값 없음. NUnit이 단언 성공 여부를 기록

### Initialize_RegistersLevelZeroBuildingWithoutCapitalizingIt

Registers Level Zero Building Without Capitalizing It 동작을 검증한다.

- **입력** 없음
- **출력** 반환값 없음. NUnit이 단언 성공 여부를 기록

### Initialize_MissingLateRecipeLeavesNationalActorsRetryable

Missing Late Recipe Leaves National Actors Retryable 동작을 검증한다.

- **입력** 없음
- **출력** 반환값 없음. NUnit이 단언 성공 여부를 기록

### Initialize_InsufficientAggregateFundsLeavesNationalActorsRetryable

Insufficient Aggregate Funds Leaves National Actors Retryable 동작을 검증한다.

- **입력** 없음
- **출력** 반환값 없음. NUnit이 단언 성공 여부를 기록

### Initialize_OverflowingCapitalLeavesNationalActorsRetryable

Overflowing Capital Leaves National Actors Retryable 동작을 검증한다.

- **입력** 없음
- **출력** 반환값 없음. NUnit이 단언 성공 여부를 기록

### Initialize_NonfiniteLivingStandardNamesActorAndLeavesEconomyRetryable

Nonfinite Living Standard Names Actor And Leaves Economy Retryable 동작을 검증한다.

- **입력** 없음
- **출력** 반환값 없음. NUnit이 단언 성공 여부를 기록

### Initialize_OwnedProvinceNonzeroLocalTreasuryNamesFieldAndLeavesEconomyRetryable

Owned Province Nonzero Local Treasury Names Field And Leaves Economy Retryable 동작을 검증한다.

- **입력** 없음
- **출력** 반환값 없음. NUnit이 단언 성공 여부를 기록

### Initialize_NeutralProvinceInsufficientCapitalLeavesEconomyRetryable

Neutral Province Insufficient Capital Leaves Economy Retryable 동작을 검증한다.

- **입력** 없음
- **출력** 반환값 없음. NUnit이 단언 성공 여부를 기록

### Initialize_ProvinceOwnedByExcludedNationNamesMissingAuthorityAndLeavesActorsRetryable

Province Owned By Excluded Nation Names Missing Authority And Leaves Actors Retryable 동작을 검증한다.

- **입력** 없음
- **출력** 반환값 없음. NUnit이 단언 성공 여부를 기록

### Initialize

Initialize 테스트 보조 작업을 처리한다.

- **입력** `object nation` — 조회·갱신·설정할 대상 국가 · `object province` — 처리·표시할 지역 참조 또는 이름
- **출력** 없음

### AssertInitializationFails

Initialization Fails 기대 조건 검사

- **입력** `object nation` — 조회·갱신·설정할 대상 국가 · `object province` — 처리·표시할 지역 참조 또는 이름
- **출력** `InvalidOperationException` — 테스트로 발생을 확인한 예외 인스턴스

### Recipes

Recipes 테스트 보조 작업을 처리한다.

- **입력** 없음
- **출력** `IDictionary` — 테스트가 사용하는 전역 건설 레시피 사전

### AssertUninitialized

Uninitialized 기대 조건 검사

- **입력**
  - `object nation` — 조회·갱신·설정할 대상 국가
  - `object province` — 처리·표시할 지역 참조 또는 이름
  - `object pop` — 주민 민족집단 또는 그 집단의 저장 데이터
  - `long nationBalance` — 테스트 국가의 시작 국고 잔액
  - `long populationProperty` — 테스트 주민 집단에 줄 시작 자산
- **출력** 없음

### ReadResource

Resource 테스트 값 조회

- **입력** `T` — 호출자가 지정하는 제네릭 형식 · `string name` — 대상 객체의 이름 또는 조회 키
- **출력** `T` — 리소스 JSON을 지정한 타입으로 읽은 데이터

### AssertLoaderRejects

Loader Rejects 기대 조건 검사

- **입력** `string methodName` — 리플렉션으로 찾을 메서드 이름 · `string wrapperTypeName` — JSON을 읽을 시나리오 래퍼의 실제 형식명 · `string json` — 역직렬화하거나 쓰기에 사용할 테스트 JSON 본문
- **출력** `InvalidOperationException` — 테스트로 발생을 확인한 예외 인스턴스

### RuntimeDictionary

Runtime Dictionary 테스트 보조 작업을 처리한다.

- **입력** `string fieldName` — 리플렉션으로 접근할 필드 이름
- **출력** `IDictionary` — 이름으로 찾은 전역 카탈로그 사전

## EconomicInitializationTests.ProvinceWrapper

주요 멤버 `provinces`

## EconomicInitializationTests.ProvinceData

지역의 소유권, 지형·도로, 주민·건물·시장과 고용 저장 상태.

## EconomicInitializationTests.PopulationData

주요 멤버 `name`, `culture`, `property`, `livingStandard`

## EconomicInitializationTests.NationWrapper

주요 멤버 `nations`

## EconomicInitializationTests.NationData

국가의 식별·영토·연구·경제·군사·건설 저장 상태.

## EconomicInitializationTests.BuildingRecipeWrapper

주요 멤버 `buildingrecipes`

## EconomicInitializationTests.BuildingRecipeData

주요 멤버 `name`, `initialCapital`

## EconomicInitializationTests.InitialProvinceWrapper

주요 멤버 `initialProvinces`

## EconomicInitializationTests.InitialProvinceData

주요 멤버 `provinces`
