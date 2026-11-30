# SaveManager.cs

슬롯 경로·목록, JSON 저장·불러오기, 파일 삭제와 버전 변환을 담당한다.

[대분류](../../../%EC%8A%A4%ED%81%AC%EB%A6%BD%ED%8A%B8%20%EB%8C%80%EB%B6%84%EB%A5%98.md) · [원본 C#](../../../../Assets/Scripts/Manager/SaveManager.cs) · [관련 기능](../../../SaveManager.md)

## 클래스와 형식

[[#SaveManager]] · [[#SaveManager.SaveSummary (구조체)]] · [[#SaveManager.SaveDataFormat]] · [[#SaveManager.UserData]] · [[#SaveManager.AmountData]] · [[#SaveManager.AccountData]] · [[#SaveManager.TransactionData]] · [[#SaveManager.LedgerData]] · [[#SaveManager.NationData]] · [[#SaveManager.BuffData]] · [[#SaveManager.BudgetData]] · [[#SaveManager.ProvinceData]] · [[#SaveManager.PopData]] · [[#SaveManager.BuildingData]] · [[#SaveManager.CompanySlotData]] · [[#SaveManager.SpecialBuildingData]] · [[#SaveManager.EmploymentData]] · [[#SaveManager.ProductData]] · [[#SaveManager.MandateData]] · [[#SaveManager.RegimentData]] · [[#SaveManager.SquadData]] · [[#SaveManager.DiplomacyData]] · [[#SaveManager.BattleData]]

## SaveManager

| 함수 | 접근 |
| --- | --- |
| [[#GetSavePath]] | `public` |
| [[#ListSaveNames]] | `internal` |
| [[#OnSave]] | `public` |
| [[#OnLoad]] | `public` |
| [[#TrySave]] | `public` |
| [[#TryLoad]] | `public` |
| [[#CanLoad]] | `public` |
| [[#TryGetSummary]] | `public` |
| [[#TryDelete]] | `public` |
| [[#DeleteIfPresent]] | `private` |
| [[#Read]] | `private` |
| [[#MigrateVersion1To2]] | `private` |
| [[#MigrateVersion1To2.MigrateMarket]] | 지역 함수 |
| [[#Fail]] | `private` |

### GetSavePath

빈 이름, 앞뒤 공백, 경로 구분자, 잘못된 파일 문자를 거부한다.

- **입력** `string name` — 확장자를 뺀 저장 슬롯 이름. 앞뒤 공백과 경로 구분자를 사용할 수 없다.
- **출력** `string` — Unity 영속 데이터 폴더 안에 있는 슬롯 JSON 파일의 전체 경로

### ListSaveNames

영속 데이터 디렉터리에서 저장 슬롯 이름을 열거한다.

- **입력** 없음
- **출력** `List<string>` — 확장자를 제외한 슬롯 이름 목록

### OnSave

전역에서 선택한 슬롯에 현재 게임을 저장한다.

- **입력** 없음
- **출력** 없음

### OnLoad

선택한 슬롯을 복원하고 연대 마커와 UI를 갱신한다.

- **입력** 없음
- **출력** 없음

### TrySave

직렬화한 JSON을 별도 월드로 복원해 저장 가능 여부를 검사한다. 새 파일을 모두 쓴 뒤 기존 슬롯을 교체하면 직전 파일이 `.bak`에 보관된다.

- **입력** `string name` — 새로 쓰거나 덮어쓸 슬롯의 이름
- **출력** `bool` — 슬롯에 새 파일을 반영했으면 `true`. 실패하면 `false`이며 `LastError`에 이유가 남는다.

### TryLoad

기존 슬롯 JSON을 읽고 버전 변환 및 카탈로그 검증을 거친다. 별도로 구성된 월드가 복원 검증을 통과한 뒤 라이브 참조를 교체한다.

- **입력** `string name` — 게임에 복원할 슬롯의 이름
- **출력** `bool` — 검증한 월드를 현재 게임에 적용했으면 `true`. 읽기나 복원에서 실패하면 `false`.

### CanLoad

슬롯을 열어 JSON·버전 변환·헤더 검증까지 확인한다. 전체 월드를 복원하는 단계는 `TryLoad`에서 실행된다.

- **입력** `string name` — 형식·헤더를 확인할 슬롯의 이름
- **출력** `bool` — 파일 읽기·버전 변환·헤더 검증이 성공하면 `true`.

### TryGetSummary

저장된 플레이어 ID로 사용자와 국가를 찾고, 헤더의 게임 연도를 사용한다.

- **입력** `string name` — 플레이어 국가·연도를 확인할 슬롯의 이름
- **출력** `bool` — 저장된 플레이어와 국가를 찾아 요약했으면 `true`. · `out SaveSummary summary` — 플레이어의 국가 이름·GDP·게임 연도. 실패하면 기본값

### TryDelete

슬롯 본체가 있어야 삭제를 진행한다. 삭제에 성공한 슬롯이 현재 선택된 저장 이름이면 전역 선택도 비운다.

- **입력** `string name` — JSON 본체와 백업을 제거할 슬롯의 이름
- **출력** `bool` — 슬롯 정리를 마치면 `true`. 파일이 없거나 삭제 중 오류가 나면 `false`.

### DeleteIfPresent

파일이 존재할 경우 삭제한다.

- **입력** `string path` — 읽거나 삭제할 파일 시스템 경로
- **출력** 없음

### Read

JSON을 읽고 필요한 버전 변환과 헤더 확인을 적용한다.

- **입력** `string name` — 영속 데이터 폴더에서 읽을 슬롯의 이름
- **출력** `SaveDataFormat` — 읽기·형식 검사·버전 변환을 마친 저장 데이터

### MigrateVersion1To2

요청 수요에는 기존 체결량을 넣고 미충족 수요를 0으로 둔다. 이전 기준 가격을 청산가격으로 복사하고 누락된 건물 투입재를 빈 목록으로 저장한다.

- **입력** `SaveDataFormat data` — 검증·복원할 세션 전체의 저장 DTO
- **출력** 없음

### MigrateVersion1To2.MigrateMarket

버전 1 시장 통계를 요청 수요·미충족 수요·직전 체결가 필드에 옮긴다.

- **입력** `List<ProductData> market` — 저장에서 읽은 상품 상태 DTO 목록
- **출력** 없음

### Fail

오류 메시지를 기록·표시하고 false를 반환한다.

- **입력** `string operation` — 저장 오류 메시지에 표시할 작업 종류 · `Exception exception` — 실패 원인을 제공하는 예외 객체
- **출력** `bool` — 실패를 나타내는 `false`

## SaveManager.SaveSummary (구조체)

저장 슬롯 행에 표시하는 플레이어 국가·GDP·연도.

| 함수 | 접근 |
| --- | --- |
| [[#SaveSummary (생성자)]] | `public` |

### SaveSummary (생성자)

목록에 표시할 국가 이름과 GDP·연도를 보관한다.

- **입력** `string nationName` — 표시하거나 조회할 국가 이름 · `long gdp` — 슬롯 요약에 표시할 국가 GDP · `int year` — 현재 날짜 또는 저장 요약의 연도
- **출력** 생성한 `SaveSummary` 인스턴스

## SaveManager.SaveDataFormat

버전이 지정된 전체 저장 JSON의 루트.

## SaveManager.UserData

사용자 ID와 조종 국가 키.

## SaveManager.AmountData

이름과 정수 수량을 직렬화하는 쌍.

## SaveManager.AccountData

계좌 ID, 연결된 원장 ID와 잔액.

## SaveManager.TransactionData

거래 유형과 계좌 참조, 금액 및 사유.

## SaveManager.LedgerData

화폐량, 국고 계좌, 세율과 거래 이력.

## SaveManager.NationData

국가의 식별·영토·연구·경제·군사·건설 저장 상태.

## SaveManager.BuffData

저장하는 버프의 분류와 크기.

## SaveManager.BudgetData

예산 금액과 물가지수·인플레이션 이력.

## SaveManager.ProvinceData

지역의 소유권, 지형·도로, 주민·건물·시장과 고용 저장 상태.

## SaveManager.PopData

저장하는 민족집단의 종족·문화, 연령대·생활수준.

## SaveManager.BuildingData

일반 건물의 소유자·레벨·투입재와 배정 슬롯.

## SaveManager.CompanySlotData

건설회사 슬롯 번호와 연결 계약 ID.

## SaveManager.SpecialBuildingData

특수 건물의 유형·레벨·인원과 남은 공수.

## SaveManager.EmploymentData

건물과 민족집단 계좌 사이에 저장한 고용 배정.

## SaveManager.ProductData

상품의 가격·수급 통계와 공급자별 재고.

## SaveManager.MandateData

건설 계약의 계좌·대상·공수·자재와 지급 기록.

## SaveManager.RegimentData

연대의 ID, 이름, 위치, 상태와 분대 목록.

## SaveManager.SquadData

병종별 분대 정원과 현재 인원.

## SaveManager.DiplomacyData

외교 관계의 분류와 양측 국가.

## SaveManager.BattleData

전투 지역, 참가 연대와 승리 확률.
