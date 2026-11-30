# FinanceUI.cs

재정 팝업에서 예산 규모, 정책 비율, 적용액을 조정한다.

[대분류](../../../%EC%8A%A4%ED%81%AC%EB%A6%BD%ED%8A%B8%20%EB%8C%80%EB%B6%84%EB%A5%98.md) · [원본 C#](../../../../Assets/Scripts/UI/FinanceUI.cs) · [관련 기능](../../../PlayScene_UI_Structure.md)

## FinanceUI

| 함수 | 접근 |
| --- | --- |
| [[#Awake]] | `private` |
| [[#Start]] | `private` |
| [[#SetupSlider]] | `private` |
| [[#SetupFinanceStepSlider]] | `private` |
| [[#OnDestroy]] | `private` |
| [[#UpdateFinanceUI]] | `private` |
| [[#OpenFinanceUI (nation)]] | `public` |
| [[#OpenFinanceUI (인수 없음)]] | `public` |
| [[#InitFinanceView (인수 없음)]] | `public` |
| [[#InitFinanceView (reloadSliders)]] | `private` |
| [[#RefreshFinanceTexts]] | `private` |
| [[#RefreshFinanceStepText]] | `private` |
| [[#LoadBudgetSliders]] | `private` |
| [[#GetPolicyPercentagesOrDefault]] | `private` |
| [[#TryHasValidSliderTotal]] | `private` |
| [[#OnSliderChanged]] | `private` |
| [[#NormalizeBudgetSliders]] | `private` |
| [[#GetBudgetSliders]] | `private` |
| [[#GetBudgetSliderValues]] | `private` |
| [[#ApplyBudgetSliderValues]] | `private` |
| [[#SaveBudgetSliderValues]] | `private` |
| [[#AllocateBoundedPercentages]] | `private` |
| [[#GetTotalWeight]] | `private` |
| [[#GetWeight]] | `private` |
| [[#RefreshPctLabels]] | `private` |
| [[#ApplyPolicyFromSliders]] | `private` |
| [[#PctToAmount]] | `private` |
| [[#GetWeeklyFinanceBudget]] | `private` |
| [[#ChangeSubUI]] | `public` |
| [[#CloseFinanceUI]] | `public` |

### Awake

재정 화면 인스턴스와 참조를 초기화한다.

- **입력** 없음
- **출력** 없음

### Start

재정 슬라이더와 날짜 갱신을 연결한다.

- **입력** 없음
- **출력** 없음

### SetupSlider

예산 슬라이더의 정수 범위와 콜백을 설정한다.

- **입력** `Slider s` — 값을 조회할 Slider 컴포넌트
- **출력** 없음

### SetupFinanceStepSlider

재정 규모 슬라이더의 입력 조건을 설정한다.

- **입력** 없음
- **출력** 없음

### OnDestroy

재정 화면의 날짜 갱신 연결을 해제한다.

- **입력** 없음
- **출력** 없음

### UpdateFinanceUI

팝업에 보이는 재정 수치와 정책 값을 갱신한다.

- **입력** 없음
- **출력** 없음

### OpenFinanceUI (nation)

플레이어 국가를 대상으로 재정 팝업을 연다.

- **입력** `Nation nation` — 조회·갱신·설정할 대상 국가
- **출력** 없음

### OpenFinanceUI (인수 없음)

지정 국가를 대상으로 재정 팝업을 연다.

- **입력** 없음
- **출력** 없음

### InitFinanceView (인수 없음)

플레이어 국가의 값으로 재정 화면을 구성한다.

- **입력** 없음
- **출력** 없음

### InitFinanceView (reloadSliders)

지정 국가의 값으로 재정 화면을 구성한다.

- **입력** `bool reloadSliders` — 현재 정책에서 슬라이더 값을 다시 읽을지 여부
- **출력** 없음

### RefreshFinanceTexts

국가 재정과 물가 텍스트를 갱신한다.

- **입력** 없음
- **출력** 없음

### RefreshFinanceStepText

재정 규모 입력에 대응하는 금액 표시를 갱신한다.

- **입력** 없음
- **출력** 없음

### LoadBudgetSliders

현재 국가 정책에 맞춰 예산 슬라이더를 설정한다.

- **입력** 없음
- **출력** 없음

### GetPolicyPercentagesOrDefault

정책 배분액을 비중으로 바꾸고 기본값을 처리한다.

- **입력** `GovernmentBudget budget` — 주문에 사용할 금액 또는 화면이 편집하는 예산 정책
- **출력** `float[]` — 현재 정책에서 계산했거나 초기화에 사용할 예산 비율 배열

### TryHasValidSliderTotal

현재 비중 배열의 유효 범위와 합계를 확인한다.

- **입력** 없음
- **출력** `bool` — 개요의 작업이나 검사에 성공하면 `true`, 아니면 `false`

### OnSliderChanged

예산 슬라이더 변경을 정규화하고 표시와 정책에 반영한다.

- **입력** `Slider changedSlider` — 사용자가 방금 값을 변경한 예산 슬라이더
- **출력** 없음

### NormalizeBudgetSliders

선택한 값과 총합 조건에 맞춰 예산 비중을 조정한다.

- **입력** `Slider changedSlider` — 사용자가 방금 값을 변경한 예산 슬라이더
- **출력** 없음

### GetBudgetSliders

예산 항목 슬라이더 목록을 반환한다.

- **입력** 없음
- **출력** `Slider[]` — 편집할 예산 항목별 슬라이더 목록

### GetBudgetSliderValues

예산 항목의 현재 비중을 배열로 읽는다.

- **입력** `Slider[] sliders` — 예산 슬라이더 배열
- **출력** `float[]` — 현재 예산 항목별 슬라이더 비율 배열

### ApplyBudgetSliderValues

지정한 비중을 슬라이더에 반영한다.

- **입력** `Slider[] sliders` — 예산 슬라이더 배열 · `float[] values` — 합산·변환·적용할 값들의 목록
- **출력** 없음

### SaveBudgetSliderValues

현재 비중을 슬라이더 조정의 기준으로 기록한다.

- **입력** 없음
- **출력** 없음

### AllocateBoundedPercentages

가중치와 상한을 적용해 정수 비중을 할당한다.

- **입력** `float[] currentValues` — 각 재정 슬라이더의 현재 비중 배열 · `IReadOnlyList<int> targetIndices` — 비율을 다시 배분할 슬라이더 인덱스 목록 · `float targetTotal` — 복수 비중을 조정한 뒤 목표로 할 합계
- **출력** `float[]` — 총합과 항목별 상한에 맞게 배정된 비율 배열

### GetTotalWeight

예산 할당에 쓸 가중치의 합계를 구한다.

- **입력** `float[] values` — 합산·변환·적용할 값들의 목록 · `IReadOnlyList<int> indices` — 배정·가중치 계산에 사용할 배열 인덱스 목록
- **출력** `float` — 요청한 인덱스에서 읽은 가중치 합계

### GetWeight

지정된 위치의 유효한 가중치를 읽는다.

- **입력** `float value` — 검증·변환·할당할 값
- **출력** `float` — 지정 항목에 사용할 유효한 가중치

### RefreshPctLabels

현재 비중을 각 예산 항목의 라벨에 표시한다.

- **입력** 없음
- **출력** 없음

### ApplyPolicyFromSliders

슬라이더의 비중을 금액으로 환산해 정책에 적용한다.

- **입력** 없음
- **출력** 없음

### PctToAmount

총 예산과 정수 비중을 금액으로 변환한다.

- **입력** `float pct` — 예산 배분 비율 · `long total` — 배분하거나 집계할 값의 총합
- **출력** `long` — 배정 비율을 금액으로 환산한 결과

### GetWeeklyFinanceBudget

재정 화면에서 적용할 주간 총 예산을 구한다.

- **입력** 없음
- **출력** `long` — 현재 재정 화면에서 분배할 주간 예산

### ChangeSubUI

선택한 재정 하위 화면을 표시한다.

- **입력** `int index` — 목록이나 배열에서 읽거나 변경할 위치
- **출력** 없음

### CloseFinanceUI

재정 팝업을 닫는다.

- **입력** 없음
- **출력** 없음
