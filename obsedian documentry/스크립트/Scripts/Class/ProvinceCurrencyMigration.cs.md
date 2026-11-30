# ProvinceCurrencyMigration.cs

중립 지역 편입 시 통화 장부와 시장 공급자 참조의 정합성을 유지한다.

[대분류](../../../%EC%8A%A4%ED%81%AC%EB%A6%BD%ED%8A%B8%20%EB%8C%80%EB%B6%84%EB%A5%98.md) · [원본 C#](../../../../Assets/Scripts/Class/ProvinceCurrencyMigration.cs) · [관련 기능](../../../%ED%99%94%ED%8F%90%20%EC%88%9C%ED%99%98%20%EB%B0%8F%20%EA%B2%BD%EC%A0%9C%20%EC%8B%9C%EC%8A%A4%ED%85%9C%20%EA%B5%AC%ED%98%84%20%ED%98%84%ED%99%A9.md)

## ProvinceCurrencyMigration

| 함수 | 접근 |
| --- | --- |
| [[#TryAbsorbNeutralProvince]] | `public` |
| [[#TryValidateMarketSupplierAccounts]] | `private` |

### TryAbsorbNeutralProvince

필요한 계좌를 검증하고 중립 원장을 국가 원장으로 이전한다.

- **입력** `Province province` — 처리·표시할 지역 참조 또는 이름 · `Nation destination` — 중립 지역의 경제 데이터와 소유권을 받을 대상 국가
- **출력** `bool` — 개요의 작업이나 검사에 성공하면 `true`, 아니면 `false` · `out string error` — 검증이나 정산에 실패한 구체적인 사유

### TryValidateMarketSupplierAccounts

지역 시장의 재고 공급자 계좌가 같은 원장에 속하는지 검사한다.

- **입력**
  - `Province province` — 처리·표시할 지역 참조 또는 이름
  - `MoneyLedger sourceLedger` — 흡수하거나 이전할 중립 지역 원장
  - `MoneyAccount sourceTreasury` — 이전 전 지역 원장의 금고 계좌
  - `HashSet<MoneyAccount> migratingActors` — 대상 원장으로 이동할 주체의 계좌 집합
- **출력** `bool` — 개요의 작업이나 검사에 성공하면 `true`, 아니면 `false` · `out string error` — 검증이나 정산에 실패한 구체적인 사유
