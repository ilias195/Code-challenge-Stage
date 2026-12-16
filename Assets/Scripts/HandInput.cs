using UnityEngine;
using UnityEngine.InputSystem;
using System;

public class HandInput : MonoBehaviour
{
    [SerializeField] private InputActionReference grabAction;
    [SerializeField] private InputActionReference useAction;

    public event Action GrabPressed;
    public event Action GrabReleased;

    public event Action UsePressed;
    public event Action UseReleased;

    private void OnEnable()
    {
        grabAction.action.Enable();
        useAction.action.Enable();
    }

    private void OnDisable()
    {
        grabAction.action.Disable();
        useAction.action.Disable();
    }

    private void Update()
    {
        if (grabAction.action.WasPressedThisFrame())
        {
            GrabPressed?.Invoke();
        }

        if (grabAction.action.WasReleasedThisFrame())
        {
            GrabReleased?.Invoke();
        }

        if (useAction.action.WasPressedThisFrame())
        {
            UsePressed?.Invoke();
        }

        if (useAction.action.WasReleasedThisFrame())
        {
            UseReleased?.Invoke();
        }
    }
}
