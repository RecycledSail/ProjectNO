# NationUI.cs

선택한 국가의 지역 목록, 외교 관계와 국가 통계를 표시한다.

[대분류](../../../%EC%8A%A4%ED%81%AC%EB%A6%BD%ED%8A%B8%20%EB%8C%80%EB%B6%84%EB%A5%98.md) · [원본 C#](../../../../Assets/Scripts/UI/NationUI.cs) · [관련 기능](../../../PlayScene_UI_Structure.md)

## NationUI

| 함수 | 접근 |
| --- | --- |
| [[#Awake]] | `private` |
| [[#Start]] | `private` |
| [[#Update]] | `private` |
| [[#OnDestroy]] | `private` |
| [[#UpdateNationUI]] | `private` |
| [[#OpenNationUI (nation)]] | `public` |
| [[#OpenNationUI (인수 없음)]] | `public` |
| [[#InitProvinceList]] | `public` |
| [[#InitDiplomacyStats]] | `public` |
| [[#InitNationStats]] | `public` |
| [[#ChangeSubUI]] | `public` |
| [[#CloseNationUI]] | `public` |

### Awake

국가 화면 인스턴스를 초기화한다.

- **입력** 없음
- **출력** 없음

### Start

국가 화면의 시작 상태와 날짜 갱신을 설정한다.

- **입력** 없음
- **출력** 없음

### Update

프레임 루프의 국가 화면 콜백이다.

- **입력** 없음
- **출력** 없음

### OnDestroy

국가 화면의 갱신 이벤트를 해제한다.

- **입력** 없음
- **출력** 없음

### UpdateNationUI

열려 있는 국가 화면의 표시를 갱신한다.

- **입력** 없음
- **출력** 없음

### OpenNationUI (nation)

플레이어 국가의 화면을 연다.

- **입력** `Nation nation` — 조회·갱신·설정할 대상 국가
- **출력** 없음

### OpenNationUI (인수 없음)

지정한 국가의 화면을 연다.

- **입력** 없음
- **출력** 없음

### InitProvinceList

지정 국가의 지역 버튼을 구성한다.

- **입력** 없음
- **출력** 없음

### InitDiplomacyStats

국가의 동맹·적대 상태를 표시한다.

- **입력** 없음
- **출력** 없음

### InitNationStats

국가 인구 등 요약 통계를 표시한다.

- **입력** 없음
- **출력** 없음

### ChangeSubUI

선택한 국가 하위 패널을 표시한다.

- **입력** `int index` — 목록이나 배열에서 읽거나 변경할 위치
- **출력** 없음

### CloseNationUI

국가 화면을 닫는다.

- **입력** 없음
- **출력** 없음
