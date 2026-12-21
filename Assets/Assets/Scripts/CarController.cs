using UnityEngine;

// Mengatur pergerakan mobil: gas, rem, belok, rem tangan.
// Pasang di GameObject mobil (harus punya Rigidbody + 4 WheelCollider).
[RequireComponent(typeof(Rigidbody))]
public class CarController : MonoBehaviour
{
    [Header("Wheel Colliders")]
    public WheelCollider frontLeft;
    public WheelCollider frontRight;
    public WheelCollider rearLeft;
    public WheelCollider rearRight;

    [Header("Wheel Meshes (model roda visual)")]
    public Transform frontLeftMesh;
    public Transform frontRightMesh;
    public Transform rearLeftMesh;
    public Transform rearRightMesh;

    [Header("Pengaturan Mobil")]
    public float motorTorque = 1200f;     // tenaga mesin
    public float brakeTorque = 3000f;     // kekuatan rem
    public float handbrakeTorque = 6000f; // kekuatan rem tangan (Space)
    public float maxSpeedKmh = 40f;       // kecepatan maksimum (km/jam)
    public float maxSteerAngle = 30f;     // sudut belok maksimum
    public float steerSmooth = 5f;        // kehalusan setir

    [HideInInspector] public bool canDrive = true; // dimatikan GameManager saat game selesai

    private Rigidbody rb;
    private float currentSteer;

    // Kecepatan searah depan mobil dalam km/jam (negatif = mundur)
    public float SpeedKmh { get; private set; }

    void Start()
    {
        rb = GetComponent<Rigidbody>();
        rb.centerOfMass = new Vector3(0f, -0.5f, 0f); // pusat massa rendah agar tidak mudah terguling
    }

    void FixedUpdate()
    {
        Vector3 vel = rb.GetPointVelocity(rb.worldCenterOfMass);
        SpeedKmh = Vector3.Dot(vel, transform.forward) * 3.6f;

        float v = 0f, h = 0f;
        bool hand = false;
        if (canDrive)
        {
            v = Input.GetAxis("Vertical");     // W / S
            h = Input.GetAxis("Horizontal");   // A / D
            hand = Input.GetKey(KeyCode.Space);
        }

        float motor = 0f, brake = 0f;

        if (!canDrive)
        {
            brake = brakeTorque; // mobil berhenti saat game selesai
        }
        else if (v * SpeedKmh < -1f)
        {
            brake = brakeTorque;                    // arah input berlawanan dengan gerak: rem
        }
        else if (Mathf.Abs(v) > 0.01f)
        {
            if (Mathf.Abs(SpeedKmh) < maxSpeedKmh) motor = v * motorTorque;
        }
        else
        {
            brake = brakeTorque * 0.15f;            // lepas gas: melambat pelan
        }

        // Penggerak roda belakang
        rearLeft.motorTorque = motor;
        rearRight.motorTorque = motor;

        // Rem semua roda
        frontLeft.brakeTorque = brake;
        frontRight.brakeTorque = brake;
        rearLeft.brakeTorque = brake;
        rearRight.brakeTorque = brake;

        // Rem tangan: hanya roda belakang
        if (hand)
        {
            rearLeft.motorTorque = 0f;
            rearRight.motorTorque = 0f;
            rearLeft.brakeTorque = handbrakeTorque;
            rearRight.brakeTorque = handbrakeTorque;
        }

        // Setir halus, makin cepat makin kecil sudut beloknya
        float speedFactor = Mathf.Clamp01(1f - Mathf.Abs(SpeedKmh) / (maxSpeedKmh * 1.5f));
        float targetSteer = h * maxSteerAngle * Mathf.Lerp(0.4f, 1f, speedFactor);
        currentSteer = Mathf.Lerp(currentSteer, targetSteer, Time.fixedDeltaTime * steerSmooth);
        frontLeft.steerAngle = currentSteer;
        frontRight.steerAngle = currentSteer;

        UpdateWheel(frontLeft, frontLeftMesh);
        UpdateWheel(frontRight, frontRightMesh);
        UpdateWheel(rearLeft, rearLeftMesh);
        UpdateWheel(rearRight, rearRightMesh);
    }

    // Sinkronkan model roda visual dengan WheelCollider
    void UpdateWheel(WheelCollider col, Transform mesh)
    {
        if (mesh == null) return;
        col.GetWorldPose(out Vector3 pos, out Quaternion rot);
        mesh.position = pos;
        mesh.rotation = rot * Quaternion.Euler(0f, 0f, 90f);
    }
}
