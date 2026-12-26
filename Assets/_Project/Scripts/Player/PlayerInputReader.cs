using System;
using UnityEngine;
using UnityEngine.InputSystem;

// Yeni Input System ile girdileri okur ve diğer scriptlere sade bir API sunar.
// Diğer scriptler tuşları bilmez; klavye/fare ve oyun kolu aynı aksiyonlara bağlıdır.
public class PlayerInputReader : MonoBehaviour
{
    [SerializeField] private InputActionAsset actions;
    [SerializeField] private string actionMapName = "Player";

    private InputActionMap map;
    private InputAction move, aim, aimStick, sneak, flash, throwCoin, lantern, pause;

    public event Action OnFlashPressed;
    public event Action OnThrowPressed;
    public event Action OnLanternPressed;
    public event Action OnPausePressed;

    public Vector2 Move => move.ReadValue<Vector2>();
    public Vector2 PointerScreenPosition => aim.ReadValue<Vector2>();
    public Vector2 AimStick => aimStick.ReadValue<Vector2>();
    public bool IsSneaking => sneak.IsPressed();
    public bool UsingGamepad { get; private set; } // son kullanılan aygıt oyun kolu mu?

    private void Awake()
    {
        map = actions.FindActionMap(actionMapName, throwIfNotFound: true);
        move = Find("Move"); aim = Find("Aim"); aimStick = Find("AimStick"); sneak = Find("Sneak");
        flash = Find("Flash"); throwCoin = Find("Throw"); lantern = Find("Lantern"); pause = Find("Pause");
    }

    private InputAction Find(string actionName) => map.FindAction(actionName, throwIfNotFound: true);

    private void OnEnable()
    {
        flash.performed += HandleFlash;
        throwCoin.performed += HandleThrow;
        lantern.performed += HandleLantern;
        pause.performed += HandlePause;
        map.actionTriggered += TrackDevice;
        map.Enable();
    }

    private void OnDisable()
    {
        flash.performed -= HandleFlash;
        throwCoin.performed -= HandleThrow;
        lantern.performed -= HandleLantern;
        pause.performed -= HandlePause;
        map.actionTriggered -= TrackDevice;
        map.Disable();
    }

    private void TrackDevice(InputAction.CallbackContext ctx) => UsingGamepad = ctx.control.device is Gamepad;
    private void HandleFlash(InputAction.CallbackContext ctx) => OnFlashPressed?.Invoke();
    private void HandleThrow(InputAction.CallbackContext ctx) => OnThrowPressed?.Invoke();
    private void HandleLantern(InputAction.CallbackContext ctx) => OnLanternPressed?.Invoke();
    private void HandlePause(InputAction.CallbackContext ctx) => OnPausePressed?.Invoke();
}
