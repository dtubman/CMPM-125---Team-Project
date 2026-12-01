using UnityEngine;
using UnityEngine.UI;
using UnityEngine.SceneManagement;
using System.Collections;

public class Elevator : MonoBehaviour
{
    public float speed = 2f;
    public float rideTime = 2f;
    public float fadeTime = 1.5f;
    public Image fadeImage;
    public string nextScene;

    private bool started = false;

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
        if (other.CompareTag("Player") && !started)
        {
            started = true;
            StartCoroutine(Ride(other.GetComponent<CharacterController>()));
        }
    }

    IEnumerator Ride(CharacterController player)
    {
        player.GetComponent<Player>().enabled = false;

        float timer = 0f;

        while (timer < rideTime)
        {
            Vector3 move = Vector3.up * speed * Time.deltaTime;
            player.Move(move);
            transform.position += move;

            timer += Time.deltaTime;
            yield return null;
        }

        timer = 0f;

        while (timer < fadeTime)
        {
            Vector3 move = Vector3.up * speed * Time.deltaTime;
            player.Move(move);
            transform.position += move;

            Color c = fadeImage.color;
            c.a = timer / fadeTime;
            fadeImage.color = c;

            timer += Time.deltaTime;
            yield return null;
        }

        SceneManager.LoadScene(nextScene);
    }
}
