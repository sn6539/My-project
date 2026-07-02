using UnityEngine;

public class ShieldPickup : MonoBehaviour
{
    public ShieldType type;
    public float duration = 5f; // ใช้เฉพาะตอน type = Duration

    void OnTriggerEnter(Collider other)
    {
        if (!other.CompareTag("Player")) return;

        // Hider มองเห็น item ได้ แต่เก็บไม่ได้
        if (GameManager.Instance.AssignedRole != PlayerRole.Searcher) return;

        PlayerShieldStatus shieldStatus = other.GetComponent<PlayerShieldStatus>();
        if (shieldStatus == null) return;

        bool collected = shieldStatus.TryCollectShield(type, duration);

        if (collected)
        {
            Debug.Log("เก็บ Shield (" + type + ") แล้ว");
            Destroy(gameObject);
        }
    }
}