using System.Collections;
using System.Collections.Generic;
using UnityEngine;

public class UnitMain : MonoBehaviour
{
    public int UnitClass;
    public GameObject[] ClassGameObjects;
    public void SetClass(int ClassIndex)
    {
        for (int i = 0; i < ClassGameObjects.Length; i+=1)
        {
            ClassGameObjects[i].SetActive(false);
        }
        if (ClassGameObjects[UnitClass].GetComponent<UnitSetPosition>())
        {
            ClassGameObjects[UnitClass].GetComponent<UnitSetPosition>().FreePosition();// кароче если у типа юнита есть этот скрипт то при смене классаа анужно освободить его место в прошлом классе
            //UnitClass = ClassIndex;
        }
        UnitClass = ClassIndex;
        ClassGameObjects[UnitClass].SetActive(true);
    }
}
