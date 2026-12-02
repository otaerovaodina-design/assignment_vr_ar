using UnityEngine;

// Week 5, Session 2 — helper for Task 3 + "If You Finish Early" (hybrid / summoned menu).
// Lets you switch the SAME canvas between the four attachment modes without re-parenting by hand:
//   F1 = World-locked, F2 = Hand-locked, F3 = Head-locked (uses HeadLockedMenu), F4 = Summoned (hybrid).
// (F-keys are used because the XR Interaction Simulator already uses letters and digits.)
// In Summoned mode the menu stays world-locked, but pressing F5 (desktop) or the left controller's Menu
// button re-positions it in front of the player.
public class MenuAttachmentSwitcher : MonoBehaviour
{
    public enum Mode { WorldLocked, HandLocked, HeadLocked, Summoned }

    public Mode mode = Mode.WorldLocked;
    public Transform headCamera;
    public Transform handAnchor;
    public HeadLockedMenu headLockedMenu;
    public Vector3 handLocalOffset = new Vector3(0f, 0.12f, 0.12f);
    public float summonDistance = 0.8f;
    public KeyCode summonKey = KeyCode.F5;

    private Vector3 worldPosition;
    private Quaternion worldRotation;
    private Mode appliedMode = (Mode)(-1);

    void Awake()
    {
        worldPosition = transform.position;
        worldRotation = transform.rotation;
    }

    void Update()
    {
        if (Input.GetKeyDown(KeyCode.F1)) mode = Mode.WorldLocked;
        if (Input.GetKeyDown(KeyCode.F2)) mode = Mode.HandLocked;
        if (Input.GetKeyDown(KeyCode.F3)) mode = Mode.HeadLocked;
        if (Input.GetKeyDown(KeyCode.F4)) mode = Mode.Summoned;

        if (mode != appliedMode) Apply(mode);

        if (mode == Mode.Summoned && (Input.GetKeyDown(summonKey) || MenuButtonPressed())) Summon();
    }

    void Apply(Mode m)
    {
        appliedMode = m;
        if (headLockedMenu != null) headLockedMenu.enabled = m == Mode.HeadLocked;

        switch (m)
        {
            case Mode.WorldLocked:
            case Mode.Summoned:
                transform.SetParent(null, true);
                transform.SetPositionAndRotation(worldPosition, worldRotation);
                break;
            case Mode.HandLocked:
                if (handAnchor == null) { Debug.LogWarning("MenuAttachmentSwitcher: no handAnchor assigned."); return; }
                transform.SetParent(handAnchor, false);
                transform.localPosition = handLocalOffset;
                transform.localRotation = Quaternion.Euler(30f, 0f, 0f);
                break;
            case Mode.HeadLocked:
                transform.SetParent(null, true);
                break;
        }
        Debug.Log("Menu attachment mode: " + m);
    }

    static bool MenuButtonPressed()
    {
        var left = UnityEngine.InputSystem.XR.XRController.leftHand;
        if (left == null) return false;
        var menu = left.TryGetChildControl<UnityEngine.InputSystem.Controls.ButtonControl>("menu");
        return menu != null && menu.wasPressedThisFrame;
    }

    public void Summon()
    {
        if (headCamera == null) return;
        Vector3 flatForward = Vector3.ProjectOnPlane(headCamera.forward, Vector3.up).normalized;
        if (flatForward.sqrMagnitude < 0.01f) flatForward = Vector3.forward;
        transform.position = headCamera.position + flatForward * summonDistance + Vector3.down * 0.1f;
        transform.rotation = Quaternion.LookRotation(flatForward, Vector3.up);
    }
}
