using UnityEngine;
public class CoinSpawner : MonoBehaviour
{
    public GameObject coinPrefab;
    public int batchSize = 5;
    
    public Vector2 minPosition = new Vector2(-50f, -50f);
    public Vector2 maxPosition = new Vector2(50f, 50f);

    private int activeCoins = 0;

    void Awake()
    {
        SpawnBatch();
    }

    public void SpawnBatch()
    {
        activeCoins = batchSize;

        for (int i = 0; i < batchSize; i++)
        {
            float randomX = Random.Range(minPosition.x, maxPosition.x);
            float randomY = Random.Range(minPosition.y, maxPosition.y);
            Vector3 spawnPos = new Vector3(randomX, randomY, 0);
            
            GameObject newCoin = Instantiate(coinPrefab, spawnPos, Quaternion.identity);
            
            Coin coinScript = newCoin.GetComponent<Coin>();
            if (coinScript != null)
            {
                coinScript.Spawner = this;
            }
            
        }
    }
    
    public void CoinCollected()
    {
        activeCoins--;

        if (activeCoins <= 0)
        {
            SpawnBatch();
        }
    }

}

