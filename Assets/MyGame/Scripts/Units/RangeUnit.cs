using System.Collections;
using System.Collections.Generic;
using UnityEngine;
using DG.Tweening;

public class RangeUnit : MonoBehaviour
{
    public float ShootDistance = 10f;
    public float ShootRate = 1f;
    public float Damage = 10f;
    public LayerMask EnemyLayer;
    private float shootCooldown;
    public Transform Parent;
    public Transform Player, Gun;
    public float AnimSpeed, AnimForce;
    public AudioSource ShootSound;
    private void Update()
    {
        shootCooldown -= Time.deltaTime;

        Collider[] enemies = Physics.OverlapSphere(Parent.position, ShootDistance, EnemyLayer);
        Transform closestEnemy = FindClosestEnemy(enemies);
        if (closestEnemy != null && Vector3.Distance(closestEnemy.position, Parent.position) < ShootDistance)
        {
            Parent.LookAt(closestEnemy.position);
        }
        if (enemies.Length > 0 && shootCooldown <= 0)
        {
            if (closestEnemy != null)
            {
                ShootAt(closestEnemy);
                shootCooldown = ShootRate;
            }
        }
    }

    private Transform FindClosestEnemy(Collider[] enemies)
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

    private void ShootAt(Transform enemy)
    {
        ShootSound.Play();
        Vector3 dir = (enemy.position - Parent.position).normalized;
        if (Physics.Raycast(Parent.position, dir, out RaycastHit hit, ShootDistance))
        {
            if (hit.transform.tag == "Enemy")
            {
                EnemyHp hp = hit.transform.GetComponent<EnemyHp>();
                if (hp != null)
                {
                    hp.TakeDamage(Damage);
                }
            }
            Sequence animation = DOTween.Sequence();
            animation
                .Append(Gun.DOLocalRotate(new Vector3(0, 0, -AnimForce), AnimSpeed).SetEase(Ease.OutSine))
                .Append(Gun.DOLocalRotate(Vector3.zero, AnimSpeed));
        }
    }

    private void OnDrawGizmosSelected()
    {
        Gizmos.color = Color.red;
        Gizmos.DrawWireSphere(Parent.position, ShootDistance);
    }
}
