using UnityEngine;

public enum ConditionType
{
    HasCurrency,
    LowHealth,
    HasHealth,
    HasShip,
    HasItem,
    HasCharges
}

[System.Serializable]
public class EventCondition
{
    public ConditionType type;
    public int value;

    public Item item;
    public ShipTemplate ship;
}