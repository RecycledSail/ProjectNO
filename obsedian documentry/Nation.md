# Nation

## 관련 문서

- [[프로젝트 개요]]
- [[GlobalVariables]]
- [[GovernmentBudget]]
- [[건설 자재 조달과 공사대금]]
- [[SaveManager]]

## 역할

`Nation`은 게임 안의 국가 하나를 표현하는 핵심 모델 클래스이다.

국가는 소유 지역, 수도, 인구, 자금, 연구, 버프, 군대, 외교 관계, 국가 시장, 정부 예산, 건설 계약 목록를 가진다. 즉 단순한 데이터 객체가 아니라 국가 단위의 경제, 외교, 건설, 군사 시스템이 연결되는 중심 엔티티이다.

## 위치

- 코드: `Assets/Scripts/Class/Nation.cs`
- 초기 생성: [[GlobalVariables]]의 `LoadNations()`
- 실제 게임 등록: `GameManager.StartNewGame()`
- 저장/불러오기: `SaveManager`
- 주요 참조:
  - `GameManager`
  - `Diplomacy`
  - `GovernmentBudget`
  - `Market`
  - `ConstructionMandate`
  - `EconomicEngine`
  - 국가/군대/건설/예산 UI

## 생성 흐름

`Nation` 객체는 기본 데이터 로드 단계에서 먼저 생성된다.

```csharp
Nation nation = new(n.id, n.name, rnodes, n.initialBalance);
```

이때 `GlobalVariables.LoadNations()`는 `Nations.json`을 읽고 다음 데이터를 연결한다.

- 국가 ID
- 국가 이름
- 초기 국고 잔액
- 초기 연구 목록
- 국가 색상
- 초기 연대와 분대

하지만 이 시점에는 소유 지역과 수도가 완전히 설정되지 않는다. 실제 새 게임 시작 시 `GameManager.StartNewGame()`에서 `INITIAL_PROVINCES`, `INITIAL_CAPITALS`를 이용해 국가의 지역과 수도를 채운다.

## 주요 필드

| 필드 | 타입 | 설명 |
| --- | --- | --- |
| `id` | `int` | 국가 ID |
| `name` | `string` | 국가 이름. 생성 후 변경 불가 |
| `color` | `Color32` | 지도와 UI에서 사용할 국가 색상 |
| `provinces` | `List<Province>` | 국가가 소유한 지역 목록 |
| `capital` | `Province` | 국가 수도 지역 |
| `balance` | `long` | 국가 보유 자금 |
| `regiments` | `List<Regiment>` | 국가 소속 연대 목록 |
| `ethnicGroups` | `Dictionary<(SpeciesSpec, Culture), EthnicGroup>` | 국가 내 종족/문화 조합별 민족 그룹 |
| `allies` | `Dictionary<Nation, Diplomacy>` | 동맹 국가와 해당 외교 관계 |
| `enemies` | `Dictionary<Nation, Diplomacy>` | 적대 국가와 해당 외교 관계 |
| `doneResearches` | `List<ResearchNode>` | 완료된 연구 목록 |
| `buffs` | `Dictionary<BuffKind, double>` | 연구로 얻은 버프 합산값 |
| `ConstructionMandates` | `IReadOnlyList<ConstructionMandate>` | 국가의 건설 계약 목록 |
| `market` | `NationMarket` | 국가 단위 시장 |
| `governmentBudget` | `GovernmentBudget` | [[GovernmentBudget]] 참조. 조세, 보조금, 통화 발행, 인플레이션 처리 |
| `GDP` | `long` | 현재 주 GDP |
| `GDPAverage` | `long` | 최근 4주 평균 GDP |
| `GDPHistory` | `Queue<long>` | GDP 평균 계산용 최근 GDP 기록 |
| `researchFund` | `long` | 연구 자금 |

## 계산 프로퍼티

### `Population`

```csharp
public long Population => provinces.Sum(x => x.population);
```

국가 소유 지역의 인구를 모두 합산한다.

`provinces`가 비어 있으면 0을 반환한다.

## 생성자

```csharp
public Nation(int id, string name, List<ResearchNode> researches)
```

생성자는 국가의 기본 컨테이너와 하위 시스템을 초기화한다.

초기화 내용:

- `provinces`, `regiments`, `ethnicGroups` 생성
- 완료 연구 목록 저장
- 연구 버프를 `buffs`에 합산
- `allies`, `enemies` 생성
- 국고 계좌와 건설 계약 목록 생성
- `NationMarket` 생성
- [[GovernmentBudget]] 생성

버프 합산 방식:

1. 완료 연구 목록을 순회한다.
2. 각 연구의 `buffs`를 순회한다.
3. 같은 `BuffKind`가 있으면 기존 값에 더한다.
4. 합산 결과를 `buffs`에 저장한다.

주의: 현재 코드는 `TryGetValue()`로 이전 값을 읽은 뒤 `buffs.Add()`를 호출한다. 같은 `BuffKind`가 두 번 등장하면 이미 키가 존재하므로 예외가 발생할 수 있다. 누적 의도라면 인덱서 대입 방식이 더 안전하다.

## 지역 관리

### `HasProvinces(Province province)`

국가가 특정 지역을 소유하고 있는지 확인한다.

현재 구현은 `List.Find()`와 `Equals()`를 사용한다.

### `AddProvinces(Province province)`

소유 국가와 지역 원장이 없는 지역을 국가 목록에 추가하고 `province.nation`을 연결한다. 이미 소유한 지역 또는 다른 국가 소속 지역은 추가할 수 없다. 지역 원장이 초기화된 중립 지역의 편입은 `ProvinceCurrencyMigration`을 거쳐야 한다.

