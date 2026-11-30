# 외부 에셋과 Unity 생성물

[[스크립트 대분류]]는 프로젝트가 작성한 게임 코드, 에디터 도구, 테스트를 다룬다. 가져온 에셋과 Unity 템플릿은 아래 경로에서 찾는다.

## 외부 에셋

| 에셋 | 위치와 연결 지점 |
| --- | --- |
| Gentleland Steampunk UI | [Assets/Gentleland/SteampunkUI](../Assets/Gentleland/SteampunkUI)의 이미지와 글꼴을 씬·프리팹이 참조한다. 예제 코드는 `Scripts/`, 에디터 지원은 `Utils/Editor/`, 패키지 설정은 [Assets/GentlelandSettings](../Assets/GentlelandSettings)에 있다. |
| QuickOutline | [Assets/QuickOutline](../Assets/QuickOutline)에 `Outline` 컴포넌트와 재질이 있다. `PlayScene`에 컴포넌트 참조가 남아 있다. 메시 지역을 가리킬 때 `SelectProvince3D`는 해당 컴포넌트를 끄고 자체 경계선을 그린다. |
| Cainos | [Pixel Art Icon Pack - RPG](../Assets/Cainos/Pixel%20Art%20Icon%20Pack%20-%20RPG)의 아이콘과 재질을 씬·프리팹에서 참조한다. |
| TextMesh Pro | [Assets/TextMesh Pro](../Assets/TextMesh%20Pro)에 글꼴·재질·셰이더가 있다. 씬·프리팹의 텍스트가 `LiberationSans SDF` 리소스를 참조한다. |
| MapMagic | [Assets/MapMagic](../Assets/MapMagic)의 Git 추적 파일은 하위 폴더 `.meta` 3개다. |

## Unity 템플릿과 생성물

| 경로 | 저장소에서 확인한 역할 |
| --- | --- |
| [Assets/TutorialInfo](../Assets/TutorialInfo), [Assets/Readme.asset](../Assets/Readme.asset) | URP Empty Template의 안내 리소스와 에디터 표시 코드다. |
| [Assets/InputSystem_Actions.inputactions](../Assets/InputSystem_Actions.inputactions) | 빌드 설정에 연결된 입력 액션 에셋이다. 현재 Import 설정에서 C# 래퍼 생성이 꺼져 있다. |
| `Library/`, `Temp/`, `obj/`, `Logs/`, `UserSettings/`, `.vs/`, `*.csproj` | `.gitignore`에 있는 에디터·빌드·IDE 데이터다. `Library/PackageCache/`는 패키지 캐시이고, `Temp/obj/`에는 생성된 어셈블리 특성 C#이 있다. |
| `Assets/**/*.meta`, `Assets/Settings/`, `ProjectSettings/`, `Packages/manifest.json`, `Packages/packages-lock.json`, `ProjectNO.slnx` | Git으로 관리하는 에셋 식별·설정·패키지·IDE 구성이다. `.meta`의 GUID는 씬과 프리팹에서 에셋을 찾는 데 사용한다. |

`Assets/Prefabs/GaeaTerrain/Imported/`의 Terrain 데이터와 물 표면 에셋은 프로젝트의 `GaeaTerrainImporter`가 만든다. 가져오기 도구의 C#은 파일별 참조에 포함한다.
