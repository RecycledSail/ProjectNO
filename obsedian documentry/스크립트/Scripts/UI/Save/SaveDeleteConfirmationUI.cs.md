# SaveDeleteConfirmationUI.cs

저장 파일 삭제 확인과 취소를 담당한다.

[대분류](../../../../%EC%8A%A4%ED%81%AC%EB%A6%BD%ED%8A%B8%20%EB%8C%80%EB%B6%84%EB%A5%98.md) · [원본 C#](../../../../../Assets/Scripts/UI/Save/SaveDeleteConfirmationUI.cs) · [관련 기능](../../../../SaveManager.md)

## SaveDeleteConfirmationUI

| 함수 | 접근 |
| --- | --- |
| [[#Awake]] | `private` |
| [[#Update]] | `private` |
| [[#Show]] | `public` |
| [[#Confirm]] | `private` |
| [[#Cancel]] | `private` |
| [[#Close]] | `private` |
| [[#OnDestroy]] | `private` |

### Awake

삭제 확인 패널과 버튼을 초기화한다.

- **입력** 없음
- **출력** 없음

### Update

프레임마다 삭제 확인 창의 입력을 확인한다.

- **입력** 없음
- **출력** 없음

### Show

슬롯 이름과 확인 후 동작으로 삭제 확인 창을 연다.

- **입력** `Component requester` — 오류 대화창을 비롯한 UI 작업을 요청한 컴포넌트 · `string saveName` — 영속 디렉터리에서 사용할 슬롯 이름 · `Action onConfirm` — 삭제가 성공했을 때 호출할 후속 작업
- **출력** 없음

### Confirm

파일 삭제를 요청하고 성공 시 목록을 갱신한다.

- **입력** 없음
- **출력** 없음

### Cancel

파일 삭제를 취소하고 창을 닫는다.

- **입력** 없음
- **출력** 없음

### Close

삭제 확인 상태와 표시를 정리한다.

- **입력** 없음
- **출력** 없음

### OnDestroy

삭제 확인 인스턴스를 정리한다.

- **입력** 없음
- **출력** 없음
