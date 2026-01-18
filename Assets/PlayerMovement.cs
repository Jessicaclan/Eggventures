using System.Collections;
using System.Collections.Generic;
using UnityEngine;

public class PlayerMovement : MonoBehaviour
{ // brugt til at bestemme hvilke input variabler der skal bruges for hver player
    [SerializeField] public string horizontalmovement;
    [SerializeField] public string jumpmovement;
    [SerializeField] public string crouchmovement;
    [SerializeField] private float runSpeed = 40f;
    [SerializeField] public CharacterController2D Controller;
    [SerializeField] public Animator animator;
    
    float horizontalMove = 0f;
    public bool jump = false;
    public bool crouch = false;



    // Update is called once per frame
    void Update()
    {
        //Function to make the player move from left to right
        horizontalMove = Input.GetAxisRaw(horizontalmovement) * runSpeed;

        animator.SetFloat("Speed", Mathf.Abs(horizontalMove)); //Mathf.Abs returnerer absolut v�rdi af horizontalMove


        //Function to make the player jump
        if (Input.GetButtonDown(jumpmovement))
        {
            jump = true;
            animator.SetBool("IsJumping", true); // Fort�ller Animatoren at karakteren hopper, og spiller animationen.

        }


        //Function to make the player crouch
        if (Input.GetButtonDown(crouchmovement))
        {
            crouch = true;
        }
        else if (Input.GetButtonUp(crouchmovement))
        {
            crouch = false;
        }
    }



    public void OnLanding()
    {
        animator.SetBool("IsJumping", false); // Hvis karakteren er landet, �ndres animationen.
        animator.SetBool("IsShooting", false);
        Controller.AirControl = true;   
    }



    public void OnCrouching(bool isCrouching)
    {
        animator.SetBool("IsCrouching", isCrouching); //Hvis karakteren croucher, s� spilles crouch animation.
    }


    //Function to make the diamond/coin disappear when the player touches it
    private void OnTriggerEnter2D(Collider2D other)
    { 
        if (other.gameObject.CompareTag("Coins"))
        {
            Destroy(other.gameObject);
            FindObjectOfType<AudioManager>().Play("CoinGet");
        }
        if (other.gameObject.CompareTag("Key"))
        {
            Destroy(other.gameObject);
            FindObjectOfType<AudioManager>().Play("KeyGet");
        }
    }



    //Fixed update is called a fixed amount of times
    void FixedUpdate()
    {
        Controller.Move(horizontalMove * Time.fixedDeltaTime, crouch, jump);
        jump = false;
    }
}
