using Unity.Cinemachine;
using UnityEngine;
using UnityEngine.InputSystem;

public class Villager : MonoBehaviour
{
    private const string VillagerName = "Fischer";

    [SerializeField] private PlayerMovement player;
    [SerializeField] private CinemachineInputAxisController cameraInput;
    [SerializeField] private DialogueUI dialogueUI;
    [SerializeField] private GameState gameState;
    [SerializeField] private float talkDistance = 3f;

    private InputAction interactAction;
    private bool isTalking;
    private bool wasNear;

    private void Start()
    {
        interactAction = InputSystem.actions.FindAction("Interact");
    }

    private void Update()
    {
        if (isTalking)
        {
            return;
        }

        // Only touch the hint when something changes, the beacon uses it too
        bool isNear = Vector3.Distance(transform.position, player.transform.position) <= talkDistance;
        if (isNear != wasNear)
        {
            dialogueUI.SetHint(isNear ? "E: Ansprechen" : "");
            wasNear = isNear;
        }

        if (isNear && interactAction.WasPressedThisFrame())
        {
            StartTalking();
        }
    }

    private void StartTalking()
    {
        isTalking = true;
        wasNear = false;
        SetPlayerControl(false);
        dialogueUI.SetHint("");
        LookAtPlayer();

        if (gameState.Beacon == BeaconChoice.None)
        {
            ShowGreeting();
        }
        else
        {
            ShowFarewell();
        }
    }

    private void ShowGreeting()
    {
        dialogueUI.Show(VillagerName,
            "Fremder! Siehst du den Holzstoß dort drüben? Das ist unser Leuchtfeuer. Zünde es heute Nacht nicht an.",
            ("Warum nicht?", ShowDilemma),
            ("Ich komme später wieder.", StopTalking));
    }

    private void ShowDilemma()
    {
        dialogueUI.Show(VillagerName,
            "Sein Licht lockt etwas aus dem Meer. Beim letzten Mal hat es zwei von uns geholt. Aber da draußen ist noch ein Schiff, und ohne Feuer findet es den Weg nicht.",
            ("Ich zünde es an. Das Schiff braucht Licht.", () => Decide(BeaconChoice.Light)),
            ("Es bleibt dunkel. Die Insel geht vor.", () => Decide(BeaconChoice.KeepDark)));
    }

    private void Decide(BeaconChoice choice)
    {
        gameState.ChooseBeacon(choice);
        ShowFarewell();
    }

    private void ShowFarewell()
    {
        string text;
        if (gameState.IsBeaconLit)
        {
            text = "Das Schiff ist da, sie leben. Aber sieh aufs Meer hinaus. Es ist auch gekommen.";
        }
        else if (gameState.Beacon == BeaconChoice.Light)
        {
            text = "Du willst es also anzünden. Dann hoffe ich, dass du recht behältst. Für uns alle.";
        }
        else
        {
            text = "Es bleibt also dunkel. Möge das Meer denen da draußen gnädig sein.";
        }

        dialogueUI.Show(VillagerName, text, ("Leb wohl.", StopTalking));
    }

    private void StopTalking()
    {
        dialogueUI.Close();
        SetPlayerControl(true);
        isTalking = false;
    }

    // While talking: player and camera stand still, the mouse is free for the buttons
    private void SetPlayerControl(bool isActive)
    {
        player.enabled = isActive;
        cameraInput.enabled = isActive;
        Cursor.lockState = isActive ? CursorLockMode.Locked : CursorLockMode.None;
    }

    private void LookAtPlayer()
    {
        Vector3 direction = player.transform.position - transform.position;
        direction.y = 0f;
        transform.rotation = Quaternion.LookRotation(direction);
    }
}