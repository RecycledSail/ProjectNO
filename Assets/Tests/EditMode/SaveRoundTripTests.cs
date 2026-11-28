using System;
using System.Collections;
using System.Collections.Generic;
using System.IO;
using System.Linq;
using System.Reflection;
using System.Text.RegularExpressions;
using NUnit.Framework;
using UnityEngine;
using UnityEngine.TestTools;
using static ReflectionTestHelpers;

public class SaveRoundTripTests
{
    private GameObject gameObject, battleObject;
    private object game, battle;
    private readonly List<string> files = new();

    private static object Static(string type, string method, params object[] args) => Find(type)
        .GetMethods(BindingFlags.Public | BindingFlags.Static).Single(m => m.Name == method && m.GetParameters().Length == args.Length)
        .Invoke(null, args);
    private static object Private(object target, string method, params object[] args) => target.GetType()
        .GetMethod(method, BindingFlags.NonPublic | BindingFlags.Instance).Invoke(target, args);
    private static IDictionary Global(string name) => (IDictionary)Find("GlobalVariables").GetField(name).GetValue(null);
    private static object Field(object target, string name) => target.GetType()
        .GetField(name, BindingFlags.Instance | BindingFlags.NonPublic).GetValue(target);
    private object Nation => ((IDictionary)Get(game, "nations"))["Nation1"];
    private object Province => ((IDictionary)Get(game, "provinces"))["Bebino"];
    private object ProvinceProduct(string name) =>
        ((IDictionary)Get(Get(Province, "market"), "Products"))[name];
    private object Capture() => Static("GameSaveState", "Capture", game, battle);
    private static object Clone(object data) => JsonUtility.FromJson(JsonUtility.ToJson(data), data.GetType());
    private void Apply(object data) => Call<object>(Static("GameSaveState", "Restore", Clone(data)), "Apply", game, battle);

    [SetUp]
    public void SetUp()
    {
        Static("GlobalVariables", "LoadData");
        gameObject = new GameObject("Save test game");
        game = gameObject.AddComponent(Find("GameManager"));
        Private(game, "Awake");
        Set(game, "users", TestEconomyFactory.ListOf("User"));
        var engine = gameObject.AddComponent(Find("EconomicEngine"));
        game.GetType().GetField("economicEngine", BindingFlags.NonPublic | BindingFlags.Instance).SetValue(game, engine);
        battle = Find("BattleManager").GetProperty("Instance").GetValue(null);
        battleObject = ((Component)battle).gameObject;
        Private(battle, "Awake");
        Private(game, "StartNewGame", "Nation1");
        Set(game, "dayoftheWeek", 6);
        Call<object>(game, "SetGameSpeed", 4);
        Call<object>(game, "TogglePause");
    }

    [TearDown]
    public void TearDown()
    {
        if (battleObject != null) UnityEngine.Object.DestroyImmediate(battleObject);
        if (gameObject != null) UnityEngine.Object.DestroyImmediate(gameObject);
        foreach (string path in files)
            foreach (string suffix in new[] { "", ".bak", ".tmp" })
                if (File.Exists(path + suffix)) File.Delete(path + suffix);
        files.Clear();
        Find("GlobalVariables").GetField("saveFileName").SetValue(null, null);
        Static("GlobalVariables", "LoadData");
    }

    [Test]
    public void FullWorld_RoundTripKeepsAllStateAndSharedReferences()
    {
        Set(Province, "road", 1);
        Private(game, "ProcessWeeklyEvents");
        object budget = Get(Nation, "governmentBudget");
        Set(Get(budget, "Policy"), "ResearchFund", 123L);
        Set(Get(budget, "Policy"), "RealEstateFund", 321L);
        ((IDictionary)Get(Get(budget, "Policy"), "IndustrySubsidy"))["WheatField"] = 789L;
        object snapshot = Capture();
        string before = JsonUtility.ToJson(snapshot);
        object oldProvince = Province;
        Apply(snapshot);
        Assert.That(JsonUtility.ToJson(Capture()), Is.EqualTo(before));
        Assert.That(Province, Is.Not.SameAs(oldProvince));
        Assert.That(Global("PROVINCES")["Bebino"], Is.SameAs(Province));
        Assert.That(Get(Province, "nation"), Is.SameAs(Nation));
        Assert.That(Get(Province, "ActiveLedger"), Is.SameAs(Get(Nation, "Ledger")));
        Assert.That(Get(Get(game, "player"), "nation"), Is.SameAs(Nation));
        Assert.That(Get(game, "paused"), Is.True);
        Assert.That(Get(game, "dayoftheWeek"), Is.EqualTo(6));
    }

