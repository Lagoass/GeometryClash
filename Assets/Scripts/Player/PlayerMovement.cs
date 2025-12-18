using UnityEngine;

[RequireComponent(typeof(Rigidbody2D))]
public class PlayerMovement : MonoBehaviour
{
    [Header("Dependencies")]
    public PlayerStats Stats;
    private Rigidbody2D rb;

    private float horizontal;
    private float vertical;

    private float speed;

    void Awake()
    {
        Stats.ResetStats();
        speed = Stats.speed;    
        rb = GetComponent<Rigidbody2D>();
    }

    void Update()
    {
        GetMovementInput();
    }

    void FixedUpdate()
    {
        MovePlayer();
    }

    void GetMovementInput()
    {
        horizontal = Input.GetAxisRaw("Horizontal");
        vertical = Input.GetAxisRaw("Vertical");
    }

    void MovePlayer()
    {
        Vector2 movementInput = new Vector2(horizontal, vertical).normalized;
        Vector2 newPosition = rb.position + movementInput * speed * Time.fixedDeltaTime;
        rb.MovePosition(newPosition);
    }
}