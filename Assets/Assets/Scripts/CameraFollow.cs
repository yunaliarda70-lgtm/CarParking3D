using UnityEngine;

// Kamera third person: mengikuti dari belakang mobil dengan halus.
// Pasang di Main Camera, isi 'target' dengan mobil.
public class CameraFollow : MonoBehaviour
{
    public Transform target;                              // mobil
    public Vector3 offset = new Vector3(0f, 4f, -8f);    // posisi relatif di belakang mobil
    public float positionSmooth = 5f;                     // kehalusan posisi
    public float rotationSmooth = 5f;                     // kehalusan rotasi
    public float lookHeight = 1f;                         // tinggi titik yang dilihat

    void LateUpdate()
    {
        if (target == null) return;

        Vector3 desiredPos = target.TransformPoint(offset);
        transform.position = Vector3.Lerp(transform.position, desiredPos, Time.deltaTime * positionSmooth);

        Vector3 lookPoint = target.position + Vector3.up * lookHeight;
        Quaternion desiredRot = Quaternion.LookRotation(lookPoint - transform.position);
        transform.rotation = Quaternion.Slerp(transform.rotation, desiredRot, Time.deltaTime * rotationSmooth);
    }
}
