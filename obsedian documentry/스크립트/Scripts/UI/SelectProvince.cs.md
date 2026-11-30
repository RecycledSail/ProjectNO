# SelectProvince.cs

Terrain의 ColorMap에서 마우스 위치의 지역을 찾고 선택 상태를 관리한다.

[대분류](../../../%EC%8A%A4%ED%81%AC%EB%A6%BD%ED%8A%B8%20%EB%8C%80%EB%B6%84%EB%A5%98.md) · [원본 C#](../../../../Assets/Scripts/UI/SelectProvince.cs) · [관련 기능](../../../COLOR_MAP_GUIDE.md)

## 클래스와 형식

[[#SelectProvince]] · [[#SelectProvince.ProvinceColorBinding (구조체)]] · [[#SelectProvince.ProvinceVisualMode (열거형)]]

## SelectProvince

| 함수 | 접근 |
| --- | --- |
| [[#Awake]] | `private` |
| [[#OnValidate]] | `private` |
| [[#Update]] | `private` |
| [[#InitializeOverlay]] | `private` |
| [[#RefreshOverlay]] | `private` |
| [[#BuildColorLookup]] | `private` |
| [[#TryGetProvinceWorldPosition]] | `public` |
| [[#UpdateVisualMode]] | `private` |
| [[#HandleHoverAndSelection]] | `private` |
| [[#GetProvinceUnderPointer]] | `private` |
| [[#TryGetColorMapColor]] | `private` |
| [[#ToggleRoad]] | `private` |
| [[#TryGetColorForProvince]] | `private` |
| [[#IsPointerOverUIObject]] | `private` |

### Awake

Terrain과 지역색 사전, 오버레이 참조를 준비한다.

- **입력** 없음
- **출력** 없음

### OnValidate

Inspector 값 변경 시 지역색 매핑을 갱신한다.

- **입력** 없음
- **출력** 없음

### Update

화면 모드·지역 호버·클릭을 갱신한다.

- **입력** 없음
- **출력** 없음

### InitializeOverlay

Terrain 선택 표시의 오버레이를 준비한다.

- **입력** 없음
- **출력** 없음

### RefreshOverlay

현재 표시 모드로 Terrain 오버레이의 색을 갱신한다.

- **입력** 없음
- **출력** 없음

### BuildColorLookup

ColorMap의 픽셀 색과 지역 이름을 연결한다.

- **입력** 없음
- **출력** 없음

### TryGetProvinceWorldPosition

지역 색과 일치하는 ColorMap 픽셀을 사용해 Terrain에서 대표 지점을 찾는다. 찾은 지점의 높이는 현재 Terrain에 맞춘다.

- **입력** `string provinceName` — ColorMap에 매핑된 지역 이름
- **출력** `bool` — 개요의 작업이나 검사에 성공하면 `true`, 아니면 `false` · `out Vector3 worldPosition` — 해당 지역의 Terrain 표면 위 대표 위치

### UpdateVisualMode

현재 UI 상태에 맞는 지도 표시 모드를 결정한다.

- **입력** 없음
- **출력** 없음

### HandleHoverAndSelection

포인터의 지역 호버와 클릭을 처리한다.

- **입력** 없음
- **출력** 없음

### GetProvinceUnderPointer

마우스 광선과 Terrain 교차점에서 지정 지역을 조회한다.

- **입력** 없음
- **출력** `Province` — 포인터 광선으로 찾은 지역. 없으면 `null`

### TryGetColorMapColor

월드 위치를 ColorMap 좌표로 바꿔 픽셀 색을 읽는다.

- **입력** `Vector3 worldPosition` — 대상 지역을 찾거나 배치할 월드 공간 좌표
- **출력** `bool` — 개요의 작업이나 검사에 성공하면 `true`, 아니면 `false` · `out Color32 color` — 지역 식별에 사용하는 RGBA 색

### ToggleRoad

지정 지역에 도로를 놓거나 제거한다.

- **입력** `Province province` — 처리·표시할 지역 참조 또는 이름
- **출력** 없음

### TryGetColorForProvince

지역 이름에 매핑한 ColorMap 색을 찾는다.

- **입력** `Province province` — 처리·표시할 지역 참조 또는 이름
- **출력** `bool` — 개요의 작업이나 검사에 성공하면 `true`, 아니면 `false` · `out Color32 color` — 지역 식별에 사용하는 RGBA 색

### IsPointerOverUIObject

현재 포인터가 UI 요소 위인지 확인한다.

- **입력** 없음
- **출력** `bool` — 조건을 충족하면 `true`, 그렇지 않으면 `false`

## SelectProvince.ProvinceColorBinding (구조체)

주요 멤버 `provinceName`, `color`

## SelectProvince.ProvinceVisualMode (열거형)

값 `Normal`, `BuildRoad`, `Nation`, `Province`