    [Test]
    public void MarketAndFactoryState_RoundTripsExactStatisticsAndSparseInputs()
    {
        object factory = AddTwoInputFactory();
        RestoreInputInventory(factory, new Dictionary<string, long>
        {
            ["Iron"] = 37L,
            ["Wood"] = 11L,
        });
        object product = ProvinceProduct("Iron");
        Set(product, "Price", 45);
        Set(product, "LastPrice", 40);
        Set(product, "LastDemand", 12);
        Set(product, "LastSupply", 9);
        Set(product, "RequestedDemand", 17);
        Set(product, "UnmetDemand", 5);
        Set(product, "LastClearingPrice", 42);

        Apply(Capture());

        object restoredProduct = ProvinceProduct("Iron");
        Assert.That(Get(restoredProduct, "Price"), Is.EqualTo(45));
        Assert.That(Get(restoredProduct, "LastPrice"), Is.EqualTo(40));
        Assert.That(Get(restoredProduct, "LastDemand"), Is.EqualTo(12));
        Assert.That(Get(restoredProduct, "LastSupply"), Is.EqualTo(9));
        Assert.That(Get(restoredProduct, "RequestedDemand"), Is.EqualTo(17));
        Assert.That(Get(restoredProduct, "UnmetDemand"), Is.EqualTo(5));
        Assert.That(Get(restoredProduct, "LastClearingPrice"), Is.EqualTo(42));
        Assert.That(InputInventory(Building("SwordSmith")), Is.EqualTo(
            new Dictionary<string, long> { ["Iron"] = 37L, ["Wood"] = 11L }));
    }

    [Test]
    public void Version1Fixture_MigratesMarketDefaultsAndEmptyFactoryInputs()
    {
        object factory = AddTwoInputFactory();
        RestoreInputInventory(factory, new Dictionary<string, long>
        {
            ["Iron"] = 29L,
            ["Wood"] = 7L,
        });
        object product = ProvinceProduct("Iron");
        Set(product, "Price", 23);
        Set(product, "LastPrice", 19);
        Set(product, "LastDemand", 7);
        Set(product, "LastSupply", 8);
        Set(product, "RequestedDemand", 11);
        Set(product, "UnmetDemand", 4);
        Set(product, "LastClearingPrice", 21);

        string json = Version1Fixture(JsonUtility.ToJson(Capture()));
        Assert.That(json, Does.Contain("\"version\":1"));
        Assert.That(json, Does.Not.Contain("\"requestedDemand\""));
        Assert.That(json, Does.Not.Contain("\"unmetDemand\""));
        Assert.That(json, Does.Not.Contain("\"lastClearingPrice\""));
        Assert.That(json, Does.Not.Contain("\"inputInventory\""));
        string slot = NewSlot();
        File.WriteAllText(files.Last(), json);
        object oldProvince = Province;

        Assert.That(Static("SaveManager", "TryLoad", slot), Is.True);

        Assert.That(Province, Is.Not.SameAs(oldProvince));
        object restoredProduct = ProvinceProduct("Iron");
        Assert.That(Get(restoredProduct, "RequestedDemand"), Is.EqualTo(7));
        Assert.That(Get(restoredProduct, "UnmetDemand"), Is.Zero);
        Assert.That(Get(restoredProduct, "LastClearingPrice"), Is.EqualTo(23));
        Assert.That(InputInventory(Building("SwordSmith")), Is.Empty);
    }

    [TestCase("requestedDemand", -1, 0)]
    [TestCase("unmetDemand", -1, 0)]
    [TestCase("unmetDemand", 2, 1)]
    [TestCase("lastClearingPrice", -1, 0)]
    public void InvalidVersion2MarketStatistics_DoNotReplaceLiveWorld(
        string field,
        int value,
        int requestedDemand)
    {
        object before = Province;
        object snapshot = Capture();
        object savedProduct = SavedProduct(snapshot, "Iron");
        Set(savedProduct, "requestedDemand", requestedDemand);
        Set(savedProduct, field, value);

        TargetInvocationException exception = Assert.Throws<TargetInvocationException>(
            () => Static("GameSaveState", "Restore", snapshot));

        Assert.That(exception.InnerException, Is.TypeOf<InvalidDataException>());
        Assert.That(Province, Is.SameAs(before));
        Assert.That(Global("PROVINCES")["Bebino"], Is.SameAs(before));
    }

