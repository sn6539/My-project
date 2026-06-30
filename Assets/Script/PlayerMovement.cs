using UnityEngine;
using UnityEngine.InputSystem;

[RequireComponent(typeof(CharacterController))]
public class PlayerMovement : MonoBehaviour
{
    public float moveSpeed = 5f;

    // ลาก Input Action Asset ของคุณมาใส่ช่องนี้ใน Inspector
    public InputActionAsset inputActions;

    private CharacterController controller;
    private InputAction moveAction;

    void Awake()
    {
        controller = GetComponent<CharacterController>();

        // หา Action Map ชื่อ "Player" แล้วหา Action ชื่อ "Move" อยู่ข้างใน
        moveAction = inputActions.FindActionMap("Player").FindAction("Move");
    }

    void OnEnable()
    {
        // ต้องเปิดใช้งาน action ก่อน ไม่งั้นอ่านค่าไม่ได้เลย
        moveAction.Enable();
    }

    void OnDisable()
    {
        // ปิดเมื่อ object ถูกปิด/ทำลาย กันปัญหา memory/input ค้าง
        moveAction.Disable();
    }

    void Update()
    {
        HandleMovement();
    }

    void HandleMovement()
    {
        // 1. อ่านค่า Input จากเมาส์/คีย์บอร์ด (W/A/S/D)
        Vector2 input = moveAction.ReadValue<Vector2>();

        // 2. คำนวณทิศทางการเดินให้สัมพันธ์กับทิศหน้าและขวาของตัวละคร (ที่หมุนตามเมาส์แล้ว)
        Vector3 moveDirection = (transform.forward * input.y) + (transform.right * input.x);

        // 3. ป้องกันปัญหาความเร็วเพิ่มขึ้นเมื่อกดเดินทะแยงมุม (เช่น W + D)
        if (moveDirection.magnitude > 1f)
        {
            moveDirection.Normalize();
        }

        // 4. สั่งให้ Character Controller เคลื่อนที่
        controller.Move(moveDirection * moveSpeed * Time.deltaTime);
    }
}