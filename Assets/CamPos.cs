using System.Collections;
using System.Collections.Generic;
using UnityEngine;

public class CamPos : MonoBehaviour
{
    
    [SerializeField] private Transform camFollow;
    [SerializeField] private  Transform Player1;
    [SerializeField] private  Transform Player2;
    private Vector3 camPos;


    // Start is called before the first frame update



    // Update is called once per frame
    void Update()
    {
        // Giver kameraet positionen der er midt imellem de to players
        Vector3 camPos = new Vector3((Player1.transform.position.x + Player2.transform.position.x)/2,
            (Player1.transform.position.y + Player2.transform.position.y)/2);


        camFollow.transform.position = camPos;

    }
}
