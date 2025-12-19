using UnityEngine;

[RequireComponent(typeof(Rigidbody2D))]
public class PlayerMovement : MonoBehaviour
{
    [Header("Dependencies")]
    public PlayerStats Stats;
    private Rigidbody2D rb;

    // Referencias de movimento
    private Vector2 movementInput;
    private float speed;

    void Awake()
    {
        Stats.ResetStats();
        speed = Stats.speed;    
        rb = GetComponent<Rigidbody2D>();
    }

    // Foco do Script Movimentacao do player
    // Update captura informacoes para o movimento
    void Update()
    {
        GetMovementInput();
    }
    // FixedUpdate aplica o movimento
    void FixedUpdate()
    {
        MovePlayer();
    }
    void GetMovementInput()
    {
        // Normalizando o vetor de movimento garantindo velocidade constante em todas as direcoes
        movementInput.x = Input.GetAxisRaw("Horizontal");
        movementInput.y = Input.GetAxisRaw("Vertical");
        movementInput.Normalize();
    }
    void MovePlayer()
    {
        // Aplicando o movimento ao Rigidbody2D
        // nova posicao = posicao atual + direcao * velocidade * deltaTime (para movimento suave, fixo no tempo)
        Vector2 newPosition = rb.position + movementInput * speed * Time.fixedDeltaTime;
        rb.MovePosition(newPosition);
    }
}