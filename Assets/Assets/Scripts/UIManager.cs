using UnityEngine;
using TMPro; // TextMeshPro

// Mengatur tampilan UI. Pasang di objek "Managers".
public class UIManager : MonoBehaviour
{
    public static UIManager Instance;

    [Header("HUD")]
    public TMP_Text scoreText;
    public TMP_Text timerText;
    public TMP_Text speedText;
    public CarController car; // untuk membaca kecepatan

    [Header("Panel")]
    public GameObject levelCompletePanel;
    public GameObject gameOverPanel;
    public TMP_Text finalScoreText;

    void Awake()
    {
        Instance = this;
        if (levelCompletePanel) levelCompletePanel.SetActive(false);
        if (gameOverPanel) gameOverPanel.SetActive(false);
    }

    void Update()
    {
        if (car != null && speedText != null)
            speedText.text = Mathf.Abs(Mathf.RoundToInt(car.SpeedKmh)) + " km/h";
    }

    public void UpdateScore(int score) { if (scoreText) scoreText.text = "Skor: " + score; }

    public void UpdateTimer(float t)
    {
        if (!timerText) return;
        int m = Mathf.FloorToInt(t / 60f);
        int s = Mathf.FloorToInt(t % 60f);
        timerText.text = string.Format("{0:00}:{1:00}", m, s);
    }

    public void ShowLevelComplete(int finalScore)
    {
        if (levelCompletePanel) levelCompletePanel.SetActive(true);
        if (finalScoreText) finalScoreText.text = "Skor Akhir: " + finalScore;
        UpdateScore(finalScore);
    }

    public void ShowGameOver() { if (gameOverPanel) gameOverPanel.SetActive(true); }
}
