using UnityEngine;
using System.Collections;

public class PlayerFreezeStatus : MonoBehaviour
{
    public float freezeDuration = 3f;
    public bool IsFrozen { get; private set; }

    void Start()
    {
        // Start() รับประกันว่าทำงานหลัง Awake() ของทุก object ในฉากแล้วแน่นอน
        // ตอนนี้ GameManager.Instance ต้องไม่เป็น null แล้วชัวร์
        GameManager.Instance.OnSearcherHit += HandleHit;
    }

    void OnDisable()
    {
        // ยังคงยกเลิกใน OnDisable เหมือนเดิม แต่เช็คก่อนว่า Instance ยังไม่ถูกทำลายไปก่อน
        // (กันปัญหาตอนปิดเกม/เปลี่ยนฉาก ที่ GameManager อาจถูกทำลายไปก่อน Player)
        if (GameManager.Instance != null)
        {
            GameManager.Instance.OnSearcherHit -= HandleHit;
        }
    }

    void HandleHit()
    {
        if (GameManager.Instance.AssignedRole != PlayerRole.Searcher) return;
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