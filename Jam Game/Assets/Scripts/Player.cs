using UnityEngine;

public class Player : MonoBehaviour
{
    private Rigidbody2D rb;
    private SpriteRenderer sr;
    private bool canJump = false;
    private bool canDash = false;
    private bool canMove = true;
    private float tempVel = 0;
    
    [SerializeField]
    private float dashCooldown = 0;
    
    // Start is called once before the first execution of Update after the MonoBehaviour is created
    void Start()
    {
        rb = GetComponent<Rigidbody2D>();
        sr = GetComponent<SpriteRenderer>();
    }

    // Update is called once per frame
    void Update()
    {
        if (dashCooldown < 1.25f)
        {
            dashCooldown += Time.deltaTime;
        }
        else if (!canDash)
        {
            canDash = true;
            sr.color = Color.magenta;
        }
        if (dashCooldown > 0.4f && !canDash)
        {
            canMove = true;
        }

        if (canMove)
        {
            if (rb.gravityScale < 1)
            {
                rb.gravityScale = 1;
            }
            if (Input.GetAxis("Horizontal") != 0)
            {
                rb.linearVelocity = new Vector2(Input.GetAxis("Horizontal") * 5f, rb.linearVelocity.y);
            }

            if (Input.GetAxis("Jump") != 0 && canJump)
            {
                canJump = false;
                rb.linearVelocity = new Vector2(rb.linearVelocity.x, Input.GetAxis("Jump") * 5f);
            }

            if (Input.GetAxis("Fire3") != 0 && canDash)
            {
                canDash = false;
                canMove = false;
                sr.color = Color.white;
                dashCooldown = 0;
                
                if (rb.linearVelocity.x > 0)
                {
                    tempVel = 1f;
                }
                else if (rb.linearVelocity.x < 0)
                {
                    tempVel = -1f;
                }
                else
                {
                    tempVel = 0f;
                }
                
                rb.linearVelocity = new Vector2(tempVel * 10f, 0);
            }
        }
        else
        {
            rb.gravityScale = 0;
        }
    }

    void OnCollisionEnter2D(Collision2D collision)
    {
        if (collision.gameObject.CompareTag("ground"))
        {
            canJump = true;
        }
    }
}
