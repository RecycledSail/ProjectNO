# 저장과 불러오기

슬롯은 `Application.persistentDataPath`에 있는 `ProjectNO` 형식의 버전 2 JSON 파일이다.

## 사용과 복원

- 저장 화면에서 이름을 입력해 저장하거나 기존 슬롯을 눌러 바로 덮어쓴다. 성공하면 메인 메뉴로 돌아간다. 불러오기 메뉴에서 슬롯을 고르면 이어서 시작한다.
- 요약에는 플레이어 국가·GDP·연도를 표시한다. 확정된 삭제는 해당 슬롯의 JSON·백업·임시 파일을 제거한다.
- 저장은 세션·국가·지역과 경제·고용·건설·군사·외교 상태를 수집한다. 복원 검증을 거친 JSON을 `.tmp`에 쓴 뒤 슬롯에 반영하며, 덮어쓰기 직전 파일은 `.bak`에 보관한다.
- 버전 1은 기존 수요·가격을 요청 수요·마지막 체결가로 옮긴다. 미충족 수요는 0, 건물 투입 재고는 빈 상태로 시작한다. 복원은 계좌·통화량·객체 참조를 검증한 뒤 게임에 반영한다.

## 스크립트 개요

| 스크립트 | 역할 |
| --- | --- |
| [SaveManager.cs](../Assets/Scripts/Manager/SaveManager.cs) | 슬롯 경로·목록, JSON 저장·불러오기, 파일 삭제와 버전 변환을 담당한다. |
| [GameSaveState.cs](../Assets/Scripts/Manager/GameSaveState.cs) | 월드를 저장 DTO로 캡처하고 분리된 월드에서 검증·복원한다. |
| [GameSaveHooks.cs](../Assets/Scripts/Manager/GameSaveHooks.cs) | 경제·고용·건설·군사 모델에 저장 상태 캡처와 복원 메서드를 추가한다. |
| [SaveUI.cs](../Assets/Scripts/UI/SaveUI.cs) | 플레이 씬에서 새 슬롯 또는 기존 슬롯에 저장하는 화면을 관리한다. |
| [SaveButtonUI.cs](../Assets/Scripts/UI/Save/SaveButtonUI.cs) | 저장 화면에서 기존 슬롯을 선택하거나 삭제한다. |
| [SaveDeleteConfirmationUI.cs](../Assets/Scripts/UI/Save/SaveDeleteConfirmationUI.cs) | 저장 파일 삭제 확인과 취소를 담당한다. |
| [SaveErrorDialog.cs](../Assets/Scripts/UI/SaveErrorDialog.cs) | 저장과 복원 과정에서 실패 메시지를 화면에 표시한다. |

## 함수 표

