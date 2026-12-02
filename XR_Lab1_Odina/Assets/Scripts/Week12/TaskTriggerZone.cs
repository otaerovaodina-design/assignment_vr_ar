using UnityEngine;

// Week 12 — completes a PlaytestTask when the player (anything tagged MainCamera, or any
// CharacterController / XR Origin collider) enters this trigger.
[RequireComponent(typeof(Collider))]
public class TaskTriggerZone : MonoBehaviour
{
    public PlaytestTask task;
    public Transform player;           // e.g. the Main Camera of the XR Origin
    public float radius = 1.0f;        // distance check works even without physics on the rig

    void Update()
    {
        if (task == null || player == null) return;
        Vector3 a = player.position; a.y = 0f;
        Vector3 b = transform.position; b.y = 0f;
        if (Vector3.Distance(a, b) <= radius) task.CompleteTask();
    }
}
