using System;
using UnityEngine;

public class Health : MonoBehaviour
{
    public int maxHealth = 100;

    // event triggered when health changes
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

    void Start()
    {
        // set starting health at the beginning of play
        currentHealth = Mathf.Max(0, maxHealth);
        Debug.Log($"{gameObject.name} health initialized to: {currentHealth}");
    }

    // reduces health and notifies listeners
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