using System;
using UnityEngine;
using UnityEngine.InputSystem;

public class InputManager : MonoBehaviour
{
    public static InputManager Instance;
    public PlayerInput PlayerInput;
    private void Awake()
    {
        if (Instance == null) Instance = this;
        else if (Instance != this) Destroy(this);
        DontDestroyOnLoad(this);
        PlayerInput = GetComponent<PlayerInput>();
    }
    public event Action OnInteractEvent;
    public void OnInteract(InputValue input)
    {
        Debug.Log("OnInteract");
        OnInteractEvent.Invoke();
    }
}
