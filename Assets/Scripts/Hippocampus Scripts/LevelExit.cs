using UnityEngine;
using UnityEngine.SceneManagement;

//I used Claude to help make this script

public class LevelExit : MonoBehaviour
{
    [SerializeField] private string nextSceneName = "4_Cerebellum";

    private bool loading;

    private void OnTriggerEnter(Collider other)
    {
        if (loading) return;
        if (other.GetComponentInParent<Player>() == null) return;

        loading = true;
        Time.timeScale = 1f;
        SceneManager.LoadScene(nextSceneName);
    }
}