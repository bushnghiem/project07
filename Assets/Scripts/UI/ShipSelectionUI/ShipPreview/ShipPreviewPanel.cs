
using UnityEngine;
using TMPro;
using System.Text;

public class ShipPreviewPanel : MonoBehaviour
{
    [Header("Ship Information")]
    [SerializeField] private TMP_Text shipNameText;

    [Header("Core Stats")]
    [SerializeField] private TMP_Text healthText;
    [SerializeField] private TMP_Text shieldText;
    [SerializeField] private TMP_Text chargesText;
    [SerializeField] private TMP_Text moveAPCostText;

    [Header("Advanced Stats")]
    [SerializeField] private TMP_Text advancedStatsText;

    public void Show(ShipTemplate ship)
    {
        if (ship == null)
            return;

        gameObject.SetActive(true);

        shipNameText.text = ship.displayName;

        // Core stats.
        healthText.text = FormatLabeledStat(
            "Max Health",
            ship.GetBaseStat(ShipStatType.MaxHealth)
        );

        shieldText.text = FormatLabeledStat(
            "Starting Shield",
            ship.GetBaseStat(ShipStatType.StartingShield)
        );

        chargesText.text = FormatLabeledStat(
            "Max Charges",
            ship.GetBaseStat(ShipStatType.MaxCharges)
        );

        moveAPCostText.text = FormatLabeledStat(
            "Action Points",
            ship.GetBaseStat(ShipStatType.ActionPoints)
        );

        // Advanced stats.
        advancedStatsText.text = BuildAdvancedStats(ship);
    }

    private string FormatLabeledStat(string label, float value)
    {
        return $"{label}: {value:0.##}";
    }

    private string FormatStat(float value)
    {
        return value.ToString("0.##");
    }

    private string GetDisplayName(ShipStatType stat)
    {
        string name = stat.ToString();
        StringBuilder result = new StringBuilder();

        for (int i = 0; i < name.Length; i++)
        {
            if (i > 0 && char.IsUpper(name[i]))
                result.Append(' ');

            result.Append(name[i]);
        }

        return result.ToString();
    }

    private string BuildAdvancedStats(ShipTemplate ship)
    {
        StringBuilder result = new StringBuilder();

        AddCategory(result, ship, "COMBAT",
            ShipStatType.ShotStrength,
            ShipStatType.MoveStrength,
            ShipStatType.CollisionDamage,
            ShipStatType.CollisionKnockback,
            ShipStatType.ProjectileDamage,
            ShipStatType.ProjectileKnockback
        );

        AddCategory(result, ship, "PROJECTILE",
            ShipStatType.ProjectileMass,
            ShipStatType.ProjectileHealth,
            ShipStatType.ProjectileShield
        );

        AddCategory(result, ship, "TACTICAL",
            ShipStatType.Mass,
            ShipStatType.Initiative,
            ShipStatType.MoveAPCost,
            ShipStatType.ShootAPCostModifier
        );

        AddCategory(result, ship, "DEFENSE",
            ShipStatType.CollisionResistance,
            ShipStatType.ExplosionResistance,
            ShipStatType.DotResistance
        );

        AddCategory(result, ship, "ELEMENTAL RESISTANCE",
            ShipStatType.FireResistance,
            ShipStatType.ElectricResistance,
            ShipStatType.IceResistance,
            ShipStatType.PoisonResistance
        );

        return result.ToString();
    }

    private void AddCategory(
        StringBuilder result,
        ShipTemplate ship,
        string category,
        params ShipStatType[] stats)
    {
        result.AppendLine();
        result.AppendLine(
            $"<size=115%><b>{category}</b></size>"
        );

        result.AppendLine(
            "<color=#777777>--------------------</color>"
        );

        foreach (ShipStatType stat in stats)
        {
            float value = ship.GetBaseStat(stat);

            string displayName = GetDisplayName(stat);

            result.AppendLine(
                $"{displayName} <pos=75%>{FormatStat(value)}</pos>"
            );
        }

        result.AppendLine();
    }
}
