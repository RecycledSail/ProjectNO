# GameManager.cs

게임 세션 초기화와 날짜·배속, 일간·주간·월간·연간 시뮬레이션을 관리한다.

[대분류](../../../%EC%8A%A4%ED%81%AC%EB%A6%BD%ED%8A%B8%20%EB%8C%80%EB%B6%84%EB%A5%98.md) · [원본 C#](../../../../Assets/Scripts/Manager/GameManager.cs) · [관련 기능](../../../%ED%94%84%EB%A1%9C%EC%A0%9D%ED%8A%B8%20%EA%B0%9C%EC%9A%94.md)

## GameManager

| 함수 | 접근 |
| --- | --- |
| [[#IsSupportedGameSpeed]] | `internal` |
| [[#Awake]] | `private` |
| [[#Start]] | `private` |
| [[#Update]] | `private` |
| [[#GetTimeSpeed]] | `public` |
| [[#TogglePause]] | `public` |
| [[#SetGameSpeed]] | `public` |
| [[#StartNewGame]] | `private` |
| [[#AdvanceDay]] | `public` |
| [[#ProcessYearlyEvents]] | `private` |
| [[#ProcessMonthlyEvents]] | `private` |
| [[#GetDaysInMonth]] | `private` |
| [[#IsLeapYear]] | `private` |
| [[#StartDayCycle]] | `private` |
| [[#DayCycleCoroutine]] | `private` |
| [[#ProcessDailyEvents]] | `private` |
| [[#ProcessWeeklyEvents]] | `private` |
| [[#BeginLedgerWeeks]] | `private` |
| [[#BeginProductWeeks]] | `private` |
| [[#EnumerateEconomyLedgers]] | `private` |
| [[#AuditEconomyLedgers]] | `private` |
| [[#InvalidateRoadCache]] | `public` |
| [[#BuildRoadConnectedProvinceCacheForNation]] | `private` |
| [[#TransferProvinceProductionToNationMarket]] | `private` |
| [[#GetCurrentDate]] | `public` |

### IsSupportedGameSpeed

배속이 지원 목록에 있는지 확인한다.

- **입력** `int speed` — 지원 여부를 검사하거나 설정할 게임 배속
- **출력** `bool` — 조건을 충족하면 `true`, 그렇지 않으면 `false`

### Awake

싱글턴과 날짜 UI 이벤트를 초기화한다.

- **입력** 없음
- **출력** 없음

### Start

저장 슬롯이 지정돼 있으면 월드를 복원하고 지도 마커와 날짜 UI를 갱신한다. 새 게임은 선택 국가에 플레이어를 연결한다.

- **입력** 없음
- **출력** 없음

### Update

키보드에서 일시정지와 배속 입력을 처리한다.

- **입력** 없음
- **출력** 없음

### GetTimeSpeed

현재 배속을 읽고 일시정지 상태에서는 0을 반환한다.

- **입력** 없음
- **출력** `int` — 현재 게임 배속. 일시정지 중이면 0

### TogglePause

일시정지를 전환하고 날짜 UI에 알린다.

- **입력** 없음
- **출력** 없음

### SetGameSpeed

지원 배속과 게임 일간격을 설정한다.

- **입력** `int speed` — 지원 여부를 검사하거나 설정할 게임 배속
- **출력** 없음

### StartNewGame

국가·지역·플레이어와 경제·고용 상태를 초기화한다.

- **입력** `string nationCode` — 이번 새 게임에서 플레이할 국가의 카탈로그 키
- **출력** 없음

### AdvanceDay

날짜를 진행하며 월·연간 경계 작업을 호출한다.

- **입력** 없음
- **출력** 없음

### ProcessYearlyEvents

모든 지역의 연령대를 한 해 이동한다.

- **입력** 없음
- **출력** 없음

### ProcessMonthlyEvents

모든 지역의 월간 인구 변화를 반영한다.

- **입력** 없음
- **출력** 없음

### GetDaysInMonth

월과 윤년 여부로 월의 일수를 구한다.

- **입력** `int month` — 일수를 구할 달(1~12) · `int year` — 윤년 판정에 사용할 게임 내 연도
- **출력** `int` — 주어진 달의 일수

### IsLeapYear

그레고리력 윤년 규칙을 검사한다.

- **입력** `int year` — 현재 날짜 또는 저장 요약의 연도
- **출력** `bool` — 조건을 충족하면 `true`, 그렇지 않으면 `false`

### StartDayCycle

시간 진행 코루틴을 시작한다.

- **입력** 없음
- **출력** 없음

### DayCycleCoroutine

일시정지 중에는 날짜를 그대로 두고 재개를 기다린다. 활성 상태에서는 게임 일간격마다 날짜를 늘리고 시뮬레이션·UI 이벤트를 발행한다.

- **입력** 없음
- **출력** `IEnumerator` — Unity가 실행할 날짜 진행 열거자

### ProcessDailyEvents

지역마다 일일 턴을 실행한다.

- **입력** 없음
- **출력** 없음

### ProcessWeeklyEvents

임금 정산에 성공한 지역만 생산·시공 단계에 참여한다. 시장 재고와 주간 통계를 처리한 뒤 GDP·물가 및 정책을 적용한다.

- **입력** 없음
- **출력** 없음

### BeginLedgerWeeks

모든 활성 원장의 주간 통계를 초기화한다.

- **입력** 없음
- **출력** 없음

### BeginProductWeeks

국가·지역 시장의 상품별 주간 통계를 초기화한다.

- **입력** 없음
- **출력** 없음

### EnumerateEconomyLedgers

현재 월드의 경제 원장을 중복 없이 열거한다.

- **입력** 없음
- **출력** `IEnumerable<MoneyLedger>` — 현재 세션에서 사용할 통화 원장 열거

### AuditEconomyLedgers

현재 원장의 기록 통화량과 실제 잔액을 감사한다.

- **입력** 없음
- **출력** 없음

### InvalidateRoadCache

도로 변경 후 국가의 수도 연결 캐시를 무효화한다.

- **입력** `Nation nation` — 도로 상태 변경으로 수도 연결을 다시 계산해야 하는 국가
- **출력** 없음

### BuildRoadConnectedProvinceCacheForNation

수도에서 인접 목록을 따라 탐색하며 자국 지역의 도로를 확인한다. 연결 집합과 각 지역의 `isConnectedToCapital` 상태를 함께 갱신한다.

- **입력** `Nation nation` — 수도·영토·인접 도로를 탐색할 국가
- **출력** 없음

### TransferProvinceProductionToNationMarket

연결 지역의 공급자 재고를 국가 시장으로 옮긴다.

- **입력** `Nation nation` — 연결 지역의 재고를 받아 합산할 국가
- **출력** 없음

### GetCurrentDate

현재 날짜를 연-월-일 문자열로 반환한다.

- **입력** 없음
- **출력** `string` — `YYYY-MM-DD` 형식의 게임 내 날짜
