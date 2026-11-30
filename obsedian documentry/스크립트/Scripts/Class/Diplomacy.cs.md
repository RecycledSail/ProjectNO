# Diplomacy.cs

양측 국가의 외교 관계와 활성 상태를 관리한다.

[대분류](../../../%EC%8A%A4%ED%81%AC%EB%A6%BD%ED%8A%B8%20%EB%8C%80%EB%B6%84%EB%A5%98.md) · [원본 C#](../../../../Assets/Scripts/Class/Diplomacy.cs) · [관련 기능](../../../Nation.md)

## 클래스와 형식

[[#DiplomacyType (열거형)]] · [[#Diplomacy]]

## DiplomacyType (열거형)

값 `ALLY`, `ENEMY`

## Diplomacy

| 함수 | 접근 |
| --- | --- |
| [[#Diplomacy (생성자)]] | `public` |
| [[#SetNationDiplomacy]] | `public` |
| [[#EndNationDiplomacy]] | `public` |
| [[#ContainsNations]] | `public` |
| [[#PrintDiplomacyInfo]] | `public` |

### Diplomacy (생성자)

양측 국가와 관계 유형을 저장하고 국가별 외교 상태를 갱신한다.

- **입력** `HashSet<Nation> leftNations` — 외교 관계의 첫 번째 진영 국가 집합 · `HashSet<Nation> rightNations` — 외교 관계의 두 번째 진영 국가 집합 · `DiplomacyType type` — 분류값 또는 재생성할 모델의 정의
- **출력** 생성한 `Diplomacy` 인스턴스

### SetNationDiplomacy

관계 유형에 따라 국가별 동맹·적대 상태를 설정한다.

- **입력** 없음
- **출력** 없음

### EndNationDiplomacy

관계를 비활성화하고 연결된 동맹·적대 목록에서 제거한다.

- **입력** 없음
- **출력** 없음

### ContainsNations

두 국가가 서로 반대 진영에 속하는지 확인한다.

- **입력** `Nation nation1` — 외교 관계의 한쪽 국가 · `Nation nation2` — 외교 관계의 상대 국가
- **출력** `bool` — 조건을 충족하면 `true`, 그렇지 않으면 `false`

### PrintDiplomacyInfo

양측 국가와 관계 정보를 로그로 출력한다.

- **입력** 없음
- **출력** 없음
