# ProvinceDetailUI.cs

지역의 인구·식량·건물·시장 상세 팝업을 표시한다.

[대분류](../../../%EC%8A%A4%ED%81%AC%EB%A6%BD%ED%8A%B8%20%EB%8C%80%EB%B6%84%EB%A5%98.md) · [원본 C#](../../../../Assets/Scripts/UI/ProvinceDetailUI.cs) · [관련 기능](../../../PlayScene_UI_Structure.md)

## ProvinceDetailUI

| 함수 | 접근 |
| --- | --- |
| [[#Awake]] | `private` |
| [[#Start]] | `private` |
| [[#OnDestroy]] | `private` |
| [[#Update]] | `private` |
| [[#UpdateProvinceUI]] | `private` |
| [[#OpenProvinceDetailUI]] | `public` |
| [[#UpdateUI]] | `private` |
| [[#UpdatePopulationText]] | `private` |
| [[#UpdateCropsText]] | `private` |
| [[#UpdatePieChart]] | `private` |
| [[#InitBuildingPanel]] | `private` |
| [[#InitMarketPanel]] | `private` |
| [[#ChangeSubUI]] | `public` |

### Awake

지역 상세 인스턴스와 UI 참조를 초기화한다.

- **입력** 없음
- **출력** 없음

### Start

지역 상세의 갱신 이벤트와 초기 상태를 설정한다.

- **입력** 없음
- **출력** 없음

### OnDestroy

지역 상세의 갱신 이벤트를 해제한다.

- **입력** 없음
- **출력** 없음

### Update

프레임 루프의 지역 화면 콜백이다.

- **입력** 없음
- **출력** 없음

### UpdateProvinceUI

선택한 지역의 표시를 갱신한다.

- **입력** 없음
- **출력** 없음

### OpenProvinceDetailUI

지정한 지역을 연결하고 상세 팝업을 연다.

- **입력** `Province province` — 처리·표시할 지역 참조 또는 이름
- **출력** 없음

### UpdateUI

지역의 데이터와 화면 표시를 연결한다.

- **입력** 없음
- **출력** 없음

### UpdatePopulationText

지역 인구·고용 숫자를 갱신한다.

- **입력** 없음
- **출력** 없음

### UpdateCropsText

지역의 식량 관련 수치를 갱신한다.

- **입력** 없음
- **출력** 없음

### UpdatePieChart

민족집단별 인구를 비율 차트에 반영한다.

- **입력** 없음
- **출력** 없음

### InitBuildingPanel

지역 건물의 목록과 항목 참조를 구성한다.

- **입력** 없음
- **출력** 없음

### InitMarketPanel

지역 시장의 상품 항목을 구성한다.

- **입력** 없음
- **출력** 없음

### ChangeSubUI

선택한 지역 하위 패널을 표시한다.

- **입력** `int index` — 목록이나 배열에서 읽거나 변경할 위치
- **출력** 없음
