using UnityEngine;

public class Coin : MonoBehaviour
{

    public Color colorOr = Color.orange;
    public int value1 = 50;
    
    public Color colorGreen = Color.green; 
    public int value2 = 20;
    
    public Color colorBlue = Color.blue;
    public int value3 = 10;

    public int coinValue;
    public CoinSpawner Spawner;
    
    void Start()
    {
        SpriteRenderer renderer = GetComponent<SpriteRenderer>();
        int randomType = Random.Range(0, 3);

        if (randomType == 0)
        {
            renderer.color = colorOr;
            coinValue = value1;
        }
        else if (randomType == 1)
        {
            renderer.color = colorGreen;
            coinValue = value2;
        }
        else
        {
            renderer.color = colorBlue;
            coinValue = value3;
        }
    }

    private void OnTriggerEnter2D(Collider2D other)
    {
        if (other.CompareTag("Player"))
        {
            PlayerController player = other.GetComponent<PlayerController>();
            if (player != null)
            {
                player.AddScore(coinValue);
            }

            if (Spawner != null)
            {
                Spawner.CoinCollected();
            }
            
            Destroy(gameObject);
        }
    }
}
