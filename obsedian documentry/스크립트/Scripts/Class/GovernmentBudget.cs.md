# GovernmentBudget.cs

국고의 발행과 정책 배분, 물가지수와 인플레이션을 관리한다.

[대분류](../../../%EC%8A%A4%ED%81%AC%EB%A6%BD%ED%8A%B8%20%EB%8C%80%EB%B6%84%EB%A5%98.md) · [원본 C#](../../../../Assets/Scripts/Class/GovernmentBudget.cs) · [관련 기능](../../../GovernmentBudget.md)

## 클래스와 형식

[[#PolicyAllocation]] · [[#GovernmentBudget]] · [[#GovernmentBudget.PolicyApplicationPlan]]

## PolicyAllocation

| 함수 | 접근 |
| --- | --- |
| [[#IndustryTotal]] | `public` |

### IndustryTotal

산업 지원 예산의 합을 구한다.

- **입력** 없음
- **출력** `long` — 현재 산업별 지원 예산의 합계

## GovernmentBudget

| 함수 | 접근 |
| --- | --- |
| [[#GovernmentBudget (생성자)]] | `public` |
| [[#PrintMoney]] | `public` |
| [[#UpdateInflation]] | `public` |
| [[#GetInflationStatus]] | `public` |
| [[#SetIndustrySubsidyTotal]] | `public` |
| [[#TryBuildPolicyApplicationPlan]] | `private` |
| [[#BuildMilitaryWeights]] | `private` |
| [[#BuildIndustryWeights]] | `private` |
| [[#BuildRealEstateWeights]] | `private` |
| [[#PlanDistribution]] | `private` |
| [[#ValidateMonetaryPlan]] | `private` |
| [[#PlanWorkerEffects]] | `private` |
| [[#PlanLivingStandardEffects]] | `private` |
| [[#CalculatePriceIndex]] | `private` |

### GovernmentBudget (생성자)

입력값으로 인스턴스의 시작 상태를 설정한다.

- **입력** `NationMarket market` — 상품을 담는 시장 객체 또는 상품 상태 사전 · `Nation nation` — 조회·갱신·설정할 대상 국가
- **출력** 생성한 `GovernmentBudget` 인스턴스

### PrintMoney

발행과 이체가 모두 검증돼야 정책을 반영한다. 성공 후 연구·생활수준 등의 계산 결과를 적용하고 소비한 정책 배분 기록을 초기화한다.

- **입력** 없음
- **출력** `bool` — 발행·이체와 후속 정책 효과를 적용했으면 `true`. 계획 또는 원장이 거부하면 `false`.

### UpdateInflation

시장 관측가격으로 물가지수 이력과 인플레이션을 갱신한다.

- **입력** 없음
- **출력** 없음

### GetInflationStatus

현재 인플레이션 상태의 표시 문자열을 반환한다.

- **입력** 없음
- **출력** `string` — 물가 수준을 UI에 표시할 영문 상태

### SetIndustrySubsidyTotal

지정 총액이 되도록 산업별 지원액을 조정한다.

- **입력** `long totalAmount` — 산업 지원 등에 배정할 전체 금액
- **출력** 없음

### TryBuildPolicyApplicationPlan

연구·군사·부동산·산업 지원 및 효과를 계획한다.

- **입력** 없음
- **출력** `bool` — 개요의 작업이나 검사에 성공하면 `true`, 아니면 `false` · `out PolicyApplicationPlan plan` — 발행과 예산 이체·정책 효과를 계산한 계획

### BuildMilitaryWeights

연대의 병력으로 배분 가중치를 만든다.

- **입력** 없음
- **출력** `Dictionary<ProvinceEthnicPop, long>` — 임금을 나눌 민족집단별 가중치

### BuildIndustryWeights

해당 산업 건물로의 지원금 배분 가중치를 만든다.

- **입력** `string typeName` — 건물이나 리플렉션 대상 형식의 이름
- **출력** `Dictionary<Building, long>` — 지원금을 나눌 건물별 가중치

### BuildRealEstateWeights

지역 주민에게 부동산 예산을 나눌 가중치를 계산한다.

- **입력** 없음
- **출력** `Dictionary<ProvinceEthnicPop, long>` — 부동산 예산을 나눌 민족집단별 가중치

### PlanDistribution

가중치로 예산을 배분하고 출금·입금 항목을 준비한다.

- **입력**
  - `T` — 호출자가 지정하는 제네릭 형식
  - `long amount` — 이체·구매·표시할 금액 또는 수량
  - `IReadOnlyDictionary<T, long> candidateWeights` — 지급 가능 여부를 평가할 항목별 가중치
  - `Func<T, MoneyAccount> accountSelector` — 배분 항목에서 수령 계좌를 고르는 함수
  - `Func<T, string> stableKey` — 동률 시 배정 순서를 정하는 키 또는 키 생성 함수
  - `string reason` — 원장 또는 진단 로그에 붙일 처리 이유
  - `List<MoneyTransferBatch> batches` — 이유와 계좌 증감 항목을 담은 이체 묶음
- **출력** `Dictionary<T, long>` — 각 정책 수령자가 받는 배분 금액

### ValidateMonetaryPlan

발행과 배분이 원장과 금액 범위 조건을 만족하는지 검사한다.

- **입력** `MoneyLedger ledger` — 해당 계좌와 거래를 소유하는 통화 원장 · `long issueAmount` — 국고에 새로 발행할 금액 · `IReadOnlyList<MoneyTransferBatch> batches` — 이유와 계좌 증감 항목을 담은 이체 묶음
- **출력** `Dictionary<MoneyAccount, long>` — 원장에 적용하기 전에 검증한 계좌별 순증감 사전

### PlanWorkerEffects

산업 지원 시 고용 장부 초기화 전 건물의 인원 변화만 계획한다.

- **입력** `IEnumerable<Building> fundedBuildings` — 정책 지급 대상 건물 · `IReadOnlyDictionary<MoneyAccount, long> aggregateDeltas` — 예정된 모든 거래의 계좌별 순증감
- **출력** `Dictionary<Building, long>` — 정책 적용 후 건물별로 예상한 고용 인원

### PlanLivingStandardEffects

주민별 부동산 지원의 생활수준 효과를 준비한다.

- **입력** `long realEstateAmount` — 주민에게 배분할 부동산 정책 예산 · `IReadOnlyDictionary<ProvinceEthnicPop, long> allocations` — 집단별 정책 배정 금액
- **출력** `Dictionary<ProvinceEthnicPop, double>` — 정책 적용 후 주민별로 예상한 생활수준

### CalculatePriceIndex

이번 주 신규 공급량과 실제 체결량의 합을 가중치로 사용한다. 유효 가중치가 없으면 기본값을 반환한다.

- **입력** 없음
- **출력** `float` — 수급량을 가중치로 계산한 관측가격 평균. 대상이 없으면 1

## GovernmentBudget.PolicyApplicationPlan

| 함수 | 접근 |
| --- | --- |
| [[#PolicyApplicationPlan (생성자)]] | `public` |

### PolicyApplicationPlan (생성자)

입력값으로 인스턴스의 시작 상태를 설정한다.

- **입력**
  - `PolicyAllocation policyRecord` — 계획을 작성할 때 사용한 현재 예산 정책
  - `long issueAmount` — 국고에 새로 발행할 금액
  - `long nextResearchFund` — 정책 적용 뒤의 연구 투자 누계
  - `IReadOnlyList<MoneyTransferBatch> transferBatches` — 발행과 함께 적용할 정책 이체 묶음 목록
  - `IReadOnlyDictionary<Building, long> nextWorkerCounts` — 정책 적용 뒤 건물별 인원수
  - `IReadOnlyDictionary<ProvinceEthnicPop, double> nextLivingStandards` — 정책 적용 뒤 주민별 생활수준
- **출력** 생성한 `PolicyApplicationPlan` 인스턴스
