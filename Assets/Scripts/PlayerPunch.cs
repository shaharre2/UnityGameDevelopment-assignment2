using UnityEngine;

public class PlayerPunch : MonoBehaviour
{
    public int damage = 50;
    public string enemyTag = "Enemy";
    public string punchAnimationName = "PlayerPunch";

    private Animator playerAnimator;

    private void Awake()
    {
        playerAnimator = GetComponentInParent<Animator>();
    }

    private void OnTriggerEnter2D(Collider2D other)
    {
        if (playerAnimator == null || !playerAnimator.GetCurrentAnimatorStateInfo(0).IsName(punchAnimationName))
        {
            return;
        }

        if (!other.CompareTag(enemyTag))
        {
            return;
        }

        Health playerHealth = GetComponentInParent<Health>();
        if (playerHealth != null && playerHealth.IsDead)
        {
            return;
        }

        Enemy enemy = other.GetComponent<Enemy>();
        Health enemyHealth = other.GetComponent<Health>();

        if (enemy != null && (enemyHealth == null || !enemyHealth.IsDead))
        {
            enemy.EnemyHurt(damage);
        }
    }
}
