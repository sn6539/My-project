using UnityEngine;
// 1. เพิ่ม Namespace ของ Input System ตัวใหม่เข้ามาก่อน
using UnityEngine.InputSystem;

public class CursorController : MonoBehaviour
{
    void Start()
    {
        SetCursorState(true);
    }

    void Update()
    {
        if (Keyboard.current != null && Keyboard.current.escapeKey.wasPressedThisFrame)
        {
            SetCursorState(false);
        }

        if (Mouse.current != null && Mouse.current.leftButton.wasPressedThisFrame && Cursor.lockState == CursorLockMode.None)
        {
            SetCursorState(true);
        }
    }

    private void SetCursorState(bool isLocked)
    {
        if (isLocked)
        {
            Cursor.lockState = CursorLockMode.Locked;
            Cursor.visible = false;
        }
        else
        {
            Cursor.lockState = CursorLockMode.None;
            Cursor.visible = true;
        }
    }
}