using UnityEngine;
using DG.Tweening;

public class MeeleUnit : MonoBehaviour
{
    public float ViewRange;
    public float AttackRange = 2f;
    public float AttackRate = 1f;
    public float MoveSpeed = 3f;
    public float Damage = 10f;
    public LayerMask EnemyLayer;
    public Transform Parent, Gun;
    public float AnimSpeed, AnimForce;
    private float attackCooldown;

    void Update()
    {
        attackCooldown -= Time.deltaTime;

        Collider[] enemies = Physics.OverlapSphere(Parent.position, ViewRange, EnemyLayer);
        Transform closestEnemy = FindClosestEnemy(enemies);

        if (closestEnemy != null)
        {
            float distance = Vector3.Distance(Parent.position, closestEnemy.position);

            // Поворачиваемся к врагу
            Parent.LookAt(closestEnemy.position);

            if (distance > AttackRange)
            {
                // Двигаемся к врагу
                Parent.position = Vector3.MoveTowards(Parent.position, closestEnemy.position, MoveSpeed * Time.deltaTime);
            }
            else if (attackCooldown <= 0)
            {
                // Атакуем врага
                Collider[] hitEnemies = Physics.OverlapSphere(Parent.position, AttackRange, EnemyLayer);
                foreach (var hit in hitEnemies)
                {
                    if (hit.CompareTag("Enemy"))
                    {
                        EnemyHp hp = hit.GetComponent<EnemyHp>();
                        if (hp != null)
                        {
                            hp.TakeDamage(Damage);
                            break; // бьём одного
                        }
                    }
                }
                Sequence animation = DOTween.Sequence();
                animation
                    .Append(Gun.DOLocalRotate(new Vector3(0, 90, -AnimForce), AnimSpeed).SetEase(Ease.OutSine))
                    .Append(Gun.DOLocalRotate(new Vector3(0, 30, AnimForce * 2.5f), AnimSpeed).SetEase(Ease.OutSine))
                    .Append(Gun.DOLocalRotate(Vector3.zero, AnimSpeed));
                attackCooldown = AttackRate;
            }
        }
    }

    Transform FindClosestEnemy(Collider[] enemies)
    {
        Transform closest = null;
        float minDist = Mathf.Infinity;

        foreach (Collider enemy in enemies)
        {
            float dist = Vector3.Distance(Parent.position, enemy.transform.position);
            if (dist < minDist)
            {
                minDist = dist;
                closest = enemy.transform;
            }
        }

        return closest;
    }

    void OnDrawGizmosSelected()
    {
        Gizmos.color = Color.yellow;
        Gizmos.DrawWireSphere(Parent.position, AttackRange);
    }
}
