# User.cs

플레이어 식별자와 조종 국가를 연결한다.

[대분류](../../../%EC%8A%A4%ED%81%AC%EB%A6%BD%ED%8A%B8%20%EB%8C%80%EB%B6%84%EB%A5%98.md) · [원본 C#](../../../../Assets/Scripts/Class/User.cs) · [관련 기능](../../../%ED%94%84%EB%A1%9C%EC%A0%9D%ED%8A%B8%20%EA%B0%9C%EC%9A%94.md)

## User

| 함수 | 접근 |
| --- | --- |
| [[#User (생성자)]] | `public` |
| [[#GetCurrentBalance]] | `public` |

### User (생성자)

입력값으로 인스턴스의 시작 상태를 설정한다.

- **입력** `int id` — 객체를 식별하는 정수 또는 문자열 · `Nation nation` — 조회·갱신·설정할 대상 국가
- **출력** 생성한 `User` 인스턴스

### GetCurrentBalance

플레이어 국가의 현재 잔액을 읽는다.

- **입력** 없음
- **출력** `long` — 플레이어가 조종하는 국가의 국고 잔액