    [TestCase("missing-product", 1L)]
    [TestCase("Iron", -1L)]
    public void InvalidFactoryInputInventory_DoesNotReplaceLiveWorld(
        string productName,
        long quantity)
    {
        AddTwoInputFactory();
        object before = Province;
        object snapshot = Capture();
        object savedBuilding = SavedBuilding(snapshot, "Bebino", "SwordSmith");
        IList inputs = (IList)Get(savedBuilding, "inputInventory");
        object amount = Activator.CreateInstance(Find("SaveManager+AmountData"));
        Set(amount, "key", productName);
        Set(amount, "value", quantity);
        inputs.Add(amount);

        TargetInvocationException exception = Assert.Throws<TargetInvocationException>(
            () => Static("GameSaveState", "Restore", snapshot));

        Assert.That(exception.InnerException, Is.TypeOf<InvalidDataException>());
        Assert.That(Province, Is.SameAs(before));
        Assert.That(Global("PROVINCES")["Bebino"], Is.SameAs(before));
    }

    [TestCase("duplicate")]
    [TestCase("null")]
    [TestCase("blank-key")]
    [TestCase("overflow")]
    [TestCase("zero")]
    [TestCase("negative")]
    public void InvalidProductLots_DoNotReplaceLiveWorld(string defect)
    {
        object before = Province;
        object snapshot = Capture();
        IList lots = (IList)Get(SavedProduct(snapshot, "Iron"), "lots");
        string accountId = SavedAccountId(snapshot);
        switch (defect)
        {
            case "duplicate":
                lots.Add(Amount(accountId, 1L));
                lots.Add(Amount(accountId, 2L));
                break;
            case "null": lots.Add(null); break;
            case "blank-key": lots.Add(Amount("", 1L)); break;
            case "overflow": lots.Add(Amount(accountId, (long)int.MaxValue + 1L)); break;
            case "zero": lots.Add(Amount(accountId, 0L)); break;
            case "negative": lots.Add(Amount(accountId, -1L)); break;
        }

        AssertRestoreRejectsWithoutPublishing(snapshot, before);
    }

    [TestCase("duplicate")]
    [TestCase("null")]
    public void MalformedFactoryInputAmounts_DoNotReplaceLiveWorld(string defect)
    {
        AddTwoInputFactory();
        object before = Province;
        object snapshot = Capture();
        IList inputs = (IList)Get(SavedBuilding(snapshot, "Bebino", "SwordSmith"), "inputInventory");
        if (defect == "duplicate")
        {
            inputs.Add(Amount("Iron", 1L));
            inputs.Add(Amount("Iron", 2L));
        }
        else inputs.Add(null);

        AssertRestoreRejectsWithoutPublishing(snapshot, before);
    }

    [TestCase("nation-market")]
    [TestCase("province-market")]
    [TestCase("product-lots")]
    [TestCase("province-buildings")]
    [TestCase("building-inputs")]
    public void NullRequiredNestedCollections_DoNotReplaceLiveWorld(string collection)
    {
        AddTwoInputFactory();
        object before = Province;
        object snapshot = Capture();
        object province = SavedProvince(snapshot, "Bebino");
        switch (collection)
        {
            case "nation-market": Set(SavedNation(snapshot, "Nation1"), "market", null); break;
            case "province-market": Set(province, "market", null); break;
            case "product-lots": Set(SavedProduct(snapshot, "Iron"), "lots", null); break;
            case "province-buildings": Set(province, "buildings", null); break;
            case "building-inputs": Set(SavedBuilding(snapshot, "Bebino", "SwordSmith"), "inputInventory", null); break;
        }

        AssertRestoreRejectsWithoutPublishing(snapshot, before);
    }

