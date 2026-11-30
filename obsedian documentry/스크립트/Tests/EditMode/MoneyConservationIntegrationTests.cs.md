# MoneyConservationIntegrationTests.cs

경제 전반의 통화량 보존

[대분류](../../../%EC%8A%A4%ED%81%AC%EB%A6%BD%ED%8A%B8%20%EB%8C%80%EB%B6%84%EB%A5%98.md) · [원본 C#](../../../../Assets/Tests/EditMode/MoneyConservationIntegrationTests.cs) · [관련 기능](../../../EditMode%20%ED%85%8C%EC%8A%A4%ED%8A%B8%20%C2%B7%20%EA%B2%BD%EC%A0%9C%EC%99%80%20%EC%8B%9C%EC%9E%A5.md)

## 클래스와 형식

[[#MoneyConservationIntegrationTests]] · [[#MoneyConservationIntegrationTests.RepresentativeContext]]

## MoneyConservationIntegrationTests

| 함수 | 접근 |
| --- | --- |
| [[#ConfigureRepresentativeEconomyData]] | `public` |
| [[#RestoreRepresentativeEconomyData]] | `public` |
| [[#RepresentativeDomesticWeek_ConservesRegisteredSupplyAcrossEveryFlow]] | `public` |
| [[#PolicyIssuance_MintsOnceRedistributesAndAppliesEffectsExactly]] | `public` |
| [[#CreateRepresentativeContext]] | `private` |
| [[#AddPopulation]] | `private` |
| [[#NewBuildingType]] | `private` |
| [[#AddBuilding]] | `private` |
| [[#NewRecipe]] | `private` |
| [[#AddProduct]] | `private` |
| [[#RestoreInputInventory]] | `private` |
| [[#Product]] | `private` |
| [[#Initialize]] | `private` |
| [[#TransferProvinceProductionToNationMarket]] | `private` |
| [[#ProcessWeeklyMarket]] | `private` |
| [[#InvokeEconomicEngine]] | `private` |
| [[#AssertEveryStockEqualsRegisteredOwnedStock]] | `private` |
| [[#MarketProducts]] | `private` |
| [[#OwnedQuantity]] | `private` |
| [[#AssertAudit]] | `private` |
| [[#AssertPolicyTransfer]] | `private` |
| [[#TransactionIds]] | `private` |
| [[#Transactions]] | `private` |
| [[#AccountId]] | `private` |
| [[#Balance]] | `private` |
| [[#GetInt]] | `private` |
| [[#GetLong]] | `private` |
| [[#Call]] | `private` |
| [[#StaticDictionary]] | `private` |
| [[#SaveAndReplace]] | `private` |
| [[#RestoreEntries]] | `private` |

### ConfigureRepresentativeEconomyData

Configure Representative Economy Data 테스트 보조 작업을 처리한다.

- **입력** 없음
- **출력** 없음

### RestoreRepresentativeEconomyData

Representative Economy Data 테스트와 공유한 값 복원

- **입력** 없음
- **출력** 없음

### RepresentativeDomesticWeek_ConservesRegisteredSupplyAcrossEveryFlow

Conserves Registered Supply Across Every Flow 동작을 검증한다.

- **입력** 없음
- **출력** 반환값 없음. NUnit이 단언 성공 여부를 기록

### PolicyIssuance_MintsOnceRedistributesAndAppliesEffectsExactly

Mints Once Redistributes And Applies Effects Exactly 동작을 검증한다.

- **입력** 없음
- **출력** 반환값 없음. NUnit이 단언 성공 여부를 기록

### CreateRepresentativeContext

Representative Context 테스트 데이터 구성

- **입력** 없음
- **출력** `RepresentativeContext` — 계좌·시장·지역 등 테스트에 필요한 상태를 준비한 객체

### AddPopulation

Population 테스트 대상에 추가

- **입력**
  - `object province` — 처리·표시할 지역 참조 또는 이름
  - `string cultureName` — 테스트 집단에 줄 문화 이름
  - `int count` — 입력 데이터 수 또는 검사할 UI 수량 표시 컴포넌트
  - `long openingBalance` — 처음 등록할 계좌의 잔액
- **출력** `object` — 지역에 추가한 테스트 민족집단

### NewBuildingType

Building Type 테스트 인스턴스 생성

- **입력**
  - `string name` — 대상 객체의 이름 또는 조회 키
  - `Dictionary<string, int> requiredItems` — 품목별 테스트 투입재 필요량
  - `Dictionary<string, int> producedItems` — 테스트 레시피의 품목별 산출 수량
  - `long workerNeeded` — 해당 건물 한 레벨에 필요한 노동자 수
- **출력** `object` — 테스트용 건물 유형 정의

### AddBuilding

Building 테스트 대상에 추가

- **입력**
  - `object province` — 처리·표시할 지역 참조 또는 이름
  - `object buildingType` — 생성·조회·발주할 건물 유형 정의
  - `int level` — 건물이 시작할 레벨
  - `long workers` — 건물에 초기 설정하거나 검증할 노동자 수
- **출력** `object` — 테스트 지역에 추가한 건물

### NewRecipe

Recipe 테스트 인스턴스 생성

- **입력** `string name` — 대상 객체의 이름 또는 조회 키 · `long capital` — 건물 또는 계약에 제공할 시작 운영자금 · `int timeToBuild` — 테스트 레시피의 필요 건설 공수 (기본값 `1`)
- **출력** `object` — 지정한 초기 자본과 공사를 설정할 레시피

### AddProduct

Product 테스트 대상에 추가

- **입력** `object market` — 상품을 담는 시장 객체 또는 상품 상태 사전 · `string name` — 대상 객체의 이름 또는 조회 키 · `int price` — 상품에 설정하거나 비교할 테스트 기준 단가
- **출력** 없음

### RestoreInputInventory

Input Inventory 테스트와 공유한 값 복원

- **입력** `object building` — 처리 대상 지역 건물 · `IReadOnlyDictionary<string, long> quantities` — 품목 또는 주문별 반영 대상 수량
- **출력** 없음

### Product

Product 테스트 보조 작업을 처리한다.

- **입력** `object market` — 상품을 담는 시장 객체 또는 상품 상태 사전 · `string name` — 대상 객체의 이름 또는 조회 키
- **출력** `object` — 생성하거나 조회한 테스트 상품의 가격·재고 상태

### Initialize

Initialize 테스트 보조 작업을 처리한다.

- **입력** `object nation` — 조회·갱신·설정할 대상 국가 · `params object[] provinces` — 전체 또는 일괄 처리 대상 지역 목록
- **출력** 없음

### TransferProvinceProductionToNationMarket

Transfer Province Production To Nation Market 조건을 검사한다.

- **입력** `object nation` — 조회·갱신·설정할 대상 국가
- **출력** 없음

### ProcessWeeklyMarket

Process Weekly Market 테스트 보조 작업을 처리한다.

- **입력** `RepresentativeContext context` — 테스트 시나리오에서 공유하는 구매자·시장·원장 등의 상태
- **출력** `object` — 이번 주 시장 실행 결과 보고서

### InvokeEconomicEngine

Economic Engine 리플렉션으로 메서드 호출

- **입력** `string method` — 호출할 메서드 정보 또는 메서드 이름 · `params object[] arguments` — 리플렉션으로 전달할 순서대로 나열한 함수 인수
- **출력** 없음

### AssertEveryStockEqualsRegisteredOwnedStock

Every Stock Equals Registered Owned Stock 기대 조건 검사

- **입력** `RepresentativeContext context` — 테스트 시나리오에서 공유하는 구매자·시장·원장 등의 상태
- **출력** 없음

### MarketProducts

Market Products 테스트 보조 작업을 처리한다.

- **입력** `object market` — 상품을 담는 시장 객체 또는 상품 상태 사전
- **출력** `IEnumerable<object>` — 테스트의 국가·지역 시장 및 상품 조회 결과

### OwnedQuantity

Owned Quantity 테스트 보조 작업을 처리한다.

- **입력** `object product` — 거래·가격·재고를 처리할 상품 상태 · `string accountId` — 계좌의 고유 문자열 ID
- **출력** `int` — 특정 공급자 계좌가 보유한 상품 수량 합계

### AssertAudit

통화 원장의 감사 성공을 검사한다.

- **입력** `object ledger` — 해당 계좌와 거래를 소유하는 통화 원장 · `long expectedRegisteredBalance` — 계좌들을 합한 기대 잔액
- **출력** 없음

### AssertPolicyTransfer

Policy Transfer 기대 조건 검사

- **입력**
  - `object record` — 원장에 저장할 검증된 거래 기록
  - `long expectedAmount` — 검증에서 기대하는 금액
  - `object source` — 자재 이전 또는 잔액 계산의 출발 대상
  - `object destination` — 재고·계좌·지역을 이전할 대상
- **출력** 없음

### TransactionIds

Transaction Ids 테스트 보조 작업을 처리한다.

- **입력** `object record` — 원장에 저장할 검증된 거래 기록 · `string member` — 리플렉션으로 접근할 멤버 이름
- **출력** `List<string>` — 해당 거래 기록의 지불 또는 수령 계좌 ID 목록

### Transactions

Transactions 테스트 보조 작업을 처리한다.

- **입력** `object ledger` — 해당 계좌와 거래를 소유하는 통화 원장
- **출력** `List<object>` — 대상 원장에 기록된 거래 목록

### AccountId

계좌의 식별자를 읽는다.

- **입력** `object owner` — 해당 상태 또는 계획을 소유하는 객체
- **출력** `string` — 대상 주민 또는 계좌의 문자열 ID

### Balance

계좌의 잔액을 읽는다.

- **입력** `object owner` — 해당 상태 또는 계획을 소유하는 객체
- **출력** `long` — 테스트에서 기대값과 비교할 계좌 잔액

### GetInt

Int 테스트 값 조회

- **입력** `object instance` — 검사하거나 리플렉션으로 호출할 테스트 객체 · `string member` — 리플렉션으로 접근할 멤버 이름
- **출력** `int` — 지정한 객체나 형식에서 리플렉션으로 읽은 값

### GetLong

Long 테스트 값 조회

- **입력** `object instance` — 검사하거나 리플렉션으로 호출할 테스트 객체 · `string member` — 리플렉션으로 접근할 멤버 이름
- **출력** `long` — 지정한 객체나 형식에서 리플렉션으로 읽은 값

### Call

지정한 인스턴스 메서드를 리플렉션으로 호출한다.

- **입력** `object instance` — 검사하거나 리플렉션으로 호출할 테스트 객체 · `string method` — 호출할 메서드 정보 또는 메서드 이름 · `params object[] arguments` — 리플렉션으로 전달할 순서대로 나열한 함수 인수
- **출력** `object` — 리플렉션으로 호출한 메서드의 반환값

### StaticDictionary

테스트에서 접근할 정적 카탈로그 사전을 조회한다.

- **입력** `string fieldName` — 리플렉션으로 접근할 필드 이름
- **출력** `IDictionary` — 이름으로 조회한 전역 정적 사전

### SaveAndReplace

And Replace 복원할 값 보관

- **입력**
  - `IDictionary dictionary` — 조회하거나 변환할 테스트 사전
  - `IDictionary<string, object> previous` — 비교 기준값 또는 복원할 이전 전역 상태
  - `string key` — 배분 목록이나 사전의 항목 식별 키
  - `object replacement` — 기존 값과 바꿔 넣을 테스트 객체
- **출력** 없음

### RestoreEntries

Entries 테스트와 공유한 값 복원

- **입력** `IDictionary dictionary` — 조회하거나 변환할 테스트 사전 · `IReadOnlyDictionary<string, object> previous` — 비교 기준값 또는 복원할 이전 전역 상태 · `params string[] keys` — 조회하거나 순서를 비교할 사전 키 목록
- **출력** 없음

## MoneyConservationIntegrationTests.RepresentativeContext

| 함수 | 접근 |
| --- | --- |
| [[#RepresentativeContext (생성자)]] | `public` |

### RepresentativeContext (생성자)

비교나 실행에 쓸 테스트 데이터를 초기화한다.

- **입력**
  - `object nation` — 조회·갱신·설정할 대상 국가
  - `object province` — 처리·표시할 지역 참조 또는 이름
  - `object provinceMarket` — 지역에 연결하거나 검사할 테스트 시장
  - `object nationMarket` — 테스트 국가 시장 인스턴스
  - `object firstPopulation` — 첫 번째 테스트 민족집단
  - `object secondPopulation` — 두 번째 테스트 민족집단
  - `object producer` — 생산한 물량을 등록할 테스트 건물 또는 주체
  - `object constructionCompany` — 테스트 건물의 건설회사 여부 또는 회사 인스턴스
  - `object constructionBuildingType` — 시험 발주할 건물의 유형
  - `object inputSupplier` — 투입재를 공급할 테스트 판매자 계좌
  - `object ledger` — 해당 계좌와 거래를 소유하는 통화 원장
  - `object budget` — 주문에 사용할 금액 또는 화면이 편집하는 예산 정책
- **출력** 생성한 `RepresentativeContext` 인스턴스
