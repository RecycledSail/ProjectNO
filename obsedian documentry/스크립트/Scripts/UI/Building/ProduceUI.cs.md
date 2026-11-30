# ProduceUI.cs

건물 생산 항목의 종류와 수량을 표시한다.

[대분류](../../../../%EC%8A%A4%ED%81%AC%EB%A6%BD%ED%8A%B8%20%EB%8C%80%EB%B6%84%EB%A5%98.md) · [원본 C#](../../../../../Assets/Scripts/UI/Building/ProduceUI.cs) · [관련 기능](../../../../PlayScene_UI_Structure.md)

## ProduceUI

| 함수 | 접근 |
| --- | --- |
| [[#SetProduceData]] | `public` |
| [[#Refresh]] | `public` |
| [[#Update]] | `private` |
| [[#UpdateCount]] | `private` |
| [[#OnClick]] | `public` |
| [[#OnDestroy]] | `private` |

### SetProduceData

생산 상세 표시에 필요한 항목을 연결한다.

- **입력** `Nation nation` — 조회·갱신·설정할 대상 국가 · `string productName` — 조회하거나 주문할 상품명
- **출력** 없음

### Refresh

연결된 생산 데이터의 표시를 갱신한다.

- **입력** 없음
- **출력** 없음

### Update

프레임 루프의 생산 항목 콜백이다.

- **입력** 없음
- **출력** 없음

### UpdateCount

해당 항목의 수량 표시를 갱신한다.

- **입력** 없음
- **출력** 없음

### OnClick

건설 화면의 선택 상품으로 지정하고 상세 표시를 갱신한다.

- **입력** 없음
- **출력** 없음

### OnDestroy

현재 제거 작업이 비어 있다.

- **입력** 없음
- **출력** 없음
