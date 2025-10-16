using System.Collections;
using System.Collections.Generic;
using UnityEngine;

public class CheckPoint : MonoBehaviour
{
    public int MyIndex;
    private void OnTriggerEnter(Collider other) {
        if (other.gameObject.GetComponent<PlayerHp>())
        {
            other.gameObject.GetComponent<PlayerHp>().CurrentCheckpoint = MyIndex;
        }
    }
}
