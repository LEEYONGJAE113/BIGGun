using UnityEngine;
using UnityEngine.InputSystem;

public class MouseTracker : MonoBehaviour
{
    private Vector2 mousePos;
    public Vector2 MousePos => mousePos;
    
    private void Update()
    {
        mousePos = Mouse.current.position.ReadValue();
    }   

    void OnJump() // 디버깅용
    {
        Debug.Log(mousePos);
    }
}