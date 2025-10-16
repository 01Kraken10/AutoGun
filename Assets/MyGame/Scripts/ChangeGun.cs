using System.Collections;
using System.Collections.Generic;
using UnityEngine;

public class ChangeGun : MonoBehaviour
{
    public GameObject[] Weapons;
    private int currentIndex = 0;

    void Start()
    {
        UpdateWeapon();
    }

    void Update()
    {
        // Смена по колесику мыши
        float scroll = Input.GetAxis("Mouse ScrollWheel");
        if (scroll > 0f)
        {
            currentIndex = (currentIndex + 1) % Weapons.Length;
            UpdateWeapon();
        }
        else if (scroll < 0f)
        {
            currentIndex = (currentIndex - 1 + Weapons.Length) % Weapons.Length;
            UpdateWeapon();
        }

        // Смена по клавише Q
        if (Input.GetKeyDown(KeyCode.Q))
        {
            currentIndex = (currentIndex + 1) % Weapons.Length;
            UpdateWeapon();
        }
    }

    void UpdateWeapon()
    {
        for (int i = 0; i < Weapons.Length; i++)
        {
            Weapons[i].SetActive(i == currentIndex);
        }
    }
}
