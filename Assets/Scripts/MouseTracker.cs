using UnityEngine;
using UnityEngine.InputSystem;

public class MouseTracker : MonoBehaviour
{
    public Vector2 MousePos { get; private set; }

    private void Update()
    {
        MousePos = Mouse.current.position.ReadValue();
    }
}