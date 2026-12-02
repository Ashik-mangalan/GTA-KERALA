using UnityEngine;

[RequireComponent(typeof(Collider))]
public class GtaKeralaMissionTrigger : MonoBehaviour
{
    [SerializeField] string missionId = "veyrapuram_first_visit";
    [SerializeField] GtaKeralaMissionManager missionManager;

    public bool IsCurrentObjective => missionManager && !missionManager.IsMissionCompleted &&\n        missionManager.ActiveMissionId == missionId;\n\n    void Awake()
    {
        if (!missionManager) missionManager = FindObjectOfType<GtaKeralaMissionManager>();
        Collider trigger = GetComponent<Collider>();
        trigger.isTrigger = true;
    }

    void Start()
    {
        RefreshState();
    }

    public void RefreshState()
    {
        if (!missionManager) missionManager = FindObjectOfType<GtaKeralaMissionManager>();
        if (!missionManager) return;

        bool isCurrentObjective = !missionManager.IsMissionCompleted &&
            missionManager.ActiveMissionId == missionId;
        if (gameObject.activeSelf != isCurrentObjective)
            gameObject.SetActive(isCurrentObjective);
    }

    void OnTriggerEnter(Collider other)
    {
        GtaKeralaPlayerController player = other.GetComponentInParent<GtaKeralaPlayerController>();
        if (!player || !missionManager) return;

        missionManager.CompleteActiveMission(missionId);
    }
}
