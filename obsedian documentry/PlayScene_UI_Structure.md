# PlayScene UI 구조 정리

`PlayScene`의 HUD와 팝업은 `UIManager`에서 날짜 갱신과 팝업 이동을 공유한다.

## 화면 연결

| 화면 | 진입과 표시 |
| --- | --- |
| `Canvas/Buttons` | 군대·건설·시장·국가 등 주요 화면을 연다. |
| `Canvas/TopUI` | 날짜·배속·국가·인구·GDP·통화를 표시한다. |
| 군대 | 연대 목록에서 분대 상세를 연다. 지도 마커에서도 연대 데이터를 표시한다. |
| 건설 | 건물 유형에서 부지 선택으로 이동한다. 대기열에서 공정과 자재 상태를 표시한다. |
| 국가·지역·시장 | 국가와 지역, 건물, 상품의 데이터 목록을 표시한다. |
| 재정 | 슬라이더로 정책 예산을 조정하고 산업 지원 입력을 연다. |
| 저장 | 저장 화면과 슬롯 조작은 [[SaveManager]]에 있다. |

팝업은 `Canvas/PopupUI`, 전체 화면은 `Canvas/FullUI`에 배치한다. 씬·프리팹의 Inspector 참조와 버튼 콜백을 연결한다. 날짜별 갱신에는 `GameManager.dayUIEvent`를 사용한다.

## 스크립트 개요

| 스크립트 | 역할 |
| --- | --- |
| [UIManager.cs](../Assets/Scripts/UI/UIManager.cs) | 상단 상태 바와 공용 팝업 스택, 저장 진입점 및 날짜 표시를 관리한다. |
| [HeaderDrag.cs](../Assets/Scripts/UI/HeaderDrag.cs) | 팝업 헤더의 포인터 드래그로 패널 위치를 이동한다. |
| [PieChart.cs](../Assets/Scripts/UI/PieChart.cs) | 비율에 따라 UI 부채꼴을 생성하고 색을 설정한다. |
| [ArmyUI.cs](../Assets/Scripts/UI/ArmyUI.cs) | 플레이어 연대 목록과 군대 패널의 하위 화면을 제어한다. |
| [RegimentButtonUI.cs](../Assets/Scripts/UI/Army/RegimentButtonUI.cs) | 목록에서 개별 연대의 요약과 상세 화면 진입을 맡는다. |
| [RegimentUI.cs](../Assets/Scripts/UI/Army/RegimentUI.cs) | 지도 마커에 연대 이름과 병력을 표시한다. |
| [SquadUI.cs](../Assets/Scripts/UI/Army/SquadUI.cs) | 연대 상세 화면에서 개별 분대 요약을 표시한다. |
| [RegimentDetailUI.cs](../Assets/Scripts/UI/RegimentDetailUI.cs) | 선택한 연대의 분대 목록을 상세 팝업에 표시한다. |
| [BuildUI.cs](../Assets/Scripts/UI/BuildUI.cs) | 건설 메뉴에서 건물 종류와 발주 대기열을 표시한다. |
| [BuildProvinceUI.cs](../Assets/Scripts/UI/BuildProvinceUI.cs) | 건물 유형을 정한 뒤 지역별 건설 후보를 표시한다. |
| [BuildingButtonUI.cs](../Assets/Scripts/UI/Building/BuildingButtonUI.cs) | 국가 내 건물 유형별 총 레벨을 표시한다. |
| [BuildProvinceButtonUI.cs](../Assets/Scripts/UI/Building/BuildProvinceButtonUI.cs) | 부지별 건설 가능 조건과 발주 클릭을 처리한다. |
| [BuildQueueItem.cs](../Assets/Scripts/UI/Building/BuildQueueItem.cs) | 공사 대기열 한 행에 계약 상태와 공정률을 표시한다. |
| [BuildRequirementTooltip.cs](../Assets/Scripts/UI/BuildRequirementTooltip.cs) | 건설 조건 안내를 포인터 위치에 표시한다. |
| [ProduceUI.cs](../Assets/Scripts/UI/Building/ProduceUI.cs) | 건물 생산 항목의 종류와 수량을 표시한다. |
| [MarketUI.cs](../Assets/Scripts/UI/MarketUI.cs) | 국가 상품 시장의 목록과 팝업 탭을 제어한다. |
| [ProductButtonUI.cs](../Assets/Scripts/UI/Province/ProductButtonUI.cs) | 시장 상품 행의 가격·수요·공급·재고 표시를 맡는다. |
| [NationUI.cs](../Assets/Scripts/UI/NationUI.cs) | 선택한 국가의 지역 목록, 외교 관계와 국가 통계를 표시한다. |
| [NationButtonUI.cs](../Assets/Scripts/UI/Nation/NationButtonUI.cs) | 국가 이름을 표시하고 클릭으로 국가 화면을 연다. |
| [ProvinceDetailUI.cs](../Assets/Scripts/UI/ProvinceDetailUI.cs) | 지역의 인구·식량·건물·시장 상세 팝업을 표시한다. |
| [ProvinceUI.cs](../Assets/Scripts/UI/Province/ProvinceUI.cs) | 지도 지역 오브젝트의 지역 데이터와 클릭 콜백을 연결한다. |
| [ProvinceBuildingButtonUI.cs](../Assets/Scripts/UI/Province/ProvinceBuildingButtonUI.cs) | 지역 건물 항목의 레벨과 고용 표시를 맡는다. |
| [FinanceUI.cs](../Assets/Scripts/UI/FinanceUI.cs) | 재정 팝업에서 예산 규모, 정책 비율, 적용액을 조정한다. |
| [BudgetUI.cs](../Assets/Scripts/UI/BudgetUI.cs) | 슬라이더로 예산 비중을 편집하고 합계와 물가 상태를 표시한다. |
| [IndustrySubsidyPanel.cs](../Assets/Scripts/UI/IndustrySubsidyPanel.cs) | 산업별 지원금 입력 행을 만들고 지원금 합계를 표시한다. |
| [IndustrySubsidyRow.cs](../Assets/Scripts/UI/IndustrySubsidyRow.cs) | 산업 이름과 지원금 입력 필드를 연결한다. |
| [OpenIndustrySubsidyButton.cs](../Assets/Scripts/UI/OpenIndustrySubsidyButton.cs) | 산업 지원금 버튼과 패널을 연결한다. |
| [ResearchUI.cs](../Assets/Scripts/UI/ResearchUI.cs) | 연구 화면의 Unity 컴포넌트 틀이다. |

