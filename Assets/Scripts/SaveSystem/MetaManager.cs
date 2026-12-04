using UnityEngine;
using System.Collections.Generic;

public class MetaManager : MonoBehaviour
{
    public static MetaManager Instance;

    [SerializeField]
    private ShipTemplateDatabase shipDatabase;

    public List<ShipMetaData> metaShips = new();
    public int metaCurrency;
    public int totalWins;
    public int totalRuns;

    private void Awake()
    {
        if (Instance == null)
        {
            Instance = this;
            DontDestroyOnLoad(gameObject);
        }
        else
        {
            Debug.Log("MetaManager exists, delete");
            Destroy(gameObject);
        }
    }

    public void InitializeFreshMeta()
    {
        metaShips = new List<ShipMetaData>();

        metaCurrency = 0;
        totalWins = 0;
        totalRuns = 0;

        foreach (ShipTemplate ship in shipDatabase.GetAllTemplates())
        {
            if (ship == null)
                continue;

            metaShips.Add(new ShipMetaData
            {
                templateID = ship.TemplateID,
                isUnlocked = ship.TemplateID == "0"
            });
        }
    }

    public ShipMetaData GetShipMeta(string templateID)
    {
        return metaShips.Find(
            ship => ship.templateID == templateID
        );
    }

    public ShipMetaData GetOrCreateShipMeta(string templateID)
    {
        ShipMetaData shipMeta = GetShipMeta(templateID);

        if (shipMeta == null)
        {
            shipMeta = new ShipMetaData
            {
                templateID = templateID,
                isUnlocked = false
            };

            metaShips.Add(shipMeta);
        }

        return shipMeta;
    }

    public bool IsShipUnlocked(string templateID)
    {
        ShipMetaData shipMeta = GetShipMeta(templateID);

        return shipMeta != null && shipMeta.isUnlocked;
    }

    public void EnsureAllShipMetaExists()
    {
        foreach (ShipTemplate ship in shipDatabase.GetAllTemplates())
        {
            if (ship != null)
                GetOrCreateShipMeta(ship.TemplateID);
        }
    }
}
