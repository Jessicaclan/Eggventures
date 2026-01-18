using System.Collections;
using System.Collections.Generic;
using UnityEngine;

public class Platform : MonoBehaviour

{
    [SerializeField] private Transform[] points;
    [SerializeField] private int startPoint;
    [SerializeField] private float speed;
    private int i;


    private void Start()
    {
        transform.position = points[startPoint].position;
    }




    void Update()
    {
        if(Vector2.Distance(transform.position, points[i].position) < 0.02f)
        {
            i++;

            if ( i == points.Length)
            {
                i = 0;
            }
        }
       
        transform.position = Vector2.MoveTowards(transform.position, points[i].position, speed * Time.deltaTime);   

    }

    private void OnCollisionEnter2D(Collision2D collision)
    {
        collision.transform.SetParent(transform);
    }

    private void OnCollisionExit2D(Collision2D collision)
    {
        collision.transform.SetParent(null);
    }
}

    