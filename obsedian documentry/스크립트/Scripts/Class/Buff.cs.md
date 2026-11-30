# Buff.cs

버프 ID와 이름, 기본 유형, 효과 강도를 보관한다.

[대분류](../../../%EC%8A%A4%ED%81%AC%EB%A6%BD%ED%8A%B8%20%EB%8C%80%EB%B6%84%EB%A5%98.md) · [원본 C#](../../../../Assets/Scripts/Class/Buff.cs) · [관련 기능](../../../Nation.md)

## 클래스와 형식

[[#BuffKind (열거형)]] · [[#Buff]]

## BuffKind (열거형)

값 `FOOD_PRODUCE_PER_UP`

## Buff

| 함수 | 접근 |
| --- | --- |
| [[#Buff (생성자)]] | `public` |

### Buff (생성자)

입력값으로 인스턴스의 시작 상태를 설정한다.

- **입력**
  - `int id` — 객체를 식별하는 정수 또는 문자열
  - `string name` — 대상 객체의 이름 또는 조회 키
  - `BuffKind baseBuff` — 더해지는 효과의 기본 분류
  - `double power` — 버프 효과의 강도
- **출력** 생성한 `Buff` 인스턴스
