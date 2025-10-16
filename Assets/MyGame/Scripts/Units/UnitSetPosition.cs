using System.Collections;
using System.Collections.Generic;
using UnityEngine;

public class UnitSetPosition : MonoBehaviour
{
    public UnitsPos unitsPos;
    private Transform targetPoint;
    private bool hasTarget = false;
    public Transform Parent;
    public int currentPointIndex;
    public float MoveSpeed;
    private void Update()
    {
        if (!hasTarget)
        {
            for (int i = 0; i < unitsPos.IsEmpty.Length; i++)
            {
                if (unitsPos.IsEmpty[i])
                {
                    targetPoint = unitsPos.SetPoints[i];
                    currentPointIndex = i;
                    unitsPos.IsEmpty[i] = false; // Занимаем точку
                    hasTarget = true;
                    break;
                }
            }
        }

        if (hasTarget && targetPoint != null)
        {
            Parent.position = Vector3.MoveTowards(Parent.position, targetPoint.position, Time.deltaTime * MoveSpeed);
        }
    }
    public void FreePosition()
    {
        if (currentPointIndex >= 0)
        {
            unitsPos.IsEmpty[currentPointIndex] = true;
            currentPointIndex = -1;
            hasTarget = false;
            targetPoint = null;
        }
    }
}
