# ArmyUI.cs

플레이어 연대 목록과 군대 패널의 하위 화면을 제어한다.

[대분류](../../../%EC%8A%A4%ED%81%AC%EB%A6%BD%ED%8A%B8%20%EB%8C%80%EB%B6%84%EB%A5%98.md) · [원본 C#](../../../../Assets/Scripts/UI/ArmyUI.cs) · [관련 기능](../../../PlayScene_UI_Structure.md)

## ArmyUI

| 함수 | 접근 |
| --- | --- |
| [[#Awake]] | `private` |
| [[#Start]] | `private` |
| [[#Update]] | `private` |
| [[#OpenArmyUI]] | `public` |
| [[#InitRegimentList]] | `public` |
| [[#ChangeSubUI]] | `public` |
| [[#CloseArmyUI]] | `public` |

### Awake

싱글턴과 군대 UI 참조를 초기화한다.

- **입력** 없음
- **출력** 없음

### Start

군대 UI의 시작 상태를 설정한다.

- **입력** 없음
- **출력** 없음

### Update

5프레임 단위의 카운터를 갱신한다.

- **입력** 없음
- **출력** 없음

### OpenArmyUI

군대 패널을 열고 연대 목록을 초기화한다.

- **입력** 없음
- **출력** 없음

### InitRegimentList

플레이어의 연대 항목 버튼을 배치한다.

- **입력** 없음
- **출력** 없음

### ChangeSubUI

선택한 군대 하위 화면을 표시한다.

- **입력** `int index` — 목록이나 배열에서 읽거나 변경할 위치
- **출력** 없음

### CloseArmyUI

군대 패널을 닫는다.

- **입력** 없음
- **출력** 없음
