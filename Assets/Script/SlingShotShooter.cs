using UnityEngine;
using UnityEngine.InputSystem;

public class SlingShotShooter : MonoBehaviour
{
    [Header("Aim Reference")]
    public Transform aimSource; // ลาก Main Camera (หรือ Head) มาใส่ - ใช้ทิศทางที่กล้องมองเป็นทิศยิง

    [Header("Prefab & Fire Point")]
    public GameObject projectilePrefab;
    public Transform firePoint;

    [Header("View Model")]
    public GameObject slingshotViewModel; // โมเดลหนังสติ๊กหน้ากล้อง โผล่ตอนดึงเท่านั้น

    [Header("Charge Settings")]
    public float minForce = 5f;
    public float maxForce = 25f;
    public float maxChargeTime = 1.5f;

    private bool isCharging = false;
    private float chargeTimer = 0f;

    void Start()
    {
        // ซ่อนโมเดลไว้ก่อนเป็นค่าเริ่มต้น
        if (slingshotViewModel != null)
        {
            slingshotViewModel.SetActive(false);
        }
    }

    void Update()
    {
        if (!CanShoot())
        {
            // ถ้าอยู่ๆ role/state เปลี่ยนตอนกำลังดึงอยู่ ให้ซ่อนโมเดลด้วย ป้องกันค้าง
            if (isCharging)
            {
                CancelCharge();
            }
            return;
        }

        if (Keyboard.current.spaceKey.wasPressedThisFrame)
        {
            StartCharge();
        }

        if (isCharging && Keyboard.current.spaceKey.isPressed)
        {
            chargeTimer += Time.deltaTime;
            chargeTimer = Mathf.Min(chargeTimer, maxChargeTime);
        }

        if (isCharging && Keyboard.current.spaceKey.wasReleasedThisFrame)
        {
            Shoot();
            EndCharge();
        }
    }

    bool CanShoot()
    {
        if (GameManager.Instance.AssignedRole != PlayerRole.Hider)
        {
            return false;
        }

        if (GameManager.Instance.CurrentState != Gamestate.SearchPhase)
        {
            return false;
        }

        return true;
    }

    void StartCharge()
    {
        isCharging = true;
        chargeTimer = 0f;

        if (slingshotViewModel != null)
        {
            slingshotViewModel.SetActive(true); // โผล่โมเดลตอนเริ่มดึง
        }
    }

    void EndCharge()
    {
        isCharging = false;
        chargeTimer = 0f;

        if (slingshotViewModel != null)
        {
            slingshotViewModel.SetActive(false); // ยิงแล้วซ่อนกลับ
        }
    }

    void CancelCharge()
    {
        isCharging = false;
        chargeTimer = 0f;

        if (slingshotViewModel != null)
        {
            slingshotViewModel.SetActive(false);
        }
    }

    void Shoot()
    {
        float chargeRatio = chargeTimer / maxChargeTime;
        float force = Mathf.Lerp(minForce, maxForce, chargeRatio);

        Vector3 direction = aimSource.forward;

        GameObject proj = Instantiate(projectilePrefab, firePoint.position, Quaternion.LookRotation(direction));

        Projectile projectileScript = proj.GetComponent<Projectile>();
        projectileScript.shooter = this.gameObject;

        Rigidbody rb = proj.GetComponent<Rigidbody>();
        rb.AddForce(direction * force, ForceMode.VelocityChange);

        Debug.Log("ยิงหนังสติ๊ก! ดึงค้าง " + chargeTimer.ToString("F2") + " วิ, แรง: " + force.ToString("F1"));
    }
}