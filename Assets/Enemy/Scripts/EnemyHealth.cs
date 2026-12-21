using System;
using UnityEngine;

public class EnemyHealth : MonoBehaviour
{
    EnemyAI enemy;
    public static Action OnDeath;
    public int MaxHealth { get; private set; }

    public int CurrentHP { get; private set; }

    protected virtual void Awake()
    {
        enemy = GetComponent<EnemyAI>();
    }

    private void OnEnable()
    {
        MaxHealth = enemy.Data.MaxHP;
        CurrentHP = MaxHealth;
    }
    public virtual void TakeDamage(int damage)
    {
        CurrentHP -= damage;

        if (CurrentHP <= 0)
        {
            Die();
        }
    }

    public virtual void Die()
    {
        //Death logic
        OnDeath?.Invoke();
    }
}
