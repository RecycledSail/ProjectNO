# SelectProvince3D.cs

지역별 메시의 선택·지도 색상·호버 경계 표시를 관리한다.

[대분류](../../../%EC%8A%A4%ED%81%AC%EB%A6%BD%ED%8A%B8%20%EB%8C%80%EB%B6%84%EB%A5%98.md) · [원본 C#](../../../../Assets/Scripts/UI/SelectProvince3D.cs) · [관련 기능](../../../COLOR_MAP_GUIDE.md)

## 클래스와 형식

[[#SelectProvince3D]] · [[#SelectProvince3D.EdgeKey (구조체)]] · [[#SelectProvince3D.VertexKey (구조체)]]

## SelectProvince3D

| 함수 | 접근 |
| --- | --- |
| [[#Start]] | `private` |
| [[#Update]] | `private` |
| [[#OnDestroy]] | `private` |
| [[#ColorOnBuildSubEnabled]] | `private` |
| [[#ColorOnNationUIEnabled]] | `private` |
| [[#ColorOnProvinceUIEnabled]] | `private` |
| [[#ColorOnNormalMode]] | `private` |
| [[#HandleProvinceColoring]] | `private` |
| [[#HandleHoverAndSelection]] | `private` |
| [[#IsPointerOverUIObject]] | `private` |
| [[#HitChild]] | `private` |
| [[#OpenNationUI]] | `private` |
| [[#OutlineProvince]] | `private` |
| [[#RecolorProvince]] | `private` |
| [[#RemoveOutline]] | `private` |
| [[#AddOutline]] | `private` |
| [[#ClearHoverBorder]] | `private` |
| [[#CreateHoverBorder]] | `private` |
| [[#GetCachedHoverBorderLoops]] | `private` |
| [[#PrewarmHoverBorderCache]] | `private` |
| [[#GetHoverBorderLineRenderer]] | `private` |
| [[#SimplifyClosedLoop]] | `private` |
| [[#SmoothClosedLoop]] | `private` |
| [[#DistancePointToSegmentSqr]] | `private` |
| [[#ApproximatelySamePoint]] | `private` |
| [[#FindBoundaryLoops]] | `private` |
| [[#WalkBoundaryLoop]] | `private` |
| [[#ConvertLoopToPositions]] | `private` |
| [[#CountEdge]] | `private` |
| [[#AddAdjacentVertex]] | `private` |
| [[#GetHoverBorderMaterial]] | `private` |
| [[#TryGetProvinceMaterial]] | `private` |

### Start

씬 지역 참조와 하이라이트 초기 상태를 준비한다.

- **입력** 없음
- **출력** 없음

### Update

매 프레임 지도 모드와 포인터 선택을 처리한다.

- **입력** 없음
- **출력** 없음

### OnDestroy

생성한 지도 경계 표시와 재질을 정리한다.

- **입력** 없음
- **출력** 없음

### ColorOnBuildSubEnabled

건설 지도 모드의 지역 색을 적용한다.

- **입력** 없음
- **출력** 없음

### ColorOnNationUIEnabled

국가 화면의 지도 색을 적용한다.

- **입력** `bool nationSubActive` — 국가 지도 모드가 활성인지 여부
- **출력** 없음

### ColorOnProvinceUIEnabled

지역 화면의 지도 색을 적용한다.

- **입력** `bool provinceSubActive` — 지역 지도 모드가 활성인지 여부
- **출력** 없음

### ColorOnNormalMode

기본 지도 모드의 지역 색을 적용한다.

- **입력** 없음
- **출력** 없음

### HandleProvinceColoring

현재 화면 조건에 맞는 지도 색을 갱신한다.

- **입력** 없음
- **출력** 없음

### HandleHoverAndSelection

지역 메시의 호버와 클릭을 처리한다.

- **입력** 없음
- **출력** 없음

### IsPointerOverUIObject

포인터가 UI 오브젝트 위에 있는지 검사한다.

- **입력** 없음
- **출력** `bool` — 조건을 충족하면 `true`, 그렇지 않으면 `false`

### HitChild

마우스 아래 지역 오브젝트를 조회한다.

- **입력** 없음
- **출력** `GameObject` — 포인터 아래에서 찾은 지역 오브젝트

### OpenNationUI

지역의 소유 국가 상세 UI를 연다.

- **입력** `GameObject child` — 선택하거나 색칠할 하위 지도 오브젝트
- **출력** 없음

### OutlineProvince

지정한 지역의 호버 외곽선을 표시한다.

- **입력** `GameObject child` — 선택하거나 색칠할 하위 지도 오브젝트
- **출력** 없음

### RecolorProvince

지역 메시의 표시 색을 설정한다.

- **입력** `GameObject child` — 선택하거나 색칠할 하위 지도 오브젝트 · `Color32 color` — 지역 식별에 사용하는 RGBA 색
- **출력** 없음

### RemoveOutline

이전 지역에 적용한 외곽선을 제거한다.

- **입력** 없음
- **출력** 없음

### AddOutline

지역 메시 외곽선이나 경계선을 표시한다.

- **입력** `GameObject province` — 처리·표시할 지역 참조 또는 이름
- **출력** 없음

### ClearHoverBorder

표시 중인 호버 경계를 비운다.

- **입력** 없음
- **출력** 없음

### CreateHoverBorder

경계 루프를 이용해 지역 호버 선을 만든다.

- **입력** `GameObject province` — 처리·표시할 지역 참조 또는 이름
- **출력** 없음

### GetCachedHoverBorderLoops

지역 메시의 경계 루프를 읽거나 캐시에 생성한다.

- **입력** `Mesh mesh` — 정점·경계·외곽선 계산에 쓸 메시
- **출력** `List<Vector3[]>` — 해당 지역의 캐시된 경계 좌표 루프 목록

### PrewarmHoverBorderCache

대상 지역의 경계 루프를 미리 계산한다.

- **입력** 없음
- **출력** 없음

### GetHoverBorderLineRenderer

호버 경계에 사용할 선 렌더러를 준비한다.

- **입력** `string provinceName` — 지도·카탈로그에서 찾을 지역 이름
- **출력** `LineRenderer` — 경계선을 그릴 선 렌더러

### SimplifyClosedLoop

허용 오차로 닫힌 경계의 불필요한 꼭짓점을 줄인다.

- **입력** `List<Vector3> loop` — 닫힌 경계선을 이루는 정점 목록 · `float tolerance` — 경계 단순화 또는 위치 비교에 허용할 오차
- **출력** `List<Vector3>` — 오차 범위 내에서 정점을 줄인 경계 위치 목록

### SmoothClosedLoop

닫힌 경계의 표시 위치를 부드럽게 만든다.

- **입력** `List<Vector3> loop` — 닫힌 경계선을 이루는 정점 목록 · `int iterations` — 경계 평활화를 반복하는 횟수
- **출력** `List<Vector3>` — 평활화 결과의 닫힌 경계 좌표

### DistancePointToSegmentSqr

점과 선분 사이의 거리 제곱을 구한다.

- **입력** `Vector3 point` — 위치나 거리를 계산할 월드 공간 점 · `Vector3 start` — 거리 계산 또는 경계 순회의 시작점 · `Vector3 end` — 거리 계산에 쓰는 선분의 끝점
- **출력** `float` — 입력 점에서 선분까지의 최소 거리 제곱

### ApproximatelySamePoint

두 위치가 근사 범위 안에 있는지 확인한다.

- **입력** `Vector3 a` — 비교하거나 연결할 첫 번째 점 · `Vector3 b` — 비교하거나 연결할 두 번째 점
- **출력** `bool` — 지정한 비교 기준에서 같으면 `true`, 다르면 `false`

### FindBoundaryLoops

메시 외곽 변을 찾아 닫힌 경계 루프를 만든다.

- **입력** `Mesh mesh` — 정점·경계·외곽선 계산에 쓸 메시
- **출력** `List<List<Vector3>>` — 메시 경계에서 찾아낸 닫힌 루프 목록

### WalkBoundaryLoop

인접 변을 따라 경계 루프를 추적한다.

- **입력**
  - `VertexKey start` — 거리 계산 또는 경계 순회의 시작점
  - `VertexKey next` — 새 재고 내용 또는 경계 추적의 다음 정점
  - `Dictionary<VertexKey, List<VertexKey>> adjacency` — 정점 키별 연결 이웃 목록
  - `HashSet<EdgeKey> visitedEdges` — 경계를 따라가며 이미 방문한 변 집합
  - `int vertexLimit` — 경계 루프에 둘 수 있는 정점 수 제한
- **출력** `List<VertexKey>` — 연결된 변을 따라 수집한 정점 키 순서

### ConvertLoopToPositions

경계의 정점 키를 월드 위치 배열로 바꾼다.

- **입력** `List<VertexKey> loop` — 닫힌 경계선을 이루는 정점 목록 · `Dictionary<VertexKey, Vector3> vertexPositions` — 정점 키를 월드 공간 좌표에 매핑한 사전
- **출력** `List<Vector3>` — 정점 키 순서에 맞춘 월드 공간 좌표 목록

### CountEdge

무방향 정점 쌍의 등장 횟수를 늘린다.

- **입력** `VertexKey a` — 비교하거나 연결할 첫 번째 점 · `VertexKey b` — 비교하거나 연결할 두 번째 점 · `Dictionary<EdgeKey, int> edgeCounts` — 메시에서 무방향 변이 등장한 횟수 사전
- **출력** 없음

### AddAdjacentVertex

지정 정점의 인접 목록에 다른 정점을 추가한다.

- **입력** `VertexKey from` — 출금 계좌 또는 변의 시작 정점 · `VertexKey to` — 입금 계좌 또는 변의 끝 정점 · `Dictionary<VertexKey, List<VertexKey>> adjacency` — 정점 키별 연결 이웃 목록
- **출력** 없음

### GetHoverBorderMaterial

호버 경계선의 재질을 준비한다.

- **입력** 없음
- **출력** `Material` — 지역 호버 경계선의 재질

### TryGetProvinceMaterial

지역 렌더러에서 표시 재질을 찾는다.

- **입력** `GameObject province` — 처리·표시할 지역 참조 또는 이름
- **출력** `bool` — 개요의 작업이나 검사에 성공하면 `true`, 아니면 `false` · `out Material mat` — 지도 지역의 사용 가능한 표시 재질

## SelectProvince3D.EdgeKey (구조체)

| 함수 | 접근 |
| --- | --- |
| [[#EdgeKey (생성자)]] | `public` |
| [[#Equals (other)]] | `public` |
| [[#Equals (obj)]] | `public` |
| [[#GetHashCode (인수 없음)]] | `public` |

### EdgeKey (생성자)

방향에 관계없이 변을 비교할 수 있도록 정점 쌍을 정렬한다.

- **입력** `VertexKey a` — 비교하거나 연결할 첫 번째 점 · `VertexKey b` — 비교하거나 연결할 두 번째 점
- **출력** 생성한 `EdgeKey` 인스턴스

### Equals (other)

두 변 키의 정점 쌍이 같은지 확인한다.

- **입력** `EdgeKey other` — 현재 값과 비교할 같은 종류의 키 또는 상태
- **출력** `bool` — 지정한 비교 기준에서 같으면 `true`, 다르면 `false`

### Equals (obj)

입력 객체가 같은 변 키인지 확인한다.

- **입력** `object obj` — 동등성 비교에 사용하는 임의 객체
- **출력** `bool` — 지정한 비교 기준에서 같으면 `true`, 다르면 `false`

### GetHashCode (인수 없음)

변의 정점 쌍으로 해시를 계산한다.

- **입력** 없음
- **출력** `int` — 동등성 기준에 맞춘 해시 코드

## SelectProvince3D.VertexKey (구조체)

| 함수 | 접근 |
| --- | --- |
| [[#VertexKey (생성자)]] | `public` |
| [[#VertexKey.Equals (other)]] | `public` |
| [[#CompareTo]] | `public` |
| [[#VertexKey.Equals (obj)]] | `public` |
| [[#VertexKey.GetHashCode (인수 없음)]] | `public` |

### VertexKey (생성자)

정점의 좌표를 양자화해 비교 키를 만든다.

- **입력** `Vector3 position` — 배치나 지도 탐색에 사용할 월드 공간 위치
- **출력** 생성한 `VertexKey` 인스턴스

### VertexKey.Equals (other)

두 정점 키의 좌표가 같은지 확인한다.

- **입력** `VertexKey other` — 현재 값과 비교할 같은 종류의 키 또는 상태
- **출력** `bool` — 지정한 비교 기준에서 같으면 `true`, 다르면 `false`

### CompareTo

좌표 순서로 정점 키 두 개를 비교한다.

- **입력** `VertexKey other` — 현재 값과 비교할 같은 종류의 키 또는 상태
- **출력** `int` — 현재 키가 앞에 오면 음수, 같으면 0, 뒤에 오면 양수

### VertexKey.Equals (obj)

입력 객체가 같은 정점 키인지 확인한다.

- **입력** `object obj` — 동등성 비교에 사용하는 임의 객체
- **출력** `bool` — 지정한 비교 기준에서 같으면 `true`, 다르면 `false`

### VertexKey.GetHashCode (인수 없음)

양자화된 정점 좌표로 해시를 계산한다.

- **입력** 없음
- **출력** `int` — 동등성 기준에 맞춘 해시 코드
