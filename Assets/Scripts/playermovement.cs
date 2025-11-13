using UnityEngine;

public class PlayerMovement : MonoBehaviour
{
    [SerializeField] private float speed = 5f;
    [SerializeField] private float knockbackRecoveryTime = 0.3f;

    private Rigidbody2D rb;
    private Animator animator;
    private Animator hairAnim;
    private Vector2 move;
    private bool isKnockedBack = false;

    void Start()
    {
        rb = GetComponent<Rigidbody2D>();
        animator = GetComponent<Animator>();
        hairAnim = GetComponentInChildren<Animator>();
    }

    void Update()
    {
        if (isKnockedBack)
        {
            return;
        }
            
        move.x = Input.GetAxisRaw("Horizontal");
        move.y = Input.GetAxisRaw("Vertical");

        if (move.magnitude > 1)
            move.Normalize();

        bool isMoving = move.magnitude > 0;
        animator.SetBool("isMoving", isMoving);
        hairAnim.SetBool("isMoving", isMoving);

        if (move.x > 0)
            transform.localScale = new Vector3(1, 1, 1);
        else if (move.x < 0)
            transform.localScale = new Vector3(-1, 1, 1);
    }

    void FixedUpdate()
    {
        if (!isKnockedBack)
        {
            rb.linearVelocity = move * speed;
        }
    }

    public void ApplyKnockback(Vector2 direction, float force)
    {
        isKnockedBack = true;
        animator.SetBool("isKnockedBack", true);
        rb.linearVelocity = Vector2.zero;
        rb.AddForce(direction * force, ForceMode2D.Impulse);
        Invoke(nameof(RecoverFromKnockback), knockbackRecoveryTime);
    }

    private void RecoverFromKnockback()
    {
        animator.SetBool("isKnockedBack", false);
        isKnockedBack = false;
    }
}
