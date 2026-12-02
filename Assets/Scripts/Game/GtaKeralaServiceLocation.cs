using UnityEngine;

public enum GtaKeralaServiceType
{
    Information,
    Market,
    Fuel,
    Workshop
}

[RequireComponent(typeof(SphereCollider), typeof(Rigidbody))]
public class GtaKeralaServiceLocation : MonoBehaviour
{
    [SerializeField] string serviceName = "Local Service";
    [TextArea, SerializeField] string interactionMessage = "Welcome.";
    [SerializeField] GtaKeralaServiceType serviceType;
    GtaKeralaPlayerController nearbyPlayer;

    public void Configure(string title, string message, GtaKeralaServiceType type)
    {
        serviceName = title;
        interactionMessage = message;
        serviceType = type;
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
        if (!player)
        {
            GtaKeralaPlayerController candidate = FindObjectOfType<GtaKeralaPlayerController>();
            if (candidate && candidate.IsInVehicle && candidate.transform.root == other.transform.root)
                player = candidate;
        }
        if (!player) return;
        nearbyPlayer = player;
        player.SetNearbyService(this);
    }

    void OnTriggerExit(Collider other)
    {
        GtaKeralaPlayerController player = other.GetComponentInParent<GtaKeralaPlayerController>();
        if (!player)
        {
            GtaKeralaPlayerController candidate = FindObjectOfType<GtaKeralaPlayerController>();
            if (candidate && candidate.IsInVehicle && candidate.transform.root == other.transform.root)
                player = candidate;
        }
        if (!player || nearbyPlayer != player) return;
        player.SetNearbyService(null);
        nearbyPlayer = null;
    }

    public void Interact()
    {
        if (!nearbyPlayer) return;
        GtaKeralaGameManager manager = GtaKeralaGameManager.Instance;
        switch (serviceType)
        {
            case GtaKeralaServiceType.Market:
                if (manager) manager.TryBuySnack(25);
                break;

            case GtaKeralaServiceType.Fuel:
            {
                GtaKeralaVehicle vehicle = nearbyPlayer.FindNearbyServiceVehicle();
                if (!vehicle)
                {
                    ShowMessage("Park a vehicle beside the fuel pump to refuel.");
                    return;
                }
                vehicle.Refuel();
                ShowMessage("Vehicle refuelled. Fuel: 100%.");
                break;
            }

            case GtaKeralaServiceType.Workshop:
            {
                GtaKeralaVehicle vehicle = nearbyPlayer.FindNearbyServiceVehicle();
                if (!vehicle)
                {
                    ShowMessage("Bring a vehicle to the workshop service bay.");
                    return;
                }
                vehicle.Repair();
                ShowMessage("Vehicle serviced. Condition: 100%.");
                break;
            }

            default:
                ShowMessage(interactionMessage);
                break;
        }
    }

    void ShowMessage(string message)
    {
        string fullMessage = serviceName.ToUpperInvariant() + " — " + message;
        if (GtaKeralaGameManager.Instance)
            GtaKeralaGameManager.Instance.ShowLocationMessage(fullMessage);
        else
            Debug.Log(fullMessage);
    }

    void OnDisable()
    {
        if (nearbyPlayer) nearbyPlayer.SetNearbyService(null);
        nearbyPlayer = null;
    }
}
