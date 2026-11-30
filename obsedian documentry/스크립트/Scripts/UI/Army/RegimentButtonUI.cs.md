# RegimentButtonUI.cs

목록에서 개별 연대의 요약과 상세 화면 진입을 맡는다.

[대분류](../../../../%EC%8A%A4%ED%81%AC%EB%A6%BD%ED%8A%B8%20%EB%8C%80%EB%B6%84%EB%A5%98.md) · [원본 C#](../../../../../Assets/Scripts/UI/Army/RegimentButtonUI.cs) · [관련 기능](../../../../PlayScene_UI_Structure.md)

## RegimentButtonUI

| 함수 | 접근 |
| --- | --- |
| [[#SetRegimentData]] | `public` |
| [[#Update]] | `private` |
| [[#OnDestroy]] | `private` |
| [[#UpdatePopCount]] | `private` |
| [[#OnClick]] | `public` |

### SetRegimentData

연대를 연결하고 이름·병력 표시를 초기화한다.

- **입력** `Nation nation` — 조회·갱신·설정할 대상 국가 · `Regiment regiment` — 등록·표시·집계할 대상 연대
- **출력** 없음

### Update

프레임 루프의 연대 항목 콜백이다.

- **입력** 없음
- **출력** 없음

### OnDestroy

등록했던 UI 갱신 이벤트를 해제한다.

- **입력** 없음
- **출력** 없음

### UpdatePopCount

연대 병력을 집계해 숫자 표시를 갱신한다.

- **입력** 없음
- **출력** 없음

### OnClick

연결된 연대의 상세 화면을 연다.

- **입력** 없음
- **출력** 없음
