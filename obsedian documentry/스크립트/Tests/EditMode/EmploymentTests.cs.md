# EmploymentTests.cs

민족집단 고용 한도와 주간 임금

[대분류](../../../%EC%8A%A4%ED%81%AC%EB%A6%BD%ED%8A%B8%20%EB%8C%80%EB%B6%84%EB%A5%98.md) · [원본 C#](../../../../Assets/Tests/EditMode/EmploymentTests.cs) · [관련 기능](../../../EditMode%20%ED%85%8C%EC%8A%A4%ED%8A%B8%20%C2%B7%20%EA%B1%B4%EC%84%A4%EA%B3%BC%20%EC%A0%80%EC%9E%A5.md)

## EmploymentTests

| 함수 | 접근 |
| --- | --- |
| [[#Setup]] | `public` |
| [[#InitialWorkers_AreAssignedToActualPopulationsProportionally]] | `public` |
| [[#MultipleBuildings_CannotEmployMoreThanEachGroupsLaborSupply]] | `public` |
| [[#DemographicDecline_TrimsEmploymentAndRemovedBuildingsReleaseWorkers]] | `public` |
| [[#WeeklyVacancies_GrowByAtMostFiftyAndPreserveExistingWorkers]] | `public` |
| [[#ManagedWorkers_CannotBeAssignedDirectly]] | `public` |
| [[#InvalidForeignPopulation_RejectsBeforeAttachingEmployment]] | `public` |
| [[#CapacityReductionAndNoLabor_LeaveNoPhantomEmployment]] | `public` |
| [[#Wages_TransferExactlyOncePerWeekAndPreserveSupply]] | `public` |
| [[#WageBudget_ClampsWorkersWithoutDebtAndKeepsMoneyForInputs]] | `public` |
| [[#EmptyEmployer_CannotWorkWithoutPay]] | `public` |
| [[#ForeignLedger_RejectsWholePayrollWithoutChangingContractsOrMoney]] | `public` |
| [[#InvalidWage_RejectsBeforeAnyPaymentAndCanRetry]] | `public` |
| [[#PaidWages_CanBuyEmployerOutputWithoutCreatingMoney]] | `public` |
| [[#ConstructionProgress_UsesActualEmploymentFraction]] | `public` |
| [[#AnnualAgeTransition_ImmediatelyRemovesExcessEmployment]] | `public` |
| [[#ManagedIndustrySubsidy_FundsEmployerWithoutCreatingWorkers]] | `public` |
| [[#OverflowingCapacity_RejectsPayrollBeforeMutatingAnyAccount]] | `public` |
| [[#ReconciliationAfterPayroll_CannotCreateUnpaidWorkers]] | `public` |
| [[#Fund]] | `private` |
| [[#ProcessWeek]] | `private` |
| [[#AddPopulation]] | `private` |
| [[#AddBuilding]] | `private` |
| [[#Initialize]] | `private` |
| [[#Reconcile]] | `private` |
| [[#Workers]] | `private` |

### Setup

Setup 테스트 보조 작업을 처리한다.

- **입력** 없음
- **출력** 없음

### InitialWorkers_AreAssignedToActualPopulationsProportionally

Are Assigned To Actual Populations Proportionally 동작을 검증한다.

- **입력** 없음
- **출력** 반환값 없음. NUnit이 단언 성공 여부를 기록

### MultipleBuildings_CannotEmployMoreThanEachGroupsLaborSupply

Cannot Employ More Than Each Groups Labor Supply 동작을 검증한다.

- **입력** 없음
- **출력** 반환값 없음. NUnit이 단언 성공 여부를 기록

### DemographicDecline_TrimsEmploymentAndRemovedBuildingsReleaseWorkers

Trims Employment And Removed Buildings Release Workers 동작을 검증한다.

- **입력** 없음
- **출력** 반환값 없음. NUnit이 단언 성공 여부를 기록

### WeeklyVacancies_GrowByAtMostFiftyAndPreserveExistingWorkers

Grow By At Most Fifty And Preserve Existing Workers 동작을 검증한다.

- **입력** 없음
- **출력** 반환값 없음. NUnit이 단언 성공 여부를 기록

### ManagedWorkers_CannotBeAssignedDirectly

Cannot Be Assigned Directly 동작을 검증한다.

- **입력** 없음
- **출력** 반환값 없음. NUnit이 단언 성공 여부를 기록

### InvalidForeignPopulation_RejectsBeforeAttachingEmployment

Rejects Before Attaching Employment 동작을 검증한다.

- **입력** 없음
- **출력** 반환값 없음. NUnit이 단언 성공 여부를 기록

### CapacityReductionAndNoLabor_LeaveNoPhantomEmployment

Leave No Phantom Employment 동작을 검증한다.

- **입력** 없음
- **출력** 반환값 없음. NUnit이 단언 성공 여부를 기록

### Wages_TransferExactlyOncePerWeekAndPreserveSupply

Transfer Exactly Once Per Week And Preserve Supply 동작을 검증한다.

- **입력** 없음
- **출력** 반환값 없음. NUnit이 단언 성공 여부를 기록

### WageBudget_ClampsWorkersWithoutDebtAndKeepsMoneyForInputs

Clamps Workers Without Debt And Keeps Money For Inputs 동작을 검증한다.

- **입력** 없음
- **출력** 반환값 없음. NUnit이 단언 성공 여부를 기록

### EmptyEmployer_CannotWorkWithoutPay

Cannot Work Without Pay 동작을 검증한다.

- **입력** 없음
- **출력** 반환값 없음. NUnit이 단언 성공 여부를 기록

### ForeignLedger_RejectsWholePayrollWithoutChangingContractsOrMoney

Rejects Whole Payroll Without Changing Contracts Or Money 동작을 검증한다.

- **입력** 없음
- **출력** 반환값 없음. NUnit이 단언 성공 여부를 기록

### InvalidWage_RejectsBeforeAnyPaymentAndCanRetry

Rejects Before Any Payment And Can Retry 동작을 검증한다.

- **입력** 없음
- **출력** 반환값 없음. NUnit이 단언 성공 여부를 기록

### PaidWages_CanBuyEmployerOutputWithoutCreatingMoney

Can Buy Employer Output Without Creating Money 동작을 검증한다.

- **입력** 없음
- **출력** 반환값 없음. NUnit이 단언 성공 여부를 기록

### ConstructionProgress_UsesActualEmploymentFraction

Uses Actual Employment Fraction 동작을 검증한다.

- **입력** 없음
- **출력** 반환값 없음. NUnit이 단언 성공 여부를 기록

### AnnualAgeTransition_ImmediatelyRemovesExcessEmployment

Immediately Removes Excess Employment 동작을 검증한다.

- **입력** 없음
- **출력** 반환값 없음. NUnit이 단언 성공 여부를 기록

### ManagedIndustrySubsidy_FundsEmployerWithoutCreatingWorkers

Funds Employer Without Creating Workers 동작을 검증한다.

- **입력** 없음
- **출력** 반환값 없음. NUnit이 단언 성공 여부를 기록

### OverflowingCapacity_RejectsPayrollBeforeMutatingAnyAccount

Rejects Payroll Before Mutating Any Account 동작을 검증한다.

- **입력** 없음
- **출력** 반환값 없음. NUnit이 단언 성공 여부를 기록

### ReconciliationAfterPayroll_CannotCreateUnpaidWorkers

Cannot Create Unpaid Workers 동작을 검증한다.

- **입력** 없음
- **출력** 반환값 없음. NUnit이 단언 성공 여부를 기록

### Fund

Fund 조건을 검사한다.

- **입력** `long amount` — 이체·구매·표시할 금액 또는 수량
- **출력** `object` — 테스트 계좌를 등록하고 초기화를 끝낸 원장

### ProcessWeek

`Call<bool>(Get(province, "Employment"), "TryProcessWeek", week)` 값을 반환한다.

- **입력** `long week` — 임금 또는 시장 처리를 식별하는 주간 번호
- **출력** `bool` — 개요의 작업이나 검사에 성공하면 `true`, 아니면 `false`

### AddPopulation

Population 테스트 대상에 추가

- **입력** `string name` — 대상 객체의 이름 또는 조회 키 · `int count` — 입력 데이터 수 또는 검사할 UI 수량 표시 컴포넌트
- **출력** `object` — 지역에 추가한 테스트 민족집단

### AddBuilding

Building 테스트 대상에 추가

- **입력** `string name` — 대상 객체의 이름 또는 조회 키 · `long capacity` — 분대 정원 · `long workers` — 건물에 초기 설정하거나 검증할 노동자 수
- **출력** `object` — 테스트 지역에 추가한 건물

### Initialize

Initialize 테스트 보조 작업을 처리한다.

- **입력** 없음
- **출력** 없음

### Reconcile

`Call<object>(Get(province, "Employment"), "Reconcile")` 값을 반환한다.

- **입력** 없음
- **출력** 없음

### Workers

Workers 테스트 보조 작업을 처리한다.

- **입력** `object building` — 처리 대상 지역 건물 · `object pop` — 주민 민족집단 또는 그 집단의 저장 데이터
- **출력** `long` — 건물 고용 장부에 지정한 집단이 배정받은 인원
