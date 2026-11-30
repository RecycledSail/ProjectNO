# BuildingButtonUI.cs

국가 내 건물 유형별 총 레벨을 표시한다.

[대분류](../../../../%EC%8A%A4%ED%81%AC%EB%A6%BD%ED%8A%B8%20%EB%8C%80%EB%B6%84%EB%A5%98.md) · [원본 C#](../../../../../Assets/Scripts/UI/Building/BuildingButtonUI.cs) · [관련 기능](../../../../PlayScene_UI_Structure.md)

## BuildingButtonUI

| 함수 | 접근 |
| --- | --- |
| [[#SetBuildingData]] | `public` |
| [[#Update]] | `private` |
| [[#UpdateCount]] | `private` |
| [[#OnClick]] | `public` |

### SetBuildingData

건물 유형을 설정하고 이름과 수량 표시를 갱신한다.

- **입력** `Nation nation` — 조회·갱신·설정할 대상 국가 · `BuildingType buildingType` — 생성·조회·발주할 건물 유형 정의
- **출력** 없음

### Update

프레임마다 수량 표시를 갱신한다.

- **입력** 없음
- **출력** 없음

### UpdateCount

국가의 지역에서 해당 유형 건물의 레벨 합계를 표시한다.

- **입력** 없음
- **출력** 없음

### OnClick

현재 클릭 동작이 비어 있다.

- **입력** 없음
- **출력** 없음
