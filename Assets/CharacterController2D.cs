using UnityEngine;
using UnityEngine.Events;

public class CharacterController2D : MonoBehaviour
{
	[SerializeField] private float JumpForce = 700f;							// Amount of force added when the player jumps.
	[Range(0, 1)] [SerializeField] private float CrouchSpeed = 0f;			// Amount of maxSpeed applied to crouching movement. 1 = 100%
	[Range(0, .3f)] [SerializeField] private float MovementSmoothing = .05f;	// How much to smooth out the movement
	[SerializeField] public bool AirControl = false;							// Whether or not a player can steer while jumping;
	[SerializeField] private LayerMask WhatIsGround;							// A mask determining what is ground to the character
	[SerializeField] private Transform GroundCheck;							// A position marking where to check if the player is grounded.
	[SerializeField] private Transform CeilingCheck;							// A position marking where to check for ceilings
	[SerializeField] private Collider2D CrouchDisableCollider;				// A collider that will be disabled when crouching
    [SerializeField] public bool Grounded;            // Whether or not the player is grounded.


	const float GroundedRadius = .2f; // Radius of the overlap circle to determine if grounded
	const float CeilingRadius = .2f; // Radius of the overlap circle to determine if the player can stand up

	private Rigidbody2D _Rigidbody2D;
	private bool FacingRight = true;  // For determining which way the player is currently facing.
	private Vector3 Velocity = Vector3.zero;


	[Header("Events")] //Overskrift til felt i Unity
	[Space]


	// Events herunder er med til at styre animationer
	public UnityEvent OnLandEvent;


	[System.Serializable]
	public class BoolEvent : UnityEvent<bool> { }

	public BoolEvent OnCrouchEvent;
	[SerializeField] private bool wasCrouching = false;



	private void Awake() // Aktiverer specifikke elementer n�r spillet startes
	{
		_Rigidbody2D = GetComponent<Rigidbody2D>();

		if (OnLandEvent == null)
			OnLandEvent = new UnityEvent();

		if (OnCrouchEvent == null)
			OnCrouchEvent = new BoolEvent();
	}



	private void FixedUpdate() // Opdaterer altid samme m�ngde tid, s� det er ens mellem computere.
	{
		bool wasGrounded = Grounded;
		Grounded = false;

		// The player is grounded if a circlecast to the groundcheck position hits anything designated as ground
		// This can be done using layers instead but Sample Assets will not overwrite your project settings.
		Collider2D[] colliders = Physics2D.OverlapCircleAll(GroundCheck.position, GroundedRadius, WhatIsGround);
		for (int i = 0; i < colliders.Length; i++)
		{
			if (colliders[i].gameObject != gameObject)
			{
				Grounded = true;
				if (!wasGrounded) // Hvis grounded bliver sat til true og ikke var det i forvejen, s� det fordi den lander
					OnLandEvent.Invoke();
			}
		}
	}


	public void Move(float move, bool crouch, bool jump) // Funktionen der laver bev�gelse
	{

		//only control the player if grounded or airControl is turned on
		if (Grounded || AirControl)
		{
			// If crouching
			if (crouch)
			{
				if (!wasCrouching)
				{
					wasCrouching = true;
					OnCrouchEvent.Invoke(true);
				}

				// Reduce the speed by the crouchSpeed multiplier
				move *= CrouchSpeed;

			} else
			{
				if (wasCrouching)
				{
					wasCrouching = false;
					OnCrouchEvent.Invoke(false);
				}
			}



			// Move the character by finding the target velocity
			Vector3 targetVelocity = new Vector2(move * 10f, _Rigidbody2D.velocity.y);
			// And then smoothing it out and applying it to the character
			_Rigidbody2D.velocity = Vector3.SmoothDamp(_Rigidbody2D.velocity, targetVelocity, ref Velocity, MovementSmoothing);



			// If the input is moving the player right and the player is facing left...
			if (move > 0 && !FacingRight)
			{
				// ... flip the player.
				Flip();
			}
			// Otherwise if the input is moving the player left and the player is facing right...
			else if (move < 0 && FacingRight)
			{
				// ... flip the player.
				Flip();
			}
		}



		// If the player should jump...
		if (Grounded && jump)
		{
			// Add a vertical force to the player.
			Grounded = true;
			_Rigidbody2D.AddForce(new Vector2(0f, JumpForce));

		}

		if(crouch)
        {
			_Rigidbody2D.mass = 1000f;
        } else
        {
			_Rigidbody2D.mass = 1f;
        }
	}



	private void Flip()
	{
		// Switch the way the player is labelled as facing.
		FacingRight = !FacingRight;

		// Multiply the player's x local scale by -1.
		Vector3 theScale = transform.localScale;
		theScale.x *= -1;
		transform.localScale = theScale;
	}
}