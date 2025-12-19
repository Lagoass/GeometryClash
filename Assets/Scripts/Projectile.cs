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
        sourcePool = pool;                  // Guarda a referência da pool
        maxRange = range;                   // Define a distância máxima
        startPosition = transform.position; // Reseta o ponto de partida

        rb.linearVelocity = dir * speed; 

        // Ronationando o projétil para a direção do movimento dele
        float angle = Mathf.Atan2(dir.y, dir.x) * Mathf.Rad2Deg;
        transform.rotation = Quaternion.AngleAxis(angle - 90f, Vector3.forward);
    }

    void Update()
    {
        float distanceTravelled = Vector2.Distance(startPosition, transform.position);

        if (distanceTravelled >= maxRange)
        {
            Deactivate();
        }
    }

  void Deactivate()
    {
        rb.linearVelocity = Vector2.zero; 

        if (sourcePool != null)
        {
            sourcePool.ReturnObjectToPool(this.gameObject);
        }
        else
        {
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