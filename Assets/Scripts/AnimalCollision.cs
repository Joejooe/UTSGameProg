using UnityEngine;

public class AnimalCollision : MonoBehaviour
{
    private void OnTriggerEnter2D(Collider2D other)
    {
        var animal = other.GetComponent<AnimalSound>();

        if (animal != null)
        {
            Debug.Log(animal.Sound);
        }
    }
}
