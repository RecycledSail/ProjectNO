# ReflectionTestHelpers.cs

리플렉션으로 게임 어셈블리의 형식과 멤버를 테스트에 연결한다.

[대분류](../../../%EC%8A%A4%ED%81%AC%EB%A6%BD%ED%8A%B8%20%EB%8C%80%EB%B6%84%EB%A5%98.md) · [원본 C#](../../../../Assets/Tests/EditMode/ReflectionTestHelpers.cs) · [관련 기능](../../../EditMode%20%ED%85%8C%EC%8A%A4%ED%8A%B8%20%C2%B7%20%EA%B1%B4%EC%84%A4%EA%B3%BC%20%EC%A0%80%EC%9E%A5.md)

## 클래스와 형식

[[#ReflectionTestHelpers]] · [[#TestEconomyFactory]]

## ReflectionTestHelpers

| 함수 | 접근 |
| --- | --- |
| [[#Find]] | `public` |
| [[#New]] | `public` |
| [[#Get]] | `public` |
| [[#Set]] | `public` |
| [[#SetWorkersBeforeEmployment]] | `public` |
| [[#Call]] | `public` |

### Find

Find 조건을 검사한다.

- **입력** `string name` — 대상 객체의 이름 또는 조회 키
- **출력** `Type` — 이름으로 찾은 어셈블리 타입

### New

`Activator.CreateInstance(Find(name), args)` 값을 반환한다.

- **입력** `string name` — 대상 객체의 이름 또는 조회 키 · `params object[] args` — 리플렉션으로 전달할 순서대로 나열한 함수 인수
- **출력** `object` — 지정한 형식과 생성자 인수로 생성한 테스트 객체

### Get

Get 조건을 검사한다.

- **입력** `object instance` — 검사하거나 리플렉션으로 호출할 테스트 객체 · `string name` — 대상 객체의 이름 또는 조회 키
- **출력** `object` — 지정한 객체나 형식에서 리플렉션으로 읽은 값

### Set

Set 조건을 검사한다.

- **입력** `object instance` — 검사하거나 리플렉션으로 호출할 테스트 객체 · `string name` — 대상 객체의 이름 또는 조회 키 · `object value` — 검증·변환·할당할 값
- **출력** 없음

### SetWorkersBeforeEmployment

Workers Before Employment 테스트 값 설정

- **입력** `object building` — 처리 대상 지역 건물 · `long workers` — 건물에 초기 설정하거나 검증할 노동자 수
- **출력** 없음

### Call

지정한 인스턴스 메서드를 리플렉션으로 호출한다.

- **입력**
  - `T` — 호출자가 지정하는 제네릭 형식
  - `object instance` — 검사하거나 리플렉션으로 호출할 테스트 객체
  - `string name` — 대상 객체의 이름 또는 조회 키
  - `params object[] args` — 리플렉션으로 전달할 순서대로 나열한 함수 인수
- **출력** `T` — 리플렉션으로 호출한 메서드의 반환값

## TestEconomyFactory

| 함수 | 접근 |
| --- | --- |
| [[#NewNation]] | `public` |
| [[#NewProvince]] | `public` |
| [[#AddPop]] | `public` |
| [[#AddBuilding]] | `public` |
| [[#GetOnlyBuilding]] | `public` |
| [[#ListOf]] | `public` |

### NewNation

Nation 테스트 인스턴스 생성

- **입력** `string name` — 대상 객체의 이름 또는 조회 키 · `long openingBalance` — 처음 등록할 계좌의 잔액
- **출력** `object` — 이름과 초기 조건으로 만든 테스트 국가

### NewProvince

Province 테스트 인스턴스 생성

- **입력** `int id` — 객체를 식별하는 정수 또는 문자열 · `string name` — 대상 객체의 이름 또는 조회 키
- **출력** `object` — 기본 지형과 식별자로 만든 테스트 지역

### AddPop

Pop 테스트 대상에 추가

- **입력** `object province` — 처리·표시할 지역 참조 또는 이름 · `long property` — 조회할 프로퍼티명 또는 시작 보유 자산 · `double livingStandard` — 테스트 집단에 설정할 초기 생활수준
- **출력** `object` — 지역에 추가한 테스트 민족집단

### AddBuilding

Building 테스트 대상에 추가

- **입력**
  - `object province` — 처리·표시할 지역 참조 또는 이름
  - `string typeName` — 건물이나 리플렉션 대상 형식의 이름
  - `int level` — 건물이 시작할 레벨
  - `long initialCapital` — 테스트 건물 또는 레시피의 초기 운영자금
- **출력** `object` — 테스트 지역에 추가한 건물

### GetOnlyBuilding

Only Building 테스트 값 조회

- **입력** `object province` — 처리·표시할 지역 참조 또는 이름
- **출력** `object` — 테스트 지역에 있는 단일 건물

### ListOf

실행 중 확인한 타입의 제네릭 목록을 구성한다.

- **입력** `string runtimeType` — 리플렉션으로 조회할 런타임 형식 이름 · `params object[] values` — 합산·변환·적용할 값들의 목록
- **출력** `object` — 런타임에서 지정한 요소 형식의 테스트 목록
