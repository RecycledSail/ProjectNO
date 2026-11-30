# BuildProvinceUI.cs

건물 유형을 정한 뒤 지역별 건설 후보를 표시한다.

[대분류](../../../%EC%8A%A4%ED%81%AC%EB%A6%BD%ED%8A%B8%20%EB%8C%80%EB%B6%84%EB%A5%98.md) · [원본 C#](../../../../Assets/Scripts/UI/BuildProvinceUI.cs) · [관련 기능](../../../PlayScene_UI_Structure.md)

## BuildProvinceUI

| 함수 | 접근 |
| --- | --- |
| [[#Awake]] | `private` |
| [[#Start]] | `private` |
| [[#Update]] | `private` |
| [[#OnDestroy]] | `private` |
| [[#OpenBuildProvinceUI]] | `public` |
| [[#UpdateBuildProvinceUI]] | `public` |
| [[#UpdateBuildProvinceList]] | `public` |
| [[#ChangeSubUI]] | `public` |
| [[#CloseBuildUI]] | `public` |

### Awake

지역 건설 화면 인스턴스를 초기화한다.

- **입력** 없음
- **출력** 없음

### Start

지역 건설 화면의 초기 상태와 날짜 이벤트를 설정한다.

- **입력** 없음
- **출력** 없음

### Update

프레임 루프의 건설 지역 화면 콜백이다.

- **입력** 없음
- **출력** 없음

### OnDestroy

지역 건설 화면의 날짜 갱신을 해제한다.

- **입력** 없음
- **출력** 없음

### OpenBuildProvinceUI

선택한 건물 유형을 연결하고 부지 선택 화면을 연다.

- **입력** `BuildingType buildingType` — 생성·조회·발주할 건물 유형 정의
- **출력** 없음

### UpdateBuildProvinceUI

활성 화면의 건설 가능 표시를 갱신한다.

- **입력** 없음
- **출력** 없음

### UpdateBuildProvinceList

건설 유형에 맞는 지역별 버튼을 채운다.

- **입력** 없음
- **출력** 없음

### ChangeSubUI

건설 지역 화면의 하위 패널을 전환한다.

- **입력** `int index` — 목록이나 배열에서 읽거나 변경할 위치
- **출력** 없음

### CloseBuildUI

부지 선택 화면을 닫는다.

- **입력** 없음
- **출력** 없음
