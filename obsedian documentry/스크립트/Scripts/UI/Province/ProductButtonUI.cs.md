# ProductButtonUI.cs

시장 상품 행의 가격·수요·공급·재고 표시를 맡는다.

[대분류](../../../../%EC%8A%A4%ED%81%AC%EB%A6%BD%ED%8A%B8%20%EB%8C%80%EB%B6%84%EB%A5%98.md) · [원본 C#](../../../../../Assets/Scripts/UI/Province/ProductButtonUI.cs) · [관련 기능](../../../../PlayScene_UI_Structure.md)

## ProductButtonUI

| 함수 | 접근 |
| --- | --- |
| [[#SetProductOrigin]] | `public` |
| [[#Update]] | `private` |
| [[#UpdateProductButtonUI]] | `private` |
| [[#OnClick]] | `public` |
| [[#OnDestroy]] | `private` |

### SetProductOrigin

표시할 상품 데이터를 연결한다.

- **입력** `ProductState productState` — 화면이나 정산에 사용할 상품 상태
- **출력** 없음

### Update

프레임 루프의 상품 항목 콜백이다.

- **입력** 없음
- **출력** 없음

### UpdateProductButtonUI

상품 통계와 가격 표시를 갱신한다.

- **입력** 없음
- **출력** 없음

### OnClick

상품 항목 클릭 콜백을 처리한다.

- **입력** 없음
- **출력** 없음

### OnDestroy

상품 행의 UI 갱신 이벤트를 해제한다.

- **입력** 없음
- **출력** 없음
