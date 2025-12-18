using UnityEngine;

[RequireComponent(typeof(Rigidbody2D))]
public class Projectile : MonoBehaviour
{
    private Rigidbody2D rb;
    private ObjectPool sourcePool;
    
    // Para controlar o Range
    private Vector2 startPosition;
    private float maxRange;

    void Awake()
    {
        rb = GetComponent<Rigidbody2D>();
    }

    public void Initialize(Vector2 dir, float speed, float dmg, float range, ObjectPool pool)
    {
        // --- PARTE 1: Configuração de Dados (ESSENCIAL) ---
        // Sem estas linhas, a bala se destrói instantaneamente!
        sourcePool = pool;          // Guarda a referência da pool
        maxRange = range;           // Define a distância máxima
        startPosition = transform.position; // Reseta o ponto de partida

        // --- PARTE 2: Movimento ---
        rb.linearVelocity = dir * speed; 

        // --- PARTE 3: Rotação Visual ---
        float angle = Mathf.Atan2(dir.y, dir.x) * Mathf.Rad2Deg;
        transform.rotation = Quaternion.AngleAxis(angle - 90f, Vector3.forward);
    }

    void Update()
    {
        // --- LÓGICA DE RANGE ---
        // Calcula a distância entre onde nasceu e onde está agora
        float distanceTravelled = Vector2.Distance(startPosition, transform.position);

        if (distanceTravelled >= maxRange)
        {
            Deactivate();
        }
    }

  void Deactivate()
    {
        // Zera a velocidade para evitar comportamento estranho ao reutilizar
        rb.linearVelocity = Vector2.zero; 

        // --- PROTEÇÃO CONTRA NULL ---
        if (sourcePool != null)
        {
            sourcePool.ReturnObjectToPool(this.gameObject);
        }
        else
        {
            // Se sourcePool for null, significa que esse objeto não veio da pool 
            // (provavelmente foi arrastado para a cena manualmente).
            // Nesse caso, nós o destruímos ou apenas desativamos para não gerar erro.
            Debug.LogWarning($"Projétil {gameObject.name} sem Pool detectado. Destruindo...");
            Destroy(gameObject); 
        }
    }

    void OnTriggerEnter2D(Collider2D other)
    {
        if (other.tag == "Player") return;
        if (other.tag == "Projectile") return;
        Deactivate();
    }
}