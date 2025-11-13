using UnityEngine;

public class CropCollector : MonoBehaviour
{
    private static int cropsCollected = 0;

    private void OnTriggerEnter2D(Collider2D other)
    {
        if (other.CompareTag("Player"))
        {
            cropsCollected++;

            Debug.Log($"Crop harvested: {cropsCollected}");
            Destroy(gameObject);
        }
    }
}