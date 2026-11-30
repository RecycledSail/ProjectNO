# BuildProvinceButtonUI.cs

부지별 건설 가능 조건과 발주 클릭을 처리한다.

[대분류](../../../../%EC%8A%A4%ED%81%AC%EB%A6%BD%ED%8A%B8%20%EB%8C%80%EB%B6%84%EB%A5%98.md) · [원본 C#](../../../../../Assets/Scripts/UI/Building/BuildProvinceButtonUI.cs) · [관련 기능](../../../../PlayScene_UI_Structure.md)

## BuildProvinceButtonUI

| 함수 | 접근 |
| --- | --- |
| [[#Awake]] | `private` |
| [[#DisableNonBuildButtons]] | `private` |
| [[#SetBuildingData]] | `public` |
| [[#OnDestroy]] | `private` |
| [[#UpdateCount]] | `private` |
| [[#UpdateBuildButtonState]] | `private` |
| [[#CanStartConstruction]] | `private` |
| [[#GetBuildTooltipMessage]] | `private` |
| [[#OnClick]] | `public` |

### Awake

지역 건설 버튼의 초기 설정을 적용한다.

- **입력** 없음
- **출력** 없음

### DisableNonBuildButtons

현재 항목에서 발주에 쓰지 않는 버튼을 비활성화한다.

- **입력** 없음
- **출력** 없음

### SetBuildingData

대상 건물 유형과 지역을 연결하고 표시를 갱신한다.

- **입력** `Province province` — 처리·표시할 지역 참조 또는 이름 · `BuildingType buildingType` — 생성·조회·발주할 건물 유형 정의
- **출력** 없음

### OnDestroy

지역 발주 버튼의 갱신 이벤트를 해제한다.

- **입력** 없음
- **출력** 없음

### UpdateCount

대상 건물이 현재 지역에 있는 수량을 표시한다.

- **입력** 없음
- **출력** 없음

### UpdateBuildButtonState

발주 가능 여부로 버튼 상태와 설명을 갱신한다.

- **입력** 없음
- **출력** 없음

### CanStartConstruction

대상 계약의 발주 조건을 확인한다.

- **입력** 없음
- **출력** `bool` — 조건을 충족하면 `true`, 그렇지 않으면 `false`

### GetBuildTooltipMessage

부지의 발주 가능 여부에 따른 설명을 구한다.

- **입력** 없음
- **출력** `string` — 건설 요구 조건 또는 발주 제한을 설명하는 툴팁 문자열

### OnClick

국가에 선택한 부지의 건설 발주를 요청한다.

- **입력** 없음
- **출력** 없음
