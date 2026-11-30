# Regiment

연대는 같은 지역에 위치하는 병종별 분대의 집합이다. 지도 마커는 메시 또는 Terrain 위치에 놓인다.

## 동작

- 전투 관리자는 일일 시뮬레이션에서 같은 지역의 적대 연대를 찾고 병력과 전투력으로 피해를 계산한다.
- 군대 메뉴에서 연대를 고르면 분대 목록을 볼 수 있다. 마커 UI는 [[PlayScene_UI_Structure]]에 있다.
- `WarTestScene`의 테스트 마커는 `WarTestRegimentSetup`으로 테스트 연대를 초기화한다.

## 스크립트 개요

| 스크립트 | 역할 |
| --- | --- |
| [Regiment.cs](../Assets/Scripts/Class/Regiment.cs) | 소속 국가, 위치, 상태와 분대 목록을 보관하고 병력·전투 능력을 집계한다. |
| [Squad.cs](../Assets/Scripts/Class/Squad.cs) | 분대의 병종, 정원, 현재 병력을 관리한다. |
| [UnitType.cs](../Assets/Scripts/Class/UnitType.cs) | 병종의 전투 능력과 이동 속도 등 정적 정의를 보관한다. |
| [Battle.cs](../Assets/Scripts/Class/Battle.cs) | 공격·방어 연대와 전투 지역의 상태를 보관한다. |
| [BattleManager.cs](../Assets/Scripts/Manager/BattleManager.cs) | 지역별 연대 마커와 적대 연대의 일일 전투를 관리한다. |
| [WarTestRegimentSetup.cs](../Assets/Scenes/Test/War/WarTestRegimentSetup.cs) | 전투 테스트 씬의 마커를 테스트 연대 데이터에 연결한다. |

## 함수 표

