using UnityEngine;

[RequireComponent(typeof(SphereCollider), typeof(Rigidbody))]
public class GtaKeralaServiceLocation : MonoBehaviour
{
    [SerializeField] string serviceName = "Local Service";
    [TextArea, SerializeField] string interactionMessage = "Welcome.";
    GtaKeralaPlayerController nearbyPlayer;

    public void Configure(string title, string message)
    {
        serviceName = title;
        interactionMessage = message;
    }

    void Awake()
    {
        SphereCollider range = GetComponent<SphereCollider>();
        range.isTrigger = true;
        range.radius = Mathf.Max(range.radius, 3.5f);
        Rigidbody body = GetComponent<Rigidbody>();
        body.isKinematic = true;
        body.useGravity = false;
    }

    void OnTriggerEnter(Collider other)
    {
        GtaKeralaPlayerController player = other.GetComponentInParent<GtaKeralaPlayerController>();
        if (!player) return;
        nearbyPlayer = player;
        player.SetNearbyService(this);
    }

    void OnTriggerExit(Collider other)
    {
        GtaKeralaPlayerController player = other.GetComponentInParent<GtaKeralaPlayerController>();
        if (!player || nearbyPlayer != player) return;
        player.SetNearbyService(null);
        nearbyPlayer = null;
    }

    public void Interact()
    {
        if (!nearbyPlayer) return;
        if (GtaKeralaGameManager.Instance)
            GtaKeralaGameManager.Instance.ShowLocationMessage(serviceName.ToUpperInvariant() + " — " + interactionMessage);
        else
            Debug.Log(serviceName + ": " + interactionMessage);
    }

    void OnDisable()
    {
        if (nearbyPlayer) nearbyPlayer.SetNearbyService(null);
        nearbyPlayer = null;
    }
}
