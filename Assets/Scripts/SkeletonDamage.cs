using UnityEngine;

public class SkeletonDamage : MonoBehaviour
{
    [SerializeField] private float knockbackForce = 5f;

    private void OnTriggerEnter2D(Collider2D other)
    {
        if (other.CompareTag("Player"))
        {
            var movement = other.GetComponent<PlayerMovement>();
            if (movement != null)
            {
                Vector2 dir = (other.transform.position - transform.position).normalized;
                movement.ApplyKnockback(dir, knockbackForce);
            }

            Debug.Log("Player is hurt.");
        }
    }
}
