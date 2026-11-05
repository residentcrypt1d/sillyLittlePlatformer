using System.Collections;
using UnityEngine;
using UnityEngine.InputSystem;
using UnityEngine.SceneManagement;

public class Player : MonoBehaviour
{
    private InputAction moveInput;
    private Vector2 inputForce;

    public float speed;
    public float jumpPower;

    public Rigidbody2D myBody;
    [SerializeField] private float playerHealth = 3;

    public Transform groundCheck;

    public float
        checkSize; // also commonly seen as "checkRadius". you could set up colliders for this stuff, but you could also NOT

    public LayerMask
        groundLayer; // layers are useful, specify what things in the game world can interact with each other.

    private bool onGround; // are we on the ground? yes or no

    private Vector2 spawnPosition;

    private SpriteRenderer myRenderer;

    void Start()
    {
        moveInput = InputSystem.actions.FindAction("Move");
        spawnPosition = transform.position;
        myRenderer = GetComponent<SpriteRenderer>();
    }

    void Update()
    {
        inputForce =
            moveInput.ReadValue<Vector2>(); // basic directional movement (d pad, wasd, etc.) & gives us access to info
    }

    void FixedUpdate()
    {
        myBody.linearVelocityX = inputForce.x * speed;
        if (inputForce.y > 0 &&
            onGround == true) // we never want to move down, so we're checking to see that we're getting a positive # :-)
        {
            myBody.linearVelocityY = inputForce.y * jumpPower;
        }
        else
        {
            onGround = Physics2D.OverlapCircle(groundCheck.position, checkSize, groundLayer);
        }
    }

    void OnCollisionEnter2D(Collision2D collision)
    {
        if (collision.gameObject.tag == "win")
        {
            SceneManager.LoadScene("youreWinner");
            Debug.Log("you're winner!");
        }

        if (collision.gameObject.tag == "respawn")
        {
            transform.position = spawnPosition;
            playerHealth = 3;
            Debug.Log("collided with " + collision.gameObject.name);

        }

        if (collision.gameObject.tag == "yeowch")
        {
            playerHealth--;
            myBody.linearVelocity = new Vector2(myBody.linearVelocity.x, jumpPower);
            Debug.Log("you took damage!");
            StartCoroutine(BlinkRed());
        }

        if (playerHealth <= 0)
        {
            transform.position = spawnPosition;
            playerHealth = 3;
            Debug.Log("you died rip bozo");

        }
    }

    private IEnumerator BlinkRed()
    {
        myRenderer.color = Color.violetRed;
        yield return new WaitForSeconds(0.3f);
        myRenderer.color = Color.white;
    }
}
