using System.Collections;
using System.Collections.Generic;
using TMPro;
using Unity.Burst.Intrinsics;
using UnityEngine;

public class PlayerHp : MonoBehaviour
{
    public float CurrentHP, MaxHP;
    public GameObject DamageSound;
    public Transform[] CheckPoints;
    public int CurrentCheckpoint;
    public TextMeshProUGUI HpText;
    public void TakeDamage(float damage)
    {
        HpText.text = CurrentHP.ToString();
        Instantiate(DamageSound, transform.position, Quaternion.identity);
        CurrentHP -= damage;
        if (CurrentHP <= 0)
        {
            GetComponent<CharacterController>().enabled = false;
            transform.position = CheckPoints[CurrentCheckpoint].position;
            GetComponent<CharacterController>().enabled = true;
            CurrentHP = MaxHP;
        }
    }
}
