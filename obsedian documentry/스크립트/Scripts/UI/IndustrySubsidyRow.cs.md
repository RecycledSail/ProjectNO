# IndustrySubsidyRow.cs

산업 이름과 지원금 입력 필드를 연결한다.

[대분류](../../../%EC%8A%A4%ED%81%AC%EB%A6%BD%ED%8A%B8%20%EB%8C%80%EB%B6%84%EB%A5%98.md) · [원본 C#](../../../../Assets/Scripts/UI/IndustrySubsidyRow.cs) · [관련 기능](../../../PlayScene_UI_Structure.md)

## IndustrySubsidyRow

| 함수 | 접근 |
| --- | --- |
| [[#Setup]] | `public` |
| [[#GetAmount]] | `public` |

### Setup

산업 이름, 지원액과 편집 콜백을 설정한다.

- **입력**
  - `string typeName` — 건물이나 리플렉션 대상 형식의 이름
  - `float avgSaturation` — 정산에 기록할 평균 수급 포화도
  - `long totalGain` — 판매를 통해 받은 총액
  - `long currentAmount` — 현재 설정된 예산 금액
  - `IndustrySubsidyPanel panel` — 편집할 산업 지원금 패널
- **출력** 없음

### GetAmount

입력 문자열을 지원금 금액으로 해석한다.

- **입력** 없음
- **출력** `long` — 입력란에서 해석한 산업 지원 금액
