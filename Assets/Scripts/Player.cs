using System;
using UnityEngine;
using UnityEngine.InputSystem;

public class Player : MonoBehaviour
{
    public float speed = 1.0f;
    private static string IsWalking = "IsWalking";
    private static string IsPunching = "IsPunching";
    private static string Punchstate = "PlayerPunch";
    
    private SpriteRenderer sr;
    private Rigidbody2D rb;
    private Animator animator;
    private Health health;
    public Health enemyHealth;
    
    Vector2 movement = Vector2.zero;
    private float OriginalScaleX = 0;

    
    // Start is called once before the first execution of Update after the MonoBehaviour is created
    void Awake()
    {
        sr = GetComponent<SpriteRenderer>();
        rb = GetComponent<Rigidbody2D>();
        animator = GetComponent<Animator>();
        health = GetComponent<Health>();
        
        OriginalScaleX = transform.localScale.x;
        
    }

    // Update is called once per frame
    void Update()
    {
        movement = Vector2.zero;

        var dValue = Keyboard.current.dKey.value;
        var aValue = Keyboard.current.aKey.value;
        var wValue = Keyboard.current.wKey.value;
        var sValue = Keyboard.current.sKey.value;

        var bLeftClick = Mouse.current.leftButton.wasPressedThisFrame;

        movement += dValue * Vector2.right;
        movement += aValue * Vector2.left;
        movement += wValue * Vector2.up;
        movement += sValue * Vector2.down;
        
        animator.SetBool(IsWalking, movement.sqrMagnitude > 0);
        
        bool inPunchState = animator.GetCurrentAnimatorStateInfo(0).IsName(Punchstate);
        if (inPunchState && !UtilityFunctions.IsAnimationFinished(animator, Punchstate))
            return;
        else
            animator.SetBool(IsPunching, false);
        
        bool isCombatOver = (health != null && health.IsDead) || (enemyHealth != null && enemyHealth.IsDead);

        if (bLeftClick && !isCombatOver)
            animator.SetBool(IsPunching, true);
        
        if (movement.x < 0)
            transform.localScale = new Vector3(-OriginalScaleX, transform.localScale.y, transform.localScale.z);
        else
            transform.localScale = new Vector3(OriginalScaleX, transform.localScale.y, transform.localScale.z);
    }

    private void FixedUpdate()
    {
        rb.MovePosition(rb.position + Time.fixedDeltaTime * speed * movement);
    }

    /*private void OnTriggerEnter2D(Collider2D other)
    {
        if (other.CompareTag(EnemyTag))
            Debug.Log($"trigger with = {other.gameObject.name}");
    }

    private void OnCollisionEnter2D(Collision2D other)
    {
        if (other.collider.CompareTag(EnemyTag))
            Debug.Log($"collision with = {other.gameObject.name}");
    }*/
}