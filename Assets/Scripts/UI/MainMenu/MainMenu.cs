using UnityEngine;
using UnityEngine.UI;

public class MainMenu : MonoBehaviour
{
    [Header("Starting Run")]
    [SerializeField] private RunData startingRunData;

    [Header("UI")]
    [SerializeField] private Button continueButton;
    [SerializeField] private ShipSelectionUI shipSelectionUI;

    [SerializeField] private Color TitleScreenColor = Color.white;
    [SerializeField] private float typingSpeed = 20f;
    [SerializeField] private float holdTime = 2f;

    [SerializeField] private MainMenuShipPreview shipPreview;

    private void Start()
    {
        continueButton.gameObject.SetActive(SaveExists());

        shipSelectionUI.Initialize(this);

        string message =
            $"PROJECT SLINGSHOT";

        ScreenMessageController.Instance.ShowMessage(
            message,
            TitleScreenColor,
            typingSpeed,
            holdTime,
            priority: 10
        );

        if (shipPreview != null && SaveExists())
        {
            if (!string.IsNullOrEmpty(RunManager.Instance.CurrentRun.selectedShipTemplateID))
            {
                shipPreview.ShowShip(shipSelectionUI.GetTemplate(RunManager.Instance.CurrentRun.selectedShipTemplateID));
            }

        }
    }

    public void Continue()
    {
        SceneTransitionManager.Instance.TransitionTo("TestGrid");
    }

    // Called by the New Run button.
    // Opens ship selection instead of immediately starting a run.
    public void StartNewRun()
    {
        shipSelectionUI.Open();
    }

    // Called when the player selects an unlocked ship.
    public void StartNewRun(ShipTemplate selectedShip)
    {
        if (selectedShip == null)
        {
            Debug.LogError("No ship selected!");
            return;
        }

        // Create a fresh runtime copy of the starting configuration.
        RunData run = JsonUtility.FromJson<RunData>(
            JsonUtility.ToJson(startingRunData)
        );

        if (run == null)
        {
            Debug.LogError("Failed to create starting RunData!");
            return;
        }

        RunManager.Instance.CurrentRun = run;

        // Generate a new run seed.
        run.runSeed = Random.Range(1, int.MaxValue);

        // Give the starting floor a seed based on this run.
        if (run.currentFloorData != null)
        {
            run.currentFloorData.floorSeed =
                run.runSeed + run.currentFloor * 1000;
        }

        // Remember which ship the player originally selected.
        run.selectedShipTemplateID = selectedShip.TemplateID;

        // Create the starting ship.
        ShipRunData startingShip = new ShipRunData
        {
            uniqueID = System.Guid.NewGuid().ToString(),

            templateID = selectedShip.TemplateID,

            
            currentHealth = selectedShip.GetBaseStat(
                ShipStatType.MaxHealth
            ),
            

            currentCharges = Mathf.RoundToInt(
                selectedShip.GetBaseStat(
                    ShipStatType.MaxCharges
                )
            ),

            isDead = false,

            // Copy starting loadout into run data.
            items = selectedShip.CreateStartingItemData()
        };

        // Replace the starting team with the selected ship.
        if (run.team == null)
            run.team = new System.Collections.Generic.List<ShipRunData>();
        else
            run.team.Clear();

        run.team.Add(startingShip);

        // Update ship-specific progression.
        ShipMetaData shipMeta =
            MetaManager.Instance.GetOrCreateShipMeta(
                selectedShip.TemplateID
            );

        shipMeta.totalRuns++;

        // Update global progression.
        MetaManager.Instance.totalRuns++;

        // Save permanent progression.
        SaveManager.Instance.SaveMeta();

        Debug.Log($"New Run Seed: {run.runSeed}");
        Debug.Log($"Selected Ship: {selectedShip.displayName}");
        Debug.Log($"Starting Items: {startingShip.items.Count}");

        // Start gameplay.
        SceneTransitionManager.Instance.TransitionTo("TestGrid");
    }

    public void Options()
    {
        Debug.Log("Options lol");
    }

    public void QuitGame()
    {
        Application.Quit();
    }

    public bool SaveExists()
    {
        return SaveManager.Instance.LoadRun();
    }
}
