# BuildingInputInventoryTests.cs

일반 건물의 투입재 수령·차감과 재고 복원

[대분류](../../../%EC%8A%A4%ED%81%AC%EB%A6%BD%ED%8A%B8%20%EB%8C%80%EB%B6%84%EB%A5%98.md) · [원본 C#](../../../../Assets/Tests/EditMode/BuildingInputInventoryTests.cs) · [관련 기능](../../../EditMode%20%ED%85%8C%EC%8A%A4%ED%8A%B8%20%C2%B7%20%EA%B2%BD%EC%A0%9C%EC%99%80%20%EC%8B%9C%EC%9E%A5.md)

## BuildingInputInventoryTests

| 함수 | 접근 |
| --- | --- |
| [[#PreparedInputReceipt_CommitsAllInputsOnlyAfterPreparation]] | `public` |
| [[#PreparedInputReceipt_LatestPreparationOwnsVersionAndCommitNeverThrows]] | `public` |
| [[#PreparedInputReceipt_OverflowFailsWithoutMutation]] | `public` |
| [[#RestoreInputInventory_RejectsInvalidEntriesWithoutPartialMutation]] | `public` |
| [[#RestoreInputInventory_KeepsOnlyPositiveQuantitiesAndInvalidatesPreparedReceipt]] | `public` |
| [[#CreateBuilding]] | `private` |
| [[#TryPrepare]] | `private` |
| [[#Commit]] | `private` |
| [[#Restore]] | `private` |
| [[#Inventory]] | `private` |

### PreparedInputReceipt_CommitsAllInputsOnlyAfterPreparation

Commits All Inputs Only After Preparation 동작을 검증한다.

- **입력** 없음
- **출력** 반환값 없음. NUnit이 단언 성공 여부를 기록

### PreparedInputReceipt_LatestPreparationOwnsVersionAndCommitNeverThrows

Latest Preparation Owns Version And Commit Never Throws 동작을 검증한다.

- **입력** 없음
- **출력** 반환값 없음. NUnit이 단언 성공 여부를 기록

### PreparedInputReceipt_OverflowFailsWithoutMutation

Overflow Fails Without Mutation 동작을 검증한다.

- **입력** 없음
- **출력** 반환값 없음. NUnit이 단언 성공 여부를 기록

### RestoreInputInventory_RejectsInvalidEntriesWithoutPartialMutation

Rejects Invalid Entries Without Partial Mutation 동작을 검증한다. NUnit이 선언된 입력 사례마다 같은 검증을 실행한다.

- **입력** `string invalid` — 실패 검증을 위해 주입할 비정상 조건
- **출력** 반환값 없음. NUnit이 단언 성공 여부를 기록

### RestoreInputInventory_KeepsOnlyPositiveQuantitiesAndInvalidatesPreparedReceipt

Keeps Only Positive Quantities And Invalidates Prepared Receipt 동작을 검증한다.

- **입력** 없음
- **출력** 반환값 없음. NUnit이 단언 성공 여부를 기록

### CreateBuilding

Building 테스트 데이터 구성

- **입력** 없음
- **출력** `object` — 지정한 유형과 지역으로 만든 테스트 건물

### TryPrepare

Prepare 테스트에서 해당 작업을 호출

- **입력** `object building` — 처리 대상 지역 건물 · `IReadOnlyDictionary<string, long> quantities` — 품목 또는 주문별 반영 대상 수량
- **출력** `bool` — 개요의 작업이나 검사에 성공하면 `true`, 아니면 `false` · `out object receipt` — 검증을 통과해 확정 대기 중인 수령 계획

### Commit

Commit 테스트 보조 작업을 처리한다.

- **입력** `object receipt` — 검증을 통과해 확정 대기 중인 수령 계획
- **출력** 없음

### Restore

Restore 조건을 검사한다.

- **입력** `object building` — 처리 대상 지역 건물 · `IReadOnlyDictionary<string, long> quantities` — 품목 또는 주문별 반영 대상 수량
- **출력** 없음

### Inventory

Inventory 테스트 보조 작업을 처리한다.

- **입력** `object building` — 처리 대상 지역 건물
- **출력** `Dictionary<string, long>` — 건물의 투입재 전체 또는 지정 품목 보유량
