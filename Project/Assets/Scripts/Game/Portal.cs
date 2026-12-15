using UnityEngine;

public class Portal : MonoBehaviour
{
    public float enterDuration = 3f;

    private float enterTime;
    private bool isPlayerInside = false;

    void OnTriggerEnter2D(Collider2D other)
    {
        if (!other.CompareTag("Player")) return;
        if (PlayerData.Instance != null && PlayerData.Instance.portalCooldown > 0f) return;

        isPlayerInside = true;
        enterTime = Time.time;

        if (PlayerData.Instance != null)
        {
            PlayerData.Instance.isInPortal = true;
        }
    }

    void OnTriggerStay2D(Collider2D other)
    {
        if (!isPlayerInside || !other.CompareTag("Player")) return;

        if (Time.time - enterTime >= enterDuration)
        {
            isPlayerInside = false;

            if (PortalManager.Instance != null)
            {
                PortalManager.Instance.TeleportPlayer(other.gameObject);
            }
        }
    }

    void OnTriggerExit2D(Collider2D other)
    {
        if (!other.CompareTag("Player")) return;

        isPlayerInside = false;

        if (PlayerData.Instance != null)
        {
            PlayerData.Instance.isInPortal = false;
        }
    }
}