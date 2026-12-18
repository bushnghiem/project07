using System.Collections;
using System;
using UnityEngine;
using UnityEngine.SceneManagement;

public enum TransitionType
{
    Fade,
    Portal
}

public class SceneTransitionManager : MonoBehaviour
{
    public static SceneTransitionManager Instance { get; private set; }

    public static event Action OnFadeInComplete;

    [Header("References")]
    [SerializeField] private CanvasGroup transitionCanvas;

    [Header("Settings")]
    [SerializeField] private float fadeOutDuration = 0.6f;
    [SerializeField] private float fadeInDuration = 1.0f;

    private bool isTransitioning;

    private void Awake()
    {
        if (Instance != null && Instance != this)
        {
            Destroy(gameObject);
            return;
        }

        Instance = this;
        DontDestroyOnLoad(gameObject);

        // Start black so the initial scene can fade in.
        transitionCanvas.alpha = 1f;
        transitionCanvas.blocksRaycasts = true;
    }

    private void Start()
    {
        StartCoroutine(FadeIn());
    }

    public void TransitionTo(
        string sceneName,
        TransitionType transitionType = TransitionType.Fade)
    {
        if (isTransitioning)
        {
            Debug.Log("Cant Transition, still transitioning");
            return;
        }

        StartCoroutine(TransitionRoutine(sceneName));
    }

    private IEnumerator TransitionRoutine(string sceneName)
    {
        isTransitioning = true;

        // 1. Fade to black.
        yield return Fade(0f, 1f, fadeOutDuration);

        // 2. Load the new scene.
        AsyncOperation operation = SceneManager.LoadSceneAsync(sceneName);

        while (!operation.isDone)
        {
            yield return null;
        }

        // 3. Wait one frame for the new scene.
        yield return null;

        // 4. Fade from black into the new scene.
        yield return Fade(1f, 0f, fadeInDuration);

        isTransitioning = false;

        OnFadeInComplete?.Invoke();
    }

    private IEnumerator FadeIn()
    {
        yield return Fade(1f, 0f, fadeInDuration);
    }

    private IEnumerator Fade(
        float startAlpha,
        float targetAlpha,
        float duration)
    {
        float elapsed = 0f;

        transitionCanvas.blocksRaycasts = true;
        transitionCanvas.alpha = startAlpha;

        while (elapsed < duration)
        {
            elapsed += Time.unscaledDeltaTime;

            float t = Mathf.Clamp01(elapsed / duration);

            transitionCanvas.alpha = Mathf.Lerp(
                startAlpha,
                targetAlpha,
                t
            );

            yield return null;
        }

        transitionCanvas.alpha = targetAlpha;

        // Only block input while the screen is black.
        transitionCanvas.blocksRaycasts = targetAlpha >= 1f;
    }
}
