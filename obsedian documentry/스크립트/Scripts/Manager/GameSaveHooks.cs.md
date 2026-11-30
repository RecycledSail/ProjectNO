# GameSaveHooks.cs

경제·고용·건설·군사 모델에 저장 상태 캡처와 복원 메서드를 추가한다.

[대분류](../../../%EC%8A%A4%ED%81%AC%EB%A6%BD%ED%8A%B8%20%EB%8C%80%EB%B6%84%EB%A5%98.md) · [원본 C#](../../../../Assets/Scripts/Manager/GameSaveHooks.cs) · [관련 기능](../../../SaveManager.md)

## 클래스와 형식

[[#MoneyLedger]] · [[#Building]] · [[#GovernmentBudget]] · [[#ProvinceEmployment]] · [[#ConstructionMaterials]] · [[#ConstructionMandate]] · [[#ConstructionCompanyBuilding]] · [[#Nation]] · [[#Regiment]] · [[#BattleManager]] · [[#GameManager]]

## MoneyLedger

| 함수 | 접근 |
| --- | --- |
| [[#RestoreStatistics]] | `internal` |

### RestoreStatistics

원장의 거래 이력과 세금 통계를 검증해 복원한다.

- **입력** `LedgerData data` — 복원할 세율·거래 이력·통화량을 담은 원장 저장 DTO
- **출력** 없음

## Building

지역 일반 건물의 유형·레벨·계좌·고용 상태를 보관한다.

| 함수 | 접근 |
| --- | --- |
| [[#CaptureInputInventory]] | `internal` |

### CaptureInputInventory

건물 투입재를 저장용 수량 목록으로 변환한다.

- **입력** 없음
- **출력** `List<AmountData>` — 직렬화할 투입재 이름·수량 목록

## GovernmentBudget

| 함수 | 접근 |
| --- | --- |
| [[#CaptureBudget]] | `internal` |
| [[#RestoreBudget]] | `internal` |

### CaptureBudget

정책과 물가지수 이력을 저장 데이터로 만든다.

- **입력** 없음
- **출력** `BudgetData` — 정책 배분과 물가 이력의 저장 DTO

### RestoreBudget

정책과 물가지수 이력을 검증해 복원한다.

- **입력** `BudgetData data` — 복원할 정부 정책 배정과 물가 이력
- **출력** 없음

## ProvinceEmployment

| 함수 | 접근 |
| --- | --- |
| [[#CaptureEmployment]] | `internal` |
| [[#RestoreEmployment]] | `internal` |

### CaptureEmployment

건물·민족집단별 배정 인원을 저장 목록으로 만든다.

- **입력** 없음
- **출력** `List<EmploymentData>` — 각 건물과 주민 ID별 고용 인원의 저장 목록

### RestoreEmployment

저장 고용을 현재 지역의 건물·민족집단에 연결하고 검증한다.

- **입력** `Province province` — 처리·표시할 지역 참조 또는 이름 · `ProvinceData data` — 고용 배정과 지역 실행 상태가 든 저장 데이터 · `long week` — 임금 또는 시장 처리를 식별하는 주간 번호
- **출력** 없음

## ConstructionMaterials

| 함수 | 접근 |
| --- | --- |
| [[#ConstructionMaterials (생성자)]] | `internal` |

### ConstructionMaterials (생성자)

계약의 착공 조건과 필요·확보·소비량을 저장 데이터에서 복원한다.

- **입력** `MandateData data` — 복원할 공사 진행·자재·대금 기록
- **출력** 생성한 `ConstructionMaterials` 인스턴스

## ConstructionMandate

| 함수 | 접근 |
| --- | --- |
| [[#CaptureMandate]] | `internal` |
| [[#ConstructionMandate (생성자)]] | `internal` |
| [[#ResetTracking]] | `internal` |

### CaptureMandate

계약의 계좌·회사 참조와 공정·자재 상태를 저장한다.

- **입력** 없음
- **출력** `MandateData` — 공사 계약의 진행·예치·자재·회사 정보 DTO

### ConstructionMandate (생성자)

계약의 상태·진행·자재 및 관련 객체를 저장 데이터에서 복원한다.

- **입력**
  - `MandateData data` — 복원할 공사 진행·자재·대금 기록
  - `IBuildingInvestor investor` — 발주 비용을 부담하며 완공 후 소유권을 받는 주체
  - `BuildingType type` — 분류값 또는 재생성할 모델의 정의
  - `Province province` — 처리·표시할 지역 참조 또는 이름
  - `MoneyAccount escrow` — 계약의 공사비와 운영자금을 보관하는 예치 계좌
  - `ConstructionCompanyBuilding company` — 계약을 배정 또는 해제할 건설회사
- **출력** 생성한 `ConstructionMandate` 인스턴스

### ResetTracking

부지별 활성 계약 인덱스를 복원 계약 기준으로 다시 만든다.

- **입력** `IEnumerable<ConstructionMandate> mandates` — 처리할 계약 목록 또는 계약 ID별 조회 사전
- **출력** 없음

## ConstructionCompanyBuilding

| 함수 | 접근 |
| --- | --- |
| [[#CaptureSlots]] | `internal` |
| [[#RestoreSlots]] | `internal` |

### CaptureSlots

건설사 슬롯과 계약 ID를 저장 목록으로 만든다.

- **입력** 없음
- **출력** `List<CompanySlotData>` — 슬롯 번호와 배정 계약 ID를 담은 저장 목록

### RestoreSlots

슬롯과 계약 연결을 검증해 복원한다.

- **입력** `List<CompanySlotData> slots` — 저장된 슬롯 번호와 계약 ID의 대응 목록 · `Dictionary<string, ConstructionMandate> mandates` — 처리할 계약 목록 또는 계약 ID별 조회 사전
- **출력** 없음

## Nation

| 함수 | 접근 |
| --- | --- |
| [[#RestoreMandate]] | `internal` |

### RestoreMandate

복원한 계약을 국가에 등록한다.

- **입력** `ConstructionMandate mandate` — 발주 또는 진행 중인 건설 계약
- **출력** 없음

## Regiment

| 함수 | 접근 |
| --- | --- |
| [[#Regiment (생성자)]] | `internal` |

### Regiment (생성자)

저장된 위치·상태와 병종별 병력으로 연대를 복원한다.

- **입력** `Nation nation` — 조회·갱신·설정할 대상 국가 · `RegimentData data` — 복원할 연대의 ID·상태·분대 · `Province location` — 연대 위치나 오류 설명에 사용할 지역
- **출력** 생성한 `Regiment` 인스턴스

## BattleManager

| 함수 | 접근 |
| --- | --- |
| [[#RestoreBattles]] | `internal` |

### RestoreBattles

복원된 연대와 활성 전투를 관리자에 반영한다.

- **입력** `List<Regiment> restoredRegiments` — 저장에서 복원한 연대 목록 · `Dictionary<Province, Battle> battles` — 지역별로 복원된 활성 전투
- **출력** 없음

## GameManager

| 함수 | 접근 |
| --- | --- |
| [[#RestoreClock]] | `internal` |

### RestoreClock

날짜·정지·배속을 복원하고 연결 캐시를 비운다.

- **입력** `SaveDataFormat data` — 검증·복원할 세션 전체의 저장 DTO
- **출력** 없음
