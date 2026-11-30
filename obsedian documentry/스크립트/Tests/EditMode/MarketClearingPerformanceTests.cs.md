# MarketClearingPerformanceTests.cs

실제 공장 5,000곳의 주문 수집·청산·정산 측정

[대분류](../../../%EC%8A%A4%ED%81%AC%EB%A6%BD%ED%8A%B8%20%EB%8C%80%EB%B6%84%EB%A5%98.md) · [원본 C#](../../../../Assets/Tests/EditMode/MarketClearingPerformanceTests.cs) · [관련 기능](../../../EditMode%20%ED%85%8C%EC%8A%A4%ED%8A%B8%20%C2%B7%20%EA%B2%BD%EC%A0%9C%EC%99%80%20%EC%8B%9C%EC%9E%A5.md)

## 클래스와 형식

[[#MarketClearingPerformanceTests]] · [[#MarketClearingPerformanceTests.RepresentativeWorld]]

## MarketClearingPerformanceTests

| 함수 | 접근 |
| --- | --- |
| [[#TwoHundredProvinces_ReportCollectionPlanningAndSettlementForFiveThousandOrders]] | `public` |
| [[#CountOrdersInShortageBooks]] | `private` |
| [[#AssertUniformPrices]] | `private` |
| [[#AssertPlannedProductTotals]] | `private` |
| [[#AssertAudit]] | `private` |

### TwoHundredProvinces_ReportCollectionPlanningAndSettlementForFiveThousandOrders

Report Collection Planning And Settlement For Five Thousand Orders 동작을 검증한다.

- **입력** 없음
- **출력** 반환값 없음. NUnit이 단언 성공 여부를 기록

### CountOrdersInShortageBooks

`sorted` 값을 반환한다.

- **입력** `IList orders` — 청산 계획 또는 수령 검증에 사용하는 시장 주문 목록 · `object[] products` — 상품명별 상태 또는 대상 상품 이름 목록
- **출력** `int` — 공급 부족 상품에서 정렬 대상이 되는 주문 수

### AssertUniformPrices

Uniform Prices 기대 조건 검사

- **입력** `IList fills` — 체결된 주문과 수량·단가의 목록
- **출력** 없음

### AssertPlannedProductTotals

Planned Product Totals 기대 조건 검사

- **입력** `IList results` — 비교할 개별 처리 결과의 목록 · `object[] products` — 상품명별 상태 또는 대상 상품 이름 목록
- **출력** 없음

### AssertAudit

통화 원장의 감사 성공을 검사한다.

- **입력** `object ledger` — 해당 계좌와 거래를 소유하는 통화 원장 · `long expectedMoneySupply` — 원장에 기록돼야 하는 기대 통화량
- **출력** 없음

## MarketClearingPerformanceTests.RepresentativeWorld

| 함수 | 접근 |
| --- | --- |
| [[#RepresentativeWorld (생성자)]] | `public` |
| [[#CreateStartingBudgets]] | `public` |
| [[#TotalFactoryInputInventory]] | `public` |
| [[#Dispose]] | `public` |
| [[#CreateFactoryTypes]] | `private` |
| [[#CreateProducts]] | `private` |
| [[#RestoreRecipes]] | `private` |
| [[#StaticDictionary]] | `private` |

### RepresentativeWorld (생성자)

비교나 실행에 쓸 테스트 데이터를 초기화한다.

- **입력** 없음
- **출력** 생성한 `RepresentativeWorld` 인스턴스

### CreateStartingBudgets

Starting Budgets 테스트 데이터 구성

- **입력** 없음
- **출력** `IDictionary` — 구매자 계좌별 시작 예산 사전

### TotalFactoryInputInventory

Total Factory Input Inventory 테스트 보조 작업을 처리한다.

- **입력** 없음
- **출력** `int` — 공장들에 등록된 전체 투입재 수량

### Dispose

테스트에 사용한 리소스를 정리한다.

- **입력** 없음
- **출력** 없음

### CreateFactoryTypes

Factory Types 테스트 데이터 구성

- **입력** 없음
- **출력** `object[]` — 벤치마크 공장에 사용할 레시피별 건물 타입 배열

### CreateProducts

Products 테스트 데이터 구성

- **입력** `object nation` — 조회·갱신·설정할 대상 국가
- **출력** `object[]` — 테스트 상품 상태 목록

### RestoreRecipes

Recipes 테스트와 공유한 값 복원

- **입력** 없음
- **출력** 없음

### StaticDictionary

테스트에서 접근할 정적 카탈로그 사전을 조회한다.

- **입력** `string name` — 대상 객체의 이름 또는 조회 키
- **출력** `IDictionary` — 이름으로 조회한 전역 정적 사전
