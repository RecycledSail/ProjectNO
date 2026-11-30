# NationSelectButtonUI.cs

국가 이름을 표시하고 클릭으로 새 게임 국가를 선택한다.

[대분류](../../../../%EC%8A%A4%ED%81%AC%EB%A6%BD%ED%8A%B8%20%EB%8C%80%EB%B6%84%EB%A5%98.md) · [원본 C#](../../../../../Assets/Scripts/UI/MainMenu/NationSelectButtonUI.cs) · [관련 기능](../../../../%EB%A9%94%EC%9D%B8%20%EB%A9%94%EB%89%B4%EC%99%80%20%EC%84%A4%EC%A0%95.md)

## NationSelectButtonUI

| 함수 | 접근 |
| --- | --- |
| [[#Awake]] | `private` |
| [[#SetNationData]] | `public` |
| [[#OnClick]] | `private` |

### Awake

국가 선택 버튼의 콜백을 연결한다.

- **입력** 없음
- **출력** 없음

### SetNationData

표시할 국가의 키와 이름을 설정한다.

- **입력** `Nation nation` — 조회·갱신·설정할 대상 국가 · `NationSelectUI selectUI` — 국가 항목을 소유하는 국가 선택 화면
- **출력** 없음

### OnClick

연결한 국가 선택을 화면에 전달한다.

- **입력** 없음
- **출력** 없음
