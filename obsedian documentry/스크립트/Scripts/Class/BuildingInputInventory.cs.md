# BuildingInputInventory.cs

일반 건물의 투입재를 품목별로 관리하며 수령과 차감을 준비·확정으로 나눈다.

[대분류](../../../%EC%8A%A4%ED%81%AC%EB%A6%BD%ED%8A%B8%20%EB%8C%80%EB%B6%84%EB%A5%98.md) · [원본 C#](../../../../Assets/Scripts/Class/BuildingInputInventory.cs) · [관련 기능](../../../%EA%B5%AD%EA%B0%80%20%EA%B3%B5%EC%9C%A0%EC%8B%9C%EC%9E%A5%20%EA%B2%BD%EB%A7%A4%EC%99%80%20%EA%B0%80%EA%B2%A9%20%ED%98%95%EC%84%B1.md)

## 클래스와 형식

[[#Building]] · [[#Building.PreparedInputReceipt]] · [[#Building.PreparedInputConsumption]]

## Building

지역 일반 건물의 유형·레벨·계좌·고용 상태를 보관한다.

| 함수 | 접근 |
| --- | --- |
| [[#TryPrepareInputReceipt]] | `public` |
| [[#RestoreInputInventory]] | `internal` |
| [[#TryPrepareInputConsumption]] | `internal` |
| [[#IsKnownInput]] | `private` |
| [[#CommitPreparedInputReceipt]] | `private` |
| [[#CommitPreparedInputConsumption]] | `private` |
| [[#ReplaceInputInventory]] | `private` |

### TryPrepareInputReceipt

레시피에 있는 품목의 수령 후 재고를 검증해 준비한다.

- **입력** `IReadOnlyDictionary<string, long> quantities` — 이번 체결에서 취득하게 될 투입재의 품목별 수량
- **출력** `bool` — 개요의 작업이나 검사에 성공하면 `true`, 아니면 `false` · `out IPreparedMarketReceipt receipt` — 정산이 성공한 뒤 수령자가 확정할 수령 객체

### RestoreInputInventory

저장 재고를 검증해 교체하고 기존 수령 계획을 무효화한다.

- **입력** `IReadOnlyDictionary<string, long> quantities` — 품목 또는 주문별 반영 대상 수량
- **출력** 없음

### TryPrepareInputConsumption

보유량을 레시피의 품목별 단위 필요량으로 나눠 가능한 단위를 제한한다. 생성한 계획에는 차감 뒤 남을 재고를 넣는다.

- **입력** `long workerUnits` — 현재 노동 인원으로 수행 가능한 생산 단위 수
- **출력**
  - `bool` — 개요의 작업이나 검사에 성공하면 `true`, 아니면 `false`
  - `out long completeUnits` — 노동과 투입재로 만들 수 있는 완전한 생산 단위 수
  - `out PreparedInputConsumption consumption` — 투입재 차감 후 재고와 버전을 담은 준비 계획

### IsKnownInput

해당 품목이 건물 유형의 유효한 투입재인지 확인한다.

- **입력** `string productName` — 조회하거나 주문할 상품명
- **출력** `bool` — 조건을 충족하면 `true`, 그렇지 않으면 `false`

### CommitPreparedInputReceipt

현재 버전과 토큰에 맞는 수령 계획을 반영한다.

- **입력** `PreparedInputReceipt receipt` — 재고 버전과 수령 후 투입재 수량을 담은 준비 계획
- **출력** 없음

### CommitPreparedInputConsumption

준비 시점과 버전이 같으면 차감을 반영한다.

- **입력** `PreparedInputConsumption consumption` — 투입재 차감 후 재고와 버전을 담은 준비 계획
- **출력** `bool` — 개요의 작업이나 검사에 성공하면 `true`, 아니면 `false`

### ReplaceInputInventory

투입재 사전의 내용을 교체한다.

- **입력** `IReadOnlyDictionary<string, long> next` — 새 재고 내용 또는 경계 추적의 다음 정점
- **출력** 없음

## Building.PreparedInputReceipt

| 함수 | 접근 |
| --- | --- |
| [[#PreparedInputReceipt (생성자)]] | `internal` |
| [[#Commit (인수 없음)]] | `public` |

### PreparedInputReceipt (생성자)

건물과 버전을 묶어 수령 후의 재고를 보관한다.

- **입력**
  - `Building owner` — 해당 상태 또는 계획을 소유하는 객체
  - `int version` — 변경 전의 재고 버전 또는 저장 형식 번호
  - `int nextVersion` — 갱신이 성공한 뒤 적용할 재고 버전
  - `IReadOnlyDictionary<string, long> nextInventory` — 수령 또는 차감이 끝난 뒤 적용할 투입재 사전
- **출력** 생성한 `PreparedInputReceipt` 인스턴스

### Commit (인수 없음)

수령 계획을 한 번 확정한다.

- **입력** 없음
- **출력** 없음

## Building.PreparedInputConsumption

| 함수 | 접근 |
| --- | --- |
| [[#PreparedInputConsumption (생성자)]] | `internal` |
| [[#PreparedInputConsumption.Commit (인수 없음)]] | `internal` |

### PreparedInputConsumption (생성자)

건물과 버전을 묶어 생산 후의 재고를 보관한다.

- **입력**
  - `Building owner` — 해당 상태 또는 계획을 소유하는 객체
  - `int version` — 변경 전의 재고 버전 또는 저장 형식 번호
  - `int nextVersion` — 갱신이 성공한 뒤 적용할 재고 버전
  - `IReadOnlyDictionary<string, long> nextInventory` — 수령 또는 차감이 끝난 뒤 적용할 투입재 사전
- **출력** 생성한 `PreparedInputConsumption` 인스턴스

### PreparedInputConsumption.Commit (인수 없음)

차감 계획을 한 번 확정한다.

- **입력** 없음
- **출력** `bool` — 개요의 작업이나 검사에 성공하면 `true`, 아니면 `false`