    [TestCase("market")]
    [TestCase("buildings")]
    public void Version1Migration_RejectsMissingRequiredLegacyCollections(string collection)
    {
        object before = Province;
        object snapshot = Capture();
        Set(snapshot, "version", 1);
        object province = SavedProvince(snapshot, "Bebino");
        Set(province, collection, null);

        MethodInfo migrate = Find("SaveManager").GetMethod(
            "MigrateVersion1To2", BindingFlags.Static | BindingFlags.NonPublic);
        TargetInvocationException exception = Assert.Throws<TargetInvocationException>(
            () => migrate.Invoke(null, new object[] { snapshot }));

        Assert.That(exception.InnerException, Is.TypeOf<InvalidDataException>());
        Assert.That(Province, Is.SameAs(before));
        Assert.That(Global("PROVINCES")["Bebino"], Is.SameAs(before));
    }

    [Test]
    public void NationalProvinceOrder_IsPreservedForSubsequentSimulation()
    {
        IList owned = (IList)Get(Nation, "provinces");
        object first = owned[0];
        owned.RemoveAt(0);
        owned.Add(first);
        string[] order = owned.Cast<object>().Select(p => (string)Get(p, "name")).ToArray();
        Apply(Capture());
        Assert.That(((IEnumerable)Get(Nation, "provinces")).Cast<object>().Select(p => (string)Get(p, "name")), Is.EqualTo(order));
    }

    [Test]
    public void ResumedWeeklySimulation_MatchesUninterruptedEconomy()
    {
        Private(game, "ProcessWeeklyEvents");
        object checkpoint = Capture();
        Private(game, "ProcessWeeklyEvents");
        string uninterrupted = JsonUtility.ToJson(Capture());
        Apply(checkpoint);
        Private(game, "ProcessWeeklyEvents");
        Assert.That(JsonUtility.ToJson(Capture()), Is.EqualTo(uninterrupted));
    }

    [Test]
    public void PopulationAboveInt32_RoundTripsWithoutTruncation()
    {
        object pop = ((IList)Get(Province, "provinceEthnicPops"))[0];
        Set(((IList)Get(pop, "ageGroups"))[0], "agepopulation", 3_000_000_000L);
        long total = ((IEnumerable)Get(pop, "ageGroups")).Cast<object>().Sum(a => (long)Get(a, "agepopulation"));
        Set(pop, "population", total);
        Call<object>(Province, "InitializePopulation");
        Apply(Capture());
        Assert.That(Get(Province, "population"), Is.EqualTo(total));
    }

    private object PrepareConstruction()
    {
        object mandate = Call<object>(Nation, "PlaceConstructionMandate", Global("BUILDING_TYPE")["WheatField"], Province);
        Assert.That(mandate, Is.Not.Null);
        IDictionary products = (IDictionary)Get(Get(Province, "market"), "Products");
        Set(products["Wood"], "Price", 1);
        Call<object>(products["Wood"], "AddSupply", Get(Nation, "Account"), 800);
        Assert.That(Static("ConstructionProcurement", "TryProcessMarket", TestEconomyFactory.ListOf("ConstructionMandate", mandate),
            products, Get(Nation, "Ledger")), Is.True);
        Assert.That(Call<double>(mandate, "ApplyManhours", 5d), Is.EqualTo(5d));
        return mandate;
    }

    [Test]
    public void RestoredMaterialBlockedContract_YieldsSlotToReadyContract()
    {
        object paper = Call<object>(Nation, "PlaceConstructionMandate", Global("BUILDING_TYPE")["PaperShop"], Province);
        object wheat = Call<object>(Nation, "PlaceConstructionMandate", Global("BUILDING_TYPE")["WheatField"], Province);
        Assert.That(Get(paper, "Status").ToString(), Is.EqualTo("Assigned"));
        Assert.That(Get(wheat, "Status").ToString(), Is.EqualTo("Requested"));

        IDictionary products = (IDictionary)Get(Get(Province, "market"), "Products");
        Set(products["Wood"], "Price", 1);
        Call<object>(products["Wood"], "AddSupply", Get(Nation, "Account"), 800);
        Assert.That(Static("ConstructionProcurement", "TryProcessMarket", TestEconomyFactory.ListOf("ConstructionMandate", wheat),
            products, Get(Nation, "Ledger")), Is.True);
        Assert.That(Get(wheat, "CanStart"), Is.True);

        Apply(Capture());
        Private(game, "ProcessWeeklyEvents");

        var mandates = ((IEnumerable)Get(Nation, "ConstructionMandates")).Cast<object>().ToArray();
        Assert.That(Get(mandates[0], "Status").ToString(), Is.EqualTo("Requested"));
        Assert.That(Get(mandates[0], "AssignedCompany"), Is.Null);
        Assert.That(Get(mandates[0], "RemainingManhours"), Is.EqualTo(90d));
        Assert.That(Get(mandates[1], "AssignedCompany"), Is.Not.Null);
        Assert.That(Get(mandates[1], "RemainingManhours"), Is.LessThan(40d));
        Apply(Capture());
    }

