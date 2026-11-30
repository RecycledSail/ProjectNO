# Province ColorMap 제작 가이드

Terrain에서는 ColorMap으로 프로빈스를 찾고, 메시 지도에서는 지역 오브젝트를 직접 선택한다.

## Terrain 지도 설정

1. Terrain XZ 범위에 맞춰 지역별로 고유한 불투명 RGBA 색을 칠한다. 바다와 선택할 수 없는 곳은 알파 0으로 두고 경계의 안티앨리어싱과 블러를 끈 뒤 PNG로 저장한다.
2. Unity Import 설정에서 `Default`, `Read/Write` 켬, `sRGB` 끔, `Alpha Is Transparency` 끔, `Mip Maps` 끔, `Point`, `Compression None`을 사용한다.
3. 활성 Terrain의 `SelectProvince`에서 `Color Map`과 `Province Colors`를 연결한다. 지역 이름은 `Provinces.json`과, 색은 PNG 픽셀과 일치시킨다. 상하가 뒤집히면 `Flip Color Map Y`를 설정한다.

Terrain 오버레이는 동일한 색 매핑으로 국가·도로·호버 표시를 갱신한다. Gaea 가져오기는 Unity Editor에서만 실행한다.

## 스크립트 개요

| 스크립트 | 역할 |
| --- | --- |
| [SelectProvince.cs](../Assets/Scripts/UI/SelectProvince.cs) | Terrain의 ColorMap에서 마우스 위치의 지역을 찾고 선택 상태를 관리한다. |
| [SelectProvince3D.cs](../Assets/Scripts/UI/SelectProvince3D.cs) | 지역별 메시의 선택·지도 색상·호버 경계 표시를 관리한다. |
| [TerrainProvinceOverlay.cs](../Assets/Scripts/UI/TerrainProvinceOverlay.cs) | ColorMap과 색상 조회 텍스처를 사용해 Terrain의 국가·도로·호버를 표시한다. |
| [GaeaTerrainImporter.cs](../Assets/Scripts/Editor/GaeaTerrainImporter.cs) | Gaea 출력으로 Terrain 데이터와 물 표면을 만들고 씬에 연결하는 Unity Editor 도구다. |
| [EdgeDetection.cs](../Assets/Scripts/PostProcess/EdgeDetection.cs) | URP Render Graph에서 전체 화면 외곽선 효과 패스를 등록한다. |

## 함수 표

