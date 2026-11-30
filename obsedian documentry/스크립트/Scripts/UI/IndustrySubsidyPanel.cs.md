# IndustrySubsidyPanel.cs

산업별 지원금 입력 행을 만들고 지원금 합계를 표시한다.

[대분류](../../../%EC%8A%A4%ED%81%AC%EB%A6%BD%ED%8A%B8%20%EB%8C%80%EB%B6%84%EB%A5%98.md) · [원본 C#](../../../../Assets/Scripts/UI/IndustrySubsidyPanel.cs) · [관련 기능](../../../PlayScene_UI_Structure.md)

## IndustrySubsidyPanel

| 함수 | 접근 |
| --- | --- |
| [[#Awake]] | `private` |
| [[#Open]] | `public` |
| [[#Close]] | `public` |
| [[#OnRowAmountChanged]] | `public` |
| [[#Refresh]] | `private` |
| [[#RebuildRows]] | `private` |
| [[#RefreshTotalDisplay]] | `private` |

### Awake

지원금 패널의 시작 상태를 설정한다.

- **입력** 없음
- **출력** 없음

### Open

지정한 재정 화면과 국가 정책에 맞춰 지원금 패널을 연다.

- **입력** `Nation nation` — 조회·갱신·설정할 대상 국가
- **출력** 없음

### Close

지원금 패널을 닫는다.

- **입력** 없음
- **출력** 없음

### OnRowAmountChanged

입력을 읽어 산업 지원금과 합계를 갱신한다.

- **입력** 없음
- **출력** 없음

### Refresh

현재 정책에서 입력 행과 합계를 새로 읽는다.

- **입력** 없음
- **출력** 없음

### RebuildRows

산업 유형별 지원금 입력 행을 생성한다.

- **입력** 없음
- **출력** 없음

### RefreshTotalDisplay

전체 산업 지원금의 합계를 표시한다.

- **입력** 없음
- **출력** 없음
