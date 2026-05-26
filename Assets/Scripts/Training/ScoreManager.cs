using UnityEngine;

public class ScoreManager : MonoBehaviour
{
    public static ScoreManager Instance;

    private int score = 100;
    private float startTime;
    private bool isRunning = false;
    private float lastElapsed = 0f;

    void Awake()
    {
        Instance = this;
    }

    void OnEnable()
    {
        EventBus.Subscribe<FireStartedEvent>(OnFireStarted);
        EventBus.Subscribe<TrainingCompleteEvent>(OnTrainingComplete);
        Debug.Log(" ScoreManager subscribed!");
    }

    void OnDisable()
    {
        EventBus.Unsubscribe<FireStartedEvent>(OnFireStarted);
        EventBus.Unsubscribe<TrainingCompleteEvent>(OnTrainingComplete);
    }

    void OnFireStarted(FireStartedEvent e)
    {
        startTime = Time.time;
        isRunning = true;
        Debug.Log($" Timer started at: {startTime}");
    }

    void Update()
    {
        if (!isRunning) return;
        score = Mathf.Max(0, 100 - (int)(GetElapsedTime() / 5f));
    }

   void OnTrainingComplete(TrainingCompleteEvent e)
{
   
    float finalTime = GetElapsedTime();
    isRunning = false;
    Debug.Log($" Training Complete! Score: {score} | Time: {finalTime:F1}s");
}
    public int GetScore() => score;

    public float GetElapsedTime()
{
    if (startTime == 0f) return 0f;
    if (!isRunning) return lastElapsed;
    lastElapsed = Time.time - startTime;
    return lastElapsed;
}
}