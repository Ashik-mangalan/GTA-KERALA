using UnityEngine;
using UnityEngine.EventSystems;
using UnityEngine.UI;

[RequireComponent(typeof(Image))]
public class GtaKeralaHoldButton : MonoBehaviour, IPointerDownHandler, IPointerUpHandler, IPointerExitHandler
{
    GtaKeralaPlayerController player;
    bool jumpButton;
    bool pressed;

    public void Initialize(GtaKeralaPlayerController target, bool isJumpButton)
    {
        player = target;
        jumpButton = isJumpButton;
    }

    public void OnPointerDown(PointerEventData eventData)
    {
        pressed = true;
        if (!player) return;
        if (jumpButton) player.RequestJump();
        else player.SetRunHeld(true);
    }

    public void OnPointerUp(PointerEventData eventData) => Release();
    public void OnPointerExit(PointerEventData eventData) => Release();

    void OnDisable() => Release();

    void Release()
    {
        if (!pressed) return;
        pressed = false;
        if (player && !jumpButton) player.SetRunHeld(false);
    }
}
