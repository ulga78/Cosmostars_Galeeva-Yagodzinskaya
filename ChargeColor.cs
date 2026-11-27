using UnityEngine;

public class ChargeColor : MonoBehaviour
{
    public Renderer indicator;
    public int charge = 0;

    void Start()
    {
        while (charge < 100)
        {
            charge += 25;
            Color chosenColor;

            if (charge < 50)
            {
                chosenColor = Color.red;
            }
            else if (charge < 100)
            { 
                chosenColor = Color.yellow;
            }
            else
            {
                chosenColor = Color.green;
            }

            indicator.material.color = chosenColor;
            Debug.Log("Charge: " + charge);
        }
    }
}
