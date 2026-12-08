using UnityEngine;

public class Task4_TryCountGold : MonoBehaviour
    {
        public GameObject[] coins;
        public int goldValue = 5;

        void Start()
        {
           int count;
           bool found = TryCountGold(coins, goldValue, out count);

           if (found)
           {
            Debug.Log("gold coins" + count);

           }

        }

        bool TryCountGold(GameObject[] coins, int goldValue, out count)
        {
            count = 0
            if (coins == null)
            {
                return false;
            }
            foreach (GameObject coin in coins)
            {
                if (coin == null) continue;

                CoinData data = coin.GetComponent<CoinData>();
                if (data != null && data.value >= goldValue)
                {
                    count++;
                }
            }
        }
        return count > 0;
    }
