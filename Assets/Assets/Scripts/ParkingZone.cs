using UnityEngine;

// Mendeteksi mobil di area parkir. Pasang di objek zona parkir (warna khusus)
// yang punya BoxCollider dengan "Is Trigger" dicentang.
// Arah panah biru (sumbu Z) objek ini = arah mobil harus menghadap.
public class ParkingZone : MonoBehaviour
{
    public float maxAngle = 20f;       // toleransi sudut (derajat)
    public float maxSpeedKmh = 1f;     // dianggap berhenti jika di bawah ini
    public float holdTime = 1.5f;      // lama mobil harus diam di dalam zona
    public Vector2 halfSize = new Vector2(1.2f, 2.5f); // setengah lebar (X) & panjang (Z) zona dalam METER

    private float timer;

    void OnTriggerStay(Collider other)
    {
        CarController car = other.attachedRigidbody != null
            ? other.attachedRigidbody.GetComponent<CarController>() : null;
        if (car == null || !car.canDrive) return;

        // Posisi pusat mobil relatif terhadap zona
        Vector3 local = transform.InverseTransformPoint(car.transform.position);
        local = Vector3.Scale(local, transform.lossyScale); // ubah ke satuan meter
        bool inside = Mathf.Abs(local.x) <= halfSize.x && Mathf.Abs(local.z) <= halfSize.y;

        float angle = Vector3.Angle(car.transform.forward, transform.forward);
        bool facingOk = angle <= maxAngle;
        bool stopped = Mathf.Abs(car.SpeedKmh) <= maxSpeedKmh;

        if (inside && facingOk && stopped)
        {
            timer += Time.deltaTime;
            if (timer >= holdTime)
            {
                // Penalti ketidaktepatan: makin miring / jauh dari tengah, makin besar
                float penalty = angle * 0.5f + Mathf.Abs(local.x) * 5f + Mathf.Abs(local.z) * 2f;
                timer = 0f;
                if (GameManager.Instance != null) GameManager.Instance.Win(Mathf.RoundToInt(penalty));
            }
        }
        else timer = 0f;
    }

    void OnTriggerExit(Collider other) { timer = 0f; }
}
