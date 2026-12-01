using UnityEngine;

public class PlayerMovement : MonoBehaviour
{
    public float speed = 5f;

    Rigidbody2D rb;
    Animator anim;
    SpriteRenderer sr;

    void Awake()
    {
        rb = GetComponent<Rigidbody2D>();
        anim = GetComponent<Animator>();
        sr = GetComponent<SpriteRenderer>();
    }

    void Update()
    {
        float x = Input.GetAxisRaw("Horizontal"); // A/D veya sol/sağ ok

        rb.linearVelocity = new Vector2(x * speed, rb.linearVelocity.y);

        anim.SetBool("IsWalking", x != 0);

        if (x != 0)
            sr.flipX = x < 0; // sola giderken karakteri çevir
    }
}