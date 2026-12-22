using UnityEngine;
using UnityEngine.InputSystem;

public class PanelToggle : MonoBehaviour
{
    [Header("Input")]
    [SerializeField] private GameInput _gameInput;

    [Header("Panel_setting")]
    [SerializeField] private GameObject _panel;

    public void Start()
    {
        _panel.SetActive(false);
        _gameInput.Controls.Player.Settings.performed += TogglePanel;
    }

    void OnDestroy()
    {
        _gameInput.Controls.Player.Settings.performed -= TogglePanel;
    }

    public void TogglePanel(InputAction.CallbackContext context)
    {
        _panel.SetActive(!_panel.activeSelf);
        WindRunnerMovement.instance.ChangeLockCamera(_panel.activeSelf);
    }

    public void ClosePanel()
    {
        _panel.SetActive(false);
        WindRunnerMovement.instance.ChangeLockCamera(false);
    }
}
