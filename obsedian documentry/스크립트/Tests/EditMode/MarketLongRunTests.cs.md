# MarketLongRunTests.cs

52주 시장 시뮬레이션의 결정성과 불변 조건

[대분류](../../../%EC%8A%A4%ED%81%AC%EB%A6%BD%ED%8A%B8%20%EB%8C%80%EB%B6%84%EB%A5%98.md) · [원본 C#](../../../../Assets/Tests/EditMode/MarketLongRunTests.cs) · [관련 기능](../../../EditMode%20%ED%85%8C%EC%8A%A4%ED%8A%B8%20%C2%B7%20%EA%B2%BD%EC%A0%9C%EC%99%80%20%EC%8B%9C%EC%9E%A5.md)

## 클래스와 형식

[[#MarketLongRunTests]] · [[#MarketLongRunTests.LongRunWorld]] · [[#MarketLongRunTests.MarketProduct]] · [[#MarketLongRunTests.RunOutcome]]

## MarketLongRunTests

| 함수 | 접근 |
| --- | --- |
| [[#SetUp]] | `public` |
| [[#TearDown]] | `public` |
| [[#FiftyTwoWeeks_PreserveInvariantsAndObservableStateWhenEnumerationIsReversed]] | `public` |
| [[#RunWorld]] | `private` |
| [[#SaveRecipe]] | `private` |
| [[#ReportIds]] | `private` |
| [[#Get]] | `private` |
| [[#Set]] | `private` |
| [[#StaticDictionary]] | `private` |

### SetUp

테스트 전 데이터와 원래 값을 준비한다.

- **입력** 없음
- **출력** 없음

### TearDown

테스트에 사용한 상태를 정리하고 원래 값을 복원한다.

- **입력** 없음
- **출력** 없음

### FiftyTwoWeeks_PreserveInvariantsAndObservableStateWhenEnumerationIsReversed

Preserve Invariants And Observable State When Enumeration Is Reversed 동작을 검증한다.

- **입력** 없음
- **출력** 반환값 없음. NUnit이 단언 성공 여부를 기록

### RunWorld

Run World 테스트 보조 작업을 처리한다.

- **입력** `bool reverse` — 입력 순서를 역순으로 바꾸어 실행할지 여부
- **출력** `RunOutcome` — 주별 상태 관측과 첫 두 주 생산량·시장 접근 결과

### SaveRecipe

Recipe 복원할 값 보관

- **입력** `string name` — 대상 객체의 이름 또는 조회 키
- **출력** 없음

### ReportIds

Report Ids 테스트 보조 작업을 처리한다.

- **입력** `object report` — 주간 시장 처리에서 얻은 보고서 · `string member` — 리플렉션으로 접근할 멤버 이름
- **출력** `IReadOnlyList<string>` — 주간 보고서에서 가져온 성공 또는 실패 시장 ID 목록

### Get

`ReflectionTestHelpers.Get(instance, member)` 값을 반환한다.

- **입력** `object instance` — 검사하거나 리플렉션으로 호출할 테스트 객체 · `string member` — 리플렉션으로 접근할 멤버 이름
- **출력** `object` — 지정한 객체나 형식에서 리플렉션으로 읽은 값

### Set

`ReflectionTestHelpers.Set(instance, member, value)` 값을 반환한다.

- **입력** `object instance` — 검사하거나 리플렉션으로 호출할 테스트 객체 · `string member` — 리플렉션으로 접근할 멤버 이름 · `object value` — 검증·변환·할당할 값
- **출력** 없음

### StaticDictionary

테스트에서 접근할 정적 카탈로그 사전을 조회한다.

- **입력** `string name` — 대상 객체의 이름 또는 조회 키
- **출력** `IDictionary` — 이름으로 조회한 전역 정적 사전

## MarketLongRunTests.LongRunWorld

| 함수 | 접근 |
| --- | --- |
| [[#LongRunWorld (생성자)]] | `public` |
| [[#RunWeek]] | `public` |
| [[#AssertInvariants]] | `public` |
| [[#Observe]] | `public` |
| [[#Dispose]] | `public` |
| [[#AddProvince]] | `private` |
| [[#AddPopulation]] | `private` |
| [[#AddFactory]] | `private` |
| [[#AddProducer]] | `private` |
| [[#AddConstructionCompany]] | `private` |
| [[#PlaceProject]] | `private` |
| [[#AddNationalProduct]] | `private` |
| [[#AddLocalProduct]] | `private` |
| [[#AddProduct]] | `private` |
| [[#TransferConnectedProduction]] | `private` |
| [[#NationalProduct]] | `private` |
| [[#Products]] | `private` |
| [[#MarketProducts]] | `private` |
| [[#Buildings]] | `private` |
| [[#Accounts]] | `private` |
| [[#ProductObservation]] | `private` |
| [[#DictionaryObservation]] | `private` |
| [[#ProductInt]] | `private` |
| [[#NewBuildingType]] | `private` |
| [[#InstallRecipe]] | `private` |
| [[#CreateProvinceSet]] | `private` |

### LongRunWorld (생성자)

비교나 실행에 쓸 테스트 데이터를 초기화한다.

- **입력** 없음
- **출력** 생성한 `LongRunWorld` 인스턴스

### RunWeek

Run Week 조건을 검사한다.

- **입력** `int week` — 임금 또는 시장 처리를 식별하는 주간 번호 · `bool reverse` — 입력 순서를 역순으로 바꾸어 실행할지 여부
- **출력** `object` — 당주 시장에서 생성한 처리 보고서

### AssertInvariants

Invariants 기대 조건 검사

- **입력** `int week` — 임금 또는 시장 처리를 식별하는 주간 번호
- **출력** 없음

### Observe

Observe 테스트 보조 작업을 처리한다.

- **입력** `int week` — 임금 또는 시장 처리를 식별하는 주간 번호 · `object report` — 주간 시장 처리에서 얻은 보고서
- **출력** `string` — 한 주의 계좌·상품·인구·공장·계약 상태를 비교할 문자열

### Dispose

테스트에 사용한 리소스를 정리한다.

- **입력** 없음
- **출력** 없음

### AddProvince

Province 테스트 대상에 추가

- **입력** `int id` — 객체를 식별하는 정수 또는 문자열 · `string name` — 대상 객체의 이름 또는 조회 키 · `bool connected` — 테스트 지역을 수도와 연결할지 여부
- **출력** `object` — 테스트 국가에 연결한 지역

### AddPopulation

Population 테스트 대상에 추가

- **입력**
  - `int provinceIndex` — 테스트 지역 배열에서 선택할 위치
  - `string cultureName` — 테스트 집단에 줄 문화 이름
  - `int count` — 입력 데이터 수 또는 검사할 UI 수량 표시 컴포넌트
  - `long balance` — 테스트 계좌의 시작 또는 검증 대상 잔액
- **출력** `object` — 지역에 추가한 테스트 민족집단

### AddFactory

Factory 테스트 대상에 추가

- **입력** 없음
- **출력** `object` — 테스트 지역에 레시피와 함께 추가한 공장

### AddProducer

Producer 테스트 대상에 추가

- **입력** 없음
- **출력** 없음

### AddConstructionCompany

Construction Company 테스트 대상에 추가

- **입력** 없음
- **출력** 없음

### PlaceProject

Place Project 조건을 검사한다.

- **입력** 없음
- **출력** `object` — 시나리오에 발주한 검증 대상 공사 계약

### AddNationalProduct

National Product 테스트 대상에 추가

- **입력** `string name` — 대상 객체의 이름 또는 조회 키 · `int price` — 상품에 설정하거나 비교할 테스트 기준 단가 · `int stock` — 개별 상품에 설정하거나 비교할 보유 수량
- **출력** `object` — 국가 시장에 등록한 상품 상태

### AddLocalProduct

Local Product 테스트 대상에 추가

- **입력**
  - `int provinceIndex` — 테스트 지역 배열에서 선택할 위치
  - `string name` — 대상 객체의 이름 또는 조회 키
  - `int price` — 상품에 설정하거나 비교할 테스트 기준 단가
  - `int stock` — 개별 상품에 설정하거나 비교할 보유 수량
- **출력** `object` — 지역 시장에 등록한 상품 상태

### AddProduct

Product 테스트 대상에 추가

- **입력**
  - `object market` — 상품을 담는 시장 객체 또는 상품 상태 사전
  - `string name` — 대상 객체의 이름 또는 조회 키
  - `int price` — 상품에 설정하거나 비교할 테스트 기준 단가
  - `int stock` — 개별 상품에 설정하거나 비교할 보유 수량
- **출력** `object` — 해당 시장에 등록한 상품 상태

### TransferConnectedProduction

`national[name]`을 갱신한다.

- **입력** `object province` — 처리·표시할 지역 참조 또는 이름 · `bool reverse` — 입력 순서를 역순으로 바꾸어 실행할지 여부
- **출력** 없음

### NationalProduct

`((IDictionary)Get(Get(nation, "market"), "Products"))[name]` 값을 반환한다.

- **입력** `string name` — 대상 객체의 이름 또는 조회 키
- **출력** `object` — 국가 시장에서 조회한 상품 상태

### Products

`MarketProducts().Select(item => item.Product).Distinct()` 값을 반환한다.

- **입력** 없음
- **출력** `IEnumerable<object>` — 시장의 상품명별 상품 상태 사전

### MarketProducts

Market Products 테스트 보조 작업을 처리한다.

- **입력** 없음
- **출력** `IEnumerable<MarketProduct>` — 테스트의 국가·지역 시장 및 상품 조회 결과

### Buildings

Buildings 테스트 보조 작업을 처리한다.

- **입력** 없음
- **출력** `IEnumerable<object>` — 테스트 지역에 설치한 건물들의 열거

### Accounts

Accounts 테스트 보조 작업을 처리한다.

- **입력** 없음
- **출력** `IEnumerable<object>` — 비교하거나 등록할 테스트 계좌 열거

### ProductObservation

Product Observation 테스트 보조 작업을 처리한다.

- **입력** `string marketId` — 보고서·주문에서 사용할 테스트 시장 ID · `string name` — 대상 객체의 이름 또는 조회 키 · `object product` — 거래·가격·재고를 처리할 상품 상태
- **출력** `string` — 주간 가격·공급·수요·재고를 비교할 상품 상태 문자열

### DictionaryObservation

Dictionary Observation 테스트 보조 작업을 처리한다.

- **입력** `object dictionary` — 조회하거나 변환할 테스트 사전
- **출력** `string` — 결정성 검증에 쓰는 사전 정렬 결과 문자열

### ProductInt

`(int)Get(product, member)` 값을 반환한다.

- **입력** `object product` — 거래·가격·재고를 처리할 상품 상태 · `string member` — 리플렉션으로 접근할 멤버 이름
- **출력** `int` — 상품의 통계를 지정 멤버 이름으로 읽은 정수

### NewBuildingType

Building Type 테스트 인스턴스 생성

- **입력** `string name` — 대상 객체의 이름 또는 조회 키 · `long workerNeeded` — 해당 건물 한 레벨에 필요한 노동자 수
- **출력** `object` — 테스트용 건물 유형 정의

### InstallRecipe

Recipe 테스트 정의 등록

- **입력** `string name` — 대상 객체의 이름 또는 조회 키 · `long initialCapital` — 테스트 건물 또는 레시피의 초기 운영자금 · `int time` — 테스트 레시피에 필요한 건설 시간 설정
- **출력** `object` — 전역 테스트 카탈로그에 설치한 레시피

### CreateProvinceSet

Province Set 테스트 데이터 구성

- **입력** `object[] values` — 합산·변환·적용할 값들의 목록
- **출력** `object` — 지정한 지역들로 동적으로 만든 집합

## MarketLongRunTests.MarketProduct

| 함수 | 접근 |
| --- | --- |
| [[#MarketProduct (생성자)]] | `public` |

### MarketProduct (생성자)

비교나 실행에 쓸 테스트 데이터를 초기화한다.

- **입력** `string marketId` — 보고서·주문에서 사용할 테스트 시장 ID · `string name` — 대상 객체의 이름 또는 조회 키 · `object product` — 거래·가격·재고를 처리할 상품 상태
- **출력** 생성한 `MarketProduct` 인스턴스

## MarketLongRunTests.RunOutcome

| 함수 | 접근 |
| --- | --- |
| [[#RunOutcome (생성자)]] | `public` |

### RunOutcome (생성자)

비교나 실행에 쓸 테스트 데이터를 초기화한다.

- **입력**
  - `IReadOnlyList<string> weeklyStates` — 매주 결과를 기록한 결정성 비교 목록
  - `int firstWeekFactoryOutputSupply` — 첫 주의 공장 산출 공급량
  - `int secondWeekFactoryOutputSupply` — 둘째 주의 공장 산출 공급량
  - `bool sawNationalMarket` — 국가 시장에 주문이 제출됐는지 여부
  - `bool sawIsolatedMarket` — 고립 지역 시장에 주문이 제출됐는지 여부
- **출력** 생성한 `RunOutcome` 인스턴스
