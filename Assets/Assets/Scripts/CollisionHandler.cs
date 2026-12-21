using UnityEngine;

// Mendeteksi tabrakan mobil dengan rintangan. Pasang di GameObject mobil.
// Semua rintangan harus punya Collider dan Tag "Obstacle".
public class CollisionHandler : MonoBehaviour
{
    public float cooldown = 0.7f; // jeda agar 1 tabrakan tidak terhitung berkali-kali
    private float lastHitTime = -10f;

    void OnCollisionEnter(Collision collision)
    {
        if (!collision.gameObject.CompareTag("Obstacle")) return;
        if (Time.time - lastHitTime < cooldown) return;

        lastHitTime = Time.time;
        if (ScoreManager.Instance != null) ScoreManager.Instance.AddCollision();
    }
}
