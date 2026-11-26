using UnityEngine;

[RequireComponent(typeof(RegimentUI))]
public sealed class WarTestRegimentSetup : MonoBehaviour
{
    [SerializeField] private int attackPerUnit = 5;
    [SerializeField] private int defensePerUnit = 2;

    private void Start()
    {
        const string provinceName = "testProvince";
        if (!GlobalVariables.PROVINCES.TryGetValue(provinceName, out var province))
        {
            province = new Province(-1, provinceName, Topography.Mountain);
            GlobalVariables.PROVINCES.Add(provinceName, province);
        }

        string regimentName = gameObject.name;
        var nation = new Nation(-1, regimentName, new());
        var regiment = new Regiment(nation, regimentName, province);
        var unitType = new UnitType(-1, $"TestUnit-{regimentName}", attackPerUnit, defensePerUnit, 1);
        regiment.units.Add(unitType, new Squad(unitType));

        GetComponent<RegimentUI>().SetRegiment(regiment);
        BattleManager.Instance.AddRegiment(regiment);
    }
}
