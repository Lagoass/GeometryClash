using UnityEngine;

public class PlayerShoot : MonoBehaviour
{
    [Header("Referências Globais")]
    // Ponto de saida dos projéteis
    public Transform firePoint;
    // Referência para a câmera principal, usada para converter a posição do mouse
    private Camera mainCam;

    [Header("Arma Principal")]
    public ProjectileStats stats;
    public ObjectPool bulletPool;

    [Header("Granada")]
    public GrenadeStats grenadeStats;
    public GameObject grenadePrefab;

    // Timers para controlar a cadência de tiro e o cooldown da granada
    private Stopwatch fireTimer;
    private Stopwatch grenadeTimer;

    void Awake()
    {
        fireTimer = new Stopwatch();
        fireTimer.Restart();

        grenadeTimer = new Stopwatch();
        grenadeTimer.Restart();

        mainCam = Camera.main;
    }

    void Update()
    {
        HandleShooting();
        HandleGrenade();
        HandleDebug();
    }

    void HandleShooting()
    {
        if (Input.GetMouseButton(0) && fireTimer.ElapsedTimeSec() >= stats.rateOfFire)
        {
            ShootBullet();
            fireTimer.Restart();
        }
    }

    void HandleGrenade()
    {
        if (Input.GetMouseButtonDown(1) && grenadeTimer.ElapsedTimeSec() >= grenadeStats.cooldown)
        {
            ThrowGrenade();
            grenadeTimer.Restart();
        }
    }

    void HandleDebug()
    {
        if (Input.GetKeyDown(KeyCode.Keypad0))
        {
            grenadeStats.amount++;
            Debug.Log($"Granadas: {grenadeStats.amount}");
        }

        if (Input.GetKeyDown(KeyCode.Keypad9))
        {
            grenadeStats.amount = Mathf.Max(1, grenadeStats.amount - 1);
            Debug.Log($"Granadas: {grenadeStats.amount}");
        }
    }

    void ShootBullet()
    {
        Vector2 direction = GetBaseDirection();

        for (int i = 0; i < stats.amount; i++)
        {
            GameObject bullet = bulletPool.RequestObjectFromPool();
            bullet.transform.position = firePoint.position;

            float deviation = Random.Range(-stats.deviation, stats.deviation);
            Vector2 finalDir = Quaternion.Euler(0, 0, deviation) * direction;

            if (bullet.TryGetComponent(out Projectile p))
            {
                p.Initialize(finalDir, stats.speed, stats.damage, 20f, bulletPool);
            }
        }
    }

    void ThrowGrenade()
    {
        Vector2 baseDirection = GetBaseDirection();
        float angleStep = 360f / Mathf.Max(1, grenadeStats.amount);

        for (int i = 0; i < grenadeStats.amount; i++)
        {
            GameObject grenadeObj = Instantiate(grenadePrefab, firePoint.position, Quaternion.identity);

            float angleOffset = angleStep * i;
            Vector2 finalDir = Quaternion.Euler(0, 0, angleOffset) * baseDirection;

            if (grenadeObj.TryGetComponent(out Grenade g))
            {
                g.Initialize(finalDir, grenadeStats);
            }
        }
    }

    Vector2 GetBaseDirection()
    {
        Vector3 mousePos = mainCam.ScreenToWorldPoint(Input.mousePosition);
        mousePos.z = 0;
        return (mousePos - firePoint.position).normalized;
    }
}