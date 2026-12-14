using UnityEngine;

[RequireComponent(typeof(CharacterController))]
public class PlayerController : MonoBehaviour
{
    public CharacterController characterController;
    public GameManager gameManager;
    public Transform visualRoot;
    public float moveSpeed = 4.8f;
    public float rotationSpeed = 540f;
    public float gravity = 18f;
    public float movementBob = 0.045f;

    private float verticalVelocity;
    private float bobClock;
    private Vector3 visualStartPosition;
    private bool movementEnabled = true;

    public GameManager Manager { get { return gameManager; } }

    private void Awake()
    {
        if (characterController == null)
            characterController = GetComponent<CharacterController>();

        if (visualRoot != null)
            visualStartPosition = visualRoot.localPosition;
    }

    private void Update()
    {
        if (!movementEnabled || gameManager == null || !gameManager.IsPlaying || characterController == null)
            return;

        float horizontal = Input.GetAxisRaw("Horizontal");
        float vertical = Input.GetAxisRaw("Vertical");
        Vector3 direction = new Vector3(horizontal, 0f, vertical);

        if (direction.sqrMagnitude > 1f)
            direction.Normalize();

        if (characterController.isGrounded && verticalVelocity < 0f)
            verticalVelocity = -2f;
        else
            verticalVelocity -= gravity * Time.deltaTime;

        Vector3 movement = direction * moveSpeed;
        movement.y = verticalVelocity;
        characterController.Move(movement * Time.deltaTime);

        if (direction.sqrMagnitude > 0.001f)
        {
            Quaternion targetRotation = Quaternion.LookRotation(direction, Vector3.up);
            transform.rotation = Quaternion.RotateTowards(transform.rotation, targetRotation, rotationSpeed * Time.deltaTime);
            bobClock += Time.deltaTime * 11f;
        }
        else
        {
            bobClock += Time.deltaTime * 2.5f;
        }

        if (visualRoot != null)
        {
            float bob = direction.sqrMagnitude > 0.001f ? Mathf.Abs(Mathf.Sin(bobClock)) * movementBob : Mathf.Sin(bobClock) * movementBob * 0.25f;
            visualRoot.localPosition = visualStartPosition + Vector3.up * bob;
        }
    }

    public void AssignGameManager(GameManager manager)
    {
        gameManager = manager;
    }

    public void SetMovementEnabled(bool enabled)
    {
        movementEnabled = enabled;
    }
}
