using UnityEngine;
using UnityEngine.InputSystem;

public class Player : MonoBehaviour
{
    private InputAction moveInput;
    private Vector2 inputForce;
    
    //public float force;
    public float speed;
    public float jumpPower;
    
    public Rigidbody2D myBody;

    public Transform groundCheck; // we will need a point we're going to check at. which is our feet. we will make a child of our player character for this, empty object.
    public float checkSize; // aka checkRadius. circle cast, dynamic collision check. draws a circle around the point we specify. in THIS range, am I touching something? useful in a physics game.
                            // you could set up colliders for this stuff, but you could also NOT
    public LayerMask groundLayer; // layers are useful, specify what things in the game world can interact with each other.
    private bool onGround;
    
    void Start()
    {
        moveInput = InputSystem.actions.FindAction("Move");
    }

    void Update()
    {
        inputForce = moveInput.ReadValue<Vector2>(); // basic directional movement (d pad, wasd, etc.) produces a normalized number for each direction. this gives us access to that number.
    }

    void FixedUpdate() // we're doing movement here because of the physics system.
    {
        //myBody.AddForce(inputForce * force); // adds force to the body based on the direction & how fast it's being pushed.
        myBody.linearVelocityX = inputForce.x * speed;
        if (inputForce.y > 0 && onGround == true) // we never want to move down, so we're checking to see that we're getting a positive #
        {
            myBody.linearVelocityY = inputForce.y * jumpPower;
        }
        else
        {
            onGround = Physics2D.OverlapCircle(groundCheck.position, checkSize, groundLayer);
        }
    }
}
