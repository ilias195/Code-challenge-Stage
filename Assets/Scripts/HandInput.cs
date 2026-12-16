using UnityEngine;
using UnityEngine.InputSystem;
using System;

public class HandInput : MonoBehaviour
{
    [SerializeField] private InputActionReference grabAction;
    [SerializeField] private InputActionReference useAction;
    [SerializeField] private InputActionReference modeAction;

    public event Action GrabPressed;
    public event Action GrabReleased;
    public event Action UsePressed;
    public event Action UseReleased;
    public event Action ModePressed;

    private void OnEnable()
    {
        grabAction.action.Enable();
        useAction.action.Enable();
        modeAction?.action.Enable();
    }

    private void OnDisable()
    {
        grabAction.action.Disable();
        useAction.action.Disable();
        modeAction?.action.Disable();
    }

    private void Update()
    {
        if (grabAction.action.WasPressedThisFrame())
            GrabPressed?.Invoke();

        if (grabAction.action.WasReleasedThisFrame())
            GrabReleased?.Invoke();

        if (useAction.action.WasPressedThisFrame())
            UsePressed?.Invoke();

        if (useAction.action.WasReleasedThisFrame())
            UseReleased?.Invoke();

        if (modeAction != null)
        {
            if (modeAction.action.WasPressedThisFrame())
                ModePressed?.Invoke();
        }
    }
}
