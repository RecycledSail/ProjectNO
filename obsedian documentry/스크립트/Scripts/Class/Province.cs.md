# Province.cs

지역 소유권과 인구, 건물, 도로, 시장 및 생산 진입점을 관리한다.

[대분류](../../../%EC%8A%A4%ED%81%AC%EB%A6%BD%ED%8A%B8%20%EB%8C%80%EB%B6%84%EB%A5%98.md) · [원본 C#](../../../../Assets/Scripts/Class/Province.cs) · [관련 기능](../../../Province.md)

## 클래스와 형식

[[#Topography (열거형)]] · [[#Province]]

## Topography (열거형)

값 `Plane`, `Mountain`, `Sea`

## Province

| 함수 | 접근 |
| --- | --- |
| [[#Province (id, name, topo)]] | `public` |
| [[#Province (id, name, topo, initialLocalTreasury)]] | `public` |
| [[#InitializePopulation]] | `public` |
| [[#AddNation]] | `public` |
| [[#TryCollectMigrationAccounts]] | `internal` |
| [[#RemoveNation]] | `public` |
| [[#SetDesolation]] | `public` |
| [[#SimulateDailyTurn]] | `public` |
| [[#ProduceGoodsWeekly]] | `public` |
| [[#ProcessMonthlyDemographics]] | `public` |
| [[#AdvanceAgeGroupsOneYear]] | `public` |
| [[#AllocateSpecialBuildingPopulation]] | `public` |
| [[#BuildRoad]] | `public` |
| [[#RemoveRoad]] | `public` |
| [[#ConstructBuilding]] | `public` |

### Province (id, name, topo)

입력값으로 인스턴스의 시작 상태를 설정한다.

- **입력** `int id` — 객체를 식별하는 정수 또는 문자열 · `string name` — 대상 객체의 이름 또는 조회 키 · `Topography topo` — 지역의 지형 분류
- **출력** 생성한 `Province` 인스턴스

### Province (id, name, topo, initialLocalTreasury)

입력값으로 인스턴스의 시작 상태를 설정한다.

- **입력**
  - `int id` — 객체를 식별하는 정수 또는 문자열
  - `string name` — 대상 객체의 이름 또는 조회 키
  - `Topography topo` — 지역의 지형 분류
  - `long initialLocalTreasury` — 중립 지역 금고의 초기 자금
- **출력** 생성한 `Province` 인스턴스

### InitializePopulation

지역의 민족집단별 인구를 합산한 뒤 특수 건물 인원 배정을 실행한다.

- **입력** 없음
- **출력** 없음

### AddNation

지역의 소유 국가 참조를 설정한다.

- **입력** `Nation nation` — 조회·갱신·설정할 대상 국가
- **출력** 없음

### TryCollectMigrationAccounts

지역 통화 이전에 필요한 경제 주체 계좌를 수집하고 검증한다.

- **입력** 없음
- **출력**
  - `bool` — 개요의 작업이나 검사에 성공하면 `true`, 아니면 `false`
  - `out List<MoneyAccount> accounts` — 비교하거나 등록할 계좌 목록
  - `out string error` — 검증이나 정산에 실패한 구체적인 사유

### RemoveNation

지역의 소유 국가 참조를 해제한다.

- **입력** `Nation nation` — 조회·갱신·설정할 대상 국가
- **출력** `bool` — 개요의 작업이나 검사에 성공하면 `true`, 아니면 `false`

### SetDesolation

지역의 황폐도를 허용 범위로 제한해 설정한다.

- **입력** `int percent` — 지역 황폐도 등 설정할 백분율
- **출력** 없음

### SimulateDailyTurn

인구가 없는 지역을 건너뛴다. 현재 일일 건물 갱신 로직은 비어 있다.

- **입력** 없음
- **출력** 없음

### ProduceGoodsWeekly

지역의 기본 생산과 가동 건물 생산을 요청한다.

- **입력** 없음
- **출력** 없음

### ProcessMonthlyDemographics

집단별 출생·사망 결과를 합산해 총인구를 다시 계산한다. 이어서 고용 장부와 특수 건물 배정을 조정한다.

- **입력** 없음
- **출력** 없음

### AdvanceAgeGroupsOneYear

모든 민족집단의 연령을 한 해 이동한다.

- **입력** 없음
- **출력** 없음

### AllocateSpecialBuildingPopulation

정렬된 우선순위에 따라 미고용 인구를 특수 건물에 넣고, 마지막에 `Town`에 배정한다. `Town`이 있을 때만 처리한다.

- **입력** 없음
- **출력** 없음

### BuildRoad

도로를 설치하고 국가의 수도 연결 캐시를 무효화한다.

- **입력** 없음
- **출력** `bool` — 개요의 작업이나 검사에 성공하면 `true`, 아니면 `false`

### RemoveRoad

도로를 제거하고 국가의 수도 연결 캐시를 무효화한다.

- **입력** 없음
- **출력** `bool` — 개요의 작업이나 검사에 성공하면 `true`, 아니면 `false`

### ConstructBuilding

건축 메서드로 선언되어 있다.

- **입력** `BuildingType buildingType` — 생성·조회·발주할 건물 유형 정의
- **출력** 없음
