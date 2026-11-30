# ProvinceEmployment.cs

지역의 건물별·민족집단별 고용 배정과 주간 임금 지급을 담당한다.

[대분류](../../../%EC%8A%A4%ED%81%AC%EB%A6%BD%ED%8A%B8%20%EB%8C%80%EB%B6%84%EB%A5%98.md) · [원본 C#](../../../../Assets/Scripts/Class/ProvinceEmployment.cs) · [관련 기능](../../../%EA%B3%A0%EC%9A%A9%20%EC%8B%9C%EC%8A%A4%ED%85%9C%20%ED%98%84%ED%99%A9.md)

## ProvinceEmployment

| 함수 | 접근 |
| --- | --- |
| [[#ProvinceEmployment (생성자)]] | `private` |
| [[#Initialize]] | `public` |
| [[#WorkersAt]] | `public` |
| [[#Employed]] | `public` |
| [[#GetWorkers]] | `public` |
| [[#Reconcile]] | `public` |
| [[#TryProcessWeek]] | `public` |
| [[#Capacity]] | `private` |
| [[#Validate]] | `private` |
| [[#Plan]] | `private` |

### ProvinceEmployment (생성자)

지역과 고용 장부를 연결한다.

- **입력** `Province province` — 처리·표시할 지역 참조 또는 이름
- **출력** 생성한 `ProvinceEmployment` 인스턴스

### Initialize

각 시작 건물의 초기 인원과 용량 중 작은 값을 목표로 잡는다. 이미 장부가 연결된 지역은 기존 장부를 유지한다.

- **입력** `Province province` — 처리·표시할 지역 참조 또는 이름
- **출력** 없음

### WorkersAt

건물에 배정된 총 노동자를 계산한다.

- **입력** `Building building` — 처리 대상 지역 건물
- **출력** `long` — 건물 하나에 배정된 집단별 고용 인원의 합계

### Employed

민족집단의 전체 고용 인원을 계산한다.

- **입력** `ProvinceEthnicPop pop` — 주민 민족집단 또는 그 집단의 저장 데이터
- **출력** `long` — 해당 주민 집단의 모든 일반 건물 고용 인원 합계

### GetWorkers

특정 건물에 배정된 특정 민족집단의 인원을 읽는다.

- **입력** `Building building` — 처리 대상 지역 건물
- **출력** `IReadOnlyDictionary<ProvinceEthnicPop, long>` — 해당 건물의 민족집단별 고용 인원을 담은 읽기 전용 스냅샷

### Reconcile

인구 또는 건물 용량이 줄어들면 초과 배치를 줄인다. 이 경로에서는 기존 고용을 기준으로 재계산한다.

- **입력** 없음
- **출력** 없음

### TryProcessWeek

건물별 정원, 임금 예산과 채용 한도로 배정안을 만들고 한 원장 이체로 지급한다. 같은 주는 재지급 없이 성공으로 처리하며 과거 주는 거부한다.

- **입력** `long week` — 같은 주의 중복 지급을 막는 0 이상의 주간 번호
- **출력** `bool` — 이번 주를 정산했거나 이미 지급한 주면 `true`. 과거 주 또는 검증·지급 실패면 `false`.

### Capacity

건물 종류와 레벨에 따른 고용 최대치를 계산한다.

- **입력** `Building building` — 처리 대상 지역 건물
- **출력** `long` — 건물 레벨과 단위 필요 인원을 곱한 최대 정원

### Validate

고용 장부의 건물·인구 참조와 수량을 검증한다.

- **입력** 없음
- **출력** 없음

### Plan

건물 수용 인원과 노동 공급, 필요 시 임금 예산을 반영해 고용을 배정한다.

- **입력** `Dictionary<Building, long> targets` — 건물별로 배정 목표를 계산한 총 인원수 · `bool fillVacancies` — 빈 정원에 추가 배정할지 여부 (기본값 `true`)
- **출력** `Dictionary<Building, Dictionary<ProvinceEthnicPop, long>>` — 건물별로 배정할 주민 집단과 각 집단의 인원 사전
