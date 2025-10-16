using System.Collections;
using UnityEngine;

public class DeleteWithDelay : MonoBehaviour
{
    public float delay = 2f; // время в секундах до удаления

    void Start()
    {
        Destroy(gameObject, delay);
    }
}
