# MarketUI.cs

국가 상품 시장의 목록과 팝업 탭을 제어한다.

[대분류](../../../%EC%8A%A4%ED%81%AC%EB%A6%BD%ED%8A%B8%20%EB%8C%80%EB%B6%84%EB%A5%98.md) · [원본 C#](../../../../Assets/Scripts/UI/MarketUI.cs) · [관련 기능](../../../PlayScene_UI_Structure.md)

## MarketUI

| 함수 | 접근 |
| --- | --- |
| [[#Awake]] | `private` |
| [[#Start]] | `private` |
| [[#Update]] | `private` |
| [[#OnDestroy]] | `private` |
| [[#UpdateMarketUI]] | `private` |
| [[#OpenMarketUI]] | `public` |
| [[#InitMarketList]] | `public` |
| [[#ChangeSubUI]] | `public` |
| [[#CloseMarketUI]] | `public` |

### Awake

시장 화면 인스턴스를 초기화한다.

- **입력** 없음
- **출력** 없음

### Start

시장 화면의 초기 상태와 날짜 갱신을 설정한다.

- **입력** 없음
- **출력** 없음

### Update

프레임 루프의 시장 화면 콜백이다.

- **입력** 없음
- **출력** 없음

### OnDestroy

시장 화면의 날짜 이벤트를 해제한다.

- **입력** 없음
- **출력** 없음

### UpdateMarketUI

시장이 열려 있으면 표시를 갱신한다.

- **입력** 없음
- **출력** 없음

### OpenMarketUI

시장 팝업을 열고 상품 목록을 준비한다.

- **입력** 없음
- **출력** 없음

### InitMarketList

상품 상태에서 시장 항목을 만든다.

- **입력** 없음
- **출력** 없음

### ChangeSubUI

선택한 시장 하위 화면을 표시한다.

- **입력** `int index` — 목록이나 배열에서 읽거나 변경할 위치
- **출력** 없음

### CloseMarketUI

시장 팝업을 닫는다.

- **입력** 없음
- **출력** 없음
