# Nation

국가는 영토, 수도, 국고와 시장을 소유하고 군대·외교·연구·건설 계약을 관리한다. 국가 인구는 소속 지역의 인구 합계다.

## 동작 조건

- 새 게임의 소유 지역과 수도는 시나리오에서 읽는다. 일반 지역 추가는 자체 원장이 없는 무소속 지역을 받는다. 초기화된 중립 지역은 [[화폐 순환 및 경제 시스템 구현 현황|원장 이전]] API를 사용한다.
- 초기 외교 데이터로 국가별 동맹·적대를 연결한다. 연구는 노드와 연결 관계를 카탈로그에서 구성한다.
- 국가 발주 조건은 [[건설 위임 시스템 설계]], 재정과 생산가치는 [[GovernmentBudget]]에서 다룬다.

## 스크립트 개요

| 스크립트 | 역할 |
| --- | --- |
| [Nation.cs](../Assets/Scripts/Class/Nation.cs) | 국가의 영토·외교·군대·시장·재정·건설 발주를 관리한다. |
| [Diplomacy.cs](../Assets/Scripts/Class/Diplomacy.cs) | 양측 국가의 외교 관계와 활성 상태를 관리한다. |
| [Research.cs](../Assets/Scripts/Class/Research.cs) | 연구 노드의 분류와 선행·후속 연구 연결을 보관한다. |
| [Buff.cs](../Assets/Scripts/Class/Buff.cs) | 버프 ID와 이름, 기본 유형, 효과 강도를 보관한다. |

## 함수 표

| 스크립트 | 함수 목록 | 선언 수 |
| --- | --- | ---: |
| `Nation` | [[#Nation]] | 15 |
| `Diplomacy` | [[#Diplomacy]] | 5 |
| `Research` | [[#Research]] | 3 |
| `Buff` | [[#Buff]] | 1 |

## 함수별 개요

입력은 선언된 매개변수다. `out`은 출력에, `ref`는 양쪽에 표시한다. `—`는 해당 항목이 없음을 뜻한다.

### Nation

| 함수 | 개요 | 입력 | 출력 |
| --- | --- | --- | --- |
| `Nation` | `Nation` 초기화 | `int id`, `string name`, `List<ResearchNode> researches` | `Nation` 인스턴스 |
| `Nation` | `Nation` 초기화 | `int id`, `string name`, `List<ResearchNode> researches`, `long initialBalance` | `Nation` 인스턴스 |
| `HasProvinces` | 해당 지역을 국가가 보유했는지 확인한다. | `Province province` | `bool` |
| `CanAddProvince` | 지역이 국가에 합류할 수 있는 조건을 확인한다. | `Province province` | `bool` |
| `AddProvinces` | 자체 원장이 없는 무소속 지역을 국가 목록에 추가하고 소유권을 연결한다. | `Province province` | `bool` |
| `RemoveProvinces` | 지역을 국가와 분리하고 목록에서 제거한다. | `Province province` | `bool` |
| `AddRegiment` | 값이 있는 연대를 국가의 연대 목록에 추가한다. | `Regiment regiment` | `bool` |
| `SimulateWeeklyTurn` | 미배정 건설 계약의 회사 배정을 다시 시도한다. | — | — |
| `PlaceConstructionMandate` | 발주 조건을 확인하고 예치금을 이체한 뒤 계약을 생성한다. | `BuildingType buildingType`, `Province targetProvince` | `ConstructionMandate` |
| `CanPlaceConstructionMandate` | 계약을 발주할 수 있는지 검사하고 실패 이유를 제공한다. | `BuildingType buildingType`, `Province targetProvince` | `bool`, `out string error` |
| `TryPrepareConstruction` | 소유권과 대상, 중복, 레시피, 금액과 활성 원장 조건을 검증한다. | `BuildingType buildingType`, `Province targetProvince` | `bool`, `out BuildingRecipe recipe`, `out long escrowAmount`, `out string error` |
| `IsConstructionQueued` | 같은 지역·건물 유형의 활성 계약이 있는지 확인한다. | `BuildingType buildingType`, `Province targetProvince` | `bool` |
| `RetryPendingConstructionMandates` | 대기 계약을 순서대로 재배정한다. | — | — |
| `TryAssignConstructionCompany` | 부지와 인접한 자국 지역에서 슬롯이 있는 건설사를 찾는다. | `ConstructionMandate mandate` | `bool` |
| `AddSpecialBuildingToQueue` | 특수 건물의 남은 공수를 레시피의 건설 시간으로 설정한다. | `SpecialBuilding building` | — |

### Diplomacy

| 함수 | 개요 | 입력 | 출력 |
| --- | --- | --- | --- |
| `Diplomacy` | 양측 국가와 관계 유형을 저장하고 국가별 외교 상태를 갱신한다. | `HashSet<Nation> leftNations`, `HashSet<Nation> rightNations`, `DiplomacyType type` | `Diplomacy` 인스턴스 |
| `SetNationDiplomacy` | 관계 유형에 따라 국가별 동맹·적대 상태를 설정한다. | — | — |
| `EndNationDiplomacy` | 관계를 비활성화하고 연결된 동맹·적대 목록에서 제거한다. | — | — |
| `ContainsNations` | 두 국가가 서로 반대 진영에 속하는지 확인한다. | `Nation nation1`, `Nation nation2` | `bool` |
| `PrintDiplomacyInfo` | 양측 국가와 관계 정보를 로그로 출력한다. | — | — |

### Research

| 함수 | 개요 | 입력 | 출력 |
| --- | --- | --- | --- |
| `ResearchNode` | `ResearchNode` 초기화 | `int id`, `string name`, `double requiredPoint`, `List<Buff> buffs` | `ResearchNode` 인스턴스 |
| `AddPrevResearch` | 선행 연구 노드를 등록한다. | `ResearchNode node` | — |
| `AddNextResearch` | 후속 연구 노드를 등록한다. | `ResearchNode node` | — |

### Buff

| 함수 | 개요 | 입력 | 출력 |
| --- | --- | --- | --- |
| `Buff` | `Buff` 초기화 | `int id`, `string name`, `BuffKind baseBuff`, `double power` | `Buff` 인스턴스 |
