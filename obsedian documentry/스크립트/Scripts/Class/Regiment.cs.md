# Regiment.cs

소속 국가, 위치, 상태와 분대 목록을 보관하고 병력·전투 능력을 집계한다.

[대분류](../../../%EC%8A%A4%ED%81%AC%EB%A6%BD%ED%8A%B8%20%EB%8C%80%EB%B6%84%EB%A5%98.md) · [원본 C#](../../../../Assets/Scripts/Class/Regiment.cs) · [관련 기능](../../../Regiment.md)

## 클래스와 형식

[[#RegimentState (열거형)]] · [[#Regiment]]

## RegimentState (열거형)

값 `IDLE`, `MOVE`, `BATTLE`

## Regiment

| 함수 | 접근 |
| --- | --- |
| [[#Regiment (생성자)]] | `public` |
| [[#GetUnitCount]] | `public` |
| [[#GetAttackPower]] | `public` |
| [[#GetDefensePower]] | `public` |
| [[#GetMoveSpeed]] | `public` |

### Regiment (생성자)

입력값으로 인스턴스의 시작 상태를 설정한다.

- **입력** `Nation nation` — 조회·갱신·설정할 대상 국가 · `string name` — 대상 객체의 이름 또는 조회 키 · `Province location` — 연대 위치나 오류 설명에 사용할 지역
- **출력** 생성한 `Regiment` 인스턴스

### GetUnitCount

분대 병력 수를 합산한다.

- **입력** 없음
- **출력** `int` — 연대에 속한 분대의 병력 합계

### GetAttackPower

분대의 공격력을 합산한다.

- **입력** 없음
- **출력** `double` — 병종의 단위 공격력과 병력을 곱해 더한 연대 공격력

### GetDefensePower

분대의 방어력을 합산한다.

- **입력** 없음
- **출력** `double` — 병종의 단위 방어력과 병력을 곱해 더한 연대 방어력

### GetMoveSpeed

편제 병종 중 가장 느린 속도를 구한다. 연대가 비어 있으면 0이다.

- **입력** 없음
- **출력** `double` — 비어 있으면 0, 그 외에는 가장 느린 병종 속도와 0.1 중 큰 값
