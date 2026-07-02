using UnityEngine;
using System.Collections;

public class PlayerShieldStatus : MonoBehaviour
{
    [Header("Duration Shield Settings")]
    public float durationCooldownDuration = 30f;

    private bool hasOneTimeShield = false;
    private bool isDurationActive = false;
    private float durationCooldownRemaining = 0f;

    void Update()
    {
        if (durationCooldownRemaining > 0f)
        {
            durationCooldownRemaining -= Time.deltaTime;
        }
    }

    // เรียกจาก ShieldPickup ตอนเดินผ่าน item
    public bool TryCollectShield(ShieldType type, float duration)
    {
        if (type == ShieldType.OneTime)
        {
            if (hasOneTimeShield)
            {
                Debug.Log("มี One-time Shield อยู่แล้ว เก็บเพิ่มไม่ได้");
                return false;
            }

            hasOneTimeShield = true;
            Debug.Log("เก็บ One-time Shield แล้ว");
            return true;
        }
        else // ShieldType.Duration
        {
            if (isDurationActive)
            {
                Debug.Log("Duration Shield กำลังทำงานอยู่ เก็บเพิ่มไม่ได้");
                return false;
            }

            if (durationCooldownRemaining > 0f)
            {
                Debug.Log("Duration Shield ยังอยู่ในคูลดาวน์อีก " + durationCooldownRemaining.ToString("F1") + " วิ");
                return false;
            }

            StartCoroutine(DurationShieldRoutine(duration));
            return true;
        }
    }

    IEnumerator DurationShieldRoutine(float duration)
    {
        isDurationActive = true;
        Debug.Log("Duration Shield เริ่มทำงาน " + duration + " วิ");

        yield return new WaitForSeconds(duration);

        isDurationActive = false;
        durationCooldownRemaining = durationCooldownDuration;
        Debug.Log("Duration Shield หมดฤทธิ์ เข้าคูลดาวน์ " + durationCooldownDuration + " วิ");
    }

    // เรียกจาก PlayerFreezeStatus ก่อน freeze จริง เพื่อเช็คว่ามี Shield กันไว้ไหม
    public bool TryConsumeShield()
    {
        if (isDurationActive)
        {
            Debug.Log("Shield (Duration) กันการโดนยิงไว้ได้!");
            return true; // ยังทำงานต่อไปจนหมดเวลาเอง ไม่ต้องปิดตรงนี้
        }

        if (hasOneTimeShield)
        {
            hasOneTimeShield = false;
            Debug.Log("Shield (One-time) กันการโดนยิงไว้ได้ แต่ใช้หมดไปแล้ว");
            return true;
        }

        return false; // ไม่มี Shield เลย โดนจริง
    }
}