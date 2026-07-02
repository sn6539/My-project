using UnityEngine;

public class Projectile : MonoBehaviour
{
    public float lifetime = 3f;
    [HideInInspector] public GameObject shooter; // ผู้ที่ยิงกระสุนนี้ออกมา ไม่ให้โดนตัวเอง

    void Start()
    {
        Destroy(gameObject, lifetime);
    }

    void OnTriggerEnter(Collider other)
    {
        // กันกระสุนโดนตัวคนยิงเอง
        if (shooter != null && other.gameObject == shooter)
        {
            return;
        }

        if (other.CompareTag("Player"))
        {
            Debug.Log("กระสุนโดน Player!");
            GameManager.Instance.NotifySearcherHit();
            Destroy(gameObject);
        }
    }
}