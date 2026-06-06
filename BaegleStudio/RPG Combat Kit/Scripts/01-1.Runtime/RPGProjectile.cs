using UnityEngine;

public class RPGProjectile : MonoBehaviour
{
    public float speed = 10f;
    public int damage = 20;

    RPGCharacter target;

    public void Setup(
        RPGCharacter targetCharacter,
        int projectileDamage)
    {
        target = targetCharacter;
        damage = projectileDamage;
    }

    void Update()
    {
        if (target == null)
        {
            Destroy(gameObject);
            return;
        }

        transform.position =
            Vector3.MoveTowards(
                transform.position,
                target.transform.position,
                speed * Time.deltaTime);

        if (Vector3.Distance(
            transform.position,
            target.transform.position)
            < 0.2f)
        {
            target.TakeDamage(damage);
            Destroy(gameObject);
        }
    }
}