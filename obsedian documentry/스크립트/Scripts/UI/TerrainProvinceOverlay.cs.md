# TerrainProvinceOverlay.cs

ColorMap과 색상 조회 텍스처를 사용해 Terrain의 국가·도로·호버를 표시한다.

[대분류](../../../%EC%8A%A4%ED%81%AC%EB%A6%BD%ED%8A%B8%20%EB%8C%80%EB%B6%84%EB%A5%98.md) · [원본 C#](../../../../Assets/Scripts/UI/TerrainProvinceOverlay.cs) · [관련 기능](../../../COLOR_MAP_GUIDE.md)

## TerrainProvinceOverlay

| 함수 | 접근 |
| --- | --- |
| [[#Configure]] | `public` |
| [[#RefreshTint]] | `public` |
| [[#SetHoveredColor]] | `public` |
| [[#EnsureRenderer]] | `private` |
| [[#BuildMesh]] | `private` |
| [[#EnsureTintMap]] | `private` |
| [[#GetProvinceTint]] | `private` |
| [[#GetTintStateHash]] | `private` |
| [[#OnDestroy]] | `private` |

### Configure

Terrain·ColorMap·색-지역 매핑을 오버레이에 연결한다.

- **입력**
  - `Terrain targetTerrain` — 오버레이가 따라갈 Terrain
  - `Texture2D targetProvinceMap` — 지역별 색을 인코딩한 지도 텍스처
  - `bool shouldFlipY` — ColorMap의 Y 좌표를 상하 반전할지 여부
  - `Dictionary<Color32, string> bindings` — ColorMap의 정확한 색과 지역 이름의 매핑
- **출력** 없음

### RefreshTint

국가색, 지역 선택과 도로 등 화면 모드에 필요한 색을 다시 계산한다. 표시 상태가 이미 동일하면 텍스처 갱신이 필요하지 않다.

- **입력** `SelectProvince.ProvinceVisualMode visualMode` — 국가·지역·건설 등 현재 지도 표시 모드 · `Nation focusedNation` — 지도에서 강조할 국가 · `Province focusedProvince` — 지도에서 강조할 지역
- **출력** 없음

### SetHoveredColor

오버레이에 현재 호버 색을 전달한다.

- **입력** `Color32 color` — 지역 식별에 사용하는 RGBA 색 · `bool hasHoveredProvince` — 포인터 아래에 실제 지역이 존재하는지 여부
- **출력** 없음

### EnsureRenderer

오버레이 렌더러와 재질을 준비한다.

- **입력** 없음
- **출력** 없음

### BuildMesh

Terrain 위에 색을 그릴 오버레이 메시를 만든다.

- **입력** 없음
- **출력** 없음

### EnsureTintMap

지역색 조회용 텍스처를 준비한다.

- **입력** 없음
- **출력** 없음

### GetProvinceTint

표시 모드에 대응하는 지역 색을 계산한다.

- **입력**
  - `Color32 sourceColor` — 색상 조회 텍스처에서 찾을 원본 지역색
  - `SelectProvince.ProvinceVisualMode visualMode` — 국가·지역·건설 등 현재 지도 표시 모드
  - `Nation focusedNation` — 지도에서 강조할 국가
  - `Province focusedProvince` — 지도에서 강조할 지역
- **출력** `Color32` — 지도 모드에 따라 지역에 적용할 RGBA 표시색

### GetTintStateHash

오버레이의 색 상태를 비교할 해시를 계산한다.

- **입력** `SelectProvince.ProvinceVisualMode visualMode` — 국가·지역·건설 등 현재 지도 표시 모드 · `Nation focusedNation` — 지도에서 강조할 국가 · `Province focusedProvince` — 지도에서 강조할 지역
- **출력** `int` — 지도 색상 재계산 여부에 쓸 현재 표시 상태 해시

### OnDestroy

생성한 렌더링 리소스를 정리한다.

- **입력** 없음
- **출력** 없음
