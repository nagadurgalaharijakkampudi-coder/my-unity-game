using UnityEngine;

public class Coin : MonoBehaviour
{
    public int coinValue = 10;

    void OnTriggerEnter2D(Collider2D other)
    {
        if (other.CompareTag("Player"))
        {
            GameManager.instance.AddScore(coinValue);
            Destroy(gameObject);
        }
    }

    void Update()
    {
        transform.Rotate(0, 0, 50 * Time.deltaTime);
    }
}
