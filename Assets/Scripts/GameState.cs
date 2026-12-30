using UnityEngine;

public enum BeaconChoice
{
    None,
    Light,
    KeepDark
}

public class GameState : MonoBehaviour
{
    // Everyone may read the choice, only this class can change it
    public BeaconChoice Beacon { get; private set; } = BeaconChoice.None;

    public void ChooseBeacon(BeaconChoice choice)
    {
        Beacon = choice;
        Debug.Log("Beacon choice: " + choice);
    }
}