# ConstructionMandate.cs

발주자·부지·예치금·회사와 계약의 공정 및 자재 상태를 보관한다.

[대분류](../../../%EC%8A%A4%ED%81%AC%EB%A6%BD%ED%8A%B8%20%EB%8C%80%EB%B6%84%EB%A5%98.md) · [원본 C#](../../../../Assets/Scripts/Class/ConstructionMandate.cs) · [관련 기능](../../../%EA%B1%B4%EC%84%A4%20%EC%9C%84%EC%9E%84%20%EC%8B%9C%EC%8A%A4%ED%85%9C%20%EC%84%A4%EA%B3%84.md)

## 클래스와 형식

[[#ConstructionMandateStatus (열거형)]] · [[#IBuildingInvestor (인터페이스)]] · [[#ConstructionMandate]]

## ConstructionMandateStatus (열거형)

값 `Requested`, `Assigned`, `InProgress`, `Completed`, `Cancelled`

## IBuildingInvestor (인터페이스)

발주에 사용할 투자 계좌와 발주자 참조를 제공한다.

## ConstructionMandate

| 함수 | 접근 |
| --- | --- |
| [[#ConstructionMandate (investor, buildingType, targetProvince, requiredManhours)]] | `public` |
| [[#ConstructionMandate (investor, buildingType, targetProvince, requiredManhours, escrowAccount, investedCapital)]] | `public` |
| [[#ConstructionMandate (investor, buildingType, targetProvince, requiredManhours, escrowAccount, investedCapital, validatedRecipe)]] | `internal` |
| [[#TryAssign]] | `public` |
| [[#TryReleaseForMaterials]] | `internal` |
| [[#ApplyManhours]] | `public` |
| [[#TryPrepareMaterialAcquisition]] | `internal` |
| [[#GetAccessibleProducts]] | `internal` |
| [[#CommitMaterialAcquisition]] | `internal` |
| [[#TryCommitMaterialAcquisition]] | `internal` |
| [[#Cancel]] | `public` |
| [[#TryPrepareMaterialReturns]] | `private` |
| [[#TryValidateActiveMigrationAccounts]] | `internal` |
| [[#GetActiveEscrowAccountsFor]] | `internal` |
| [[#TrySettleProgress]] | `private` |
| [[#TryUnregisterTerminalEscrow]] | `private` |
| [[#TrackActiveMandate]] | `private` |
| [[#UntrackActiveMandate]] | `private` |

### ConstructionMandate (investor, buildingType, targetProvince, requiredManhours)

회사 배정을 기다리는 기본 계약을 생성한다.

- **입력**
  - `IBuildingInvestor investor` — 발주 비용을 부담하며 완공 후 소유권을 받는 주체
  - `BuildingType buildingType` — 생성·조회·발주할 건물 유형 정의
  - `Province targetProvince` — 공사의 부지 또는 작업 대상 지역
  - `double requiredManhours` — 완공에 필요한 총 공수
- **출력** 생성한 `ConstructionMandate` 인스턴스

### ConstructionMandate (investor, buildingType, targetProvince, requiredManhours, escrowAccount, investedCapital)

예치 계좌와 투자금이 있는 계약을 생성한다.

- **입력**
  - `IBuildingInvestor investor` — 발주 비용을 부담하며 완공 후 소유권을 받는 주체
  - `BuildingType buildingType` — 생성·조회·발주할 건물 유형 정의
  - `Province targetProvince` — 공사의 부지 또는 작업 대상 지역
  - `double requiredManhours` — 완공에 필요한 총 공수
  - `MoneyAccount escrowAccount` — 계약에 연결할 예치 계좌
  - `long investedCapital` — 계약에 예치된 초기 투자금
- **출력** 생성한 `ConstructionMandate` 인스턴스

### ConstructionMandate (investor, buildingType, targetProvince, requiredManhours, escrowAccount, investedCapital, validatedRecipe)

검증된 레시피와 자재 조건을 스냅샷으로 보관하고 활성 계약을 등록한다.

- **입력**
  - `IBuildingInvestor investor` — 발주 비용을 부담하며 완공 후 소유권을 받는 주체
  - `BuildingType buildingType` — 생성·조회·발주할 건물 유형 정의
  - `Province targetProvince` — 공사의 부지 또는 작업 대상 지역
  - `double requiredManhours` — 완공에 필요한 총 공수
  - `MoneyAccount escrowAccount` — 계약에 연결할 예치 계좌
  - `long investedCapital` — 계약에 예치된 초기 투자금
  - `BuildingRecipe validatedRecipe` — 발주 전에 검증을 마친 건설 레시피
- **출력** 생성한 `ConstructionMandate` 인스턴스

### TryAssign

대기 계약을 건설사와 연결하고 상태를 갱신한다.

- **입력** `ConstructionCompanyBuilding company` — 계약을 배정 또는 해제할 건설회사
- **출력** `bool` — 개요의 작업이나 검사에 성공하면 `true`, 아니면 `false`

### TryReleaseForMaterials

자재로 진전할 수 없는 계약을 배정 대기로 돌린다.

- **입력** `ConstructionCompanyBuilding company` — 계약을 배정 또는 해제할 건설회사
- **출력** `bool` — 개요의 작업이나 검사에 성공하면 `true`, 아니면 `false`

### ApplyManhours

착공 기준과 자재별 공정 상한을 반영해 실제 소모할 공수를 계산한다. 지급과 완공 처리가 성공한 뒤 공수·자재 소비를 갱신한다.

- **입력** `double availableManhours` — 이번 주 회사의 남은 공수. 양수만 시공에 쓴다.
- **출력** `double` — 이번 처리에서 실제 소모한 공수. 시공·정산할 수 없으면 0

### TryPrepareMaterialAcquisition

활성 계약의 자재 수령과 지출을 준비한다.

- **입력** `IReadOnlyDictionary<string, long> quantities` — 품목 또는 주문별 반영 대상 수량 · `long spending` — 자재 구매로 지출했거나 지출할 금액
- **출력** `bool` — 개요의 작업이나 검사에 성공하면 `true`, 아니면 `false` · `out ConstructionMaterials.Acquisition acquisition` — 품목별 확보량과 지출을 확정할 자재 수령 계획

### GetAccessibleProducts

부지가 접근할 수 있는 시장의 상품 사전을 찾는다.

- **입력** 없음
- **출력** `Dictionary<string, ProductState>` — 부지에서 접근 가능한 상품명→상태 사전. 시장을 찾지 못하면 `null`

### CommitMaterialAcquisition

준비된 자재 수령을 확정한다.

- **입력** `ConstructionMaterials.Acquisition acquisition` — 품목별 확보량과 지출을 확정할 자재 수령 계획
- **출력** 없음

### TryCommitMaterialAcquisition

활성 계약에서 현재의 자재 수령 계획을 확정한다.

- **입력** `ConstructionMaterials.Acquisition acquisition` — 품목별 확보량과 지출을 확정할 자재 수령 계획
- **출력** `bool` — 개요의 작업이나 검사에 성공하면 `true`, 아니면 `false`

### Cancel

돌려줄 미사용 자재의 수령 시장을 사전 검증한다. 미지급 예치금을 환불하고 판매 재고로 되돌릴 수 있을 때 계약을 종료한다.

- **입력** 없음
- **출력** `bool` — 예치금 환불과 미사용 자재 반환이 가능해 계약을 종료했으면 `true`.

### TryPrepareMaterialReturns

반환할 자재를 받을 상품과 원장 계좌를 검증한다.

- **입력** `MoneyLedger ledger` — 해당 계좌와 거래를 소유하는 통화 원장 · `MoneyAccount investorAccount` — 발주자의 이체 또는 반환에 사용할 계좌
- **출력** `bool` — 개요의 작업이나 검사에 성공하면 `true`, 아니면 `false` · `out Dictionary<ProductState, int> returns` — 구매 후 쓰지 않은 자재를 반환할 상품 상태별 수량

### TryValidateActiveMigrationAccounts

지역 통화 이전에 필요한 계약·예치 계좌 참조를 검증한다.

- **입력** `Province province` — 처리·표시할 지역 참조 또는 이름 · `MoneyLedger ledger` — 해당 계좌와 거래를 소유하는 통화 원장 · `HashSet<MoneyAccount> actors` — 소유권과 중복을 검사할 경제 주체의 계좌 집합
- **출력** `bool` — 개요의 작업이나 검사에 성공하면 `true`, 아니면 `false` · `out string error` — 검증이나 정산에 실패한 구체적인 사유

### GetActiveEscrowAccountsFor

지역의 활성 계약에 연결된 예치 계좌를 열거한다.

- **입력** `Province province` — 처리·표시할 지역 참조 또는 이름
- **출력** `IEnumerable<MoneyAccount>` — 해당 부지에서 아직 활성인 계약의 예치 계좌 열거

### TrySettleProgress

회사 공사대금과 완공 건물의 운영자금을 일괄 이체한다.

- **입력** `long payment` — 현 공정에 따라 회사에 지급할 대금 · `bool completing` — 이번 지급으로 계약이 완공되는지 여부 · `Building building` — 처리 대상 지역 건물
- **출력** `bool` — 개요의 작업이나 검사에 성공하면 `true`, 아니면 `false`

### TryUnregisterTerminalEscrow

잔액이 비어 있는 종료 계약의 예치 계좌를 해제한다.

- **입력** 없음
- **출력** `bool` — 개요의 작업이나 검사에 성공하면 `true`, 아니면 `false`

### TrackActiveMandate

부지별 활성 계약 목록에 계약을 추가한다.

- **입력** `ConstructionMandate mandate` — 발주 또는 진행 중인 건설 계약
- **출력** 없음

### UntrackActiveMandate

부지별 활성 계약 목록에서 계약을 제거한다.

- **입력** `ConstructionMandate mandate` — 발주 또는 진행 중인 건설 계약
- **출력** 없음
