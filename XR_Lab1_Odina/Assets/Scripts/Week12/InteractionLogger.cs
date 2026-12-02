using UnityEngine;
using System;
using System.IO;

// Week 12, Session 1 — Task 2 (code given in the lab sheet).
public class InteractionLogger : MonoBehaviour
{
    private string logPath;
    private float sessionStart;

    void Awake()
    {
        string dir = Application.persistentDataPath;
        string stamp =
            DateTime.Now.ToString("yyyyMMdd_HHmmss");
        logPath = Path.Combine(
            dir, $"PlaytestLog_{stamp}.csv");
        File.WriteAllText(logPath,
            "Timestamp,ElapsedSec,EventType,Detail\n");
        sessionStart = Time.realtimeSinceStartup;
        Debug.Log("Playtest log file: " + logPath);
    }

    public void LogEvent(string eventType, string detail = "")
    {
        float elapsed =
            Time.realtimeSinceStartup - sessionStart;
        string line = $"{DateTime.Now:HH:mm:ss}," +
            $"{elapsed:F1},{eventType},{detail}\n";
        File.AppendAllText(logPath, line);
    }

    // Wire these to a UI button, a trigger collider, or call
    // them directly from your own interaction scripts.
    public void LogTaskStart(string taskName) =>
        LogEvent("TaskStart", taskName);

    public void LogTaskComplete(string taskName) =>
        LogEvent("TaskComplete", taskName);

    public void LogStruggle(string note) =>
        LogEvent("Struggle", note);
}