| 스크립트 | 함수 목록 | 선언 수 |
| --- | --- | ---: |
| `SelectProvince` | [[#SelectProvince]] | 14 |
| `SelectProvince3D` | [[#SelectProvince3D]] | 41 |
| `TerrainProvinceOverlay` | [[#TerrainProvinceOverlay]] | 9 |
| `GaeaTerrainImporter` | [[#GaeaTerrainImporter]] | 18 |
| `EdgeDetection` | [[#EdgeDetection]] | 6 |

## 함수별 개요

입력은 선언된 매개변수다. `out`은 출력에, `ref`는 양쪽에 표시한다. `—`는 해당 항목이 없음을 뜻한다.

### SelectProvince

| 함수 | 개요 | 입력 | 출력 |
| --- | --- | --- | --- |
| `Awake` | Terrain과 지역색 사전, 오버레이 참조를 준비한다. | — | — |
| `OnValidate` | Inspector 값 변경 시 지역색 매핑을 갱신한다. | — | — |
| `Update` | 화면 모드·지역 호버·클릭을 갱신한다. | — | — |
| `InitializeOverlay` | Terrain 선택 표시의 오버레이를 준비한다. | — | — |
| `RefreshOverlay` | 현재 표시 모드로 Terrain 오버레이의 색을 갱신한다. | — | — |
| `BuildColorLookup` | ColorMap의 픽셀 색과 지역 이름을 연결한다. | — | — |
| `TryGetProvinceWorldPosition` | 지도 색으로 지정 지역의 Terrain 위 대표 위치를 찾는다. | `string provinceName` | `bool`, `out Vector3 worldPosition` |
| `UpdateVisualMode` | 현재 UI 상태에 맞는 지도 표시 모드를 결정한다. | — | — |
| `HandleHoverAndSelection` | 포인터의 지역 호버와 클릭을 처리한다. | — | — |
| `GetProvinceUnderPointer` | 마우스 광선과 Terrain 교차점에서 지정 지역을 조회한다. | — | `Province` |
| `TryGetColorMapColor` | 월드 위치를 ColorMap 좌표로 바꿔 픽셀 색을 읽는다. | `Vector3 worldPosition` | `bool`, `out Color32 color` |
| `ToggleRoad` | 지정 지역에 도로를 놓거나 제거한다. | `Province province` | — |
| `TryGetColorForProvince` | 지역 이름에 매핑한 ColorMap 색을 찾는다. | `Province province` | `bool`, `out Color32 color` |
| `IsPointerOverUIObject` | 현재 포인터가 UI 요소 위인지 확인한다. | — | `bool` |

### SelectProvince3D

| 함수 | 개요 | 입력 | 출력 |
| --- | --- | --- | --- |
| `SelectProvince3D.Start` | 씬 지역 참조와 하이라이트 초기 상태를 준비한다. | — | — |
| `SelectProvince3D.Update` | 매 프레임 지도 모드와 포인터 선택을 처리한다. | — | — |
| `SelectProvince3D.OnDestroy` | 생성한 지도 경계 표시와 재질을 정리한다. | — | — |
| `SelectProvince3D.ColorOnBuildSubEnabled` | 건설 지도 모드의 지역 색을 적용한다. | — | — |
| `SelectProvince3D.ColorOnNationUIEnabled` | 국가 화면의 지도 색을 적용한다. | `bool nationSubActive` | — |
| `SelectProvince3D.ColorOnProvinceUIEnabled` | 지역 화면의 지도 색을 적용한다. | `bool provinceSubActive` | — |
| `SelectProvince3D.ColorOnNormalMode` | 기본 지도 모드의 지역 색을 적용한다. | — | — |
| `SelectProvince3D.HandleProvinceColoring` | 현재 화면 조건에 맞는 지도 색을 갱신한다. | — | — |
| `SelectProvince3D.HandleHoverAndSelection` | 지역 메시의 호버와 클릭을 처리한다. | — | — |
| `SelectProvince3D.IsPointerOverUIObject` | 포인터가 UI 오브젝트 위에 있는지 검사한다. | — | `bool` |
| `SelectProvince3D.HitChild` | 마우스 아래 지역 오브젝트를 조회한다. | — | `GameObject` |
| `SelectProvince3D.OpenNationUI` | 지역의 소유 국가 상세 UI를 연다. | `GameObject child` | — |
| `SelectProvince3D.OutlineProvince` | 지정한 지역의 호버 외곽선을 표시한다. | `GameObject child` | — |
| `SelectProvince3D.RecolorProvince` | 지역 메시의 표시 색을 설정한다. | `GameObject child`, `Color32 color` | — |
| `SelectProvince3D.RemoveOutline` | 이전 지역에 적용한 외곽선을 제거한다. | — | — |
| `SelectProvince3D.AddOutline` | 지역 메시 외곽선이나 경계선을 표시한다. | `GameObject province` | — |
| `SelectProvince3D.ClearHoverBorder` | 표시 중인 호버 경계를 비운다. | — | — |
| `SelectProvince3D.CreateHoverBorder` | 경계 루프를 이용해 지역 호버 선을 만든다. | `GameObject province` | — |
| `SelectProvince3D.GetCachedHoverBorderLoops` | 지역 메시의 경계 루프를 읽거나 캐시에 생성한다. | `Mesh mesh` | `List<Vector3[]>` |
| `SelectProvince3D.PrewarmHoverBorderCache` | 대상 지역의 경계 루프를 미리 계산한다. | — | — |
| `SelectProvince3D.GetHoverBorderLineRenderer` | 호버 경계에 사용할 선 렌더러를 준비한다. | `string provinceName` | `LineRenderer` |
| `SelectProvince3D.SimplifyClosedLoop` | 허용 오차로 닫힌 경계의 불필요한 꼭짓점을 줄인다. | `List<Vector3> loop`, `float tolerance` | `List<Vector3>` |
| `SelectProvince3D.SmoothClosedLoop` | 닫힌 경계의 표시 위치를 부드럽게 만든다. | `List<Vector3> loop`, `int iterations` | `List<Vector3>` |
| `SelectProvince3D.DistancePointToSegmentSqr` | 점과 선분 사이의 거리 제곱을 구한다. | `Vector3 point`, `Vector3 start`, `Vector3 end` | `float` |
| `SelectProvince3D.ApproximatelySamePoint` | 두 위치가 근사 범위 안에 있는지 확인한다. | `Vector3 a`, `Vector3 b` | `bool` |
| `SelectProvince3D.FindBoundaryLoops` | 메시 외곽 변을 찾아 닫힌 경계 루프를 만든다. | `Mesh mesh` | `List<List<Vector3>>` |
| `SelectProvince3D.WalkBoundaryLoop` | 인접 변을 따라 경계 루프를 추적한다. | `VertexKey start`, `VertexKey next`, `Dictionary<VertexKey, List<VertexKey>> adjacency`, `HashSet<EdgeKey> visitedEdges`, `int vertexLimit` | `List<VertexKey>` |
| `SelectProvince3D.ConvertLoopToPositions` | 경계의 정점 키를 월드 위치 배열로 바꾼다. | `List<VertexKey> loop`, `Dictionary<VertexKey, Vector3> vertexPositions` | `List<Vector3>` |
| `SelectProvince3D.CountEdge` | 무방향 정점 쌍의 등장 횟수를 늘린다. | `VertexKey a`, `VertexKey b`, `Dictionary<EdgeKey, int> edgeCounts` | — |
| `SelectProvince3D.AddAdjacentVertex` | 지정 정점의 인접 목록에 다른 정점을 추가한다. | `VertexKey from`, `VertexKey to`, `Dictionary<VertexKey, List<VertexKey>> adjacency` | — |
| `SelectProvince3D.GetHoverBorderMaterial` | 호버 경계선의 재질을 준비한다. | — | `Material` |
| `SelectProvince3D.TryGetProvinceMaterial` | 지역 렌더러에서 표시 재질을 찾는다. | `GameObject province` | `bool`, `out Material mat` |
| `EdgeKey` | 방향에 관계없이 변을 비교할 수 있도록 정점 쌍을 정렬한다. | `VertexKey a`, `VertexKey b` | `EdgeKey` 인스턴스 |
| `EdgeKey.Equals` | 두 변 키의 정점 쌍이 같은지 확인한다. | `EdgeKey other` | `bool` |
| `EdgeKey.Equals` | 입력 객체가 같은 변 키인지 확인한다. | `object obj` | `bool` |
| `EdgeKey.GetHashCode` | 변의 정점 쌍으로 해시를 계산한다. | — | `int` |
| `VertexKey` | 정점의 좌표를 양자화해 비교 키를 만든다. | `Vector3 position` | `VertexKey` 인스턴스 |
| `VertexKey.Equals` | 두 정점 키의 좌표가 같은지 확인한다. | `VertexKey other` | `bool` |
| `VertexKey.CompareTo` | 좌표 순서로 정점 키 두 개를 비교한다. | `VertexKey other` | `int` |
| `VertexKey.Equals` | 입력 객체가 같은 정점 키인지 확인한다. | `object obj` | `bool` |
| `VertexKey.GetHashCode` | 양자화된 정점 좌표로 해시를 계산한다. | — | `int` |

### TerrainProvinceOverlay

| 함수 | 개요 | 입력 | 출력 |
| --- | --- | --- | --- |
| `Configure` | Terrain·ColorMap·색-지역 매핑을 오버레이에 연결한다. | `Terrain targetTerrain`, `Texture2D targetProvinceMap`, `bool shouldFlipY`, `Dictionary<Color32, string> bindings` | — |
| `RefreshTint` | 지도 모드에 맞춘 지역별 표시 색을 갱신한다. | `SelectProvince.ProvinceVisualMode visualMode`, `Nation focusedNation`, `Province focusedProvince` | — |
| `SetHoveredColor` | 오버레이에 현재 호버 색을 전달한다. | `Color32 color`, `bool hasHoveredProvince` | — |
| `EnsureRenderer` | 오버레이 렌더러와 재질을 준비한다. | — | — |
| `BuildMesh` | Terrain 위에 색을 그릴 오버레이 메시를 만든다. | — | — |
| `EnsureTintMap` | 지역색 조회용 텍스처를 준비한다. | — | — |
| `GetProvinceTint` | 표시 모드에 대응하는 지역 색을 계산한다. | `Color32 sourceColor`, `SelectProvince.ProvinceVisualMode visualMode`, `Nation focusedNation`, `Province focusedProvince` | `Color32` |
| `GetTintStateHash` | 오버레이의 색 상태를 비교할 해시를 계산한다. | `SelectProvince.ProvinceVisualMode visualMode`, `Nation focusedNation`, `Province focusedProvince` | `int` |
| `OnDestroy` | 생성한 렌더링 리소스를 정리한다. | — | — |

### GaeaTerrainImporter

| 함수 | 개요 | 입력 | 출력 |
| --- | --- | --- | --- |
| `ImportScenes003Terrain` | 기본 Scenes003 Gaea 경로에서 가져오기를 실행한다. | — | — |
| `ImportSelectedGaeaFolder` | 선택한 Gaea 폴더에서 가져오기를 실행한다. | — | — |
| `ImportGaeaFolder` | 높이·색상·물 마스크를 읽고 Terrain과 물 표면을 구성한다. | `string folder`, `Bounds? referenceBounds` | — |
| `BuildHeights` | 높이 텍스처의 샘플을 Terrain 높이 배열로 바꾼다. | `Texture2D texture`, `int resolution` | `float[,]` |
| `CreateTerrainLayer` | 색상 텍스처로 Terrain 레이어를 만든다. | `string colorPath`, `string outputFolder`, `Vector3 terrainSize` | `TerrainLayer` |
| `ConfigureHeightTexture` | 높이 텍스처를 샘플링할 수 있게 Import 설정을 적용한다. | `string assetPath` | — |
| `ConfigureColorTexture` | Terrain 색상 텍스처의 Import 설정을 적용한다. | `string assetPath` | — |
| `ConfigureWaterMaskTexture` | 물 마스크의 Import 설정을 적용한다. | `string assetPath` | — |
| `ApplyTerrainDataToExistingObject` | Terrain과 Collider에 생성한 데이터를 연결한다. | `GameObject terrainObject`, `TerrainData terrainData` | — |
| `CreateWaterSurface` | Terrain 범위에 물 표면 오브젝트를 생성하거나 갱신한다. | `Transform parent`, `Vector3 terrainSize`, `Texture2D heightTexture`, `string waterMaskPath`, `string outputFolder` | — |
| `CreateWaterMaterial` | 물 마스크 셰이더에 보일 물의 재질을 구성한다. | `Texture2D waterMask`, `string outputFolder` | `Material` |
| `CreateWaterSurfaceMesh` | Terrain 위에 놓을 물 표면 메시를 만든다. | `Texture2D heightTexture`, `Vector3 terrainSize`, `string outputFolder` | `Mesh` |
| `GetObjHeightRange` | OBJ의 수직 최솟값과 최댓값을 계산한다. | `string objPath`, `float fallback` | `float` |
| `GetSceneReferenceBounds` | 씬을 기준으로 배치 범위를 계산한다. | — | `Bounds?` |
| `FindSceneObjectByName` | 씬에서 이름이 일치하는 오브젝트를 찾는다. | `string objectName` | `GameObject` |
| `TryGetWorldBounds` | 씬 오브젝트의 유효한 월드 범위를 구한다. | `GameObject root` | `bool`, `out Bounds bounds` |
| `Encapsulate` | 추가 경계를 포함하도록 범위를 확장한다. | `Bounds value`, `ref Bounds bounds`, `ref bool hasBounds` | `ref Bounds bounds`, `ref bool hasBounds` |
| `ToFullPath` | 에셋 경로를 디스크 절대 경로로 변환한다. | `string assetPath` | `string` |

### EdgeDetection

| 함수 | 개요 | 입력 | 출력 |
| --- | --- | --- | --- |
| `EdgeDetectionPass` | 외곽선 렌더 패스를 초기화한다. | — | `EdgeDetectionPass` 인스턴스 |
| `EdgeDetectionPass.Setup` | 패스 실행에 사용할 재질을 설정한다. | `ref EdgeDetectionSettings settings`, `ref Material edgeDetectionMaterial` | `ref EdgeDetectionSettings settings`, `ref Material edgeDetectionMaterial` |
| `EdgeDetectionPass.RecordRenderGraph` | 화면 색상과 재질을 사용하는 외곽선 패스를 기록한다. | `RenderGraph renderGraph`, `ContextContainer frameData` | — |
| `EdgeDetection.Create` | 렌더 패스와 재질을 초기화한다. | — | — |
| `EdgeDetection.AddRenderPasses` | 카메라 렌더러에 외곽선 패스를 추가한다. | `ScriptableRenderer renderer`, `ref RenderingData renderingData` | `ref RenderingData renderingData` |
| `EdgeDetection.Dispose` | 생성한 외곽선 재질을 해제한다. | `bool disposing` | — |
