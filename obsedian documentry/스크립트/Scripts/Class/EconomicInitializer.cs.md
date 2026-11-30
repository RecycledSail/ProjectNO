# EconomicInitializer.cs

새 게임의 계좌, 통화 원장, 건물 초기 자본을 검증하고 초기화한다.

[대분류](../../../%EC%8A%A4%ED%81%AC%EB%A6%BD%ED%8A%B8%20%EB%8C%80%EB%B6%84%EB%A5%98.md) · [원본 C#](../../../../Assets/Scripts/Class/EconomicInitializer.cs) · [관련 기능](../../../%ED%99%94%ED%8F%90%20%EC%88%9C%ED%99%98%20%EB%B0%8F%20%EA%B2%BD%EC%A0%9C%20%EC%8B%9C%EC%8A%A4%ED%85%9C%20%EA%B5%AC%ED%98%84%20%ED%98%84%ED%99%A9.md)

## 클래스와 형식

[[#EconomicInitializer]] · [[#EconomicInitializer.NationPlan]] · [[#EconomicInitializer.NeutralProvincePlan]] · [[#EconomicInitializer.BuildingCapitalization]]

## EconomicInitializer

| 함수 | 접근 |
| --- | --- |
| [[#Initialize]] | `public` |
| [[#ValidateAuthorityAssignments]] | `private` |
| [[#ValidateEconomicFields]] | `private` |
| [[#PreflightNation]] | `private` |
| [[#PreflightNeutralProvince]] | `private` |
| [[#PreflightAccountsAndCapitalization]] | `private` |
| [[#ValidateInitialAccounts]] | `private` |
| [[#AddInitialAccount]] | `private` |
| [[#PreflightBuilding]] | `private` |
| [[#ApplyNation]] | `private` |
| [[#ApplyNeutralProvince]] | `private` |
| [[#RegisterProvinceAccounts]] | `private` |
| [[#RegisterInitial]] | `private` |
| [[#ApplyCapitalizations]] | `private` |
| [[#CapitalizationFailure]] | `private` |
| [[#CapitalizationOverflow]] | `private` |
| [[#LocationSuffix]] | `private` |
| [[#VerifyAudit]] | `private` |

### Initialize

모든 국가·지역을 사전 검사한 뒤 원장과 경제 주체를 초기화한다.

- **입력** `IEnumerable<Nation> nations` — 일괄 처리 또는 초기화할 국가 목록 · `IEnumerable<Province> provinces` — 전체 또는 일괄 처리 대상 지역 목록
- **출력** 없음

### ValidateAuthorityAssignments

지역 소유권과 국가 지역 목록이 초기화 대상과 일치하는지 확인한다.

- **입력** `IReadOnlyCollection<Nation> nations` — 일괄 처리 또는 초기화할 국가 목록 · `IReadOnlyCollection<Province> provinces` — 전체 또는 일괄 처리 대상 지역 목록
- **출력** 없음

### ValidateEconomicFields

인구의 시작 자산·생활수준과 건물 초기 설정을 검사한다.

- **입력** `IEnumerable<Province> provinces` — 전체 또는 일괄 처리 대상 지역 목록
- **출력** 없음

### PreflightNation

국가 원장의 초기 계좌와 건물 자본을 검증해 준비한다.

- **입력** `Nation nation` — 조회·갱신·설정할 대상 국가 · `List<Province> provinces` — 전체 또는 일괄 처리 대상 지역 목록
- **출력** `NationPlan` — 검증을 통과한 국가 원장·초기 자본 설정 계획

### PreflightNeutralProvince

중립 지역의 금고·인구와 건물 초기화를 준비한다.

- **입력** `Province province` — 처리·표시할 지역 참조 또는 이름
- **출력** `NeutralProvincePlan` — 검증을 통과한 중립 지역 경제 설정 계획

### PreflightAccountsAndCapitalization

계좌 등록과 건물 자본 이체 계획을 함께 검사한다.

- **입력** `MoneyAccount treasury` — 국가 또는 지역 원장의 금고 계좌 · `List<Province> provinces` — 전체 또는 일괄 처리 대상 지역 목록 · `string ownerDescription` — 검증 오류에 표시할 계좌 소유 주체 설명
- **출력** `List<BuildingCapitalization>` — 건물별 시작 운영자금 지급 계획 목록

### ValidateInitialAccounts

초기 계좌의 식별자·잔액·원장 참조를 검사한다.

- **입력** `MoneyAccount treasury` — 국가 또는 지역 원장의 금고 계좌 · `List<Province> provinces` — 전체 또는 일괄 처리 대상 지역 목록 · `string ownerDescription` — 검증 오류에 표시할 계좌 소유 주체 설명
- **출력** 없음

### AddInitialAccount

초기 등록 목록에 계좌를 추가하며 중복을 검증한다.

- **입력**
  - `MoneyAccount account` — 등록·검사·조회할 화폐 계좌
  - `HashSet<MoneyAccount> accounts` — 비교하거나 등록할 계좌 목록
  - `ref long openingSupply` — 새로 등록할 원장의 초기 통화량
  - `string ownerDescription` — 검증 오류에 표시할 계좌 소유 주체 설명
- **출력** `ref long openingSupply` — 새로 등록할 원장의 초기 통화량의 호출 후 값

### PreflightBuilding

건물의 초기 운영자금과 소유권 조건을 확인한다.

- **입력** `Building building` — 처리 대상 지역 건물 · `Province province` — 처리·표시할 지역 참조 또는 이름 · `string ownerDescription` — 검증 오류에 표시할 계좌 소유 주체 설명
- **출력** `BuildingCapitalization` — 건물의 초기 운영자금 지급 계획

### ApplyNation

검증된 국가 원장과 자본 이체를 적용한다.

- **입력** `NationPlan plan` — 검증·적용할 청산·정책·초기화 계획
- **출력** 없음

### ApplyNeutralProvince

검증된 중립 지역 원장과 계좌를 설정한다.

- **입력** `NeutralProvincePlan plan` — 검증·적용할 청산·정책·초기화 계획
- **출력** 없음

### RegisterProvinceAccounts

주민과 건물 계좌를 지역의 활성 원장에 등록한다.

- **입력** `MoneyLedger ledger` — 해당 계좌와 거래를 소유하는 통화 원장 · `Province province` — 처리·표시할 지역 참조 또는 이름
- **출력** 없음

### RegisterInitial

오프닝 잔액이 있는 계좌를 초기 원장에 등록한다.

- **입력** `MoneyLedger ledger` — 해당 계좌와 거래를 소유하는 통화 원장 · `MoneyAccount account` — 등록·검사·조회할 화폐 계좌
- **출력** 없음

### ApplyCapitalizations

시작 건물의 운영자금을 이체하고 소유권을 연결한다.

- **입력** `MoneyLedger ledger` — 해당 계좌와 거래를 소유하는 통화 원장 · `MoneyAccount treasury` — 국가 또는 지역 원장의 금고 계좌 · `List<BuildingCapitalization> capitalizations` — 시작 건물별 운영자금 지급 계획 목록
- **출력** 없음

### CapitalizationFailure

초기 운영자금 설정 실패를 설명하는 예외를 만든다.

- **입력** `BuildingCapitalization capitalization` — 시작 건물에 운영자금을 지급할 계획 · `long required` — 계약이나 계산에 필요한 총량 · `long available` — 현재 배분하거나 구매에 사용할 수 있는 양
- **출력** `InvalidOperationException` — 초기 자본 처리 실패 설명을 담은 예외 객체

### CapitalizationOverflow

초기 운영자금 계산 범위 초과를 설명하는 예외를 만든다.

- **입력** `BuildingCapitalization capitalization` — 시작 건물에 운영자금을 지급할 계획
- **출력** `InvalidOperationException` — 초기 운영자금 계산 범위 초과를 설명하는 예외 객체

### LocationSuffix

오류에 붙일 지역 정보의 문자열을 만든다.

- **입력** `Province province` — 처리·표시할 지역 참조 또는 이름 · `string ownerDescription` — 검증 오류에 표시할 계좌 소유 주체 설명
- **출력** `string` — 오류 메시지에 붙일 선택적 지역 표시 문자열

### VerifyAudit

초기화 완료 후 원장의 총 잔액과 통화량을 검사한다.

- **입력** `MoneyLedger ledger` — 해당 계좌와 거래를 소유하는 통화 원장 · `string ownerDescription` — 검증 오류에 표시할 계좌 소유 주체 설명
- **출력** 없음

## EconomicInitializer.NationPlan

| 함수 | 접근 |
| --- | --- |
| [[#NationPlan (생성자)]] | `public` |

### NationPlan (생성자)

입력값으로 인스턴스의 시작 상태를 설정한다.

- **입력** `Nation nation` — 조회·갱신·설정할 대상 국가 · `List<Province> provinces` — 전체 또는 일괄 처리 대상 지역 목록 · `List<BuildingCapitalization> capitalizations` — 시작 건물별 운영자금 지급 계획 목록
- **출력** 생성한 `NationPlan` 인스턴스

## EconomicInitializer.NeutralProvincePlan

| 함수 | 접근 |
| --- | --- |
| [[#NeutralProvincePlan (생성자)]] | `public` |

### NeutralProvincePlan (생성자)

입력값으로 인스턴스의 시작 상태를 설정한다.

- **입력** `Province province` — 처리·표시할 지역 참조 또는 이름 · `MoneyAccount treasury` — 국가 또는 지역 원장의 금고 계좌 · `List<BuildingCapitalization> capitalizations` — 시작 건물별 운영자금 지급 계획 목록
- **출력** 생성한 `NeutralProvincePlan` 인스턴스

## EconomicInitializer.BuildingCapitalization

| 함수 | 접근 |
| --- | --- |
| [[#BuildingCapitalization (생성자)]] | `public` |

### BuildingCapitalization (생성자)

입력값으로 인스턴스의 시작 상태를 설정한다.

- **입력**
  - `Building building` — 처리 대상 지역 건물
  - `Province province` — 처리·표시할 지역 참조 또는 이름
  - `string ownerDescription` — 검증 오류에 표시할 계좌 소유 주체 설명
  - `long amount` — 이체·구매·표시할 금액 또는 수량
- **출력** 생성한 `BuildingCapitalization` 인스턴스
