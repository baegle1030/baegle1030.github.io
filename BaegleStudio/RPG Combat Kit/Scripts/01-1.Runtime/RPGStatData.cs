using UnityEngine;

[CreateAssetMenu(
    fileName = "New RPG Stats",
    menuName = "Simple RPG/Stats"
)]
public class RPGStatData : ScriptableObject
{
    public int maxHealth = 100;

    public int attackDamage = 20;

    [Range(0, 100)]
    public float criticalChance = 20;

    public float criticalMultiplier = 2;

    public float attackRange = 2;

    public float attackCooldown = 1;
}