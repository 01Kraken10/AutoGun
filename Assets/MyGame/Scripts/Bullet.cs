using System.Collections;
using System.Collections.Generic;
using UnityEngine;

public class Bullet : MonoBehaviour
{
    public Vector3 MoveDirection;
    public float speed;
    public float Damage;
    void Update()
    {
        transform.Translate(MoveDirection * speed * Time.deltaTime);
    }
    private void OnTriggerEnter(Collider other) {
        if (other.GetComponent<PlayerHp>())
        {
            other.GetComponent<PlayerHp>().TakeDamage(Damage);
            Destroy(gameObject);
        }
        if (other.GetComponent<UnitHp>())
        {
            other.GetComponent<UnitHp>().TakeDamage(Damage);
            Destroy(gameObject);
        }
    }
}
