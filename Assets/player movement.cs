using UnityEngine;
using UnityEngine.InputSystem;

public class playermovement : MonoBehaviour {

    float movex;
    float movey;
    [SerializeField] float speed = 5f;
    [SerializeField] float jump = 500f;
    Rigidbody2D rb;
    bool grounded;
    int score;
    Animator animator;
    SpriteRenderer spriteRenderer;


    // Start is called once before the first execution of Update after the MonoBehaviour is created
    void Start()
    {
        rb = GetComponent<Rigidbody2D>();
        score = 0;
        animator = GetComponent<Animator>();
        spriteRenderer = GetComponent<SpriteRenderer>();
    }

    // Update is called once per frame
    void FixedUpdate()
    {
        rb.linearVelocity = new Vector2(movex*speed, rb.linearVelocity.y);
        //float xmove = movex*speed*Time.fixedDeltaTime;
        //float ymove = movey*speed*Time.fixedDeltaTime;
        //transform.position = new Vector2(transform.position.x + xmove, transform.position.y + ymove);
        if (grounded && movey > 0) {
            rb.AddForce(new Vector2(0, jump));
        }
        if (!Mathf.Approximately(movex, 0f))
        {
            animator.SetBool("isRunning", true);
            spriteRenderer.flipX = movex < 0;
        }
        else
        {
            animator.SetBool("isRunning", false);
        }
    }

    void OnMove(InputValue value)
    {
        Vector2 v = value.Get<Vector2>();
        movex = v.x;
        movey = v.y;
        Debug.Log(v);
    }

    private void OnCollisionEnter2D(Collision2D collision)
    {
        if (collision.gameObject.CompareTag("Ground"))
        {
            grounded = true;
        }
    }

    private void OnCollisionExit2D(Collision2D collision)
    {
        if (collision.gameObject.CompareTag("Ground"))
        {
            grounded = false;
        }
    }
    
    private void OnTriggerEnter2D(Collider2D collision)
    {
        if (collision.gameObject.CompareTag("Collectible"))
        {
            score++;
            collision.gameObject.SetActive(false);
            Debug.Log("Score: " + score);
        }
    }
}


//test publish github