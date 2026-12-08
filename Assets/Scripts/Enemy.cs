using UnityEngine;

public class Enemy : MonoBehaviour
{
    public float speed = 1.0f;
    //public float attackRange = 1.2f;
    public float attackCooldown = 2.0f;
    public int attackDamage = 30;
    public Transform player;

    // Animator parameters
    private static string IsWalking = "IsWalking";
    private static string IsPunching = "IsPunching";
    private static string HurtTrigger = "hurt";
    private static string DeadTrigger = "dead";
    private static string punchAnimationName = "EnemyPunch";
    
    private SpriteRenderer sr;
    private Rigidbody2D rb;
    private Animator animator;
    private Health health;

    private Coroutine attackRoutine;
    private Vector2 movement = Vector2.zero;
    private float OriginalScaleX = 0;
    private bool isDead = false;
    private bool playerInRange = false;
    private bool isHurt = false;

    void Awake()
    {
        sr = GetComponent<SpriteRenderer>();
        rb = GetComponent<Rigidbody2D>();
        animator = GetComponent<Animator>();
        health = GetComponent<Health>();

        OriginalScaleX = transform.localScale.x;
    }

    void Update()
    {
        if (isDead)
        {
            if (animator != null)
            {
                animator.SetBool(IsWalking, false);
                animator.SetBool(IsPunching, false);
            }
            return;
        }

        // Update walking animation when moving
        if (animator != null)
        {
            animator.SetBool(IsWalking, movement.sqrMagnitude > 0);
        }

        // Flip sprite horizontally based on movement direction
        if (movement.x < 0)
        {
            transform.localScale = new Vector3(-OriginalScaleX, transform.localScale.y, transform.localScale.z);
        }
        else if (movement.x > 0)
        {
            transform.localScale = new Vector3(OriginalScaleX, transform.localScale.y, transform.localScale.z);
        }
    }

    private void FixedUpdate()
    {
        if (isDead)
        {
            movement = Vector2.zero;
            return;
        }

        if (player != null && !playerInRange)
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

    private void OnTriggerEnter2D(Collider2D other)
    {
        if (isDead)
        {
            return;
        }

        if (player != null && other.transform == player)
        {
            playerInRange = true;
            StartAttackRoutine();
        }
    }

    private void OnTriggerExit2D(Collider2D other)
    {
        if (player != null && other.transform == player)
        {
            playerInRange = false;
            StopAttackRoutine();
        }
    }

    // Start attack coroutine only if not already running and enemy can attack
    private void StartAttackRoutine()
    {
        if (attackRoutine == null && !isDead && !isHurt && playerInRange)
        {
            attackRoutine = StartCoroutine(AttackLoop());
        }
    }

    // Stop and reset attack coroutine
    private void StopAttackRoutine()
    {
        if (attackRoutine != null)
        {
            StopCoroutine(attackRoutine);
            attackRoutine = null;
        }

        if (animator != null)
        {
            animator.SetBool(IsPunching, false);
        }
    }

    // Waiting 2 seconds between attacks while player is in range
    private System.Collections.IEnumerator AttackLoop()
    {
        Health playerHealth;
        if (player != null)
        {
            playerHealth = player.GetComponent<Health>();
        }
        else
        {
            playerHealth = null;
        }

        while (!isDead && playerInRange && (playerHealth == null || !playerHealth.IsDead))
        {
            if (!isHurt)
            {
                if (animator != null)
                {
                    animator.SetBool(IsPunching, true);
                }
                // Wait until the punch extends
                yield return new WaitUntil(() => UtilityFunctions.IsAnimationFinished(animator, punchAnimationName));

                // Deal damage to player if Health component is present
                if (player != null)
                {
                    if (isDead || !playerInRange || playerHealth == null || playerHealth.IsDead)
                    {
                        if (animator != null)
                        {
                            animator.SetBool(IsPunching, false);
                        }
                        attackRoutine = null;
                        break;
                    }

                    playerHealth.TakeDamage(attackDamage);
                }

                if (animator != null)
                {
                    animator.SetBool(IsPunching, false);
                }
                // 2-second cooldown between attacks
                yield return new WaitForSeconds(attackCooldown);
            }
            else
            {
                yield return null;
            }
        }

        if (animator != null)
        {
            animator.SetBool(IsPunching, false);
        }
        attackRoutine = null;
    }

    // if the player hits the enemy
    public void EnemyHurt(int damage)
    {
        if (isDead)
        {
            return;
        }

        // Cancel and reset attack coroutine on hit
        StopAttackRoutine();

        if (health != null)
        {
            health.TakeDamage(damage);
        }

        bool reachedZeroHealth = (health != null) ? health.IsDead : true;

        if (reachedZeroHealth)
        {
            isDead = true;
            isHurt = false;

            if (animator != null)
            {
                animator.SetTrigger(DeadTrigger);
            }

            if (rb != null)
            {
                rb.linearVelocity = Vector2.zero;
            }
        }
        else
        {
            isHurt = true;

            if (animator != null)
            {
                animator.SetTrigger(HurtTrigger);
            }

            // Resume attack routine after hurt animation finishes if still in range
            StartCoroutine(RecoverFromHurt());
        }
    }

    // Waits until hurt animation finishes before allowing attacks again
    private System.Collections.IEnumerator RecoverFromHurt()
    {
        yield return new WaitForSeconds(0.4f);
        isHurt = false;

        if (!isDead && playerInRange)
        {
            StartAttackRoutine();
        }
    }
    
}
