# UnitType.cs

병종의 전투 능력과 이동 속도 등 정적 정의를 보관한다.

[대분류](../../../%EC%8A%A4%ED%81%AC%EB%A6%BD%ED%8A%B8%20%EB%8C%80%EB%B6%84%EB%A5%98.md) · [원본 C#](../../../../Assets/Scripts/Class/UnitType.cs) · [관련 기능](../../../Regiment.md)

## UnitType

| 함수 | 접근 |
| --- | --- |
| [[#UnitType (생성자)]] | `public` |

### UnitType (생성자)

입력값으로 인스턴스의 시작 상태를 설정한다.

- **입력**
  - `int id` — 객체를 식별하는 정수 또는 문자열
  - `string name` — 대상 객체의 이름 또는 조회 키
  - `double attackPerUnit` — 병력 한 명당 공격력
  - `double defensePerUnit` — 병력 한 명당 방어력
  - `double moveSpeedPerUnit` — 병종의 단위 이동 속도
- **출력** 생성한 `UnitType` 인스턴스
