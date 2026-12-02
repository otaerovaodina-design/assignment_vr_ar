using UnityEngine;

// Week 12 — glue between the scene and InteractionLogger, so tasks can be logged from
// UnityEvents in the Inspector (Select Entered, Button.onClick, trigger zones...) without
// touching any existing script. Each task logs TaskStart once and TaskComplete once;
// completing a task starts `nextTask`, so the tester works through them in order.
public class PlaytestTask : MonoBehaviour
{
    public InteractionLogger logger;
    public string taskName = "Task";
    public bool startOnSceneLoad = false;
    public PlaytestTask nextTask;

    private bool started, completed;

    void Start()
    {
        if (startOnSceneLoad) BeginTask();
    }

    public void BeginTask()
    {
        if (started || logger == null) return;
        started = true;
        logger.LogTaskStart(taskName);
    }

    public void CompleteTask()
    {
        if (completed || logger == null || !started) return; // only counts once the task is active
        completed = true;
        logger.LogTaskComplete(taskName);
        Debug.Log($"PlaytestTask: '{taskName}' complete.");
        if (nextTask != null) nextTask.BeginTask();
    }
}
