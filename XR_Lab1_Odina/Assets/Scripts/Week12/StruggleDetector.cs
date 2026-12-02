using System.Collections.Generic;
using UnityEngine;

// Week 12, Session 1 — "If You Finish Early": flag likely struggles automatically.
//  (a) the player stays inside a small radius for more than `idleSeconds` without any
//      task progress  -> LogStruggle("idle ...")
//  (b) the same control is pressed 3+ times within `repeatWindow` seconds
//      -> LogStruggle("repeated press ...")   (wire RegisterPress("name") to buttons/events)
public class StruggleDetector : MonoBehaviour
{
    public InteractionLogger logger;
    public Transform player;
    public float idleRadius = 0.5f;
    public float idleSeconds = 10f;
    public int repeatCount = 3;
    public float repeatWindow = 2f;

    private Vector3 anchorPos;
    private float anchorTime;
    private bool idleFlagged;
    private readonly Dictionary<string, Queue<float>> presses = new Dictionary<string, Queue<float>>();

    void Start()
    {
        if (player != null) anchorPos = player.position;
        anchorTime = Time.time;
    }

    void Update()
    {
        if (player == null || logger == null) return;

        if (Vector3.Distance(player.position, anchorPos) > idleRadius)
        {
            anchorPos = player.position;
            anchorTime = Time.time;
            idleFlagged = false;
        }
        else if (!idleFlagged && Time.time - anchorTime > idleSeconds)
        {
            idleFlagged = true;
            logger.LogStruggle($"idle >{idleSeconds:F0}s within {idleRadius:F1}m");
        }
    }

    // Call from any button / interaction event. Also resets the idle timer (progress).
    public void RegisterPress(string controlName)
    {
        anchorTime = Time.time;
        idleFlagged = false;
        if (logger == null) return;

        if (!presses.TryGetValue(controlName, out var q))
            presses[controlName] = q = new Queue<float>();
        q.Enqueue(Time.time);
        while (q.Count > 0 && Time.time - q.Peek() > repeatWindow) q.Dequeue();
        if (q.Count >= repeatCount)
        {
            logger.LogStruggle($"repeated press: {controlName} x{q.Count} in {repeatWindow:F0}s");
            q.Clear();
        }
    }
}
