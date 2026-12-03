using UnityEngine;
using UnityEngine.SceneManagement;
using TMPro;
using System.Collections;

public class IntroCutScene : MonoBehaviour
{
    public TMP_Text introText;
    private float fadeTime = 10f;
    private float readTime = 5f;
    public string nextScene = "3_Hippocampus";

    // Start is called once before the first execution of Update after the MonoBehaviour is created
    void Start()
    {
        StartCoroutine(PlayIntro());
    }

    // Update is called once per frame
    void Update()
    {
        
    }

    IEnumerator PlayIntro()
    {
        yield return StartCoroutine(Fade(0f, 1f));
        yield return new WaitForSeconds(readTime);
        yield return StartCoroutine(Fade(1f, 0f));
        SceneManager.LoadScene(nextScene);
    }

    IEnumerator Fade(float from, float to)
    {
        float timer = 0f;

        while (timer < fadeTime)
        {
            Color c = introText.color;
            c.a = Mathf.Lerp(from, to, timer / fadeTime);
            introText.color = c;

            timer += Time.deltaTime;
            yield return null;
        }
    }
}
