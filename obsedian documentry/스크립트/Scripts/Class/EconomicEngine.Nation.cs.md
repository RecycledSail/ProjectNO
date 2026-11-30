# EconomicEngine.Nation.cs

주간 시장 관측가격으로 국가 생산가치를 집계한다.

[대분류](../../../%EC%8A%A4%ED%81%AC%EB%A6%BD%ED%8A%B8%20%EB%8C%80%EB%B6%84%EB%A5%98.md) · [원본 C#](../../../../Assets/Scripts/Class/EconomicEngine.Nation.cs) · [관련 기능](../../../GovernmentBudget.md)

## EconomicEngine

| 함수 | 접근 |
| --- | --- |
| [[#CalculateGDP]] | `public` |
| [[#UpdateGDPWeekly]] | `public` |

### CalculateGDP

국가 시장에 이번 주 새로 공급된 물량마다 관측가격을 곱해 합산한다. 관측가격은 공통 청산가 또는 이번 주 시작 가격이다.

- **입력** `Nation nation` — 조회·갱신·설정할 대상 국가
- **출력** `long` — 국가 시장의 주간 신규 공급 가치 합계

### UpdateGDPWeekly

국가별 GDP와 최근 4주 이력, 이동평균을 갱신한다.

- **입력** `IEnumerable<Nation> nations` — 일괄 처리 또는 초기화할 국가 목록
- **출력** 없음
