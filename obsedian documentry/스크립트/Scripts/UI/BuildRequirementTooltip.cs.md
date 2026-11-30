# BuildRequirementTooltip.cs

건설 조건 안내를 포인터 위치에 표시한다.

[대분류](../../../%EC%8A%A4%ED%81%AC%EB%A6%BD%ED%8A%B8%20%EB%8C%80%EB%B6%84%EB%A5%98.md) · [원본 C#](../../../../Assets/Scripts/UI/BuildRequirementTooltip.cs) · [관련 기능](../../../PlayScene_UI_Structure.md)

## BuildRequirementTooltip

| 함수 | 접근 |
| --- | --- |
| [[#SetMessage]] | `public` |
| [[#OnPointerEnter]] | `public` |
| [[#OnPointerExit]] | `public` |
| [[#Update]] | `private` |
| [[#ShowOrHide]] | `private` |
| [[#Hide]] | `private` |
| [[#EnsureTooltip]] | `private` |
| [[#PositionTooltip]] | `private` |

### SetMessage

현재 건설 조건의 안내 문구를 설정한다.

- **입력** `string tooltipMessage` — 발주 불가 이유 또는 건설 조건을 표시할 문구
- **출력** 없음

### OnPointerEnter

포인터가 들어오면 안내 표시 조건을 평가한다.

- **입력** `PointerEventData eventData` — 포인터 좌표와 클릭·드래그 정보를 담은 Unity 이벤트
- **출력** 없음

### OnPointerExit

포인터가 나가면 안내를 숨긴다.

- **입력** `PointerEventData eventData` — 포인터 좌표와 클릭·드래그 정보를 담은 Unity 이벤트
- **출력** 없음

### Update

프레임마다 안내의 위치 또는 표시 조건을 갱신한다.

- **입력** 없음
- **출력** 없음

### ShowOrHide

메시지와 호버 상태에 따라 안내 표시를 갱신한다.

- **입력** 없음
- **출력** 없음

### Hide

안내 오브젝트를 숨긴다.

- **입력** 없음
- **출력** 없음

### EnsureTooltip

안내에 필요한 패널과 텍스트를 준비한다.

- **입력** 없음
- **출력** 없음

### PositionTooltip

화면 좌표에 맞춰 안내의 위치를 정한다.

- **입력** 없음
- **출력** 없음
