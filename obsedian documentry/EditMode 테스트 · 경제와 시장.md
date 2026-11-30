# EditMode 테스트 · 경제와 시장

[[EditMode 테스트]]

## 스크립트 개요

| 스크립트 | 역할 |
| --- | --- |
| [BuildingInputInventoryTests.cs](../Assets/Tests/EditMode/BuildingInputInventoryTests.cs) | 일반 건물의 투입재 수령·차감과 재고 복원 |
| [BuildingProductionEconomyTests.cs](../Assets/Tests/EditMode/BuildingProductionEconomyTests.cs) | 노동·재고 한도에 따른 건물 생산 |
| [EconomicConsumptionTests.cs](../Assets/Tests/EditMode/EconomicConsumptionTests.cs) | 주민 상품 소비와 구매 정산 |
| [EconomicInitializationTests.cs](../Assets/Tests/EditMode/EconomicInitializationTests.cs) | 새 게임 초기 원장·잔액과 운영자금 |
| [FactoryMarketOrderTests.cs](../Assets/Tests/EditMode/FactoryMarketOrderTests.cs) | 공장 투입재 주문과 수령 |
| [GovernmentBudgetLedgerTests.cs](../Assets/Tests/EditMode/GovernmentBudgetLedgerTests.cs) | 화폐 발행과 정부 예산 지급 |
| [MarketAccessTests.cs](../Assets/Tests/EditMode/MarketAccessTests.cs) | 수도 연결 여부와 원장별 시장 접근 |
| [MarketBatchPurchaseTests.cs](../Assets/Tests/EditMode/MarketBatchPurchaseTests.cs) | 다수 구매자·상품의 배치 정산과 원자성 |
| [MarketClearingPerformanceTests.cs](../Assets/Tests/EditMode/MarketClearingPerformanceTests.cs) | 실제 공장 5,000곳의 주문 수집·청산·정산 측정 |
| [MarketClearingTests.cs](../Assets/Tests/EditMode/MarketClearingTests.cs) | 단일가격 청산과 경계 주문 배분·정산 |
| [MarketInventoryTests.cs](../Assets/Tests/EditMode/MarketInventoryTests.cs) | 공급자별 시장 재고와 판매 비례 배분 |
| [MarketLongRunTests.cs](../Assets/Tests/EditMode/MarketLongRunTests.cs) | 52주 시장 시뮬레이션의 결정성과 불변 조건 |
| [MarketMacroStatisticsTests.cs](../Assets/Tests/EditMode/MarketMacroStatisticsTests.cs) | 청산 관측가격과 GDP·물가지수 |
| [MarketPriceTests.cs](../Assets/Tests/EditMode/MarketPriceTests.cs) | 가격 상한과 주간 가격 압력 |
| [MarketSettlementTests.cs](../Assets/Tests/EditMode/MarketSettlementTests.cs) | 직접 구매의 재고·대금·판매세 정산 |
| [MoneyConservationIntegrationTests.cs](../Assets/Tests/EditMode/MoneyConservationIntegrationTests.cs) | 경제 전반의 통화량 보존 |
| [MoneyLedgerTests.cs](../Assets/Tests/EditMode/MoneyLedgerTests.cs) | 원장 등록, 이체, 발행·소각의 불변 조건 |
| [NeutralProvinceLedgerTests.cs](../Assets/Tests/EditMode/NeutralProvinceLedgerTests.cs) | 중립 지역 원장과 국가 편입 |
| [PopulationMarketOrderTests.cs](../Assets/Tests/EditMode/PopulationMarketOrderTests.cs) | 민족집단 식량 주문, 예산과 수령 |
| [ProportionalAllocatorTests.cs](../Assets/Tests/EditMode/ProportionalAllocatorTests.cs) | 정수 비례 배분과 나머지 순서 |
| [WeeklyMarketSimulationTests.cs](../Assets/Tests/EditMode/WeeklyMarketSimulationTests.cs) | 주간 시장의 통합 주문과 실패 격리 |

## 함수 표

