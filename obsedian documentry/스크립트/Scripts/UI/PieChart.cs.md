# PieChart.cs

비율에 따라 UI 부채꼴을 생성하고 색을 설정한다.

[대분류](../../../%EC%8A%A4%ED%81%AC%EB%A6%BD%ED%8A%B8%20%EB%8C%80%EB%B6%84%EB%A5%98.md) · [원본 C#](../../../../Assets/Scripts/UI/PieChart.cs) · [관련 기능](../../../PlayScene_UI_Structure.md)

## PieChart

| 함수 | 접근 |
| --- | --- |
| [[#Start]] | `private` |
| [[#Update]] | `private` |
| [[#UpdatePieChart]] | `public` |
| [[#InstantiatePieElement]] | `private` |

### Start

원형 차트의 시작 콜백이다.

- **입력** 없음
- **출력** 없음

### Update

프레임 루프의 차트 콜백이다.

- **입력** 없음
- **출력** 없음

### UpdatePieChart

전달받은 그룹별 비중에 맞춰 차트 요소를 갱신한다.

- **입력** `List<ProvinceEthnicPop> pops` — 지역의 민족집단 목록
- **출력** 없음

### InstantiatePieElement

지정 색과 비율의 부채꼴 UI 요소를 만든다.

- **입력** `float fillAmount` — 원형 차트에서 부채꼴이 차지할 채움 비율 · `int index` — 목록이나 배열에서 읽거나 변경할 위치
- **출력** 없음
