using UnityEngine;
using System;
using System.Collections.Generic;

public class Zona : MonoBehaviour
{
    public event Action BossZona;
    void OnTriggerEnter2D(Collider2D collider)
    {
        if (collider.GetComponent<Player>())
        {
            BossZona?.Invoke();
            Debug.Log("DJD");
        }
    }
}
