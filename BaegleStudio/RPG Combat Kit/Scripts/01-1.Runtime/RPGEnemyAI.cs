using UnityEngine;

public class RPGEnemyAI : MonoBehaviour
{
    public Transform target;

    public float moveSpeed = 3;

    RPGCharacter myStats;
    RPGCombat combat;

    private void Awake()
    {
        myStats =
            GetComponent<RPGCharacter>();

        combat =
            GetComponent<RPGCombat>();
    }

    private void Update()
    {
        if (target == null)
            return;

        float distance =
            Vector3.Distance(
                transform.position,
                target.position
            );

        if (distance >
            myStats.statData.attackRange)
        {
            transform.LookAt(target);

            transform.position +=
                transform.forward *
                moveSpeed *
                Time.deltaTime;
        }
        else
        {
            RPGCharacter enemy =
                target.GetComponent<RPGCharacter>();

            if (enemy != null)
                combat.Attack(enemy);
        }
    }
}