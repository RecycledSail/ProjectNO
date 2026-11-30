# UIManager.cs

상단 상태 바와 공용 팝업 스택, 저장 진입점 및 날짜 표시를 관리한다.

[대분류](../../../%EC%8A%A4%ED%81%AC%EB%A6%BD%ED%8A%B8%20%EB%8C%80%EB%B6%84%EB%A5%98.md) · [원본 C#](../../../../Assets/Scripts/UI/UIManager.cs) · [관련 기능](../../../PlayScene_UI_Structure.md)

## UIManager

| 함수 | 접근 |
| --- | --- |
| [[#Awake]] | `private` |
| [[#Start]] | `private` |
| [[#OnDestroy]] | `private` |
| [[#Update]] | `private` |
| [[#UpdateTopUI]] | `private` |
| [[#ShortenValue]] | `public` |
| [[#UpdateCurrencyText]] | `private` |
| [[#UpdatePopulation]] | `private` |
| [[#UpdateGDP]] | `private` |
| [[#UpdateNationName]] | `private` |
| [[#UpdateUIDate]] | `private` |
| [[#GoBackPopUp]] | `public` |
| [[#ReplacePopUp]] | `public` |
| [[#SavePopUp]] | `private` |
| [[#ClosePopUp]] | `public` |
| [[#SaveGame]] | `public` |

### Awake

UI 관리 인스턴스와 팝업 상태를 초기화한다.

- **입력** 없음
- **출력** 없음

### Start

날짜 UI 이벤트를 연결한다.

- **입력** 없음
- **출력** 없음

### OnDestroy

날짜 UI 이벤트 연결을 해제한다.

- **입력** 없음
- **출력** 없음

### Update

프레임 루프의 전체 UI 콜백이다.

- **입력** 없음
- **출력** 없음

### UpdateTopUI

상단 날짜·인구·통화·GDP·국가 표시를 갱신한다.

- **입력** 없음
- **출력** 없음

### ShortenValue

큰 수를 단위 접미사가 있는 표시 문자열로 압축한다.

- **입력** `long val` — 축약해서 표시할 숫자
- **출력** `string` — 큰 수를 단위 접미사로 간추린 표시 문자열

### UpdateCurrencyText

국가 재산 표시를 갱신한다.

- **입력** 없음
- **출력** 없음

### UpdatePopulation

국가 인구 표시를 갱신한다.

- **입력** 없음
- **출력** 없음

### UpdateGDP

국가 GDP 표시를 갱신한다.

- **입력** 없음
- **출력** 없음

### UpdateNationName

선택 국가의 이름 표시를 갱신한다.

- **입력** 없음
- **출력** 없음

### UpdateUIDate

현재 게임 날짜와 배속 표시를 갱신한다.

- **입력** 없음
- **출력** 없음

### GoBackPopUp

이전 팝업으로 돌아간다.

- **입력** 없음
- **출력** 없음

### ReplacePopUp

현재 팝업을 새 팝업으로 교체한다.

- **입력** `GameObject go` — 활성 팝업을 대신해 표시할 패널 오브젝트
- **출력** `bool` — 개요의 작업이나 검사에 성공하면 `true`, 아니면 `false`

### SavePopUp

팝업을 스택에 저장하고 지정 팝업을 표시한다.

- **입력** 없음
- **출력** `bool` — 개요의 작업이나 검사에 성공하면 `true`, 아니면 `false`

### ClosePopUp

지정 팝업을 닫고 스택 상태를 갱신한다.

- **입력** 없음
- **출력** 없음

### SaveGame

저장 패널을 연다.

- **입력** 없음
- **출력** 없음
