# GlobalVariables.cs

Resources JSON을 읽고 시나리오·연구·시장·건물의 전역 카탈로그를 구성한다.

[대분류](../../%EC%8A%A4%ED%81%AC%EB%A6%BD%ED%8A%B8%20%EB%8C%80%EB%B6%84%EB%A5%98.md) · [원본 C#](../../../Assets/Scripts/GlobalVariables.cs) · [관련 기능](../../GlobalVariables.md)

## 클래스와 형식

[[#GlobalVariables]] · [[#GlobalVariables.GameDataFormat]] · [[#GlobalVariables.GameDataFormat.BuffsWrapper]] · [[#GlobalVariables.GameDataFormat.ResearchNodesWrapper]] · [[#GlobalVariables.GameDataFormat.UnitTypesWrapper]] · [[#GlobalVariables.GameDataFormat.SpeciesSpecsWrapper]] · [[#GlobalVariables.GameDataFormat.CultureWrapper]] · [[#GlobalVariables.GameDataFormat.JobTypesWrapper]] · [[#GlobalVariables.GameDataFormat.BuildingTypesWrapper]] · [[#GlobalVariables.GameDataFormat.SpecialBuildingTypesWrapper]] · [[#GlobalVariables.GameDataFormat.ProvincesWrapper]] · [[#GlobalVariables.GameDataFormat.AdjacentProvincesWrapper]] · [[#GlobalVariables.GameDataFormat.NationsWrapper]] · [[#GlobalVariables.GameDataFormat.InitialProvincesWrapper]] · [[#GlobalVariables.GameDataFormat.CategoriesWrapper]] · [[#GlobalVariables.GameDataFormat.ProductsWrapper]] · [[#GlobalVariables.GameDataFormat.InitialDiplomaciesWrapper]] · [[#GlobalVariables.GameDataFormat.BuildingrecipesWrapper]] · [[#GlobalVariables.GameDataFormat.MarketSettingsData]] · [[#GlobalVariables.GameDataFormat.ItemData]] · [[#GlobalVariables.GameDataFormat.ColorData]] · [[#GlobalVariables.GameDataFormat.BuffData]] · [[#GlobalVariables.GameDataFormat.ResearchNodeData]] · [[#GlobalVariables.GameDataFormat.UnitTypeData]] · [[#GlobalVariables.GameDataFormat.SpeciesSpecData]] · [[#GlobalVariables.GameDataFormat.CultureData]] · [[#GlobalVariables.GameDataFormat.RegimentData]] · [[#GlobalVariables.GameDataFormat.SquadData]] · [[#GlobalVariables.GameDataFormat.NationData]] · [[#GlobalVariables.GameDataFormat.ProvinceData]] · [[#GlobalVariables.GameDataFormat.InitialProvinceData]] · [[#GlobalVariables.GameDataFormat.AdjacentProvinceData]] · [[#GlobalVariables.GameDataFormat.SpeciesPopData]] · [[#GlobalVariables.GameDataFormat.BuildingTypeData]] · [[#GlobalVariables.GameDataFormat.SpecialBuildingTypeData]] · [[#GlobalVariables.GameDataFormat.JobTypeData]] · [[#GlobalVariables.GameDataFormat.BuildingData]] · [[#GlobalVariables.GameDataFormat.SpecialBuildingData]] · [[#GlobalVariables.GameDataFormat.CategoriesData]] · [[#GlobalVariables.GameDataFormat.ProductsData]] · [[#GlobalVariables.GameDataFormat.InitialDiplomacyData]] · [[#GlobalVariables.GameDataFormat.BuildingrecipeData]]

## GlobalVariables

| 함수 | 접근 |
| --- | --- |
| [[#LoadData]] | `public` |
| [[#LoadJsonFile]] | `public` |
| [[#LoadMarketPriceSettings]] | `public` |
| [[#LoadBuff]] | `public` |
| [[#LoadResearchNodes]] | `public` |
| [[#LoadUnitTypes]] | `public` |
| [[#LoadSpeciesSpecs]] | `public` |
| [[#LoadCulture]] | `public` |
| [[#LoadJobTypes]] | `public` |
| [[#LoadBuildingTypes]] | `public` |
| [[#LoadSpecialBuildingTypes]] | `public` |
| [[#LoadNations (인수 없음)]] | `public` |
| [[#LoadNations (gameData)]] | `internal` |
| [[#LoadProvinces (인수 없음)]] | `public` |
| [[#LoadProvinces (gameData)]] | `internal` |
| [[#LoadAdjacentProvinces]] | `public` |
| [[#LoadInitialProvinces]] | `public` |
| [[#LoadCategories]] | `public` |
| [[#LoadProducts]] | `public` |
| [[#LoadInitialDiplomacies]] | `public` |
| [[#LoadBuildingRecipes (인수 없음)]] | `public` |
| [[#LoadBuildingRecipes (gameData)]] | `internal` |
| [[#ValidateNationEconomicData]] | `private` |
| [[#ValidateProvinceEconomicData]] | `private` |
| [[#ValidateBuildingRecipeEconomicData]] | `private` |
| [[#GetAllJsonFileNames]] | `public` |

### LoadData

카탈로그에서 이름으로 참조하는 항목은 참조 대상부터 준비한다. 지역과 대상을 연결하는 시나리오 정보는 기본 지역·국가 정의를 읽은 뒤 구성한다.

- **입력** 없음
- **출력** 없음

### LoadJsonFile

Resources의 JSON 텍스트를 지정 데이터 형식으로 읽는다.

- **입력** `T` — 호출자가 지정하는 제네릭 형식 · `string jsonName` — Resources에서 읽을 JSON 에셋의 이름
- **출력** `T` — 지정한 제네릭 데이터 타입으로 역직렬화한 값

### LoadMarketPriceSettings

시장 가격 설정을 읽고 검증한다.

- **입력** 없음
- **출력** 없음

### LoadBuff

버프 정의를 ID별 카탈로그에 등록한다.

- **입력** 없음
- **출력** 없음

### LoadResearchNodes

연구 노드를 만들고 선행·후속 관계를 연결한다.

- **입력** 없음
- **출력** 없음

### LoadUnitTypes

병종 정의를 불러온다.

- **입력** 없음
- **출력** 없음

### LoadSpeciesSpecs

종족 설정과 정의를 불러온다.

- **입력** 없음
- **출력** 없음

### LoadCulture

문화 정의를 불러온다.

- **입력** 없음
- **출력** 없음

### LoadJobTypes

직업 정의를 불러온다.

- **입력** 없음
- **출력** 없음

### LoadBuildingTypes

일반 건물의 고용과 생산 정의를 불러온다.

- **입력** 없음
- **출력** 없음

### LoadSpecialBuildingTypes

특수 건물 유형의 수용량·우선순위·버프를 불러온다.

- **입력** 없음
- **출력** 없음

### LoadNations (인수 없음)

JSON에서 국가 카탈로그를 읽는다.

- **입력** 없음
- **출력** 없음

### LoadNations (gameData)

국가 초기 자산·식별자·색상으로 국가를 만든다.

- **입력** `GameDataFormat.NationsWrapper gameData` — Unity JSON으로 읽은 국가·지역·건설 레시피 래퍼
- **출력** 없음

### LoadProvinces (인수 없음)

JSON에서 지역 카탈로그를 읽는다.

- **입력** 없음
- **출력** 없음

### LoadProvinces (gameData)

지역과 초기 인구·건물을 만들고 인구 합계를 설정한다.

- **입력** `GameDataFormat.ProvincesWrapper gameData` — Unity JSON으로 읽은 국가·지역·건설 레시피 래퍼
- **출력** 없음

### LoadAdjacentProvinces

지역별 인접 관계를 등록한다.

- **입력** 없음
- **출력** 없음

### LoadInitialProvinces

초기 국가 영토와 수도 정의를 등록한다.

- **입력** 없음
- **출력** 없음

### LoadCategories

상품 카테고리 정의를 등록한다.

- **입력** 없음
- **출력** 없음

### LoadProducts

상품을 등록하고 카테고리와 연결한다.

- **입력** 없음
- **출력** 없음

### LoadInitialDiplomacies

초기 외교 관계를 국가 참조로 변환한다.

- **입력** 없음
- **출력** 없음

### LoadBuildingRecipes (인수 없음)

JSON에서 건설 레시피 정의를 읽는다.

- **입력** 없음
- **출력** 없음

### LoadBuildingRecipes (gameData)

레시피의 자본·공사비·자재와 공수를 검증해 등록한다.

- **입력** `GameDataFormat.BuildingrecipesWrapper gameData` — Unity JSON으로 읽은 국가·지역·건설 레시피 래퍼
- **출력** 없음

### ValidateNationEconomicData

국가 시작 국고의 조건을 확인한다.

- **입력** `GameDataFormat.NationsWrapper gameData` — Unity JSON으로 읽은 국가·지역·건설 레시피 래퍼
- **출력** 없음

### ValidateProvinceEconomicData

지역·주민의 초기 경제 수치를 확인한다.

- **입력** `GameDataFormat.ProvincesWrapper gameData` — Unity JSON으로 읽은 국가·지역·건설 레시피 래퍼
- **출력** 없음

### ValidateBuildingRecipeEconomicData

레시피의 초기 자금·기간·자재 수치를 확인한다.

- **입력** `GameDataFormat.BuildingrecipesWrapper gameData` — Unity JSON으로 읽은 국가·지역·건설 레시피 래퍼
- **출력** 없음

### GetAllJsonFileNames

저장 슬롯 이름을 조회한다.

- **입력** 없음
- **출력** `List<string>` — 확장자를 뺀 저장 슬롯 이름 목록

## GlobalVariables.GameDataFormat

주요 멤버 `marketSettings`

## GlobalVariables.GameDataFormat.BuffsWrapper

주요 멤버 `buffs`

## GlobalVariables.GameDataFormat.ResearchNodesWrapper

주요 멤버 `researchNodes`

## GlobalVariables.GameDataFormat.UnitTypesWrapper

주요 멤버 `unitTypes`

## GlobalVariables.GameDataFormat.SpeciesSpecsWrapper

주요 멤버 `speciesSpecs`

## GlobalVariables.GameDataFormat.CultureWrapper

주요 멤버 `cultures`

## GlobalVariables.GameDataFormat.JobTypesWrapper

주요 멤버 `jobTypes`

## GlobalVariables.GameDataFormat.BuildingTypesWrapper

주요 멤버 `buildingTypes`

## GlobalVariables.GameDataFormat.SpecialBuildingTypesWrapper

주요 멤버 `specialBuildingTypes`

## GlobalVariables.GameDataFormat.ProvincesWrapper

주요 멤버 `provinces`

## GlobalVariables.GameDataFormat.AdjacentProvincesWrapper

주요 멤버 `adjacentProvinces`

## GlobalVariables.GameDataFormat.NationsWrapper

주요 멤버 `nations`

## GlobalVariables.GameDataFormat.InitialProvincesWrapper

주요 멤버 `initialProvinces`

## GlobalVariables.GameDataFormat.CategoriesWrapper

주요 멤버 `categories`

## GlobalVariables.GameDataFormat.ProductsWrapper

주요 멤버 `products`

## GlobalVariables.GameDataFormat.InitialDiplomaciesWrapper

주요 멤버 `initialDiplomacies`

## GlobalVariables.GameDataFormat.BuildingrecipesWrapper

주요 멤버 `buildingrecipes`

## GlobalVariables.GameDataFormat.MarketSettingsData

주요 멤버 `smoothingBasisPoints`, `maxWeeklyPriceChangeBasisPoints`

## GlobalVariables.GameDataFormat.ItemData

주요 멤버 `name`, `item`, `amount`, `Name`

## GlobalVariables.GameDataFormat.ColorData

주요 멤버 `r`, `g`, `b`, `a`

## GlobalVariables.GameDataFormat.BuffData

저장하는 버프의 분류와 크기.

## GlobalVariables.GameDataFormat.ResearchNodeData

주요 멤버 `id`, `name`, `cost`, `buffNames`

## GlobalVariables.GameDataFormat.UnitTypeData

주요 멤버 `id`, `name`, `attackPerUnit`, `defensePerUnit`, `moveSpeedPerUnit`

## GlobalVariables.GameDataFormat.SpeciesSpecData

주요 멤버 `name`, `baseBirthRate`

## GlobalVariables.GameDataFormat.CultureData

주요 멤버 `name`, `cultureTraits`

## GlobalVariables.GameDataFormat.RegimentData

연대의 ID, 이름, 위치, 상태와 분대 목록.

## GlobalVariables.GameDataFormat.SquadData

병종별 분대 정원과 현재 인원.

## GlobalVariables.GameDataFormat.NationData

국가의 식별·영토·연구·경제·군사·건설 저장 상태.

## GlobalVariables.GameDataFormat.ProvinceData

지역의 소유권, 지형·도로, 주민·건물·시장과 고용 저장 상태.

## GlobalVariables.GameDataFormat.InitialProvinceData

주요 멤버 `nation`, `provinces`, `capital`

## GlobalVariables.GameDataFormat.AdjacentProvinceData

주요 멤버 `province`, `adjacents`

## GlobalVariables.GameDataFormat.SpeciesPopData

주요 멤버 `name`, `population`, `culture`, `property`, `livingStandard`

## GlobalVariables.GameDataFormat.BuildingTypeData

주요 멤버 `name`, `requireItems`, `produceItems`, `workerNeeded`, `weeklyWage`

## GlobalVariables.GameDataFormat.SpecialBuildingTypeData

주요 멤버 `name`, `workerNeeded`, `priority`, `buffs`

## GlobalVariables.GameDataFormat.JobTypeData

주요 멤버 `name`, `literacyNeeded`, `salary`

## GlobalVariables.GameDataFormat.BuildingData

일반 건물의 소유자·레벨·투입재와 배정 슬롯.

## GlobalVariables.GameDataFormat.SpecialBuildingData

특수 건물의 유형·레벨·인원과 남은 공수.

## GlobalVariables.GameDataFormat.CategoriesData

주요 멤버 `name`

## GlobalVariables.GameDataFormat.ProductsData

주요 멤버 `name`, `initialPrice`, `category`

## GlobalVariables.GameDataFormat.InitialDiplomacyData

주요 멤버 `lnations`, `rnations`, `type`

## GlobalVariables.GameDataFormat.BuildingrecipeData

주요 멤버 `name`, `requireItems`, `buildRequirements`, `TimeToBuild`, `initialCapital`
