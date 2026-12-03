using UnityEngine;
using UnityEngine.SceneManagement;

//I used Claude to help make this script

public class GameOverScreen : MonoBehaviour
{
    [SerializeField] private CanvasGroup panel;
    [SerializeField] private float fadeSeconds = 0.5f;
    [SerializeField] private Player player;


    private bool showing;

    private void Start()
    {
        panel.alpha = 0f;
        panel.interactable = false;
        panel.blocksRaycasts = false;
    }

    public void Show()
    {
    if (showing) return;
    showing = true;
    StartCoroutine(FadeIn());
    }

    private System.Collections.IEnumerator FadeIn()
    {
        Cursor.lockState = CursorLockMode.None;
        Cursor.visible = true;
        panel.blocksRaycasts = true;

        float t = 0f;
        while (t < fadeSeconds)
        {
            t += Time.unscaledDeltaTime;
            panel.alpha = Mathf.Clamp01(t / fadeSeconds);
            yield return null;
        }

        panel.alpha = 1f;
        panel.interactable = true;
        Time.timeScale = 0f;
    }

    public void RestartFromCheckpoint()
{
    StopAllCoroutines();
    Time.timeScale = 1f;

    panel.alpha = 0f;
    panel.interactable = false;
    panel.blocksRaycasts = false;
    showing = false;

    Cursor.lockState = CursorLockMode.Locked;
    Cursor.visible = false;

    player.Respawn();
}

    public void Retry()
    {
        StartCoroutine(LoadAfterDelay(SceneManager.GetActiveScene().name));
    }

    public void QuitToMenu()
    {
        StartCoroutine(LoadAfterDelay("1_Main Menu"));
    }

    private System.Collections.IEnumerator LoadAfterDelay(string sceneName)
    {
        yield return new WaitForSecondsRealtime(0.15f);
        Time.timeScale = 1f;
        SceneManager.LoadScene(sceneName);
    }
}