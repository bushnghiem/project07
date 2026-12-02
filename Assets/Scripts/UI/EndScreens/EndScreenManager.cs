using UnityEngine;

public class EndScreenManager : MonoBehaviour
{
    public static EndScreenManager Instance { get; private set; }

    [Header("End Screens")]
    [SerializeField] private LossScreen lossScreen;
    [SerializeField] private BattleVictoryScreen battleVictoryScreen;
    [SerializeField] private RunVictoryScreen runVictoryScreen;

    private AnimatedUI currentScreen;
    private string nextScene;

    private void Awake()
    {
        if (Instance != null && Instance != this)
        {
            Destroy(gameObject);
            return;
        }

        Instance = this;
    }

    public void ShowLossScreen()
    {
        ShowScreen(lossScreen);
    }

    public void ShowBattleVictoryScreen()
    {
        ShowScreen(battleVictoryScreen);
    }

    public void ShowRunVictoryScreen()
    {
        ShowScreen(runVictoryScreen);
    }

    private void ShowScreen(AnimatedUI screen)
    {
        currentScreen = screen;
        currentScreen.Open();
    }

    public void Continue()
    {
        if (currentScreen == null)
            return;

        currentScreen.Close();
    }

    public void ContinueTo(string sceneName)
    {
        if (currentScreen == null)
            return;

        nextScene = sceneName;
        currentScreen.Close();
    }

    public void LoadMainMenu()
    {
        ContinueTo("MainMenu");
    }

    public void LoadGrid()
    {
        ContinueTo("TestGrid");
    }

    public void OnScreenClosed()
    {
        if (string.IsNullOrEmpty(nextScene))
            return;

        string sceneToLoad = nextScene;
        nextScene = null;

        SceneTransitionManager.Instance.TransitionTo(sceneToLoad);
    }
}
