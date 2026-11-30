# Research.cs

연구 노드의 분류와 선행·후속 연구 연결을 보관한다.

[대분류](../../../%EC%8A%A4%ED%81%AC%EB%A6%BD%ED%8A%B8%20%EB%8C%80%EB%B6%84%EB%A5%98.md) · [원본 C#](../../../../Assets/Scripts/Class/Research.cs) · [관련 기능](../../../Nation.md)

## ResearchNode

| 함수 | 접근 |
| --- | --- |
| [[#ResearchNode (생성자)]] | `public` |
| [[#AddPrevResearch]] | `public` |
| [[#AddNextResearch]] | `public` |

### ResearchNode (생성자)

입력값으로 인스턴스의 시작 상태를 설정한다.

- **입력**
  - `int id` — 객체를 식별하는 정수 또는 문자열
  - `string name` — 대상 객체의 이름 또는 조회 키
  - `double requiredPoint` — 연구 완료에 필요한 요구 점수
  - `List<Buff> buffs` — 연구를 완료했을 때 적용하는 버프 목록
- **출력** 생성한 `ResearchNode` 인스턴스

### AddPrevResearch

선행 연구 노드를 등록한다.

- **입력** `ResearchNode node` — 연결할 연구 노드
- **출력** 없음

### AddNextResearch

후속 연구 노드를 등록한다.

- **입력** `ResearchNode node` — 연결할 연구 노드
- **출력** 없음
