# MoneyLedger.cs

통화권의 계좌와 거래를 검증하며 이체·발행·소각과 화폐량 감사를 처리한다.

[대분류](../../../%EC%8A%A4%ED%81%AC%EB%A6%BD%ED%8A%B8%20%EB%8C%80%EB%B6%84%EB%A5%98.md) · [원본 C#](../../../../Assets/Scripts/Class/MoneyLedger.cs) · [관련 기능](../../../%ED%99%94%ED%8F%90%20%EC%88%9C%ED%99%98%20%EB%B0%8F%20%EA%B2%BD%EC%A0%9C%20%EC%8B%9C%EC%8A%A4%ED%85%9C%20%EA%B5%AC%ED%98%84%20%ED%98%84%ED%99%A9.md)

## 클래스와 형식

[[#MoneyTransactionKind (열거형)]] · [[#MoneyTransferEntry]] · [[#MoneyTransferBatch]] · [[#MoneyTransactionRecord]] · [[#MoneyLedger]]

## MoneyTransactionKind (열거형)

값 `Transfer`, `Mint`, `Burn`, `Migration`

## MoneyTransferEntry

개별 계좌에 적용할 금액 증감.

| 함수 | 접근 |
| --- | --- |
| [[#MoneyTransferEntry (생성자)]] | `public` |

### MoneyTransferEntry (생성자)

계좌 하나와 잔액 변화량을 묶는다.

- **입력** `MoneyAccount account` — 등록·검사·조회할 화폐 계좌 · `long delta` — 잔액에 더할 증감액
- **출력** 생성한 `MoneyTransferEntry` 인스턴스

## MoneyTransferBatch

한번에 이체할 계좌 증감과 거래 사유.

| 함수 | 접근 |
| --- | --- |
| [[#MoneyTransferBatch (생성자)]] | `public` |

### MoneyTransferBatch (생성자)

여러 증감 항목과 이체 이유를 묶는다.

- **입력** `IReadOnlyList<MoneyTransferEntry> entries` — 출금·입금 계좌와 순증감액의 목록 · `string reason` — 원장 또는 진단 로그에 붙일 처리 이유
- **출력** 생성한 `MoneyTransferBatch` 인스턴스

## MoneyTransactionRecord

기록한 거래의 유형·출입금 계좌 ID·금액·사유.

| 함수 | 접근 |
| --- | --- |
| [[#MoneyTransactionRecord (생성자)]] | `internal` |

### MoneyTransactionRecord (생성자)

기록할 거래의 유형·금액·설명을 보관한다.

- **입력**
  - `MoneyTransactionKind kind` — 기록할 화폐 거래 유형
  - `IReadOnlyList<string> sourceIds` — 대금을 출금하는 계좌들의 ID
  - `IReadOnlyList<string> destinationIds` — 대금이 들어가는 계좌들의 ID
  - `long amount` — 이체·구매·표시할 금액 또는 수량
  - `string reason` — 원장 또는 진단 로그에 붙일 처리 이유
- **출력** 생성한 `MoneyTransactionRecord` 인스턴스

## MoneyLedger

| 함수 | 접근 |
| --- | --- |
| [[#MoneyLedger (생성자)]] | `public` |
| [[#RegisterInitialAccount]] | `public` |
| [[#RegisterEmptyAccount]] | `public` |
| [[#UnregisterEmptyAccount]] | `public` |
| [[#SealInitialization]] | `public` |
| [[#TryTransfer]] | `public` |
| [[#TryTransferBatch (entries, reason)]] | `public` |
| [[#TryTransferBatch (entries, reason, taxRevenue)]] | `public` |
| [[#BeginWeek]] | `public` |
| [[#TryMint]] | `public` |
| [[#TryIssueAndTransferBatches]] | `public` |
| [[#TryBurn]] | `public` |
| [[#Audit]] | `public` |
| [[#TryMigrateEntireLedgerTo]] | `internal` |
| [[#TryValidateBatch]] | `private` |
| [[#TryCollectBatchDeltas]] | `private` |
| [[#CanRegister]] | `private` |
| [[#IsRegistered]] | `private` |
| [[#OwnsAccount]] | `internal` |
| [[#HasIssuanceAuthority]] | `private` |
| [[#Register]] | `private` |
| [[#TryCreateTransferRecord]] | `private` |
| [[#AppendRecord]] | `private` |

### MoneyLedger (생성자)

입력값으로 인스턴스의 시작 상태를 설정한다.

- **입력** `string currencyId` — 원장이 관리할 통화권의 ID · `object issuanceAuthority` — 이 원장에서 화폐를 발행·소각할 권한 객체 · `MoneyAccount treasuryAccount` — 세금 수입을 받거나 원장의 금고가 될 계좌
- **출력** 생성한 `MoneyLedger` 인스턴스

### RegisterInitialAccount

초기화 중 오프닝 잔액을 가진 계좌를 등록한다.

- **입력** `MoneyAccount account` — 등록·검사·조회할 화폐 계좌
- **출력** `bool` — 개요의 작업이나 검사에 성공하면 `true`, 아니면 `false`

### RegisterEmptyAccount

초기화 이후에도 잔액 0 계좌를 등록한다.

- **입력** `MoneyAccount account` — 등록·검사·조회할 화폐 계좌
- **출력** `bool` — 개요의 작업이나 검사에 성공하면 `true`, 아니면 `false`

### UnregisterEmptyAccount

소유한 잔액 0 계좌의 등록을 해제한다.

- **입력** `MoneyAccount account` — 등록·검사·조회할 화폐 계좌
- **출력** `bool` — 개요의 작업이나 검사에 성공하면 `true`, 아니면 `false`

### SealInitialization

초기화 단계의 잔액 등록을 마감한다.

- **입력** 없음
- **출력** 없음

### TryTransfer

두 계좌 사이에 금액을 이체한다.

- **입력**
  - `MoneyAccount from` — 출금 계좌 또는 변의 시작 정점
  - `MoneyAccount to` — 입금 계좌 또는 변의 끝 정점
  - `long amount` — 출금 계좌에서 입금 계좌로 옮길 금액
  - `string reason` — 원장 또는 진단 로그에 붙일 처리 이유
- **출력** `bool` — 개요의 작업이나 검사에 성공하면 `true`, 아니면 `false`

### TryTransferBatch (entries, reason)

여러 항목이 같은 계좌를 참조하면 증감액을 먼저 합산한다. 계좌 소유권, 합계와 잔액을 검증한 뒤 전체 항목을 적용한다.

- **입력** `IReadOnlyList<MoneyTransferEntry> entries` — 출금·입금 계좌와 순증감액의 목록 · `string reason` — 원장 또는 진단 로그에 붙일 처리 이유
- **출력** `bool` — 모든 잔액 증감 및 해당되는 판매세 기록을 반영했으면 `true`.

### TryTransferBatch (entries, reason, taxRevenue)

여러 항목이 같은 계좌를 참조하면 증감액을 먼저 합산한다. 계좌 소유권, 합계와 잔액을 검증한 뒤 전체 항목을 적용한다.

- **입력** `IReadOnlyList<MoneyTransferEntry> entries` — 출금·입금 계좌와 순증감액의 목록 · `string reason` — 원장 또는 진단 로그에 붙일 처리 이유 · `long taxRevenue` — 주간 판매세 수입에 추가할 금액
- **출력** `bool` — 모든 잔액 증감 및 해당되는 판매세 기록을 반영했으면 `true`.

### BeginWeek

주간 판매세 수입을 초기화한다.

- **입력** 없음
- **출력** 없음

### TryMint

발행 권한과 금액을 검증하고 대상 계좌 잔액과 원장의 기록 통화량을 함께 늘린다.

- **입력**
  - `object authority` — 화폐 발행·소각을 요청하는 권한 객체
  - `MoneyAccount target` — 발행으로 잔액을 늘릴 원장의 등록 계좌
  - `long amount` — 대상 계좌와 장부 통화량에 추가할 발행액
  - `string reason` — 원장 또는 진단 로그에 붙일 처리 이유
- **출력** `bool` — 개요의 작업이나 검사에 성공하면 `true`, 아니면 `false`

### TryIssueAndTransferBatches

발행과 여러 정책 이체를 함께 검증해 반영한다.

- **입력**
  - `object authority` — 화폐 발행·소각을 요청하는 권한 객체
  - `MoneyAccount target` — 발행으로 잔액을 늘릴 원장의 등록 계좌
  - `long amount` — 정책을 적용하면서 같이 발행할 금액
  - `string mintReason` — 발행 기록에 남길 이유
  - `IReadOnlyList<MoneyTransferBatch> batches` — 이유와 계좌 증감 항목을 담은 이체 묶음
- **출력** `bool` — 개요의 작업이나 검사에 성공하면 `true`, 아니면 `false`

### TryBurn

권한과 회수 가능한 잔액을 확인하고 실제 잔액 및 기록 통화량을 함께 줄인다.

- **입력**
  - `object authority` — 화폐 발행·소각을 요청하는 권한 객체
  - `MoneyAccount source` — 자재 이전 또는 잔액 계산의 출발 대상
  - `long amount` — 출금 계좌 및 장부 통화량에서 줄일 금액
  - `string reason` — 원장 또는 진단 로그에 붙일 처리 이유
- **출력** `bool` — 개요의 작업이나 검사에 성공하면 `true`, 아니면 `false`

### Audit

원장 소유 계좌의 잔액 합계가 기록된 통화량과 일치하는지 검사한다. 계산 또는 참조 검증에 실패하면 감사를 실패로 보고한다.

- **입력** 없음
- **출력** `bool` — 등록 계좌의 실제 잔액 합계가 기록 통화량과 같으면 `true`. · `out long registeredBalance` — 원장에 등록된 계좌의 실제 잔액 합계

### TryMigrateEntireLedgerTo

대상 원장의 계좌 ID·잔액과 양쪽 원장의 제약을 확인한다. 이전을 마치면 대상 원장이 옮겨진 계좌와 통화량을 소유한다.

- **입력**
  - `MoneyLedger destination` — 계좌와 통화량을 받아 관리할 대상 원장
  - `IReadOnlyList<MoneyAccount> sourceAccounts` — 이전 전 원장이 소유하는 계좌 목록
  - `MoneyAccount sourceTreasury` — 이전 전 지역 원장의 금고 계좌
  - `MoneyAccount destinationTreasury` — 이전할 잔액을 받을 대상 국고 계좌
  - `string reason` — 원장 또는 진단 로그에 붙일 처리 이유
- **출력** `bool` — 필요한 계좌와 통화량을 대상 원장으로 옮겼으면 `true`. · `out string error` — 검증이나 정산에 실패한 구체적인 사유

### TryValidateBatch

계좌 소유권·증감 합계·최종 잔액을 점검한다.

- **입력** `IReadOnlyList<MoneyTransferEntry> entries` — 출금·입금 계좌와 순증감액의 목록
- **출력** `bool` — 개요의 작업이나 검사에 성공하면 `true`, 아니면 `false` · `out Dictionary<MoneyAccount, long> deltas` — 계좌별로 합산한 잔액 증감액

### TryCollectBatchDeltas

중복 계좌 증감을 합산하고 이체 유효성을 검사한다.

- **입력** `IReadOnlyList<MoneyTransferEntry> entries` — 출금·입금 계좌와 순증감액의 목록
- **출력** `bool` — 개요의 작업이나 검사에 성공하면 `true`, 아니면 `false` · `out Dictionary<MoneyAccount, long> deltas` — 계좌별로 합산한 잔액 증감액

### CanRegister

계좌 등록이 가능한지 확인한다.

- **입력** `MoneyAccount account` — 등록·검사·조회할 화폐 계좌
- **출력** `bool` — 조건을 충족하면 `true`, 그렇지 않으면 `false`

### IsRegistered

동일 객체가 원장에 등록됐는지 확인한다.

- **입력** `MoneyAccount account` — 등록·검사·조회할 화폐 계좌
- **출력** `bool` — 조건을 충족하면 `true`, 그렇지 않으면 `false`

### OwnsAccount

해당 계좌가 이 원장의 등록 계좌인지 확인한다.

- **입력** `MoneyAccount account` — 등록·검사·조회할 화폐 계좌
- **출력** `bool` — 개요의 작업이나 검사에 성공하면 `true`, 아니면 `false`

### HasIssuanceAuthority

발행 요청자의 권한을 확인한다.

- **입력** `object authority` — 화폐 발행·소각을 요청하는 권한 객체
- **출력** `bool` — 조건을 충족하면 `true`, 그렇지 않으면 `false`

### Register

계좌를 내부 목록에 추가하고 원장 관계를 설정한다.

- **입력** `MoneyAccount account` — 등록·검사·조회할 화폐 계좌
- **출력** 없음

### TryCreateTransferRecord

이체 금액과 이유로 거래 기록을 준비한다.

- **입력** `IReadOnlyList<MoneyTransferEntry> entries` — 출금·입금 계좌와 순증감액의 목록 · `string reason` — 원장 또는 진단 로그에 붙일 처리 이유
- **출력** `bool` — 개요의 작업이나 검사에 성공하면 `true`, 아니면 `false` · `out MoneyTransactionRecord record` — 원장에 저장할 검증된 거래 기록

### AppendRecord

거래 이력에 레코드를 추가한다.

- **입력**
  - `MoneyTransactionKind kind` — 기록할 화폐 거래 유형
  - `IReadOnlyList<string> sourceIds` — 대금을 출금하는 계좌들의 ID
  - `IReadOnlyList<string> destinationIds` — 대금이 들어가는 계좌들의 ID
  - `long amount` — 이체·구매·표시할 금액 또는 수량
  - `string reason` — 원장 또는 진단 로그에 붙일 처리 이유
- **출력** 없음
