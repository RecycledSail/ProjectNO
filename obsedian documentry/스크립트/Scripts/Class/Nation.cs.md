# Nation.cs

국가의 영토·외교·군대·시장·재정·건설 발주를 관리한다.

[대분류](../../../%EC%8A%A4%ED%81%AC%EB%A6%BD%ED%8A%B8%20%EB%8C%80%EB%B6%84%EB%A5%98.md) · [원본 C#](../../../../Assets/Scripts/Class/Nation.cs) · [관련 기능](../../../Nation.md)

## Nation

| 함수 | 접근 |
| --- | --- |
| [[#Nation (id, name, researches)]] | `public` |
| [[#Nation (id, name, researches, initialBalance)]] | `public` |
| [[#HasProvinces]] | `public` |
| [[#CanAddProvince]] | `internal` |
| [[#AddProvinces]] | `public` |
| [[#RemoveProvinces]] | `public` |
| [[#AddRegiment]] | `public` |
| [[#SimulateWeeklyTurn]] | `public` |
| [[#PlaceConstructionMandate]] | `public` |
| [[#CanPlaceConstructionMandate]] | `public` |
| [[#TryPrepareConstruction]] | `private` |
| [[#IsConstructionQueued]] | `public` |
| [[#RetryPendingConstructionMandates]] | `public` |
| [[#TryAssignConstructionCompany]] | `private` |
| [[#AddSpecialBuildingToQueue]] | `public` |

### Nation (id, name, researches)

입력값으로 인스턴스의 시작 상태를 설정한다.

- **입력** `int id` — 객체를 식별하는 정수 또는 문자열 · `string name` — 대상 객체의 이름 또는 조회 키 · `List<ResearchNode> researches` — 연결 가능한 연구 노드 목록
- **출력** 생성한 `Nation` 인스턴스

### Nation (id, name, researches, initialBalance)

입력값으로 인스턴스의 시작 상태를 설정한다.

- **입력**
  - `int id` — 객체를 식별하는 정수 또는 문자열
  - `string name` — 대상 객체의 이름 또는 조회 키
  - `List<ResearchNode> researches` — 연결 가능한 연구 노드 목록
  - `long initialBalance` — 계좌나 경제 주체에 지정하는 시작 잔액
- **출력** 생성한 `Nation` 인스턴스

### HasProvinces

해당 지역을 국가가 보유했는지 확인한다.

- **입력** `Province province` — 처리·표시할 지역 참조 또는 이름
- **출력** `bool` — 조건을 충족하면 `true`, 그렇지 않으면 `false`

### CanAddProvince

지역이 국가에 합류할 수 있는 조건을 확인한다.

- **입력** `Province province` — 처리·표시할 지역 참조 또는 이름
- **출력** `bool` — 조건을 충족하면 `true`, 그렇지 않으면 `false`

### AddProvinces

자체 원장이 없는 무소속 지역을 국가 목록에 추가하고 소유권을 연결한다.

- **입력** `Province province` — 처리·표시할 지역 참조 또는 이름
- **출력** `bool` — 개요의 작업이나 검사에 성공하면 `true`, 아니면 `false`

### RemoveProvinces

지역을 국가와 분리하고 목록에서 제거한다.

- **입력** `Province province` — 처리·표시할 지역 참조 또는 이름
- **출력** `bool` — 개요의 작업이나 검사에 성공하면 `true`, 아니면 `false`

### AddRegiment

값이 있는 연대를 국가의 연대 목록에 추가한다.

- **입력** `Regiment regiment` — 등록·표시·집계할 대상 연대
- **출력** `bool` — 개요의 작업이나 검사에 성공하면 `true`, 아니면 `false`

### SimulateWeeklyTurn

미배정 건설 계약의 회사 배정을 다시 시도한다.

- **입력** 없음
- **출력** 없음

### PlaceConstructionMandate

유효한 레시피와 예치액을 먼저 정한 뒤 공사비와 운영자금을 예치한다. 생성한 계약을 국가 목록에 넣고 회사 배정을 시도한다.

- **입력** `BuildingType buildingType` — 신축하거나 증설할 일반 건물 유형 · `Province targetProvince` — 발주 국가가 보유한 시공 부지
- **출력** `ConstructionMandate` — 생성한 건설 계약. 검증·예치에 실패하면 `null`

### CanPlaceConstructionMandate

계약을 발주할 수 있는지 검사하고 실패 이유를 제공한다.

- **입력** `BuildingType buildingType` — 생성·조회·발주할 건물 유형 정의 · `Province targetProvince` — 공사의 부지 또는 작업 대상 지역
- **출력** `bool` — 계약을 시작할 조건을 모두 만족하면 `true`. · `out string error` — 검증이나 정산에 실패한 구체적인 사유

### TryPrepareConstruction

발주할 국가·부지·건물과 같은 유형의 활성 계약을 대조한다. 소유권, 레시피, 원장, 잔액 조건을 모두 만족할 때 레시피와 예치액을 제공한다.

- **입력** `BuildingType buildingType` — 생성·조회·발주할 건물 유형 정의 · `Province targetProvince` — 공사의 부지 또는 작업 대상 지역
- **출력**
  - `bool` — 부지·소유권·자금 조건 검증을 통과했으면 `true`.
  - `out BuildingRecipe recipe` — 기간·운영자금·필요 자재 및 공사대금이 검증된 레시피
  - `out long escrowAmount` — 발주자가 예치해야 하는 공사비와 운영자금의 합계
  - `out string error` — 발주가 거부된 구체적인 이유

### IsConstructionQueued

같은 지역·건물 유형의 활성 계약이 있는지 확인한다.

- **입력** `BuildingType buildingType` — 생성·조회·발주할 건물 유형 정의 · `Province targetProvince` — 공사의 부지 또는 작업 대상 지역
- **출력** `bool` — 조건을 충족하면 `true`, 그렇지 않으면 `false`

### RetryPendingConstructionMandates

대기 계약을 순서대로 재배정한다.

- **입력** 없음
- **출력** 없음

### TryAssignConstructionCompany

부지 자체와 인접 지역을 순회한다. 타국 지역은 제외하고 대상 지역의 건설회사에 차례로 슬롯 배정을 요청한다.

- **입력** `ConstructionMandate mandate` — 발주 또는 진행 중인 건설 계약
- **출력** `bool` — 개요의 작업이나 검사에 성공하면 `true`, 아니면 `false`

### AddSpecialBuildingToQueue

특수 건물의 남은 공수를 레시피의 건설 시간으로 설정한다.

- **입력** `SpecialBuilding building` — 처리 대상 지역 건물
- **출력** 없음
