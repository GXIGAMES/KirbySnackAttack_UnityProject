using UnityEngine;

public class FoodItem : MonoBehaviour
{
    [Header("Food Settings")]
    [SerializeField] private int scoreValue = 10;

    public int ScoreValue => scoreValue;

    private void OnTriggerEnter2D(Collider2D other)
    {
        if (!other.CompareTag("Player"))
            return;

        GameManager.Instance.AddScore(scoreValue);

        Destroy(gameObject);
    }
}