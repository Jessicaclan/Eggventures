using System.Collections;
using System.Collections.Generic;
using UnityEngine;

public class Key : MonoBehaviour
{
    private void OnTriggerEnter2D(Collider2D other)
    {
        if (other.gameObject.CompareTag("Player"))
        {
            DoorOpen.instance.OpenDoor();     
            Destroy (GameObject.FindWithTag("Closed"));
        }
    }
}


