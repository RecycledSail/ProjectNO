# EditMode 테스트 · 건설과 저장

[[EditMode 테스트]]

## 스크립트 개요

| 스크립트 | 역할 |
| --- | --- |
| [ConstructionContractTests.cs](../Assets/Tests/EditMode/ConstructionContractTests.cs) | 계약 조건·소유권·공정 정산 |
| [ConstructionInvestmentTests.cs](../Assets/Tests/EditMode/ConstructionInvestmentTests.cs) | 발주 예치와 완공·취소 자금 |
| [ConstructionMandateTests.cs](../Assets/Tests/EditMode/ConstructionMandateTests.cs) | 건설 위임, 회사 배정과 슬롯 |
| [ConstructionProcurementTests.cs](../Assets/Tests/EditMode/ConstructionProcurementTests.cs) | 건설 시장 주문·자재 확보와 실패 처리 |
| [ConstructionWeeklyIntegrationTests.cs](../Assets/Tests/EditMode/ConstructionWeeklyIntegrationTests.cs) | 임금·조달·시공의 주간 실행과 대기열 UI |
| [EmploymentTests.cs](../Assets/Tests/EditMode/EmploymentTests.cs) | 민족집단 고용 한도와 주간 임금 |
| [SaveRoundTripTests.cs](../Assets/Tests/EditMode/SaveRoundTripTests.cs) | 저장·복원 및 형식 마이그레이션 |
| [ReflectionTestHelpers.cs](../Assets/Tests/EditMode/ReflectionTestHelpers.cs) | 리플렉션으로 게임 어셈블리의 형식과 멤버를 테스트에 연결한다. |

## 함수 표

