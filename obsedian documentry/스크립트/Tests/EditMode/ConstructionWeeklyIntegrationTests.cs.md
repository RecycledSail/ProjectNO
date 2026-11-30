# ConstructionWeeklyIntegrationTests.cs

임금·조달·시공의 주간 실행과 대기열 UI

[대분류](../../../%EC%8A%A4%ED%81%AC%EB%A6%BD%ED%8A%B8%20%EB%8C%80%EB%B6%84%EB%A5%98.md) · [원본 C#](../../../../Assets/Tests/EditMode/ConstructionWeeklyIntegrationTests.cs) · [관련 기능](../../../EditMode%20%ED%85%8C%EC%8A%A4%ED%8A%B8%20%C2%B7%20%EA%B1%B4%EC%84%A4%EA%B3%BC%20%EC%A0%80%EC%9E%A5.md)

## 클래스와 형식

[[#ConstructionWeeklyIntegrationTests]] · [[#ConstructionWeeklyIntegrationTests.Context]]

## ConstructionWeeklyIntegrationTests

| 함수 | 접근 |
| --- | --- |
| [[#Setup]] | `public` |
| [[#Cleanup]] | `public` |
| [[#ProductionThenAuctionThenPaidWork_ConservesEveryCashFlow]] | `public` |
| [[#ActiveProjects_DeduplicatesSourcesAndOnlyPaidCompaniesProgress]] | `public` |
| [[#FailedPayroll_DoesNotUseLegacyOrRetainedWorkersEvenAfterProcurement]] | `public` |
| [[#FailedProcurement_ReportsWaitingButPaidWorkCanConsumePreviouslyAcquiredMaterials]] | `public` |
| [[#RequestedAndIsolatedProjects_UseTheirCurrentMarketAndAreNotLost]] | `public` |
| [[#MaterialFreeContract_WithNoMarketStillUsesPaidLabor]] | `public` |
| [[#SharedCoordinator_ProcuresBeforePaidCompanyProgress]] | `public` |
| [[#ContractAtMaterialLimit_YieldsSlotAndResumesWithPriorPayments]] | `public` |
| [[#StatusText_SeparatesContractEconomicsAndUnknownPricesFromZero]] | `public` |
| [[#QueuePrefab_CompactSummaryFitsExistingCellAndTooltipWrapsLongEconomics]] | `public` |
| [[#AssertSummaryFits]] | `private` |
| [[#AssertGlyphs]] | `private` |

### Setup

Setup 테스트 보조 작업을 처리한다.

- **입력** 없음
- **출력** 없음

### Cleanup

Cleanup 테스트 보조 작업을 처리한다.

- **입력** 없음
- **출력** 없음

### ProductionThenAuctionThenPaidWork_ConservesEveryCashFlow

Conserves Every Cash Flow 동작을 검증한다.

- **입력** 없음
- **출력** 반환값 없음. NUnit이 단언 성공 여부를 기록

### ActiveProjects_DeduplicatesSourcesAndOnlyPaidCompaniesProgress

Deduplicates Sources And Only Paid Companies Progress 동작을 검증한다.

- **입력** 없음
- **출력** 반환값 없음. NUnit이 단언 성공 여부를 기록

### FailedPayroll_DoesNotUseLegacyOrRetainedWorkersEvenAfterProcurement

Does Not Use Legacy Or Retained Workers Even After Procurement 동작을 검증한다.

- **입력** 없음
- **출력** 반환값 없음. NUnit이 단언 성공 여부를 기록

### FailedProcurement_ReportsWaitingButPaidWorkCanConsumePreviouslyAcquiredMaterials

Reports Waiting But Paid Work Can Consume Previously Acquired Materials 동작을 검증한다.

- **입력** 없음
- **출력** 반환값 없음. NUnit이 단언 성공 여부를 기록

### RequestedAndIsolatedProjects_UseTheirCurrentMarketAndAreNotLost

Use Their Current Market And Are Not Lost 동작을 검증한다.

- **입력** 없음
- **출력** 반환값 없음. NUnit이 단언 성공 여부를 기록

### MaterialFreeContract_WithNoMarketStillUsesPaidLabor

With No Market Still Uses Paid Labor 동작을 검증한다.

- **입력** 없음
- **출력** 반환값 없음. NUnit이 단언 성공 여부를 기록

### SharedCoordinator_ProcuresBeforePaidCompanyProgress

Procures Before Paid Company Progress 동작을 검증한다.

- **입력** 없음
- **출력** 반환값 없음. NUnit이 단언 성공 여부를 기록

### ContractAtMaterialLimit_YieldsSlotAndResumesWithPriorPayments

Yields Slot And Resumes With Prior Payments 동작을 검증한다.

- **입력** 없음
- **출력** 반환값 없음. NUnit이 단언 성공 여부를 기록

### StatusText_SeparatesContractEconomicsAndUnknownPricesFromZero

Separates Contract Economics And Unknown Prices From Zero 동작을 검증한다.

- **입력** 없음
- **출력** 반환값 없음. NUnit이 단언 성공 여부를 기록

### QueuePrefab_CompactSummaryFitsExistingCellAndTooltipWrapsLongEconomics

Compact Summary Fits Existing Cell And Tooltip Wraps Long Economics 동작을 검증한다.

- **입력** 없음
- **출력** 반환값 없음. NUnit이 단언 성공 여부를 기록

### AssertSummaryFits

Summary Fits 기대 조건 검사

- **입력**
  - `Component queue` — 검증용 프리팹에서 대기열 항목을 표시하는 컴포넌트
  - `Component count` — 입력 데이터 수 또는 검사할 UI 수량 표시 컴포넌트
  - `object project` — 주문을 준비 중인 건설 프로젝트
  - `Rect rect` — 프리팹 배치나 출력 크기를 비교할 사각형
- **출력** 없음

### AssertGlyphs

Glyphs 기대 조건 검사

- **입력** `Component text` — 텍스트 UI 객체 또는 화면에 표시할 문자열 · `string message` — 예외·툴팁·대화창에 전달할 문구
- **출력** 없음

## ConstructionWeeklyIntegrationTests.Context

| 함수 | 접근 |
| --- | --- |
| [[#Context (생성자)]] | `public` |
| [[#Place]] | `public` |
| [[#BeginWeek]] | `public` |
| [[#Supply]] | `public` |
| [[#Amount]] | `public` |
| [[#Text]] | `public` |
| [[#Payroll]] | `public` |
| [[#ActiveProjects]] | `public` |
| [[#Procure]] | `public` |
| [[#ProcessMarket]] | `public` |
| [[#Progress]] | `public` |
| [[#Audit]] | `public` |

### Context (생성자)

비교나 실행에 쓸 테스트 데이터를 초기화한다.

- **입력** 없음
- **출력** 생성한 `Context` 인스턴스

### Place

Place 조건을 검사한다.

- **입력** `int index` — 목록이나 배열에서 읽거나 변경할 위치
- **출력** `object` — 발주 경로를 호출해 받은 테스트 계약

### BeginWeek

`Call<object>(Product, "BeginWeek")` 값을 반환한다.

- **입력** 없음
- **출력** 없음

### Supply

`Call<object>(Product, "AddSupply", Seller, quantity)` 값을 반환한다.

- **입력** `int quantity` — 주문·출고·추가할 상품 수량
- **출력** 없음

### Amount

Amount 테스트 보조 작업을 처리한다.

- **입력** `object project` — 주문을 준비 중인 건설 프로젝트
- **출력** `long` — 해당 계약 자재 장부에서 읽은 품목 수량

### Text

Text 테스트 보조 작업을 처리한다.

- **입력** `object project` — 주문을 준비 중인 건설 프로젝트
- **출력** `string` — 공사 상태와 진행 정보를 포맷한 툴팁 문자열

### Payroll

Payroll 테스트 보조 작업을 처리한다.

- **입력** `long week` — 임금 또는 시장 처리를 식별하는 주간 번호
- **출력** 없음

### ActiveProjects

Active Projects 조건을 검사한다.

- **입력** 없음
- **출력** `object[]` — 아직 활성인 시나리오 계약 배열

### Procure

Procure 테스트 보조 작업을 처리한다.

- **입력** 없음
- **출력** 없음

### ProcessMarket

Process Market 테스트 보조 작업을 처리한다.

- **입력** 없음
- **출력** `object` — 시장 주간 처리의 시장별 성공·실패와 주문 통계 보고서

### Progress

Progress 조건을 검사한다.

- **입력** `double hours` — 계약에 적용할 테스트 공수
- **출력** 없음

### Audit

Audit 조건을 검사한다.

- **입력** 없음
- **출력** 없음
