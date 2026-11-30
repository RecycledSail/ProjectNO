# GlobalVariables

새 게임과 복원에 필요한 원본 카탈로그는 `Assets/Resources`의 JSON에 있다.

## 동작 조건

- 버프는 연구·건물에서, 종족과 문화는 민족집단에서, 건물 유형은 초기 부지와 레시피에서 참조한다.
- 지역의 기본 인구·건물은 `Provinces.json`, 인접 관계는 `AdjacentProvinces.json`, 초기 소유권·수도는 `InitialProvinces.json`을 사용한다.
- 상품과 카테고리는 `Products.json`과 `Categories.json`에서 이름으로 연결한다. 국가·지역·레시피의 경제 값은 전역 목록에 반영하기 전에 검증한다.

## 스크립트 개요

| 스크립트 | 역할 |
| --- | --- |
| [GlobalVariables.cs](../Assets/Scripts/GlobalVariables.cs) | Resources JSON을 읽고 시나리오·연구·시장·건물의 전역 카탈로그를 구성한다. |

## 함수 표

| 스크립트 | 함수 목록 | 선언 수 |
| --- | --- | ---: |
| `GlobalVariables` | [[#GlobalVariables]] | 26 |

## 함수별 개요

입력은 선언된 매개변수다. `out`은 출력에, `ref`는 양쪽에 표시한다. `—`는 해당 항목이 없음을 뜻한다.

### GlobalVariables

| 함수 | 개요 | 입력 | 출력 |
| --- | --- | --- | --- |
| `LoadData` | 카탈로그를 참조 의존성 순서로 불러온다. | — | — |
| `LoadJsonFile<T>` | Resources의 JSON 텍스트를 지정 데이터 형식으로 읽는다. | `string jsonName` | `T` |
| `LoadMarketPriceSettings` | 시장 가격 설정을 읽고 검증한다. | — | — |
| `LoadBuff` | 버프 정의를 ID별 카탈로그에 등록한다. | — | — |
| `LoadResearchNodes` | 연구 노드를 만들고 선행·후속 관계를 연결한다. | — | — |
| `LoadUnitTypes` | 병종 정의를 불러온다. | — | — |
| `LoadSpeciesSpecs` | 종족 설정과 정의를 불러온다. | — | — |
| `LoadCulture` | 문화 정의를 불러온다. | — | — |
| `LoadJobTypes` | 직업 정의를 불러온다. | — | — |
| `LoadBuildingTypes` | 일반 건물의 고용과 생산 정의를 불러온다. | — | — |
| `LoadSpecialBuildingTypes` | 특수 건물 유형의 수용량·우선순위·버프를 불러온다. | — | — |
| `LoadNations` | JSON에서 국가 카탈로그를 읽는다. | — | — |
| `LoadNations` | 국가 초기 자산·식별자·색상으로 국가를 만든다. | `GameDataFormat.NationsWrapper gameData` | — |
| `LoadProvinces` | JSON에서 지역 카탈로그를 읽는다. | — | — |
| `LoadProvinces` | 지역과 초기 인구·건물을 만들고 인구 합계를 설정한다. | `GameDataFormat.ProvincesWrapper gameData` | — |
| `LoadAdjacentProvinces` | 지역별 인접 관계를 등록한다. | — | — |
| `LoadInitialProvinces` | 초기 국가 영토와 수도 정의를 등록한다. | — | — |
| `LoadCategories` | 상품 카테고리 정의를 등록한다. | — | — |
| `LoadProducts` | 상품을 등록하고 카테고리와 연결한다. | — | — |
| `LoadInitialDiplomacies` | 초기 외교 관계를 국가 참조로 변환한다. | — | — |
| `LoadBuildingRecipes` | JSON에서 건설 레시피 정의를 읽는다. | — | — |
| `LoadBuildingRecipes` | 레시피의 자본·공사비·자재와 공수를 검증해 등록한다. | `GameDataFormat.BuildingrecipesWrapper gameData` | — |
| `ValidateNationEconomicData` | 국가 시작 국고의 조건을 확인한다. | `GameDataFormat.NationsWrapper gameData` | — |
| `ValidateProvinceEconomicData` | 지역·주민의 초기 경제 수치를 확인한다. | `GameDataFormat.ProvincesWrapper gameData` | — |
| `ValidateBuildingRecipeEconomicData` | 레시피의 초기 자금·기간·자재 수치를 확인한다. | `GameDataFormat.BuildingrecipesWrapper gameData` | — |
| `GetAllJsonFileNames` | 저장 슬롯 이름을 조회한다. | — | `List<string>` |
