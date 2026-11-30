# SquadUI.cs

연대 상세 화면에서 개별 분대 요약을 표시한다.

[대분류](../../../../%EC%8A%A4%ED%81%AC%EB%A6%BD%ED%8A%B8%20%EB%8C%80%EB%B6%84%EB%A5%98.md) · [원본 C#](../../../../../Assets/Scripts/UI/Army/SquadUI.cs) · [관련 기능](../../../../PlayScene_UI_Structure.md)

## SquadUI

| 함수 | 접근 |
| --- | --- |
| [[#SetSquadData]] | `public` |
| [[#OnDestroy]] | `private` |
| [[#Update]] | `private` |
| [[#UpdatePopCount]] | `private` |
| [[#OnClick]] | `public` |

### SetSquadData

분대를 연결하고 이름과 병력 표시를 초기화한다.

- **입력** `Squad squad` — UI나 연대에서 처리할 분대
- **출력** 없음

### OnDestroy

날짜 UI 갱신 연결을 해제한다.

- **입력** 없음
- **출력** 없음

### Update

프레임 루프의 분대 항목 콜백이다.

- **입력** 없음
- **출력** 없음

### UpdatePopCount

분대의 현재 병력 표시를 갱신한다.

- **입력** 없음
- **출력** 없음

### OnClick

분대 항목 클릭 콜백이다.

- **입력** 없음
- **출력** 없음
