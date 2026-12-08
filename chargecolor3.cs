using UnityEngine;

public class chargecolor3 : MonoBehaviour
{
    public Renderer indicator;
    void Start()
    {
      int percent = 75;
      Color color = GetChargeColor(percent);
      if (indicator != null)  
      {
        indicator.material.color = color;
      }
      Debug.Log("Charge:" + percent + "%->" + color);
    }

    Color GetChargeColor(int percent)
    {
        if (percent < 50 )
        {
            return Color.red;
        }
        else if (percent < 100 )
        {
            return Color.yellow;    
        }
        else
        {
            return Color.green;
        }
    }

}
