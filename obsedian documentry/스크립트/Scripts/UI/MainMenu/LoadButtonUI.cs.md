# LoadButtonUI.cs

불러오기 슬롯의 이름·요약·선택·삭제 동작을 맡는다.

[대분류](../../../../%EC%8A%A4%ED%81%AC%EB%A6%BD%ED%8A%B8%20%EB%8C%80%EB%B6%84%EB%A5%98.md) · [원본 C#](../../../../../Assets/Scripts/UI/MainMenu/LoadButtonUI.cs) · [관련 기능](../../../../%EB%A9%94%EC%9D%B8%20%EB%A9%94%EB%89%B4%EC%99%80%20%EC%84%A4%EC%A0%95.md)

## LoadButtonUI

| 함수 | 접근 |
| --- | --- |
| [[#Awake]] | `private` |
| [[#SetSaveData]] | `public` |
| [[#SetProvinceData]] | `public` |
| [[#OnClick]] | `public` |
| [[#OnDeleteClick]] | `private` |
| [[#UpdateSummary]] | `private` |

### Awake

슬롯 선택과 삭제 버튼을 연결한다.

- **입력** 없음
- **출력** 없음

### SetSaveData

슬롯명과 목록 갱신 콜백을 설정한다.

- **입력** `string name` — 대상 객체의 이름 또는 조회 키 · `LoadSelectUI loadSelectUI` — 슬롯 행을 소유하는 불러오기 목록 화면
- **출력** 없음

### SetProvinceData

기존 설정 진입점을 통해 슬롯을 연결한다.

- **입력** `string name` — 대상 객체의 이름 또는 조회 키
- **출력** 없음

### OnClick

슬롯을 확인하고 플레이 씬에서 복원하도록 선택한다.

- **입력** 없음
- **출력** 없음

### OnDeleteClick

선택한 슬롯의 삭제 확인을 연다.

- **입력** 없음
- **출력** 없음

### UpdateSummary

읽을 수 있는 저장 요약을 표시한다.

- **입력** 없음
- **출력** 없음
