using UnityEngine;
using UnityEngine.InputSystem;
using System.Collections;
using UnityEngine.Events;

public class Player : MonoBehaviour
{
    [SerializeField] private InputActionReference movementAction;
    [SerializeField] private InputActionReference jumpAction;
    [SerializeField] private float speed = 6f;
    [SerializeField] private float gravity = -9.81f;
    [SerializeField] private float jump = 5f;
    [SerializeField] private CameraShake cameraShake;
    
    [Header("Audio")]
    [SerializeField] private AudioSource sfx;
    [SerializeField] private AudioClip jumpSound;
    [SerializeField] private AudioClip deathSound;

    public Transform cam;

    public float delayTime = 2f;
    public bool inDelayZone = false;
    public bool invertControls = false;
    public float fallLimit = -10f;

    private bool dead;
    
    private CharacterController controller;
    private float verticalVelocity;
    private Vector2 delayedMove;
    private bool delayedJump;

    public bool CanDoubleJump { get; private set; }
    private int jumpsUsed;
    
    public UnityEvent onDied;

    private Vector3 respawnPoint;

    private void PlaySfx(AudioClip clip, float pitch = 1f)
    {
        if (sfx == null || clip == null) return;
        sfx.pitch = pitch;
        sfx.PlayOneShot(clip);
    }

    public void Die()
    {
        if (dead) return;
        dead = true;
        PlaySfx(deathSound);
        onDied?.Invoke();
    }
    public void UnlockDoubleJump()
    {
        CanDoubleJump = true;
    }

    private void Awake()
    {
        controller = GetComponent<CharacterController>();
    }

    void OnEnable()
    {
        movementAction.action.Enable();
        jumpAction.action.Enable();
    }

    void OnDisable()
    {
        movementAction.action.Disable();
        jumpAction.action.Disable();
    }

    private void Start()
    {
        respawnPoint = transform.position;
    }

    public void SetCheckpoint(Vector3 point)
    {
        respawnPoint = point;
    }

    public void Respawn()
    {
        StopAllCoroutines();
        delayedMove = Vector2.zero;
        delayedJump = false;
        dead = false;

        controller.enabled = false;
        transform.position = respawnPoint;
        controller.enabled = true;

        verticalVelocity = 0f;
        jumpsUsed = 0;
    }

    // Update is called once per frame
    void Update()
    {
        if (transform.position.y < fallLimit)
        {
            Respawn();
            return;
        }

        bool isGrounded = controller.isGrounded;
        if (isGrounded && verticalVelocity < 0)
        {
            verticalVelocity = -2f;
            jumpsUsed = 0;
        }
        else if (!isGrounded && jumpsUsed == 0)
        {
            jumpsUsed = 1; // walked off a ledge: counts as the first jump
        }

        Vector2 moveInput = movementAction.action.ReadValue<Vector2>();
        if (invertControls)
            moveInput = -moveInput;

        bool jumpPressed = jumpAction.action.WasPressedThisFrame();

        StartCoroutine(MoveLater(moveInput));

        if (inDelayZone)
        {
            if (jumpPressed)
                StartCoroutine(JumpLater());

            moveInput = delayedMove;
            jumpPressed = delayedJump;
            delayedJump = false;
        }

        Vector3 camForward = cam.forward; camForward.y = 0f; camForward.Normalize();
        Vector3 camRight = cam.right; camRight.y = 0f; camRight.Normalize();
        Vector3 direction = (camForward * moveInput.y + camRight * moveInput.x) * speed;

        int maxJumps = CanDoubleJump ? 2 : 1;
        if (jumpPressed && jumpsUsed < maxJumps)
        {
            verticalVelocity = jump;
            jumpsUsed++;
            PlaySfx(jumpSound, jumpsUsed == 2 ? 1.2f : 1f);
        }

        verticalVelocity += gravity * Time.deltaTime;
        direction.y = verticalVelocity;

        controller.Move(direction * Time.deltaTime);
    }

    IEnumerator MoveLater(Vector2 input)
    {
        yield return new WaitForSeconds(delayTime);
        delayedMove = input;
    }

    IEnumerator JumpLater()
    {
        yield return new WaitForSeconds(delayTime);
        delayedJump = true;
    }
}