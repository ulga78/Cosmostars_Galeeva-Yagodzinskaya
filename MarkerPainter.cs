using UnityEngine;

public class MarkerPainter : MonoBehaviour
{
    public GameObject[] markers;

    void Start()
    {
        foreach (GameObject marker in markers)
        {
            if (marker == null) continue;

            Renderer r = marker.GetComponent<Renderer>();
            if (r != null)
            {
                r.material.color = Color.green;
            }
            else
            {
                Debug.Log(marker.name + " has no Renderer");
            }
        }
    }
}