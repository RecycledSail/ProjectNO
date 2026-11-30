# SettingsPanelUI.cs

사운드·화면·언어 설정을 편집하고 환경 설정에 저장한다.

[대분류](../../../../%EC%8A%A4%ED%81%AC%EB%A6%BD%ED%8A%B8%20%EB%8C%80%EB%B6%84%EB%A5%98.md) · [원본 C#](../../../../../Assets/Scripts/UI/MainMenu/SettingsPanelUI.cs) · [관련 기능](../../../../%EB%A9%94%EC%9D%B8%20%EB%A9%94%EB%89%B4%EC%99%80%20%EC%84%A4%EC%A0%95.md)

## SettingsPanelUI

| 함수 | 접근 |
| --- | --- |
| [[#ApplySavedSettings]] | `public` |
| [[#Open]] | `public` |
| [[#HasRequiredReferences]] | `private` |
| [[#BindEvents]] | `private` |
| [[#OnDestroy]] | `private` |
| [[#Update]] | `private` |
| [[#Close]] | `public` |
| [[#Save]] | `public` |
| [[#LoadValues]] | `private` |
| [[#RefreshControls]] | `private` |
| [[#OnBgmChanged]] | `private` |
| [[#OnSfxChanged]] | `private` |
| [[#ToggleFullScreen]] | `private` |
| [[#ToggleVSync]] | `private` |
| [[#ToggleLanguage]] | `private` |
| [[#PreviewBgm]] | `private` |

### ApplySavedSettings

저장한 볼륨과 화면 설정을 런타임에 반영한다.

- **입력** 없음
- **출력** 없음

### Open

설정 UI를 열어 현재 설정을 표시한다.

- **입력** 없음
- **출력** 없음

### HasRequiredReferences

설정 UI에 필요한 참조가 있는지 확인한다.

- **입력** 없음
- **출력** `bool` — 조건을 충족하면 `true`, 그렇지 않으면 `false`

### BindEvents

설정 변경·확인 버튼의 이벤트를 연결한다.

- **입력** 없음
- **출력** 없음

### OnDestroy

연결한 설정 UI 이벤트를 정리한다.

- **입력** 없음
- **출력** 없음

### Update

프레임마다 설정 패널의 입력을 처리한다.

- **입력** 없음
- **출력** 없음

### Close

설정 화면을 닫는다.

- **입력** 없음
- **출력** 없음

### Save

설정을 기록하고 선택한 값을 적용한다.

- **입력** 없음
- **출력** 없음

### LoadValues

영속 설정에서 화면 편집 값을 읽는다.

- **입력** 없음
- **출력** 없음

### RefreshControls

현재 설정으로 컨트롤과 라벨을 갱신한다.

- **입력** 없음
- **출력** 없음

### OnBgmChanged

BGM 편집 값을 갱신하고 미리 듣기에 반영한다.

- **입력** `float value` — 검증·변환·할당할 값
- **출력** 없음

### OnSfxChanged

효과음 편집 값을 갱신한다.

- **입력** `float value` — 검증·변환·할당할 값
- **출력** 없음

### ToggleFullScreen

전체 화면 편집 값을 전환한다.

- **입력** 없음
- **출력** 없음

### ToggleVSync

수직 동기화 편집 값을 전환한다.

- **입력** 없음
- **출력** 없음

### ToggleLanguage

언어 편집 값을 전환한다.

- **입력** 없음
- **출력** 없음

### PreviewBgm

현재 조정 중인 BGM 볼륨을 재생에 적용한다.

- **입력** `float value` — 검증·변환·할당할 값
- **출력** 없음
