using System.Collections;
using UnityEngine;
using UnityEngine.InputSystem;
using UnityEngine.SceneManagement;
using TMPro;

public class Player : MonoBehaviour
{
    private InputAction moveInput;
    private Vector2 inputForce;
    private Vector2 spawnPosition;

    public float speed;
    public float jumpPower;

    public Rigidbody2D myBody;
    public float playerHealth = 3;

    public Transform groundCheck;

    public float checkSize;
    public LayerMask groundLayer;
    private bool onGround;

    private SpriteRenderer myRenderer;
    public TMP_Text myHealthText;

    void Start()
    {
        moveInput = InputSystem.actions.FindAction("Move");
        spawnPosition = transform.position;
        myRenderer = GetComponent<SpriteRenderer>(); // not even using this but if i *were*...
        myHealthText.text = "health: " + playerHealth;
    }

    void Update()
    {
        inputForce = moveInput.ReadValue<Vector2>(); // basic directional movement
    }

    void FixedUpdate()
    {
        myBody.linearVelocityX = inputForce.x * speed;
        if (inputForce.y > 0 && onGround) // we never want to move down, so we're checking to see that we're getting a positive # :-)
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
        }
        if (collision.gameObject.tag == "nextLevel")
        {
            SceneManager.LoadScene("level2");
        }
        if (collision.gameObject.tag == "respawn" || playerHealth <= 0)
        {
            Respawn();
        }
        if (collision.gameObject.tag == "yeowch")
        {
            TakeDamage();
        }
    }

    private IEnumerator BlinkRed() // player flashes red when they take damage 
    {
        myRenderer.color = Color.violetRed;
        yield return new WaitForSeconds(0.3f);
        myRenderer.color = Color.white;
    }

    private void TakeDamage()
    {
        playerHealth--;
        myHealthText.text = "health: " + playerHealth;
        myBody.linearVelocity = new Vector2(myBody.linearVelocity.x, jumpPower);
        StartCoroutine(BlinkRed());
    }

    private void Respawn()
    {
        transform.position = spawnPosition;
        playerHealth = 3;
        myHealthText.text = "health: " + playerHealth;
    }
}