using System;
using UnityEngine;

public class Health : MonoBehaviour
{
    public int maxHealth = 100;
    
    // Event triggered whenever health changes (passes new health value)
    public event Action<int> OnHealthChanged;

    private int currentHealth;

    public int CurrentHealth
    {
        get { return currentHealth; }
    }

    public bool IsDead
    {
        get { return currentHealth <= 0; }
    }

    void Awake()
    {
        currentHealth = Mathf.Max(0, maxHealth);
        Debug.Log($"{gameObject.name} health initialized to: {currentHealth}");
    }

    // Reduces health 
    public void TakeDamage(int damage)
    {
        if (damage < 0 || currentHealth <= 0)
        {
            return;
        }

        currentHealth = Mathf.Max(0, currentHealth - damage);
        Debug.Log($"{gameObject.name} health changed to: {currentHealth}");

        if (OnHealthChanged != null)
        {
            OnHealthChanged.Invoke(currentHealth);
        }
        
    }
}