    [Test]
    public void PartialConstruction_ResumesAndSettlesExactlyOnce()
    {
        object mandate = PrepareConstruction();
        object checkpoint = Capture();
        Call<double>(mandate, "ApplyManhours", 100d);
        string completed = JsonUtility.ToJson(Capture());
        Apply(checkpoint);
        mandate = ((IEnumerable)Get(Nation, "ConstructionMandates")).Cast<object>().Single();
        Assert.That(Get(mandate, "RemainingManhours"), Is.EqualTo(35d));
        Call<double>(mandate, "ApplyManhours", 100d);
        Assert.That(JsonUtility.ToJson(Capture()), Is.EqualTo(completed));
        Assert.That(Call<double>(mandate, "ApplyManhours", 100d), Is.Zero);
        Apply(Capture()); // Terminal escrow and stale company slot must also round-trip.
    }

    [Test]
    public void PartialConstruction_CancellationReturnsTheSameMoneyAndMaterials()
    {
        object mandate = PrepareConstruction();
        object checkpoint = Capture();
        Assert.That(Call<bool>(mandate, "Cancel"), Is.True);
        string cancelled = JsonUtility.ToJson(Capture());
        Apply(checkpoint);
        mandate = ((IEnumerable)Get(Nation, "ConstructionMandates")).Cast<object>().Single();
        Assert.That(Call<bool>(mandate, "Cancel"), Is.True);
        Assert.That(JsonUtility.ToJson(Capture()), Is.EqualTo(cancelled));
        Apply(Capture());
    }

    [Test]
    public void ActiveBattle_RoundTripsAndUiRefreshDoesNotInflictDamage()
    {
        object enemy = ((IDictionary)Get(game, "nations"))["Nation2"];
        object regiment = ((IList)Get(enemy, "regiments"))[0];
        Set(regiment, "location", Province);
        Private(battle, "UpdateBattleEvent");
        Assert.That(((IDictionary)Field(battle, "battleInProvinces")).Count, Is.GreaterThan(0));
        object checkpoint = Capture();
        Apply(checkpoint);
        Call<object>(Get(game, "dayUIEvent"), "Invoke");
        Assert.That(JsonUtility.ToJson(Capture()), Is.EqualTo(JsonUtility.ToJson(checkpoint)));
        Private(battle, "UpdateBattleEvent");
        Assert.That(JsonUtility.ToJson(Capture()), Is.Not.EqualTo(JsonUtility.ToJson(checkpoint)));
    }

    [Test]
    public void InvalidLedger_DoesNotReplaceLiveWorldOrTracking()
    {
        PrepareConstruction();
        object before = Province;
        int nextId = (int)Find("Regiment").GetField("global_id").GetValue(null);
        object snapshot = Capture();
        object ledger = ((IList)Get(snapshot, "ledgers"))[0];
        Set(ledger, "supply", (long)Get(ledger, "supply") + 1);
        Assert.Throws<TargetInvocationException>(() => Static("GameSaveState", "Restore", snapshot));
        Assert.That(Province, Is.SameAs(before));
        Assert.That(Global("PROVINCES")["Bebino"], Is.SameAs(before));
        Assert.That(Find("Regiment").GetField("global_id").GetValue(null), Is.EqualTo(nextId));
    }

    private string NewSlot()
    {
        string name = "save-test-" + Guid.NewGuid().ToString("N");
        files.Add((string)Static("SaveManager", "GetSavePath", name));
        return name;
    }

