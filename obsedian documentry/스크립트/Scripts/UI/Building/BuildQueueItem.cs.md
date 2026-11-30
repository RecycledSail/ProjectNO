# BuildQueueItem.cs

공사 대기열 한 행에 계약 상태와 공정률을 표시한다.

[대분류](../../../../%EC%8A%A4%ED%81%AC%EB%A6%BD%ED%8A%B8%20%EB%8C%80%EB%B6%84%EB%A5%98.md) · [원본 C#](../../../../../Assets/Scripts/UI/Building/BuildQueueItem.cs) · [관련 기능](../../../../PlayScene_UI_Structure.md)

## BuildQueueItem

| 함수 | 접근 |
| --- | --- |
| [[#SetMandate]] | `public` |
| [[#Update]] | `private` |
| [[#UpdateManhour]] | `private` |
| [[#OnClick]] | `public` |

### SetMandate

표시할 계약을 연결한다.

- **입력** `ConstructionMandate mandate` — 발주 또는 진행 중인 건설 계약
- **출력** 없음

### Update

프레임 콜백에서 진행 표시를 갱신한다.

- **입력** 없음
- **출력** 없음

### UpdateManhour

계약의 공정과 요약 텍스트를 표시한다.

- **입력** 없음
- **출력** 없음

### OnClick

현재 클릭 동작이 비어 있다.

- **입력** 없음
- **출력** 없음
