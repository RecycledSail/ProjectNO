# BudgetUI.cs

슬라이더로 예산 비중을 편집하고 합계와 물가 상태를 표시한다.

[대분류](../../../%EC%8A%A4%ED%81%AC%EB%A6%BD%ED%8A%B8%20%EB%8C%80%EB%B6%84%EB%A5%98.md) · [원본 C#](../../../../Assets/Scripts/UI/BudgetUI.cs) · [관련 기능](../../../PlayScene_UI_Structure.md)

## BudgetUI

| 함수 | 접근 |
| --- | --- |
| [[#Start]] | `private` |
| [[#OnDestroy]] | `private` |
| [[#Open]] | `public` |
| [[#Close]] | `public` |
| [[#RefreshIfOpen]] | `private` |
| [[#Refresh]] | `private` |
| [[#RefreshTotal]] | `private` |
| [[#OnConfirm]] | `private` |
| [[#BindSlider]] | `private` |
| [[#SetSliderMax]] | `private` |
| [[#ResetSliders]] | `private` |
| [[#SetSliderValue]] | `private` |
| [[#GetSliderValue]] | `private` |
| [[#Set]] | `private` |
| [[#InflationColor]] | `private` |

### Start

슬라이더·버튼·날짜 갱신 이벤트를 연결한다.

- **입력** 없음
- **출력** 없음

### OnDestroy

예산 UI의 날짜 갱신 이벤트를 해제한다.

- **입력** 없음
- **출력** 없음

### Open

예산 화면을 열어 현재 값을 읽는다.

- **입력** 없음
- **출력** 없음

### Close

예산 화면을 닫는다.

- **입력** 없음
- **출력** 없음

### RefreshIfOpen

예산 화면이 열려 있을 때 표시를 갱신한다.

- **입력** 없음
- **출력** 없음

### Refresh

국가 예산과 물가 상태로 슬라이더와 라벨을 갱신한다.

- **입력** 없음
- **출력** 없음

### RefreshTotal

슬라이더 설정을 합산하고 확인 가능 여부를 갱신한다.

- **입력** 없음
- **출력** 없음

### OnConfirm

설정값을 국가의 예산 정책에 적용한다.

- **입력** 없음
- **출력** 없음

### BindSlider

슬라이더 변경 콜백을 연결한다.

- **입력**
  - `Slider slider` — 값을 읽거나 범위와 이벤트를 설정할 Slider
  - `TMP_InputField input` — 수치가 입력되는 TextMeshPro 필드
  - `TMP_Text preview` — 조정 중인 예산 금액을 보여줄 라벨
  - `string label` — 표시할 UI 라벨 또는 레이아웃 내용
- **출력** 없음

### SetSliderMax

슬라이더가 표시할 최대값을 설정한다.

- **입력** `Slider slider` — 값을 읽거나 범위와 이벤트를 설정할 Slider · `long max` — 허용할 값의 상한
- **출력** 없음

### ResetSliders

예산 슬라이더의 값을 초기화한다.

- **입력** 없음
- **출력** 없음

### SetSliderValue

슬라이더 값과 관련 라벨을 갱신한다.

- **입력** `Slider slider` — 값을 읽거나 범위와 이벤트를 설정할 Slider · `TMP_InputField input` — 수치가 입력되는 TextMeshPro 필드 · `long value` — 검증·변환·할당할 값
- **출력** 없음

### GetSliderValue

슬라이더의 현재 값을 정수로 읽는다.

- **입력** `Slider slider` — 값을 읽거나 범위와 이벤트를 설정할 Slider
- **출력** `long` — 슬라이더에 설정된 정수 배분값

### Set

텍스트 참조가 있으면 지정한 내용을 표시한다.

- **입력** `TMP_Text label` — 가격·금액 등 수치를 써 넣을 TextMeshPro 라벨 · `string text` — 텍스트 UI 객체 또는 화면에 표시할 문자열
- **출력** 없음

### InflationColor

인플레이션 값에 해당하는 색을 고른다.

- **입력** `float rate` — 색상 기준에 사용할 인플레이션율
- **출력** `Color` — 현재 물가 변화에 대응하는 표시색
