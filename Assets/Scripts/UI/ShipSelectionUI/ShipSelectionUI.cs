using UnityEngine;

public class ShipSelectionUI : AnimatedUI
{
    [Header("Database")]
    [SerializeField] private ShipTemplateDatabase shipDatabase;

    [Header("UI")]
    [SerializeField] private Transform shipButtonContainer;
    [SerializeField] private ShipSelectionButton shipButtonPrefab;

    private MainMenu mainMenu;

    public void Initialize(MainMenu menu)
    {
        mainMenu = menu;
    }

    public override void Open()
    {
        PopulateShips();
        base.Open();
    }

    private void PopulateShips()
    {
        foreach (Transform child in shipButtonContainer)
        {
            Destroy(child.gameObject);
        }

        foreach (ShipTemplate ship in shipDatabase.GetAllTemplates())
        {
            if (ship == null)
                continue;

            bool unlocked =
                MetaManager.Instance.IsShipUnlocked(ship.TemplateID);

            ShipSelectionButton button =
                Instantiate(shipButtonPrefab, shipButtonContainer);

            button.Initialize(
                ship,
                unlocked,
                OnShipSelected
            );
        }
    }

    private void OnShipSelected(ShipTemplate ship)
    {
        Debug.Log($"SHIP SELECTED: {ship.displayName}");

        mainMenu.StartNewRun(ship);
    }

    public void Back()
    {
        Close();
    }

    protected override void PlayOpenAnimation()
    {
        animator.SetTrigger("Open");
    }

    protected override void PlayCloseAnimation()
    {
        animator.SetTrigger("Close");
    }
}