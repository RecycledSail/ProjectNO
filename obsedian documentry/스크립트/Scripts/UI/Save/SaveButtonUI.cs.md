# SaveButtonUI.cs

저장 화면에서 기존 슬롯을 선택하거나 삭제한다.

[대분류](../../../../%EC%8A%A4%ED%81%AC%EB%A6%BD%ED%8A%B8%20%EB%8C%80%EB%B6%84%EB%A5%98.md) · [원본 C#](../../../../../Assets/Scripts/UI/Save/SaveButtonUI.cs) · [관련 기능](../../../../SaveManager.md)

## SaveButtonUI

| 함수 | 접근 |
| --- | --- |
| [[#Awake]] | `private` |
| [[#SetSaveData]] | `public` |
| [[#SetName]] | `public` |
| [[#OnClick]] | `public` |
| [[#OnDeleteClick]] | `private` |
| [[#UpdateSummary]] | `private` |

### Awake

저장 슬롯의 선택·삭제 버튼을 연결한다.

- **입력** 없음
- **출력** 없음

### SetSaveData

슬롯 이름과 삭제 후 목록 갱신 동작을 설정한다.

- **입력** `string name` — 대상 객체의 이름 또는 조회 키 · `SaveUI saveUI` — 슬롯이 속한 저장 화면
- **출력** 없음

### SetName

기존 설정 진입점을 통해 슬롯 이름을 연결한다.

- **입력** `string name` — 대상 객체의 이름 또는 조회 키
- **출력** 없음

### OnClick

선택 슬롯에 바로 저장하고 성공하면 메인 메뉴로 이동한다.

- **입력** 없음
- **출력** 없음

### OnDeleteClick

저장 슬롯의 삭제 확인을 연다.

- **입력** 없음
- **출력** 없음

### UpdateSummary

해당 슬롯의 국가·GDP·연도 요약을 표시한다.

- **입력** 없음
- **출력** 없음
