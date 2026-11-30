# MoneyLedgerTests.cs

원장 등록, 이체, 발행·소각의 불변 조건

[대분류](../../../%EC%8A%A4%ED%81%AC%EB%A6%BD%ED%8A%B8%20%EB%8C%80%EB%B6%84%EB%A5%98.md) · [원본 C#](../../../../Assets/Tests/EditMode/MoneyLedgerTests.cs) · [관련 기능](../../../EditMode%20%ED%85%8C%EC%8A%A4%ED%8A%B8%20%C2%B7%20%EA%B2%BD%EC%A0%9C%EC%99%80%20%EC%8B%9C%EC%9E%A5.md)

## MoneyLedgerTests

| 함수 | 접근 |
| --- | --- |
| [[#TransferBatch_IsAtomicAndPreservesSupply]] | `public` |
| [[#MintAndBurn_RequireAuthorityAndChangeSupplyExactly]] | `public` |
| [[#NeutralLedger_RejectsMintAndBurn]] | `public` |
| [[#InvalidBatchSum_ChangesNoAccounts]] | `public` |
| [[#TransferBatch_RejectsUnrecordableAmountWithoutMutation]] | `public` |
| [[#Registration_OnlyAllowsEmptyAccountsAfterInitialization]] | `public` |

### TransferBatch_IsAtomicAndPreservesSupply

Is Atomic And Preserves Supply 동작을 검증한다.

- **입력** 없음
- **출력** 반환값 없음. NUnit이 단언 성공 여부를 기록

### MintAndBurn_RequireAuthorityAndChangeSupplyExactly

Require Authority And Change Supply Exactly 동작을 검증한다.

- **입력** 없음
- **출력** 반환값 없음. NUnit이 단언 성공 여부를 기록

### NeutralLedger_RejectsMintAndBurn

Rejects Mint And Burn 동작을 검증한다.

- **입력** 없음
- **출력** 반환값 없음. NUnit이 단언 성공 여부를 기록

### InvalidBatchSum_ChangesNoAccounts

Changes No Accounts 동작을 검증한다.

- **입력** 없음
- **출력** 반환값 없음. NUnit이 단언 성공 여부를 기록

### TransferBatch_RejectsUnrecordableAmountWithoutMutation

Rejects Unrecordable Amount Without Mutation 동작을 검증한다.

- **입력** 없음
- **출력** 반환값 없음. NUnit이 단언 성공 여부를 기록

### Registration_OnlyAllowsEmptyAccountsAfterInitialization

Only Allows Empty Accounts After Initialization 동작을 검증한다.

- **입력** 없음
- **출력** 반환값 없음. NUnit이 단언 성공 여부를 기록
