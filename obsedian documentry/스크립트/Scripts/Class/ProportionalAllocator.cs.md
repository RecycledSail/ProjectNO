# ProportionalAllocator.cs

정수 수량을 가중치에 따라 결정적으로 배분한다.

[대분류](../../../%EC%8A%A4%ED%81%AC%EB%A6%BD%ED%8A%B8%20%EB%8C%80%EB%B6%84%EB%A5%98.md) · [원본 C#](../../../../Assets/Scripts/Class/ProportionalAllocator.cs) · [관련 기능](../../../%ED%99%94%ED%8F%90%20%EC%88%9C%ED%99%98%20%EB%B0%8F%20%EA%B2%BD%EC%A0%9C%20%EC%8B%9C%EC%8A%A4%ED%85%9C%20%EA%B5%AC%ED%98%84%20%ED%98%84%ED%99%A9.md)

## 클래스와 형식

[[#ProportionalAllocator]] · [[#ProportionalAllocator.AllocationPart]]

## ProportionalAllocator

| 함수 | 접근 |
| --- | --- |
| [[#Allocate]] | `public` |

### Allocate

가중치 비율을 적용하고 정수 나머지를 안정된 순서로 배정한다.

- **입력**
  - `T` — 호출자가 지정하는 제네릭 형식
  - `long total` — 배분하거나 집계할 값의 총합
  - `IReadOnlyDictionary<T, long> weights` — 배분 대상별 가중치 사전
  - `Func<T, string> stableKey` — 동률 시 배정 순서를 정하는 키 또는 키 생성 함수
- **출력** `Dictionary<T, long>` — 항목별 정수 배정량

## ProportionalAllocator.AllocationPart

| 함수 | 접근 |
| --- | --- |
| [[#AllocationPart (생성자)]] | `public` |

### AllocationPart (생성자)

배분 항목과 가중치 계산 결과를 보관한다.

- **입력** `T key` — 배분 목록이나 사전의 항목 식별 키 · `BigInteger remainder` — 비례 배분 뒤 정수 몫에 남은 나머지 · `string stableKey` — 동률 시 배정 순서를 정하는 키 또는 키 생성 함수
- **출력** 생성한 `AllocationPart` 인스턴스