    private object AddTwoInputFactory()
    {
        MethodInfo create = Find("BuildingFactory").GetMethod("TryCreateAndRegister");
        object[] arguments = { Global("BUILDING_TYPE")["SwordSmith"], Province, null };
        Assert.That((bool)create.Invoke(null, arguments), Is.True);
        return arguments[2];
    }

    private object Building(string typeName) =>
        ((IDictionary)Get(Province, "buildings")).Values.Cast<object>().Single(building =>
            (string)Get(Get(building, "buildingType"), "name") == typeName);

    private static void RestoreInputInventory(
        object building,
        IReadOnlyDictionary<string, long> inventory)
    {
        MethodInfo restore = building.GetType().GetMethod(
            "RestoreInputInventory", BindingFlags.Instance | BindingFlags.NonPublic);
        Assert.That(restore, Is.Not.Null);
        restore.Invoke(building, new object[] { inventory });
    }

    private static Dictionary<string, long> InputInventory(object building) =>
        ((IEnumerable)Get(building, "InputInventory")).Cast<object>().ToDictionary(
            entry => (string)Get(entry, "Key"),
            entry => (long)Get(entry, "Value"));

    private void AssertRestoreRejectsWithoutPublishing(object snapshot, object before)
    {
        TargetInvocationException exception = Assert.Throws<TargetInvocationException>(
            () => Static("GameSaveState", "Restore", snapshot));
        Assert.That(exception.InnerException, Is.TypeOf<InvalidDataException>());
        Assert.That(Province, Is.SameAs(before));
        Assert.That(Global("PROVINCES")["Bebino"], Is.SameAs(before));
    }

    private static object Amount(string key, long value)
    {
        object amount = Activator.CreateInstance(Find("SaveManager+AmountData"));
        Set(amount, "key", key);
        Set(amount, "value", value);
        return amount;
    }

    private static string SavedAccountId(object snapshot) =>
        (string)Get(((IList)Get(snapshot, "accounts"))[0], "id");

    private static object SavedNation(object snapshot, string nationName) =>
        ((IEnumerable)Get(snapshot, "nations")).Cast<object>().Single(item =>
            (string)Get(item, "name") == nationName);

    private static object SavedProvince(object snapshot, string provinceName) =>
        ((IEnumerable)Get(snapshot, "provinces")).Cast<object>().Single(item =>
            (string)Get(item, "name") == provinceName);

    private static object SavedProduct(object snapshot, string productName)
    {
        object province = SavedProvince(snapshot, "Bebino");
        return ((IEnumerable)Get(province, "market")).Cast<object>().Single(item =>
            (string)Get(item, "name") == productName);
    }

    private static object SavedBuilding(
        object snapshot,
        string provinceName,
        string buildingType)
    {
        object province = SavedProvince(snapshot, provinceName);
        return ((IEnumerable)Get(province, "buildings")).Cast<object>().Single(item =>
            (string)Get(item, "type") == buildingType);
    }

    private static string Version1Fixture(string json)
    {
        string fixture = Regex.Replace(json, ",\"inputInventory\":\\[[^\\]]*\\]", string.Empty);
        fixture = Regex.Replace(fixture,
            ",\"(requestedDemand|unmetDemand|lastClearingPrice)\":-?[0-9]+", string.Empty);
        return new Regex("\"version\":[0-9]+").Replace(
            fixture, "\"version\":1", 1);
    }

    [Test]
    public void FileSave_OverwriteKeepsBackupAndLoadsSuccessfully()
    {
        string slot = NewSlot();
        Assert.That(Static("SaveManager", "TrySave", slot), Is.True);
        string first = File.ReadAllText(files.Last());
        Set(game, "day", 2);
        Assert.That(Static("SaveManager", "TrySave", slot), Is.True);
        Assert.That(File.ReadAllText(files.Last() + ".bak"), Is.EqualTo(first));
        Set(game, "day", 9);
        Assert.That(Static("SaveManager", "TryLoad", slot), Is.True);
        Assert.That(Get(game, "day"), Is.EqualTo(2));
    }

