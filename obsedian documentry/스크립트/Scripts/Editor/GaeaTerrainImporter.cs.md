# GaeaTerrainImporter.cs

Gaea 출력으로 Terrain 데이터와 물 표면을 만들고 씬에 연결하는 Unity Editor 도구다.

[대분류](../../../%EC%8A%A4%ED%81%AC%EB%A6%BD%ED%8A%B8%20%EB%8C%80%EB%B6%84%EB%A5%98.md) · [원본 C#](../../../../Assets/Scripts/Editor/GaeaTerrainImporter.cs) · [관련 기능](../../../COLOR_MAP_GUIDE.md)

## GaeaTerrainImporter

| 함수 | 접근 |
| --- | --- |
| [[#ImportScenes003Terrain]] | `public` |
| [[#ImportSelectedGaeaFolder]] | `public` |
| [[#ImportGaeaFolder]] | `private` |
| [[#BuildHeights]] | `private` |
| [[#CreateTerrainLayer]] | `private` |
| [[#ConfigureHeightTexture]] | `private` |
| [[#ConfigureColorTexture]] | `private` |
| [[#ConfigureWaterMaskTexture]] | `private` |
| [[#ApplyTerrainDataToExistingObject]] | `private` |
| [[#CreateWaterSurface]] | `private` |
| [[#CreateWaterMaterial]] | `private` |
| [[#CreateWaterSurfaceMesh]] | `private` |
| [[#GetObjHeightRange]] | `private` |
| [[#GetSceneReferenceBounds]] | `private` |
| [[#FindSceneObjectByName]] | `private` |
| [[#TryGetWorldBounds]] | `private` |
| [[#Encapsulate]] | `private` |
| [[#ToFullPath]] | `private` |

### ImportScenes003Terrain

기본 Scenes003 Gaea 경로에서 가져오기를 실행한다.

- **입력** 없음
- **출력** 없음

### ImportSelectedGaeaFolder

선택한 Gaea 폴더에서 가져오기를 실행한다.

- **입력** 없음
- **출력** 없음

### ImportGaeaFolder

높이·색상·물 마스크를 읽고 Terrain과 물 표면을 구성한다.

- **입력** `string folder` — Gaea의 높이·색상·마스크 파일이 들어 있는 폴더 · `Bounds? referenceBounds` — 결과 Terrain을 씬에 맞춰 배치하는 기준 경계
- **출력** 없음

### BuildHeights

높이 텍스처의 샘플을 Terrain 높이 배열로 바꾼다.

- **입력** `Texture2D texture` — Import 설정을 적용하거나 읽을 텍스처 · `int resolution` — 출력 높이 격자나 텍스처 샘플 해상도
- **출력** `float[,]` — Terrain에 적용할 정규화 높이 격자

### CreateTerrainLayer

색상 텍스처로 Terrain 레이어를 만든다.

- **입력** `string colorPath` — Terrain 색상 텍스처 에셋 경로 · `string outputFolder` — 결과 Terrain 에셋을 둘 Unity 폴더 경로 · `Vector3 terrainSize` — Terrain의 가로·높이·세로 크기
- **출력** `TerrainLayer` — Terrain의 색상 채널에 적용할 생성 레이어

### ConfigureHeightTexture

높이 텍스처를 샘플링할 수 있게 Import 설정을 적용한다.

- **입력** `string assetPath` — Unity 프로젝트 안의 에셋 경로
- **출력** 없음

### ConfigureColorTexture

Terrain 색상 텍스처의 Import 설정을 적용한다.

- **입력** `string assetPath` — Unity 프로젝트 안의 에셋 경로
- **출력** 없음

### ConfigureWaterMaskTexture

물 마스크의 Import 설정을 적용한다.

- **입력** `string assetPath` — Unity 프로젝트 안의 에셋 경로
- **출력** 없음

### ApplyTerrainDataToExistingObject

Terrain과 Collider에 생성한 데이터를 연결한다.

- **입력** `GameObject terrainObject` — Terrain을 가진 씬 오브젝트 · `TerrainData terrainData` — 오브젝트와 충돌체에 연결할 Terrain 지형 데이터
- **출력** 없음

### CreateWaterSurface

Terrain 범위에 물 표면 오브젝트를 생성하거나 갱신한다.

- **입력**
  - `Transform parent` — 자식 또는 새 UI를 찾거나 붙일 상위 Transform
  - `Vector3 terrainSize` — Terrain의 가로·높이·세로 크기
  - `Texture2D heightTexture` — 정규화된 Terrain 높이를 샘플링할 텍스처
  - `string waterMaskPath` — Gaea 물 마스크 에셋 경로
  - `string outputFolder` — 결과 Terrain 에셋을 둘 Unity 폴더 경로
- **출력** 없음

### CreateWaterMaterial

물 마스크 셰이더에 보일 물의 재질을 구성한다.

- **입력** `Texture2D waterMask` — 물 표면 표시 범위를 나타내는 마스크 텍스처 · `string outputFolder` — 결과 Terrain 에셋을 둘 Unity 폴더 경로
- **출력** `Material` — 물 마스크와 표면 표시 속성이 적용된 재질

### CreateWaterSurfaceMesh

Terrain 위에 놓을 물 표면 메시를 만든다.

- **입력** `Texture2D heightTexture` — 정규화된 Terrain 높이를 샘플링할 텍스처 · `Vector3 terrainSize` — Terrain의 가로·높이·세로 크기 · `string outputFolder` — 결과 Terrain 에셋을 둘 Unity 폴더 경로
- **출력** `Mesh` — Terrain에 맞는 물 표면 메시

### GetObjHeightRange

OBJ의 수직 최솟값과 최댓값을 계산한다.

- **입력** `string objPath` — 정점 높이를 읽는 Gaea OBJ 파일 경로 · `float fallback` — 기존 설정을 읽을 수 없을 때 사용할 기본값
- **출력** `float` — OBJ 정점의 수직 최댓값과 최솟값의 차이. 파일이나 유효 높이가 없으면 기본값

### GetSceneReferenceBounds

씬을 기준으로 배치 범위를 계산한다.

- **입력** 없음
- **출력** `Bounds?` — 가져오기 기준으로 쓸 씬 경계

### FindSceneObjectByName

씬에서 이름이 일치하는 오브젝트를 찾는다.

- **입력** `string objectName` — 씬에서 찾을 대상 오브젝트 이름
- **출력** `GameObject` — 이름이 같은 씬 오브젝트. 못 찾으면 `null`

### TryGetWorldBounds

씬 오브젝트의 유효한 월드 범위를 구한다.

- **입력** `GameObject root` — 검색할 Unity 오브젝트 계층의 루트
- **출력** `bool` — 개요의 작업이나 검사에 성공하면 `true`, 아니면 `false` · `out Bounds bounds` — 오브젝트 렌더러에서 얻은 월드 공간 경계 상자

### Encapsulate

추가 경계를 포함하도록 범위를 확장한다.

- **입력** `Bounds value` — 검증·변환·할당할 값 · `ref Bounds bounds` — 월드 공간의 대상 경계 상자 · `ref bool hasBounds` — 누적 경계 상자가 이미 초기화됐는지 여부
- **출력** `ref Bounds bounds` — 월드 공간의 대상 경계 상자의 호출 후 값 · `ref bool hasBounds` — 누적 경계 상자가 이미 초기화됐는지 여부의 호출 후 값

### ToFullPath

에셋 경로를 디스크 절대 경로로 변환한다.

- **입력** `string assetPath` — Unity 프로젝트 안의 에셋 경로
- **출력** `string` — Unity 프로젝트 상대 경로로부터 얻은 디스크 절대 경로
