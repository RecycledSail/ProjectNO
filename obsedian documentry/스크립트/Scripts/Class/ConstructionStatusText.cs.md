# ConstructionStatusText.cs

공사 대기열과 툴팁의 상태·공정·비용 문자열을 만든다.

[대분류](../../../%EC%8A%A4%ED%81%AC%EB%A6%BD%ED%8A%B8%20%EB%8C%80%EB%B6%84%EB%A5%98.md) · [원본 C#](../../../../Assets/Scripts/Class/ConstructionStatusText.cs) · [관련 기능](../../../%EA%B1%B4%EC%84%A4%20%EC%8B%9C%EC%8A%A4%ED%85%9C%20%ED%98%84%ED%99%A9.md)

## ConstructionStatusText

| 함수 | 접근 |
| --- | --- |
| [[#Summary]] | `public` |
| [[#Format]] | `public` |
| [[#State]] | `private` |
| [[#EstimateRemaining]] | `private` |
| [[#Money]] | `private` |

### Summary

짧은 상태와 공정률을 두 줄로 표시한다.

- **입력** `ConstructionMandate mandate` — 발주 또는 진행 중인 건설 계약
- **출력** `string` — 대기열의 공사 상태와 공정률 문구

### Format

공정과 자재·비용 정보를 포함한 툴팁을 만든다.

- **입력** `ConstructionMandate mandate` — 발주 또는 진행 중인 건설 계약
- **출력** `string` — 공정률·자재 상태·비용이 들어간 상세 표시 문구

### State

계약 상태를 짧은 또는 상세 표시 문자열로 변환한다.

- **입력** `ConstructionMandate mandate` — 발주 또는 진행 중인 건설 계약 · `bool compact` — 짧은 공사 상태 문구를 사용할지 여부 (기본값 `true`)
- **출력** `string` — 계약의 현재 상태를 UI에 표시할 문자열

### EstimateRemaining

현재 접근 시장의 기준가격으로 부족 자재의 비용을 추산한다.

- **입력** `ConstructionMandate mandate` — 발주 또는 진행 중인 건설 계약
- **출력** `string` — 부족 자재의 예상 가격 문구. 가격을 구할 수 없으면 `Unavailable`

### Money

정수 금액을 자릿수 구분이 있는 문자열로 변환한다.

- **입력** `long amount` — 이체·구매·표시할 금액 또는 수량
- **출력** `string` — 천 단위 구분이 있는 금액 문자열
