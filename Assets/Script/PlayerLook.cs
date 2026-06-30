using UnityEngine;
using Unity.Cinemachine; // ใช้ Namespace ของ Unity 6

public class Look : MonoBehaviour
{
    [Header("Cinemachine Reference")]
    [SerializeField] private CinemachinePanTilt panTiltCamera;

    [Header("Rotation Settings")]
    [Tooltip("ความเร็วในการหันหน้าตามกล้อง")]
    [SerializeField] private float rotationSpeed = 15f;

    void LateUpdate()
    {
        if (panTiltCamera == null) return;

        // 1. ดึงค่ามุมแนวราบ (Pan) ของกล้องที่อิงกับโลก
        float targetYRotation = panTiltCamera.PanAxis.Value;

        // 2. สั่งให้ตัวละครล็อกมุมหมุนตามมุมกล้องทันที (ไม่มี Lerp/Slerp มาหน่วง)
        transform.rotation = Quaternion.Euler(0f, targetYRotation, 0f);
    }
}