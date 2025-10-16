using System.Collections;
using System.Collections.Generic;
using UnityEngine;

public class EnemyHp : MonoBehaviour
{
    public float CurrentHP, MaxHP;
    public GameObject DieEffect;
    public void TakeDamage(float damage)
    {
        CurrentHP -= damage;
        if (CurrentHP <= 0)
        {
            Instantiate(DieEffect, transform.position, Quaternion.identity);
            Destroy(gameObject);
        }
    }
}
