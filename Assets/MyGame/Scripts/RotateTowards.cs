using System.Collections;
using System.Collections.Generic;
using UnityEngine;

public class RotateTowards : MonoBehaviour
{
    public Transform Target;
    public float RotateSpeed;
    void Update()
    {
        transform.rotation = Quaternion.Lerp(transform.rotation, Target.rotation, Time.deltaTime * RotateSpeed);
    }
}
