# NationSelectUI.cs

새 게임의 국가 버튼을 생성하고 플레이 국가를 선택한다.

[대분류](../../../../%EC%8A%A4%ED%81%AC%EB%A6%BD%ED%8A%B8%20%EB%8C%80%EB%B6%84%EB%A5%98.md) · [원본 C#](../../../../../Assets/Scripts/UI/MainMenu/NationSelectUI.cs) · [관련 기능](../../../../%EB%A9%94%EC%9D%B8%20%EB%A9%94%EB%89%B4%EC%99%80%20%EC%84%A4%EC%A0%95.md)

## NationSelectUI

| 함수 | 접근 |
| --- | --- |
| [[#OnEnable]] | `private` |
| [[#RefreshNationButtons]] | `private` |
| [[#SelectNation]] | `public` |
| [[#OnBack]] | `public` |

### OnEnable

국가 선택 화면 활성화 시 목록을 갱신한다.

- **입력** 없음
- **출력** 없음

### RefreshNationButtons

국가 카탈로그에서 선택 버튼을 만든다.

- **입력** 없음
- **출력** 없음

### SelectNation

선택 국가를 기록하고 플레이 씬을 연다.

- **입력** `string nationCode` — 국가 카탈로그에서 사용할 선택 국가 키
- **출력** 없음

### OnBack

국가 선택에서 메인 메뉴로 돌아간다.

- **입력** 없음
- **출력** 없음