## 함수 표

| 스크립트 | 함수 목록 | 선언 수 |
| --- | --- | ---: |
| `UIManager` | [[#UIManager]] | 16 |
| `HeaderDrag` | [[#HeaderDrag]] | 3 |
| `PieChart` | [[#PieChart]] | 4 |
| `ArmyUI` | [[#ArmyUI]] | 7 |
| `RegimentButtonUI` | [[#RegimentButtonUI]] | 5 |
| `RegimentUI` | [[#RegimentUI]] | 6 |
| `SquadUI` | [[#SquadUI]] | 5 |
| `RegimentDetailUI` | [[#RegimentDetailUI]] | 5 |
| `BuildUI` | [[#BuildUI]] | 11 |
| `BuildProvinceUI` | [[#BuildProvinceUI]] | 9 |
| `BuildingButtonUI` | [[#BuildingButtonUI]] | 4 |
| `BuildProvinceButtonUI` | [[#BuildProvinceButtonUI]] | 9 |
| `BuildQueueItem` | [[#BuildQueueItem]] | 4 |
| `BuildRequirementTooltip` | [[#BuildRequirementTooltip]] | 8 |
| `ProduceUI` | [[#ProduceUI]] | 6 |
| `MarketUI` | [[#MarketUI]] | 9 |
| `ProductButtonUI` | [[#ProductButtonUI]] | 5 |
| `NationUI` | [[#NationUI]] | 12 |
| `NationButtonUI` | [[#NationButtonUI]] | 2 |
| `ProvinceDetailUI` | [[#ProvinceDetailUI]] | 13 |
| `ProvinceUI` | [[#ProvinceUI]] | 2 |
| `ProvinceBuildingButtonUI` | [[#ProvinceBuildingButtonUI]] | 5 |
| `FinanceUI` | [[#FinanceUI]] | 30 |
| `BudgetUI` | [[#BudgetUI]] | 15 |
| `IndustrySubsidyPanel` | [[#IndustrySubsidyPanel]] | 7 |
| `IndustrySubsidyRow` | [[#IndustrySubsidyRow]] | 2 |
| `OpenIndustrySubsidyButton` | [[#OpenIndustrySubsidyButton]] | 2 |
| `ResearchUI` | [[#ResearchUI]] | 2 |

## 함수별 개요

입력은 선언된 매개변수다. `out`은 출력에, `ref`는 양쪽에 표시한다. `—`는 해당 항목이 없음을 뜻한다.

### UIManager

| 함수 | 개요 | 입력 | 출력 |
| --- | --- | --- | --- |
| `Awake` | UI 관리 인스턴스와 팝업 상태를 초기화한다. | — | — |
| `Start` | 날짜 UI 이벤트를 연결한다. | — | — |
| `OnDestroy` | 날짜 UI 이벤트 연결을 해제한다. | — | — |
| `Update` | 프레임 루프의 전체 UI 콜백이다. | — | — |
| `UpdateTopUI` | 상단 날짜·인구·통화·GDP·국가 표시를 갱신한다. | — | — |
| `ShortenValue` | 큰 수를 단위 접미사가 있는 표시 문자열로 압축한다. | `long val` | `string` |
| `UpdateCurrencyText` | 국가 재산 표시를 갱신한다. | — | — |
| `UpdatePopulation` | 국가 인구 표시를 갱신한다. | — | — |
| `UpdateGDP` | 국가 GDP 표시를 갱신한다. | — | — |
| `UpdateNationName` | 선택 국가의 이름 표시를 갱신한다. | — | — |
| `UpdateUIDate` | 현재 게임 날짜와 배속 표시를 갱신한다. | — | — |
| `GoBackPopUp` | 이전 팝업으로 돌아간다. | — | — |
| `ReplacePopUp` | 현재 팝업을 새 팝업으로 교체한다. | `GameObject go` | `bool` |
| `SavePopUp` | 팝업을 스택에 저장하고 지정 팝업을 표시한다. | — | `bool` |
| `ClosePopUp` | 지정 팝업을 닫고 스택 상태를 갱신한다. | — | — |
| `SaveGame` | 저장 패널을 연다. | — | — |

### HeaderDrag

| 함수 | 개요 | 입력 | 출력 |
| --- | --- | --- | --- |
| `Awake` | 드래그할 UI Transform과 좌표 참조를 준비한다. | — | — |
| `OnPointerDown` | 드래그 시작 위치를 기록한다. | `PointerEventData eventData` | — |
| `OnDrag` | 포인터 이동량을 패널 위치에 반영한다. | `PointerEventData eventData` | — |

### PieChart

| 함수 | 개요 | 입력 | 출력 |
| --- | --- | --- | --- |
| `Start` | 원형 차트의 시작 콜백이다. | — | — |
| `Update` | 프레임 루프의 차트 콜백이다. | — | — |
| `UpdatePieChart` | 전달받은 그룹별 비중에 맞춰 차트 요소를 갱신한다. | `List<ProvinceEthnicPop> pops` | — |
| `InstantiatePieElement` | 지정 색과 비율의 부채꼴 UI 요소를 만든다. | `float fillAmount`, `int index` | — |

### ArmyUI

| 함수 | 개요 | 입력 | 출력 |
| --- | --- | --- | --- |
| `Awake` | 싱글턴과 군대 UI 참조를 초기화한다. | — | — |
| `Start` | 군대 UI의 시작 상태를 설정한다. | — | — |
| `Update` | 5프레임 단위의 카운터를 갱신한다. | — | — |
| `OpenArmyUI` | 군대 패널을 열고 연대 목록을 초기화한다. | — | — |
| `InitRegimentList` | 플레이어의 연대 항목 버튼을 배치한다. | — | — |
| `ChangeSubUI` | 선택한 군대 하위 화면을 표시한다. | `int index` | — |
| `CloseArmyUI` | 군대 패널을 닫는다. | — | — |

### RegimentButtonUI

| 함수 | 개요 | 입력 | 출력 |
| --- | --- | --- | --- |
| `SetRegimentData` | 연대를 연결하고 이름·병력 표시를 초기화한다. | `Nation nation`, `Regiment regiment` | — |
| `Update` | 프레임 루프의 연대 항목 콜백이다. | — | — |
| `OnDestroy` | 등록했던 UI 갱신 이벤트를 해제한다. | — | — |
| `UpdatePopCount` | 연대 병력을 집계해 숫자 표시를 갱신한다. | — | — |
| `OnClick` | 연결된 연대의 상세 화면을 연다. | — | — |

### RegimentUI

| 함수 | 개요 | 입력 | 출력 |
| --- | --- | --- | --- |
| `SetRegiment` | 표시할 연대를 연결한다. | `Regiment regiment` | — |
| `Start` | 연대 UI를 초기화하고 데이터 갱신에 연결한다. | — | — |
| `OnDestroy` | 지도 마커의 이벤트 연결을 해제한다. | — | — |
| `CheckUpdateRegimentUI` | 갱신 조건을 확인한 뒤 표시를 업데이트한다. | — | — |
| `CheckAliveRegiment` | 현재 연대의 생존 여부를 확인한다. | — | `bool` |
| `UpdateRegimentUI` | 연대의 이름·병력 표시를 갱신한다. | — | — |

### SquadUI

| 함수 | 개요 | 입력 | 출력 |
| --- | --- | --- | --- |
| `SetSquadData` | 분대를 연결하고 이름과 병력 표시를 초기화한다. | `Squad squad` | — |
| `OnDestroy` | 날짜 UI 갱신 연결을 해제한다. | — | — |
| `Update` | 프레임 루프의 분대 항목 콜백이다. | — | — |
| `UpdatePopCount` | 분대의 현재 병력 표시를 갱신한다. | — | — |
| `OnClick` | 분대 항목 클릭 콜백이다. | — | — |

### RegimentDetailUI

| 함수 | 개요 | 입력 | 출력 |
| --- | --- | --- | --- |
| `Awake` | 연대 상세 UI 인스턴스를 초기화한다. | — | — |
| `Start` | 연대 상세의 시작 상태를 설정한다. | — | — |
| `Update` | 프레임 루프의 연대 상세 콜백이다. | — | — |
| `OnClick` | 현재 클릭 동작이 비어 있다. | — | — |
| `OpenRegimentDetail` | 연대 정보를 설정하고 분대 항목을 구성한다. | `Regiment regiment` | — |

### BuildUI

| 함수 | 개요 | 입력 | 출력 |
| --- | --- | --- | --- |
| `Awake` | 건설 화면 인스턴스와 동작 참조를 초기화한다. | — | — |
| `Start` | 건설 화면의 초기 데이터와 UI 이벤트를 연결한다. | — | — |
| `OnDestroy` | 건설 화면에 연결한 날짜 이벤트를 해제한다. | — | — |
| `OpenBuildUI` | 건설 메뉴를 열고 상품 목록과 대기열을 갱신한다. | — | — |
| `UpdateBuildUI` | 건설 상품 목록과 선택 상품 상세, 계약 대기열을 갱신한다. | — | — |
| `InitBuildList` | 상품 카탈로그에 따라 생산 선택 행을 만들고 이전 선택을 유지한다. | — | — |
| `ChangeSubUI` | 건설 화면에서 활성 하위 패널을 바꾼다. | `int index` | — |
| `CloseBuildUI` | 건설 팝업을 닫는다. | — | — |
| `OnManualButtonClick` | 선택한 상품에 건물 유형이 매핑돼 있으면 부지 선택을 연다. | — | — |
| `UpdateDetailUI` | 선택 상품의 이름, 공급과 수요를 표시한다. | — | — |
| `UpdateQueue` | 플레이어 국가의 계약 목록을 대기열 항목에 반영한다. | — | — |

### BuildProvinceUI

| 함수 | 개요 | 입력 | 출력 |
| --- | --- | --- | --- |
| `Awake` | 지역 건설 화면 인스턴스를 초기화한다. | — | — |
| `Start` | 지역 건설 화면의 초기 상태와 날짜 이벤트를 설정한다. | — | — |
| `Update` | 프레임 루프의 건설 지역 화면 콜백이다. | — | — |
| `OnDestroy` | 지역 건설 화면의 날짜 갱신을 해제한다. | — | — |
| `OpenBuildProvinceUI` | 선택한 건물 유형을 연결하고 부지 선택 화면을 연다. | `BuildingType buildingType` | — |
| `UpdateBuildProvinceUI` | 활성 화면의 건설 가능 표시를 갱신한다. | — | — |
| `UpdateBuildProvinceList` | 건설 유형에 맞는 지역별 버튼을 채운다. | — | — |
| `ChangeSubUI` | 건설 지역 화면의 하위 패널을 전환한다. | `int index` | — |
| `CloseBuildUI` | 부지 선택 화면을 닫는다. | — | — |

### BuildingButtonUI

| 함수 | 개요 | 입력 | 출력 |
| --- | --- | --- | --- |
| `SetBuildingData` | 건물 유형을 설정하고 이름과 수량 표시를 갱신한다. | `Nation nation`, `BuildingType buildingType` | — |
| `Update` | 프레임마다 수량 표시를 갱신한다. | — | — |
| `UpdateCount` | 국가의 지역에서 해당 유형 건물의 레벨 합계를 표시한다. | — | — |
| `OnClick` | 현재 클릭 동작이 비어 있다. | — | — |

### BuildProvinceButtonUI

| 함수 | 개요 | 입력 | 출력 |
| --- | --- | --- | --- |
| `Awake` | 지역 건설 버튼의 초기 설정을 적용한다. | — | — |
| `DisableNonBuildButtons` | 현재 항목에서 발주에 쓰지 않는 버튼을 비활성화한다. | — | — |
| `SetBuildingData` | 대상 건물 유형과 지역을 연결하고 표시를 갱신한다. | `Province province`, `BuildingType buildingType` | — |
| `OnDestroy` | 지역 발주 버튼의 갱신 이벤트를 해제한다. | — | — |
| `UpdateCount` | 대상 건물이 현재 지역에 있는 수량을 표시한다. | — | — |
| `UpdateBuildButtonState` | 발주 가능 여부로 버튼 상태와 설명을 갱신한다. | — | — |
| `CanStartConstruction` | 대상 계약의 발주 조건을 확인한다. | — | `bool` |
| `GetBuildTooltipMessage` | 부지의 발주 가능 여부에 따른 설명을 구한다. | — | `string` |
| `OnClick` | 국가에 선택한 부지의 건설 발주를 요청한다. | — | — |

### BuildQueueItem

| 함수 | 개요 | 입력 | 출력 |
| --- | --- | --- | --- |
| `SetMandate` | 표시할 계약을 연결한다. | `ConstructionMandate mandate` | — |
| `Update` | 프레임 콜백에서 진행 표시를 갱신한다. | — | — |
| `UpdateManhour` | 계약의 공정과 요약 텍스트를 표시한다. | — | — |
| `OnClick` | 현재 클릭 동작이 비어 있다. | — | — |

### BuildRequirementTooltip

| 함수 | 개요 | 입력 | 출력 |
| --- | --- | --- | --- |
| `SetMessage` | 현재 건설 조건의 안내 문구를 설정한다. | `string tooltipMessage` | — |
| `OnPointerEnter` | 포인터가 들어오면 안내 표시 조건을 평가한다. | `PointerEventData eventData` | — |
| `OnPointerExit` | 포인터가 나가면 안내를 숨긴다. | `PointerEventData eventData` | — |
| `Update` | 프레임마다 안내의 위치 또는 표시 조건을 갱신한다. | — | — |
| `ShowOrHide` | 메시지와 호버 상태에 따라 안내 표시를 갱신한다. | — | — |
| `Hide` | 안내 오브젝트를 숨긴다. | — | — |
| `EnsureTooltip` | 안내에 필요한 패널과 텍스트를 준비한다. | — | — |
| `PositionTooltip` | 화면 좌표에 맞춰 안내의 위치를 정한다. | — | — |

### ProduceUI

| 함수 | 개요 | 입력 | 출력 |
| --- | --- | --- | --- |
| `SetProduceData` | 생산 상세 표시에 필요한 항목을 연결한다. | `Nation nation`, `string productName` | — |
| `Refresh` | 연결된 생산 데이터의 표시를 갱신한다. | — | — |
| `Update` | 프레임 루프의 생산 항목 콜백이다. | — | — |
| `UpdateCount` | 해당 항목의 수량 표시를 갱신한다. | — | — |
| `OnClick` | 건설 화면의 선택 상품으로 지정하고 상세 표시를 갱신한다. | — | — |
| `OnDestroy` | 현재 제거 작업이 비어 있다. | — | — |

### MarketUI

| 함수 | 개요 | 입력 | 출력 |
| --- | --- | --- | --- |
| `Awake` | 시장 화면 인스턴스를 초기화한다. | — | — |
| `Start` | 시장 화면의 초기 상태와 날짜 갱신을 설정한다. | — | — |
| `Update` | 프레임 루프의 시장 화면 콜백이다. | — | — |
| `OnDestroy` | 시장 화면의 날짜 이벤트를 해제한다. | — | — |
| `UpdateMarketUI` | 시장이 열려 있으면 표시를 갱신한다. | — | — |
| `OpenMarketUI` | 시장 팝업을 열고 상품 목록을 준비한다. | — | — |
| `InitMarketList` | 상품 상태에서 시장 항목을 만든다. | — | — |
| `ChangeSubUI` | 선택한 시장 하위 화면을 표시한다. | `int index` | — |
| `CloseMarketUI` | 시장 팝업을 닫는다. | — | — |

### ProductButtonUI

| 함수 | 개요 | 입력 | 출력 |
| --- | --- | --- | --- |
| `SetProductOrigin` | 표시할 상품 데이터를 연결한다. | `ProductState productState` | — |
| `Update` | 프레임 루프의 상품 항목 콜백이다. | — | — |
| `UpdateProductButtonUI` | 상품 통계와 가격 표시를 갱신한다. | — | — |
| `OnClick` | 상품 항목 클릭 콜백을 처리한다. | — | — |
| `OnDestroy` | 상품 행의 UI 갱신 이벤트를 해제한다. | — | — |

### NationUI

| 함수 | 개요 | 입력 | 출력 |
| --- | --- | --- | --- |
| `Awake` | 국가 화면 인스턴스를 초기화한다. | — | — |
| `Start` | 국가 화면의 시작 상태와 날짜 갱신을 설정한다. | — | — |
| `Update` | 프레임 루프의 국가 화면 콜백이다. | — | — |
| `OnDestroy` | 국가 화면의 갱신 이벤트를 해제한다. | — | — |
| `UpdateNationUI` | 열려 있는 국가 화면의 표시를 갱신한다. | — | — |
| `OpenNationUI` | 플레이어 국가의 화면을 연다. | `Nation nation` | — |
| `OpenNationUI` | 지정한 국가의 화면을 연다. | — | — |
| `InitProvinceList` | 지정 국가의 지역 버튼을 구성한다. | — | — |
| `InitDiplomacyStats` | 국가의 동맹·적대 상태를 표시한다. | — | — |
| `InitNationStats` | 국가 인구 등 요약 통계를 표시한다. | — | — |
| `ChangeSubUI` | 선택한 국가 하위 패널을 표시한다. | `int index` | — |
| `CloseNationUI` | 국가 화면을 닫는다. | — | — |

### NationButtonUI

| 함수 | 개요 | 입력 | 출력 |
| --- | --- | --- | --- |
| `SetProvinceData` | 연결된 국가와 버튼 라벨을 설정한다. | `Nation nation` | — |
| `OnClick` | 연결한 국가 화면을 연다. | — | — |

### ProvinceDetailUI

| 함수 | 개요 | 입력 | 출력 |
| --- | --- | --- | --- |
| `Awake` | 지역 상세 인스턴스와 UI 참조를 초기화한다. | — | — |
| `Start` | 지역 상세의 갱신 이벤트와 초기 상태를 설정한다. | — | — |
| `OnDestroy` | 지역 상세의 갱신 이벤트를 해제한다. | — | — |
| `Update` | 프레임 루프의 지역 화면 콜백이다. | — | — |
| `UpdateProvinceUI` | 선택한 지역의 표시를 갱신한다. | — | — |
| `OpenProvinceDetailUI` | 지정한 지역을 연결하고 상세 팝업을 연다. | `Province province` | — |
| `UpdateUI` | 지역의 데이터와 화면 표시를 연결한다. | — | — |
| `UpdatePopulationText` | 지역 인구·고용 숫자를 갱신한다. | — | — |
| `UpdateCropsText` | 지역의 식량 관련 수치를 갱신한다. | — | — |
| `UpdatePieChart` | 민족집단별 인구를 비율 차트에 반영한다. | — | — |
| `InitBuildingPanel` | 지역 건물의 목록과 항목 참조를 구성한다. | — | — |
| `InitMarketPanel` | 지역 시장의 상품 항목을 구성한다. | — | — |
| `ChangeSubUI` | 선택한 지역 하위 패널을 표시한다. | `int index` | — |

### ProvinceUI

| 함수 | 개요 | 입력 | 출력 |
| --- | --- | --- | --- |
| `SetProvinceData` | 지역 오브젝트가 가리키는 지역을 연결한다. | `Province province` | — |
| `OnClick` | 지역의 상세 UI를 연다. | — | — |

### ProvinceBuildingButtonUI

| 함수 | 개요 | 입력 | 출력 |
| --- | --- | --- | --- |
| `SetBuildingData` | 표시할 지역 건물을 연결한다. | `Building building` | — |
| `Update` | 프레임 루프의 지역 건물 항목 콜백이다. | — | — |
| `OnDestroy` | 건물 표시의 갱신 이벤트를 해제한다. | — | — |
| `UpdateBuilding` | 건물의 레벨·노동자 정보를 표시한다. | — | — |
| `OnClick` | 건물 항목 클릭 콜백을 처리한다. | — | — |

### FinanceUI

| 함수 | 개요 | 입력 | 출력 |
| --- | --- | --- | --- |
| `Awake` | 재정 화면 인스턴스와 참조를 초기화한다. | — | — |
| `Start` | 재정 슬라이더와 날짜 갱신을 연결한다. | — | — |
| `SetupSlider` | 예산 슬라이더의 정수 범위와 콜백을 설정한다. | `Slider s` | — |
| `SetupFinanceStepSlider` | 재정 규모 슬라이더의 입력 조건을 설정한다. | — | — |
| `OnDestroy` | 재정 화면의 날짜 갱신 연결을 해제한다. | — | — |
| `UpdateFinanceUI` | 팝업에 보이는 재정 수치와 정책 값을 갱신한다. | — | — |
| `OpenFinanceUI` | 플레이어 국가를 대상으로 재정 팝업을 연다. | `Nation nation` | — |
| `OpenFinanceUI` | 지정 국가를 대상으로 재정 팝업을 연다. | — | — |
| `InitFinanceView` | 플레이어 국가의 값으로 재정 화면을 구성한다. | — | — |
| `InitFinanceView` | 지정 국가의 값으로 재정 화면을 구성한다. | `bool reloadSliders` | — |
| `RefreshFinanceTexts` | 국가 재정과 물가 텍스트를 갱신한다. | — | — |
| `RefreshFinanceStepText` | 재정 규모 입력에 대응하는 금액 표시를 갱신한다. | — | — |
| `LoadBudgetSliders` | 현재 국가 정책에 맞춰 예산 슬라이더를 설정한다. | — | — |
| `GetPolicyPercentagesOrDefault` | 정책 배분액을 비중으로 바꾸고 기본값을 처리한다. | `GovernmentBudget budget` | `float[]` |
| `TryHasValidSliderTotal` | 현재 비중 배열의 유효 범위와 합계를 확인한다. | — | `bool` |
| `OnSliderChanged` | 예산 슬라이더 변경을 정규화하고 표시와 정책에 반영한다. | `Slider changedSlider` | — |
| `NormalizeBudgetSliders` | 선택한 값과 총합 조건에 맞춰 예산 비중을 조정한다. | `Slider changedSlider` | — |
| `GetBudgetSliders` | 예산 항목 슬라이더 목록을 반환한다. | — | `Slider[]` |
| `GetBudgetSliderValues` | 예산 항목의 현재 비중을 배열로 읽는다. | `Slider[] sliders` | `float[]` |
| `ApplyBudgetSliderValues` | 지정한 비중을 슬라이더에 반영한다. | `Slider[] sliders`, `float[] values` | — |
| `SaveBudgetSliderValues` | 현재 비중을 슬라이더 조정의 기준으로 기록한다. | — | — |
| `AllocateBoundedPercentages` | 가중치와 상한을 적용해 정수 비중을 할당한다. | `float[] currentValues`, `IReadOnlyList<int> targetIndices`, `float targetTotal` | `float[]` |
| `GetTotalWeight` | 예산 할당에 쓸 가중치의 합계를 구한다. | `float[] values`, `IReadOnlyList<int> indices` | `float` |
| `GetWeight` | 지정된 위치의 유효한 가중치를 읽는다. | `float value` | `float` |
| `RefreshPctLabels` | 현재 비중을 각 예산 항목의 라벨에 표시한다. | — | — |
| `ApplyPolicyFromSliders` | 슬라이더의 비중을 금액으로 환산해 정책에 적용한다. | — | — |
| `PctToAmount` | 총 예산과 정수 비중을 금액으로 변환한다. | `float pct`, `long total` | `long` |
| `GetWeeklyFinanceBudget` | 재정 화면에서 적용할 주간 총 예산을 구한다. | — | `long` |
| `ChangeSubUI` | 선택한 재정 하위 화면을 표시한다. | `int index` | — |
| `CloseFinanceUI` | 재정 팝업을 닫는다. | — | — |

### BudgetUI

| 함수 | 개요 | 입력 | 출력 |
| --- | --- | --- | --- |
| `Start` | 슬라이더·버튼·날짜 갱신 이벤트를 연결한다. | — | — |
| `OnDestroy` | 예산 UI의 날짜 갱신 이벤트를 해제한다. | — | — |
| `Open` | 예산 화면을 열어 현재 값을 읽는다. | — | — |
| `Close` | 예산 화면을 닫는다. | — | — |
| `RefreshIfOpen` | 예산 화면이 열려 있을 때 표시를 갱신한다. | — | — |
| `Refresh` | 국가 예산과 물가 상태로 슬라이더와 라벨을 갱신한다. | — | — |
| `RefreshTotal` | 슬라이더 설정을 합산하고 확인 가능 여부를 갱신한다. | — | — |
| `OnConfirm` | 설정값을 국가의 예산 정책에 적용한다. | — | — |
| `BindSlider` | 슬라이더 변경 콜백을 연결한다. | `Slider slider`, `TMP_InputField input`, `TMP_Text preview`, `string label` | — |
| `SetSliderMax` | 슬라이더가 표시할 최대값을 설정한다. | `Slider slider`, `long max` | — |
| `ResetSliders` | 예산 슬라이더의 값을 초기화한다. | — | — |
| `SetSliderValue` | 슬라이더 값과 관련 라벨을 갱신한다. | `Slider slider`, `TMP_InputField input`, `long value` | — |
| `GetSliderValue` | 슬라이더의 현재 값을 정수로 읽는다. | `Slider slider` | `long` |
| `Set` | 텍스트 참조가 있으면 지정한 내용을 표시한다. | `TMP_Text label`, `string text` | — |
| `InflationColor` | 인플레이션 값에 해당하는 색을 고른다. | `float rate` | `Color` |

### IndustrySubsidyPanel

| 함수 | 개요 | 입력 | 출력 |
| --- | --- | --- | --- |
| `Awake` | 지원금 패널의 시작 상태를 설정한다. | — | — |
| `Open` | 지정한 재정 화면과 국가 정책에 맞춰 지원금 패널을 연다. | `Nation nation` | — |
| `Close` | 지원금 패널을 닫는다. | — | — |
| `OnRowAmountChanged` | 입력을 읽어 산업 지원금과 합계를 갱신한다. | — | — |
| `Refresh` | 현재 정책에서 입력 행과 합계를 새로 읽는다. | — | — |
| `RebuildRows` | 산업 유형별 지원금 입력 행을 생성한다. | — | — |
| `RefreshTotalDisplay` | 전체 산업 지원금의 합계를 표시한다. | — | — |

### IndustrySubsidyRow

| 함수 | 개요 | 입력 | 출력 |
| --- | --- | --- | --- |
| `Setup` | 산업 이름, 지원액과 편집 콜백을 설정한다. | `string typeName`, `float avgSaturation`, `long totalGain`, `long currentAmount`, `IndustrySubsidyPanel panel` | — |
| `GetAmount` | 입력 문자열을 지원금 금액으로 해석한다. | — | `long` |

### OpenIndustrySubsidyButton

| 함수 | 개요 | 입력 | 출력 |
| --- | --- | --- | --- |
| `Start` | 버튼 클릭을 패널 열기에 연결한다. | — | — |
| `OpenPanel` | 재정 화면에서 산업 지원금 패널을 연다. | — | — |

### ResearchUI

| 함수 | 개요 | 입력 | 출력 |
| --- | --- | --- | --- |
| `Start` | 현재 초기 연구 화면 로직은 비어 있다. | — | — |
| `Update` | 현재 프레임별 연구 화면 로직은 비어 있다. | — | — |
