# GovernmentBudgetLedgerTests.cs

화폐 발행과 정부 예산 지급

[대분류](../../../%EC%8A%A4%ED%81%AC%EB%A6%BD%ED%8A%B8%20%EB%8C%80%EB%B6%84%EB%A5%98.md) · [원본 C#](../../../../Assets/Tests/EditMode/GovernmentBudgetLedgerTests.cs) · [관련 기능](../../../EditMode%20%ED%85%8C%EC%8A%A4%ED%8A%B8%20%C2%B7%20%EA%B2%BD%EC%A0%9C%EC%99%80%20%EC%8B%9C%EC%9E%A5.md)

## 클래스와 형식

[[#GovernmentBudgetLedgerTests]] · [[#GovernmentBudgetLedgerTests.PolicyContext]]

## GovernmentBudgetLedgerTests

| 함수 | 접근 |
| --- | --- |
| [[#RemoveTestRecipe]] | `public` |
| [[#PrintMoney_MintsOnceAndDistributesOnlyTheIssuedAmount]] | `public` |
| [[#Budget_GdpChangesDoNotCreateTaxMoney]] | `public` |
| [[#Budget_ViewsLedgerAndForwardsSalesTaxBasisPoints]] | `public` |
| [[#BeginWeek_ResetsOnlyTheBudgetWeeklyTaxView]] | `public` |
| [[#PrintMoney_WithOverflowingPolicyChangesNothingAndKeepsPolicyPending]] | `public` |
| [[#PrintMoney_KeepsResearchAndUnfundedRecipientChannelsInTreasury]] | `public` |
| [[#PrintMoney_AppliesLivingStandardOnlyToFundedRealEstateRecipients]] | `public` |
| [[#PrintMoney_LaterIndustryOverflowLeavesTheCompletePolicyUnchanged]] | `public` |
| [[#PrintMoney_DuplicatePopulationAccountIdsLeaveTheCompletePolicyUnchanged]] | `public` |
| [[#MoneyAccount_HasNoLoadingBalanceReplacementBypass]] | `public` |
| [[#CreateContext]] | `private` |
| [[#Initialize]] | `private` |
| [[#BuildingByType]] | `private` |
| [[#Transactions]] | `private` |
| [[#Balance]] | `private` |
| [[#GetLong]] | `private` |
| [[#Call]] | `private` |

### RemoveTestRecipe

Test Recipe 테스트 상태에서 제거

- **입력** 없음
- **출력** 없음

### PrintMoney_MintsOnceAndDistributesOnlyTheIssuedAmount

Mints Once And Distributes Only The Issued Amount 동작을 검증한다.

- **입력** 없음
- **출력** 반환값 없음. NUnit이 단언 성공 여부를 기록

### Budget_GdpChangesDoNotCreateTaxMoney

Gdp Changes Do Not Create Tax Money 동작을 검증한다.

- **입력** 없음
- **출력** 반환값 없음. NUnit이 단언 성공 여부를 기록

### Budget_ViewsLedgerAndForwardsSalesTaxBasisPoints

Views Ledger And Forwards Sales Tax Basis Points 동작을 검증한다.

- **입력** 없음
- **출력** 반환값 없음. NUnit이 단언 성공 여부를 기록

### BeginWeek_ResetsOnlyTheBudgetWeeklyTaxView

Resets Only The Budget Weekly Tax View 동작을 검증한다.

- **입력** 없음
- **출력** 반환값 없음. NUnit이 단언 성공 여부를 기록

### PrintMoney_WithOverflowingPolicyChangesNothingAndKeepsPolicyPending

With Overflowing Policy Changes Nothing And Keeps Policy Pending 동작을 검증한다.

- **입력** 없음
- **출력** 반환값 없음. NUnit이 단언 성공 여부를 기록

### PrintMoney_KeepsResearchAndUnfundedRecipientChannelsInTreasury

Keeps Research And Unfunded Recipient Channels In Treasury 동작을 검증한다.

- **입력** 없음
- **출력** 반환값 없음. NUnit이 단언 성공 여부를 기록

### PrintMoney_AppliesLivingStandardOnlyToFundedRealEstateRecipients

Applies Living Standard Only To Funded Real Estate Recipients 동작을 검증한다.

- **입력** 없음
- **출력** 반환값 없음. NUnit이 단언 성공 여부를 기록

### PrintMoney_LaterIndustryOverflowLeavesTheCompletePolicyUnchanged

Later Industry Overflow Leaves The Complete Policy Unchanged 동작을 검증한다.

- **입력** 없음
- **출력** 반환값 없음. NUnit이 단언 성공 여부를 기록

### PrintMoney_DuplicatePopulationAccountIdsLeaveTheCompletePolicyUnchanged

Duplicate Population Account Ids Leave The Complete Policy Unchanged 동작을 검증한다.

- **입력** 없음
- **출력** 반환값 없음. NUnit이 단언 성공 여부를 기록

### MoneyAccount_HasNoLoadingBalanceReplacementBypass

Has No Loading Balance Replacement Bypass 동작을 검증한다.

- **입력** 없음
- **출력** 반환값 없음. NUnit이 단언 성공 여부를 기록

### CreateContext

Context 테스트 데이터 구성

- **입력** 없음
- **출력** `PolicyContext` — 계좌·시장·지역 등 테스트에 필요한 상태를 준비한 객체

### Initialize

Initialize 테스트 보조 작업을 처리한다.

- **입력** `object nation` — 조회·갱신·설정할 대상 국가 · `object province` — 처리·표시할 지역 참조 또는 이름
- **출력** 없음

### BuildingByType

`buildings[key]` 값을 반환한다.

- **입력** `object province` — 처리·표시할 지역 참조 또는 이름 · `string typeName` — 건물이나 리플렉션 대상 형식의 이름
- **출력** `object` — 해당 건물 유형에 연결된 지역 건물

### Transactions

Transactions 테스트 보조 작업을 처리한다.

- **입력** `object ledger` — 해당 계좌와 거래를 소유하는 통화 원장
- **출력** `List<object>` — 대상 원장에 기록된 거래 목록

### Balance

계좌의 잔액을 읽는다.

- **입력** `object owner` — 해당 상태 또는 계획을 소유하는 객체
- **출력** `long` — 테스트에서 기대값과 비교할 계좌 잔액

### GetLong

Long 테스트 값 조회

- **입력** `object instance` — 검사하거나 리플렉션으로 호출할 테스트 객체 · `string member` — 리플렉션으로 접근할 멤버 이름
- **출력** `long` — 지정한 객체나 형식에서 리플렉션으로 읽은 값

### Call

지정한 인스턴스 메서드를 리플렉션으로 호출한다.

- **입력** `object instance` — 검사하거나 리플렉션으로 호출할 테스트 객체 · `string method` — 호출할 메서드 정보 또는 메서드 이름 · `params object[] arguments` — 리플렉션으로 전달할 순서대로 나열한 함수 인수
- **출력** `object` — 리플렉션으로 호출한 메서드의 반환값

## GovernmentBudgetLedgerTests.PolicyContext

| 함수 | 접근 |
| --- | --- |
| [[#PolicyContext (생성자)]] | `public` |

### PolicyContext (생성자)

비교나 실행에 쓸 테스트 데이터를 초기화한다.

- **입력** `object nation` — 조회·갱신·설정할 대상 국가 · `object population` — 주민 민족집단 또는 분대 인원수 · `object building` — 처리 대상 지역 건물
- **출력** 생성한 `PolicyContext` 인스턴스
