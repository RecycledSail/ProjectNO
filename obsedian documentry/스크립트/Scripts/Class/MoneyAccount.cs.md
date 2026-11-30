# MoneyAccount.cs

통화 원장에 등록할 계좌의 ID와 정수 잔액을 보관한다.

[대분류](../../../%EC%8A%A4%ED%81%AC%EB%A6%BD%ED%8A%B8%20%EB%8C%80%EB%B6%84%EB%A5%98.md) · [원본 C#](../../../../Assets/Scripts/Class/MoneyAccount.cs) · [관련 기능](../../../%ED%99%94%ED%8F%90%20%EC%88%9C%ED%99%98%20%EB%B0%8F%20%EA%B2%BD%EC%A0%9C%20%EC%8B%9C%EC%8A%A4%ED%85%9C%20%EA%B5%AC%ED%98%84%20%ED%98%84%ED%99%A9.md)

## MoneyAccount

| 함수 | 접근 |
| --- | --- |
| [[#MoneyAccount (생성자)]] | `public` |
| [[#ApplyDelta]] | `internal` |

### MoneyAccount (생성자)

입력값으로 인스턴스의 시작 상태를 설정한다.

- **입력** `string id` — 객체를 식별하는 정수 또는 문자열 · `long openingBalance` — 처음 등록할 계좌의 잔액 (기본값 `0`)
- **출력** 생성한 `MoneyAccount` 인스턴스

### ApplyDelta

잔액에 증감액을 적용한다.

- **입력** `long delta` — 잔액에 더할 증감액
- **출력** 없음
