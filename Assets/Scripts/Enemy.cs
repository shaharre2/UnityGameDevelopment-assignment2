using UnityEngine;

public class Enemy : MonoBehaviour
{ 
    public float speed = 1.0f;
    private static string IsWalking = "IsWalking";
    public Transform player;
    private SpriteRenderer sr;
    private Rigidbody2D rb;
    private Animator animator;
    
    Vector2 movement = Vector2.zero;
    private float OriginalScaleX = 0;

    
    // Start is called once before the first execution of Update after the MonoBehaviour is created
    void Awake()
    {
        sr = GetComponent<SpriteRenderer>();
        rb = GetComponent<Rigidbody2D>();
        animator = GetComponent<Animator>();

        OriginalScaleX = transform.localScale.x;
        
    }

    // Update is called once per frame
    void Update()
    {
        animator.SetBool(IsWalking, movement.sqrMagnitude > 0);
        
        if (movement.x < 0)
            transform.localScale = new Vector3(-OriginalScaleX, transform.localScale.y, transform.localScale.z);
        else
            transform.localScale = new Vector3(OriginalScaleX, transform.localScale.y, transform.localScale.z);
    }

    private void FixedUpdate()
    {
        if (player != null)
        {
            Vector2 direction = ((Vector2)player.position - rb.position).normalized;
            movement = direction;

            Vector2 newPosition = rb.position + Time.fixedDeltaTime * speed * direction;
            rb.MovePosition(newPosition);
        }
        else
        {
            movement = Vector2.zero;
        }
    }

}
