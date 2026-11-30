# MarketInventory.cs

판매자 계좌별 양수 재고를 관리하고 비례 판매를 준비한다.

[대분류](../../../%EC%8A%A4%ED%81%AC%EB%A6%BD%ED%8A%B8%20%EB%8C%80%EB%B6%84%EB%A5%98.md) · [원본 C#](../../../../Assets/Scripts/Class/MarketInventory.cs) · [관련 기능](../../../%ED%99%94%ED%8F%90%20%EC%88%9C%ED%99%98%20%EB%B0%8F%20%EA%B2%BD%EC%A0%9C%20%EC%8B%9C%EC%8A%A4%ED%85%9C%20%EA%B5%AC%ED%98%84%20%ED%98%84%ED%99%A9.md)

## 클래스와 형식

[[#SupplierSale]] · [[#ProductInventory]]

## SupplierSale

| 함수 | 접근 |
| --- | --- |
| [[#SupplierSale (생성자)]] | `public` |

### SupplierSale (생성자)

공급자 계좌와 판매 수량을 묶는다.

- **입력** `MoneyAccount supplier` — 재고를 소유하고 판매대금을 받을 공급자 계좌 · `int quantity` — 주문·출고·추가할 상품 수량
- **출력** 생성한 `SupplierSale` 인스턴스

## ProductInventory

| 함수 | 접근 |
| --- | --- |
| [[#ProductInventory (생성자)]] | `public` |
| [[#Add]] | `internal` |
| [[#PlanSale]] | `internal` |
| [[#CommitSale]] | `internal` |
| [[#ValidateCanReceive]] | `internal` |
| [[#Clear]] | `internal` |
| [[#ValidateAddition]] | `private` |

### ProductInventory (생성자)

공급자별 재고 장부를 초기화한다.

- **입력** 없음
- **출력** 생성한 `ProductInventory` 인스턴스

### Add

검증한 공급량을 해당 판매자의 재고에 더한다.

- **입력** `MoneyAccount supplier` — 재고를 소유하고 판매대금을 받을 공급자 계좌 · `int amount` — 이체·구매·표시할 금액 또는 수량
- **출력** 없음

### PlanSale

재고를 가진 판매자에게 수량을 비례 배분한다. 출고 계획은 `CommitSale`로 반영할 때까지 공급자별 재고를 그대로 둔다.

- **입력** `int amount` — 이체·구매·표시할 금액 또는 수량
- **출력** `IReadOnlyList<SupplierSale>` — 공급자별로 빼야 할 판매 수량의 목록

### CommitSale

판매 계획과 현재 재고를 검증해 차감한다.

- **입력** `IReadOnlyList<SupplierSale> sale` — 판매자 계좌별로 차감할 물량 계획
- **출력** 없음

### ValidateCanReceive

새 공급량과 합계의 유효 범위를 검사한다.

- **입력** `IReadOnlyDictionary<MoneyAccount, int> incoming` — 공급자 계좌별로 추가할 재고 수량
- **출력** 없음

### Clear

공급자별 재고와 합계를 비운다.

- **입력** 없음
- **출력** 없음

### ValidateAddition

공급자·수량·기존 재고 합계의 갱신 가능성을 검사한다.

- **입력** `MoneyAccount supplier` — 재고를 소유하고 판매대금을 받을 공급자 계좌 · `int amount` — 이체·구매·표시할 금액 또는 수량
- **출력** 없음
