using System.Collections;
using UnityEngine;
using UnityEngine.InputSystem;

public class NeuronSave : MonoBehaviour
{
    private Animator anim;
    [SerializeField] private GameObject Player;
    [SerializeField] private float DistanceCheckInterval = 0.2f;
    [SerializeField] private float DistanceToShowPrompt = 2f;
    [SerializeField] private float DeltaPromptAlpha = 0.02f;
    private float promptAlpha = 0f;
    private float lastCheckedDistance = 5f;
    private SpriteRenderer prompt;
    void Start()
    {
        anim = GetComponent<Animator>();
        prompt = GetComponentInChildren<SpriteRenderer>();
        prompt.enabled = false;
        InputManager.Instance.OnInteractEvent += OnInteract;
        StartCoroutine(CheckDistanceCoroutine());
    }
    private IEnumerator CheckDistanceCoroutine()
    {
        while (true)
        {
            yield return new WaitForSeconds(DistanceCheckInterval);
            lastCheckedDistance = (Player.transform.position - transform.position).magnitude;
        }
    }
    public void OnInteract()
    {
        if (InRange) Save();
        Debug.Log("saving");
        SaveManager.Instance.Save();
    }
    private void Save()
    {
        PlayAnim();
    }
    private void PlayAnim()
    {
        anim.Play("Connect", 0, 0f);
        anim.Play("Connect", 1, 0f);
        anim.Play("Glow", 2, 0f);
    }
    private void FixedUpdate()
    {
        bool inRangeThisFrame = InRange;
        if (promptAlpha == 0f && !inRangeThisFrame) return;
        if (promptAlpha == 1f && inRangeThisFrame) return;
        if (inRangeThisFrame) promptAlpha = Mathf.Min(1f, promptAlpha + DeltaPromptAlpha);
        if (!inRangeThisFrame) promptAlpha = Mathf.Max(0f, promptAlpha - DeltaPromptAlpha);
        prompt.color = new Color(1f, 1f, 1f, promptAlpha);
        prompt.enabled = inRangeThisFrame || promptAlpha != 0f;
    }
    private bool InRange => lastCheckedDistance <= DistanceToShowPrompt;
}
