using System.Collections;
using System.Collections.Generic;
using UnityEngine;

public class Catapult : MonoBehaviour
{
    
    [SerializeField] private GameObject Player1;
    [SerializeField] private GameObject Player2;
    [SerializeField] private float ForceMultiplier = 1000f;
    [SerializeField] private float ForceDivider = 6f;

    private float position;
    private float distance;
    private float launchForce;

    private PlayerMovement Player1Move;
    private PlayerMovement Player2Move;

    private CharacterController2D AirC1;
    private CharacterController2D AirC2;

    private Animator animator1;
    private Animator animator2;


    // Start is called before the first frame update
    void Start()
    {
        AirC1 = Player1.GetComponent<CharacterController2D>();
        AirC2 = Player2.GetComponent<CharacterController2D>();

        Player1Move = Player1.GetComponent<PlayerMovement>();
        Player2Move = Player2.GetComponent<PlayerMovement>();

        animator1 = Player1.GetComponent<Animator>();
        animator2 = Player2.GetComponent<Animator>();

    }

    // Update is called once per frame
    void Update()
    {
        position = Player2.transform.position.x - Player1.transform.position.x;
        distance = Vector2.Distance(Player1.transform.position, Player2.transform.position);
        launchForce = distance * ForceMultiplier;
 

        if (Input.GetKeyDown(KeyCode.W) && Input.GetKey(KeyCode.DownArrow))
        {
            FindObjectOfType<AudioManager>().Play("ShootPeep");

            animator1.SetBool("IsShooting", true);

            AirC1.AirControl = false;



            if (position > 0)
            {

                ShootPlayer(1, Player1);

            }

            else if (position < 0)
            {

                ShootPlayer(-1, Player1);

            }

        } 



        if (Input.GetKeyDown(KeyCode.UpArrow) && Input.GetKey(KeyCode.S))
        {
            FindObjectOfType<AudioManager>().Play("ShootHoot");

            animator2.SetBool("IsShooting", true);
       
            AirC2.AirControl = false;



            if (position > 0)
            {

                ShootPlayer(-1, Player2);

            }

            else if (position < 0)
            {

                ShootPlayer(1, Player2);

            }

        }



        void ShootPlayer(float i, GameObject Player)
        {

            Player.GetComponent<Rigidbody2D>().AddForce((transform.up * launchForce) / ForceDivider);
            Player.GetComponent<Rigidbody2D>().AddForce((transform.right * i) * launchForce);

        }
    }
}
