# ConstructionWeeklySimulation.cs

활성 공사를 모으고 임금과 자재 조건에 따라 건설사를 진행시킨다.

[대분류](../../../%EC%8A%A4%ED%81%AC%EB%A6%BD%ED%8A%B8%20%EB%8C%80%EB%B6%84%EB%A5%98.md) · [원본 C#](../../../../Assets/Scripts/Class/ConstructionWeeklySimulation.cs) · [관련 기능](../../../%EA%B1%B4%EC%84%A4%20%EC%9C%84%EC%9E%84%20%EC%8B%9C%EC%8A%A4%ED%85%9C%20%EC%84%A4%EA%B3%84.md)

## ConstructionWeeklySimulation

| 함수 | 접근 |
| --- | --- |
| [[#ActiveProjects]] | `public` |
| [[#ProgressPaidCompanies]] | `public` |
| [[#Process]] | `public` |

### ActiveProjects

국가 계약과 건설사 슬롯에서 활성 계약을 중복 없이 모은다.

- **입력** `IEnumerable<Nation> nations` — 일괄 처리 또는 초기화할 국가 목록 · `IEnumerable<Province> provinces` — 전체 또는 일괄 처리 대상 지역 목록
- **출력** `IReadOnlyList<ConstructionMandate>` — 아직 종료되지 않은 중복 없는 계약 목록

### ProgressPaidCompanies

임금 정산에 성공한 지역의 건설사를 진행시킨다.

- **입력** `IEnumerable<Province> provinces` — 전체 또는 일괄 처리 대상 지역 목록 · `IEnumerable<Province> paidProvinces` — 해당 주 임금 정산에 성공한 지역 목록 · `double weeklyManhoursPerLevel` — 건설회사 한 레벨이 주마다 제공할 기준 공수
- **출력** 없음

### Process

회사 슬롯 정리 → 국가별 대기 계약 재배정 → 임금 정산이 끝난 회사 진행 순서로 실행한다.

- **입력**
  - `IEnumerable<Nation> nations` — 일괄 처리 또는 초기화할 국가 목록
  - `IEnumerable<Province> provinces` — 전체 또는 일괄 처리 대상 지역 목록
  - `IEnumerable<Province> paidProvinces` — 해당 주 임금 정산에 성공한 지역 목록
  - `double weeklyManhoursPerLevel` — 건설회사 한 레벨이 주마다 제공할 기준 공수
- **출력** 없음
