using UnityEngine;

public class CameraFollow : MonoBehaviour
{
    public Transform target;

    [Header("Camera")]
    [Range(15f, 75f)] public float pitch = 38f;
    public float yaw = 0f;
    public float distance = 8.2f;
    public float lookHeight = 0.85f;
    public float smoothTime = 0.16f;

    [Header("Runtime controls")]
    public bool allowRuntimeAdjustment = true;
    public float rotationSpeed = 70f;
    public float zoomSpeed = 3f;
    public float minDistance = 5f;
    public float maxDistance = 14f;

    private Vector3 velocity;

    private void LateUpdate()
    {
        if (target == null)
            return;

        if (allowRuntimeAdjustment)
        {
            if (Input.GetKey(KeyCode.Q)) yaw -= rotationSpeed * Time.deltaTime;
            if (Input.GetKey(KeyCode.E)) yaw += rotationSpeed * Time.deltaTime;
            if (Input.GetKey(KeyCode.R)) pitch -= rotationSpeed * Time.deltaTime;
            if (Input.GetKey(KeyCode.F)) pitch += rotationSpeed * Time.deltaTime;

            distance -= Input.GetAxis("Mouse ScrollWheel") * zoomSpeed;
            pitch = Mathf.Clamp(pitch, 15f, 75f);
            distance = Mathf.Clamp(distance, minDistance, maxDistance);
        }

        Quaternion rotation = Quaternion.Euler(pitch, yaw, 0f);
        Vector3 focus = target.position + Vector3.up * lookHeight;
        Vector3 desiredPosition = focus + rotation * Vector3.back * distance;

        transform.position = Vector3.SmoothDamp(
            transform.position, desiredPosition, ref velocity, smoothTime);
        transform.LookAt(focus);
    }
}