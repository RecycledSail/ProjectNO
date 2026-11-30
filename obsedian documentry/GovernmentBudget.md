# GovernmentBudget

국가별 발행과 예산 배분, GDP, 물가지수 이력을 관리한다.

## 주간 동작

- GDP는 국가 시장의 새 공급량을 관측가격으로 평가하며 최근 네 주 이동평균을 보관한다. 물가지수도 이번 주 청산가격을 사용한다. 체결이 없는 상품은 이번 주 시작 가격을 사용한다.
- 국가는 GDP 기반 발행액을 국고에 더하고 연구·군사·산업·부동산에 정책 자금을 배분한다. 발행과 이체가 검증을 통과하면 시행한다.
- 산업 지원금은 건물 계좌로 들어가 이후 임금과 구매의 재원이 된다. 주간 임금은 [[민족집단 고용과 임금]]에서 다룬다. 재정 화면의 슬라이더와 산업별 입력에서 정책을 조정한다.

## 스크립트 개요

| 스크립트 | 역할 |
| --- | --- |
| [GovernmentBudget.cs](../Assets/Scripts/Class/GovernmentBudget.cs) | 국고의 발행과 정책 배분, 물가지수와 인플레이션을 관리한다. |
| [EconomicEngine.Nation.cs](../Assets/Scripts/Class/EconomicEngine.Nation.cs) | 주간 시장 관측가격으로 국가 생산가치를 집계한다. |

## 함수 표

| 스크립트 | 함수 목록 | 선언 수 |
| --- | --- | ---: |
| `GovernmentBudget` | [[#GovernmentBudget]] | 16 |
| `EconomicEngine.Nation` | [[#EconomicEngine.Nation]] | 2 |

## 함수별 개요

입력은 선언된 매개변수다. `out`은 출력에, `ref`는 양쪽에 표시한다. `—`는 해당 항목이 없음을 뜻한다.

### GovernmentBudget

| 함수 | 개요 | 입력 | 출력 |
| --- | --- | --- | --- |
| `PolicyAllocation.IndustryTotal` | 산업 지원 예산의 합을 구한다. | — | `long` |
| `GovernmentBudget` | `GovernmentBudget` 초기화 | `NationMarket market`, `Nation nation` | `GovernmentBudget` 인스턴스 |
| `GovernmentBudget.PrintMoney` | GDP 기반 발행액과 정책 계획을 검증해 지급한다. | — | `bool` |
| `GovernmentBudget.UpdateInflation` | 시장 관측가격으로 물가지수 이력과 인플레이션을 갱신한다. | — | — |
| `GovernmentBudget.GetInflationStatus` | 현재 인플레이션 상태의 표시 문자열을 반환한다. | — | `string` |
| `GovernmentBudget.SetIndustrySubsidyTotal` | 지정 총액이 되도록 산업별 지원액을 조정한다. | `long totalAmount` | — |
| `GovernmentBudget.TryBuildPolicyApplicationPlan` | 연구·군사·부동산·산업 지원 및 효과를 계획한다. | — | `bool`, `out PolicyApplicationPlan plan` |
| `GovernmentBudget.BuildMilitaryWeights` | 연대의 병력으로 배분 가중치를 만든다. | — | `Dictionary<ProvinceEthnicPop, long>` |
| `GovernmentBudget.BuildIndustryWeights` | 해당 산업 건물로의 지원금 배분 가중치를 만든다. | `string typeName` | `Dictionary<Building, long>` |
| `GovernmentBudget.BuildRealEstateWeights` | 지역 주민에게 부동산 예산을 나눌 가중치를 계산한다. | — | `Dictionary<ProvinceEthnicPop, long>` |
| `GovernmentBudget.PlanDistribution<T>` | 가중치로 예산을 배분하고 출금·입금 항목을 준비한다. | `long amount`, `IReadOnlyDictionary<T, long> candidateWeights`, `Func<T, MoneyAccount> accountSelector`, `Func<T, string> stableKey`, `string reason`, `List<MoneyTransferBatch> batches` | `Dictionary<T, long>` |
| `GovernmentBudget.ValidateMonetaryPlan` | 발행과 배분이 원장과 금액 범위 조건을 만족하는지 검사한다. | `MoneyLedger ledger`, `long issueAmount`, `IReadOnlyList<MoneyTransferBatch> batches` | `Dictionary<MoneyAccount, long>` |
| `GovernmentBudget.PlanWorkerEffects` | 산업 지원 시 고용 장부 초기화 전 건물의 인원 변화만 계획한다. | `IEnumerable<Building> fundedBuildings`, `IReadOnlyDictionary<MoneyAccount, long> aggregateDeltas` | `Dictionary<Building, long>` |
| `GovernmentBudget.PlanLivingStandardEffects` | 주민별 부동산 지원의 생활수준 효과를 준비한다. | `long realEstateAmount`, `IReadOnlyDictionary<ProvinceEthnicPop, long> allocations` | `Dictionary<ProvinceEthnicPop, double>` |
| `GovernmentBudget.CalculatePriceIndex` | 시장의 공급량과 관측가격으로 가격지수를 계산한다. | — | `float` |
| `PolicyApplicationPlan` | `PolicyApplicationPlan` 초기화 | `PolicyAllocation policyRecord`, `long issueAmount`, `long nextResearchFund`, `IReadOnlyList<MoneyTransferBatch> transferBatches`, `IReadOnlyDictionary<Building, long> nextWorkerCounts`, `IReadOnlyDictionary<ProvinceEthnicPop, double> nextLivingStandards` | `PolicyApplicationPlan` 인스턴스 |

### EconomicEngine.Nation

| 함수 | 개요 | 입력 | 출력 |
| --- | --- | --- | --- |
| `CalculateGDP` | 국가 시장 상품의 이번 주 새 공급량을 관측가격으로 평가해 합산한다. | `Nation nation` | `long` |
| `UpdateGDPWeekly` | 국가별 GDP와 최근 4주 이력, 이동평균을 갱신한다. | `IEnumerable<Nation> nations` | — |