| 스크립트 | 함수 목록 | 선언 수 |
| --- | --- | ---: |
| `SaveManager` | [[#SaveManager]] | 15 |
| `GameSaveState` | [[#GameSaveState]] | 27 |
| `GameSaveHooks` | [[#GameSaveHooks]] | 16 |
| `SaveUI` | [[#SaveUI]] | 8 |
| `SaveButtonUI` | [[#SaveButtonUI]] | 6 |
| `SaveDeleteConfirmationUI` | [[#SaveDeleteConfirmationUI]] | 7 |
| `SaveErrorDialog` | [[#SaveErrorDialog]] | 2 |

## 함수별 개요

입력은 선언된 매개변수다. `out`은 출력에, `ref`는 양쪽에 표시한다. `—`는 해당 항목이 없음을 뜻한다.

### SaveManager

| 함수 | 개요 | 입력 | 출력 |
| --- | --- | --- | --- |
| `SaveSummary` | 목록에 표시할 국가 이름과 GDP·연도를 보관한다. | `string nationName`, `long gdp`, `int year` | `SaveSummary` 인스턴스 |
| `SaveManager.GetSavePath` | 슬롯명을 검증하고 영속 데이터 디렉터리의 JSON 경로를 만든다. | `string name` | `string` |
| `SaveManager.ListSaveNames` | 영속 데이터 디렉터리에서 저장 슬롯 이름을 열거한다. | — | `List<string>` |
| `SaveManager.OnSave` | 전역에서 선택한 슬롯에 현재 게임을 저장한다. | — | — |
| `SaveManager.OnLoad` | 선택한 슬롯을 복원하고 연대 마커와 UI를 갱신한다. | — | — |
| `SaveManager.TrySave` | 월드를 캡처하고 복원 가능성을 검사한 뒤 임시 파일을 슬롯에 반영한다. | `string name` | `bool` |
| `SaveManager.TryLoad` | 슬롯을 읽어 복원한 뒤 현재 게임에 적용한다. | `string name` | `bool` |
| `SaveManager.CanLoad` | 저장 파일을 읽고 지원하는 헤더인지 확인한다. | `string name` | `bool` |
| `SaveManager.TryGetSummary` | 플레이어 국가, GDP와 연도를 슬롯에서 읽는다. | `string name` | `bool`, `out SaveSummary summary` |
| `SaveManager.TryDelete` | 슬롯의 저장·백업·임시 파일을 정리한다. | `string name` | `bool` |
| `SaveManager.DeleteIfPresent` | 파일이 존재할 경우 삭제한다. | `string path` | — |
| `SaveManager.Read` | JSON을 읽고 필요한 버전 변환과 헤더 확인을 적용한다. | `string name` | `SaveDataFormat` |
| `SaveManager.MigrateVersion1To2` | 저장 버전 1의 시장 통계와 빈 투입재를 버전 2 형식으로 변환한다. | `SaveDataFormat data` | — |
| `MigrateVersion1To2.MigrateMarket` | 버전 1 시장 통계를 요청 수요·미충족 수요·직전 체결가 필드에 옮긴다. | `List<ProductData> market` | — |
| `SaveManager.Fail` | 오류 메시지를 기록·표시하고 false를 반환한다. | `string operation`, `Exception exception` | `bool` |

### GameSaveState

| 함수 | 개요 | 입력 | 출력 |
| --- | --- | --- | --- |
| `Require` | 저장 데이터 조건이 거짓이면 메시지와 함께 예외를 던진다. | `bool condition`, `string message` | — |
| `Finite` | 수가 NaN이나 무한대인지 검사해 유한 여부를 반환한다. | `double value` | `bool` |
| `Amounts` | 이름별 금액·수량을 직렬화용 목록으로 변환한다. | `IEnumerable<KeyValuePair<string, long>> values` | `List<AmountData>` |
| `AmountMap` | 저장 수량 목록의 키를 검사해 사전으로 변환한다. | `List<AmountData> values` | `Dictionary<string, long>` |
| `ValidateHeader` | 저장 형식과 버전, 날짜·배속 조건을 확인한다. | `SaveDataFormat data` | — |
| `Capture` | 현재 세션·계좌·국가·지역·외교를 저장 데이터로 수집한다. | `GameManager game`, `BattleManager battleManager` | `SaveDataFormat` |
| `Capture.CaptureAccount` | 같은 ID의 계좌 참조를 대조한 뒤 한 번만 저장한다. | `MoneyAccount account` | — |
| `Capture.CaptureLedger` | 원장을 감사하고 통화량·세금·거래·소속 정보를 저장한다. | `MoneyLedger ledger`, `string nation`, `string province` | — |
| `CaptureSession` | 날짜와 플레이어·연대·전투 등 세션 상태를 저장한다. | `GameManager game`, `BattleManager battleManager` | `SaveDataFormat` |
| `CaptureNation` | 국가의 영토·연구·재정·GDP·시장·계약을 저장한다. | `Nation nation` | `NationData` |
| `CaptureProvince` | 지역의 인구·건물·도로·고용과 시장을 저장한다. | `Province province` | `ProvinceData` |
| `CaptureMarket` | 상품별 가격·수요·공급과 공급자 재고를 변수 목록으로 옮긴다. | `Dictionary<string, ProductState> products` | `List<ProductData>` |
| `Restore` | 형식과 주요 참조를 검증해 분리된 복원 월드를 구성한다. | `SaveDataFormat data` | `GameSaveState` |
| `ValidateMarketsAndBuildingInventories` | 저장 시장과 건물 투입재 데이터의 형태를 검사한다. | `SaveDataFormat data` | — |
| `ValidateMarketProducts` | 저장된 시장 상품 목록의 기본 조건을 검사한다. | `List<ProductData> products` | — |
| `BuildActors` | 국가와 지역, 계좌를 구성해 지역 참조를 연결한다. | — | — |
| `BindAccount` | 저장 계좌 ID와 실제 계좌를 연결하고 잔액을 반영한다. | `MoneyAccount account`, `Dictionary<string, AccountData> savedAccounts` | — |
| `BuildNations` | 카탈로그를 바탕으로 국가를 만들고 상태를 복원한다. | `Dictionary<string, AccountData> savedAccounts` | — |
| `BuildProvinces` | 시나리오를 바탕으로 지역·인구·건물을 만들고 저장 상태를 적용한다. | `Dictionary<string, AccountData> savedAccounts` | — |
| `RestorePopulation` | 지역·국가의 민족집단을 연결하고 주민 상태·계좌를 복원한다. | `Province province`, `PopData pop`, `Dictionary<string, AccountData> savedAccounts` | — |
| `LinkProvinces` | 소유 지역 목록과 수도, 건물 소유자 참조를 연결한다. | — | — |
| `BuildEconomy` | 원장, 국고, 재정, 시장, 고용과 계좌 소유권을 재구성한다. | — | — |
| `RestoreMarket` | 상품 카탈로그와 원장 계좌를 대조해 가격·재고를 복원한다. | `List<ProductData> products`, `MoneyLedger ledger` | `Dictionary<string, ProductState>` |
| `RestoreInputInventory` | 레시피 품목과 수량을 검증해 건물 투입재를 복원한다. | `Building building`, `List<AmountData> savedInventory` | — |
| `BuildConstruction` | 계약을 복원하고 국가·부지·회사 슬롯을 검증한다. | — | — |
| `BuildMilitary` | 외교 관계와 연대·전투의 참조를 재구성한다. | — | — |
| `Apply` | 검증을 마친 복원 결과를 현재 게임과 전역 참조에 게시한다. | `GameManager game`, `BattleManager battleManager` | — |

### GameSaveHooks

| 함수 | 개요 | 입력 | 출력 |
| --- | --- | --- | --- |
| `MoneyLedger.RestoreStatistics` | 원장의 거래 이력과 세금 통계를 검증해 복원한다. | `LedgerData data` | — |
| `Building.CaptureInputInventory` | 건물 투입재를 저장용 수량 목록으로 변환한다. | — | `List<AmountData>` |
| `GovernmentBudget.CaptureBudget` | 정책과 물가지수 이력을 저장 데이터로 만든다. | — | `BudgetData` |
| `GovernmentBudget.RestoreBudget` | 정책과 물가지수 이력을 검증해 복원한다. | `BudgetData data` | — |
| `ProvinceEmployment.CaptureEmployment` | 건물·민족집단별 배정 인원을 저장 목록으로 만든다. | — | `List<EmploymentData>` |
| `ProvinceEmployment.RestoreEmployment` | 저장 고용을 현재 지역의 건물·민족집단에 연결하고 검증한다. | `Province province`, `ProvinceData data`, `long week` | — |
| `ConstructionMaterials` | 계약의 착공 조건과 필요·확보·소비량을 저장 데이터에서 복원한다. | `MandateData data` | `ConstructionMaterials` 인스턴스 |
| `ConstructionMandate.CaptureMandate` | 계약의 계좌·회사 참조와 공정·자재 상태를 저장한다. | — | `MandateData` |
| `ConstructionMandate` | 계약의 상태·진행·자재 및 관련 객체를 저장 데이터에서 복원한다. | `MandateData data`, `IBuildingInvestor investor`, `BuildingType type`, `Province province`, `MoneyAccount escrow`, `ConstructionCompanyBuilding company` | `ConstructionMandate` 인스턴스 |
| `ConstructionMandate.ResetTracking` | 부지별 활성 계약 인덱스를 복원 계약 기준으로 다시 만든다. | `IEnumerable<ConstructionMandate> mandates` | — |
| `ConstructionCompanyBuilding.CaptureSlots` | 건설사 슬롯과 계약 ID를 저장 목록으로 만든다. | — | `List<CompanySlotData>` |
| `ConstructionCompanyBuilding.RestoreSlots` | 슬롯과 계약 연결을 검증해 복원한다. | `List<CompanySlotData> slots`, `Dictionary<string, ConstructionMandate> mandates` | — |
| `Nation.RestoreMandate` | 복원한 계약을 국가에 등록한다. | `ConstructionMandate mandate` | — |
| `Regiment` | 저장된 위치·상태와 병종별 병력으로 연대를 복원한다. | `Nation nation`, `RegimentData data`, `Province location` | `Regiment` 인스턴스 |
| `BattleManager.RestoreBattles` | 복원된 연대와 활성 전투를 관리자에 반영한다. | `List<Regiment> restoredRegiments`, `Dictionary<Province, Battle> battles` | — |
| `GameManager.RestoreClock` | 날짜·정지·배속을 복원하고 연결 캐시를 비운다. | `SaveDataFormat data` | — |

### SaveUI

| 함수 | 개요 | 입력 | 출력 |
| --- | --- | --- | --- |
| `Start` | 저장 화면을 처음에 숨긴다. | — | — |
| `Awake` | 저장 화면의 참조를 초기화한다. | — | — |
| `OnEnable` | 저장 화면이 열리면 슬롯 목록을 갱신한다. | — | — |
| `RefreshSaveList` | 영속 디렉터리의 슬롯별 버튼을 생성한다. | — | — |
| `OnDisable` | 비활성화될 때 슬롯 버튼을 정리한다. | — | — |
| `ClearSaveList` | 만들어 둔 저장 슬롯 버튼을 제거한다. | — | — |
| `OnExit` | 저장 화면을 닫는다. | — | — |
| `OnSaveButtonClick` | 입력한 슬롯에 저장하고 성공 시 메인 메뉴로 이동한다. | — | — |

### SaveButtonUI

| 함수 | 개요 | 입력 | 출력 |
| --- | --- | --- | --- |
| `Awake` | 저장 슬롯의 선택·삭제 버튼을 연결한다. | — | — |
| `SetSaveData` | 슬롯 이름과 삭제 후 목록 갱신 동작을 설정한다. | `string name`, `SaveUI saveUI` | — |
| `SetName` | 기존 설정 진입점을 통해 슬롯 이름을 연결한다. | `string name` | — |
| `OnClick` | 선택 슬롯에 바로 저장하고 성공하면 메인 메뉴로 이동한다. | — | — |
| `OnDeleteClick` | 저장 슬롯의 삭제 확인을 연다. | — | — |
| `UpdateSummary` | 해당 슬롯의 국가·GDP·연도 요약을 표시한다. | — | — |

### SaveDeleteConfirmationUI

| 함수 | 개요 | 입력 | 출력 |
| --- | --- | --- | --- |
| `Awake` | 삭제 확인 패널과 버튼을 초기화한다. | — | — |
| `Update` | 프레임마다 삭제 확인 창의 입력을 확인한다. | — | — |
| `Show` | 슬롯 이름과 확인 후 동작으로 삭제 확인 창을 연다. | `Component requester`, `string saveName`, `Action onConfirm` | — |
| `Confirm` | 파일 삭제를 요청하고 성공 시 목록을 갱신한다. | — | — |
| `Cancel` | 파일 삭제를 취소하고 창을 닫는다. | — | — |
| `Close` | 삭제 확인 상태와 표시를 정리한다. | — | — |
| `OnDestroy` | 삭제 확인 인스턴스를 정리한다. | — | — |

### SaveErrorDialog

| 함수 | 개요 | 입력 | 출력 |
| --- | --- | --- | --- |
| `Show` | 표시할 오류 메시지로 오류 창을 연다. | `string text` | — |
| `OnGUI` | 오류 메시지와 닫기 동작을 그린다. | — | — |
