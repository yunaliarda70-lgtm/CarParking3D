using UnityEngine;

// Timer hitung mundur per level. Pasang di objek "Managers".
public class TimerManager : MonoBehaviour
{
    public static TimerManager Instance;

    public float totalTime = 90f;  // batas waktu level (detik) - ubah per level di Inspector
    public float TimeLeft { get; private set; }
    public float Elapsed { get { return totalTime - TimeLeft; } }

    private bool running = true;

    void Awake() { Instance = this; TimeLeft = totalTime; }

    void Update()
    {
        if (!running) return;

        TimeLeft -= Time.deltaTime;
        if (TimeLeft <= 0f)
        {
            TimeLeft = 0f;
            running = false;
            if (GameManager.Instance != null) GameManager.Instance.GameOver();
        }
        if (UIManager.Instance != null) UIManager.Instance.UpdateTimer(TimeLeft);
    }

    public void StopTimer() { running = false; }
}
