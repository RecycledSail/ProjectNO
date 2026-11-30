# GameSaveState.cs

월드를 저장 DTO로 캡처하고 분리된 월드에서 검증·복원한다.

[대분류](../../../%EC%8A%A4%ED%81%AC%EB%A6%BD%ED%8A%B8%20%EB%8C%80%EB%B6%84%EB%A5%98.md) · [원본 C#](../../../../Assets/Scripts/Manager/GameSaveState.cs) · [관련 기능](../../../SaveManager.md)

## GameSaveState

| 함수 | 접근 |
| --- | --- |
| [[#Require]] | `internal` |
| [[#Finite]] | `internal` |
| [[#Amounts]] | `internal` |
| [[#AmountMap]] | `internal` |
| [[#ValidateHeader]] | `public` |
| [[#Capture]] | `public` |
| [[#Capture.CaptureAccount]] | 지역 함수 |
| [[#Capture.CaptureLedger]] | 지역 함수 |
| [[#CaptureSession]] | `private` |
| [[#CaptureNation]] | `private` |
| [[#CaptureProvince]] | `private` |
| [[#CaptureMarket]] | `private` |
| [[#Restore]] | `public` |
| [[#ValidateMarketsAndBuildingInventories]] | `private` |
| [[#ValidateMarketProducts]] | `private` |
| [[#BuildActors]] | `private` |
| [[#BindAccount]] | `private` |
| [[#BuildNations]] | `private` |
| [[#BuildProvinces]] | `private` |
| [[#RestorePopulation]] | `private` |
| [[#LinkProvinces]] | `private` |
| [[#BuildEconomy]] | `private` |
| [[#RestoreMarket]] | `private` |
| [[#RestoreInputInventory]] | `private` |
| [[#BuildConstruction]] | `private` |
| [[#BuildMilitary]] | `private` |
| [[#Apply]] | `public` |

### Require

저장 데이터 조건이 거짓이면 메시지와 함께 예외를 던진다.

- **입력** `bool condition` — 저장 구조가 만족해야 하는 검증 조건 · `string message` — 예외·툴팁·대화창에 전달할 문구
- **출력** 없음

### Finite

수가 NaN이나 무한대인지 검사해 유한 여부를 반환한다.

- **입력** `double value` — 검증·변환·할당할 값
- **출력** `bool` — 개요의 작업이나 검사에 성공하면 `true`, 아니면 `false`

### Amounts

이름별 금액·수량을 직렬화용 목록으로 변환한다.

- **입력** `IEnumerable<KeyValuePair<string, long>> values` — 합산·변환·적용할 값들의 목록
- **출력** `List<AmountData>` — 이름·수량 쌍의 저장용 목록

### AmountMap

저장 수량 목록의 키를 검사해 사전으로 변환한다.

- **입력** `List<AmountData> values` — 합산·변환·적용할 값들의 목록
- **출력** `Dictionary<string, long>` — 이름을 키로 쓰는 수량 사전

### ValidateHeader

저장 형식과 버전, 날짜·배속 조건을 확인한다.

- **입력** `SaveDataFormat data` — 버전·날짜·배속을 확인할 저장 상태
- **출력** 없음

### Capture

세션·국가·지역의 상태와 시장·계좌 ID를 수집한다. 원장 감사와 계좌 참조 대조로 불일치를 찾아 저장을 중단한다.

- **입력** `GameManager game` — 캡처·복원할 게임 세션과 월드 관리자 · `BattleManager battleManager` — 연대 및 전투 데이터를 가진 관리자
- **출력** `SaveDataFormat` — 복사한 저장 데이터 또는 당시 상태 스냅샷

### Capture.CaptureAccount

같은 ID의 계좌 참조를 대조한 뒤 한 번만 저장한다.

- **입력** `MoneyAccount account` — 등록·검사·조회할 화폐 계좌
- **출력** 없음

### Capture.CaptureLedger

원장을 감사하고 통화량·세금·거래·소속 정보를 저장한다.

- **입력** `MoneyLedger ledger` — 해당 계좌와 거래를 소유하는 통화 원장 · `string nation` — 조회·갱신·설정할 대상 국가 · `string province` — 처리·표시할 지역 참조 또는 이름
- **출력** 없음

### CaptureSession

날짜와 플레이어·연대·전투 등 세션 상태를 저장한다.

- **입력** `GameManager game` — 캡처·복원할 게임 세션과 월드 관리자 · `BattleManager battleManager` — 연대 및 전투 데이터를 가진 관리자
- **출력** `SaveDataFormat` — 날짜·배속·플레이어·전투 등 세션의 저장 DTO

### CaptureNation

국가의 영토·연구·재정·GDP·시장·계약을 저장한다.

- **입력** `Nation nation` — 조회·갱신·설정할 대상 국가
- **출력** `NationData` — 영토·재정·시장 등 국가 한 곳의 저장 DTO

### CaptureProvince

지역의 인구·건물·도로·고용과 시장을 저장한다.

- **입력** `Province province` — 처리·표시할 지역 참조 또는 이름
- **출력** `ProvinceData` — 인구·고용·건물 등 지역 한 곳의 저장 DTO

### CaptureMarket

상품별 가격·수요·공급과 공급자 재고를 변수 목록으로 옮긴다.

- **입력** `Dictionary<string, ProductState> products` — 상품명별 상태 또는 대상 상품 이름 목록
- **출력** `List<ProductData>` — 재고·가격·수요·공급을 담은 상품별 저장 DTO 목록

### Restore

현재 카탈로그를 사용해 국가와 지역을 만든 뒤 소유 관계, 원장, 시장, 건설, 전투 참조를 연결한다. 실제 세션에 반영하는 작업은 `Apply`가 맡는다.

- **입력** `SaveDataFormat data` — 현재 카탈로그로 검증·복원할 저장 상태
- **출력** `GameSaveState` — 게임에 적용하기 전에 따로 구축해 검증한 월드 상태

### ValidateMarketsAndBuildingInventories

저장 시장과 건물 투입재 데이터의 형태를 검사한다.

- **입력** `SaveDataFormat data` — 검증·복원할 세션 전체의 저장 DTO
- **출력** 없음

### ValidateMarketProducts

저장된 시장 상품 목록의 기본 조건을 검사한다.

- **입력** `List<ProductData> products` — 상품명별 상태 또는 대상 상품 이름 목록
- **출력** 없음

### BuildActors

국가와 지역 객체를 먼저 생성한다. 계좌 ID와 실제 객체를 연결하고 국가 영토, 수도, 건물 소유 참조를 복원한다.

- **입력** 없음
- **출력** 없음

### BindAccount

저장 계좌 ID와 실제 계좌를 연결하고 잔액을 반영한다.

- **입력** `MoneyAccount account` — 등록·검사·조회할 화폐 계좌 · `Dictionary<string, AccountData> savedAccounts` — 저장 ID로 조회하는 계좌 DTO 사전
- **출력** 없음

### BuildNations

카탈로그를 바탕으로 국가를 만들고 상태를 복원한다.

- **입력** `Dictionary<string, AccountData> savedAccounts` — 저장 ID로 조회하는 계좌 DTO 사전
- **출력** 없음

### BuildProvinces

시나리오를 바탕으로 지역·인구·건물을 만들고 저장 상태를 적용한다.

- **입력** `Dictionary<string, AccountData> savedAccounts` — 저장 ID로 조회하는 계좌 DTO 사전
- **출력** 없음

### RestorePopulation

지역·국가의 민족집단을 연결하고 주민 상태·계좌를 복원한다.

- **입력** `Province province` — 처리·표시할 지역 참조 또는 이름 · `PopData pop` — 주민 민족집단 또는 그 집단의 저장 데이터 · `Dictionary<string, AccountData> savedAccounts` — 저장 ID로 조회하는 계좌 DTO 사전
- **출력** 없음

### LinkProvinces

소유 지역 목록과 수도, 건물 소유자 참조를 연결한다.

- **입력** 없음
- **출력** 없음

### BuildEconomy

원장, 국고, 재정, 시장, 고용과 계좌 소유권을 재구성한다.

- **입력** 없음
- **출력** 없음

### RestoreMarket

상품 키는 현재 상품 정의와 일치해야 한다. 각 공급자 로트를 해당 원장의 계좌에 연결하고 가격·수량의 유효 범위를 검사한다.

- **입력** `List<ProductData> products` — 복원할 상품별 가격·수량·공급자 재고의 저장 목록 · `MoneyLedger ledger` — 공급자 계좌가 등록돼 있어야 할 원장
- **출력** `Dictionary<string, ProductState>` — 상품명에서 복원한 런타임 상품 상태로의 사전

### RestoreInputInventory

레시피 품목과 수량을 검증해 건물 투입재를 복원한다.

- **입력** `Building building` — 처리 대상 지역 건물 · `List<AmountData> savedInventory` — 저장된 투입재 이름과 수량 목록
- **출력** 없음

### BuildConstruction

계약을 복원하고 국가·부지·회사 슬롯을 검증한다.

- **입력** 없음
- **출력** 없음

### BuildMilitary

외교 관계와 연대·전투의 참조를 재구성한다.

- **입력** 없음
- **출력** 없음

### Apply

완성된 월드의 국가·지역·플레이어, 지도 참조와 전투 상태를 사용하도록 관리자와 전역 카탈로그를 교체한다.

- **입력** `GameManager game` — 캡처·복원할 게임 세션과 월드 관리자 · `BattleManager battleManager` — 연대 및 전투 데이터를 가진 관리자
- **출력** 없음
