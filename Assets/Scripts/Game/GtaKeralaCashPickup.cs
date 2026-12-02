using UnityEngine;

[RequireComponent(typeof(Collider))]
public class GtaKeralaCashPickup : MonoBehaviour
{
    [SerializeField, Min(1)] int value = 100;
    bool collected;

    void Awake()
    {
        Collider pickupCollider = GetComponent<Collider>();
        pickupCollider.isTrigger = true;
    }

    void OnTriggerEnter(Collider other)
    {
        if (collected) return;
        if (!other.GetComponentInParent<GtaKeralaPlayerController>()) return;

        GtaKeralaGameManager manager = GtaKeralaGameManager.Instance;
        if (!manager) return;

        collected = true;
        manager.AddCash(value);
        gameObject.SetActive(false);
    }
}
