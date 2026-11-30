# BattleManager.cs

지역별 연대 마커와 적대 연대의 일일 전투를 관리한다.

[대분류](../../../%EC%8A%A4%ED%81%AC%EB%A6%BD%ED%8A%B8%20%EB%8C%80%EB%B6%84%EB%A5%98.md) · [원본 C#](../../../../Assets/Scripts/Manager/BattleManager.cs) · [관련 기능](../../../Regiment.md)

## BattleManager

| 함수 | 접근 |
| --- | --- |
| [[#Awake]] | `private` |
| [[#Start]] | `private` |
| [[#OnDestroy]] | `private` |
| [[#Update]] | `private` |
| [[#UpdateBattleEvent]] | `private` |
| [[#AddRegiment]] | `public` |
| [[#AddRegiments]] | `public` |
| [[#RefreshRegimentMarkers]] | `public` |
| [[#CreateRegimentMarker]] | `private` |
| [[#CreateRegimentMarkerObject]] | `private` |
| [[#GetRegimentMarkerPosition (provinceTransform, marker, provinceIndex)]] | `private` |
| [[#GetRegimentMarkerPosition (terrainPosition, marker, provinceIndex)]] | `private` |
| [[#OffsetRegimentMarker]] | `private` |
| [[#GetWorldBounds]] | `private` |
| [[#FindProvinceTransform]] | `private` |
| [[#FindChildRecursive]] | `private` |
| [[#ResolveMarkerDependencies]] | `private` |
| [[#ProvinceRootContainsKnownProvince]] | `private` |
| [[#LogResolvedMarkerDependencies]] | `private` |
| [[#ClearRegimentMarkers]] | `private` |
| [[#RemoveRegiment]] | `public` |
| [[#UpdateBattles]] | `private` |
| [[#CalculateBattlePerDay]] | `private` |
| [[#EndBattle]] | `private` |
| [[#InitiateBattle]] | `private` |

### Awake

싱글턴과 연대·전투 목록을 초기화한다.

- **입력** 없음
- **출력** 없음

### Start

게임의 일일 시뮬레이션 이벤트에 전투 처리를 연결한다.

- **입력** 없음
- **출력** 없음

### OnDestroy

일일 전투 이벤트 연결을 해제한다.

- **입력** 없음
- **출력** 없음

### Update

현재 프레임별 작업이 비어 있다.

- **입력** 없음
- **출력** 없음

### UpdateBattleEvent

신규 전투를 찾고 현재 전투를 갱신한다.

- **입력** 없음
- **출력** 없음

### AddRegiment

관리 목록에 없는 연대를 추가한다.

- **입력** `Regiment regiment` — 등록·표시·집계할 대상 연대
- **출력** 없음

### AddRegiments

여러 연대를 관리 목록에 추가한다.

- **입력** `IEnumerable<Regiment> newRegiments` — 전투 관리자에 추가할 연대 목록
- **출력** 없음

### RefreshRegimentMarkers

현재 연대의 지도 마커를 다시 생성한다.

- **입력** 없음
- **출력** 없음

### CreateRegimentMarker

지역의 메시나 Terrain 위치에 연대 마커를 배치한다.

- **입력** `Regiment regiment` — 등록·표시·집계할 대상 연대 · `Dictionary<Province, int> provinceMarkerCounts` — 같은 지역에 이미 배치한 마커 수
- **출력** 없음

### CreateRegimentMarkerObject

씬·프리팹 참조를 이용해 마커 오브젝트를 생성한다.

- **입력** 없음
- **출력** `GameObject` — 생성한 연대 마커 오브젝트. 참조가 없으면 `null`

### GetRegimentMarkerPosition (provinceTransform, marker, provinceIndex)

지역 메시 상단과 마커 크기로 배치 위치를 구한다.

- **입력** `Transform provinceTransform` — 선택한 지역 메시의 Transform · `GameObject marker` — 연대를 지도에 표시할 오브젝트 · `int provinceIndex` — 지역 배열 위치 또는 같은 지역 안의 마커 순서
- **출력** `Vector3` — 높이와 마커 순서 오프셋이 반영된 월드 좌표

### GetRegimentMarkerPosition (terrainPosition, marker, provinceIndex)

Terrain의 위치와 마커 크기로 배치 위치를 구한다.

- **입력** `Vector3 terrainPosition` — Terrain의 지표면에서 찾은 배치 위치 · `GameObject marker` — 연대를 지도에 표시할 오브젝트 · `int provinceIndex` — 지역 배열 위치 또는 같은 지역 안의 마커 순서
- **출력** `Vector3` — 높이와 마커 순서 오프셋이 반영된 월드 좌표

### OffsetRegimentMarker

같은 지역의 여러 마커에 간격을 둔다.

- **입력** `Vector3 position` — 배치나 지도 탐색에 사용할 월드 공간 위치 · `Bounds markerBounds` — 배치 간격에 사용할 연대 마커의 렌더 경계 · `int provinceIndex` — 지역 배열 위치 또는 같은 지역 안의 마커 순서
- **출력** `Vector3` — 지역 안에서 다른 마커와 간격을 둔 좌표

### GetWorldBounds

렌더러를 합친 월드 공간 범위를 구한다.

- **입력** `Transform target` — 월드 경계를 계산할 Transform
- **출력** `Bounds` — 렌더러를 합친 월드 AABB

### FindProvinceTransform

지역 이름에 해당하는 씬 Transform을 찾는다.

- **입력** `string provinceName` — 지도·카탈로그에서 찾을 지역 이름
- **출력** `Transform` — 해당 지역 메시의 Transform. 없으면 `null`

### FindChildRecursive

자식 계층에서 이름이 일치하는 Transform을 찾는다.

- **입력** `Transform parent` — 자식 또는 새 UI를 찾거나 붙일 상위 Transform · `string childName` — 계층에서 찾을 자식 이름
- **출력** `Transform` — 해당 이름을 가진 하위 Transform. 없으면 `null`

### ResolveMarkerDependencies

지역 루트·Terrain 선택기·마커 프리팹을 찾는다.

- **입력** 없음
- **출력** 없음

### ProvinceRootContainsKnownProvince

지역 루트에서 알려진 지역이 하나라도 있는지 검사한다.

- **입력** 없음
- **출력** `bool` — 개요의 작업이나 검사에 성공하면 `true`, 아니면 `false`

### LogResolvedMarkerDependencies

마커 생성에 사용하는 씬·리소스 참조를 로그로 남긴다.

- **입력** 없음
- **출력** 없음

### ClearRegimentMarkers

기존 연대 마커를 제거한다.

- **입력** 없음
- **출력** 없음

### RemoveRegiment

연대를 전투 관리자 목록에서 제거한다.

- **입력** `Regiment regiment` — 등록·표시·집계할 대상 연대
- **출력** `bool` — 개요의 작업이나 검사에 성공하면 `true`, 아니면 `false`

### UpdateBattles

등록된 전투의 하루 결과를 계산한다.

- **입력** 없음
- **출력** 없음

### CalculateBattlePerDay

양측 병력과 전투력으로 피해를 적용하고 종료 여부를 처리한다.

- **입력** `Province province` — 처리·표시할 지역 참조 또는 이름 · `Battle battle` — 하루 처리 또는 종료할 전투
- **출력** 없음

### EndBattle

전투를 종료하고 생존자 상태와 전투 목록을 갱신한다.

- **입력** `Province province` — 처리·표시할 지역 참조 또는 이름 · `Battle battle` — 하루 처리 또는 종료할 전투
- **출력** 없음

### InitiateBattle

같은 지역의 적대 연대를 찾아 전투에 편입한다.

- **입력** 없음
- **출력** 없음
