using UnityEngine;
using UnityEngine.InputSystem;
using System.Collections;

public class Player : MonoBehaviour
{
    [SerializeField] private InputActionReference movementAction;
    [SerializeField] private InputActionReference jumpAction;
    [SerializeField] private float speed = 6f;
    [SerializeField] private float gravity = -9.81f;
    [SerializeField] private float jump = 5f;
    public Transform cam;

    public float delayTime = 2f;
    public bool inDelayZone = false;
    public bool invertControls = false;

    private CharacterController controller;
    private float verticalVelocity;
    private Vector2 delayedMove;
    private bool delayedJump;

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

    // Update is called once per frame
    void Update()
    {
        bool isGrounded = controller.isGrounded;
        if (isGrounded && verticalVelocity < 0)
            verticalVelocity = -2f;

        Vector2 moveInput = movementAction.action.ReadValue<Vector2>();

        if (invertControls) 
            moveInput = -moveInput;

        bool jumpPressed = jumpAction.action.WasPressedThisFrame();

        if (inDelayZone) // Used Claude for this delay part.
        {
            StartCoroutine(MoveLater(moveInput));

            if (jumpPressed)
                StartCoroutine(JumpLater());

            moveInput = delayedMove;
            jumpPressed = delayedJump;
            delayedJump = false;
        }

        Vector3 camForward = cam.forward; camForward.y = 0f; camForward.Normalize();
        Vector3 camRight = cam.right; camRight.y = 0f; camRight.Normalize();
        Vector3 direction = (camForward * moveInput.y + camRight * moveInput.x) * speed;

        if (isGrounded && jumpPressed)
            verticalVelocity = jump;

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