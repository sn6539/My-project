using UnityEngine;
using UnityEngine.InputSystem;

[RequireComponent(typeof(CharacterController))]
public class PlayerMovement : MonoBehaviour
{
    public float moveSpeed = 5f;
    public InputActionAsset inputActions;
    public PlayerFreezeStatus freezeStatus; // ลาก component นี้มาใส่ (อยู่บน GameObject เดียวกัน)

    private CharacterController controller;
    private InputAction moveAction;
    private Vector3 computedMoveDirection;

    void Awake()
    {
        controller = GetComponent<CharacterController>();
        moveAction = inputActions.FindActionMap("Player").FindAction("Move");
    }

    void OnEnable()
    {
        moveAction.Enable();
    }

    void OnDisable()
    {
        moveAction.Disable();
    }

    void FixedUpdate()
    {
        // ถ้ากำลัง freeze อยู่ ไม่ต้องคำนวณทิศทางใหม่เลย ปล่อยให้ computedMoveDirection เป็นศูนย์ค้างไว้
        if (freezeStatus.IsFrozen)
        {
            computedMoveDirection = Vector3.zero;
            return;
        }

        Vector2 input = moveAction.ReadValue<Vector2>();
        Vector3 direction = (transform.forward * input.y) + (transform.right * input.x);

        if (direction.magnitude > 1f)
        {
            direction.Normalize();
        }

        computedMoveDirection = direction;
    }

    void Update()
    {
        controller.Move(computedMoveDirection * moveSpeed * Time.deltaTime);
    }
}