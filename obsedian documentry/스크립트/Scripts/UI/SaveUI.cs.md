# SaveUI.cs

플레이 씬에서 새 슬롯 또는 기존 슬롯에 저장하는 화면을 관리한다.

[대분류](../../../%EC%8A%A4%ED%81%AC%EB%A6%BD%ED%8A%B8%20%EB%8C%80%EB%B6%84%EB%A5%98.md) · [원본 C#](../../../../Assets/Scripts/UI/SaveUI.cs) · [관련 기능](../../../SaveManager.md)

## SaveUI

| 함수 | 접근 |
| --- | --- |
| [[#Start]] | `private` |
| [[#Awake]] | `private` |
| [[#OnEnable]] | `private` |
| [[#RefreshSaveList]] | `public` |
| [[#OnDisable]] | `private` |
| [[#ClearSaveList]] | `private` |
| [[#OnExit]] | `public` |
| [[#OnSaveButtonClick]] | `public` |

### Start

저장 화면을 처음에 숨긴다.

- **입력** 없음
- **출력** 없음

### Awake

저장 화면의 참조를 초기화한다.

- **입력** 없음
- **출력** 없음

### OnEnable

저장 화면이 열리면 슬롯 목록을 갱신한다.

- **입력** 없음
- **출력** 없음

### RefreshSaveList

영속 디렉터리의 슬롯별 버튼을 생성한다.

- **입력** 없음
- **출력** 없음

### OnDisable

비활성화될 때 슬롯 버튼을 정리한다.

- **입력** 없음
- **출력** 없음

### ClearSaveList

만들어 둔 저장 슬롯 버튼을 제거한다.

- **입력** 없음
- **출력** 없음

### OnExit

저장 화면을 닫는다.

- **입력** 없음
- **출력** 없음

### OnSaveButtonClick

입력한 슬롯에 저장하고 성공 시 메인 메뉴로 이동한다.

- **입력** 없음
- **출력** 없음
