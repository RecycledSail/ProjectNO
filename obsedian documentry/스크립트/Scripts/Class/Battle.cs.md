# Battle.cs

공격·방어 연대와 전투 지역의 상태를 보관한다.

[대분류](../../../%EC%8A%A4%ED%81%AC%EB%A6%BD%ED%8A%B8%20%EB%8C%80%EB%B6%84%EB%A5%98.md) · [원본 C#](../../../../Assets/Scripts/Class/Battle.cs) · [관련 기능](../../../Regiment.md)

## Battle

| 함수 | 접근 |
| --- | --- |
| [[#Battle (생성자)]] | `public` |
| [[#AddAttackRegiment]] | `public` |
| [[#AddDefenseRegiment]] | `public` |
| [[#RemoveAttackRegiment]] | `public` |
| [[#RemoveDefenseRegiment]] | `public` |
| [[#GetAttackNumber]] | `public` |
| [[#GetDefenseNumber]] | `public` |
| [[#GetBattleAreaDesolation]] | `public` |
| [[#SetBattleAreaDesolation]] | `public` |
| [[#ChangeWinProbability]] | `public` |
| [[#Attack]] | `public` |

### Battle (생성자)

공격·방어 연대와 지역을 묶어 전투를 초기화한다.

- **입력** `List<Regiment> attackRegiments` — 공격측에 속한 연대 목록 · `List<Regiment> defenseRegiments` — 방어측에 속한 연대 목록 · `Province battleArea` — 전투가 진행되는 지역
- **출력** 생성한 `Battle` 인스턴스

### AddAttackRegiment

양 진영에 없는 연대를 공격측에 추가한다.

- **입력** `Regiment regiment` — 등록·표시·집계할 대상 연대
- **출력** `bool` — 개요의 작업이나 검사에 성공하면 `true`, 아니면 `false`

### AddDefenseRegiment

양 진영에 없는 연대를 방어측에 추가한다.

- **입력** `Regiment regiment` — 등록·표시·집계할 대상 연대
- **출력** `bool` — 개요의 작업이나 검사에 성공하면 `true`, 아니면 `false`

### RemoveAttackRegiment

공격측에서 연대를 제거한다.

- **입력** `Regiment regiment` — 등록·표시·집계할 대상 연대
- **출력** `bool` — 개요의 작업이나 검사에 성공하면 `true`, 아니면 `false`

### RemoveDefenseRegiment

방어측에서 연대를 제거한다.

- **입력** `Regiment regiment` — 등록·표시·집계할 대상 연대
- **출력** `bool` — 개요의 작업이나 검사에 성공하면 `true`, 아니면 `false`

### GetAttackNumber

공격측 병력의 합계를 구한다.

- **입력** 없음
- **출력** `int` — 공격측 연대들의 총 병력

### GetDefenseNumber

방어측 병력의 합계를 구한다.

- **입력** 없음
- **출력** `int` — 방어측 연대들의 총 병력

### GetBattleAreaDesolation

전투 지역의 황폐도를 읽는다. 지역이 없으면 0이다.

- **입력** 없음
- **출력** `int` — 전투 지역의 황폐도(0~100). 지역이 없으면 0

### SetBattleAreaDesolation

전투 지역의 황폐도를 설정한다.

- **입력** `int percent` — 지역 황폐도 등 설정할 백분율
- **출력** 없음

### ChangeWinProbability

변화량을 승리 확률에 더한다.

- **입력** `double add` — 승리 확률에 더하는 변화량
- **출력** `double` — 변화량을 더한 뒤의 승리 확률

### Attack

비어 있는 전투 메서드다. 일별 전투 계산은 `BattleManager`에서 실행한다.

- **입력** 없음
- **출력** 없음
