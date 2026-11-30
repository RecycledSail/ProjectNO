# SaveRoundTripTests.cs

저장·복원 및 형식 마이그레이션

[대분류](../../../%EC%8A%A4%ED%81%AC%EB%A6%BD%ED%8A%B8%20%EB%8C%80%EB%B6%84%EB%A5%98.md) · [원본 C#](../../../../Assets/Tests/EditMode/SaveRoundTripTests.cs) · [관련 기능](../../../EditMode%20%ED%85%8C%EC%8A%A4%ED%8A%B8%20%C2%B7%20%EA%B1%B4%EC%84%A4%EA%B3%BC%20%EC%A0%80%EC%9E%A5.md)

## SaveRoundTripTests

| 함수 | 접근 |
| --- | --- |
| [[#Static]] | `private` |
| [[#Private]] | `private` |
| [[#Global]] | `private` |
| [[#Field]] | `private` |
| [[#ProvinceProduct]] | `private` |
| [[#Capture]] | `private` |
| [[#Clone]] | `private` |
| [[#Apply]] | `private` |
| [[#SetUp]] | `public` |
| [[#TearDown]] | `public` |
| [[#FullWorld_RoundTripKeepsAllStateAndSharedReferences]] | `public` |
| [[#MarketAndFactoryState_RoundTripsExactStatisticsAndSparseInputs]] | `public` |
| [[#Version1Fixture_MigratesMarketDefaultsAndEmptyFactoryInputs]] | `public` |
| [[#InvalidVersion2MarketStatistics_DoNotReplaceLiveWorld]] | `public` |
| [[#InvalidFactoryInputInventory_DoesNotReplaceLiveWorld]] | `public` |
| [[#InvalidProductLots_DoNotReplaceLiveWorld]] | `public` |
| [[#MalformedFactoryInputAmounts_DoNotReplaceLiveWorld]] | `public` |
| [[#NullRequiredNestedCollections_DoNotReplaceLiveWorld]] | `public` |
| [[#Version1Migration_RejectsMissingRequiredLegacyCollections]] | `public` |
| [[#NationalProvinceOrder_IsPreservedForSubsequentSimulation]] | `public` |
| [[#ResumedWeeklySimulation_MatchesUninterruptedEconomy]] | `public` |
| [[#PopulationAboveInt32_RoundTripsWithoutTruncation]] | `public` |
| [[#PrepareConstruction]] | `private` |
| [[#RestoredMaterialBlockedContract_YieldsSlotToReadyContract]] | `public` |
| [[#PartialConstruction_ResumesAndSettlesExactlyOnce]] | `public` |
| [[#PartialConstruction_CancellationReturnsTheSameMoneyAndMaterials]] | `public` |
| [[#ActiveBattle_RoundTripsAndUiRefreshDoesNotInflictDamage]] | `public` |
| [[#InvalidLedger_DoesNotReplaceLiveWorldOrTracking]] | `public` |
| [[#NewSlot]] | `private` |
| [[#AddTwoInputFactory]] | `private` |
| [[#Building]] | `private` |
| [[#RestoreInputInventory]] | `private` |
| [[#InputInventory]] | `private` |
| [[#AssertRestoreRejectsWithoutPublishing]] | `private` |
| [[#Amount]] | `private` |
| [[#SavedAccountId]] | `private` |
| [[#SavedNation]] | `private` |
| [[#SavedProvince]] | `private` |
| [[#SavedProduct]] | `private` |
| [[#SavedBuilding]] | `private` |
| [[#Version1Fixture]] | `private` |
| [[#FileSave_OverwriteKeepsBackupAndLoadsSuccessfully]] | `public` |
| [[#SaveSummaryAndDelete_UsePlayerNationAndRemoveAllSlotFiles]] | `public` |
| [[#FailedSave_PreservesExistingFileAndSelectedSlot]] | `public` |
| [[#NeutralProvince_KeepsLocalCurrencyTreasuryAndPayroll]] | `public` |
| [[#NewSession_ClearsOldConstructionTrackingAndRegimentIds]] | `public` |
| [[#InvalidFileName_IsRejected]] | `public` |
| [[#MissingOldAndCorruptFiles_AreRejectedWithoutChangingSession]] | `public` |

### Static

Static 테스트 보조 작업을 처리한다.

- **입력** `string type` — 분류값 또는 재생성할 모델의 정의 · `string method` — 호출할 메서드 정보 또는 메서드 이름 · `params object[] args` — 리플렉션으로 전달할 순서대로 나열한 함수 인수
- **출력** `object` — 리플렉션으로 호출한 정적 메서드의 반환값

### Private

Private 테스트 보조 작업을 처리한다.

- **입력** `object target` — 변경·등록하거나 경계를 읽을 대상 · `string method` — 호출할 메서드 정보 또는 메서드 이름 · `params object[] args` — 리플렉션으로 전달할 순서대로 나열한 함수 인수
- **출력** `object` — 리플렉션으로 호출한 비공개 인스턴스 메서드의 반환값

### Global

Global 테스트 보조 작업을 처리한다.

- **입력** `string name` — 대상 객체의 이름 또는 조회 키
- **출력** `IDictionary` — 이름으로 조회한 전역 카탈로그 사전

### Field

Field 테스트 보조 작업을 처리한다.

- **입력** `object target` — 변경·등록하거나 경계를 읽을 대상 · `string name` — 대상 객체의 이름 또는 조회 키
- **출력** `object` — 리플렉션으로 조회한 지정 필드의 값

### ProvinceProduct

`((IDictionary)Get(Get(Province, "market"), "Products"))[name]` 값을 반환한다.

- **입력** `string name` — 대상 객체의 이름 또는 조회 키
- **출력** `object` — 지역 시장에서 조회한 이름에 해당하는 상품 상태

### Capture

`Static("GameSaveState", "Capture", game, battle)` 값을 반환한다.

- **입력** 없음
- **출력** `object` — 저장 비교를 위해 캡처한 게임 세션

### Clone

`JsonUtility.FromJson(JsonUtility.ToJson(data), data.GetType())` 값을 반환한다.

- **입력** `object data` — 캡처한 게임 상태 또는 복원 대상의 저장 DTO
- **출력** `object` — JSON 왕복으로 만든 저장 데이터 사본

### Apply

Apply 테스트 보조 작업을 처리한다.

- **입력** `object data` — 캡처한 게임 상태 또는 복원 대상의 저장 DTO
- **출력** 없음

### SetUp

테스트 전 데이터와 원래 값을 준비한다.

- **입력** 없음
- **출력** 없음

### TearDown

테스트에 사용한 상태를 정리하고 원래 값을 복원한다.

- **입력** 없음
- **출력** 없음

### FullWorld_RoundTripKeepsAllStateAndSharedReferences

Round Trip Keeps All State And Shared References 동작을 검증한다.

- **입력** 없음
- **출력** 반환값 없음. NUnit이 단언 성공 여부를 기록

### MarketAndFactoryState_RoundTripsExactStatisticsAndSparseInputs

Round Trips Exact Statistics And Sparse Inputs 동작을 검증한다.

- **입력** 없음
- **출력** 반환값 없음. NUnit이 단언 성공 여부를 기록

### Version1Fixture_MigratesMarketDefaultsAndEmptyFactoryInputs

Migrates Market Defaults And Empty Factory Inputs 동작을 검증한다.

- **입력** 없음
- **출력** 반환값 없음. NUnit이 단언 성공 여부를 기록

### InvalidVersion2MarketStatistics_DoNotReplaceLiveWorld

Do Not Replace Live World 동작을 검증한다.

- **입력** `string field` — 리플렉션으로 접근하거나 검증할 필드 이름 · `int value` — 검증·변환·할당할 값 · `int requestedDemand` — 유효한 예산 예약을 갖춘 전체 주문 수량
- **출력** 반환값 없음. NUnit이 단언 성공 여부를 기록

### InvalidFactoryInputInventory_DoesNotReplaceLiveWorld

Does Not Replace Live World 동작을 검증한다. NUnit이 선언된 입력 사례마다 같은 검증을 실행한다.

- **입력** `string productName` — 조회하거나 주문할 상품명 · `long quantity` — 주문·출고·추가할 상품 수량
- **출력** 반환값 없음. NUnit이 단언 성공 여부를 기록

### InvalidProductLots_DoNotReplaceLiveWorld

Do Not Replace Live World 동작을 검증한다.

- **입력** `string defect` — 검증 실패를 유도할 테스트 사례
- **출력** 반환값 없음. NUnit이 단언 성공 여부를 기록

### MalformedFactoryInputAmounts_DoNotReplaceLiveWorld

Do Not Replace Live World 동작을 검증한다. NUnit이 선언된 입력 사례마다 같은 검증을 실행한다.

- **입력** `string defect` — 검증 실패를 유도할 테스트 사례
- **출력** 반환값 없음. NUnit이 단언 성공 여부를 기록

### NullRequiredNestedCollections_DoNotReplaceLiveWorld

Do Not Replace Live World 동작을 검증한다.

- **입력** `string collection` — 조회할 전역 컬렉션의 필드명
- **출력** 반환값 없음. NUnit이 단언 성공 여부를 기록

### Version1Migration_RejectsMissingRequiredLegacyCollections

Rejects Missing Required Legacy Collections 동작을 검증한다. NUnit이 선언된 입력 사례마다 같은 검증을 실행한다.

- **입력** `string collection` — 조회할 전역 컬렉션의 필드명
- **출력** 반환값 없음. NUnit이 단언 성공 여부를 기록

### NationalProvinceOrder_IsPreservedForSubsequentSimulation

Is Preserved For Subsequent Simulation 동작을 검증한다.

- **입력** 없음
- **출력** 반환값 없음. NUnit이 단언 성공 여부를 기록

### ResumedWeeklySimulation_MatchesUninterruptedEconomy

Matches Uninterrupted Economy 동작을 검증한다.

- **입력** 없음
- **출력** 반환값 없음. NUnit이 단언 성공 여부를 기록

### PopulationAboveInt32_RoundTripsWithoutTruncation

Round Trips Without Truncation 동작을 검증한다.

- **입력** 없음
- **출력** 반환값 없음. NUnit이 단언 성공 여부를 기록

### PrepareConstruction

Prepare Construction 조건을 검사한다.

- **입력** 없음
- **출력** `object` — 테스트 자재와 예치 조건으로 준비한 계약

### RestoredMaterialBlockedContract_YieldsSlotToReadyContract

Yields Slot To Ready Contract 동작을 검증한다.

- **입력** 없음
- **출력** 반환값 없음. NUnit이 단언 성공 여부를 기록

### PartialConstruction_ResumesAndSettlesExactlyOnce

Resumes And Settles Exactly Once 동작을 검증한다.

- **입력** 없음
- **출력** 반환값 없음. NUnit이 단언 성공 여부를 기록

### PartialConstruction_CancellationReturnsTheSameMoneyAndMaterials

Cancellation Returns The Same Money And Materials 동작을 검증한다.

- **입력** 없음
- **출력** 반환값 없음. NUnit이 단언 성공 여부를 기록

### ActiveBattle_RoundTripsAndUiRefreshDoesNotInflictDamage

Round Trips And Ui Refresh Does Not Inflict Damage 동작을 검증한다.

- **입력** 없음
- **출력** 반환값 없음. NUnit이 단언 성공 여부를 기록

### InvalidLedger_DoesNotReplaceLiveWorldOrTracking

Does Not Replace Live World Or Tracking 동작을 검증한다.

- **입력** 없음
- **출력** 반환값 없음. NUnit이 단언 성공 여부를 기록

### NewSlot

Slot 테스트 인스턴스 생성

- **입력** 없음
- **출력** `string` — 임시 테스트에 사용할 고유한 저장 슬롯 이름

### AddTwoInputFactory

Two Input Factory 테스트 대상에 추가

- **입력** 없음
- **출력** `object` — 두 품목을 투입재로 넣어 생성한 공장

### Building

Building 테스트 보조 작업을 처리한다.

- **입력** `string typeName` — 건물이나 리플렉션 대상 형식의 이름
- **출력** `object` — 지정 조건에 해당하는 테스트 지역 건물

### RestoreInputInventory

Input Inventory 테스트와 공유한 값 복원

- **입력** `object building` — 처리 대상 지역 건물 · `IReadOnlyDictionary<string, long> inventory` — 품목별로 비교하거나 설정할 보유 투입재
- **출력** 없음

### InputInventory

Input Inventory 테스트 보조 작업을 처리한다.

- **입력** `object building` — 처리 대상 지역 건물
- **출력** `Dictionary<string, long>` — 건물의 품목명별 원재료 보유량 사전

### AssertRestoreRejectsWithoutPublishing

Restore Rejects Without Publishing 기대 조건 검사

- **입력** `object snapshot` — 현재 상태와 비교할 테스트 스냅샷 · `object before` — 변경 전 비교용 상태 스냅샷
- **출력** 없음

### Amount

`amount` 값을 반환한다.

- **입력** `string key` — 배분 목록이나 사전의 항목 식별 키 · `long value` — 검증·변환·할당할 값
- **출력** `object` — 해당 계약 자재 장부에서 읽은 품목 수량

### SavedAccountId

`(string)Get(((IList)Get(snapshot, "accounts"))[0], "id")` 값을 반환한다.

- **입력** `object snapshot` — 현재 상태와 비교할 테스트 스냅샷
- **출력** `string` — 저장 스냅샷의 첫 계좌 ID

### SavedNation

Saved Nation 테스트 보조 작업을 처리한다.

- **입력** `object snapshot` — 현재 상태와 비교할 테스트 스냅샷 · `string nationName` — 표시하거나 조회할 국가 이름
- **출력** `object` — 저장 상태에서 이름이 일치하는 국가 DTO

### SavedProvince

Saved Province 테스트 보조 작업을 처리한다.

- **입력** `object snapshot` — 현재 상태와 비교할 테스트 스냅샷 · `string provinceName` — 지도·카탈로그에서 찾을 지역 이름
- **출력** `object` — 저장 상태에서 이름이 일치하는 지역 DTO

### SavedProduct

Saved Product 테스트 보조 작업을 처리한다.

- **입력** `object snapshot` — 현재 상태와 비교할 테스트 스냅샷 · `string productName` — 조회하거나 주문할 상품명
- **출력** `object` — 저장 상태에서 이름이 일치하는 상품 DTO

### SavedBuilding

Saved Building 테스트 보조 작업을 처리한다.

- **입력** `object snapshot` — 현재 상태와 비교할 테스트 스냅샷 · `string provinceName` — 지도·카탈로그에서 찾을 지역 이름 · `string buildingType` — 생성·조회·발주할 건물 유형 정의
- **출력** `object` — 지역 저장 상태에서 건물 유형에 맞는 건물 DTO

### Version1Fixture

Version1 Fixture 테스트 보조 작업을 처리한다.

- **입력** `string json` — 역직렬화하거나 쓰기에 사용할 테스트 JSON 본문
- **출력** `string` — 저장 버전 필드를 1로 바꾼 테스트 JSON

### FileSave_OverwriteKeepsBackupAndLoadsSuccessfully

Overwrite Keeps Backup And Loads Successfully 동작을 검증한다.

- **입력** 없음
- **출력** 반환값 없음. NUnit이 단언 성공 여부를 기록

### SaveSummaryAndDelete_UsePlayerNationAndRemoveAllSlotFiles

Use Player Nation And Remove All Slot Files 동작을 검증한다.

- **입력** 없음
- **출력** 반환값 없음. NUnit이 단언 성공 여부를 기록

### FailedSave_PreservesExistingFileAndSelectedSlot

Preserves Existing File And Selected Slot 동작을 검증한다.

- **입력** 없음
- **출력** 반환값 없음. NUnit이 단언 성공 여부를 기록

### NeutralProvince_KeepsLocalCurrencyTreasuryAndPayroll

Keeps Local Currency Treasury And Payroll 동작을 검증한다.

- **입력** 없음
- **출력** 반환값 없음. NUnit이 단언 성공 여부를 기록

### NewSession_ClearsOldConstructionTrackingAndRegimentIds

Clears Old Construction Tracking And Regiment Ids 동작을 검증한다.

- **입력** 없음
- **출력** 반환값 없음. NUnit이 단언 성공 여부를 기록

### InvalidFileName_IsRejected

Is Rejected 동작을 검증한다. NUnit이 선언된 입력 사례마다 같은 검증을 실행한다.

- **입력** `string name` — 대상 객체의 이름 또는 조회 키
- **출력** 반환값 없음. NUnit이 단언 성공 여부를 기록

### MissingOldAndCorruptFiles_AreRejectedWithoutChangingSession

Are Rejected Without Changing Session 동작을 검증한다.

- **입력** 없음
- **출력** 반환값 없음. NUnit이 단언 성공 여부를 기록