    [Test]
    public void SaveSummaryAndDelete_UsePlayerNationAndRemoveAllSlotFiles()
    {
        string slot = NewSlot();
        Set(Nation, "GDP", 123456L);
        Set(game, "year", 1901);
        Assert.That(Static("SaveManager", "TrySave", slot), Is.True);

        object[] summaryArguments = { slot, null };
        MethodInfo summaryMethod = Find("SaveManager").GetMethod("TryGetSummary");
        Assert.That((bool)summaryMethod.Invoke(null, summaryArguments), Is.True);
        Assert.That(Get(summaryArguments[1], "NationName"), Is.EqualTo("Nation1"));
        Assert.That(Get(summaryArguments[1], "GDP"), Is.EqualTo(123456L));
        Assert.That(Get(summaryArguments[1], "Year"), Is.EqualTo(1901));

        File.WriteAllText(files.Last() + ".bak", "backup");
        File.WriteAllText(files.Last() + ".tmp", "temporary");
        Assert.That(Static("SaveManager", "TryDelete", slot), Is.True);
        Assert.That(File.Exists(files.Last()), Is.False);
        Assert.That(File.Exists(files.Last() + ".bak"), Is.False);
        Assert.That(File.Exists(files.Last() + ".tmp"), Is.False);
        Assert.That(Find("GlobalVariables").GetField("saveFileName").GetValue(null), Is.Null);
    }

    [Test]
    public void FailedSave_PreservesExistingFileAndSelectedSlot()
    {
        string slot = NewSlot();
        Assert.That(Static("SaveManager", "TrySave", slot), Is.True);
        string original = File.ReadAllText(files.Last());
        object ledger = Get(Nation, "Ledger");
        Set(Nation, "Ledger", null);
        LogAssert.Expect(LogType.Error, new Regex("저장 실패"));
        Assert.That(Static("SaveManager", "TrySave", slot), Is.False);
        Assert.That(File.ReadAllText(files.Last()), Is.EqualTo(original));
        Assert.That(Find("GlobalVariables").GetField("saveFileName").GetValue(null), Is.EqualTo(slot));
        Set(Nation, "Ledger", ledger);
    }

    [Test]
    public void NeutralProvince_KeepsLocalCurrencyTreasuryAndPayroll()
    {
        object neutral = ((IDictionary)Get(game, "provinces"))["Tarantsusi"];
        object checkpoint = Capture();
        long balance = (long)Get(Get(neutral, "LocalTreasuryAccount"), "Balance");
        Apply(checkpoint);
        neutral = ((IDictionary)Get(game, "provinces"))["Tarantsusi"];
        Assert.That(Get(neutral, "nation"), Is.Null);
        Assert.That(Get(neutral, "ActiveLedger"), Is.SameAs(Get(neutral, "LocalLedger")));
        Assert.That(Get(Get(neutral, "LocalTreasuryAccount"), "Balance"), Is.EqualTo(balance));
        Assert.That(Call<bool>(Get(neutral, "Employment"), "TryProcessWeek", 1L), Is.True);
    }

    [Test]
    public void NewSession_ClearsOldConstructionTrackingAndRegimentIds()
    {
        PrepareConstruction();
        Static("GlobalVariables", "LoadData");
        var tracking = (IDictionary)Find("ConstructionMandate").GetField("ActiveByProvince", BindingFlags.NonPublic | BindingFlags.Static)
            .GetValue(null);
        Assert.That(tracking.Count, Is.Zero);
        int count = Global("NATIONS").Values.Cast<object>().Sum(n => ((IList)Get(n, "regiments")).Count);
        Assert.That(Find("Regiment").GetField("global_id").GetValue(null), Is.EqualTo(count));
    }

    [TestCase("")]
    [TestCase("../escape")]
    [TestCase("folder/name")]
    [TestCase("bad:name")]
    public void InvalidFileName_IsRejected(string name)
    {
        Assert.Throws<TargetInvocationException>(() => Static("SaveManager", "GetSavePath", name));
    }

    [Test]
    public void MissingOldAndCorruptFiles_AreRejectedWithoutChangingSession()
    {
        string slot = NewSlot();
        object before = Province;
        foreach (string json in new[] { null, "{\"provinces\":[],\"nations\":[]}", "not-json" })
        {
            if (json != null) File.WriteAllText(files.Last(), json);
            LogAssert.Expect(LogType.Error, new Regex("불러오기 실패"));
            Assert.That(Static("SaveManager", "TryLoad", slot), Is.False);
            Assert.That(Province, Is.SameAs(before));
        }
    }
}
