using UnityEngine;

public class PlayerShoot : MonoBehaviour
{
    [Header("Configurações")]
    public ProjectileStats stats;
    public Transform firePoint;
    public ObjectPool bulletPool;

    private Stopwatch fireTimer;
    // Cache da camera para não chamar Camera.main todo frame (Performance)
    private Camera _mainCam; 

    void Awake()
    {
        fireTimer = new Stopwatch();
        fireTimer.Restart();
        _mainCam = Camera.main;
    }

    void Update()
    {
        // Se for "Delay", use apenas 'stats.rateOfFire'. Se for "Tiros/segundo", use '1f / stats.rateOfFire'
        if (Input.GetMouseButton(0) && fireTimer.ElapsedTimeSec() >= (stats.rateOfFire))
        {
            Shoot();
            fireTimer.Restart();
        }
    }

    void Shoot()
    {
        // 1. Calcula a mira base APENAS UMA VEZ (Otimização)
        Vector3 mousePos = _mainCam.ScreenToWorldPoint(Input.mousePosition);
        mousePos.z = 0;
        Vector3 baseDirection = (mousePos - firePoint.position).normalized;

        // 2. Loop baseado no Amount (Quantidade de projéteis)
        // Assumindo que stats.amount seja um numero inteiro (int)
        for (int i = 0; i < stats.amount; i++)
        {
            GameObject bulletObj = bulletPool.RequestObjectFromPool();
            bulletObj.transform.position = firePoint.position;

            // 3. O Deviation tem que ser calculado PARA CADA BALA individualmente
            // Se ficasse fora do loop, todas as balas sairiam coladas na mesma direção.
            float currentDeviation = Random.Range(-stats.deviation, stats.deviation);

            Quaternion rotationOffset = Quaternion.Euler(0, 0, currentDeviation);
            Vector2 finalDirection = rotationOffset * baseDirection;

            Projectile projectileScript = bulletObj.GetComponent<Projectile>();
            
            if (projectileScript != null)
            {
                float range = 20f; 
                projectileScript.Initialize(finalDirection, stats.speed, stats.damage, range, bulletPool);
            }
            else
            {
                Debug.LogError("ERRO: O objeto da Pool não tem o script 'Projectile'!");
            }
        }
    }
}