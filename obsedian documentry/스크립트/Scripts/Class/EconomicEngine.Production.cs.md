# EconomicEngine.Production.cs

소비 카테고리의 수요와 직접 구매 진입점을 제공한다.

[대분류](../../../%EC%8A%A4%ED%81%AC%EB%A6%BD%ED%8A%B8%20%EB%8C%80%EB%B6%84%EB%A5%98.md) · [원본 C#](../../../../Assets/Scripts/Class/EconomicEngine.Production.cs) · [관련 기능](../../../%EA%B5%AD%EA%B0%80%20%EA%B3%B5%EC%9C%A0%EC%8B%9C%EC%9E%A5%20%EA%B2%BD%EB%A7%A4%EC%99%80%20%EA%B0%80%EA%B2%A9%20%ED%98%95%EC%84%B1.md)

## EconomicEngine

| 함수 | 접근 |
| --- | --- |
| [[#GetNeededByCategory]] | `private` |
| [[#ConsumeGoodsWeekly]] | `public` |

### GetNeededByCategory

인구와 생활수준, 카테고리 계수에서 필요 수량을 계산한다.

- **입력** `ProvinceEthnicPop pop` — 주민 민족집단 또는 그 집단의 저장 데이터 · `string category` — 수요를 계산하거나 구매할 상품 카테고리 이름
- **출력** `int` — 해당 주민 집단의 카테고리별 필요 수량

### ConsumeGoodsWeekly

지정한 카테고리의 상품을 접근 시장에서 주민별로 구매한다.

- **입력** `Province province` — 처리·표시할 지역 참조 또는 이름 · `string category` — 수요를 계산하거나 구매할 상품 카테고리 이름 · `bool isConnectedToCapital` — 해당 지역이 수도로 도로 연결됐는지 여부
- **출력** 없음
