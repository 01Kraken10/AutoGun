using System.Collections;
using System.Collections.Generic;
using Unity.VisualScripting;
using UnityEngine;

public class ChangeClass : MonoBehaviour
{
    public Transform RayPos;
    RaycastHit hit;
    public GameObject UnitUI;
    public int ChoosedClass;
    public CameraMove cameraMove;
    public float Distance;
    void Update()
    {
        Physics.Raycast(RayPos.transform.position, RayPos.transform.forward, out hit, Distance);
        if (hit.transform != null)
        {
            if (hit.transform.GetComponent<UnitMain>())
            {
                if (Input.GetKey(KeyCode.E))
                {
                    Time.timeScale = 0;
                    UnitUI.SetActive(true);
                    Cursor.lockState = CursorLockMode.None;
                }
            }
        }
    }
    public void ChooseClass(int ClassIndex)
    {
        Time.timeScale = 1;
        Cursor.lockState = CursorLockMode.Locked;
        ChoosedClass = ClassIndex;
        hit.transform.GetComponent<UnitMain>().SetClass(ClassIndex);
    }
}
