using UnityEngine;

[RequireComponent(typeof(Collider))]
public class GtaKeralaMissionTrigger : MonoBehaviour
{
    [SerializeField] string missionId = "veyrapuram_first_visit";
    [SerializeField] GtaKeralaMissionManager missionManager;

    void Awake()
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
        if (missionManager && missionManager.IsMissionCompleted &&
            missionManager.ActiveMissionId == missionId)
            gameObject.SetActive(false);
    }

    void OnTriggerEnter(Collider other)
    {
        GtaKeralaPlayerController player = other.GetComponentInParent<GtaKeralaPlayerController>();
        if (!player || !missionManager) return;

        if (missionManager.CompleteActiveMission(missionId))
            gameObject.SetActive(false);
    }
}
