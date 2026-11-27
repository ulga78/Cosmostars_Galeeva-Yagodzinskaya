using UnityEngine;

public class HintOnce : MonoBehaviour
{
    public GameObject hintPanel;
    public int shows = 0;

    void Start()
    {
        do
        {
            hintPanel.SetActive(true);
            Debug.Log("Hint shown " + shows);
            shows++;
        }
        while (shows < 1);

        hintPanel.SetActive(false);
        Debug.Log("hint closed");
        
        
    }
}