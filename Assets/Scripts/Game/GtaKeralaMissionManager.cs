using UnityEngine;

[DisallowMultipleComponent]
public class GtaKeralaMissionManager : MonoBehaviour
{
    [SerializeField] string activeMissionId;
    [SerializeField] string activeMissionTitle = "A NEW START";
    [SerializeField] string activeMissionDescription = "Explore Veyrapuram and find the Old Town meeting point.";
    [SerializeField] bool isMissionCompleted;

    public string ActiveMissionId => activeMissionId;
    public bool IsMissionCompleted => isMissionCompleted;
    public string HudText => isMissionCompleted
        ? "MISSION COMPLETE  •  " + activeMissionTitle
        : activeMissionTitle + "  •  " + activeMissionDescription;

    public void ConfigureMission(string id, string title, string description)
    {
        activeMissionId = id;
        activeMissionTitle = title;
        activeMissionDescription = description;
        isMissionCompleted = false;
    }

    public bool CompleteActiveMission(string requestedId)
    {
        if (isMissionCompleted || string.IsNullOrEmpty(activeMissionId)) return false;
        if (!string.IsNullOrEmpty(requestedId) && requestedId != activeMissionId) return false;

        isMissionCompleted = true;
        Debug.Log("GTA KERALA mission completed: " + activeMissionTitle);
        return true;
    }

    public void RestoreProgress(bool completed)
    {
        isMissionCompleted = completed;
        if (!completed) return;

        GtaKeralaMissionTrigger[] triggers = FindObjectsOfType<GtaKeralaMissionTrigger>();
        foreach (GtaKeralaMissionTrigger trigger in triggers)
            if (trigger) trigger.RefreshState();
    }
}
