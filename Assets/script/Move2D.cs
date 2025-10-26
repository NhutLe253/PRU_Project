using UnityEngine;

[RequireComponent(typeof(Rigidbody2D))]
public class Move2D : MonoBehaviour
{
    public float moveSpeed = 5f;
    public KeyCode moveLeft = KeyCode.A;
    public KeyCode moveRight = KeyCode.D;

    private Rigidbody2D rb;
    private Animator anim;
    private float moveInput;

    void Start()
    {
        rb = GetComponent<Rigidbody2D>();
        rb.gravityScale = 4f;
        rb.freezeRotation = true;

        anim = GetComponent<Animator>();
    }

    void Update()
    {
        moveInput = 0f;
        if (Input.GetKey(moveLeft)) moveInput = -1f;
        if (Input.GetKey(moveRight)) moveInput = 1f;

        if (anim != null)
            anim.SetBool("isWalking", Mathf.Abs(moveInput) > 0.01f);

        // Lật hướng — KHÔNG nên làm trong FixedUpdate
        if (moveInput != 0)
            transform.localScale = new Vector3(
                Mathf.Abs(transform.localScale.x) * Mathf.Sign(moveInput),
                transform.localScale.y,
                transform.localScale.z
            );
    }


    void FixedUpdate()
    {
        rb.linearVelocity = new Vector2(moveInput * moveSpeed, rb.linearVelocity.y);
    }
}
