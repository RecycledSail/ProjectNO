# NamedPerson.cs

이름과 특성 목록을 보관한다.

[대분류](../../../%EC%8A%A4%ED%81%AC%EB%A6%BD%ED%8A%B8%20%EB%8C%80%EB%B6%84%EB%A5%98.md) · [원본 C#](../../../../Assets/Scripts/Class/NamedPerson.cs) · [관련 기능](../../../Province.md)

## NamedPerson

| 함수 | 접근 |
| --- | --- |
| [[#NamedPerson (생성자)]] | `public` |
| [[#AddTrait]] | `public` |
| [[#RemoveTrait]] | `public` |
| [[#FullName]] | `public` |

### NamedPerson (생성자)

입력값으로 인스턴스의 시작 상태를 설정한다.

- **입력**
  - `int id` — 객체를 식별하는 정수 또는 문자열
  - `string firstName` — 인물의 이름
  - `string lastName` — 인물의 성
  - `Species species` — 종족 설정이나 집단이 참조하는 종족
- **출력** 생성한 `NamedPerson` 인스턴스

### AddTrait

인물의 특성을 추가한다.

- **입력** `Trait trait` — 추가하거나 제거할 인물·문화 특성
- **출력** `bool` — 개요의 작업이나 검사에 성공하면 `true`, 아니면 `false`

### RemoveTrait

인물의 특성을 제거한다.

- **입력** `Trait trait` — 추가하거나 제거할 인물·문화 특성
- **출력** `bool` — 개요의 작업이나 검사에 성공하면 `true`, 아니면 `false`

### FullName

이름 구성요소를 하나의 문자열로 반환한다.

- **입력** 없음
- **출력** `string` — 이름과 성을 합친 표시 문자열
