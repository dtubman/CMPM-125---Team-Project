using UnityEngine;
using TMPro;
using System.Collections;

public class UIText : MonoBehaviour
{
    public TMP_Text messageText;
    [TextArea] public string message;
    public float showTime = 3f;
    public bool onlyOnce = true;

    private bool shown = false;
    // Start is called once before the first execution of Update after the MonoBehaviour is created
    void Start()
    {
        
    }

    // Update is called once per frame
    void Update()
    {
        
    }

    void OnTriggerEnter(Collider other)
    {
        if (other.CompareTag("Player"))
        {
            if (onlyOnce && shown) return;
            shown = true;

            StopAllCoroutines();
            StartCoroutine(ShowText());
        }
    }

    IEnumerator ShowText()
    {
        messageText.text = message;
        messageText.gameObject.SetActive(true);

        yield return new WaitForSeconds(showTime);

        // Only hide it if another zone hasn't changed the text since
        if (messageText.text == message)
            messageText.gameObject.SetActive(false);
    }
}
