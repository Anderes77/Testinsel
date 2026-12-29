using UnityEngine;
using UnityEngine.InputSystem;

[RequireComponent(typeof(CharacterController))]
public class SpielerBewegung : MonoBehaviour
{
    [SerializeField] private float tempo = 5f;
    [SerializeField] private float drehTempo = 10f;
    [SerializeField] private float schwerkraft = -20f;

    private CharacterController controller;
    private InputAction moveAction;
    private Transform kamera;
    private Vector3 startPosition;
    private float fallTempo;

    private void Start()
    {
        controller = GetComponent<CharacterController>();
        moveAction = InputSystem.actions.FindAction("Move");
        kamera = Camera.main.transform;
        startPosition = transform.position;
        Cursor.lockState = CursorLockMode.Locked;
    }

    private void Update()
    {
        // WASD kommt als x (links/rechts) und y (vor/zurück) an
        Vector2 eingabe = moveAction.ReadValue<Vector2>();

        // Blickrichtung der Kamera, flach auf den Boden gelegt
        Vector3 vorne = Vector3.ProjectOnPlane(kamera.forward, Vector3.up).normalized;
        Vector3 rechts = Vector3.ProjectOnPlane(kamera.right, Vector3.up).normalized;
        Vector3 richtung = Vector3.ClampMagnitude(vorne * eingabe.y + rechts * eingabe.x, 1f);

        // Figur weich in Laufrichtung drehen
        if (richtung.sqrMagnitude > 0.01f)
        {
            Quaternion ziel = Quaternion.LookRotation(richtung);
            transform.rotation = Quaternion.Slerp(transform.rotation, ziel, drehTempo * Time.deltaTime);
        }

        // Am Boden leicht andrücken, sonst fallen
        if (controller.isGrounded && fallTempo < 0f)
        {
            fallTempo = -2f;
        }
        fallTempo += schwerkraft * Time.deltaTime;

        controller.Move((richtung * tempo + Vector3.up * fallTempo) * Time.deltaTime);

        // Ins Wasser gefallen: zurück zum Start
        if (transform.position.y < -5f)
        {
            controller.enabled = false;
            transform.position = startPosition;
            controller.enabled = true;
            fallTempo = 0f;
        }
    }
}