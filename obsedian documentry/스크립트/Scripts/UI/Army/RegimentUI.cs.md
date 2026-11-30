# RegimentUI.cs

지도 마커에 연대 이름과 병력을 표시한다.

[대분류](../../../../%EC%8A%A4%ED%81%AC%EB%A6%BD%ED%8A%B8%20%EB%8C%80%EB%B6%84%EB%A5%98.md) · [원본 C#](../../../../../Assets/Scripts/UI/Army/RegimentUI.cs) · [관련 기능](../../../../PlayScene_UI_Structure.md)

## RegimentUI

| 함수 | 접근 |
| --- | --- |
| [[#SetRegiment]] | `public` |
| [[#Start]] | `private` |
| [[#OnDestroy]] | `private` |
| [[#CheckUpdateRegimentUI]] | `private` |
| [[#CheckAliveRegiment]] | `private` |
| [[#UpdateRegimentUI]] | `private` |

### SetRegiment

표시할 연대를 연결한다.

- **입력** `Regiment regiment` — 등록·표시·집계할 대상 연대
- **출력** 없음

### Start

연대 UI를 초기화하고 데이터 갱신에 연결한다.

- **입력** 없음
- **출력** 없음

### OnDestroy

지도 마커의 이벤트 연결을 해제한다.

- **입력** 없음
- **출력** 없음

### CheckUpdateRegimentUI

갱신 조건을 확인한 뒤 표시를 업데이트한다.

- **입력** 없음
- **출력** 없음

### CheckAliveRegiment

현재 연대의 생존 여부를 확인한다.

- **입력** 없음
- **출력** `bool` — 개요의 작업이나 검사에 성공하면 `true`, 아니면 `false`

### UpdateRegimentUI

연대의 이름·병력 표시를 갱신한다.

- **입력** 없음
- **출력** 없음
