# HeaderDrag.cs

팝업 헤더의 포인터 드래그로 패널 위치를 이동한다.

[대분류](../../../%EC%8A%A4%ED%81%AC%EB%A6%BD%ED%8A%B8%20%EB%8C%80%EB%B6%84%EB%A5%98.md) · [원본 C#](../../../../Assets/Scripts/UI/HeaderDrag.cs) · [관련 기능](../../../PlayScene_UI_Structure.md)

## HeaderDrag

| 함수 | 접근 |
| --- | --- |
| [[#Awake]] | `private` |
| [[#OnPointerDown]] | `private` |
| [[#OnDrag]] | `private` |

### Awake

드래그할 UI Transform과 좌표 참조를 준비한다.

- **입력** 없음
- **출력** 없음

### OnPointerDown

드래그 시작 위치를 기록한다.

- **입력** `PointerEventData eventData` — 포인터 좌표와 클릭·드래그 정보를 담은 Unity 이벤트
- **출력** 없음

### OnDrag

포인터 이동량을 패널 위치에 반영한다.

- **입력** `PointerEventData eventData` — 포인터 좌표와 클릭·드래그 정보를 담은 Unity 이벤트
- **출력** 없음
