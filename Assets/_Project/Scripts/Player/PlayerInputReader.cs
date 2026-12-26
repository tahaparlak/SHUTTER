using System;
using UnityEngine;
using UnityEngine.InputSystem;

// Yeni Input System ile girdileri okur ve diğer scriptlere sade bir API sunar.
// Diğer scriptler InputAction'ları bilmez; sadece bu sınıfı kullanır (tek sorumluluk).
public class PlayerInputReader : MonoBehaviour
{
    [SerializeField] private InputActionAsset actions;
    [SerializeField] private string actionMapName = "Player";

    private InputActionMap map;
    private InputAction moveAction;
    private InputAction aimAction;
    private InputAction flashAction;
    private InputAction pauseAction;

    public event Action OnFlashPressed;
    public event Action OnPausePressed;

    public Vector2 Move => moveAction.ReadValue<Vector2>();
    public Vector2 PointerScreenPosition => aimAction.ReadValue<Vector2>();

    private void Awake()
    {
        map = actions.FindActionMap(actionMapName, throwIfNotFound: true);
        moveAction = map.FindAction("Move", throwIfNotFound: true);
        aimAction = map.FindAction("Aim", throwIfNotFound: true);
        flashAction = map.FindAction("Flash", throwIfNotFound: true);
        pauseAction = map.FindAction("Pause", throwIfNotFound: true);
    }

    private void OnEnable()
    {
        flashAction.performed += HandleFlash;
        pauseAction.performed += HandlePause;
        map.Enable();
    }

    private void OnDisable()
    {
        flashAction.performed -= HandleFlash;
        pauseAction.performed -= HandlePause;
        map.Disable();
    }

    private void HandleFlash(InputAction.CallbackContext ctx) => OnFlashPressed?.Invoke();
    private void HandlePause(InputAction.CallbackContext ctx) => OnPausePressed?.Invoke();
}
