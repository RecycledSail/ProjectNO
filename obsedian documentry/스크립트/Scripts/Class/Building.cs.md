# Building.cs

일반·특수 건물과 건설 레시피를 정의한다.

[대분류](../../../%EC%8A%A4%ED%81%AC%EB%A6%BD%ED%8A%B8%20%EB%8C%80%EB%B6%84%EB%A5%98.md) · [원본 C#](../../../../Assets/Scripts/Class/Building.cs) · [관련 기능](../../../%EA%B1%B4%EC%84%A4%20%EC%8B%9C%EC%8A%A4%ED%85%9C%20%ED%98%84%ED%99%A9.md)

## 클래스와 형식

[[#BuildingType]] · [[#Building]] · [[#BuildingRecipe]] · [[#SpecialBuildingType]] · [[#SpecialBuilding]]

## BuildingType

일반 건물의 생산 레시피와 레벨당 정원·주간 임금을 정의한다.

| 함수 | 접근 |
| --- | --- |
| [[#BuildingType (생성자)]] | `public` |

### BuildingType (생성자)

입력값으로 인스턴스의 시작 상태를 설정한다.

- **입력** `string name` — 대상 객체의 이름 또는 조회 키
- **출력** 생성한 `BuildingType` 인스턴스

## Building

지역 일반 건물의 유형·레벨·계좌·고용 상태를 보관한다.

| 함수 | 접근 |
| --- | --- |
| [[#SetWorkersBeforeEmployment]] | `internal` |
| [[#Building (생성자)]] | `public` |
| [[#GetWorkers]] | `public` |
| [[#HireWorkers]] | `public` |
| [[#IsNewWorkerAvailable]] | `public` |
| [[#ProduceItem]] | `public` |

### SetWorkersBeforeEmployment

고용 장부 초기화 전에만 시작 인원을 설정한다.

- **입력** `long workers` — 건물에 초기 설정하거나 검증할 노동자 수
- **출력** 없음

### Building (생성자)

입력값으로 인스턴스의 시작 상태를 설정한다.

- **입력** `BuildingType buildingType` — 생성·조회·발주할 건물 유형 정의 · `Province province` — 처리·표시할 지역 참조 또는 이름
- **출력** 생성한 `Building` 인스턴스

### GetWorkers

현재 건물에 배정된 노동자 수를 읽는다.

- **입력** 없음
- **출력** `long` — 현재 건물의 총 고용 인원

### HireWorkers

고용 장부 초기화 전에 노동자 수를 늘린다.

- **입력** 없음
- **출력** `bool` — 개요의 작업이나 검사에 성공하면 `true`, 아니면 `false`

### IsNewWorkerAvailable

고용 장부 초기화 전 추가 고용 가능 여부를 검사한다.

- **입력** 없음
- **출력** `bool` — 조건을 충족하면 `true`, 그렇지 않으면 `false`

### ProduceItem

현재 노동자 수를 단위당 필요 인원으로 나눠 생산 배율을 구한다.

- **입력** 없음
- **출력** `double` — 현재 고용을 단위 필요 인원으로 나눈 생산 배율

## BuildingRecipe

발주에 필요한 공수·운영자금·공사비·착공 자재를 정의한다.

| 함수 | 접근 |
| --- | --- |
| [[#BuildingRecipe (생성자)]] | `public` |
| [[#ValidateConstructionContract]] | `internal` |

### BuildingRecipe (생성자)

입력값으로 인스턴스의 시작 상태를 설정한다.

- **입력** `string name` — 대상 객체의 이름 또는 조회 키
- **출력** 생성한 `BuildingRecipe` 인스턴스

### ValidateConstructionContract

공사 기간·금액·확보율·필요 수량 범위를 검사한다.

- **입력** 없음
- **출력** 없음

## SpecialBuildingType

특수 건물의 정원, 우선순위와 효과를 정의한다.

| 함수 | 접근 |
| --- | --- |
| [[#SpecialBuildingType (생성자)]] | `public` |

### SpecialBuildingType (생성자)

입력값으로 인스턴스의 시작 상태를 설정한다.

- **입력** `string name` — 대상 객체의 이름 또는 조회 키
- **출력** 생성한 `SpecialBuildingType` 인스턴스

## SpecialBuilding

특수 건물의 유형과 레벨·배정 인구를 보관한다.

| 함수 | 접근 |
| --- | --- |
| [[#SpecialBuilding (생성자)]] | `public` |

### SpecialBuilding (생성자)

입력값으로 인스턴스의 시작 상태를 설정한다.

- **입력** `SpecialBuildingType buildingType` — 생성·조회·발주할 건물 유형 정의 · `Province province` — 처리·표시할 지역 참조 또는 이름
- **출력** 생성한 `SpecialBuilding` 인스턴스
