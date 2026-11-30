# ConstructionMaterials.cs

계약 시점의 품목별 필요량과 착공 확보율, 확보·소비량, 자재비를 관리한다.

[대분류](../../../%EC%8A%A4%ED%81%AC%EB%A6%BD%ED%8A%B8%20%EB%8C%80%EB%B6%84%EB%A5%98.md) · [원본 C#](../../../../Assets/Scripts/Class/ConstructionMaterials.cs) · [관련 기능](../../../%EA%B1%B4%EC%84%A4%20%EC%9E%90%EC%9E%AC%20%EC%A1%B0%EB%8B%AC%EA%B3%BC%20%EA%B3%B5%EC%82%AC%EB%8C%80%EA%B8%88.md)

## 클래스와 형식

[[#ConstructionMaterials]] · [[#ConstructionMaterials.Acquisition]]

## ConstructionMaterials

| 함수 | 접근 |
| --- | --- |
| [[#ConstructionMaterials (생성자)]] | `internal` |
| [[#TryPrepareAcquisition]] | `internal` |
| [[#TryCommitAcquisition]] | `internal` |
| [[#CommitAcquisition]] | `internal` |
| [[#PrepareConsumption]] | `internal` |
| [[#CommitConsumption]] | `internal` |

### ConstructionMaterials (생성자)

레시피에서 자재별 필요량과 착공 확보율을 복사한다.

- **입력** `BuildingRecipe recipe` — 발주에 사용할 건설 기간·금액·필요자재 정의
- **출력** 생성한 `ConstructionMaterials` 인스턴스

### TryPrepareAcquisition

요구 사항에 등록된 자재의 누적량과 지출이 유효한지 검사한다. 준비 계획은 당시 버전과 준비 토큰에 연결된다.

- **입력** `IReadOnlyDictionary<string, long> quantities` — 이번 수령으로 각 계약 품목의 확보량에 추가할 수량 · `long spending` — 이번 수령이 결제하는 자재비
- **출력** `bool` — 개요의 작업이나 검사에 성공하면 `true`, 아니면 `false` · `out Acquisition acquisition` — 품목별 확보량과 지출을 확정할 자재 수령 계획

### TryCommitAcquisition

최신 수령 계획이면 확보량과 지출 누계를 바꾼다.

- **입력** `Acquisition acquisition` — 품목별 확보량과 지출을 확정할 자재 수령 계획
- **출력** `bool` — 개요의 작업이나 검사에 성공하면 `true`, 아니면 `false`

### CommitAcquisition

유효한 자재 수령 계획을 확정한다.

- **입력** `Acquisition acquisition` — 품목별 확보량과 지출을 확정할 자재 수령 계획
- **출력** 없음

### PrepareConsumption

목표 공정에 해당하는 누적 자재 소비량을 계산한다.

- **입력** `decimal progress` — 목표 누적 시공 비율
- **출력** `Dictionary<string, long>` — 목표 공정까지 누적 소비해야 하는 품목별 수량

### CommitConsumption

준비한 누적 소비량을 기록한다.

- **입력** `Dictionary<string, long> consumed` — 품목별 누적 자재 소비량
- **출력** 없음

## ConstructionMaterials.Acquisition

| 함수 | 접근 |
| --- | --- |
| [[#Acquisition (생성자)]] | `internal` |

### Acquisition (생성자)

자재 수령 준비 시점의 버전·토큰·수량·지출을 보관한다.

- **입력**
  - `ConstructionMaterials owner` — 해당 상태 또는 계획을 소유하는 객체
  - `long version` — 변경 전의 재고 버전 또는 저장 형식 번호
  - `long receiptToken` — 하나의 자재 수령 준비를 식별하는 토큰
  - `Dictionary<string, long> quantities` — 품목 또는 주문별 반영 대상 수량
  - `long spending` — 자재 구매로 지출했거나 지출할 금액
- **출력** 생성한 `Acquisition` 인스턴스