### `RemoveProvinces(Province province)`

국가에서 지역을 제거한다.

동작:

1. `provinces.Remove(province)`로 국가 목록에서 제거한다.
2. 제거에 성공하면 `province.RemoveNation(this)`를 호출한다.
3. 지역 쪽 참조 제거까지 성공하면 `true`를 반환한다.

## 군대 관리

### `AddRegiment(Regiment regiment)`

국가의 `regiments` 리스트에 연대를 추가한다.

`regiment`가 `null`이면 `false`를 반환하고, 정상 추가되면 `true`를 반환한다.

현재 중복 체크는 하지 않는다.

## 건설 발주와 주간 배정

건설 UI는 `CanPlaceConstructionMandate()`로 대상과 건물 타입을 검증한다. 대상은 국가 소유 지역이어야 하며, 같은 타입의 활성 계약이 없어야 한다. 기존 건물을 증설할 때는 해당 국가가 건물 소유자여야 한다. 발주자와 대상 지역은 같은 활성 원장을 사용하며, `BuildingRecipes.json`에서 불러온 유효한 레시피의 공사대금과 초기자본을 예치할 잔액이 필요하다.

`PlaceConstructionMandate()`는 발주 검증에서 확인한 레시피와 예치액을 사용해 자금을 예치하고 계약을 생성한다. 계약 생성 중 오류가 나면 예치금을 반환한다. 계약은 대상 지역과 같은 국가 소속 인접 지역에서 수임 가능한 건설사를 찾는다. 주간 시장 결제 후 자재 부족으로 진행할 수 없는 계약은 건설사 슬롯을 비운다. `SimulateWeeklyTurn()`은 현재 확보한 자재로 진행할 수 있는 대기 계약을 발주 순서대로 배정하고, `ConstructionWeeklySimulation`이 시공을 진행한다.

`AddSpecialBuildingToQueue()`는 특수 건물의 남은 공수만 설정한다. 특수 건물 발주·시공은 구현되어 있지 않다.

## 외교 연결

`Nation`은 외교 관계를 직접 생성하지 않는다.

외교 관계는 `Diplomacy` 객체 생성 시 자동으로 각 국가의 `allies` 또는 `enemies`에 등록된다.

예:

```csharp
Diplomacy diplomacy = new(lnations, rnations, DiplomacyType.ALLY);
```

`Diplomacy.SetNationDiplomacy()`가 실행되면서:

- 동맹이면 서로의 `allies`에 등록하고 `enemies`에서 제거
- 적대이면 서로의 `enemies`에 등록하고 `allies`에서 제거

전투 판정에서는 `regimentA.nation.enemies.ContainsKey(regimentB.nation)` 형태로 적대 관계를 확인한다.

## 시장과 예산

생성자에서 국가 시장과 정부 예산이 함께 생성된다.

```csharp
market = new NationMarket(this.name);
governmentBudget = new GovernmentBudget(market, this);
```

`NationMarket`은 상품별 재고, 가격, 최근 공급량, 최근 수요량을 가진다. 이 시장은 [[GovernmentBudget]]의 인플레이션 계산에도 사용된다.

주간 처리에서 `GameManager`는 도로로 수도와 연결된 지역의 생산품을 국가 시장으로 이동시키고, `EconomicEngine`은 연결 여부에 따라 국가 시장 또는 지역 시장에서 소비를 처리한다.

정부 예산은 주간 처리 마지막 단계에서 다음 처리를 수행한다.

- 세금 징수
- 통화 발행
- 인플레이션 갱신

## GDP

GDP 계산은 `EconomicEngine.Nation.cs`에서 수행한다.

```csharp
gdp += (long)ps.LastSupply * ps.Price;
```

국가 시장에 들어온 상품의 최근 공급량과 현재 가격을 곱해서 주간 GDP를 계산한다.

`UpdateGDPWeekly()`는 각 국가에 대해:

1. 이번 주 GDP 계산
2. `GDPHistory`에 추가
3. 최근 4주를 넘으면 오래된 기록 제거
4. `GDPAverage` 갱신

## 저장/불러오기

새 게임은 `GlobalVariables.LoadNations()`가 만든 객체를 사용한다. 저장을 불러올 때는 `GameSaveState`가 저장 데이터로 국가를 다시 생성하고 국고, 수도와 영토 목록, 연구, 경제 상태, 군사·외교 관계, 건설 계약을 복원한다. 자세한 저장 범위는 [[SaveManager]]에서 확인할 수 있다.

## 외부 사용 예

| 사용처 | 사용 내용 |
| --- | --- |
| `GameManager.StartNewGame()` | 초기 지역, 수도, 유저 생성 |
| `GameManager.ProcessWeeklyEvents()` | 주간 국가 처리, 시장 이동, GDP, 예산 처리 |
| `Diplomacy` | `allies`, `enemies` 등록/해제 |
| `BattleManager` | 적대 국가 연대끼리 전투 판정 |
| `EconomicEngine` | 국가 시장 소비, GDP 계산 |
| `SaveManager` | 국가 상태 저장 및 복원 |
| `NationUI` | 수도, 인구, 자금, 외교 관계 표시 |
| `FinanceUI` | 정부 예산 정책 조정 |
| `ArmyUI` | 국가 연대 목록 표시 |
| `BuildUI`, `BuildProvinceUI` | 건설 예약과 건설 대상 표시 |
