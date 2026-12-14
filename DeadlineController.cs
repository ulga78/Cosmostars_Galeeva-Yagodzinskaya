using UnityEngine;

public class DeadlineController : MonoBehaviour
{
    private bool consumed;

    private void OnTriggerEnter(Collider other)
    {
        if (consumed)
            return;

        PlayerController player = other.GetComponentInParent<PlayerController>();
        if (player != null && player.Manager != null)
            player.Manager.TryTakeDeadline(this);
    }

    public bool TryConsume()
    {
        if (consumed)
            return false;

        consumed = true;
        gameObject.SetActive(false);
        return true;
    }
}
