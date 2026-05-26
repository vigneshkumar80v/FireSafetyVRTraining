using UnityEngine;
using System.Collections.Generic;

public class TaskManager : MonoBehaviour
{
    [System.Serializable]
    public class TrainingTask
    {
        public string taskId;
        public string description;
        public bool isCompleted;
    }

    public List<TrainingTask> tasks = new List<TrainingTask>
    {
        new TrainingTask { taskId = "SpotFire",         description = "1. Locate the fire" },
        new TrainingTask { taskId = "ActivateAlarm",    description = "2. Activate fire alarm" },
        new TrainingTask { taskId = "GrabExtinguisher", description = "3. Grab the extinguisher" },
        new TrainingTask { taskId = "ExtinguishFire",   description = "4. Extinguish the fire" },
    };

    private int completedCount = 0;

    void OnEnable()
    {
        EventBus.Subscribe<FireStartedEvent>(OnFireStarted);
        EventBus.Subscribe<AlarmActivatedEvent>(OnAlarmActivated);
        EventBus.Subscribe<TaskCompletedEvent>(OnTaskCompleted);
        EventBus.Subscribe<FireExtinguishedEvent>(OnFireExtinguished);
    }

    void OnDisable()
    {
        EventBus.Unsubscribe<FireStartedEvent>(OnFireStarted);
        EventBus.Unsubscribe<AlarmActivatedEvent>(OnAlarmActivated);
        EventBus.Unsubscribe<TaskCompletedEvent>(OnTaskCompleted);
        EventBus.Unsubscribe<FireExtinguishedEvent>(OnFireExtinguished);
    }

    void OnFireStarted(FireStartedEvent e)    => CompleteTask("SpotFire");
    void OnAlarmActivated(AlarmActivatedEvent e) => CompleteTask("ActivateAlarm");
    void OnFireExtinguished(FireExtinguishedEvent e) => CompleteTask("ExtinguishFire");

    void OnTaskCompleted(TaskCompletedEvent e) => CompleteTask(e.taskName);

    public void CompleteTask(string taskId)
    {
        var task = tasks.Find(t => t.taskId == taskId);
        if (task == null || task.isCompleted) return;

        task.isCompleted = true;
        completedCount++;
        EventBus.Raise(new TaskCompletedEvent { taskName = taskId });

        if (completedCount >= tasks.Count)
        {
            int score = ScoreManager.Instance.GetScore();
            float time = ScoreManager.Instance.GetElapsedTime();
            EventBus.Raise(new TrainingCompleteEvent { score = score, timeTaken = time });
        }
    }
}