| 스크립트 | 함수 목록 | 선언 수 |
| --- | --- | ---: |
| `ConstructionContractTests` | [[#ConstructionContractTests]] | 26 |
| `ConstructionInvestmentTests` | [[#ConstructionInvestmentTests]] | 32 |
| `ConstructionMandateTests` | [[#ConstructionMandateTests]] | 24 |
| `ConstructionProcurementTests` | [[#ConstructionProcurementTests]] | 42 |
| `ConstructionWeeklyIntegrationTests` | [[#ConstructionWeeklyIntegrationTests]] | 26 |
| `EmploymentTests` | [[#EmploymentTests]] | 26 |
| `SaveRoundTripTests` | [[#SaveRoundTripTests]] | 48 |
| `ReflectionTestHelpers` | [[#ReflectionTestHelpers]] | 12 |

## 함수별 개요

입력은 선언된 매개변수다. `out`은 출력에, `ref`는 양쪽에 표시한다. `—`는 해당 항목이 없음을 뜻한다.

### ConstructionContractTests

| 함수 | 개요 | 입력 | 출력 |
| --- | --- | --- | --- |
| `ConstructionContractTests.RemoveLoadedTestRecipe` | Loaded Test Recipe 테스트 상태에서 제거 | — | — |
| `ConstructionContractTests.NewRecipe_DefaultsToThirtyPercentStartThreshold` | Defaults To Thirty Percent Start Threshold | — | NUnit 판정 |
| `ConstructionContractTests.LoadBuildingRecipes_MapsExplicitConstructionContractSettings` | Maps Explicit Construction Contract Settings | — | NUnit 판정 |
| `ConstructionContractTests.LoadBuildingRecipes_MissingConstructionSettingsUseCompatibleDefaults` | Missing Construction Settings Use Compatible Defaults | — | NUnit 판정 |
| `ConstructionContractTests.LoadBuildingRecipes_NegativeConstructionFeeIsRejectedBeforeRegistration` | Negative Construction Fee Is Rejected Before Registration | — | NUnit 판정 |
| `ConstructionContractTests.LoadBuildingRecipes_StartMaterialThresholdOutsideContractRangeIsRejected` | Start Material Threshold Outside Contract Range Is Rejected | `int basisPoints` | NUnit 판정 |
| `ConstructionContractTests.LoadBuildingRecipes_NonpositiveRequiredMaterialIsRejected` | Nonpositive Required Material Is Rejected | — | NUnit 판정 |
| `ConstructionContractTests.LoadBuildingRecipes_NonpositiveManhoursIsRejected` | Nonpositive Manhours Is Rejected | — | NUnit 판정 |
| `ConstructionContractTests.ResourceRecipes_UsePositiveAuthoredFeesMatchingInitialTuning` | Use Positive Authored Fees Matching Initial Tuning | — | NUnit 판정 |
| `ConstructionContractTests.LegacyMandates_CaptureDistinctStableIdentifiers` | Capture Distinct Stable Identifiers | — | NUnit 판정 |
| `ConstructionContractTests.Cancellation_HalfProgressReturnsOnlyUnusedInvestorStockAndRemainingEscrowOnce` | Half Progress Returns Only Unused Investor Stock And Remaining Escrow Once | — | NUnit 판정 |
| `ConstructionContractTests.Cancellation_InvalidReturnPreservesEveryMaterialAndAccount` | Invalid Return Preserves Every Material And Account | `string invalid` | NUnit 판정 |
| `ConstructionContractTests.Cancellation_UsesCurrentConnectedMarketAfterConnectionChanges` | Uses Current Connected Market After Connection Changes | — | NUnit 판정 |
| `ConstructionContractTests.Cancellation_ZeroEscrowStillValidatesInvestorRegistration` | Zero Escrow Still Validates Investor Registration | `bool foreignInvestor` | NUnit 판정 |
| `ConstructionContractTests.LoadRecipe` | Load Recipe 조건을 검사한다. | `string json` | — |
| `ConstructionContractTests.AssertRecipeRejected` | Recipe Rejected 기대 조건 검사 | `string json` | `InvalidOperationException` |
| `ConstructionContractTests.Recipes` | Recipes 테스트 보조 작업을 처리한다. | — | `IDictionary` |
| `CancellationTestContext` | 비교나 실행에 쓸 테스트 데이터를 초기화한다. | `bool materials = true`, `long capital = 300L`, `long fee = 100L` | `CancellationTestContext` 인스턴스 |
| `CancellationTestContext.BuyAndProgress` | Buy And Progress 조건을 검사한다. | — | — |
| `CancellationTestContext.ReplaceInvestor` | Replace Investor 테스트 보조 작업을 처리한다. | `object investor` | — |
| `CancellationTestContext.Cancel` | `ReflectionTestHelpers.Call<bool>(Mandate, "Cancel")` 값을 반환한다. | — | `bool` |
| `CancellationTestContext.Balance` | 계좌의 잔액을 읽는다. | `object account` | `long` |
| `CancellationTestContext.Amount` | Amount 테스트 보조 작업을 처리한다. | `string field`, `string item` | `long` |
| `CancellationTestContext.Lot` | Lot 테스트 보조 작업을 처리한다. | `object product`, `object supplier` | `int` |
| `CancellationTestContext.Audit` | Audit 조건을 검사한다. | — | — |
| `CancellationTestContext.Snapshot` | 실패 후 상태와 비교할 스냅샷을 보관한다. | — | `string` |

### ConstructionInvestmentTests

| 함수 | 개요 | 입력 | 출력 |
| --- | --- | --- | --- |
| `ConstructionInvestmentTests.ClearConstructionGlobals` | Clear Construction Globals 테스트 보조 작업을 처리한다. | — | — |
| `ConstructionInvestmentTests.PlaceAndProgress_PaysConstructionFeeAndCapitalizesCompletedBuilding` | Pays Construction Fee And Capitalizes Completed Building | — | NUnit 판정 |
| `ConstructionInvestmentTests.Materials_GateStartLimitProgressAndAreConsumedExactlyAtCompletion` | Gate Start Limit Progress And Are Consumed Exactly At Completion | — | NUnit 판정 |
| `ConstructionInvestmentTests.RepeatingMaterialRatio_NeverConsumesMoreThanWasAcquired` | Never Consumes More Than Was Acquired | — | NUnit 판정 |
| `ConstructionInvestmentTests.InvalidManhours_DoNotChangeProgressPaymentOrConsumption` | Do Not Change Progress Payment Or Consumption | `double manhours` | NUnit 판정 |
| `ConstructionInvestmentTests.FailedProgressPayment_PreservesProgressMaterialsAndBuildingState` | Preserves Progress Materials And Building State | — | NUnit 판정 |
| `ConstructionInvestmentTests.ContractSnapshot_IsUnaffectedByLaterRecipeMutation` | Is Unaffected By Later Recipe Mutation | — | NUnit 판정 |
| `ConstructionInvestmentTests.FractionalProgress_PaysCumulativeFloorAndFinalRemainder` | Pays Cumulative Floor And Final Remainder | — | NUnit 판정 |
| `ConstructionInvestmentTests.FailedIntermediatePayment_DoesNotStartOrConsumeMaterials` | Does Not Start Or Consume Materials | — | NUnit 판정 |
| `ConstructionInvestmentTests.OwnerChangesBeforeCompletion_PreservesFeeCapitalAndLevel` | Preserves Fee Capital And Level | — | NUnit 판정 |
| `ConstructionInvestmentTests.UnregisteredCompletionAccount_PreventsFinalFeeAsWellAsCapitalTransfer` | Prevents Final Fee As Well As Capital Transfer | — | NUnit 판정 |
| `ConstructionInvestmentTests.AcquisitionPreparation_RejectsRequirementOverflowWithoutMutatingLedger` | Rejects Requirement Overflow Without Mutating Ledger | — | NUnit 판정 |
| `ConstructionInvestmentTests.DifferentOwnerExistingBuilding_RejectsUpgradeBeforeEscrowCreation` | Rejects Upgrade Before Escrow Creation | — | NUnit 판정 |
| `ConstructionInvestmentTests.CombinedEscrowOverflow_IsRejectedWithoutCreatingAMandate` | Is Rejected Without Creating AMandate | — | NUnit 판정 |
| `ConstructionInvestmentTests.NationPlacement_RejectsRecipeMadeInvalidAfterInitialization` | Rejects Recipe Made Invalid After Initialization | — | NUnit 판정 |
| `ConstructionInvestmentTests.RequestedMandate_CancellationRefundsItsEntireEscrow` | Cancellation Refunds Its Entire Escrow | — | NUnit 판정 |
| `ConstructionInvestmentTests.ZeroCapitalPlacement_RegistersAnEmptyEscrowWithoutTransferringMoney` | Registers An Empty Escrow Without Transferring Money | — | NUnit 판정 |
| `ConstructionInvestmentTests.InsufficientCapital_CreatesNoMandateOrMaterialReservation` | Creates No Mandate Or Material Reservation | — | NUnit 판정 |
| `ConstructionInvestmentTests.Upgrade_TransfersOneRecipeCapitalToTheExistingBuilding` | Transfers One Recipe Capital To The Existing Building | — | NUnit 판정 |
| `ConstructionInvestmentTests.StaticDictionary` | 테스트에서 접근할 정적 카탈로그 사전을 조회한다. | `string fieldName` | `IDictionary` |
| `FundedConstruction` | 비교나 실행에 쓸 테스트 데이터를 초기화한다. | `object nation`, `object target`, `object buildingType`, `object company`, `object ledger`, `string requiredMaterial` | `FundedConstruction` 인스턴스 |
| `FundedConstruction.Create` | Create 테스트 보조 작업을 처리한다. | `long investorBalance`, `long initialCapital`, `int timeToBuild`, `long constructionFee = 0L`, `bool withCompany = true`, `int existingLevel = 0`, `string requiredMaterial = null`, `int materialStock = 0`, `int startMaterialBasisPoints = 3000`, `Dictionary<string, int> requiredMaterials = null` | `FundedConstruction` |
| `FundedConstruction.Place` | Place 테스트 보조 작업을 처리한다. | — | `object` |
| `FundedConstruction.EscrowBalance` | Escrow Balance 테스트 보조 작업을 처리한다. | `object mandate` | `long` |
| `FundedConstruction.Progress` | Progress 테스트 보조 작업을 처리한다. | `double manhours` | — |
| `FundedConstruction.Apply` | Apply 테스트 보조 작업을 처리한다. | `object mandate`, `double manhours` | `double` |
| `FundedConstruction.TryAcquire` | Acquire 테스트에서 해당 작업을 호출 | `object mandate`, `long spending`, `params (string Name, long Amount)[] materials` | `bool` |
| `FundedConstruction.Acquire` | Acquire 조건을 검사한다. | `object mandate`, `long spending`, `params (string Name, long Amount)[] materials` | — |
| `FundedConstruction.MaterialAmount` | Material Amount 테스트 보조 작업을 처리한다. | `object mandate`, `string ledgerName`, `string material` | `long` |
| `FundedConstruction.DrainEscrow` | Drain Escrow 조건을 검사한다. | `object mandate`, `long amount` | — |
| `FundedConstruction.MutateRecipe` | `items[requirement.Key]`을 갱신한다. | `int timeToBuild`, `long initialCapital`, `long constructionFee`, `int startMaterialBasisPoints`, `Dictionary<string, int> requiredMaterials` | — |
| `FundedConstruction.SetExistingBuildingOwner` | Existing Building Owner 테스트 값 설정 | `object owner` | — |

### ConstructionMandateTests

| 함수 | 개요 | 입력 | 출력 |
| --- | --- | --- | --- |
| `ClearConstructionGlobals` | Clear Construction Globals 테스트 보조 작업을 처리한다. | — | — |
| `AssignedMandate_CompletesAndIncrementsBuildingLevelOnce` | Completes And Increments Building Level Once | — | NUnit 판정 |
| `CompletedMandate_ReleasesCompanySlot` | Releases Company Slot | — | NUnit 판정 |
| `CancelledMandate_RejectsProgressAndReleasesCompanySlot` | Rejects Progress And Releases Company Slot | — | NUnit 판정 |
| `NationPlacesOneMandate_AndCompanyReferencesSameObject` | And Company References Same Object | — | NUnit 판정 |
| `RequestedMandate_IsAssignedWhenCompanyBecomesAvailable` | Is Assigned When Company Becomes Available | — | NUnit 판정 |
| `BuildingFactory_CreatesConstructionCompanySubtype` | Creates Construction Company Subtype | — | NUnit 판정 |
| `ProvinceData_SeedsOneLevelOneCompanyInBebino` | Seeds One Level One Company In Bebino | — | NUnit 판정 |
| `BuildQueueItem_DisplaysMandateTargetProgressAndStatus` | Displays Mandate Target Progress And Status | — | NUnit 판정 |
| `New` | `Activator.CreateInstance(type, arguments)` 값을 반환한다. | `string typeName`, `params object[] arguments` | `object` |
| `EnumValue` | `Enum.Parse(Find(typeName), value)` 값을 반환한다. | `string typeName`, `string value` | `object` |
| `NewNation` | Nation 테스트 인스턴스 생성 | `string name` | `object` |
| `ConfigureRecipeAndAdjacency` | `GetStaticDictionary("BUILDING_RECIPE")[buildingTypeName]` · `GetStaticDictionary("ADJACENT_PROVINCES")[targetName]`을 갱신한다. | `object buildingType`, `object target`, `object builderProvince`, `int timeToBuild` | — |
| `InitializeNation` | `GetStaticDictionary("BUILDING_RECIPE")[typeName]`을 갱신한다. | `object nation`, `params object[] provinces` | — |
| `GetStaticDictionary` | Static Dictionary 테스트 값 조회 | `string fieldName` | `IDictionary` |
| `AddTextComponent` | Text Component 테스트 대상에 추가 | `UnityEngine.GameObject parent`, `string name` | `object` |
| `Find` | Find 조건을 검사한다. | `string typeName` | `Type` |
| `GetMember` | Member 테스트 값 조회 | `object instance`, `string name` | `object` |
| `GetProperty` | Property 테스트 값 조회 | `object instance`, `string name` | `object` |
| `SetProperty` | Property 테스트 값 설정 | `object instance`, `string name`, `object value` | — |
| `SetField` | Field 테스트 값 설정 | `object instance`, `string name`, `object value` | — |
| `Invoke` | Invoke 테스트 보조 작업을 처리한다. | `object instance`, `string methodName`, `params object[] arguments` | — |
| `Invoke<T>` | `(T)method.Invoke(instance, arguments)` 값을 반환한다. | `object instance`, `string methodName`, `params object[] arguments` | `T` |
| `FindMethod` | Find Method 조건을 검사한다. | `object instance`, `string methodName`, `int argumentCount` | `MethodInfo` |

### ConstructionProcurementTests

| 함수 | 개요 | 입력 | 출력 |
| --- | --- | --- | --- |
| `ConstructionProcurementTests.ClearRecipes` | Clear Recipes 테스트 보조 작업을 처리한다. | — | — |
| `ConstructionProcurementTests.CollectOrders_ConfiguredTenPercentCapLimitsBidAndReservation` | Configured Ten Percent Cap Limits Bid And Reservation | — | NUnit 판정 |
| `ConstructionProcurementTests.CollectOrders_ReservesInvestorBudgetAcrossProjectsAndMaterials` | Reserves Investor Budget Across Projects And Materials | — | NUnit 판정 |
| `ConstructionProcurementTests.CollectOrders_UsesCapturedAccessAfterProvinceAccessDrifts` | Uses Captured Access After Province Access Drifts | — | NUnit 판정 |
| `ConstructionProcurementTests.Recipient_OnePreparedReceiptCommitsAllProjectMaterialsAndSpending` | One Prepared Receipt Commits All Project Materials And Spending | — | NUnit 판정 |
| `ConstructionProcurementTests.Recipient_SupersededReceiptsCommitWithoutThrowingAndOnlyCurrentReceiptApplies` | Superseded Receipts Commit Without Throwing And Only Current Receipt Applies | — | NUnit 판정 |
| `ConstructionProcurementTests.Recipient_InvalidatedContractReceiptCommitDoesNotThrowOrApplyMaterials` | Invalidated Contract Receipt Commit Does Not Throw Or Apply Materials | — | NUnit 판정 |
| `ConstructionProcurementTests.SharedNationalStock_IsSplitAcrossProvincesIndependentOfInputOrder` | Is Split Across Provinces Independent Of Input Order | `bool reverse` | NUnit 판정 |
| `ConstructionProcurementTests.OneStockRemainder_GoesToStableProjectId` | Goes To Stable Project Id | `bool reverse` | NUnit 판정 |
| `ConstructionProcurementTests.SameInvestor_BudgetIsWeightedAcrossProjectsAndItemsBeforeStockAllocation` | Budget Is Weighted Across Projects And Items Before Stock Allocation | — | NUnit 판정 |
| `ConstructionProcurementTests.DifferentInvestors_HaveIndependentGrossBudgets` | Have Independent Gross Budgets | — | NUnit 판정 |
| `ConstructionProcurementTests.PriceIncrease_ReducesAffordableQuantityWithoutChangingRequirement` | Reduces Affordable Quantity Without Changing Requirement | — | NUnit 판정 |
| `ConstructionProcurementTests.UnaffordableOrUnavailableMaterials_WaitSuccessfullyWithoutMutation` | Wait Successfully Without Mutation | `long balance`, `int price`, `int stock` | NUnit 판정 |
| `ConstructionProcurementTests.MissingMaterial_IsExcludedFromBudgetButRetainedInContract` | Is Excluded From Budget But Retained In Contract | — | NUnit 판정 |
| `ConstructionProcurementTests.ScarceItemBudget_IsNotRedistributedAfterStockAllocation` | Is Not Redistributed After Stock Allocation | — | NUnit 판정 |
| `ConstructionProcurementTests.FractionalProjectBudgets_RetainUnallocatedCurrency` | Retain Unallocated Currency | — | NUnit 판정 |
| `ConstructionProcurementTests.ProjectAndProductNamesContainingSeparators_DoNotCollideInBatch` | Do Not Collide In Batch | — | NUnit 판정 |
| `ConstructionProcurementTests.EmptyBatchAndMaterialFreeProject_AreSuccessfulNoOps` | Are Successful No Ops | — | NUnit 판정 |
| `ConstructionProcurementTests.InvalidBatch_LeavesEveryProjectMoneyAndMarketUnchanged` | Leaves Every Project Money And Market Unchanged | `string invalid` | NUnit 판정 |
| `ConstructionProcurementTests.PriorAcquisition_IsCumulativeAndNeverPurchasedAgain` | Is Cumulative And Never Purchased Again | — | NUnit 판정 |
| `ConstructionProcurementTests.IsolatedProvince_UsesItsLocalMarket` | Uses Its Local Market | — | NUnit 판정 |
| `ConstructionProcurementTests.Get` | `ReflectionTestHelpers.Get(o, name)` 값을 반환한다. | `object o`, `string name` | `object` |
| `ConstructionProcurementTests.Set` | `ReflectionTestHelpers.Set(o, name, value)` 값을 반환한다. | `object o`, `string name`, `object value` | — |
| `ConstructionProcurementTests.Amount` | Amount 테스트 보조 작업을 처리한다. | `object project`, `string item` | `long` |
| `ConstructionProcurementTests.OrderSummary` | Order Summary 테스트 보조 작업을 처리한다. | `object order` | `string` |
| `ConstructionProcurementTests.PrepareReceipt` | Prepare Receipt 조건을 검사한다. | `object recipient`, `object fills` | `object` |
| `ConstructionProcurementTests.CommitReceipt` | `receipt.GetType().GetMethod("Commit").Invoke(receipt, null)` 값을 반환한다. | `object receipt` | — |
| `ConstructionProcurementTests.Acquire` | Acquire 조건을 검사한다. | `object project`, `long spending`, `params (string Name, long Amount)[] items` | — |
| `Context` | 비교나 실행에 쓸 테스트 데이터를 초기화한다. | `long balance` | `Context` 인스턴스 |
| `Context.Register` | Register 조건을 검사한다. | `object account` | — |
| `Context.Investor` | `investor` 값을 반환한다. | `string id`, `long balance` | `object` |
| `Context.Product` | `product` 값을 반환한다. | `string name`, `int price`, `int stock`, `object supplier = null` | `object` |
| `Context.Project` | `ProjectFor(Nation, id, items)` 값을 반환한다. | `string id`, `params (string Name, int Amount)[] items` | `object` |
| `Context.ProjectFor` | Project For 테스트 보조 작업을 처리한다. | `object investor`, `string id`, `params (string Name, int Amount)[] items` | `object` |
| `Context.Seal` | `InitialTransactions`을 갱신한다. | — | — |
| `Context.Process` | Process 조건을 검사한다. | `params object[] projects` | `bool` |
| `Context.Collect` | `CollectWithAccess(CaptureAccess(), out budgets, projects)` 값을 반환한다. | `params object[] projects` | `IReadOnlyList<object>`, `out IDictionary budgets` |
| `Context.CaptureAccess` | Access 비교할 현재 값을 기록 | — | `object` |
| `Context.CollectWithAccess` | `CollectWithSettings(null, out budgets, projects, access)` 값을 반환한다. | `object access`, `params object[] projects` | `IReadOnlyList<object>`, `out IDictionary budgets` |
| `Context.CollectWithSettings` | Collect With Settings 테스트 보조 작업을 처리한다. | `object settings`, `object project` | `IReadOnlyList<object>`, `out IDictionary budgets` |
| `Context.CollectWithSettings` | Collect With Settings 조건을 검사한다. | `object settings`, `object[] projects`, `object access` | `IReadOnlyList<object>`, `out IDictionary budgets` |
| `Context.Snapshot` | 실패 후 상태와 비교할 스냅샷을 보관한다. | `params object[] projects` | `string` |

### ConstructionWeeklyIntegrationTests

| 함수 | 개요 | 입력 | 출력 |
| --- | --- | --- | --- |
| `ConstructionWeeklyIntegrationTests.Setup` | Setup 테스트 보조 작업을 처리한다. | — | — |
| `ConstructionWeeklyIntegrationTests.Cleanup` | Cleanup 테스트 보조 작업을 처리한다. | — | — |
| `ConstructionWeeklyIntegrationTests.ProductionThenAuctionThenPaidWork_ConservesEveryCashFlow` | Conserves Every Cash Flow | — | NUnit 판정 |
| `ConstructionWeeklyIntegrationTests.ActiveProjects_DeduplicatesSourcesAndOnlyPaidCompaniesProgress` | Deduplicates Sources And Only Paid Companies Progress | — | NUnit 판정 |
| `ConstructionWeeklyIntegrationTests.FailedPayroll_DoesNotUseLegacyOrRetainedWorkersEvenAfterProcurement` | Does Not Use Legacy Or Retained Workers Even After Procurement | — | NUnit 판정 |
| `ConstructionWeeklyIntegrationTests.FailedProcurement_ReportsWaitingButPaidWorkCanConsumePreviouslyAcquiredMaterials` | Reports Waiting But Paid Work Can Consume Previously Acquired Materials | — | NUnit 판정 |
| `ConstructionWeeklyIntegrationTests.RequestedAndIsolatedProjects_UseTheirCurrentMarketAndAreNotLost` | Use Their Current Market And Are Not Lost | — | NUnit 판정 |
| `ConstructionWeeklyIntegrationTests.MaterialFreeContract_WithNoMarketStillUsesPaidLabor` | With No Market Still Uses Paid Labor | — | NUnit 판정 |
| `ConstructionWeeklyIntegrationTests.SharedCoordinator_ProcuresBeforePaidCompanyProgress` | Procures Before Paid Company Progress | — | NUnit 판정 |
| `ConstructionWeeklyIntegrationTests.ContractAtMaterialLimit_YieldsSlotAndResumesWithPriorPayments` | Yields Slot And Resumes With Prior Payments | — | NUnit 판정 |
| `ConstructionWeeklyIntegrationTests.StatusText_SeparatesContractEconomicsAndUnknownPricesFromZero` | Separates Contract Economics And Unknown Prices From Zero | — | NUnit 판정 |
| `ConstructionWeeklyIntegrationTests.QueuePrefab_CompactSummaryFitsExistingCellAndTooltipWrapsLongEconomics` | Compact Summary Fits Existing Cell And Tooltip Wraps Long Economics | — | NUnit 판정 |
| `ConstructionWeeklyIntegrationTests.AssertSummaryFits` | Summary Fits 기대 조건 검사 | `Component queue`, `Component count`, `object project`, `Rect rect` | — |
| `ConstructionWeeklyIntegrationTests.AssertGlyphs` | Glyphs 기대 조건 검사 | `Component text`, `string message` | — |
| `Context` | 비교나 실행에 쓸 테스트 데이터를 초기화한다. | — | `Context` 인스턴스 |
| `Context.Place` | Place 조건을 검사한다. | `int index` | `object` |
| `Context.BeginWeek` | `Call<object>(Product, "BeginWeek")` 값을 반환한다. | — | — |
| `Context.Supply` | `Call<object>(Product, "AddSupply", Seller, quantity)` 값을 반환한다. | `int quantity` | — |
| `Context.Amount` | Amount 테스트 보조 작업을 처리한다. | `object project` | `long` |
| `Context.Text` | Text 테스트 보조 작업을 처리한다. | `object project` | `string` |
| `Context.Payroll` | Payroll 테스트 보조 작업을 처리한다. | `long week` | — |
| `Context.ActiveProjects` | Active Projects 조건을 검사한다. | — | `object[]` |
| `Context.Procure` | Procure 테스트 보조 작업을 처리한다. | — | — |
| `Context.ProcessMarket` | Process Market 테스트 보조 작업을 처리한다. | — | `object` |
| `Context.Progress` | Progress 조건을 검사한다. | `double hours` | — |
| `Context.Audit` | Audit 조건을 검사한다. | — | — |

### EmploymentTests

| 함수 | 개요 | 입력 | 출력 |
| --- | --- | --- | --- |
| `Setup` | Setup 테스트 보조 작업을 처리한다. | — | — |
| `InitialWorkers_AreAssignedToActualPopulationsProportionally` | Are Assigned To Actual Populations Proportionally | — | NUnit 판정 |
| `MultipleBuildings_CannotEmployMoreThanEachGroupsLaborSupply` | Cannot Employ More Than Each Groups Labor Supply | — | NUnit 판정 |
| `DemographicDecline_TrimsEmploymentAndRemovedBuildingsReleaseWorkers` | Trims Employment And Removed Buildings Release Workers | — | NUnit 판정 |
| `WeeklyVacancies_GrowByAtMostFiftyAndPreserveExistingWorkers` | Grow By At Most Fifty And Preserve Existing Workers | — | NUnit 판정 |
| `ManagedWorkers_CannotBeAssignedDirectly` | Cannot Be Assigned Directly | — | NUnit 판정 |
| `InvalidForeignPopulation_RejectsBeforeAttachingEmployment` | Rejects Before Attaching Employment | — | NUnit 판정 |
| `CapacityReductionAndNoLabor_LeaveNoPhantomEmployment` | Leave No Phantom Employment | — | NUnit 판정 |
| `Wages_TransferExactlyOncePerWeekAndPreserveSupply` | Transfer Exactly Once Per Week And Preserve Supply | — | NUnit 판정 |
| `WageBudget_ClampsWorkersWithoutDebtAndKeepsMoneyForInputs` | Clamps Workers Without Debt And Keeps Money For Inputs | — | NUnit 판정 |
| `EmptyEmployer_CannotWorkWithoutPay` | Cannot Work Without Pay | — | NUnit 판정 |
| `ForeignLedger_RejectsWholePayrollWithoutChangingContractsOrMoney` | Rejects Whole Payroll Without Changing Contracts Or Money | — | NUnit 판정 |
| `InvalidWage_RejectsBeforeAnyPaymentAndCanRetry` | Rejects Before Any Payment And Can Retry | — | NUnit 판정 |
| `PaidWages_CanBuyEmployerOutputWithoutCreatingMoney` | Can Buy Employer Output Without Creating Money | — | NUnit 판정 |
| `ConstructionProgress_UsesActualEmploymentFraction` | Uses Actual Employment Fraction | — | NUnit 판정 |
| `AnnualAgeTransition_ImmediatelyRemovesExcessEmployment` | Immediately Removes Excess Employment | — | NUnit 판정 |
| `ManagedIndustrySubsidy_FundsEmployerWithoutCreatingWorkers` | Funds Employer Without Creating Workers | — | NUnit 판정 |
| `OverflowingCapacity_RejectsPayrollBeforeMutatingAnyAccount` | Rejects Payroll Before Mutating Any Account | — | NUnit 판정 |
| `ReconciliationAfterPayroll_CannotCreateUnpaidWorkers` | Cannot Create Unpaid Workers | — | NUnit 판정 |
| `Fund` | Fund 조건을 검사한다. | `long amount` | `object` |
| `ProcessWeek` | `Call<bool>(Get(province, "Employment"), "TryProcessWeek", week)` 값을 반환한다. | `long week` | `bool` |
| `AddPopulation` | Population 테스트 대상에 추가 | `string name`, `int count` | `object` |
| `AddBuilding` | Building 테스트 대상에 추가 | `string name`, `long capacity`, `long workers` | `object` |
| `Initialize` | Initialize 테스트 보조 작업을 처리한다. | — | — |
| `Reconcile` | `Call<object>(Get(province, "Employment"), "Reconcile")` 값을 반환한다. | — | — |
| `Workers` | Workers 테스트 보조 작업을 처리한다. | `object building`, `object pop` | `long` |

### SaveRoundTripTests

| 함수 | 개요 | 입력 | 출력 |
| --- | --- | --- | --- |
| `Static` | Static 테스트 보조 작업을 처리한다. | `string type`, `string method`, `params object[] args` | `object` |
| `Private` | Private 테스트 보조 작업을 처리한다. | `object target`, `string method`, `params object[] args` | `object` |
| `Global` | Global 테스트 보조 작업을 처리한다. | `string name` | `IDictionary` |
| `Field` | Field 테스트 보조 작업을 처리한다. | `object target`, `string name` | `object` |
| `ProvinceProduct` | `((IDictionary)Get(Get(Province, "market"), "Products"))[name]` 값을 반환한다. | `string name` | `object` |
| `Capture` | `Static("GameSaveState", "Capture", game, battle)` 값을 반환한다. | — | `object` |
| `Clone` | `JsonUtility.FromJson(JsonUtility.ToJson(data), data.GetType())` 값을 반환한다. | `object data` | `object` |
| `Apply` | Apply 테스트 보조 작업을 처리한다. | `object data` | — |
| `SetUp` | 테스트 전 데이터와 원래 값을 준비한다. | — | — |
| `TearDown` | 테스트에 사용한 상태를 정리하고 원래 값을 복원한다. | — | — |
| `FullWorld_RoundTripKeepsAllStateAndSharedReferences` | Round Trip Keeps All State And Shared References | — | NUnit 판정 |
| `MarketAndFactoryState_RoundTripsExactStatisticsAndSparseInputs` | Round Trips Exact Statistics And Sparse Inputs | — | NUnit 판정 |
| `Version1Fixture_MigratesMarketDefaultsAndEmptyFactoryInputs` | Migrates Market Defaults And Empty Factory Inputs | — | NUnit 판정 |
| `InvalidVersion2MarketStatistics_DoNotReplaceLiveWorld` | Do Not Replace Live World | `string field`, `int value`, `int requestedDemand` | NUnit 판정 |
| `InvalidFactoryInputInventory_DoesNotReplaceLiveWorld` | Does Not Replace Live World | `string productName`, `long quantity` | NUnit 판정 |
| `InvalidProductLots_DoNotReplaceLiveWorld` | Do Not Replace Live World | `string defect` | NUnit 판정 |
| `MalformedFactoryInputAmounts_DoNotReplaceLiveWorld` | Do Not Replace Live World | `string defect` | NUnit 판정 |
| `NullRequiredNestedCollections_DoNotReplaceLiveWorld` | Do Not Replace Live World | `string collection` | NUnit 판정 |
| `Version1Migration_RejectsMissingRequiredLegacyCollections` | Rejects Missing Required Legacy Collections | `string collection` | NUnit 판정 |
| `NationalProvinceOrder_IsPreservedForSubsequentSimulation` | Is Preserved For Subsequent Simulation | — | NUnit 판정 |
| `ResumedWeeklySimulation_MatchesUninterruptedEconomy` | Matches Uninterrupted Economy | — | NUnit 판정 |
| `PopulationAboveInt32_RoundTripsWithoutTruncation` | Round Trips Without Truncation | — | NUnit 판정 |
| `PrepareConstruction` | Prepare Construction 조건을 검사한다. | — | `object` |
| `RestoredMaterialBlockedContract_YieldsSlotToReadyContract` | Yields Slot To Ready Contract | — | NUnit 판정 |
| `PartialConstruction_ResumesAndSettlesExactlyOnce` | Resumes And Settles Exactly Once | — | NUnit 판정 |
| `PartialConstruction_CancellationReturnsTheSameMoneyAndMaterials` | Cancellation Returns The Same Money And Materials | — | NUnit 판정 |
| `ActiveBattle_RoundTripsAndUiRefreshDoesNotInflictDamage` | Round Trips And Ui Refresh Does Not Inflict Damage | — | NUnit 판정 |
| `InvalidLedger_DoesNotReplaceLiveWorldOrTracking` | Does Not Replace Live World Or Tracking | — | NUnit 판정 |
| `NewSlot` | Slot 테스트 인스턴스 생성 | — | `string` |
| `AddTwoInputFactory` | Two Input Factory 테스트 대상에 추가 | — | `object` |
| `Building` | Building 테스트 보조 작업을 처리한다. | `string typeName` | `object` |
| `RestoreInputInventory` | Input Inventory 테스트와 공유한 값 복원 | `object building`, `IReadOnlyDictionary<string, long> inventory` | — |
| `InputInventory` | Input Inventory 테스트 보조 작업을 처리한다. | `object building` | `Dictionary<string, long>` |
| `AssertRestoreRejectsWithoutPublishing` | Restore Rejects Without Publishing 기대 조건 검사 | `object snapshot`, `object before` | — |
| `Amount` | `amount` 값을 반환한다. | `string key`, `long value` | `object` |
| `SavedAccountId` | `(string)Get(((IList)Get(snapshot, "accounts"))[0], "id")` 값을 반환한다. | `object snapshot` | `string` |
| `SavedNation` | Saved Nation 테스트 보조 작업을 처리한다. | `object snapshot`, `string nationName` | `object` |
| `SavedProvince` | Saved Province 테스트 보조 작업을 처리한다. | `object snapshot`, `string provinceName` | `object` |
| `SavedProduct` | Saved Product 테스트 보조 작업을 처리한다. | `object snapshot`, `string productName` | `object` |
| `SavedBuilding` | Saved Building 테스트 보조 작업을 처리한다. | `object snapshot`, `string provinceName`, `string buildingType` | `object` |
| `Version1Fixture` | Version1 Fixture 테스트 보조 작업을 처리한다. | `string json` | `string` |
| `FileSave_OverwriteKeepsBackupAndLoadsSuccessfully` | Overwrite Keeps Backup And Loads Successfully | — | NUnit 판정 |
| `SaveSummaryAndDelete_UsePlayerNationAndRemoveAllSlotFiles` | Use Player Nation And Remove All Slot Files | — | NUnit 판정 |
| `FailedSave_PreservesExistingFileAndSelectedSlot` | Preserves Existing File And Selected Slot | — | NUnit 판정 |
| `NeutralProvince_KeepsLocalCurrencyTreasuryAndPayroll` | Keeps Local Currency Treasury And Payroll | — | NUnit 판정 |
| `NewSession_ClearsOldConstructionTrackingAndRegimentIds` | Clears Old Construction Tracking And Regiment Ids | — | NUnit 판정 |
| `InvalidFileName_IsRejected` | Is Rejected | `string name` | NUnit 판정 |
| `MissingOldAndCorruptFiles_AreRejectedWithoutChangingSession` | Are Rejected Without Changing Session | — | NUnit 판정 |

### ReflectionTestHelpers

| 함수 | 개요 | 입력 | 출력 |
| --- | --- | --- | --- |
| `ReflectionTestHelpers.Find` | Find 조건을 검사한다. | `string name` | `Type` |
| `ReflectionTestHelpers.New` | `Activator.CreateInstance(Find(name), args)` 값을 반환한다. | `string name`, `params object[] args` | `object` |
| `ReflectionTestHelpers.Get` | Get 조건을 검사한다. | `object instance`, `string name` | `object` |
| `ReflectionTestHelpers.Set` | Set 조건을 검사한다. | `object instance`, `string name`, `object value` | — |
| `ReflectionTestHelpers.SetWorkersBeforeEmployment` | Workers Before Employment 테스트 값 설정 | `object building`, `long workers` | — |
| `ReflectionTestHelpers.Call<T>` | 지정한 인스턴스 메서드를 리플렉션으로 호출한다. | `object instance`, `string name`, `params object[] args` | `T` |
| `TestEconomyFactory.NewNation` | Nation 테스트 인스턴스 생성 | `string name`, `long openingBalance` | `object` |
| `TestEconomyFactory.NewProvince` | Province 테스트 인스턴스 생성 | `int id`, `string name` | `object` |
| `TestEconomyFactory.AddPop` | Pop 테스트 대상에 추가 | `object province`, `long property`, `double livingStandard` | `object` |
| `TestEconomyFactory.AddBuilding` | Building 테스트 대상에 추가 | `object province`, `string typeName`, `int level`, `long initialCapital` | `object` |
| `TestEconomyFactory.GetOnlyBuilding` | Only Building 테스트 값 조회 | `object province` | `object` |
| `TestEconomyFactory.ListOf` | 실행 중 확인한 타입의 제네릭 목록을 구성한다. | `string runtimeType`, `params object[] values` | `object` |
