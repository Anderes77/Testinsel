using System.Collections;
using UnityEngine;
using UnityEngine.InputSystem;

public class Beacon : MonoBehaviour
{
    [Header("Connections")]
    [SerializeField] private PlayerMovement player;
    [SerializeField] private DialogueUI dialogueUI;
    [SerializeField] private GameState gameState;

    [Header("Consequences")]
    [SerializeField] private GameObject fire;
    [SerializeField] private Mover ship;
    [SerializeField] private Mover seaCreature;

    [Header("Settings")]
    [SerializeField] private float useDistance = 3.5f;
    [SerializeField] private Vector3 shipArrival = new Vector3(10f, -0.7f, 28f);
    [SerializeField] private Vector3 shipLost = new Vector3(60f, -0.7f, 110f);
    [SerializeField] private Vector3 creatureSurface = new Vector3(30f, 0.5f, 14f);
    [SerializeField] private float creatureDelay = 8f;

    private InputAction interactAction;
    private bool wasNear;
    private bool isDone;

    private void Start()
    {
        interactAction = InputSystem.actions.FindAction("Interact");
        fire.SetActive(false);
    }

    private void Update()
    {
        if (isDone || gameState.Beacon == BeaconChoice.None)
        {
            return;
        }

        // The island stays dark: the ship loses its way
        if (gameState.Beacon == BeaconChoice.KeepDark)
        {
            isDone = true;
            ship.MoveTo(shipLost);
            return;
        }

        // Only touch the hint when something changes, the villager uses it too
        bool isNear = Vector3.Distance(transform.position, player.transform.position) <= useDistance;
        if (isNear != wasNear)
        {
            dialogueUI.SetHint(isNear ? "E: Leuchtfeuer anzünden" : "");
            wasNear = isNear;
        }

        if (isNear && interactAction.WasPressedThisFrame())
        {
            StartCoroutine(Ignite());
        }
    }

    private IEnumerator Ignite()
    {
        isDone = true;
        dialogueUI.SetHint("");
        gameState.LightBeacon();
        fire.SetActive(true);
        ship.MoveTo(shipArrival);

        yield return new WaitForSeconds(creatureDelay);
        seaCreature.MoveTo(creatureSurface);
    }
}