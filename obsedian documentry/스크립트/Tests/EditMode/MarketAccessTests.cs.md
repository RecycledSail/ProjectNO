# MarketAccessTests.cs

수도 연결 여부와 원장별 시장 접근

[대분류](../../../%EC%8A%A4%ED%81%AC%EB%A6%BD%ED%8A%B8%20%EB%8C%80%EB%B6%84%EB%A5%98.md) · [원본 C#](../../../../Assets/Tests/EditMode/MarketAccessTests.cs) · [관련 기능](../../../EditMode%20%ED%85%8C%EC%8A%A4%ED%8A%B8%20%C2%B7%20%EA%B2%BD%EC%A0%9C%EC%99%80%20%EC%8B%9C%EC%9E%A5.md)

## MarketAccessTests

| 함수 | 접근 |
| --- | --- |
| [[#TryResolve_ConnectedProvinceUsesNationMarketAndActiveLedger]] | `public` |
| [[#TryResolve_IsolatedProvinceUsesLocalMarket]] | `public` |
| [[#TryResolve_NeutralProvinceUsesLocalMarket]] | `public` |
| [[#TryResolve_NullProvinceFails]] | `public` |
| [[#TryResolve_ProvinceWithoutMarketFails]] | `public` |
| [[#TryResolve_ProvinceWithoutActiveLedgerFails]] | `public` |
| [[#TryResolve_ConnectedProvinceWithoutNationFails]] | `public` |
| [[#TryResolve_ConnectedProvinceWithoutNationMarketFails]] | `public` |
| [[#NewNation]] | `private` |
| [[#InitializeProvince]] | `private` |
| [[#AsDictionary]] | `private` |
| [[#TryResolve]] | `private` |

### TryResolve_ConnectedProvinceUsesNationMarketAndActiveLedger

Connected Province Uses Nation Market And Active Ledger 동작을 검증한다.

- **입력** 없음
- **출력** 반환값 없음. NUnit이 단언 성공 여부를 기록

### TryResolve_IsolatedProvinceUsesLocalMarket

Isolated Province Uses Local Market 동작을 검증한다.

- **입력** 없음
- **출력** 반환값 없음. NUnit이 단언 성공 여부를 기록

### TryResolve_NeutralProvinceUsesLocalMarket

Neutral Province Uses Local Market 동작을 검증한다.

- **입력** 없음
- **출력** 반환값 없음. NUnit이 단언 성공 여부를 기록

### TryResolve_NullProvinceFails

Null Province Fails 동작을 검증한다.

- **입력** 없음
- **출력** 반환값 없음. NUnit이 단언 성공 여부를 기록

### TryResolve_ProvinceWithoutMarketFails

Province Without Market Fails 동작을 검증한다.

- **입력** 없음
- **출력** 반환값 없음. NUnit이 단언 성공 여부를 기록

### TryResolve_ProvinceWithoutActiveLedgerFails

Province Without Active Ledger Fails 동작을 검증한다.

- **입력** 없음
- **출력** 반환값 없음. NUnit이 단언 성공 여부를 기록

### TryResolve_ConnectedProvinceWithoutNationFails

Connected Province Without Nation Fails 동작을 검증한다.

- **입력** 없음
- **출력** 반환값 없음. NUnit이 단언 성공 여부를 기록

### TryResolve_ConnectedProvinceWithoutNationMarketFails

Connected Province Without Nation Market Fails 동작을 검증한다.

- **입력** 없음
- **출력** 반환값 없음. NUnit이 단언 성공 여부를 기록

### NewNation

Nation 테스트 인스턴스 생성

- **입력** `string name` — 대상 객체의 이름 또는 조회 키
- **출력** `object` — 이름과 초기 조건으로 만든 테스트 국가

### InitializeProvince

Initialize Province 조건을 검사한다.

- **입력** `string name` — 대상 객체의 이름 또는 조회 키 · `object nation` — 조회·갱신·설정할 대상 국가 (기본값 `null`)
- **출력** `object` — 원장과 시장 참조를 준비한 테스트 지역

### AsDictionary

`(IDictionary)dictionary` 값을 반환한다.

- **입력** `object dictionary` — 조회하거나 변환할 테스트 사전
- **출력** `IDictionary` — 입력 객체를 사전으로 변환한 참조

### TryResolve

Resolve 테스트에서 해당 작업을 호출

- **입력** `object province` — 처리·표시할 지역 참조 또는 이름
- **출력** `bool` — 개요의 작업이나 검사에 성공하면 `true`, 아니면 `false` · `out object context` — 테스트 시나리오에서 공유하는 구매자·시장·원장 등의 상태
