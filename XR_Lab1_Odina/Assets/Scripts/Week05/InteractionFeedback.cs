using UnityEngine;
using UnityEngine.XR.Interaction.Toolkit;

// Week 5, Session 1 — Task 2 (code given in the lab sheet) + "If You Finish Early" overload.
public class InteractionFeedback : MonoBehaviour
{
    private Renderer rend;
    private Color baseColor;

    void Start()
    {
        rend = GetComponent<Renderer>();
        baseColor = rend.material.color;
    }

    // Hovering = the interactor is pointing at / near this object,
    // but has not selected (grabbed/clicked) it yet.
    public void OnHoverStart()
    {
        rend.material.color = Color.yellow;
    }

    public void OnHoverEnd()
    {
        rend.material.color = baseColor;
    }

    // Selecting = the interactor has actually grabbed or clicked it.
    public void OnSelected()
    {
        rend.material.color = Color.cyan;
        Debug.Log(gameObject.name + " was selected.");
    }

    // EXTENSION: XRI passes SelectEnterEventArgs to Select Entered listeners.
    // Wire Select Entered to the *Dynamic* "OnSelected (SelectEnterEventArgs)" entry
    // in the Inspector and the Console will say WHICH interactor (Near-Far / Ray / Direct) did it.
    public void OnSelected(SelectEnterEventArgs args)
    {
        OnSelected();
        var interactor = args.interactorObject as Component;
        string interactorName = interactor != null ? interactor.name : args.interactorObject?.ToString();
        Debug.Log($"{gameObject.name} was selected by interactor: {interactorName} ({args.interactorObject?.GetType().Name})");
    }

    public void OnDeselected()
    {
        rend.material.color = baseColor;
    }
}
