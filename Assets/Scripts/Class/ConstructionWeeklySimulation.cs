using System.Collections.Generic;
using System.Linq;

public static class ConstructionWeeklySimulation
{
    public static IReadOnlyList<ConstructionMandate> ActiveProjects(
        IEnumerable<Nation> nations, IEnumerable<Province> provinces)
    {
        List<ConstructionCompanyBuilding> companies = (provinces ?? Enumerable.Empty<Province>())
            .Where(province => province != null)
            .SelectMany(province => province.buildings?.Values ?? Enumerable.Empty<Building>())
            .OfType<ConstructionCompanyBuilding>()
            .Distinct()
            .ToList();
        return (nations ?? Enumerable.Empty<Nation>())
            .Where(nation => nation != null)
            .SelectMany(nation => nation.ConstructionMandates)
            .Concat(companies.SelectMany(company => company.ActiveProjects))
            .Where(mandate => mandate != null && mandate.IsActive)
            .Distinct()
            .OrderBy(mandate => mandate.Id, System.StringComparer.Ordinal)
            .ToList()
            .AsReadOnly();
    }

    public static void ProgressPaidCompanies(IEnumerable<Province> provinces,
        IEnumerable<Province> paidProvinces, double weeklyManhoursPerLevel) =>
        Process(null, provinces, paidProvinces, weeklyManhoursPerLevel);

    public static void Process(IEnumerable<Nation> nations, IEnumerable<Province> provinces,
        IEnumerable<Province> paidProvinces, double weeklyManhoursPerLevel)
    {
        HashSet<Province> paid = new(paidProvinces ?? Enumerable.Empty<Province>());
        List<Province> provinceList = (provinces ?? Enumerable.Empty<Province>())
            .Where(province => province != null)
            .Distinct()
            .ToList();
        List<ConstructionCompanyBuilding> companies = provinceList
            .SelectMany(province => province.buildings?.Values ?? Enumerable.Empty<Building>())
            .OfType<ConstructionCompanyBuilding>()
            .Distinct()
            .OrderBy(company => company.Account?.Id, System.StringComparer.Ordinal)
            .ToList();
        foreach (ConstructionCompanyBuilding company in companies)
            company.ReleaseUnavailableProjects();

        foreach (Nation nation in (nations ?? provinceList.Select(province => province.nation))
            .Where(nation => nation != null).Distinct())
        {
            nation.SimulateWeeklyTurn();
        }

        foreach (ConstructionCompanyBuilding company in companies)
            if (paid.Contains(company.province))
                company.ProgressWeekly(weeklyManhoursPerLevel);
    }
}
