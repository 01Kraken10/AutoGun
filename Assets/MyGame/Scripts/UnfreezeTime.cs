using System.Collections;
using System.Collections.Generic;
using UnityEngine;

public class UnfreezeTime : MonoBehaviour
{
    public void Unfreeze()
    {
        Time.timeScale = 1f;
        Cursor.lockState = CursorLockMode.Locked;
    }
}
