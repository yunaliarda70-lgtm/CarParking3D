using UnityEngine;

// Mengatur skor. Pasang di objek kosong "Managers".
public class ScoreManager : MonoBehaviour
{
    public static ScoreManager Instance;

    public int parkScore = 100;          // poin parkir berhasil
    public int collisionPenalty = 10;    // pengurangan per tabrakan
    public float timePenaltyPerSecond = 1f; // pengurangan per detik jika lewat batas "waktu cepat"

    public int Collisions { get; private set; }
    public int FinalScore { get; private set; }

    void Awake() { Instance = this; }

    // Skor sementara yang tampil di layar (100 dikurangi tabrakan)
    public int CurrentScore { get { return Mathf.Max(0, parkScore - Collisions * collisionPenalty); } }

    public void AddCollision()
    {
        Collisions++;
        if (UIManager.Instance != null) UIManager.Instance.UpdateScore(CurrentScore);
    }

    // Dipanggil saat menang: hitung skor akhir
    public int CalculateFinal(int alignmentPenalty, float elapsed, float totalTime)
    {
        float fastLimit = totalTime * 0.5f; // setengah waktu pertama bebas penalti
        float timePenalty = Mathf.Max(0f, elapsed - fastLimit) * timePenaltyPerSecond;
        int score = parkScore - Collisions * collisionPenalty - alignmentPenalty - Mathf.RoundToInt(timePenalty);
        FinalScore = Mathf.Max(0, score);
        return FinalScore;
    }
}