| 스크립트 | 함수 목록 | 선언 수 |
| --- | --- | ---: |
| `Regiment` | [[#Regiment]] | 5 |
| `Squad` | [[#Squad]] | 5 |
| `UnitType` | [[#UnitType]] | 1 |
| `Battle` | [[#Battle]] | 11 |
| `BattleManager` | [[#BattleManager]] | 25 |
| `WarTestRegimentSetup` | [[#WarTestRegimentSetup]] | 1 |

## 함수별 개요

입력은 선언된 매개변수다. `out`은 출력에, `ref`는 양쪽에 표시한다. `—`는 해당 항목이 없음을 뜻한다.

### Regiment

| 함수 | 개요 | 입력 | 출력 |
| --- | --- | --- | --- |
| `Regiment` | `Regiment` 초기화 | `Nation nation`, `string name`, `Province location` | `Regiment` 인스턴스 |
| `GetUnitCount` | 분대 병력 수를 합산한다. | — | `int` |
| `GetAttackPower` | 분대의 공격력을 합산한다. | — | `double` |
| `GetDefensePower` | 분대의 방어력을 합산한다. | — | `double` |
| `GetMoveSpeed` | 편제 병종 중 가장 느린 속도를 구한다. 연대가 비어 있으면 0이다. | — | `double` |

### Squad

| 함수 | 개요 | 입력 | 출력 |
| --- | --- | --- | --- |
| `Squad` | `Squad` 초기화 | `UnitType unitType` | `Squad` 인스턴스 |
| `Squad` | `Squad` 초기화 | `UnitType unitType`, `int capacity`, `int population` | `Squad` 인스턴스 |
| `UpgradeCapacity` | 분대 정원을 늘린다. | — | — |
| `DowngradeCapacity` | 분대 정원을 줄인다. | — | `bool` |
| `SetPopulation` | 현재 병력 수를 설정한다. | `int population` | — |

### UnitType

| 함수 | 개요 | 입력 | 출력 |
| --- | --- | --- | --- |
| `UnitType` | `UnitType` 초기화 | `int id`, `string name`, `double attackPerUnit`, `double defensePerUnit`, `double moveSpeedPerUnit` | `UnitType` 인스턴스 |

### Battle

| 함수 | 개요 | 입력 | 출력 |
| --- | --- | --- | --- |
| `Battle` | 공격·방어 연대와 지역을 묶어 전투를 초기화한다. | `List<Regiment> attackRegiments`, `List<Regiment> defenseRegiments`, `Province battleArea` | `Battle` 인스턴스 |
| `AddAttackRegiment` | 양 진영에 없는 연대를 공격측에 추가한다. | `Regiment regiment` | `bool` |
| `AddDefenseRegiment` | 양 진영에 없는 연대를 방어측에 추가한다. | `Regiment regiment` | `bool` |
| `RemoveAttackRegiment` | 공격측에서 연대를 제거한다. | `Regiment regiment` | `bool` |
| `RemoveDefenseRegiment` | 방어측에서 연대를 제거한다. | `Regiment regiment` | `bool` |
| `GetAttackNumber` | 공격측 병력의 합계를 구한다. | — | `int` |
| `GetDefenseNumber` | 방어측 병력의 합계를 구한다. | — | `int` |
| `GetBattleAreaDesolation` | 전투 지역의 황폐도를 읽는다. 지역이 없으면 0이다. | — | `int` |
| `SetBattleAreaDesolation` | 전투 지역의 황폐도를 설정한다. | `int percent` | — |
| `ChangeWinProbability` | 변화량을 승리 확률에 더한다. | `double add` | `double` |
| `Attack` | 비어 있는 전투 메서드다. 일별 전투 계산은 `BattleManager`에서 실행한다. | — | — |

### BattleManager

| 함수 | 개요 | 입력 | 출력 |
| --- | --- | --- | --- |
| `Awake` | 싱글턴과 연대·전투 목록을 초기화한다. | — | — |
| `Start` | 게임의 일일 시뮬레이션 이벤트에 전투 처리를 연결한다. | — | — |
| `OnDestroy` | 일일 전투 이벤트 연결을 해제한다. | — | — |
| `Update` | 현재 프레임별 작업이 비어 있다. | — | — |
| `UpdateBattleEvent` | 신규 전투를 찾고 현재 전투를 갱신한다. | — | — |
| `AddRegiment` | 관리 목록에 없는 연대를 추가한다. | `Regiment regiment` | — |
| `AddRegiments` | 여러 연대를 관리 목록에 추가한다. | `IEnumerable<Regiment> newRegiments` | — |
| `RefreshRegimentMarkers` | 현재 연대의 지도 마커를 다시 생성한다. | — | — |
| `CreateRegimentMarker` | 지역의 메시나 Terrain 위치에 연대 마커를 배치한다. | `Regiment regiment`, `Dictionary<Province, int> provinceMarkerCounts` | — |
| `CreateRegimentMarkerObject` | 씬·프리팹 참조를 이용해 마커 오브젝트를 생성한다. | — | `GameObject` |
| `GetRegimentMarkerPosition` | 지역 메시 상단과 마커 크기로 배치 위치를 구한다. | `Transform provinceTransform`, `GameObject marker`, `int provinceIndex` | `Vector3` |
| `GetRegimentMarkerPosition` | Terrain의 위치와 마커 크기로 배치 위치를 구한다. | `Vector3 terrainPosition`, `GameObject marker`, `int provinceIndex` | `Vector3` |
| `OffsetRegimentMarker` | 같은 지역의 여러 마커에 간격을 둔다. | `Vector3 position`, `Bounds markerBounds`, `int provinceIndex` | `Vector3` |
| `GetWorldBounds` | 렌더러를 합친 월드 공간 범위를 구한다. | `Transform target` | `Bounds` |
| `FindProvinceTransform` | 지역 이름에 해당하는 씬 Transform을 찾는다. | `string provinceName` | `Transform` |
| `FindChildRecursive` | 자식 계층에서 이름이 일치하는 Transform을 찾는다. | `Transform parent`, `string childName` | `Transform` |
| `ResolveMarkerDependencies` | 지역 루트·Terrain 선택기·마커 프리팹을 찾는다. | — | — |
| `ProvinceRootContainsKnownProvince` | 지역 루트에서 알려진 지역이 하나라도 있는지 검사한다. | — | `bool` |
| `LogResolvedMarkerDependencies` | 마커 생성에 사용하는 씬·리소스 참조를 로그로 남긴다. | — | — |
| `ClearRegimentMarkers` | 기존 연대 마커를 제거한다. | — | — |
| `RemoveRegiment` | 연대를 전투 관리자 목록에서 제거한다. | `Regiment regiment` | `bool` |
| `UpdateBattles` | 등록된 전투의 하루 결과를 계산한다. | — | — |
| `CalculateBattlePerDay` | 양측 병력과 전투력으로 피해를 적용하고 종료 여부를 처리한다. | `Province province`, `Battle battle` | — |
| `EndBattle` | 전투를 종료하고 생존자 상태와 전투 목록을 갱신한다. | `Province province`, `Battle battle` | — |
| `InitiateBattle` | 같은 지역의 적대 연대를 찾아 전투에 편입한다. | — | — |

### WarTestRegimentSetup

| 함수 | 개요 | 입력 | 출력 |
| --- | --- | --- | --- |
| `Start` | 테스트용 국가·병종·연대를 준비하고 마커 컴포넌트에 연결한다. | — | — |
