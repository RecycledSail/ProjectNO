# Species.cs

종족 설정과 소비 카테고리 관련 데이터를 보관한다.

[대분류](../../../%EC%8A%A4%ED%81%AC%EB%A6%BD%ED%8A%B8%20%EB%8C%80%EB%B6%84%EB%A5%98.md) · [원본 C#](../../../../Assets/Scripts/Class/Species.cs) · [관련 기능](../../../Province.md)

## 클래스와 형식

[[#Species]] · [[#JobType]]

## Species

| 함수 | 접근 |
| --- | --- |
| [[#Species (생성자)]] | `public` |
| [[#Consume]] | `public` |

### Species (생성자)

입력값으로 인스턴스의 시작 상태를 설정한다.

- **입력** `string name` — 대상 객체의 이름 또는 조회 키
- **출력** 생성한 `Species` 인스턴스

### Consume

종족 소비 메서드로 선언되어 있다.

- **입력** `Market market` — 상품을 담는 시장 객체 또는 상품 상태 사전
- **출력** 없음

## JobType

주요 멤버 `name`, `literacyNeeded`, `salary`
