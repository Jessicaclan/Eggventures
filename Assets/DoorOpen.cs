using System.Collections;
using System.Collections.Generic;
using UnityEngine;

public class DoorOpen : MonoBehaviour
{
    [SerializeField] public static DoorOpen instance;
    [SerializeField] public bool doorOpen = false;

    // Start is called before the first frame update
    void Start()
    {
        if (instance == null)
        {
            instance = this;
        }
    }

    public void OpenDoor()
    {
        doorOpen = true;
    }
}
