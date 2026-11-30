# Squad.cs

분대의 병종, 정원, 현재 병력을 관리한다.

[대분류](../../../%EC%8A%A4%ED%81%AC%EB%A6%BD%ED%8A%B8%20%EB%8C%80%EB%B6%84%EB%A5%98.md) · [원본 C#](../../../../Assets/Scripts/Class/Squad.cs) · [관련 기능](../../../Regiment.md)

## Squad

| 함수 | 접근 |
| --- | --- |
| [[#Squad (unitType)]] | `public` |
| [[#Squad (unitType, capacity, population)]] | `public` |
| [[#UpgradeCapacity]] | `public` |
| [[#DowngradeCapacity]] | `public` |
| [[#SetPopulation]] | `public` |

### Squad (unitType)

입력값으로 인스턴스의 시작 상태를 설정한다.

- **입력** `UnitType unitType` — 분대가 사용하는 병종 정의
- **출력** 생성한 `Squad` 인스턴스

### Squad (unitType, capacity, population)

입력값으로 인스턴스의 시작 상태를 설정한다.

- **입력** `UnitType unitType` — 분대가 사용하는 병종 정의 · `int capacity` — 분대 정원 · `int population` — 분대의 현재 병력 수
- **출력** 생성한 `Squad` 인스턴스

### UpgradeCapacity

분대 정원을 늘린다.

- **입력** 없음
- **출력** 없음

### DowngradeCapacity

분대 정원을 줄인다.

- **입력** 없음
- **출력** `bool` — 개요의 작업이나 검사에 성공하면 `true`, 아니면 `false`

### SetPopulation

현재 병력 수를 설정한다.

- **입력** `int population` — 분대의 현재 병력 수
- **출력** 없음
