using UnityEngine;
using UnityEngine.SceneManagement;

public class EndScreenManager : MonoBehaviour
{
    public static EndScreenManager Instance { get; private set; }

    [Header("End Screens")]
    [SerializeField] private LossScreen lossScreen;
    [SerializeField] private BattleVictoryScreen battleVictoryScreen;
    [SerializeField] private RunVictoryScreen runVictoryScreen;

    private AnimatedUI currentScreen;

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

    public void LoadNextScene(string sceneName)
    {
        SceneManager.LoadScene(sceneName);
    }

    public void LoadMainMenu()
    {
        LoadNextScene("MainMenu");
    }

    public void LoadGrid()
    {
        LoadNextScene("TestGrid");
    }

    private string nextScene;

    public void ContinueTo(string sceneName)
    {
        nextScene = sceneName;
        currentScreen.Close();
        //SceneManager.LoadScene(nextScene);
    }

    public void OnScreenClosed()
    {
        if (!string.IsNullOrEmpty(nextScene))
        {
            SceneManager.LoadScene(nextScene);
            nextScene = null;
        }
    }
}