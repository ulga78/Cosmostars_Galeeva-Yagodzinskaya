using UnityEngine;

public class LODController : MonoBehaviour
{
    public GameObject[] lodLevels = new GameObject[3];
    public int lod = 2;

    void Start()
    {
        for (int i = 0; i < lodLevels.Length; i++)
        {
            string title = i switch
            {
                0 => "High detail",
                1 => "Medium detail",
                2 => "Low detail",
                _ => "Unknown"
            };

            bool active = (i == lod);

            if (lodLevels[i] != null)
            {
                lodLevels[i].SetActive(active);
            }

            Debug.Log(title + ": " + (active ? "ON" : "OFF"));
        }
    }
}