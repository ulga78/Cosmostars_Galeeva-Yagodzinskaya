using UnityEngine;

public class Collectible : MonoBehaviour
{
    public string collectibleId;
    public string displayName;
    public string popupMessage;
    public bool animate = true;
    public float bobHeight = 0.12f;
    public float bobSpeed = 2.1f;
    public float rotationSpeed = 35f;

    private Vector3 startingPosition;
    private bool collected;

    public string Id { get { return collectibleId; } }
    public string Message { get { return string.IsNullOrEmpty(popupMessage) ? GameMessages.GetCollectibleMessage(collectibleId) : popupMessage; } }

    private void Awake()
    {
        startingPosition = transform.position;
    }

    private void Update()
    {
        if (!animate || collected)
            return;

        transform.position = startingPosition + Vector3.up * (Mathf.Sin(Time.time * bobSpeed) * bobHeight);
        transform.Rotate(Vector3.up, rotationSpeed * Time.deltaTime, Space.World);
    }

    private void OnTriggerEnter(Collider other)
    {
        if (collected)
            return;

        PlayerController player = other.GetComponentInParent<PlayerController>();
        if (player != null && player.Manager != null)
            player.Manager.TryCollect(this);
    }

    public void MarkCollected()
    {
        if (collected)
            return;

        collected = true;
        gameObject.SetActive(false);
    }
}
