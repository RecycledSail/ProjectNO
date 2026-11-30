# Province

지역은 인구, 소유 국가, 건물, 도로와 지역 시장을 관리한다.

## 주간 생산

- 고용·임금 처리에 성공한 지역에 대해 기본 식량과 가동 건물의 생산을 실행한다. 기본 식량은 지역 시장에 등록된 기본 식량 상품에 인구 비례로 배분한다.
- 레벨과 고용 인원이 양수인 건물이 생산한다. 투입재가 필요한 건물은 노동과 보유 재고가 허용하는 완전 단위로 생산한다. 수령 가능 여부를 확인한 뒤 투입재를 차감하고 건물 소유 재고로 산출물을 등록한다.
- 도로 변경은 해당 국가의 수도 연결 캐시를 무효화한다. 연결 여부에 따라 [[국가 공유시장 경매와 가격 형성|시장 접근]]이 달라진다.

## 스크립트 개요

| 스크립트 | 역할 |
| --- | --- |
| [Province.cs](../Assets/Scripts/Class/Province.cs) | 지역 소유권과 인구, 건물, 도로, 시장 및 생산 진입점을 관리한다. |
| [ProvinceProduction.cs](../Assets/Scripts/Class/ProvinceProduction.cs) | 지역 기본 식량과 건물 산출물을 지역 시장의 생산자 재고에 등록한다. |
| [Culture.cs](../Assets/Scripts/Class/Culture.cs) | 문화 이름과 특성 목록을 보관한다. |
| [Species.cs](../Assets/Scripts/Class/Species.cs) | 종족 설정과 소비 카테고리 관련 데이터를 보관한다. |
| [NamedPerson.cs](../Assets/Scripts/Class/NamedPerson.cs) | 이름과 특성 목록을 보관한다. |
| [Trait.cs](../Assets/Scripts/Class/Trait.cs) | 특성의 이름 등 정적 정의를 보관한다. |

## 함수 표

| 스크립트 | 함수 목록 | 선언 수 |
| --- | --- | ---: |
| `Province` | [[#Province]] | 15 |
| `ProvinceProduction` | [[#ProvinceProduction]] | 6 |
| `Culture` | [[#Culture]] | 2 |
| `Species` | [[#Species]] | 2 |
| `NamedPerson` | [[#NamedPerson]] | 4 |
| `Trait` | [[#Trait]] | 1 |

## 함수별 개요

입력은 선언된 매개변수다. `out`은 출력에, `ref`는 양쪽에 표시한다. `—`는 해당 항목이 없음을 뜻한다.

### Province

| 함수 | 개요 | 입력 | 출력 |
| --- | --- | --- | --- |
| `Province` | `Province` 초기화 | `int id`, `string name`, `Topography topo` | `Province` 인스턴스 |
| `Province` | `Province` 초기화 | `int id`, `string name`, `Topography topo`, `long initialLocalTreasury` | `Province` 인스턴스 |
| `InitializePopulation` | 민족집단 인구를 합산해 지역 인구를 설정한다. | — | — |
| `AddNation` | 지역의 소유 국가 참조를 설정한다. | `Nation nation` | — |
| `TryCollectMigrationAccounts` | 지역 통화 이전에 필요한 경제 주체 계좌를 수집하고 검증한다. | — | `bool`, `out List<MoneyAccount> accounts`, `out string error` |
| `RemoveNation` | 지역의 소유 국가 참조를 해제한다. | `Nation nation` | `bool` |
| `SetDesolation` | 지역의 황폐도를 허용 범위로 제한해 설정한다. | `int percent` | — |
| `SimulateDailyTurn` | 인구가 없는 지역을 건너뛴다. 현재 일일 건물 갱신 로직은 비어 있다. | — | — |
| `ProduceGoodsWeekly` | 지역의 기본 생산과 가동 건물 생산을 요청한다. | — | — |
| `ProcessMonthlyDemographics` | 인구집단에 월간 인구 변화를 적용하고 지역 합계를 갱신한다. | — | — |
| `AdvanceAgeGroupsOneYear` | 모든 민족집단의 연령을 한 해 이동한다. | — | — |
| `AllocateSpecialBuildingPopulation` | 특수 건물에 지역 인원을 배정한다. | — | — |
| `BuildRoad` | 도로를 설치하고 국가의 수도 연결 캐시를 무효화한다. | — | `bool` |
| `RemoveRoad` | 도로를 제거하고 국가의 수도 연결 캐시를 무효화한다. | — | `bool` |
| `ConstructBuilding` | 건축 메서드로 선언되어 있다. | `BuildingType buildingType` | — |

### ProvinceProduction

| 함수 | 개요 | 입력 | 출력 |
| --- | --- | --- | --- |
| `ProvinceProduction.Run` | 인구 기본 생산과 건물의 생산을 순서대로 실행한다. | `Province province` | — |
| `ProvinceProduction.BaseProduction` | 기본 식량을 민족집단에 인구 비례로 배분하고 생산자 재고로 등록한다. | `Province province` | — |
| `ProvinceProduction.BuildingProduction` | 노동자와 보유 투입재로 생산 규모를 정하고 산출물과 투입 차감을 반영한다. | `ProvinceMarket market`, `Dictionary<BuildingType, Building> buildings` | — |
| `ProvinceProduction.TryPrepareBuildingOutputs` | 산출량과 시장 상품, 생산자 계좌가 수령 가능한지 검사한다. | `ProvinceMarket market`, `Building building`, `double scale` | `bool`, `out List<BuildingOutputPlan> outputs` |
| `ProvinceProduction.AddBuildingOutputs` | 검증한 산출물을 건물 계좌 소유의 시장 재고로 기록한다. | `ProvinceMarket market`, `IReadOnlyList<BuildingOutputPlan> outputs` | — |
| `BuildingOutputPlan` | 시장에 추가할 산출 품목과 수량을 보관한다. | `string productName`, `ProductState product`, `int amount`, `bool isNewProduct`, `MoneyAccount owner` | `BuildingOutputPlan` 인스턴스 |

### Culture

| 함수 | 개요 | 입력 | 출력 |
| --- | --- | --- | --- |
| `Culture` | `Culture` 초기화 | `string name` | `Culture` 인스턴스 |
| `AddTrait` | 문화에 특성을 추가한다. | `CultureTrait trait` | — |

### Species

| 함수 | 개요 | 입력 | 출력 |
| --- | --- | --- | --- |
| `Species` | `Species` 초기화 | `string name` | `Species` 인스턴스 |
| `Consume` | 종족 소비 메서드로 선언되어 있다. | `Market market` | — |

### NamedPerson

| 함수 | 개요 | 입력 | 출력 |
| --- | --- | --- | --- |
| `NamedPerson` | `NamedPerson` 초기화 | `int id`, `string firstName`, `string lastName`, `Species species` | `NamedPerson` 인스턴스 |
| `AddTrait` | 인물의 특성을 추가한다. | `Trait trait` | `bool` |
| `RemoveTrait` | 인물의 특성을 제거한다. | `Trait trait` | `bool` |
| `FullName` | 이름 구성요소를 하나의 문자열로 반환한다. | — | `string` |

### Trait

| 함수 | 개요 | 입력 | 출력 |
| --- | --- | --- | --- |
| `Trait` | `Trait` 초기화 | `int id`, `string name`, `Buff buff` | `Trait` 인스턴스 |
