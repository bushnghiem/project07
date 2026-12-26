
using UnityEngine;
using UnityEngine.UI;

public class ShipSelectionUI : AnimatedUI
{
    [Header("Database")]
    [SerializeField] private ShipTemplateDatabase shipDatabase;

    [Header("Ship Buttons")]
    [SerializeField] private Transform shipButtonContainer;
    [SerializeField] private ShipSelectionButton shipButtonPrefab;

    [Header("Ship Preview")]
    [SerializeField] private MainMenuShipPreview shipPreview;
    [SerializeField] private ShipPreviewPanel previewPanel;

    [Header("Confirmation")]
    [SerializeField] private Button startRunButton;

    private MainMenu mainMenu;
    private ShipTemplate selectedShip;

    public void Initialize(MainMenu menu)
    {
        mainMenu = menu;

        // Connect Start Run button.
        startRunButton.onClick.RemoveListener(ConfirmShipSelection);
        startRunButton.onClick.AddListener(ConfirmShipSelection);
    }

    public override void Open()
    {
        selectedShip = null;

        // Require a ship selection before starting.
        startRunButton.interactable = false;

        // Hide the preview panel until a ship is selected.
        previewPanel.gameObject.SetActive(false);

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
        if (ship == null)
            return;

        selectedShip = ship;

        Debug.Log($"SHIP SELECTED: {ship.displayName}");

        // Update the 3D ship.
        shipPreview.ShowShip(ship);

        // Update the stats panel.
        previewPanel.Show(ship);

        // Allow the player to start the run.
        startRunButton.interactable = true;
    }

    public void ConfirmShipSelection()
    {
        if (selectedShip == null)
        {
            Debug.LogWarning("No ship selected!");
            return;
        }

        Debug.Log($"STARTING RUN WITH: {selectedShip.displayName}");

        mainMenu.StartNewRun(selectedShip);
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

    public ShipTemplate GetTemplate(string id)
    {
        return shipDatabase.GetTemplate(id);
    }
}
