using UnityEngine;
using UnityEngine.UI;

[DisallowMultipleComponent]
public class GtaKeralaNavigationHud : MonoBehaviour
{
    [SerializeField] Transform player;
    Text navigationText;\n    GtaKeralaMissionTrigger currentTarget;\n    float nextTargetRefresh;

    void Awake()
    {
        if (!player)
        {
            GtaKeralaPlayerController controller = FindObjectOfType<GtaKeralaPlayerController>();
            if (controller) player = controller.transform;
        }
        BuildHud();
    }

    void Update()
    {
        if (!navigationText || !player) return;
        GtaKeralaMissionTrigger[] markers = FindObjectsOfType<GtaKeralaMissionTrigger>();
        GtaKeralaMissionTrigger target = null;
        float nearest = float.MaxValue;
        foreach (GtaKeralaMissionTrigger marker in markers)
        {
            if (!marker || !marker.isActiveAndEnabled || !marker.IsCurrentObjective) continue;
            float distance = Vector3.Distance(player.position, marker.transform.position);
            if (distance < nearest) { nearest = distance; target = marker; }
        }

        if (!target)
        {
            GtaKeralaMissionManager missions = FindObjectOfType<GtaKeralaMissionManager>();
            navigationText.text = missions && missions.IsMissionCompleted
                ? "MALAVARA  •  FREE ROAM"
                : "OBJECTIVE  •  FIND THE MARKER";
            return;
        }

        Vector3 direction = target.transform.position - player.position;
        direction.y = 0f;
        float angle = Vector3.SignedAngle(player.forward, direction, Vector3.up);
        string bearing = Mathf.Abs(angle) < 25f ? "STRAIGHT" :
            (angle > 0f ? "RIGHT" : "LEFT");
        navigationText.text = "OBJECTIVE  •  " + bearing + "  •  " +
            Mathf.RoundToInt(nearest) + " m";
    }

    void BuildHud()
    {
        GameObject canvasObject = GameObject.Find("GTA KERALA Navigation HUD");
        if (!canvasObject)
        {
            canvasObject = new GameObject("GTA KERALA Navigation HUD");
            Canvas canvas = canvasObject.AddComponent<Canvas>();
            canvas.renderMode = RenderMode.ScreenSpaceOverlay;
            canvas.sortingOrder = 19;
            CanvasScaler scaler = canvasObject.AddComponent<CanvasScaler>();
            scaler.uiScaleMode = CanvasScaler.ScaleMode.ScaleWithScreenSize;
            scaler.referenceResolution = new Vector2(1920f, 1080f);
            canvasObject.AddComponent<GraphicRaycaster>();
        }

        GameObject label = new GameObject("Objective Navigation");
        label.transform.SetParent(canvasObject.transform, false);
        RectTransform rect = label.AddComponent<RectTransform>();
        rect.anchorMin = new Vector2(0.5f, 1f);
        rect.anchorMax = new Vector2(0.5f, 1f);
        rect.pivot = new Vector2(0.5f, 1f);
        rect.anchoredPosition = new Vector2(0f, -24f);
        rect.sizeDelta = new Vector2(620f, 54f);
        navigationText = label.AddComponent<Text>();
        navigationText.font = Resources.GetBuiltinResource<Font>("Arial.ttf");
        navigationText.fontSize = 24;
        navigationText.fontStyle = FontStyle.Bold;
        navigationText.alignment = TextAnchor.MiddleCenter;
        navigationText.color = Color.white;
        navigationText.raycastTarget = false;
    }
}
