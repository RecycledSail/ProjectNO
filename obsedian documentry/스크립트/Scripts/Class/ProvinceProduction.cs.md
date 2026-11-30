# ProvinceProduction.cs

지역 기본 식량과 건물 산출물을 지역 시장의 생산자 재고에 등록한다.

[대분류](../../../%EC%8A%A4%ED%81%AC%EB%A6%BD%ED%8A%B8%20%EB%8C%80%EB%B6%84%EB%A5%98.md) · [원본 C#](../../../../Assets/Scripts/Class/ProvinceProduction.cs) · [관련 기능](../../../Province.md)

## 클래스와 형식

[[#ProvinceProduction]] · [[#ProvinceProduction.BuildingOutputPlan]]

## ProvinceProduction

| 함수 | 접근 |
| --- | --- |
| [[#Run]] | `internal` |
| [[#BaseProduction]] | `private` |
| [[#BuildingProduction]] | `private` |
| [[#TryPrepareBuildingOutputs]] | `private` |
| [[#AddBuildingOutputs]] | `private` |

### Run

인구 기본 생산과 건물의 생산을 순서대로 실행한다.

- **입력** `Province province` — 처리·표시할 지역 참조 또는 이름
- **출력** 없음

### BaseProduction

등록된 기본 식량 품목에 대해 인구 비례 배분을 계산한다. 배분된 양은 각 주민 집단 계좌의 공급 로트가 된다.

- **입력** `Province province` — 처리·표시할 지역 참조 또는 이름
- **출력** 없음

### BuildingProduction

레벨과 인원이 양수인 건물의 생산 규모를 계산한다. 투입재를 쓰는 레시피는 완전 생산 단위로 계산하고 산출물 등록을 검증한 뒤 차감한다.

- **입력** `ProvinceMarket market` — 상품을 담는 시장 객체 또는 상품 상태 사전 · `Dictionary<BuildingType, Building> buildings` — 건물 유형별 지역 내 건물
- **출력** 없음

### TryPrepareBuildingOutputs

산출량과 시장 상품, 생산자 계좌가 수령 가능한지 검사한다.

- **입력** `ProvinceMarket market` — 상품을 담는 시장 객체 또는 상품 상태 사전 · `Building building` — 처리 대상 지역 건물 · `double scale` — 계산에 곱할 배율
- **출력** `bool` — 개요의 작업이나 검사에 성공하면 `true`, 아니면 `false` · `out List<BuildingOutputPlan> outputs` — 생산을 확정하기 전 검증된 품목별 산출 계획

### AddBuildingOutputs

검증한 산출물을 건물 계좌 소유의 시장 재고로 기록한다.

- **입력** `ProvinceMarket market` — 상품을 담는 시장 객체 또는 상품 상태 사전 · `IReadOnlyList<BuildingOutputPlan> outputs` — 생산을 확정하기 전 검증된 품목별 산출 계획
- **출력** 없음

## ProvinceProduction.BuildingOutputPlan

| 함수 | 접근 |
| --- | --- |
| [[#BuildingOutputPlan (생성자)]] | `public` |

### BuildingOutputPlan (생성자)

시장에 추가할 산출 품목과 수량을 보관한다.

- **입력**
  - `string productName` — 조회하거나 주문할 상품명
  - `ProductState product` — 거래·가격·재고를 처리할 상품 상태
  - `int amount` — 이체·구매·표시할 금액 또는 수량
  - `bool isNewProduct` — 대상 시장에 상품이 새로 등록됐는지 여부
  - `MoneyAccount owner` — 해당 상태 또는 계획을 소유하는 객체
- **출력** 생성한 `BuildingOutputPlan` 인스턴스
