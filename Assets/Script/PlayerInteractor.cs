using UnityEngine;
using UnityEngine.InputSystem;

public class PlayerInteractor : MonoBehaviour
{
    public float interactRadius = 2f;
    public PlayerFreezeStatus freezeStatus; // ลาก component นี้มาใส่ (อยู่บน GameObject เดียวกัน)

    void Update()
    {
        if (Keyboard.current.eKey.wasPressedThisFrame)
        {
            TryInteract();
        }
    }

    void TryInteract()
    {
        if (freezeStatus.IsFrozen)
        {
            Debug.Log("กำลัง Freeze อยู่ ทำอะไรไม่ได้ตอนนี้");
            return;
        }

        Collider[] hits = Physics.OverlapSphere(transform.position, interactRadius);

        foreach (Collider hit in hits)
        {
            IInteractable interactable = hit.GetComponent<IInteractable>();

            if (interactable != null)
            {
                interactable.Interact();
                return;
            }
        }

        Debug.Log("ไม่มีอะไรให้ interact ในระยะนี้");
    }
}