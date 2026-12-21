using UnityEngine;

// Mengatur menang/kalah. Pasang di objek "Managers".
public class GameManager : MonoBehaviour
{
    public static GameManager Instance;

    public CarController car;   // seret mobil ke sini
    private bool gameEnded;

    void Awake() { Instance = this; Time.timeScale = 1f; }

    void Start()
    {
        if (UIManager.Instance != null) UIManager.Instance.UpdateScore(ScoreManager.Instance.CurrentScore);
    }

    // Dipanggil ParkingZone saat parkir benar
    public void Win(int alignmentPenalty)
    {
        if (gameEnded) return;
        gameEnded = true;
        TimerManager.Instance.StopTimer();
        if (car != null) car.canDrive = false;

        int final = ScoreManager.Instance.CalculateFinal(alignmentPenalty,
            TimerManager.Instance.Elapsed, TimerManager.Instance.totalTime);
        UIManager.Instance.ShowLevelComplete(final);
    }

    // Dipanggil TimerManager saat waktu habis
    public void GameOver()
    {
        if (gameEnded) return;
        gameEnded = true;
        if (car != null) car.canDrive = false;
        UIManager.Instance.ShowGameOver();
    }

    // Tombol-tombol UI
    public void Restart() { LevelManager.Instance.RestartLevel(); }
    public void MainMenu() { LevelManager.Instance.LoadMainMenu(); }
    public void NextLevel() { LevelManager.Instance.LoadNextLevel(); }
}
