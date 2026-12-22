using UnityEngine;

public class GameInput : MonoBehaviour
{
    public PlayerControls Controls { get; private set; }

    void Awake()
    {
        Controls = new PlayerControls();
    }

    void OnEnable()
    {
        Controls.Player.Enable();
    }

    void OnDisable()
    {
        Controls.Player.Disable();
    }

    void OnDestroy()
    {
        Controls.Dispose();
    }
}