| 스크립트 | 함수 목록 | 선언 수 |
| --- | --- | ---: |
| `BuildingInputInventoryTests` | [[#BuildingInputInventoryTests]] | 10 |
| `BuildingProductionEconomyTests` | [[#BuildingProductionEconomyTests]] | 21 |
| `EconomicConsumptionTests` | [[#EconomicConsumptionTests]] | 16 |
| `EconomicInitializationTests` | [[#EconomicInitializationTests]] | 29 |
| `FactoryMarketOrderTests` | [[#FactoryMarketOrderTests]] | 21 |
| `GovernmentBudgetLedgerTests` | [[#GovernmentBudgetLedgerTests]] | 19 |
| `MarketAccessTests` | [[#MarketAccessTests]] | 12 |
| `MarketBatchPurchaseTests` | [[#MarketBatchPurchaseTests]] | 43 |
| `MarketClearingPerformanceTests` | [[#MarketClearingPerformanceTests]] | 13 |
| `MarketClearingTests` | [[#MarketClearingTests]] | 41 |
| `MarketInventoryTests` | [[#MarketInventoryTests]] | 16 |
| `MarketLongRunTests` | [[#MarketLongRunTests]] | 37 |
| `MarketMacroStatisticsTests` | [[#MarketMacroStatisticsTests]] | 6 |
| `MarketPriceTests` | [[#MarketPriceTests]] | 23 |
| `MarketSettlementTests` | [[#MarketSettlementTests]] | 36 |
| `MoneyConservationIntegrationTests` | [[#MoneyConservationIntegrationTests]] | 32 |
| `MoneyLedgerTests` | [[#MoneyLedgerTests]] | 6 |
| `NeutralProvinceLedgerTests` | [[#NeutralProvinceLedgerTests]] | 22 |
| `PopulationMarketOrderTests` | [[#PopulationMarketOrderTests]] | 26 |
| `ProportionalAllocatorTests` | [[#ProportionalAllocatorTests]] | 2 |
| `WeeklyMarketSimulationTests` | [[#WeeklyMarketSimulationTests]] | 41 |

## 함수별 개요

입력은 선언된 매개변수다. `out`은 출력에, `ref`는 양쪽에 표시한다. `—`는 해당 항목이 없음을 뜻한다.

### BuildingInputInventoryTests

| 함수 | 개요 | 입력 | 출력 |
| --- | --- | --- | --- |
| `PreparedInputReceipt_CommitsAllInputsOnlyAfterPreparation` | Commits All Inputs Only After Preparation | — | NUnit 판정 |
| `PreparedInputReceipt_LatestPreparationOwnsVersionAndCommitNeverThrows` | Latest Preparation Owns Version And Commit Never Throws | — | NUnit 판정 |
| `PreparedInputReceipt_OverflowFailsWithoutMutation` | Overflow Fails Without Mutation | — | NUnit 판정 |
| `RestoreInputInventory_RejectsInvalidEntriesWithoutPartialMutation` | Rejects Invalid Entries Without Partial Mutation | `string invalid` | NUnit 판정 |
| `RestoreInputInventory_KeepsOnlyPositiveQuantitiesAndInvalidatesPreparedReceipt` | Keeps Only Positive Quantities And Invalidates Prepared Receipt | — | NUnit 판정 |
| `CreateBuilding` | Building 테스트 데이터 구성 | — | `object` |
| `TryPrepare` | Prepare 테스트에서 해당 작업을 호출 | `object building`, `IReadOnlyDictionary<string, long> quantities` | `bool`, `out object receipt` |
| `Commit` | Commit 테스트 보조 작업을 처리한다. | `object receipt` | — |
| `Restore` | Restore 조건을 검사한다. | `object building`, `IReadOnlyDictionary<string, long> quantities` | — |
| `Inventory` | Inventory 테스트 보조 작업을 처리한다. | `object building` | `Dictionary<string, long>` |

### BuildingProductionEconomyTests

| 함수 | 개요 | 입력 | 출력 |
| --- | --- | --- | --- |
| `BuildingProductionEconomyTests.RemoveTestRecipe` | Test Recipe 테스트 상태에서 제거 | — | — |
| `BuildingProductionEconomyTests.ProduceGoodsWeekly_WithMarketStockButEmptyInputInventoryProducesNothingAndChangesNoSettlementState` | With Market Stock But Empty Input Inventory Produces Nothing And Changes No Settlement State | — | NUnit 판정 |
| `BuildingProductionEconomyTests.ProduceGoodsWeekly_WithMissingComplementaryStoredInputLeavesAllInputsAndOutputUnchanged` | With Missing Complementary Stored Input Leaves All Inputs And Output Unchanged | — | NUnit 판정 |
| `BuildingProductionEconomyTests.ProduceGoodsWeekly_ConsumesCompleteStoredRecipeAndLeavesRemainders` | Consumes Complete Stored Recipe And Leaves Remainders | — | NUnit 판정 |
| `BuildingProductionEconomyTests.ProduceGoodsWeekly_WithUnrepresentableOutputQuantityPreservesStoredInputs` | With Unrepresentable Output Quantity Preserves Stored Inputs | — | NUnit 판정 |
| `BuildingProductionEconomyTests.ProduceGoodsWeekly_WithZeroInputsRetainsContinuousProduction` | With Zero Inputs Retains Continuous Production | — | NUnit 판정 |
| `BuildingProductionEconomyTests.ProduceGoodsWeekly_InputRecipeUsesExactIntegerLaborCapacityAtLongBoundary` | Input Recipe Uses Exact Integer Labor Capacity At Long Boundary | — | NUnit 판정 |
| `BuildingProductionEconomyTests.CreateContext` | Context 테스트 데이터 구성 | `Dictionary<string, int> requiredItems`, `Dictionary<string, int> producedItems`, `long initialCapital = 10L`, `long currentWorkers = 2L`, `long workerNeeded = 1L` | `ProductionContext` |
| `BuildingProductionEconomyTests.AddSeller` | Seller 테스트 대상에 추가 | `ProductionContext context`, `string id` | `object` |
| `BuildingProductionEconomyTests.RestoreInputs` | Inputs 테스트와 공유한 값 복원 | `object building`, `IReadOnlyDictionary<string, long> quantities` | — |
| `BuildingProductionEconomyTests.InputQuantities` | Input Quantities 테스트 보조 작업을 처리한다. | `object building` | `Dictionary<string, long>` |
| `BuildingProductionEconomyTests.AddProduct` | Product 테스트 대상에 추가 | `ProductionContext context`, `string name`, `int price`, `object supplier`, `int quantity` | `object` |
| `BuildingProductionEconomyTests.Products` | Products 테스트 보조 작업을 처리한다. | `ProductionContext context` | `IDictionary` |
| `BuildingProductionEconomyTests.LotQuantities` | Lot Quantities 테스트 보조 작업을 처리한다. | `object product` | `Dictionary<string, int>` |
| `BuildingProductionEconomyTests.AccountId` | 계좌의 식별자를 읽는다. | `object owner` | `string` |
| `BuildingProductionEconomyTests.Balance` | 계좌의 잔액을 읽는다. | `object owner` | `long` |
| `BuildingProductionEconomyTests.TransactionCount` | 원장의 거래 기록 개수를 읽는다. | `object ledger` | `int` |
| `BuildingProductionEconomyTests.GetInt` | Int 테스트 값 조회 | `object instance`, `string member` | `int` |
| `BuildingProductionEconomyTests.GetLong` | Long 테스트 값 조회 | `object instance`, `string member` | `long` |
| `BuildingProductionEconomyTests.Call` | 지정한 인스턴스 메서드를 리플렉션으로 호출한다. | `object instance`, `string method`, `params object[] arguments` | `object` |
| `ProductionContext` | 비교나 실행에 쓸 테스트 데이터를 초기화한다. | `object nation`, `object province`, `object market`, `object building`, `object ledger` | `ProductionContext` 인스턴스 |

### EconomicConsumptionTests

| 함수 | 개요 | 입력 | 출력 |
| --- | --- | --- | --- |
| `EconomicConsumptionTests.ConsumeFoodsWeekly_NationMarketChargesEachPopulationWithoutPoolingWealth` | Nation Market Charges Each Population Without Pooling Wealth | — | NUnit 판정 |
| `EconomicConsumptionTests.ConsumeFoodsWeekly_NoAvailableFoodChangesLivingStandardButNotMoney` | No Available Food Changes Living Standard But Not Money | — | NUnit 판정 |
| `EconomicConsumptionTests.ConsumeGoodsWeekly_ProvinceMarketSettlesIndividualPurchases` | Province Market Settles Individual Purchases | — | NUnit 판정 |
| `EconomicConsumptionTests.WithCategory` | `categories[category]`을 갱신한다. | `string category`, `string product`, `Action test` | — |
| `EconomicConsumptionTests.CreateNationalContext` | National Context 테스트 데이터 구성 | `string product` | `ConsumptionContext` |
| `EconomicConsumptionTests.AddPopulation` | Population 테스트 대상에 추가 | `object province`, `string cultureName`, `int count`, `long balance`, `double livingStandard` | `object` |
| `EconomicConsumptionTests.Initialize` | `context.Ledger` · `context.Treasury`을 갱신한다. | `ConsumptionContext context`, `params object[] populations` | — |
| `EconomicConsumptionTests.AddSeller` | Seller 테스트 대상에 추가 | `ConsumptionContext context`, `string id` | `object` |
| `EconomicConsumptionTests.AddProduct` | Product 테스트 대상에 추가 | `object market`, `string name`, `object seller`, `int quantity` | `object` |
| `EconomicConsumptionTests.ConsumeFoods` | `InvokeEngine("ConsumeFoodsWeekly", province, connectedToCapital)` 값을 반환한다. | `object province`, `bool connectedToCapital` | — |
| `EconomicConsumptionTests.ConsumeGoods` | Consume Goods 테스트 보조 작업을 처리한다. | `object province`, `string category`, `bool connectedToCapital` | — |
| `EconomicConsumptionTests.InvokeEngine` | Engine 리플렉션으로 메서드 호출 | `string method`, `params object[] arguments` | — |
| `EconomicConsumptionTests.Balance` | 계좌의 잔액을 읽는다. | `object populationOrAccount` | `long` |
| `EconomicConsumptionTests.GetInt` | Int 테스트 값 조회 | `object instance`, `string member` | `int` |
| `EconomicConsumptionTests.GetLong` | Long 테스트 값 조회 | `object instance`, `string member` | `long` |
| `ConsumptionContext` | 비교나 실행에 쓸 테스트 데이터를 초기화한다. | `object nation`, `object province`, `object provinceMarket` | `ConsumptionContext` 인스턴스 |

### EconomicInitializationTests

| 함수 | 개요 | 입력 | 출력 |
| --- | --- | --- | --- |
| `ResourcePopulationValues_AreNonnegativeWithPositiveLivingStandards` | Are Nonnegative With Positive Living Standards | — | NUnit 판정 |
| `ResourceNationBalances_AreNonnegative` | Are Nonnegative | — | NUnit 판정 |
| `ResourceRecipeCapital_IsPositive` | Is Positive | — | NUnit 판정 |
| `ResourceEconomicValues_MatchTheAuthoredUnequalBalancesExactly` | Match The Authored Unequal Balances Exactly | — | NUnit 판정 |
| `ResourceProvinceTreasuries_AreZeroForOwnedAndExactForNeutralProvinces` | Are Zero For Owned And Exact For Neutral Provinces | — | NUnit 판정 |
| `LoadNations_NegativeInitialBalanceNamesRecordAndFieldBeforeCreatingAnyAccount` | Negative Initial Balance Names Record And Field Before Creating Any Account | — | NUnit 판정 |
| `LoadProvinces_NegativePopulationPropertyNamesRecordAndFieldBeforeCreatingAnyAccount` | Negative Population Property Names Record And Field Before Creating Any Account | — | NUnit 판정 |
| `LoadProvinces_MissingLivingStandardNamesRecordAndFieldBeforeCreatingAnyAccount` | Missing Living Standard Names Record And Field Before Creating Any Account | — | NUnit 판정 |
| `LoadBuildingRecipes_MissingInitialCapitalNamesRecordAndFieldBeforeRegistration` | Missing Initial Capital Names Record And Field Before Registration | — | NUnit 판정 |
| `Initialize_CapitalizesStartingBuildingWithoutChangingSupply` | Capitalizes Starting Building Without Changing Supply | — | NUnit 판정 |
| `Initialize_NationalStartingBuildingIsOwnedByItsNation` | National Starting Building Is Owned By Its Nation | — | NUnit 판정 |
| `Initialize_NeutralStartingBuildingHasNoOwner` | Neutral Starting Building Has No Owner | — | NUnit 판정 |
| `Initialize_ThrowsWhenNationTreasuryCannotFundStartingBuildings` | Throws When Nation Treasury Cannot Fund Starting Buildings | — | NUnit 판정 |
| `Initialize_CreatesAuditableNeutralProvinceLedger` | Creates Auditable Neutral Province Ledger | — | NUnit 판정 |
| `Initialize_RegistersLevelZeroBuildingWithoutCapitalizingIt` | Registers Level Zero Building Without Capitalizing It | — | NUnit 판정 |
| `Initialize_MissingLateRecipeLeavesNationalActorsRetryable` | Missing Late Recipe Leaves National Actors Retryable | — | NUnit 판정 |
| `Initialize_InsufficientAggregateFundsLeavesNationalActorsRetryable` | Insufficient Aggregate Funds Leaves National Actors Retryable | — | NUnit 판정 |
| `Initialize_OverflowingCapitalLeavesNationalActorsRetryable` | Overflowing Capital Leaves National Actors Retryable | — | NUnit 판정 |
| `Initialize_NonfiniteLivingStandardNamesActorAndLeavesEconomyRetryable` | Nonfinite Living Standard Names Actor And Leaves Economy Retryable | — | NUnit 판정 |
| `Initialize_OwnedProvinceNonzeroLocalTreasuryNamesFieldAndLeavesEconomyRetryable` | Owned Province Nonzero Local Treasury Names Field And Leaves Economy Retryable | — | NUnit 판정 |
| `Initialize_NeutralProvinceInsufficientCapitalLeavesEconomyRetryable` | Neutral Province Insufficient Capital Leaves Economy Retryable | — | NUnit 판정 |
| `Initialize_ProvinceOwnedByExcludedNationNamesMissingAuthorityAndLeavesActorsRetryable` | Province Owned By Excluded Nation Names Missing Authority And Leaves Actors Retryable | — | NUnit 판정 |
| `Initialize` | Initialize 테스트 보조 작업을 처리한다. | `object nation`, `object province` | — |
| `AssertInitializationFails` | Initialization Fails 기대 조건 검사 | `object nation`, `object province` | `InvalidOperationException` |
| `Recipes` | Recipes 테스트 보조 작업을 처리한다. | — | `IDictionary` |
| `AssertUninitialized` | Uninitialized 기대 조건 검사 | `object nation`, `object province`, `object pop`, `long nationBalance`, `long populationProperty` | — |
| `ReadResource<T>` | Resource 테스트 값 조회 | `string name` | `T` |
| `AssertLoaderRejects` | Loader Rejects 기대 조건 검사 | `string methodName`, `string wrapperTypeName`, `string json` | `InvalidOperationException` |
| `RuntimeDictionary` | Runtime Dictionary 테스트 보조 작업을 처리한다. | `string fieldName` | `IDictionary` |

### FactoryMarketOrderTests

| 함수 | 개요 | 입력 | 출력 |
| --- | --- | --- | --- |
| `FactoryMarketOrderTests.RemoveTestRecipes` | Test Recipes 테스트 상태에서 제거 | — | — |
| `FactoryMarketOrderTests.Collect_ConfiguredTenPercentCapLimitsBidAndReservation` | Configured Ten Percent Cap Limits Bid And Reservation | — | NUnit 판정 |
| `FactoryMarketOrderTests.Collect_MultiInputFactoryRequestsOnlyNextWeekShortfall` | Multi Input Factory Requests Only Next Week Shortfall | — | NUnit 판정 |
| `FactoryMarketOrderTests.Collect_SplitsSharedBudgetByShortfallReferenceCostAndRetainsRemainder` | Splits Shared Budget By Shortfall Reference Cost And Retains Remainder | — | NUnit 판정 |
| `FactoryMarketOrderTests.Collect_ExcludesUnpaidOrIneligibleBuildings` | Excludes Unpaid Or Ineligible Buildings | `bool payrollPaid`, `long workers`, `bool hasInputs`, `bool constructionCompany` | NUnit 판정 |
| `FactoryMarketOrderTests.Recipient_AggregatesPartialFillsAndZeroFillsAreNoOps` | Aggregates Partial Fills And Zero Fills Are No Ops | — | NUnit 판정 |
| `FactoryMarketOrderTests.Recipient_ZeroFillPreflightSupersedesAnEarlierReceiptWithoutChangingInventory` | Zero Fill Preflight Supersedes An Earlier Receipt Without Changing Inventory | — | NUnit 판정 |
| `FactoryMarketOrderTests.Recipient_RejectsForeignAndUnemittedOrdersWithoutPreparingInput` | Rejects Foreign And Unemitted Orders Without Preparing Input | — | NUnit 판정 |
| `FactoryMarketOrderTests.Collect_DuplicateEligibleBuildingLeavesBudgetsAndBuildingsUnchanged` | Duplicate Eligible Building Leaves Budgets And Buildings Unchanged | — | NUnit 판정 |
| `FactoryMarketOrderTests.Collect` | Collect 조건을 검사한다. | `Context context`, `bool payrollPaid`, `object settings = null` | `IReadOnlyList<object>` |
| `FactoryMarketOrderTests.TryPrepare` | Prepare 테스트에서 해당 작업을 호출 | `object recipient`, `object fills` | `bool`, `out object receipt` |
| `FactoryMarketOrderTests.Commit` | Commit 테스트 보조 작업을 처리한다. | `object receipt` | — |
| `FactoryMarketOrderTests.RestoreInputs` | Inputs 테스트와 공유한 값 복원 | `object building`, `IReadOnlyDictionary<string, long> quantities` | — |
| `FactoryMarketOrderTests.InputQuantities` | Input Quantities 테스트 보조 작업을 처리한다. | `object building` | `Dictionary<string, long>` |
| `FactoryMarketOrderTests.Get` | `ReflectionTestHelpers.Get(instance, member)` 값을 반환한다. | `object instance`, `string member` | `object` |
| `FactoryMarketOrderTests.Set` | `ReflectionTestHelpers.Set(instance, member, value)` 값을 반환한다. | `object instance`, `string member`, `object value` | — |
| `Context` | 비교나 실행에 쓸 테스트 데이터를 초기화한다. | `long initialCapital`, `IList recipeNames` | `Context` 인스턴스 |
| `Context.AddFactory` | Factory 테스트 대상에 추가 | `string suffix`, `long workers`, `long workerNeeded`, `Dictionary<string, int> inputs`, `bool constructionCompany = false` | `object` |
| `Context.AddProduct` | Product 테스트 대상에 추가 | `string name`, `int price` | `object` |
| `Context.DuplicateParticipant` | Duplicate Participant 테스트 보조 작업을 처리한다. | `object building` | — |
| `Context.Initialize` | Initialize 조건을 검사한다. | — | — |

### GovernmentBudgetLedgerTests

| 함수 | 개요 | 입력 | 출력 |
| --- | --- | --- | --- |
| `GovernmentBudgetLedgerTests.RemoveTestRecipe` | Test Recipe 테스트 상태에서 제거 | — | — |
| `GovernmentBudgetLedgerTests.PrintMoney_MintsOnceAndDistributesOnlyTheIssuedAmount` | Mints Once And Distributes Only The Issued Amount | — | NUnit 판정 |
| `GovernmentBudgetLedgerTests.Budget_GdpChangesDoNotCreateTaxMoney` | Gdp Changes Do Not Create Tax Money | — | NUnit 판정 |
| `GovernmentBudgetLedgerTests.Budget_ViewsLedgerAndForwardsSalesTaxBasisPoints` | Views Ledger And Forwards Sales Tax Basis Points | — | NUnit 판정 |
| `GovernmentBudgetLedgerTests.BeginWeek_ResetsOnlyTheBudgetWeeklyTaxView` | Resets Only The Budget Weekly Tax View | — | NUnit 판정 |
| `GovernmentBudgetLedgerTests.PrintMoney_WithOverflowingPolicyChangesNothingAndKeepsPolicyPending` | With Overflowing Policy Changes Nothing And Keeps Policy Pending | — | NUnit 판정 |
| `GovernmentBudgetLedgerTests.PrintMoney_KeepsResearchAndUnfundedRecipientChannelsInTreasury` | Keeps Research And Unfunded Recipient Channels In Treasury | — | NUnit 판정 |
| `GovernmentBudgetLedgerTests.PrintMoney_AppliesLivingStandardOnlyToFundedRealEstateRecipients` | Applies Living Standard Only To Funded Real Estate Recipients | — | NUnit 판정 |
| `GovernmentBudgetLedgerTests.PrintMoney_LaterIndustryOverflowLeavesTheCompletePolicyUnchanged` | Later Industry Overflow Leaves The Complete Policy Unchanged | — | NUnit 판정 |
| `GovernmentBudgetLedgerTests.PrintMoney_DuplicatePopulationAccountIdsLeaveTheCompletePolicyUnchanged` | Duplicate Population Account Ids Leave The Complete Policy Unchanged | — | NUnit 판정 |
| `GovernmentBudgetLedgerTests.MoneyAccount_HasNoLoadingBalanceReplacementBypass` | Has No Loading Balance Replacement Bypass | — | NUnit 판정 |
| `GovernmentBudgetLedgerTests.CreateContext` | Context 테스트 데이터 구성 | — | `PolicyContext` |
| `GovernmentBudgetLedgerTests.Initialize` | Initialize 테스트 보조 작업을 처리한다. | `object nation`, `object province` | — |
| `GovernmentBudgetLedgerTests.BuildingByType` | `buildings[key]` 값을 반환한다. | `object province`, `string typeName` | `object` |
| `GovernmentBudgetLedgerTests.Transactions` | Transactions 테스트 보조 작업을 처리한다. | `object ledger` | `List<object>` |
| `GovernmentBudgetLedgerTests.Balance` | 계좌의 잔액을 읽는다. | `object owner` | `long` |
| `GovernmentBudgetLedgerTests.GetLong` | Long 테스트 값 조회 | `object instance`, `string member` | `long` |
| `GovernmentBudgetLedgerTests.Call` | 지정한 인스턴스 메서드를 리플렉션으로 호출한다. | `object instance`, `string method`, `params object[] arguments` | `object` |
| `PolicyContext` | 비교나 실행에 쓸 테스트 데이터를 초기화한다. | `object nation`, `object population`, `object building` | `PolicyContext` 인스턴스 |

### MarketAccessTests

| 함수 | 개요 | 입력 | 출력 |
| --- | --- | --- | --- |
| `TryResolve_ConnectedProvinceUsesNationMarketAndActiveLedger` | Connected Province Uses Nation Market And Active Ledger | — | NUnit 판정 |
| `TryResolve_IsolatedProvinceUsesLocalMarket` | Isolated Province Uses Local Market | — | NUnit 판정 |
| `TryResolve_NeutralProvinceUsesLocalMarket` | Neutral Province Uses Local Market | — | NUnit 판정 |
| `TryResolve_NullProvinceFails` | Null Province Fails | — | NUnit 판정 |
| `TryResolve_ProvinceWithoutMarketFails` | Province Without Market Fails | — | NUnit 판정 |
| `TryResolve_ProvinceWithoutActiveLedgerFails` | Province Without Active Ledger Fails | — | NUnit 판정 |
| `TryResolve_ConnectedProvinceWithoutNationFails` | Connected Province Without Nation Fails | — | NUnit 판정 |
| `TryResolve_ConnectedProvinceWithoutNationMarketFails` | Connected Province Without Nation Market Fails | — | NUnit 판정 |
| `NewNation` | Nation 테스트 인스턴스 생성 | `string name` | `object` |
| `InitializeProvince` | Initialize Province 조건을 검사한다. | `string name`, `object nation = null` | `object` |
| `AsDictionary` | `(IDictionary)dictionary` 값을 반환한다. | `object dictionary` | `IDictionary` |
| `TryResolve` | Resolve 테스트에서 해당 작업을 호출 | `object province` | `bool`, `out object context` |

### MarketBatchPurchaseTests

| 함수 | 개요 | 입력 | 출력 |
| --- | --- | --- | --- |
| `MarketBatchPurchaseTests.EmptyBatch_DoesNotSucceed` | Does Not Succeed | — | NUnit 판정 |
| `MarketBatchPurchaseTests.MarketBuyerRequest_BlankRequestIdIsRejected` | Blank Request Id Is Rejected | — | NUnit 판정 |
| `MarketBatchPurchaseTests.MarketBuyerRequest_MissingBuyerIsRejected` | Missing Buyer Is Rejected | — | NUnit 판정 |
| `MarketBatchPurchaseTests.MarketBuyerRequest_MissingProductIsRejected` | Missing Product Is Rejected | — | NUnit 판정 |
| `MarketBatchPurchaseTests.MarketBuyerRequest_NonPositiveQuantityIsRejected` | Non Positive Quantity Is Rejected | `int quantity` | NUnit 판정 |
| `MarketBatchPurchaseTests.TryPurchaseBatch_TwoBuyersPurchaseOneProductAtomically` | Two Buyers Purchase One Product Atomically | — | NUnit 판정 |
| `MarketBatchPurchaseTests.TryPurchaseBatch_WhenSecondBuyerCannotAffordRequestChangesNothing` | When Second Buyer Cannot Afford Request Changes Nothing | — | NUnit 판정 |
| `MarketBatchPurchaseTests.TryPurchaseBatch_UsesProductTotalWhenCalculatingTax` | Uses Product Total When Calculating Tax | — | NUnit 판정 |
| `MarketBatchPurchaseTests.TryPurchaseBatch_UsesUniformExplicitPriceForBuyerSellerAndTax` | Uses Uniform Explicit Price For Buyer Seller And Tax | — | NUnit 판정 |
| `MarketBatchPurchaseTests.TryPurchaseBatch_MixedPricesForOneProductChangeNothing` | Mixed Prices For One Product Change Nothing | — | NUnit 판정 |
| `MarketBatchPurchaseTests.TryPurchaseBatch_WhenSupplierBelongsToAnotherLedgerChangesNothing` | When Supplier Belongs To Another Ledger Changes Nothing | — | NUnit 판정 |
| `MarketBatchPurchaseTests.TryPurchaseBatch_WhenBuyerBelongsToAnotherLedgerChangesNothing` | When Buyer Belongs To Another Ledger Changes Nothing | — | NUnit 판정 |
| `MarketBatchPurchaseTests.TryPurchaseBatch_DuplicateRequestIdChangesNothing` | Duplicate Request Id Changes Nothing | — | NUnit 판정 |
| `MarketBatchPurchaseTests.TryPurchaseBatch_CombinedRequestsExceedingStockChangeNothing` | Combined Requests Exceeding Stock Change Nothing | — | NUnit 판정 |
| `MarketBatchPurchaseTests.TryPurchaseBatch_OneBuyerCannotSplitUnaffordableTotalAcrossRequests` | One Buyer Cannot Split Unaffordable Total Across Requests | — | NUnit 판정 |
| `MarketBatchPurchaseTests.TryPurchaseBatch_SaleIncomeDoesNotIncreaseBuyerAffordability` | Sale Income Does Not Increase Buyer Affordability | — | NUnit 판정 |
| `MarketBatchPurchaseTests.TryPurchaseBatch_WhenLastDemandWouldOverflowChangesNothing` | When Last Demand Would Overflow Changes Nothing | — | NUnit 판정 |
| `MarketBatchPurchaseTests.TryPurchaseBatch_WhenTaxCalculationOverflowsChangesNothing` | When Tax Calculation Overflows Changes Nothing | — | NUnit 판정 |
| `MarketBatchPurchaseTests.TryPurchaseBatch_NonPositivePriceChangesNothing` | Non Positive Price Changes Nothing | — | NUnit 판정 |
| `MarketBatchPurchaseTests.CreateContext` | Context 테스트 데이터 구성 | `long buyerABalance = 100L`, `long buyerBBalance = 100L`, `string prefix = "domestic"`, `int salesTaxBasisPoints = 0` | `BatchContext` |
| `MarketBatchPurchaseTests.AddAccount` | Account 테스트 대상에 추가 | `BatchContext context`, `string id`, `long balance` | `object` |
| `MarketBatchPurchaseTests.NewProduct` | Product 테스트 인스턴스 생성 | `string name`, `int price`, `params (object Supplier, int Quantity)[] lots` | `object` |
| `MarketBatchPurchaseTests.Request` | `New("MarketBuyerRequest", requestId, buyer, product, quantity)` 값을 반환한다. | `string requestId`, `object buyer`, `object product`, `int quantity` | `object` |
| `MarketBatchPurchaseTests.Request` | Request 테스트 보조 작업을 처리한다. | `string requestId`, `object buyer`, `object product`, `int quantity`, `int unitPrice` | `object` |
| `MarketBatchPurchaseTests.Requests` | `(IList)TestEconomyFactory.ListOf("MarketBuyerRequest", requests)` 값을 반환한다. | `params object[] requests` | `IList` |
| `MarketBatchPurchaseTests.TryPurchaseBatch` | Purchase Batch 테스트에서 해당 작업을 호출 | `IList requests`, `object ledger` | `bool` |
| `MarketBatchPurchaseTests.Snapshot` | 실패 후 상태와 비교할 스냅샷을 보관한다. | `BatchContext context`, `object[] accounts`, `params object[] products` | `BatchSnapshot` |
| `MarketBatchPurchaseTests.SnapshotProduct` | Product 비교할 현재 값을 기록 | `object product` | `ProductSnapshot` |
| `MarketBatchPurchaseTests.AssertUnchanged` | 현재 상태가 이전 스냅샷과 같은지 검사한다. | `BatchSnapshot before`, `BatchContext context`, `object[] accounts`, `params object[] products` | — |
| `MarketBatchPurchaseTests.AssertConstructorRejects` | Constructor Rejects 기대 조건 검사 | `string requestId`, `object buyer`, `object product`, `int quantity`, `Type expectedException` | — |
| `MarketBatchPurchaseTests.Seal` | `Call(context.Ledger, "SealInitialization")` 값을 반환한다. | `BatchContext context` | — |
| `MarketBatchPurchaseTests.TransactionCount` | 원장의 거래 기록 개수를 읽는다. | `object ledger` | `int` |
| `MarketBatchPurchaseTests.Balance` | 계좌의 잔액을 읽는다. | `object account` | `long` |
| `MarketBatchPurchaseTests.GetInt` | Int 테스트 값 조회 | `object instance`, `string name` | `int` |
| `MarketBatchPurchaseTests.GetLong` | Long 테스트 값 조회 | `object instance`, `string name` | `long` |
| `MarketBatchPurchaseTests.New` | `ReflectionTestHelpers.New(name, arguments)` 값을 반환한다. | `string name`, `params object[] arguments` | `object` |
| `MarketBatchPurchaseTests.Call<T>` | 지정한 인스턴스 메서드를 리플렉션으로 호출한다. | `object instance`, `string name`, `params object[] arguments` | `T` |
| `MarketBatchPurchaseTests.Call` | 지정한 인스턴스 메서드를 리플렉션으로 호출한다. | `object instance`, `string name`, `params object[] arguments` | `object` |
| `BatchContext` | 비교나 실행에 쓸 테스트 데이터를 초기화한다. | `object ledger`, `object treasury`, `object buyerA`, `object buyerB` | `BatchContext` 인스턴스 |
| `BatchSnapshot` | 비교나 실행에 쓸 테스트 데이터를 초기화한다. | `long[] accountBalances`, `ProductSnapshot[] products`, `long moneySupply`, `long weeklyTaxRevenue`, `int transactionCount` | `BatchSnapshot` 인스턴스 |
| `ProductSnapshot` | 비교나 실행에 쓸 테스트 데이터를 초기화한다. | `int stock`, `int lastDemand`, `int lastSupply` | `ProductSnapshot` 인스턴스 |
| `ProductSnapshot.Equals` | Equals 테스트 보조 작업을 처리한다. | `object other` | `bool` |
| `ProductSnapshot.GetHashCode` | Hash Code 테스트 값 조회 | — | `int` |

### MarketClearingPerformanceTests

| 함수 | 개요 | 입력 | 출력 |
| --- | --- | --- | --- |
| `MarketClearingPerformanceTests.TwoHundredProvinces_ReportCollectionPlanningAndSettlementForFiveThousandOrders` | Report Collection Planning And Settlement For Five Thousand Orders | — | NUnit 판정 |
| `MarketClearingPerformanceTests.CountOrdersInShortageBooks` | `sorted` 값을 반환한다. | `IList orders`, `object[] products` | `int` |
| `MarketClearingPerformanceTests.AssertUniformPrices` | Uniform Prices 기대 조건 검사 | `IList fills` | — |
| `MarketClearingPerformanceTests.AssertPlannedProductTotals` | Planned Product Totals 기대 조건 검사 | `IList results`, `object[] products` | — |
| `MarketClearingPerformanceTests.AssertAudit` | 통화 원장의 감사 성공을 검사한다. | `object ledger`, `long expectedMoneySupply` | — |
| `RepresentativeWorld` | 비교나 실행에 쓸 테스트 데이터를 초기화한다. | — | `RepresentativeWorld` 인스턴스 |
| `RepresentativeWorld.CreateStartingBudgets` | Starting Budgets 테스트 데이터 구성 | — | `IDictionary` |
| `RepresentativeWorld.TotalFactoryInputInventory` | Total Factory Input Inventory 테스트 보조 작업을 처리한다. | — | `int` |
| `RepresentativeWorld.Dispose` | 테스트에 사용한 리소스를 정리한다. | — | — |
| `RepresentativeWorld.CreateFactoryTypes` | Factory Types 테스트 데이터 구성 | — | `object[]` |
| `RepresentativeWorld.CreateProducts` | Products 테스트 데이터 구성 | `object nation` | `object[]` |
| `RepresentativeWorld.RestoreRecipes` | Recipes 테스트와 공유한 값 복원 | — | — |
| `RepresentativeWorld.StaticDictionary` | 테스트에서 접근할 정적 카탈로그 사전을 조회한다. | `string name` | `IDictionary` |

### MarketClearingTests

| 함수 | 개요 | 입력 | 출력 |
| --- | --- | --- | --- |
| `MarketClearingTests.SetUp` | 테스트 전 데이터와 원래 값을 준비한다. | — | — |
| `MarketClearingTests.TryPlan_FullSupplyUsesReferencePriceAndCapturesUnorderedProduct` | Full Supply Uses Reference Price And Captures Unordered Product | — | NUnit 판정 |
| `MarketClearingTests.TryPlan_ShortageUsesMarginalBidAndProRatesBoundaryTieWithoutMutation` | Shortage Uses Marginal Bid And Pro Rates Boundary Tie Without Mutation | — | NUnit 판정 |
| `MarketClearingTests.TryPlan_HigherBidsExcludeLowerBidsAndUseLastWinningBid` | Higher Bids Exclude Lower Bids And Use Last Winning Bid | — | NUnit 판정 |
| `MarketClearingTests.TryPlan_BelowReferenceBidsDoNotCompeteOrForceShortage` | Below Reference Bids Do Not Compete Or Force Shortage | — | NUnit 판정 |
| `MarketClearingTests.TryPlan_BoundaryRemainderUsesOrdinalIds` | Boundary Remainder Uses Ordinal Ids | — | NUnit 판정 |
| `MarketClearingTests.TryPlan_MinimumFillDropsInvalidSharesAndRedistributesWithinBoundary` | Minimum Fill Drops Invalid Shares And Redistributes Within Boundary | — | NUnit 판정 |
| `MarketClearingTests.TryPlan_MinimumFillRedistributionNeverExceedsRemainingOrderQuantity` | Minimum Fill Redistribution Never Exceeds Remaining Order Quantity | — | NUnit 판정 |
| `MarketClearingTests.TryPlan_AllBoundaryOrdersBelowMinimumProduceNoFills` | All Boundary Orders Below Minimum Produce No Fills | — | NUnit 판정 |
| `MarketClearingTests.TryPlan_ZeroStockAndNoOrdersHaveReferenceClearingPrice` | Zero Stock And No Orders Have Reference Clearing Price | — | NUnit 판정 |
| `MarketClearingTests.TryPlan_IsInvariantUnderOrderProductAndSupplierInsertionOrder` | Is Invariant Under Order Product And Supplier Insertion Order | — | NUnit 판정 |
| `MarketClearingTests.TryPlan_StructuralFailureChangesNothing` | Structural Failure Changes Nothing | `string failure` | NUnit 판정 |
| `MarketClearingTests.TryPlan_AggregateReservationAboveBuyerBalanceFailsWithoutMutation` | Aggregate Reservation Above Buyer Balance Fails Without Mutation | — | NUnit 판정 |
| `MarketClearingTests.TryPlan_ReservationOverflowReturnsFalse` | Reservation Overflow Returns False | — | NUnit 판정 |
| `MarketClearingTests.TryPlan_DemandOverflowReturnsFalseWithoutMutation` | Demand Overflow Returns False Without Mutation | — | NUnit 판정 |
| `MarketClearingTests.MarketOrder_RejectsInvalidOrUnfundedValues` | Rejects Invalid Or Unfunded Values | `string invalid` | NUnit 판정 |
| `MarketClearingTests.MarketOrder_UsesInt64ForQuantityPriceProduct` | Uses Int64 For Quantity Price Product | — | NUnit 판정 |
| `MarketClearingTests.PlanAndReceiptCollectionsAreReadOnlyAndPreparationDoesNotCommit` | Plan And Receipt Collections Are Read Only And Preparation Does Not Commit | — | NUnit 판정 |
| `MarketClearingTests.PrepareReceipts_EnumeratesFillsOnceWhenGroupingRecipients` | Enumerates Fills Once When Grouping Recipients | — | NUnit 판정 |
| `MarketClearingTests.PrepareReceipts_RejectsFailedOrNullPreparationWithoutCommitting` | Rejects Failed Or Null Preparation Without Committing | `bool nullReceipt` | NUnit 판정 |
| `MarketClearingTests.TrySettle_UsesClearingPriceThenCommitsReceiptsBeforeStatistics` | Uses Clearing Price Then Commits Receipts Before Statistics | — | NUnit 판정 |
| `MarketClearingTests.TrySettle_ReceiptPreparationFailureLeavesSettlementAndStatisticsUntouched` | Receipt Preparation Failure Leaves Settlement And Statistics Untouched | — | NUnit 판정 |
| `MarketClearingTests.TrySettle_PriorLegacyPurchaseRejectsBeforeAnySettlementMutation` | Prior Legacy Purchase Rejects Before Any Settlement Mutation | — | NUnit 판정 |
| `MarketClearingTests.TrySettle_StaleProductPlanRejectsBeforeAnySettlementMutation` | Stale Product Plan Rejects Before Any Settlement Mutation | `string change` | NUnit 판정 |
| `MarketClearingTests.AssertRejectedWithoutMutation` | Rejected Without Mutation 기대 조건 검사 | `object plan`, `MarketClearingRecipientProxy recipient`, `string before` | — |
| `MarketClearingTests.Order` | Order 테스트 보조 작업을 처리한다. | `string id`, `int quantity`, `int price`, `int minimum = 1`, `long? budget = null`, `object account = null`, `object item = null`, `object recipient = null` | `object` |
| `MarketClearingTests.Account` | `ReflectionTestHelpers.New("MoneyAccount", id, balance)` 값을 반환한다. | `string id`, `long balance` | `object` |
| `MarketClearingTests.Recipient` | `proxy` 값을 반환한다. | `string id` | `object` |
| `MarketClearingTests.Supply` | Supply 테스트 보조 작업을 처리한다. | `int amount` | — |
| `MarketClearingTests.Plan` | Plan 조건을 검사한다. | `object[] orders`, `object[] products = null` | `object` |
| `MarketClearingTests.TryPlan` | Plan 테스트에서 해당 작업을 호출 | `object[] orders`, `object[] products` | `bool`, `out object plan`, `out string error` |
| `MarketClearingTests.Items` | Items 테스트 보조 작업을 처리한다. | `object plan`, `string property` | `IEnumerable<object>` |
| `MarketClearingTests.Number` | `(int)ReflectionTestHelpers.Get(obj, name)` 값을 반환한다. | `object obj`, `string name` | `int` |
| `MarketClearingTests.Balance` | 계좌의 잔액을 읽는다. | `object account` | `long` |
| `MarketClearingTests.FillSummary` | Fill Summary 테스트 보조 작업을 처리한다. | `object plan` | `string[]` |
| `MarketClearingTests.Result` | Result 테스트 보조 작업을 처리한다. | `object plan`, `object item` | `object` |
| `MarketClearingTests.AssertResult` | Result 기대 조건 검사 | `object result`, `int requested`, `int sold`, `int available`, `int price`, `int next` | — |
| `MarketClearingTests.SeedStatistics` | Seed Statistics 테스트 보조 작업을 처리한다. | — | — |
| `MarketClearingTests.Snapshot` | 실패 후 상태와 비교할 스냅샷을 보관한다. | — | `string` |
| `MarketClearingRecipientProxy.Invoke` | Invoke 테스트 보조 작업을 처리한다. | `MethodInfo method`, `object[] args` | `object` |
| `SingleEnumerationListProxy.Invoke` | Invoke 테스트 보조 작업을 처리한다. | `MethodInfo method`, `object[] args` | `object` |

### MarketInventoryTests

| 함수 | 개요 | 입력 | 출력 |
| --- | --- | --- | --- |
| `ProductState_PlanAndCommitSale_PreservesSupplierLotsAndReconcilesStock` | Plan And Commit Sale · Preserves Supplier Lots And Reconciles Stock | — | NUnit 판정 |
| `ProductState_PlanSale_AssignsEqualFractionalRemainderBySupplierAccountId` | Plan Sale · Assigns Equal Fractional Remainder By Supplier Account Id | — | NUnit 판정 |
| `ProductState_CommitSale_RejectsStalePlanWithoutMutatingAnyLot` | Commit Sale · Rejects Stale Plan Without Mutating Any Lot | — | NUnit 판정 |
| `ProductState_CommitSale_RejectsForgedNonProportionalAllocationWithoutMutation` | Commit Sale · Rejects Forged Non Proportional Allocation Without Mutation | — | NUnit 판정 |
| `ProductState_CommitSale_RejectsPlanStaleAfterInventoryChangesWithoutMutation` | Commit Sale · Rejects Plan Stale After Inventory Changes Without Mutation | — | NUnit 판정 |
| `ProductState_AddSupply_RejectsInvalidLotsWithoutMutation` | Add Supply · Rejects Invalid Lots Without Mutation | — | NUnit 판정 |
| `ProductState_TransferAllStockTo_MovesEverySupplierLotAndClearsSource` | Transfer All Stock To · Moves Every Supplier Lot And Clears Source | — | NUnit 판정 |
| `Province_ProduceGoodsWeekly_AttributesBasicFoodToPopulationsWithoutChangingMoney` | Produce Goods Weekly · Attributes Basic Food To Populations Without Changing Money | — | NUnit 판정 |
| `AddPopulation` | Population 테스트 대상에 추가 | `object province`, `string cultureName`, `int count`, `long balance` | `object` |
| `Call` | 지정한 인스턴스 메서드를 리플렉션으로 호출한다. | `object instance`, `string name`, `params object[] arguments` | `object` |
| `Items` | `((IEnumerable)value).Cast<object>().ToList()` 값을 반환한다. | `object value` | `IReadOnlyList<object>` |
| `SaleQuantities` | Sale Quantities 테스트 보조 작업을 처리한다. | `IEnumerable<object> sale` | `Dictionary<string, int>` |
| `LotQuantities` | Lot Quantities 테스트 보조 작업을 처리한다. | `object product` | `Dictionary<string, int>` |
| `AccountId` | 계좌의 식별자를 읽는다. | `object populationOrAccount` | `string` |
| `AccountBalance` | 경제 주체 계좌의 잔액을 읽는다. | `object population` | `long` |
| `AssertReconciled` | Reconciled 기대 조건 검사 | `object product`, `int expectedStock` | — |

### MarketLongRunTests

| 함수 | 개요 | 입력 | 출력 |
| --- | --- | --- | --- |
| `MarketLongRunTests.SetUp` | 테스트 전 데이터와 원래 값을 준비한다. | — | — |
| `MarketLongRunTests.TearDown` | 테스트에 사용한 상태를 정리하고 원래 값을 복원한다. | — | — |
| `MarketLongRunTests.FiftyTwoWeeks_PreserveInvariantsAndObservableStateWhenEnumerationIsReversed` | Preserve Invariants And Observable State When Enumeration Is Reversed | — | NUnit 판정 |
| `MarketLongRunTests.RunWorld` | Run World 테스트 보조 작업을 처리한다. | `bool reverse` | `RunOutcome` |
| `MarketLongRunTests.SaveRecipe` | Recipe 복원할 값 보관 | `string name` | — |
| `MarketLongRunTests.ReportIds` | Report Ids 테스트 보조 작업을 처리한다. | `object report`, `string member` | `IReadOnlyList<string>` |
| `MarketLongRunTests.Get` | `ReflectionTestHelpers.Get(instance, member)` 값을 반환한다. | `object instance`, `string member` | `object` |
| `MarketLongRunTests.Set` | `ReflectionTestHelpers.Set(instance, member, value)` 값을 반환한다. | `object instance`, `string member`, `object value` | — |
| `MarketLongRunTests.StaticDictionary` | 테스트에서 접근할 정적 카탈로그 사전을 조회한다. | `string name` | `IDictionary` |
| `LongRunWorld` | 비교나 실행에 쓸 테스트 데이터를 초기화한다. | — | `LongRunWorld` 인스턴스 |
| `LongRunWorld.RunWeek` | Run Week 조건을 검사한다. | `int week`, `bool reverse` | `object` |
| `LongRunWorld.AssertInvariants` | Invariants 기대 조건 검사 | `int week` | — |
| `LongRunWorld.Observe` | Observe 테스트 보조 작업을 처리한다. | `int week`, `object report` | `string` |
| `LongRunWorld.Dispose` | 테스트에 사용한 리소스를 정리한다. | — | — |
| `LongRunWorld.AddProvince` | Province 테스트 대상에 추가 | `int id`, `string name`, `bool connected` | `object` |
| `LongRunWorld.AddPopulation` | Population 테스트 대상에 추가 | `int provinceIndex`, `string cultureName`, `int count`, `long balance` | `object` |
| `LongRunWorld.AddFactory` | Factory 테스트 대상에 추가 | — | `object` |
| `LongRunWorld.AddProducer` | Producer 테스트 대상에 추가 | — | — |
| `LongRunWorld.AddConstructionCompany` | Construction Company 테스트 대상에 추가 | — | — |
| `LongRunWorld.PlaceProject` | Place Project 조건을 검사한다. | — | `object` |
| `LongRunWorld.AddNationalProduct` | National Product 테스트 대상에 추가 | `string name`, `int price`, `int stock` | `object` |
| `LongRunWorld.AddLocalProduct` | Local Product 테스트 대상에 추가 | `int provinceIndex`, `string name`, `int price`, `int stock` | `object` |
| `LongRunWorld.AddProduct` | Product 테스트 대상에 추가 | `object market`, `string name`, `int price`, `int stock` | `object` |
| `LongRunWorld.TransferConnectedProduction` | `national[name]`을 갱신한다. | `object province`, `bool reverse` | — |
| `LongRunWorld.NationalProduct` | `((IDictionary)Get(Get(nation, "market"), "Products"))[name]` 값을 반환한다. | `string name` | `object` |
| `LongRunWorld.Products` | `MarketProducts().Select(item => item.Product).Distinct()` 값을 반환한다. | — | `IEnumerable<object>` |
| `LongRunWorld.MarketProducts` | Market Products 테스트 보조 작업을 처리한다. | — | `IEnumerable<MarketProduct>` |
| `LongRunWorld.Buildings` | Buildings 테스트 보조 작업을 처리한다. | — | `IEnumerable<object>` |
| `LongRunWorld.Accounts` | Accounts 테스트 보조 작업을 처리한다. | — | `IEnumerable<object>` |
| `LongRunWorld.ProductObservation` | Product Observation 테스트 보조 작업을 처리한다. | `string marketId`, `string name`, `object product` | `string` |
| `LongRunWorld.DictionaryObservation` | Dictionary Observation 테스트 보조 작업을 처리한다. | `object dictionary` | `string` |
| `LongRunWorld.ProductInt` | `(int)Get(product, member)` 값을 반환한다. | `object product`, `string member` | `int` |
| `LongRunWorld.NewBuildingType` | Building Type 테스트 인스턴스 생성 | `string name`, `long workerNeeded` | `object` |
| `LongRunWorld.InstallRecipe` | Recipe 테스트 정의 등록 | `string name`, `long initialCapital`, `int time` | `object` |
| `LongRunWorld.CreateProvinceSet` | Province Set 테스트 데이터 구성 | `object[] values` | `object` |
| `MarketProduct` | 비교나 실행에 쓸 테스트 데이터를 초기화한다. | `string marketId`, `string name`, `object product` | `MarketProduct` 인스턴스 |
| `RunOutcome` | 비교나 실행에 쓸 테스트 데이터를 초기화한다. | `IReadOnlyList<string> weeklyStates`, `int firstWeekFactoryOutputSupply`, `int secondWeekFactoryOutputSupply`, `bool sawNationalMarket`, `bool sawIsolatedMarket` | `RunOutcome` 인스턴스 |

### MarketMacroStatisticsTests

| 함수 | 개요 | 입력 | 출력 |
| --- | --- | --- | --- |
| `SetUp` | 테스트 전 데이터와 원래 값을 준비한다. | — | — |
| `TearDown` | 테스트에 사용한 상태를 정리하고 원래 값을 복원한다. | — | — |
| `CalculateGDP_UsesObservedClearingPriceInsteadOfNextReferencePrice` | Uses Observed Clearing Price Instead Of Next Reference Price | — | NUnit 판정 |
| `CalculatePriceIndex_UsesClearingPriceAndLastPriceForUntradedProducts` | Uses Clearing Price And Last Price For Untraded Products | — | NUnit 판정 |
| `Products` | Products 테스트 보조 작업을 처리한다. | `object nation` | `IDictionary` |
| `Product` | `product` 값을 반환한다. | `string name`, `int price`, `int lastPrice`, `int lastClearingPrice`, `int lastSupply`, `int lastDemand` | `object` |

### MarketPriceTests

| 함수 | 개요 | 입력 | 출력 |
| --- | --- | --- | --- |
| `MarketPriceTests.CalculateMaximumBid_UsesConfiguredCeilingAndAffordableInt64Budget` | Uses Configured Ceiling And Affordable Int64 Budget | `int reference`, `int quantity`, `long budget`, `int expected` | NUnit 판정 |
| `MarketPriceTests.CalculateNextPrice_LargePricesSaturateWithoutWrapping` | Large Prices Saturate Without Wrapping | `int previous`, `int demand`, `int stock`, `int expected` | NUnit 판정 |
| `MarketPriceTests.CalculateNextPrice_HandlesEmptyAndOneSidedMarkets` | Handles Empty And One Sided Markets | `int previous`, `int demand`, `int stock`, `int expected` | NUnit 판정 |
| `MarketPriceTests.MarketPriceSettings_RejectsValuesOutsideBasisPointBounds` | Rejects Values Outside Basis Point Bounds | — | NUnit 판정 |
| `MarketPriceTests.GlobalMarketPriceSettings_UsesConfiguredDefaults` | Uses Configured Defaults | — | NUnit 판정 |
| `MarketPriceTests.CalculateNextPrice_UsesFractionalDemandToStockRatio` | Uses Fractional Demand To Stock Ratio | — | NUnit 판정 |
| `MarketPriceTests.CalculateNextPrice_NeverDropsBelowOne` | Never Drops Below One | — | NUnit 판정 |
| `MarketPriceTests.CalculateNextPrice_RejectsNonFiniteElasticity` | Rejects Non Finite Elasticity | `float elasticity` | NUnit 판정 |
| `MarketPriceTests.CalculateNextPrice_ClampsWeeklyChangeToTwentyFivePercent` | Clamps Weekly Change To Twenty Five Percent | — | NUnit 판정 |
| `MarketPriceTests.ProductState_BeginWeek_ResetsWeeklyMarketStateAndRecordsReferencePrice` | Begin Week · Resets Weekly Market State And Records Reference Price | — | NUnit 판정 |
| `MarketPriceTests.ProductState_CommitClearingStatistics_PreservesActualDemandMeaning` | Commit Clearing Statistics · Preserves Actual Demand Meaning | — | NUnit 판정 |
| `MarketPriceTests.ProductState_CommitClearingStatistics_RejectsSoldQuantityDifferentFromActualSales` | Commit Clearing Statistics · Rejects Sold Quantity Different From Actual Sales | — | NUnit 판정 |
| `MarketPriceTests.ProductState_CommitClearingStatistics_RejectsSalesBeyondAvailableStockWithoutMutation` | Commit Clearing Statistics · Rejects Sales Beyond Available Stock Without Mutation | — | NUnit 판정 |
| `MarketPriceTests.Calculate` | Calculate 조건을 검사한다. | `int previousPrice`, `int requestedDemand`, `int availableStock`, `float elasticity`, `object settings` | `int` |
| `MarketPriceTests.AssertConstructorRejects` | Constructor Rejects 기대 조건 검사 | `int smoothingBasisPoints`, `int maxWeeklyChangeBasisPoints`, `string parameterName` | — |
| `MarketPriceTests.Snapshot` | 실패 후 상태와 비교할 스냅샷을 보관한다. | `object product` | `ProductStateSnapshot` |
| `MarketPriceTests.InventoryLots` | Inventory Lots 테스트 보조 작업을 처리한다. | `object product` | `IReadOnlyList<InventoryLotSnapshot>` |
| `ProductStateSnapshot` | 비교나 실행에 쓸 테스트 데이터를 초기화한다. | `string productName`, `int stock`, `int price`, `int lastPrice`, `int lastDemand`, `int lastSupply`, `int requestedDemand`, `int unmetDemand`, `int lastClearingPrice`, `float elasticity`, `IReadOnlyList<InventoryLotSnapshot> inventoryLots` | `ProductStateSnapshot` 인스턴스 |
| `ProductStateSnapshot.Equals` | Equals 테스트 보조 작업을 처리한다. | `object other` | `bool` |
| `ProductStateSnapshot.GetHashCode` | Hash Code 테스트 값 조회 | — | `int` |
| `InventoryLotSnapshot` | 비교나 실행에 쓸 테스트 데이터를 초기화한다. | `object supplier`, `int quantity` | `InventoryLotSnapshot` 인스턴스 |
| `InventoryLotSnapshot.Equals` | Equals 테스트 보조 작업을 처리한다. | `object other` | `bool` |
| `InventoryLotSnapshot.GetHashCode` | Hash Code 테스트 값 조회 | — | `int` |

### MarketSettlementTests

| 함수 | 개요 | 입력 | 출력 |
| --- | --- | --- | --- |
| `MarketSettlementTests.TryPurchase_SettlesGrossTaxAndSellerNetWithoutChangingSupply` | Settles Gross Tax And Seller Net Without Changing Supply | — | NUnit 판정 |
| `MarketSettlementTests.TryPurchase_ClampsQuantityToAffordableGross` | Clamps Quantity To Affordable Gross | — | NUnit 판정 |
| `MarketSettlementTests.TryPurchase_WithZeroStock_ChangesNoSettlementState` | With Zero Stock · Changes No Settlement State | — | NUnit 판정 |
| `MarketSettlementTests.TryPurchase_WithCrossLedgerSeller_RejectsBeforeAnyMutation` | With Cross Ledger Seller · Rejects Before Any Mutation | — | NUnit 판정 |
| `MarketSettlementTests.TryPurchase_WhenSellerCreditOverflows_ChangesNoSettlementState` | When Seller Credit Overflows · Changes No Settlement State | — | NUnit 판정 |
| `MarketSettlementTests.TryPurchaseBasket_RequireFullQuantityRejectsEntireClampedBasket` | Require Full Quantity Rejects Entire Clamped Basket | — | NUnit 판정 |
| `MarketSettlementTests.BeginWeek_ResetsOnlyWeeklyTaxRevenue` | Resets Only Weekly Tax Revenue | — | NUnit 판정 |
| `MarketSettlementTests.TryPurchaseBasket_SettlesMultipleProductsAsOneExactBasket` | Settles Multiple Products As One Exact Basket | — | NUnit 판정 |
| `MarketSettlementTests.TryPurchaseBasket_DuplicateProductRejectsEverythingAtomically` | Duplicate Product Rejects Everything Atomically | — | NUnit 판정 |
| `MarketSettlementTests.TryPurchase_AggregatesBuyerAndTreasuryWhenBothAlsoOwnSellerLots` | Aggregates Buyer And Treasury When Both Also Own Seller Lots | — | NUnit 판정 |
| `MarketSettlementTests.TryPurchase_WhenTaxMultiplicationOverflowsRejectsEverythingAtomically` | When Tax Multiplication Overflows Rejects Everything Atomically | — | NUnit 판정 |
| `MarketSettlementTests.TryPurchase_WhenWeeklyTaxWouldOverflowRejectsEverythingAtomically` | When Weekly Tax Would Overflow Rejects Everything Atomically | — | NUnit 판정 |
| `MarketSettlementTests.TryPurchaseBasket_RequireFullQuantityRejectsFundsDrivenClampAtomically` | Require Full Quantity Rejects Funds Driven Clamp Atomically | — | NUnit 판정 |
| `MarketSettlementTests.CreateContext` | Context 테스트 데이터 구성 | `long buyerBalance`, `string prefix = "domestic"` | `SettlementContext` |
| `MarketSettlementTests.AddSeller` | Seller 테스트 대상에 추가 | `SettlementContext context`, `string id`, `long balance` | `object` |
| `MarketSettlementTests.NewProduct` | Product 테스트 인스턴스 생성 | `string name`, `int price`, `params (object Supplier, int Quantity)[] lots` | `object` |
| `MarketSettlementTests.Seal` | `Call(context.Ledger, "SealInitialization")` 값을 반환한다. | `SettlementContext context` | — |
| `MarketSettlementTests.TryPurchase` | Purchase 테스트에서 해당 작업을 호출 | `object product`, `object buyer`, `int quantity`, `object ledger` | `object` |
| `MarketSettlementTests.Snapshot` | 실패 후 상태와 비교할 스냅샷을 보관한다. | `SettlementContext context`, `object product`, `params object[] sellers` | `SettlementSnapshot` |
| `MarketSettlementTests.SnapshotProduct` | Product 비교할 현재 값을 기록 | `object product` | `ProductSnapshot` |
| `MarketSettlementTests.AssertUnchanged` | 현재 상태가 이전 스냅샷과 같은지 검사한다. | `SettlementSnapshot before`, `SettlementContext context`, `object product`, `params object[] sellers` | — |
| `MarketSettlementTests.AssertProductUnchanged` | Product Unchanged 기대 조건 검사 | `ProductSnapshot before`, `object product` | — |
| `MarketSettlementTests.CorruptBalanceForAuditTest` | Corrupt Balance For Audit Test 조건을 검사한다. | `object account`, `long balance` | — |
| `MarketSettlementTests.TransactionCount` | 원장의 거래 기록 개수를 읽는다. | `object ledger` | `int` |
| `MarketSettlementTests.Balance` | 계좌의 잔액을 읽는다. | `object account` | `long` |
| `MarketSettlementTests.GetBool` | Bool 테스트 값 조회 | `object instance`, `string name` | `bool` |
| `MarketSettlementTests.GetInt` | Int 테스트 값 조회 | `object instance`, `string name` | `int` |
| `MarketSettlementTests.GetLong` | Long 테스트 값 조회 | `object instance`, `string name` | `long` |
| `MarketSettlementTests.New` | `ReflectionTestHelpers.New(name, arguments)` 값을 반환한다. | `string name`, `params object[] arguments` | `object` |
| `MarketSettlementTests.Call<T>` | 지정한 인스턴스 메서드를 리플렉션으로 호출한다. | `object instance`, `string name`, `params object[] arguments` | `T` |
| `MarketSettlementTests.Call` | 지정한 인스턴스 메서드를 리플렉션으로 호출한다. | `object instance`, `string name`, `params object[] arguments` | `object` |
| `MarketSettlementTests.InvokeStatic` | 지정한 정적 메서드를 리플렉션으로 호출한다. | `string typeName`, `string methodName`, `params object[] arguments` | `object` |
| `MarketSettlementTests.ListOf` | 실행 중 확인한 타입의 제네릭 목록을 구성한다. | `string runtimeType`, `params object[] values` | `IList` |
| `SettlementContext` | 비교나 실행에 쓸 테스트 데이터를 초기화한다. | `object ledger`, `object treasury`, `object buyer` | `SettlementContext` 인스턴스 |
| `SettlementSnapshot` | 비교나 실행에 쓸 테스트 데이터를 초기화한다. | `long buyerBalance`, `long treasuryBalance`, `long[] sellerBalances`, `ProductSnapshot product`, `long weeklyTaxRevenue`, `int transactionCount` | `SettlementSnapshot` 인스턴스 |
| `ProductSnapshot` | 비교나 실행에 쓸 테스트 데이터를 초기화한다. | `int stock`, `int lastDemand`, `int lastSupply` | `ProductSnapshot` 인스턴스 |

### MoneyConservationIntegrationTests

| 함수 | 개요 | 입력 | 출력 |
| --- | --- | --- | --- |
| `MoneyConservationIntegrationTests.ConfigureRepresentativeEconomyData` | Configure Representative Economy Data 테스트 보조 작업을 처리한다. | — | — |
| `MoneyConservationIntegrationTests.RestoreRepresentativeEconomyData` | Representative Economy Data 테스트와 공유한 값 복원 | — | — |
| `MoneyConservationIntegrationTests.RepresentativeDomesticWeek_ConservesRegisteredSupplyAcrossEveryFlow` | Conserves Registered Supply Across Every Flow | — | NUnit 판정 |
| `MoneyConservationIntegrationTests.PolicyIssuance_MintsOnceRedistributesAndAppliesEffectsExactly` | Mints Once Redistributes And Applies Effects Exactly | — | NUnit 판정 |
| `MoneyConservationIntegrationTests.CreateRepresentativeContext` | Representative Context 테스트 데이터 구성 | — | `RepresentativeContext` |
| `MoneyConservationIntegrationTests.AddPopulation` | Population 테스트 대상에 추가 | `object province`, `string cultureName`, `int count`, `long openingBalance` | `object` |
| `MoneyConservationIntegrationTests.NewBuildingType` | Building Type 테스트 인스턴스 생성 | `string name`, `Dictionary<string, int> requiredItems`, `Dictionary<string, int> producedItems`, `long workerNeeded` | `object` |
| `MoneyConservationIntegrationTests.AddBuilding` | Building 테스트 대상에 추가 | `object province`, `object buildingType`, `int level`, `long workers` | `object` |
| `MoneyConservationIntegrationTests.NewRecipe` | Recipe 테스트 인스턴스 생성 | `string name`, `long capital`, `int timeToBuild = 1` | `object` |
| `MoneyConservationIntegrationTests.AddProduct` | Product 테스트 대상에 추가 | `object market`, `string name`, `int price` | — |
| `MoneyConservationIntegrationTests.RestoreInputInventory` | Input Inventory 테스트와 공유한 값 복원 | `object building`, `IReadOnlyDictionary<string, long> quantities` | — |
| `MoneyConservationIntegrationTests.Product` | Product 테스트 보조 작업을 처리한다. | `object market`, `string name` | `object` |
| `MoneyConservationIntegrationTests.Initialize` | Initialize 테스트 보조 작업을 처리한다. | `object nation`, `params object[] provinces` | — |
| `MoneyConservationIntegrationTests.TransferProvinceProductionToNationMarket` | Transfer Province Production To Nation Market 조건을 검사한다. | `object nation` | — |
| `MoneyConservationIntegrationTests.ProcessWeeklyMarket` | Process Weekly Market 테스트 보조 작업을 처리한다. | `RepresentativeContext context` | `object` |
| `MoneyConservationIntegrationTests.InvokeEconomicEngine` | Economic Engine 리플렉션으로 메서드 호출 | `string method`, `params object[] arguments` | — |
| `MoneyConservationIntegrationTests.AssertEveryStockEqualsRegisteredOwnedStock` | Every Stock Equals Registered Owned Stock 기대 조건 검사 | `RepresentativeContext context` | — |
| `MoneyConservationIntegrationTests.MarketProducts` | Market Products 테스트 보조 작업을 처리한다. | `object market` | `IEnumerable<object>` |
| `MoneyConservationIntegrationTests.OwnedQuantity` | Owned Quantity 테스트 보조 작업을 처리한다. | `object product`, `string accountId` | `int` |
| `MoneyConservationIntegrationTests.AssertAudit` | 통화 원장의 감사 성공을 검사한다. | `object ledger`, `long expectedRegisteredBalance` | — |
| `MoneyConservationIntegrationTests.AssertPolicyTransfer` | Policy Transfer 기대 조건 검사 | `object record`, `long expectedAmount`, `object source`, `object destination` | — |
| `MoneyConservationIntegrationTests.TransactionIds` | Transaction Ids 테스트 보조 작업을 처리한다. | `object record`, `string member` | `List<string>` |
| `MoneyConservationIntegrationTests.Transactions` | Transactions 테스트 보조 작업을 처리한다. | `object ledger` | `List<object>` |
| `MoneyConservationIntegrationTests.AccountId` | 계좌의 식별자를 읽는다. | `object owner` | `string` |
| `MoneyConservationIntegrationTests.Balance` | 계좌의 잔액을 읽는다. | `object owner` | `long` |
| `MoneyConservationIntegrationTests.GetInt` | Int 테스트 값 조회 | `object instance`, `string member` | `int` |
| `MoneyConservationIntegrationTests.GetLong` | Long 테스트 값 조회 | `object instance`, `string member` | `long` |
| `MoneyConservationIntegrationTests.Call` | 지정한 인스턴스 메서드를 리플렉션으로 호출한다. | `object instance`, `string method`, `params object[] arguments` | `object` |
| `MoneyConservationIntegrationTests.StaticDictionary` | 테스트에서 접근할 정적 카탈로그 사전을 조회한다. | `string fieldName` | `IDictionary` |
| `MoneyConservationIntegrationTests.SaveAndReplace` | And Replace 복원할 값 보관 | `IDictionary dictionary`, `IDictionary<string, object> previous`, `string key`, `object replacement` | — |
| `MoneyConservationIntegrationTests.RestoreEntries` | Entries 테스트와 공유한 값 복원 | `IDictionary dictionary`, `IReadOnlyDictionary<string, object> previous`, `params string[] keys` | — |
| `RepresentativeContext` | 비교나 실행에 쓸 테스트 데이터를 초기화한다. | `object nation`, `object province`, `object provinceMarket`, `object nationMarket`, `object firstPopulation`, `object secondPopulation`, `object producer`, `object constructionCompany`, `object constructionBuildingType`, `object inputSupplier`, `object ledger`, `object budget` | `RepresentativeContext` 인스턴스 |

### MoneyLedgerTests

| 함수 | 개요 | 입력 | 출력 |
| --- | --- | --- | --- |
| `TransferBatch_IsAtomicAndPreservesSupply` | Is Atomic And Preserves Supply | — | NUnit 판정 |
| `MintAndBurn_RequireAuthorityAndChangeSupplyExactly` | Require Authority And Change Supply Exactly | — | NUnit 판정 |
| `NeutralLedger_RejectsMintAndBurn` | Rejects Mint And Burn | — | NUnit 판정 |
| `InvalidBatchSum_ChangesNoAccounts` | Changes No Accounts | — | NUnit 판정 |
| `TransferBatch_RejectsUnrecordableAmountWithoutMutation` | Rejects Unrecordable Amount Without Mutation | — | NUnit 판정 |
| `Registration_OnlyAllowsEmptyAccountsAfterInitialization` | Only Allows Empty Accounts After Initialization | — | NUnit 판정 |

### NeutralProvinceLedgerTests

| 함수 | 개요 | 입력 | 출력 |
| --- | --- | --- | --- |
| `NeutralProvinceLedgerTests.Absorption_RejectsActiveContractWithNonMigratingParty` | Rejects Active Contract With Non Migrating Party | `string invalid` | NUnit 판정 |
| `NeutralProvinceLedgerTests.Absorption_PreservesReturnedInvestorLotsAndActiveEscrow` | Preserves Returned Investor Lots And Active Escrow | `bool cancelBeforeMigration` | NUnit 판정 |
| `NeutralProvinceLedgerTests.AbsorbNeutralProvince_MigratesCombinedSupplyWithoutChangingActorBalances` | Migrates Combined Supply Without Changing Actor Balances | — | NUnit 판정 |
| `NeutralProvinceLedgerTests.AbsorbNeutralProvince_ForeignMarketLotOwnerLeavesAllStateUnchanged` | Foreign Market Lot Owner Leaves All State Unchanged | — | NUnit 판정 |
| `NeutralProvinceLedgerTests.AbsorbNeutralProvince_LocalTreasuryMarketLotOwnerLeavesAllStateUnchanged` | Local Treasury Market Lot Owner Leaves All State Unchanged | — | NUnit 판정 |
| `NeutralProvinceLedgerTests.AbsorbNeutralProvince_UnregisteredMarketLotOwnerLeavesAllStateUnchanged` | Unregistered Market Lot Owner Leaves All State Unchanged | — | NUnit 판정 |
| `NeutralProvinceLedgerTests.AddProvinces_InitializedNeutralProvinceRequiresAbsorption` | Initialized Neutral Province Requires Absorption | — | NUnit 판정 |
| `NeutralProvinceLedgerTests.AbsorbNeutralProvince_ForeignActorAccountLeavesAllStateUnchanged` | Foreign Actor Account Leaves All State Unchanged | — | NUnit 판정 |
| `NeutralProvinceLedgerTests.AbsorbNeutralProvince_MigratesFundedActiveMandateEscrowWithoutChangingSupply` | Migrates Funded Active Mandate Escrow Without Changing Supply | — | NUnit 판정 |
| `NeutralProvinceLedgerTests.AbsorbNeutralProvince_AfterMandateCancellationHasNoTerminalEscrowAccount` | After Mandate Cancellation Has No Terminal Escrow Account | — | NUnit 판정 |
| `NeutralProvinceLedgerTests.AbsorbNeutralProvince_AfterMandateCompletionHasNoTerminalEscrowAccount` | After Mandate Completion Has No Terminal Escrow Account | — | NUnit 판정 |
| `NeutralProvinceLedgerTests.Initialize` | Initialize 테스트 보조 작업을 처리한다. | `object nation`, `object province` | — |
| `NeutralProvinceLedgerTests.ConfigureFundedRecipe` | `((IDictionary)ReflectionTestHelpers.Find("GlobalVariables").GetField( "BUILDING_RECIPE", BindingFlags.Static &#124; BindingFlags.Public).GetValue(null))["WheatField"]`을 갱신한다. | — | — |
| `NeutralProvinceLedgerTests.TryAbsorb` | Absorb 테스트에서 해당 작업을 호출 | `object province`, `object nation` | `bool`, `out string error` |
| `NeutralProvinceLedgerTests.AddMarketLot` | Market Lot 테스트 대상에 추가 | `object province`, `object supplier`, `int quantity` | `object` |
| `NeutralProvinceLedgerTests.LotQuantity` | Lot Quantity 테스트 보조 작업을 처리한다. | `object product`, `object supplier` | `int` |
| `NeutralProvinceLedgerTests.TransactionCount` | 원장의 거래 기록 개수를 읽는다. | `object ledger` | `int` |
| `NeutralProvinceLedgerTests.AssertAbsorptionRejectedWithoutMutation` | Absorption Rejected Without Mutation 기대 조건 검사 | `NeutralInventoryContext context`, `object product`, `object supplier`, `object expectedSupplierLedger`, `string expectedError` | — |
| `NeutralInventoryContext` | 비교나 실행에 쓸 테스트 데이터를 초기화한다. | `object nation`, `object province`, `object population`, `object nationalLedger`, `object localLedger`, `object nationalTreasury`, `object localTreasury` | `NeutralInventoryContext` 인스턴스 |
| `NeutralInventoryContext.Create` | Create 테스트 보조 작업을 처리한다. | — | `NeutralInventoryContext` |
| `NeutralFundedMandate` | 비교나 실행에 쓸 테스트 데이터를 초기화한다. | `object nation`, `object province`, `object localLedger`, `object escrow`, `object mandate` | `NeutralFundedMandate` 인스턴스 |
| `NeutralFundedMandate.Create` | Create 조건을 검사한다. | — | `NeutralFundedMandate` |

### PopulationMarketOrderTests

| 함수 | 개요 | 입력 | 출력 |
| --- | --- | --- | --- |
| `PopulationMarketOrderTests.CollectFoodOrders_ConfiguredTenPercentCapLimitsBidAndReservation` | Configured Ten Percent Cap Limits Bid And Reservation | — | NUnit 판정 |
| `PopulationMarketOrderTests.CollectFoodOrders_ChoosesLowestPriceThenHighestStockThenNameWithoutMutation` | Chooses Lowest Price Then Highest Stock Then Name Without Mutation | — | NUnit 판정 |
| `PopulationMarketOrderTests.FoodRecipients_CompeteByBidAndEachUpdatesLivingStandardOnce` | Compete By Bid And Each Updates Living Standard Once | — | NUnit 판정 |
| `PopulationMarketOrderTests.CollectFoodOrders_ReturnsEveryPopulationRecipientForZeroOutcomes` | Returns Every Population Recipient For Zero Outcomes | — | NUnit 판정 |
| `PopulationMarketOrderTests.CollectFoodOrders_ProducesAZeroFillRecipientWhenNoFoodDefinitionExists` | Produces AZero Fill Recipient When No Food Definition Exists | — | NUnit 판정 |
| `PopulationMarketOrderTests.CollectFoodOrders_UsesExactMarketAccessProductIdentityForConnectedAndIsolatedMarkets` | Uses Exact Market Access Product Identity For Connected And Isolated Markets | — | NUnit 판정 |
| `PopulationMarketOrderTests.FoodRecipient_RejectsForeignOrdersAndZeroReceiptSupersedesEarlierReceipt` | Rejects Foreign Orders And Zero Receipt Supersedes Earlier Receipt | — | NUnit 판정 |
| `PopulationMarketOrderTests.FoodRecipient_CommitsPositiveAndZeroReceiptsExactlyOnceAndIgnoresStaleReceipt` | Commits Positive And Zero Receipts Exactly Once And Ignores Stale Receipt | — | NUnit 판정 |
| `PopulationMarketOrderTests.Collect` | Collect 조건을 검사한다. | `Context context`, `object access = null`, `object settings = null` | `object` |
| `PopulationMarketOrderTests.Resolve` | Resolve 조건을 검사한다. | `object province` | `object` |
| `PopulationMarketOrderTests.Plan` | Plan 조건을 검사한다. | `Context context`, `IReadOnlyList<object> orders` | `object` |
| `PopulationMarketOrderTests.Settle` | Settle 테스트 보조 작업을 처리한다. | `object plan`, `object ledger`, `IReadOnlyList<object> recipients` | `bool` |
| `PopulationMarketOrderTests.TryPrepare` | Prepare 테스트에서 해당 작업을 호출 | `object recipient`, `object fills` | `bool`, `out object receipt` |
| `PopulationMarketOrderTests.Commit` | Commit 테스트 보조 작업을 처리한다. | `object receipt` | — |
| `PopulationMarketOrderTests.Items` | Items 테스트 보조 작업을 처리한다. | `object source`, `string property` | `IReadOnlyList<object>` |
| `PopulationMarketOrderTests.Get` | `ReflectionTestHelpers.Get(instance, member)` 값을 반환한다. | `object instance`, `string member` | `object` |
| `PopulationMarketOrderTests.Set` | `ReflectionTestHelpers.Set(instance, member, value)` 값을 반환한다. | `object instance`, `string member`, `object value` | — |
| `PopulationMarketOrderTests.Balance` | 계좌의 잔액을 읽는다. | `object populationOrAccount` | `long` |
| `Context` | 비교나 실행에 쓸 테스트 데이터를 초기화한다. | — | `Context` 인스턴스 |
| `Context.AddPopulation` | Population 테스트 대상에 추가 | `string cultureName`, `int count`, `long balance`, `double livingStandard` | `object` |
| `Context.AddProduct` | Product 테스트 대상에 추가 | `string name`, `int price`, `int stock` | `object` |
| `Context.AddNationalProduct` | National Product 테스트 대상에 추가 | `string name`, `int price`, `int stock` | `object` |
| `Context.SetFoods` | Foods 테스트 값 설정 | `params string[] names` | — |
| `Context.Initialize` | Initialize 조건을 검사한다. | — | — |
| `Context.Snapshot` | 실패 후 상태와 비교할 스냅샷을 보관한다. | `object population` | `string` |
| `Context.Dispose` | 테스트에 사용한 리소스를 정리한다. | — | — |

### ProportionalAllocatorTests

| 함수 | 개요 | 입력 | 출력 |
| --- | --- | --- | --- |
| `Allocate_UsesWeightsAndStableRemainders` | Uses Weights And Stable Remainders | — | NUnit 판정 |
| `Allocate_ReturnsZeroSharesWhenTotalOrWeightIsZero` | Returns Zero Shares When Total Or Weight Is Zero | — | NUnit 판정 |

### WeeklyMarketSimulationTests

| 함수 | 개요 | 입력 | 출력 |
| --- | --- | --- | --- |
| `WeeklyMarketSimulationTests.SetUp` | 테스트 전 데이터와 원래 값을 준비한다. | — | — |
| `WeeklyMarketSimulationTests.TearDown` | 테스트에 사용한 상태를 정리하고 원래 값을 복원한다. | — | — |
| `WeeklyMarketSimulationTests.Process_ConfiguredTenPercentCapReachesEveryCollector` | Configured Ten Percent Cap Reaches Every Collector | — | NUnit 판정 |
| `WeeklyMarketSimulationTests.Process_FailedPlannerDoesNotReportUnperformedBidSorts` | Failed Planner Does Not Report Unperformed Bid Sorts | — | NUnit 판정 |
| `WeeklyMarketSimulationTests.Process_ResidentsFactoriesAndConstructionClearOneSharedProductWithoutOrderBias` | Residents Factories And Construction Clear One Shared Product Without Order Bias | — | NUnit 판정 |
| `WeeklyMarketSimulationTests.Process_IsolatedMarketFailureDoesNotRollbackSuccessfulNationalMarket` | Isolated Market Failure Does Not Rollback Successful National Market | — | NUnit 판정 |
| `WeeklyMarketSimulationTests.Process_ConstructionCanBuyMaterialProducedEarlierInTheSameWeek` | Construction Can Buy Material Produced Earlier In The Same Week | — | NUnit 판정 |
| `WeeklyMarketSimulationTests.Process_FactoryPurchasesBecomeInputsForNextWeeksProduction` | Factory Purchases Become Inputs For Next Weeks Production | — | NUnit 판정 |
| `WeeklyMarketSimulationTests.Process_ZeroStockDemandStillFinalizesUpwardPricePressure` | Zero Stock Demand Still Finalizes Upward Price Pressure | — | NUnit 판정 |
| `WeeklyMarketSimulationTests.Process_OneAccountCannotReserveItsStartingBalanceInTwoMarkets` | One Account Cannot Reserve Its Starting Balance In Two Markets | — | NUnit 판정 |
| `WeeklyMarketSimulationTests.Process_MaterialFreeConstructionStillProgressesAfterEmptyMarketClearing` | Material Free Construction Still Progresses After Empty Market Clearing | — | NUnit 판정 |
| `WeeklyMarketSimulationTests.RunSharedWorld` | Run Shared World 테스트 보조 작업을 처리한다. | `bool reverse` | `SharedOutcome` |
| `WeeklyMarketSimulationTests.SaveRecipe` | Recipe 복원할 값 보관 | `string name` | — |
| `WeeklyMarketSimulationTests.SnapshotProductAndPopulation` | Product And Population 비교할 현재 값을 기록 | `object product`, `object population` | `string` |
| `WeeklyMarketSimulationTests.ReportIds` | Report Ids 테스트 보조 작업을 처리한다. | `object report`, `string member` | `IReadOnlyList<string>` |
| `WeeklyMarketSimulationTests.Inventory` | `inventory.TryGetValue(product, out long quantity) ? quantity : 0L` 값을 반환한다. | `object building`, `string product` | `long` |
| `WeeklyMarketSimulationTests.Material` | Material 테스트 보조 작업을 처리한다. | `object project`, `string product` | `long` |
| `WeeklyMarketSimulationTests.Get` | `ReflectionTestHelpers.Get(instance, member)` 값을 반환한다. | `object instance`, `string member` | `object` |
| `WeeklyMarketSimulationTests.Set` | `ReflectionTestHelpers.Set(instance, member, value)` 값을 반환한다. | `object instance`, `string member`, `object value` | — |
| `WeeklyMarketSimulationTests.StaticDictionary` | 테스트에서 접근할 정적 카탈로그 사전을 조회한다. | `string name` | `IDictionary` |
| `TestWorld` | 비교나 실행에 쓸 테스트 데이터를 초기화한다. | `string nationName`, `params bool[] connectedProvinces` | `TestWorld` 인스턴스 |
| `TestWorld.AddPopulation` | Population 테스트 대상에 추가 | `int provinceIndex`, `string cultureName`, `int count`, `long balance`, `double livingStandard` | `object` |
| `TestWorld.AddFactory` | Factory 테스트 대상에 추가 | `int provinceIndex`, `string typeName`, `string input`, `string output`, `int quantity`, `long capital` | `object` |
| `TestWorld.AddProducer` | Producer 테스트 대상에 추가 | `int provinceIndex`, `string typeName`, `string output`, `int quantity`, `long capital` | `object` |
| `TestWorld.AddConstructionCompany` | Construction Company 테스트 대상에 추가 | `int provinceIndex`, `string typeName`, `long capital` | `object` |
| `TestWorld.Initialize` | Initialize 조건을 검사한다. | — | — |
| `TestWorld.PlaceProject` | Place Project 조건을 검사한다. | `int provinceIndex`, `string typeName`, `int time`, `params (string Name, int Quantity)[] materials` | `object` |
| `TestWorld.AddNationalProduct` | National Product 테스트 대상에 추가 | `string name`, `int price`, `int stock`, `object supplier = null` | `object` |
| `TestWorld.AddLocalProduct` | Local Product 테스트 대상에 추가 | `int provinceIndex`, `string name`, `int price`, `int stock`, `object supplier = null` | `object` |
| `TestWorld.LocalProduct` | Local Product 테스트 보조 작업을 처리한다. | `int provinceIndex`, `string name` | `object` |
| `TestWorld.HasLocalProduct` | Local Product 테스트 조건 확인 | `int provinceIndex`, `string name` | `bool` |
| `TestWorld.Produce` | Produce 테스트 보조 작업을 처리한다. | `int provinceIndex` | — |
| `TestWorld.Process` | Process 조건을 검사한다. | `bool reverse`, `object settings = null` | `object` |
| `TestWorld.Progress` | Progress 테스트 보조 작업을 처리한다. | `double hours` | — |
| `TestWorld.AssertAudit` | 통화 원장의 감사 성공을 검사한다. | — | — |
| `TestWorld.Dispose` | 테스트에 사용한 리소스를 정리한다. | — | — |
| `TestWorld.AddProduct` | Product 테스트 대상에 추가 | `object market`, `string name`, `int price`, `int stock`, `object supplier` | `object` |
| `TestWorld.NewBuildingType` | Building Type 테스트 인스턴스 생성 | `string name`, `long workerNeeded` | `object` |
| `TestWorld.InstallRecipe` | Recipe 테스트 정의 등록 | `string name`, `long initialCapital`, `int time` | `object` |
| `TestWorld.CreateProvinceSet` | Province Set 테스트 데이터 구성 | `object[] values` | `object` |
| `SharedOutcome` | 비교나 실행에 쓸 테스트 데이터를 초기화한다. | `string state`, `int orderCount`, `int sortedOrderCount`, `long elapsedTicks`, `IReadOnlyList<string> successfulMarkets`, `IReadOnlyList<string> failedMarkets` | `SharedOutcome` 인스턴스 |
