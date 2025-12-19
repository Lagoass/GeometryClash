using UnityEngine;

[RequireComponent(typeof(Rigidbody2D))]
public class Grenade : MonoBehaviour
{
    public GameObject explosionVfxPrefab;

    private Rigidbody2D rb;
    private GrenadeStats stats;

    void Awake() => rb = GetComponent<Rigidbody2D>();

    public void Initialize(Vector2 direction, GrenadeStats grenadeStats)
    {
        stats = grenadeStats;

        rb.linearDamping = stats.linearDrag;
        rb.AddForce(direction * stats.throwForce, ForceMode2D.Impulse);

        Invoke(nameof(Explode), stats.fuseTime);
    }

    void Explode()
    {
        if (explosionVfxPrefab != null)
        {
            Instantiate(explosionVfxPrefab, transform.position, Quaternion.identity);
        }

        // Lógica de dano entraria aqui

        Destroy(gameObject);
    }
}