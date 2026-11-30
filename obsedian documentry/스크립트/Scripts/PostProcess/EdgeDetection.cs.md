# EdgeDetection.cs

URP Render Graph에서 전체 화면 외곽선 효과 패스를 등록한다.

[대분류](../../../%EC%8A%A4%ED%81%AC%EB%A6%BD%ED%8A%B8%20%EB%8C%80%EB%B6%84%EB%A5%98.md) · [원본 C#](../../../../Assets/Scripts/PostProcess/EdgeDetection.cs) · [관련 기능](../../../COLOR_MAP_GUIDE.md)

## 클래스와 형식

[[#EdgeDetection]] · [[#EdgeDetection.EdgeDetectionPass]] · [[#EdgeDetection.EdgeDetectionPass.PassData]] · [[#EdgeDetection.EdgeDetectionSettings]]

## EdgeDetection

| 함수 | 접근 |
| --- | --- |
| [[#Create]] | `public` |
| [[#AddRenderPasses]] | `public` |
| [[#Dispose]] | `protected` |

### Create

렌더 패스와 재질을 초기화한다.

- **입력** 없음
- **출력** 없음

### AddRenderPasses

카메라 렌더러에 외곽선 패스를 추가한다.

- **입력** `ScriptableRenderer renderer` — 외곽선 패스를 추가할 URP 렌더러 · `ref RenderingData renderingData` — 처리 대상 카메라와 프레임의 렌더 설정
- **출력** `ref RenderingData renderingData` — 처리 대상 카메라와 프레임의 렌더 설정의 호출 후 값

### Dispose

생성한 외곽선 재질을 해제한다.

- **입력** `bool disposing` — 렌더 기능의 관리 리소스를 해제하는지 나타내는 플래그
- **출력** 없음

## EdgeDetection.EdgeDetectionPass

| 함수 | 접근 |
| --- | --- |
| [[#EdgeDetectionPass (생성자)]] | `public` |
| [[#Setup]] | `public` |
| [[#RecordRenderGraph]] | `public` |

### EdgeDetectionPass (생성자)

외곽선 렌더 패스를 초기화한다.

- **입력** 없음
- **출력** 생성한 `EdgeDetectionPass` 인스턴스

### Setup

패스 실행에 사용할 재질을 설정한다.

- **입력** `ref EdgeDetectionSettings settings` — 외곽선 강도와 색 등 렌더 설정 · `ref Material edgeDetectionMaterial` — 외곽선 렌더링에 사용할 재질
- **출력** `ref EdgeDetectionSettings settings` — 외곽선 강도와 색 등 렌더 설정의 호출 후 값 · `ref Material edgeDetectionMaterial` — 외곽선 렌더링에 사용할 재질의 호출 후 값

### RecordRenderGraph

화면 색상과 재질을 사용하는 외곽선 패스를 기록한다.

- **입력** `RenderGraph renderGraph` — URP 패스를 등록할 렌더 그래프 · `ContextContainer frameData` — 현재 URP 프레임의 색상 등 리소스 컨테이너
- **출력** 없음

## EdgeDetection.EdgeDetectionPass.PassData

## EdgeDetection.EdgeDetectionSettings

주요 멤버 `renderPassEvent`, `outlineThickness`, `outlineColor`
