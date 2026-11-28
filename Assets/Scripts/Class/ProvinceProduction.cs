using System;
using System.Collections.Generic;
using System.Linq;

internal static class ProvinceProduction
{
    internal static void Run(Province province)
    {
        BaseProduction(province);
        BuildingProduction(province.market, province.buildings);
    }

    /// <summary>
    /// 프로빈스에 자체적으로 달려 있는 기본 생산
    /// 아무리 빈약한 프로빈스여도 이 생산량만큼은 기본으로 가지게 됨
    /// 매 주 실행
    /// </summary>
    private static void BaseProduction(Province province)
    {
        ProvinceMarket market = province.market;
        if (market == null || province.population <= 0 || province.provinceEthnicPops.Count == 0)
            return;

        Dictionary<ProvinceEthnicPop, long> populationWeights = province.provinceEthnicPops.ToDictionary(
            pep => pep,
            pep => pep.population);
        Dictionary<ProvinceEthnicPop, long> productionByPopulation = ProportionalAllocator.Allocate(
            100,
            populationWeights,
            pep => pep.Account.Id);

        foreach (string prodName in GlobalVariables.CATEGORIES["basic_food"])
        {
            ProductState ps;
            if (market.Products.TryGetValue(prodName, out ps))
            {
                foreach (KeyValuePair<ProvinceEthnicPop, long> share in productionByPopulation)
                {
                    if (share.Value > 0)
                        ps.AddSupply(share.Key.Account, checked((int)share.Value));
                }
            }
        }
    }

    private static void BuildingProduction(
        ProvinceMarket market, Dictionary<BuildingType, Building> buildings)
    {
        if (market == null || buildings == null) return;

        foreach (Building building in buildings.Values)
        {
            if (building == null || building.level <= 0 || building.currentWorkers <= 0)
                continue;

            try
            {
                double scale;
                Building.PreparedInputConsumption inputConsumption = null;
                if (building.HasInputRecipe)
                {
                    if (building.buildingType.workerNeeded <= 0)
                        continue;

                    long workerUnits = building.currentWorkers / building.buildingType.workerNeeded;
                    if (workerUnits <= 0 ||
                        !building.TryPrepareInputConsumption(
                            workerUnits,
                            out long completeUnits,
                            out inputConsumption) ||
                        completeUnits <= 0)
                    {
                        continue;
                    }

                    scale = completeUnits;
                }
                else
                {
                    scale = building.ProduceItem();
                    if (scale <= 0.0)
                        continue;
                }

                if (!TryPrepareBuildingOutputs(market, building, scale, out List<BuildingOutputPlan> outputs) ||
                    outputs.Count == 0)
                {
                    continue;
                }

                if (inputConsumption != null && !inputConsumption.Commit())
                    continue;

                AddBuildingOutputs(market, outputs);
            }
            catch (OverflowException)
            {
                // Invalid recipe arithmetic must not escape a void production cycle.
            }
        }
    }

    private static bool TryPrepareBuildingOutputs(
        ProvinceMarket market,
        Building building,
        double scale,
        out List<BuildingOutputPlan> outputs)
    {
        outputs = new List<BuildingOutputPlan>();
        if (building?.Account == null || building.buildingType?.produceItems == null)
            return false;

        try
        {
            foreach (var produceItem in building.buildingType.produceItems)
            {
                if (produceItem.Value <= 0)
                    continue;

                if (string.IsNullOrEmpty(produceItem.Key))
                    return false;

                int amount = checked((int)Math.Floor(produceItem.Value * scale));
                if (amount <= 0)
                    continue;

                bool isNewProduct = !market.Products.TryGetValue(produceItem.Key, out ProductState product);
                if (isNewProduct)
                {
                    int basePrice = GlobalVariables.PRODUCTS.TryGetValue(produceItem.Key, out Products productData)
                        ? productData.InitialPrice
                        : 1;
                    product = new ProductState(produceItem.Key, basePrice);
                }

                _ = checked(product.LastSupply + amount);
                product.Inventory.ValidateCanReceive(new Dictionary<MoneyAccount, int>
                {
                    [building.Account] = amount
                });
                outputs.Add(new BuildingOutputPlan(
                    produceItem.Key,
                    product,
                    amount,
                    isNewProduct,
                    building.Account));
            }

            return true;
        }
        catch (OverflowException)
        {
            outputs = null;
            return false;
        }
        catch (ArgumentException)
        {
            outputs = null;
            return false;
        }
        catch (InvalidOperationException)
        {
            outputs = null;
            return false;
        }
    }

    private static void AddBuildingOutputs(
        ProvinceMarket market, IReadOnlyList<BuildingOutputPlan> outputs)
    {
        foreach (BuildingOutputPlan output in outputs)
        {
            if (output.IsNewProduct)
                market.Products.Add(output.ProductName, output.Product);

            output.Product.AddSupply(output.Owner, output.Amount);
        }
    }

    private sealed class BuildingOutputPlan
    {
        public string ProductName { get; }
        public ProductState Product { get; }
        public int Amount { get; }
        public bool IsNewProduct { get; }
        public MoneyAccount Owner { get; }

        public BuildingOutputPlan(
            string productName,
            ProductState product,
            int amount,
            bool isNewProduct,
            MoneyAccount owner)
        {
            ProductName = productName;
            Product = product;
            Amount = amount;
            IsNewProduct = isNewProduct;
            Owner = owner;
        }
    }
}
