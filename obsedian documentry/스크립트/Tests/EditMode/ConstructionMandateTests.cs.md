# ConstructionMandateTests.cs

건설 위임, 회사 배정과 슬롯

[대분류](../../../%EC%8A%A4%ED%81%AC%EB%A6%BD%ED%8A%B8%20%EB%8C%80%EB%B6%84%EB%A5%98.md) · [원본 C#](../../../../Assets/Tests/EditMode/ConstructionMandateTests.cs) · [관련 기능](../../../EditMode%20%ED%85%8C%EC%8A%A4%ED%8A%B8%20%C2%B7%20%EA%B1%B4%EC%84%A4%EA%B3%BC%20%EC%A0%80%EC%9E%A5.md)

## 클래스와 형식

[[#ConstructionMandateTests]] · [[#ConstructionMandateTests.ProvinceJson]] · [[#ConstructionMandateTests.ProvinceJsonData]] · [[#ConstructionMandateTests.BuildingJsonData]]

## ConstructionMandateTests

| 함수 | 접근 |
| --- | --- |
| [[#ClearConstructionGlobals]] | `public` |
| [[#AssignedMandate_CompletesAndIncrementsBuildingLevelOnce]] | `public` |
| [[#CompletedMandate_ReleasesCompanySlot]] | `public` |
| [[#CancelledMandate_RejectsProgressAndReleasesCompanySlot]] | `public` |
| [[#NationPlacesOneMandate_AndCompanyReferencesSameObject]] | `public` |
| [[#RequestedMandate_IsAssignedWhenCompanyBecomesAvailable]] | `public` |
| [[#BuildingFactory_CreatesConstructionCompanySubtype]] | `public` |
| [[#ProvinceData_SeedsOneLevelOneCompanyInBebino]] | `public` |
| [[#BuildQueueItem_DisplaysMandateTargetProgressAndStatus]] | `public` |
| [[#New]] | `private` |
| [[#EnumValue]] | `private` |
| [[#NewNation]] | `private` |
| [[#ConfigureRecipeAndAdjacency]] | `private` |
| [[#InitializeNation]] | `private` |
| [[#GetStaticDictionary]] | `private` |
| [[#AddTextComponent]] | `private` |
| [[#Find]] | `private` |
| [[#GetMember]] | `private` |
| [[#GetProperty]] | `private` |
| [[#SetProperty]] | `private` |
| [[#SetField]] | `private` |
| [[#Invoke (instance, methodName, arguments)]] | `private` |
| [[#ConstructionMandateTests.Invoke (instance, methodName, arguments)]] | `private` |
| [[#FindMethod]] | `private` |

### ClearConstructionGlobals

Clear Construction Globals 테스트 보조 작업을 처리한다.

- **입력** 없음
- **출력** 없음

### AssignedMandate_CompletesAndIncrementsBuildingLevelOnce

Completes And Increments Building Level Once 동작을 검증한다.

- **입력** 없음
- **출력** 반환값 없음. NUnit이 단언 성공 여부를 기록

### CompletedMandate_ReleasesCompanySlot

Releases Company Slot 동작을 검증한다.

- **입력** 없음
- **출력** 반환값 없음. NUnit이 단언 성공 여부를 기록

### CancelledMandate_RejectsProgressAndReleasesCompanySlot

Rejects Progress And Releases Company Slot 동작을 검증한다.

- **입력** 없음
- **출력** 반환값 없음. NUnit이 단언 성공 여부를 기록

### NationPlacesOneMandate_AndCompanyReferencesSameObject

And Company References Same Object 동작을 검증한다.

- **입력** 없음
- **출력** 반환값 없음. NUnit이 단언 성공 여부를 기록

### RequestedMandate_IsAssignedWhenCompanyBecomesAvailable

Is Assigned When Company Becomes Available 동작을 검증한다.

- **입력** 없음
- **출력** 반환값 없음. NUnit이 단언 성공 여부를 기록

### BuildingFactory_CreatesConstructionCompanySubtype

Creates Construction Company Subtype 동작을 검증한다.

- **입력** 없음
- **출력** 반환값 없음. NUnit이 단언 성공 여부를 기록

### ProvinceData_SeedsOneLevelOneCompanyInBebino

Seeds One Level One Company In Bebino 동작을 검증한다.

- **입력** 없음
- **출력** 반환값 없음. NUnit이 단언 성공 여부를 기록

### BuildQueueItem_DisplaysMandateTargetProgressAndStatus

Displays Mandate Target Progress And Status 동작을 검증한다.

- **입력** 없음
- **출력** 반환값 없음. NUnit이 단언 성공 여부를 기록

### New

`Activator.CreateInstance(type, arguments)` 값을 반환한다.

- **입력** `string typeName` — 건물이나 리플렉션 대상 형식의 이름 · `params object[] arguments` — 리플렉션으로 전달할 순서대로 나열한 함수 인수
- **출력** `object` — 지정한 형식과 생성자 인수로 생성한 테스트 객체

### EnumValue

`Enum.Parse(Find(typeName), value)` 값을 반환한다.

- **입력** `string typeName` — 건물이나 리플렉션 대상 형식의 이름 · `string value` — 검증·변환·할당할 값
- **출력** `object` — 이름에 해당하는 런타임 열거형 값

### NewNation

Nation 테스트 인스턴스 생성

- **입력** `string name` — 대상 객체의 이름 또는 조회 키
- **출력** `object` — 이름과 초기 조건으로 만든 테스트 국가

### ConfigureRecipeAndAdjacency

`GetStaticDictionary("BUILDING_RECIPE")[buildingTypeName]` · `GetStaticDictionary("ADJACENT_PROVINCES")[targetName]`을 갱신한다.

- **입력**
  - `object buildingType` — 생성·조회·발주할 건물 유형 정의
  - `object target` — 변경·등록하거나 경계를 읽을 대상
  - `object builderProvince` — 테스트 건설사가 들어설 지역
  - `int timeToBuild` — 테스트 레시피의 필요 건설 공수
- **출력** 없음

### InitializeNation

`GetStaticDictionary("BUILDING_RECIPE")[typeName]`을 갱신한다.

- **입력** `object nation` — 조회·갱신·설정할 대상 국가 · `params object[] provinces` — 전체 또는 일괄 처리 대상 지역 목록
- **출력** 없음

### GetStaticDictionary

Static Dictionary 테스트 값 조회

- **입력** `string fieldName` — 리플렉션으로 접근할 필드 이름
- **출력** `IDictionary` — 전역 정적 필드에 연결된 사전

### AddTextComponent

Text Component 테스트 대상에 추가

- **입력** `UnityEngine.GameObject parent` — 자식 또는 새 UI를 찾거나 붙일 상위 Transform · `string name` — 대상 객체의 이름 또는 조회 키
- **출력** `object` — 새로 추가한 TextMeshPro UI 컴포넌트

### Find

Find 조건을 검사한다.

- **입력** `string typeName` — 건물이나 리플렉션 대상 형식의 이름
- **출력** `Type` — 이름으로 찾은 어셈블리 타입

### GetMember

Member 테스트 값 조회

- **입력** `object instance` — 검사하거나 리플렉션으로 호출할 테스트 객체 · `string name` — 대상 객체의 이름 또는 조회 키
- **출력** `object` — 지정한 객체나 형식에서 리플렉션으로 읽은 값

### GetProperty

Property 테스트 값 조회

- **입력** `object instance` — 검사하거나 리플렉션으로 호출할 테스트 객체 · `string name` — 대상 객체의 이름 또는 조회 키
- **출력** `object` — 리플렉션으로 읽은 지정 프로퍼티의 값

### SetProperty

Property 테스트 값 설정

- **입력** `object instance` — 검사하거나 리플렉션으로 호출할 테스트 객체 · `string name` — 대상 객체의 이름 또는 조회 키 · `object value` — 검증·변환·할당할 값
- **출력** 없음

### SetField

Field 테스트 값 설정

- **입력** `object instance` — 검사하거나 리플렉션으로 호출할 테스트 객체 · `string name` — 대상 객체의 이름 또는 조회 키 · `object value` — 검증·변환·할당할 값
- **출력** 없음

### Invoke (instance, methodName, arguments)

Invoke 테스트 보조 작업을 처리한다.

- **입력** `object instance` — 검사하거나 리플렉션으로 호출할 테스트 객체 · `string methodName` — 리플렉션으로 찾을 메서드 이름 · `params object[] arguments` — 리플렉션으로 전달할 순서대로 나열한 함수 인수
- **출력** 없음

### ConstructionMandateTests.Invoke (instance, methodName, arguments)

`(T)method.Invoke(instance, arguments)` 값을 반환한다.

- **입력**
  - `T` — 호출자가 지정하는 제네릭 형식
  - `object instance` — 검사하거나 리플렉션으로 호출할 테스트 객체
  - `string methodName` — 리플렉션으로 찾을 메서드 이름
  - `params object[] arguments` — 리플렉션으로 전달할 순서대로 나열한 함수 인수
- **출력** `T` — 리플렉션으로 호출한 메서드의 반환값

### FindMethod

Find Method 조건을 검사한다.

- **입력** `object instance` — 검사하거나 리플렉션으로 호출할 테스트 객체 · `string methodName` — 리플렉션으로 찾을 메서드 이름 · `int argumentCount` — 찾을 오버로드의 매개변수 개수
- **출력** `MethodInfo` — 호출 인수에 맞는 리플렉션 메서드 정보

## ConstructionMandateTests.ProvinceJson

주요 멤버 `provinces`

## ConstructionMandateTests.ProvinceJsonData

주요 멤버 `name`, `buildings`

## ConstructionMandateTests.BuildingJsonData

주요 멤버 `buildingTypeName`, `level`
