# BuildingFactory.cs

유형에 따라 일반 건물 또는 건설사를 생성한다.

[대분류](../../../%EC%8A%A4%ED%81%AC%EB%A6%BD%ED%8A%B8%20%EB%8C%80%EB%B6%84%EB%A5%98.md) · [원본 C#](../../../../Assets/Scripts/Class/BuildingFactory.cs) · [관련 기능](../../../%EA%B1%B4%EC%84%A4%20%EC%8B%9C%EC%8A%A4%ED%85%9C%20%ED%98%84%ED%99%A9.md)

## BuildingFactory

| 함수 | 접근 |
| --- | --- |
| [[#Create]] | `public` |
| [[#TryCreateAndRegister]] | `public` |

### Create

건물 유형에 맞는 인스턴스를 만들고 시작 레벨과 인원을 설정한다.

- **입력**
  - `BuildingType buildingType` — 생성·조회·발주할 건물 유형 정의
  - `Province province` — 처리·표시할 지역 참조 또는 이름
  - `int level` — 건물이 시작할 레벨 (기본값 `0`)
  - `long currentWorkers` — 고용 장부를 만들기 전에 사용할 시작 인원 (기본값 `0`)
- **출력** `Building` — 유형에 맞게 만든 일반 건물 또는 건설회사 인스턴스

### TryCreateAndRegister

계좌를 활성 원장에 등록한 뒤 지역의 건물 목록에 추가한다.

- **입력** `BuildingType buildingType` — 생성·조회·발주할 건물 유형 정의 · `Province province` — 처리·표시할 지역 참조 또는 이름
- **출력** `bool` — 개요의 작업이나 검사에 성공하면 `true`, 아니면 `false` · `out Building building` — 계좌 등록을 마치고 지역에 추가된 건물 인스턴스
