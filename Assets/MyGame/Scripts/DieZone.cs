using System.Collections;
using System.Collections.Generic;
using UnityEngine;

public class DieZone : MonoBehaviour
{
    private void OnTriggerEnter(Collider other) {
        if (other.gameObject.GetComponent<PlayerHp>())
        {
            other.gameObject.GetComponent<PlayerHp>().TakeDamage(99999);
        }
    }
}
