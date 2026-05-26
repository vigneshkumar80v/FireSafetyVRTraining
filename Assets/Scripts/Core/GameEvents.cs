public struct FireStartedEvent   { public int fireId; }
public struct FireExtinguishedEvent { public int fireId; }
public struct AlarmActivatedEvent { }
public struct TaskCompletedEvent  { public string taskName; }
public struct TrainingCompleteEvent { public int score; public float timeTaken; }