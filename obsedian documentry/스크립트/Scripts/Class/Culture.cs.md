# Culture.cs

문화 이름과 특성 목록을 보관한다.

[대분류](../../../%EC%8A%A4%ED%81%AC%EB%A6%BD%ED%8A%B8%20%EB%8C%80%EB%B6%84%EB%A5%98.md) · [원본 C#](../../../../Assets/Scripts/Class/Culture.cs) · [관련 기능](../../../Province.md)

## 클래스와 형식

[[#Culture]] · [[#CultureTrait]]

## Culture

| 함수 | 접근 |
| --- | --- |
| [[#Culture (생성자)]] | `public` |
| [[#AddTrait]] | `public` |

### Culture (생성자)

입력값으로 인스턴스의 시작 상태를 설정한다.

- **입력** `string name` — 대상 객체의 이름 또는 조회 키
- **출력** 생성한 `Culture` 인스턴스

### AddTrait

문화에 특성을 추가한다.

- **입력** `CultureTrait trait` — 추가하거나 제거할 인물·문화 특성
- **출력** 없음

## CultureTrait

주요 멤버 `Name`
