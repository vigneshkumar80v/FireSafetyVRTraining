using UnityEngine;
using TMPro;
using System.Collections.Generic;

public class UIManager : MonoBehaviour
{
    public List<TextMeshProUGUI> taskTexts;
    public TextMeshProUGUI scoreText;
    public TextMeshProUGUI timerText;
    public GameObject completionPanel;

    private TaskManager taskManager;

    void OnEnable()
    {
        EventBus.Subscribe<TaskCompletedEvent>(OnTaskCompleted);
        EventBus.Subscribe<TrainingCompleteEvent>(OnTrainingComplete);
    }

    void OnDisable()
    {
        EventBus.Unsubscribe<TaskCompletedEvent>(OnTaskCompleted);
        EventBus.Unsubscribe<TrainingCompleteEvent>(OnTrainingComplete);
    }

    void Start()
    {
        taskManager = FindFirstObjectByType<TaskManager>();
        completionPanel.SetActive(false);
        RefreshUI();
    }

   void Update()
{
    if (ScoreManager.Instance == null) return;
    
    float elapsed = ScoreManager.Instance.GetElapsedTime();
    int score = ScoreManager.Instance.GetScore();

    if (timerText) timerText.text = $"Time: {elapsed:F0}s";
    if (scoreText) scoreText.text = $"Score: {score}";
}

    void OnTaskCompleted(TaskCompletedEvent e) => RefreshUI();

    void RefreshUI()
    {
        if (taskManager == null) return;
        for (int i = 0; i < taskTexts.Count; i++)
        {
            var task = taskManager.tasks[i];
            
            taskTexts[i].text = task.isCompleted
                ? $"<color=#00FF00> {task.description}</color>"
                : $"{task.description}";
        }
    }

    void OnTrainingComplete(TrainingCompleteEvent e)
    {
        completionPanel.SetActive(true);
        completionPanel.GetComponentInChildren<TextMeshProUGUI>().text =
            $"Training Complete!\nScore: {e.score}/100\nTime: {e.timeTaken:F1}s";
    }
}