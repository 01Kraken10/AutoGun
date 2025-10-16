using System.Collections;
using System.Collections.Generic;
using UnityEngine;

public class UnitHp : MonoBehaviour
{
    public float CurrentHP, MaxHP;
    public GameObject audioSource;
    public GameObject[] Classes;
    private void OnEnable() {
        CurrentHP = MaxHP;
    }
    public void TakeDamage(float damage)
    {
        CurrentHP -= damage;
        Instantiate(audioSource, transform.position, transform.rotation);
        if (CurrentHP <= 0)
        {
            for (int i = 0; i < Classes.Length; i+=1)
            {
                Classes[i].SetActive(false);
            }
            Classes[3].SetActive(true);
        }
    }
}
