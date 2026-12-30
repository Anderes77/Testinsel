using UnityEngine;

public enum BeaconChoice
{
    None,
    Light,
    KeepDark
}

public class GameState : MonoBehaviour
{
    // Everyone may read these values, only this class can change them
    public BeaconChoice Beacon { get; private set; } = BeaconChoice.None;
    public bool IsBeaconLit { get; private set; }

    public void ChooseBeacon(BeaconChoice choice)
    {
        Beacon = choice;
        Debug.Log("Beacon choice: " + choice);
    }

    public void LightBeacon()
    {
        IsBeaconLit = true;
    }
}