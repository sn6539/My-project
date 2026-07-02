using UnityEngine;
using System.Collections;

public class PlayerFreezeStatus : MonoBehaviour
{
    public float freezeDuration = 3f;
    public PlayerShieldStatus shieldStatus; // ลาก component นี้มาใส่ (อยู่บน GameObject เดียวกัน)
    public bool IsFrozen { get; private set; }

    void Start()
    {
        GameManager.Instance.OnSearcherHit += HandleHit;
    }

    void OnDisable()
    {
        if (GameManager.Instance != null)
        {
            GameManager.Instance.OnSearcherHit -= HandleHit;
        }
    }

    void HandleHit()
    {
        if (GameManager.Instance.AssignedRole != PlayerRole.Searcher) return;

        // เช็ค Shield ก่อนตัดสินใจ freeze
        if (shieldStatus != null && shieldStatus.TryConsumeShield())
        {
            return; // มี Shield กันไว้ได้ ไม่ freeze
        }

        StartCoroutine(FreezeRoutine());
    }

    IEnumerator FreezeRoutine()
    {
        IsFrozen = true;
        Debug.Log("คนหาติดสถานะ Freeze! ขยับไม่ได้ " + freezeDuration + " วินาที");

        yield return new WaitForSeconds(freezeDuration);

        IsFrozen = false;
        Debug.Log("หายจาก Freeze แล้ว เดินได้ตามปกติ");
    }
}