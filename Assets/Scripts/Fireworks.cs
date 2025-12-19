using UnityEngine;

public class Fireworks : MonoBehaviour
{
    [Header("Configurações Gerais")]
    public GrenadeStats stats;
    public GameObject fireworkPrefab;
    public Transform firePoint;
    public float zDeviation = 5f;

    [Header("1 - Crescendo (Wave)")]
    public float waveDelay = 0.25f;

    [Header("2 - Espiral (Variable Drag)")]
    public float spiralDuration = 3f;
    public float spiralAngleStep = 10f;
    public float spiralFireRate = 0.05f;
    public float spiralStartDrag = 10f; 
    public float spiralEndDrag = 0f;

    [Header("3 - Anel Pulsante (Ripple)")]
    public float ringDelay = 0.3f;      
    public float minRingRadius = 2f;    
    public float maxRingRadius = 8f;    
    public float ringSpin = 45f;        
    public int ringPulseCount = 5;      

    // Controle e Estado
    private bool isFiring = false;
    private int activeMode = 0;
    private int currentStep = 0;
    private float currentSpiralAngle = 0f;

    private Stopwatch timer;
    private Stopwatch durationTimer;
    private Camera mainCam;

    void Awake()
    {
        mainCam = Camera.main;
        timer = new Stopwatch();
        durationTimer = new Stopwatch();
    }

    void Update()
    {
        if (!isFiring) HandleInput();
        else RunActiveModeLogic();
    }

    void HandleInput()
    {
        if (Input.GetKeyDown(KeyCode.Alpha1)) StartCrescendo();
        else if (Input.GetKeyDown(KeyCode.Alpha2)) StartSpiral();
        else if (Input.GetKeyDown(KeyCode.Alpha3)) StartRingVortex();
    }

    void RunActiveModeLogic()
    {
        if (activeMode == 1) ProcessCrescendo();
        else if (activeMode == 2) ProcessSpiral();
        else if (activeMode == 3) ProcessRingVortex();
    }

    // --- MODO 1: CRESCENDO ---
    void StartCrescendo()
    {
        isFiring = true;
        activeMode = 1;
        currentStep = 1;
        timer.Restart();
        SpawnCrescendoWave(currentStep);
    }

    void ProcessCrescendo()
    {
        if (timer.ElapsedTimeSec() >= waveDelay)
        {
            currentStep++;
            if (currentStep > stats.amount) { StopFiring(); return; }
            SpawnCrescendoWave(currentStep);
            timer.Restart();
        }
    }

    void SpawnCrescendoWave(int amount)
    {
        Vector2 mouseDir = GetMouseDirection();
        // Garante distribuição radial dividindo 360 pelo número de projéteis
        float angleStep = 360f / Mathf.Max(1, amount);

        for (int i = 0; i < amount; i++)
        {
            float targetAngle = angleStep * i;
            float deviation = Random.Range(-zDeviation, zDeviation);
            
            // Rotaciona o vetor de direção base usando Quaternions
            Vector2 finalDir = Quaternion.Euler(0, 0, targetAngle + deviation) * mouseDir;
            CreateProjectile(firePoint.position, finalDir);
        }
    }

    // --- MODO 2: ESPIRAL ---
    void StartSpiral()
    {
        isFiring = true;
        activeMode = 2;
        currentSpiralAngle = 0f;
        timer.Restart();
        durationTimer.Restart();
    }

    void ProcessSpiral()
    {
        if (durationTimer.ElapsedTimeSec() >= spiralDuration) { StopFiring(); return; }

        if (timer.ElapsedTimeSec() >= spiralFireRate)
        {
            float progress = durationTimer.ElapsedTimeSec() / spiralDuration;

            // Interpola o Drag: começa alto (lento) e termina baixo (rápido)
            float currentDrag = Mathf.Lerp(spiralStartDrag, spiralEndDrag, progress);

            Vector2 mouseDir = GetMouseDirection();
            currentSpiralAngle += spiralAngleStep;
            
            float deviation = Random.Range(-zDeviation, zDeviation);
            Vector2 finalDir = Quaternion.Euler(0, 0, currentSpiralAngle + deviation) * mouseDir;

            CreateProjectile(firePoint.position, finalDir, currentDrag);
            timer.Restart();
        }
    }

    // --- MODO 3: ANEL VÓRTICE ---
    void StartRingVortex()
    {
        isFiring = true;
        activeMode = 3;
        currentStep = 0; 
        timer.Restart();
        
        SpawnRingBurst(CalculateCurrentRadius());
        currentStep++;
    }

    void ProcessRingVortex()
    {
        if (timer.ElapsedTimeSec() >= ringDelay)
        {
            if (currentStep >= ringPulseCount) { StopFiring(); return; }
            SpawnRingBurst(CalculateCurrentRadius());
            currentStep++;
            timer.Restart();
        }
    }

    float CalculateCurrentRadius()
    {
        if (ringPulseCount <= 1) return maxRingRadius;
        float progress = (float)currentStep / (ringPulseCount - 1);
        // Aumenta o raio proporcionalmente a cada passo
        return Mathf.Lerp(minRingRadius, maxRingRadius, progress);
    }

    void SpawnRingBurst(float radius)
    {
        int amount = stats.amount;
        float angleStep = 360f / Mathf.Max(1, amount);

        for (int i = 0; i < amount; i++)
        {
            float angle = angleStep * i;
            float rad = angle * Mathf.Deg2Rad; 

            // Converte polar (ângulo/raio) para cartesiano (X/Y)
            Vector2 spawnOffset = new Vector2(Mathf.Cos(rad), Mathf.Sin(rad)) * radius;
            Vector2 spawnPos = (Vector2)firePoint.position + spawnOffset;

            // Vetor normalizado para fora + Giro extra (Spin)
            Vector2 directionOut = spawnOffset.normalized;
            Vector2 finalDir = Quaternion.Euler(0, 0, ringSpin) * directionOut;

            float deviation = Random.Range(-zDeviation, zDeviation);
            finalDir = Quaternion.Euler(0, 0, deviation) * finalDir;

            CreateProjectile(spawnPos, finalDir);
        }
    }

    // --- UTILITÁRIOS ---

    void StopFiring()
    {
        isFiring = false;
        activeMode = 0;
    }

    // Unifiquei as funções: customDrag tem valor padrão -1 (significa "não alterar")
    void CreateProjectile(Vector2 pos, Vector2 dir, float customDrag = -1f)
    {
        GameObject obj = Instantiate(fireworkPrefab, pos, Quaternion.identity);
        if (obj.TryGetComponent(out Grenade g))
        {
            g.Initialize(dir, stats);

            // Se customDrag foi informado (maior que 0), sobrescreve o Rigidbody
            if (customDrag >= 0 && obj.TryGetComponent(out Rigidbody2D rb))
            {
                rb.linearDamping = customDrag;
            }
        }
    }

    Vector2 GetMouseDirection()
    {
        Vector3 mousePos = mainCam.ScreenToWorldPoint(Input.mousePosition);
        mousePos.z = 0;
        return (mousePos - firePoint.position).normalized;
    }
}