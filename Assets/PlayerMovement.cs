using UnityEngine;
using UnityEngine.InputSystem;

[RequireComponent(typeof(CharacterController))]
public class PlayerMovement : MonoBehaviour
{
    [SerializeField] private float moveSpeed = 5f;
    [SerializeField] private float turnSpeed = 10f;
    [SerializeField] private float gravity = -20f;

    private CharacterController controller;
    private InputAction moveAction;
    private Transform cameraTransform;
    private Vector3 startPosition;
    private float verticalVelocity;

    private void Start()
    {
        controller = GetComponent<CharacterController>();
        moveAction = InputSystem.actions.FindAction("Move");
        cameraTransform = Camera.main.transform;
        startPosition = transform.position;
        Cursor.lockState = CursorLockMode.Locked;
    }

    private void Update()
    {
        // WASD arrives as x (left/right) and y (forward/back)
        Vector2 input = moveAction.ReadValue<Vector2>();

        // Camera direction, flattened onto the ground
        Vector3 forward = Vector3.ProjectOnPlane(cameraTransform.forward, Vector3.up).normalized;
        Vector3 right = Vector3.ProjectOnPlane(cameraTransform.right, Vector3.up).normalized;
        Vector3 direction = Vector3.ClampMagnitude(forward * input.y + right * input.x, 1f);

        // Turn smoothly towards the movement direction
        if (direction.sqrMagnitude > 0.01f)
        {
            Quaternion targetRotation = Quaternion.LookRotation(direction);
            transform.rotation = Quaternion.Slerp(transform.rotation, targetRotation, turnSpeed * Time.deltaTime);
        }

        // Keep the player pressed to the ground, otherwise fall
        if (controller.isGrounded && verticalVelocity < 0f)
        {
            verticalVelocity = -2f;
        }
        verticalVelocity += gravity * Time.deltaTime;

        controller.Move((direction * moveSpeed + Vector3.up * verticalVelocity) * Time.deltaTime);

        // Fell into the water: back to the start
        if (transform.position.y < -5f)
        {
            controller.enabled = false;
            transform.position = startPosition;
            controller.enabled = true;
            verticalVelocity = 0f;
        }
    }
}