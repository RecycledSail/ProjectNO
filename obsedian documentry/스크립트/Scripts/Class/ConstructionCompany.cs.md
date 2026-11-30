# ConstructionCompany.cs

건설사 레벨을 슬롯 수로 사용하며, 슬롯별 계약에 공수를 배분한다.

[대분류](../../../%EC%8A%A4%ED%81%AC%EB%A6%BD%ED%8A%B8%20%EB%8C%80%EB%B6%84%EB%A5%98.md) · [원본 C#](../../../../Assets/Scripts/Class/ConstructionCompany.cs) · [관련 기능](../../../%EA%B1%B4%EC%84%A4%20%EC%9C%84%EC%9E%84%20%EC%8B%9C%EC%8A%A4%ED%85%9C%20%EC%84%A4%EA%B3%84.md)

## ConstructionCompanyBuilding

| 함수 | 접근 |
| --- | --- |
| [[#ConstructionCompanyBuilding (생성자)]] | `public` |
| [[#TryAssign]] | `public` |
| [[#ReleaseUnavailableProjects]] | `internal` |
| [[#ProgressWeekly]] | `public` |

### ConstructionCompanyBuilding (생성자)

입력값으로 인스턴스의 시작 상태를 설정한다.

- **입력** `BuildingType buildingType` — 생성·조회·발주할 건물 유형 정의 · `Province province` — 처리·표시할 지역 참조 또는 이름 · `int companyLevel` — 건설회사의 시작 레벨과 슬롯 수
- **출력** 생성한 `ConstructionCompanyBuilding` 인스턴스

### TryAssign

빈 슬롯에 계약을 연결한다.

- **입력** `ConstructionMandate mandate` — 발주 또는 진행 중인 건설 계약
- **출력** `bool` — 빈 슬롯과 계약을 연결했으면 `true`.

### ReleaseUnavailableProjects

종료됐거나 국가 목록에서 빠진 계약을 정리한다. 확보 자재로 진행할 수 없는 계약은 진행 상태를 보존한 채 다시 대기한다.

- **입력** 없음
- **출력** 없음

### ProgressWeekly

슬롯 순서로 가용 공수를 적용하고 종료 계약을 제거한다.

- **입력** `double weeklyManhoursPerLevel` — 건설회사 한 레벨이 주마다 제공할 기준 공수
- **출력** 없음
