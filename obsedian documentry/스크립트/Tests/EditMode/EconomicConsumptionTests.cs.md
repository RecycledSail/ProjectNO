# EconomicConsumptionTests.cs

주민 상품 소비와 구매 정산

[대분류](../../../%EC%8A%A4%ED%81%AC%EB%A6%BD%ED%8A%B8%20%EB%8C%80%EB%B6%84%EB%A5%98.md) · [원본 C#](../../../../Assets/Tests/EditMode/EconomicConsumptionTests.cs) · [관련 기능](../../../EditMode%20%ED%85%8C%EC%8A%A4%ED%8A%B8%20%C2%B7%20%EA%B2%BD%EC%A0%9C%EC%99%80%20%EC%8B%9C%EC%9E%A5.md)

## 클래스와 형식

[[#EconomicConsumptionTests]] · [[#EconomicConsumptionTests.ConsumptionContext]]

## EconomicConsumptionTests

| 함수 | 접근 |
| --- | --- |
| [[#ConsumeFoodsWeekly_NationMarketChargesEachPopulationWithoutPoolingWealth]] | `public` |
| [[#ConsumeFoodsWeekly_NoAvailableFoodChangesLivingStandardButNotMoney]] | `public` |
| [[#ConsumeGoodsWeekly_ProvinceMarketSettlesIndividualPurchases]] | `public` |
| [[#WithCategory]] | `private` |
| [[#CreateNationalContext]] | `private` |
| [[#AddPopulation]] | `private` |
| [[#Initialize]] | `private` |
| [[#AddSeller]] | `private` |
| [[#AddProduct]] | `private` |
| [[#ConsumeFoods]] | `private` |
| [[#ConsumeGoods]] | `private` |
| [[#InvokeEngine]] | `private` |
| [[#Balance]] | `private` |
| [[#GetInt]] | `private` |
| [[#GetLong]] | `private` |

### ConsumeFoodsWeekly_NationMarketChargesEachPopulationWithoutPoolingWealth

Nation Market Charges Each Population Without Pooling Wealth 동작을 검증한다.

- **입력** 없음
- **출력** 반환값 없음. NUnit이 단언 성공 여부를 기록

### ConsumeFoodsWeekly_NoAvailableFoodChangesLivingStandardButNotMoney

No Available Food Changes Living Standard But Not Money 동작을 검증한다.

- **입력** 없음
- **출력** 반환값 없음. NUnit이 단언 성공 여부를 기록

### ConsumeGoodsWeekly_ProvinceMarketSettlesIndividualPurchases

Province Market Settles Individual Purchases 동작을 검증한다.

- **입력** 없음
- **출력** 반환값 없음. NUnit이 단언 성공 여부를 기록

### WithCategory

`categories[category]`을 갱신한다.

- **입력** `string category` — 수요를 계산하거나 구매할 상품 카테고리 이름 · `string product` — 거래·가격·재고를 처리할 상품 상태 · `Action test` — 예외나 상태를 확인하면서 실행할 테스트 동작
- **출력** 없음

### CreateNationalContext

National Context 테스트 데이터 구성

- **입력** `string product` — 거래·가격·재고를 처리할 상품 상태
- **출력** `ConsumptionContext` — 계좌·시장·지역 등 테스트에 필요한 상태를 준비한 객체

### AddPopulation

Population 테스트 대상에 추가

- **입력**
  - `object province` — 처리·표시할 지역 참조 또는 이름
  - `string cultureName` — 테스트 집단에 줄 문화 이름
  - `int count` — 입력 데이터 수 또는 검사할 UI 수량 표시 컴포넌트
  - `long balance` — 테스트 계좌의 시작 또는 검증 대상 잔액
  - `double livingStandard` — 테스트 집단에 설정할 초기 생활수준
- **출력** `object` — 지역에 추가한 테스트 민족집단

### Initialize

`context.Ledger` · `context.Treasury`을 갱신한다.

- **입력** `ConsumptionContext context` — 테스트 시나리오에서 공유하는 구매자·시장·원장 등의 상태 · `params object[] populations` — 주민 주문 참여 자격을 검사할 민족집단 목록
- **출력** 없음

### AddSeller

Seller 테스트 대상에 추가

- **입력** `ConsumptionContext context` — 테스트 시나리오에서 공유하는 구매자·시장·원장 등의 상태 · `string id` — 객체를 식별하는 정수 또는 문자열
- **출력** `object` — 원장에 등록한 테스트 판매자 계좌

### AddProduct

Product 테스트 대상에 추가

- **입력**
  - `object market` — 상품을 담는 시장 객체 또는 상품 상태 사전
  - `string name` — 대상 객체의 이름 또는 조회 키
  - `object seller` — 판매대금을 받을 테스트 판매자 계좌
  - `int quantity` — 주문·출고·추가할 상품 수량
- **출력** `object` — 해당 시장에 등록한 상품 상태

### ConsumeFoods

`InvokeEngine("ConsumeFoodsWeekly", province, connectedToCapital)` 값을 반환한다.

- **입력** `object province` — 처리·표시할 지역 참조 또는 이름 · `bool connectedToCapital` — 테스트 지역의 수도 연결 여부
- **출력** 없음

### ConsumeGoods

Consume Goods 테스트 보조 작업을 처리한다.

- **입력** `object province` — 처리·표시할 지역 참조 또는 이름 · `string category` — 수요를 계산하거나 구매할 상품 카테고리 이름 · `bool connectedToCapital` — 테스트 지역의 수도 연결 여부
- **출력** 없음

### InvokeEngine

Engine 리플렉션으로 메서드 호출

- **입력** `string method` — 호출할 메서드 정보 또는 메서드 이름 · `params object[] arguments` — 리플렉션으로 전달할 순서대로 나열한 함수 인수
- **출력** 없음

### Balance

계좌의 잔액을 읽는다.

- **입력** `object populationOrAccount` — 계좌 ID를 읽을 주민 또는 계좌
- **출력** `long` — 테스트에서 기대값과 비교할 계좌 잔액

### GetInt

Int 테스트 값 조회

- **입력** `object instance` — 검사하거나 리플렉션으로 호출할 테스트 객체 · `string member` — 리플렉션으로 접근할 멤버 이름
- **출력** `int` — 지정한 객체나 형식에서 리플렉션으로 읽은 값

### GetLong

Long 테스트 값 조회

- **입력** `object instance` — 검사하거나 리플렉션으로 호출할 테스트 객체 · `string member` — 리플렉션으로 접근할 멤버 이름
- **출력** `long` — 지정한 객체나 형식에서 리플렉션으로 읽은 값

## EconomicConsumptionTests.ConsumptionContext

| 함수 | 접근 |
| --- | --- |
| [[#ConsumptionContext (생성자)]] | `public` |

### ConsumptionContext (생성자)

비교나 실행에 쓸 테스트 데이터를 초기화한다.

- **입력** `object nation` — 조회·갱신·설정할 대상 국가 · `object province` — 처리·표시할 지역 참조 또는 이름 · `object provinceMarket` — 지역에 연결하거나 검사할 테스트 시장
- **출력** 생성한 `ConsumptionContext` 인스턴스
