using UnityEngine;

public class RPGCombat : MonoBehaviour
{
    [Header("Combo")]

    public int comboStep;

    public float comboResetTime = 1f;

    float lastAttackTime;


    [Header("Ranged")]
    public bool useProjectile;

    public GameObject projectilePrefab;

    public Transform firePoint;


    RPGCharacter character;

    float nextAttackTime;

    private void Awake()
    {
        character =
            GetComponent<RPGCharacter>();
    }

    public void Attack(RPGCharacter target)
    {
        if (Time.time < nextAttackTime)
            return;

        nextAttackTime =
            Time.time +
            character.statData.attackCooldown;

        int damage =
            character.statData.attackDamage;

        bool crit =
            Random.Range(0f, 100f)
            < character.statData.criticalChance;

        if (crit)
        {
            damage = Mathf.RoundToInt(
                damage *
                character.statData.criticalMultiplier);
        }

        if (useProjectile)
        {
            ShootProjectile(target, damage);
        }
        else
        {
            target.TakeDamage(damage);
        }
        if (Time.time - lastAttackTime >
    comboResetTime)
        {
            comboStep = 0;
        }

        comboStep++;

        if (comboStep > 3)
        {
            comboStep = 1;
        }

        lastAttackTime = Time.time;


        switch (comboStep)
        {
            case 1:
                damage =
                    character.statData.attackDamage;
                break;

            case 2:
                damage =
                    Mathf.RoundToInt(
                        character.statData.attackDamage
                        * 1.5f);
                break;

            case 3:
                damage =
                    character.statData.attackDamage
                    * 2;
                break;
        }
    }

    private void OnDrawGizmosSelected()
    {
        RPGCharacter c =
            GetComponent<RPGCharacter>();

        if (c == null || c.statData == null)
            return;

        Gizmos.color = Color.red;

        Gizmos.DrawWireSphere(
            transform.position,
            c.statData.attackRange
        );
    }
    void ShootProjectile(
    RPGCharacter target,
    int damage)
    {
        GameObject obj =
            Instantiate(
                projectilePrefab,
                firePoint.position,
                firePoint.rotation);

        RPGProjectile projectile =
            obj.GetComponent<RPGProjectile>();

        projectile.Setup(
            target,
            damage);
    }
}