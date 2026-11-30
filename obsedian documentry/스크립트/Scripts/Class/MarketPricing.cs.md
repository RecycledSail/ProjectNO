# MarketPricing.cs

입찰 한도가, 관측가격, 다음 주 기준가격 계산을 제공한다.

[대분류](../../../%EC%8A%A4%ED%81%AC%EB%A6%BD%ED%8A%B8%20%EB%8C%80%EB%B6%84%EB%A5%98.md) · [원본 C#](../../../../Assets/Scripts/Class/MarketPricing.cs) · [관련 기능](../../../%EA%B5%AD%EA%B0%80%20%EA%B3%B5%EC%9C%A0%EC%8B%9C%EC%9E%A5%20%EA%B2%BD%EB%A7%A4%EC%99%80%20%EA%B0%80%EA%B2%A9%20%ED%98%95%EC%84%B1.md)

## 클래스와 형식

[[#MarketPriceSettings]] · [[#MarketPriceCalculator]]

## MarketPriceSettings

| 함수 | 접근 |
| --- | --- |
| [[#MarketPriceSettings (생성자)]] | `public` |

### MarketPriceSettings (생성자)

가격 압력·한도·입찰 설정의 유효 범위를 검증해 보관한다.

- **입력** `int smoothingBasisPoints` — 수급 기반 목표가격을 반영하는 비율(bp) · `int maxWeeklyChangeBasisPoints` — 기준가격의 주간 변화 한도(bp)
- **출력** 생성한 `MarketPriceSettings` 인스턴스

## MarketPriceCalculator

| 함수 | 접근 |
| --- | --- |
| [[#CalculateMaximumBid]] | `public` |
| [[#UpperPrice]] | `private` |
| [[#ObservedPrice]] | `public` |
| [[#CalculateNextPrice]] | `public` |

### CalculateMaximumBid

주문 수량으로 나눈 가용 예산과 설정된 가격 상한 중 작은 값을 사용한다.

- **입력**
  - `int referencePrice` — 주문과 가격 변경의 기준 단가
  - `int quantity` — 한 번에 대금을 예약할 주문 수량
  - `long availableBudget` — 주문에 예약할 수 있는 잔액
  - `MarketPriceSettings settings` — 경매 기준 단가와 다음 주 가격에 적용할 상한·평활화 설정
- **출력** `int` — 예산과 가격 제한 안에서 지불할 수 있는 최고 단가

### UpperPrice

기준가격에 대한 최대 허용 가격을 계산한다.

- **입력** `int referencePrice` — 주문과 가격 변경의 기준 단가 · `MarketPriceSettings settings` — 경매 기준 단가와 다음 주 가격에 적용할 상한·평활화 설정
- **출력** `int` — 주간 변화 한도로 제한한 최대 단가

### ObservedPrice

이번 주 청산가격을 읽고 유효하지 않으면 이전 기준가격을 사용한다.

- **입력** `ProductState product` — 거래·가격·재고를 처리할 상품 상태
- **출력** `int` — 이번 주 청산가. 양수가 아니면 1 이상의 이전 기준가

### CalculateNextPrice

수급 비율을 가격 탄력성으로 조정하고 현재 가격과 가중 평균한다. 주간 변화 한도 안으로 제한한 뒤 1 이상의 정수로 반올림한다.

- **입력**
  - `int previousPrice` — 이번 주 시작 기준가격
  - `int requestedDemand` — 이번 주 유효 주문의 총 신청량. 미체결도 포함한다.
  - `int availableStock` — 체결에 쓸 수 있는 상품 재고 수량
  - `float elasticity` — 수급 변화에 대한 가격 민감도
  - `MarketPriceSettings settings` — 경매 기준 단가와 다음 주 가격에 적용할 상한·평활화 설정
- **출력** `int` — 다음 주 주문에서 쓸 1 이상의 정수 기준가격
