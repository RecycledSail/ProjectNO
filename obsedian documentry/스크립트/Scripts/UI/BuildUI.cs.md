# BuildUI.cs

건설 메뉴에서 건물 종류와 발주 대기열을 표시한다.

[대분류](../../../%EC%8A%A4%ED%81%AC%EB%A6%BD%ED%8A%B8%20%EB%8C%80%EB%B6%84%EB%A5%98.md) · [원본 C#](../../../../Assets/Scripts/UI/BuildUI.cs) · [관련 기능](../../../PlayScene_UI_Structure.md)

## BuildUI

| 함수 | 접근 |
| --- | --- |
| [[#Awake]] | `private` |
| [[#Start]] | `private` |
| [[#OnDestroy]] | `private` |
| [[#OpenBuildUI]] | `public` |
| [[#UpdateBuildUI]] | `public` |
| [[#InitBuildList]] | `public` |
| [[#ChangeSubUI]] | `public` |
| [[#CloseBuildUI]] | `public` |
| [[#OnManualButtonClick]] | `public` |
| [[#UpdateDetailUI]] | `public` |
| [[#UpdateQueue]] | `public` |

### Awake

건설 화면 인스턴스와 동작 참조를 초기화한다.

- **입력** 없음
- **출력** 없음

### Start

건설 화면의 초기 데이터와 UI 이벤트를 연결한다.

- **입력** 없음
- **출력** 없음

### OnDestroy

건설 화면에 연결한 날짜 이벤트를 해제한다.

- **입력** 없음
- **출력** 없음

### OpenBuildUI

건설 메뉴를 열고 상품 목록과 대기열을 갱신한다.

- **입력** 없음
- **출력** 없음

### UpdateBuildUI

건설 상품 목록과 선택 상품 상세, 계약 대기열을 갱신한다.

- **입력** 없음
- **출력** 없음

### InitBuildList

상품 카탈로그에 따라 생산 선택 행을 만들고 이전 선택을 유지한다.

- **입력** 없음
- **출력** 없음

### ChangeSubUI

건설 화면에서 활성 하위 패널을 바꾼다.

- **입력** `int index` — 목록이나 배열에서 읽거나 변경할 위치
- **출력** 없음

### CloseBuildUI

건설 팝업을 닫는다.

- **입력** 없음
- **출력** 없음

### OnManualButtonClick

선택한 상품에 건물 유형이 매핑돼 있으면 부지 선택을 연다.

- **입력** 없음
- **출력** 없음

### UpdateDetailUI

선택 상품의 이름, 공급과 수요를 표시한다.

- **입력** 없음
- **출력** 없음

### UpdateQueue

플레이어 국가의 계약 목록을 대기열 항목에 반영한다.

- **입력** 없음
- **출력** 없음
