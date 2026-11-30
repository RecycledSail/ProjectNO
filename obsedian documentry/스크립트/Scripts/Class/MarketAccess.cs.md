# MarketAccess.cs

수도 연결과 계좌 소유권을 기준으로 접근 가능한 시장을 정한다.

[대분류](../../../%EC%8A%A4%ED%81%AC%EB%A6%BD%ED%8A%B8%20%EB%8C%80%EB%B6%84%EB%A5%98.md) · [원본 C#](../../../../Assets/Scripts/Class/MarketAccess.cs) · [관련 기능](../../../%EA%B5%AD%EA%B0%80%20%EA%B3%B5%EC%9C%A0%EC%8B%9C%EC%9E%A5%20%EA%B2%BD%EB%A7%A4%EC%99%80%20%EA%B0%80%EA%B2%A9%20%ED%98%95%EC%84%B1.md)

## 클래스와 형식

[[#MarketAccessContext (구조체)]] · [[#MarketAccess]]

## MarketAccessContext (구조체)

| 함수 | 접근 |
| --- | --- |
| [[#MarketAccessContext (생성자)]] | `public` |

### MarketAccessContext (생성자)

시장 식별자와 상품 목록, 통화 원장을 함께 보관한다.

- **입력** `string stableId` — 입력 순서와 무관하게 대상을 구분하는 ID · `Dictionary<string, ProductState> products` — 상품명별 상태 또는 대상 상품 이름 목록 · `MoneyLedger ledger` — 해당 계좌와 거래를 소유하는 통화 원장
- **출력** 생성한 `MarketAccessContext` 인스턴스

## MarketAccess

| 함수 | 접근 |
| --- | --- |
| [[#TryResolve]] | `public` |

### TryResolve

수도와 도로로 연결된 지역은 국가 시장, 나머지는 지역 시장을 선택한다. 결과에는 선택된 시장의 상품 사전과 지역의 활성 원장이 같이 들어간다.

- **입력** `Province province` — 활성 원장과 수도 연결 여부로 시장을 고를 지역
- **출력** `bool` — 지역에 활성 원장이 있고 해당 모드의 시장을 찾으면 `true`. · `out MarketAccessContext context` — 찾은 시장의 ID·상품 사전·활성 원장
