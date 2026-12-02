using System.Collections.Generic;
using UnityEngine;

public class GtaKeralaTrafficSignal : MonoBehaviour
{
    static readonly List<GtaKeralaTrafficSignal> activeSignals = new List<GtaKeralaTrafficSignal>();
    public static GtaKeralaTrafficSignal[] ActiveSignals => activeSignals.ToArray();

    [Header("Signal timing")]
    [SerializeField, Min(4f)] float greenDuration = 9f;
    [SerializeField, Min(1f)] float amberDuration = 2f;
    [SerializeField, Min(0.5f)] float allRedDuration = 1f;

    Renderer[] redLights;
    Renderer[] amberLights;
    Renderer[] greenLights;
    Vector3 horizontalAxis = Vector3.right;
    float cycleOffset;
    float cycleLength;
    int displayedPhase = -1;

    public void Configure(Vector3 axis, Renderer[] red, Renderer[] amber, Renderer[] green, float offset)
    {
        horizontalAxis = axis.sqrMagnitude > 0.001f ? axis.normalized : Vector3.right;
        redLights = red;
        amberLights = amber;
        greenLights = green;
        cycleOffset = offset;
        cycleLength = (greenDuration + amberDuration + allRedDuration) * 2f;
        UpdateLights(true);
    }

    void OnEnable()
    {
        if (!activeSignals.Contains(this)) activeSignals.Add(this);
    }

    void OnDisable()
    {
        activeSignals.Remove(this);
    }

    void Update()
    {
        UpdateLights(false);
    }

    public bool IsGreenFor(Vector3 travelDirection)
    {
        Vector3 flat = Vector3.ProjectOnPlane(travelDirection, Vector3.up).normalized;
        float alignment = Mathf.Abs(Vector3.Dot(flat, horizontalAxis));
        bool horizontalTravel = alignment >= 0.72f;
        int phase = GetPhase();
        return horizontalTravel ? phase == 0 : phase == 3;
    }

    int GetPhase()
    {
        float t = Mathf.Repeat(Time.time + cycleOffset, cycleLength);
        float phaseLength = greenDuration + amberDuration + allRedDuration;
        if (t < greenDuration) return 0; // horizontal green
        if (t < greenDuration + amberDuration) return 1; // horizontal amber
        if (t < phaseLength) return 2; // all red
        t -= phaseLength;
        if (t < greenDuration) return 3; // vertical green
        if (t < greenDuration + amberDuration) return 4; // vertical amber
        return 5; // all red
    }

    void UpdateLights(bool force)
    {
        if (redLights == null || amberLights == null || greenLights == null) return;
        int phase = GetPhase();
        if (!force && phase == displayedPhase) return;
        displayedPhase = phase;

        bool redOn = phase == 2 || phase == 5;
        bool amberOn = phase == 1 || phase == 4;
        bool horizontalGreen = phase == 0;
        bool verticalGreen = phase == 3;

        // The two approaches in each group share the same phase.
        SetGroup(redLights, redOn || amberOn || (!horizontalGreen && !verticalGreen));
        SetGroup(amberLights, amberOn);
        SetGroup(greenLights, horizontalGreen || verticalGreen);
    }

    static void SetGroup(Renderer[] renderers, bool enabled)
    {
        if (renderers == null) return;
        for (int i = 0; i < renderers.Length; i++)
        {
            if (!renderers[i]) continue;
            renderers[i].enabled = enabled;
        }
    }
}
