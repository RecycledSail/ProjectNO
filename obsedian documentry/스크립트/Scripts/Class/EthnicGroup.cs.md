# EthnicGroup.cs

종족·문화 조합과 지역별 인구, 연령, 생계, 계좌를 관리한다.

[대분류](../../../%EC%8A%A4%ED%81%AC%EB%A6%BD%ED%8A%B8%20%EB%8C%80%EB%B6%84%EB%A5%98.md) · [원본 C#](../../../../Assets/Scripts/Class/EthnicGroup.cs) · [관련 기능](../../../%EB%AF%BC%EC%A1%B1%EC%A7%91%EB%8B%A8%20%EA%B3%A0%EC%9A%A9%EA%B3%BC%20%EC%9E%84%EA%B8%88.md)

## 클래스와 형식

[[#EthnicGroup]] · [[#AgeGroupType (열거형)]] · [[#ProvinceEthnicPop]] · [[#ProvinceEthnicPop.AgeGroup]] · [[#SpeciesSpec]]

## EthnicGroup

| 함수 | 접근 |
| --- | --- |
| [[#EthnicGroup (생성자)]] | `public` |

### EthnicGroup (생성자)

입력값으로 인스턴스의 시작 상태를 설정한다.

- **입력** `SpeciesSpec species` — 종족 설정이나 집단이 참조하는 종족 · `Culture culture` — 집단을 구성하는 문화 정의
- **출력** 생성한 `EthnicGroup` 인스턴스

## AgeGroupType (열거형)

값 `Childhood`, `YoungAdulthood`, `MiddleAge`, `OlderAdulthood`

## ProvinceEthnicPop

한 지역에 사는 집단의 연령별 인구·계좌·생활수준을 관리한다.

| 함수 | 접근 |
| --- | --- |
| [[#ProvinceEthnicPop (province, ethnicGroup, populationCount)]] | `public` |
| [[#ProvinceEthnicPop (province, ethnicGroup, populationCount, openingProperty, openingLivingStandard)]] | `public` |
| [[#AdvanceAgeGroupsOneYear]] | `public` |
| [[#ProcessMonthlyDemographics]] | `public` |
| [[#GetNeededFood]] | `public` |
| [[#BuyFood]] | `public` |
| [[#GetNeededLuxury]] | `public` |

### ProvinceEthnicPop (province, ethnicGroup, populationCount)

입력값으로 인스턴스의 시작 상태를 설정한다.

- **입력** `Province province` — 처리·표시할 지역 참조 또는 이름 · `EthnicGroup ethnicGroup` — 주민 집단의 종족·문화 조합 · `List<int> populationCount` — 연령대별 인구 초기값
- **출력** 생성한 `ProvinceEthnicPop` 인스턴스

### ProvinceEthnicPop (province, ethnicGroup, populationCount, openingProperty, openingLivingStandard)

입력값으로 인스턴스의 시작 상태를 설정한다.

- **입력**
  - `Province province` — 처리·표시할 지역 참조 또는 이름
  - `EthnicGroup ethnicGroup` — 주민 집단의 종족·문화 조합
  - `List<int> populationCount` — 연령대별 인구 초기값
  - `long openingProperty` — 주민 집단의 초기 보유 자산
  - `double openingLivingStandard` — 주민 집단의 시작 생활수준
- **출력** 생성한 `ProvinceEthnicPop` 인스턴스

### AdvanceAgeGroupsOneYear

연령대 인원을 한 해씩 이동한다.

- **입력** 없음
- **출력** 없음

### ProcessMonthlyDemographics

월간 출생과 사망을 연령별 인구에 반영한다.

- **입력** 없음
- **출력** `long` — 출생·사망을 적용한 뒤 집단의 총인구

### GetNeededFood

인구와 생활수준에서 필요한 식량을 계산한다.

- **입력** 없음
- **출력** `int` — 해당 집단이 필요로 하는 식량 수량

### BuyFood

실제 소비량과 필요량을 비교해 생활수준을 갱신한다.

- **입력** `int foodAmount` — 실제로 소비하거나 공급받은 식량 수량
- **출력** 없음

### GetNeededLuxury

인구와 생활수준에 비례해 사치재 필요량을 계산한다.

- **입력** 없음
- **출력** `int` — 해당 집단이 필요로 하는 사치재 수량

## ProvinceEthnicPop.AgeGroup

연령대별 인구와 노동 참여율을 표현한다.

| 함수 | 접근 |
| --- | --- |
| [[#AgeGroup (생성자)]] | `public` |

### AgeGroup (생성자)

연령과 해당 연령의 인구 수를 저장한다.

- **입력** `AgeGroupType type` — 분류값 또는 재생성할 모델의 정의 · `long agepopulation` — 해당 연령층의 인원수
- **출력** 생성한 `AgeGroup` 인스턴스

## SpeciesSpec

민족집단이 참조하는 종족 이름과 기본 출생률을 보관한다.
