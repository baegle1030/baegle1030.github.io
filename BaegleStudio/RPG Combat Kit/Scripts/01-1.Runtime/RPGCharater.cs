using UnityEngine;
using UnityEngine.Events;

public class RPGCharacter : MonoBehaviour
{
    public RPGStatData statData;

    [Header("Runtime")]
    public int level = 1;

    public int currentHealth;

    public int currentExp;

    public int expToNextLevel = 100;

    public UnityEvent OnDeath;
    public UnityEvent OnLevelUp;

    private void Awake()
    {
        currentHealth = statData.maxHealth;
    }

    public void TakeDamage(int damage)
    {
        currentHealth -= damage;

        RPGDamagePopup.Show(
            transform.position + Vector3.up,
            damage.ToString()
        );

        if (currentHealth <= 0)
        {
            currentHealth = 0;
            Die();
        }
    }

    public void GainExp(int amount)
    {
        currentExp += amount;

        while (currentExp >= expToNextLevel)
        {
            currentExp -= expToNextLevel;
            LevelUp();
        }
    }

    void LevelUp()
    {
        level++;

        currentHealth =
            statData.maxHealth +
            (level - 1) * 20;

        OnLevelUp?.Invoke();
    }

    void Die()
    {
        OnDeath?.Invoke();

        gameObject.SetActive(false);
    }
}