# MarketMacroStatisticsTests.cs

청산 관측가격과 GDP·물가지수

[대분류](../../../%EC%8A%A4%ED%81%AC%EB%A6%BD%ED%8A%B8%20%EB%8C%80%EB%B6%84%EB%A5%98.md) · [원본 C#](../../../../Assets/Tests/EditMode/MarketMacroStatisticsTests.cs) · [관련 기능](../../../EditMode%20%ED%85%8C%EC%8A%A4%ED%8A%B8%20%C2%B7%20%EA%B2%BD%EC%A0%9C%EC%99%80%20%EC%8B%9C%EC%9E%A5.md)

## MarketMacroStatisticsTests

| 함수 | 접근 |
| --- | --- |
| [[#SetUp]] | `public` |
| [[#TearDown]] | `public` |
| [[#CalculateGDP_UsesObservedClearingPriceInsteadOfNextReferencePrice]] | `public` |
| [[#CalculatePriceIndex_UsesClearingPriceAndLastPriceForUntradedProducts]] | `public` |
| [[#Products]] | `private` |
| [[#Product]] | `private` |

### SetUp

테스트 전 데이터와 원래 값을 준비한다.

- **입력** 없음
- **출력** 없음

### TearDown

테스트에 사용한 상태를 정리하고 원래 값을 복원한다.

- **입력** 없음
- **출력** 없음

### CalculateGDP_UsesObservedClearingPriceInsteadOfNextReferencePrice

Uses Observed Clearing Price Instead Of Next Reference Price 동작을 검증한다.

- **입력** 없음
- **출력** 반환값 없음. NUnit이 단언 성공 여부를 기록

### CalculatePriceIndex_UsesClearingPriceAndLastPriceForUntradedProducts

Uses Clearing Price And Last Price For Untraded Products 동작을 검증한다.

- **입력** 없음
- **출력** 반환값 없음. NUnit이 단언 성공 여부를 기록

### Products

Products 테스트 보조 작업을 처리한다.

- **입력** `object nation` — 조회·갱신·설정할 대상 국가
- **출력** `IDictionary` — 시장의 상품명별 상품 상태 사전

### Product

`product` 값을 반환한다.

- **입력**
  - `string name` — 대상 객체의 이름 또는 조회 키
  - `int price` — 상품에 설정하거나 비교할 테스트 기준 단가
  - `int lastPrice` — 테스트 상품의 이전 기준가격
  - `int lastClearingPrice` — 테스트 상품의 마지막 체결 단가
  - `int lastSupply` — 비교하거나 복원할 이번 주 신규 공급량
  - `int lastDemand` — 비교하거나 복원할 실제 체결 수요
- **출력** `object` — 생성하거나 조회한 테스트 상품의 가격·재고 상태
