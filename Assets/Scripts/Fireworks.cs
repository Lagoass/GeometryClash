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
    [Tooltip("Drag no começo do show (Bala pesada/lenta)")]
    public float spiralStartDrag = 10f; 
    [Tooltip("Drag no fim do show (Bala leve/rápida)")]
    public float spiralEndDrag = 0f;

    [Header("3 - Anel Pulsante (Ripple)")]
    public float ringDelay = 0.3f;      // Tempo entre pulsos
    public float minRingRadius = 2f;    // Tamanho do primeiro anel
    public float maxRingRadius = 8f;    // Tamanho do último anel
    public float ringSpin = 45f;        // Giro
    public int ringPulseCount = 5;      // Quantos anéis ao total

    // Controle
    private bool isFiring = false;
    private int activeMode = 0;
    
    // Estado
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
        
        // Verificações de segurança
        if (stats == null || fireworkPrefab == null)
        {
            Debug.LogError("Fireworks: Faltam referências no Inspector!");
            this.enabled = false;
        }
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

    // --- 1. CRESCENDO ---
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
        float angleStep = 360f / Mathf.Max(1, amount);

        for (int i = 0; i < amount; i++)
        {
            float targetAngle = angleStep * i;
            float deviation = Random.Range(-zDeviation, zDeviation);
            Vector2 finalDir = Quaternion.Euler(0, 0, targetAngle + deviation) * mouseDir;
            CreateProjectile(firePoint.position, finalDir);
        }
    }

    // --- 2. ESPIRAL (Com Drag Dinâmico) ---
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
        float elapsed = durationTimer.ElapsedTimeSec();

        // Acabou o tempo?
        if (elapsed >= spiralDuration) { StopFiring(); return; }

        if (timer.ElapsedTimeSec() >= spiralFireRate)
        {
            // 1. Calcula o progresso (de 0.0 a 1.0)
            float progress = elapsed / spiralDuration;

            // 2. Calcula o Drag baseado no progresso (Começa Alto -> Termina Baixo)
            float currentDrag = Mathf.Lerp(spiralStartDrag, spiralEndDrag, progress);

            Vector2 mouseDir = GetMouseDirection();
            currentSpiralAngle += spiralAngleStep;
            
            float deviation = Random.Range(-zDeviation, zDeviation);
            Vector2 finalDir = Quaternion.Euler(0, 0, currentSpiralAngle + deviation) * mouseDir;

            // Passamos o drag customizado para a função de criação
            CreateProjectile(firePoint.position, finalDir, currentDrag);
            
            timer.Restart();
        }
    }

    // --- 3. ANEL PULSANTE (Raio Dinâmico) ---
    void StartRingVortex()
    {
        isFiring = true;
        activeMode = 3;
        currentStep = 0; 
        timer.Restart();
        
        // Primeiro pulso imediato
        SpawnRingBurst(CalculateCurrentRadius());
        currentStep++;
    }

    void ProcessRingVortex()
    {
        if (timer.ElapsedTimeSec() >= ringDelay)
        {
            if (currentStep >= ringPulseCount) { StopFiring(); return; }

            // Spawna com o raio calculado para este passo
            SpawnRingBurst(CalculateCurrentRadius());
            
            currentStep++;
            timer.Restart();
        }
    }

    float CalculateCurrentRadius()
    {
        // Se só tiver 1 pulso, usa o maximo direto para evitar divisão por zero
        if (ringPulseCount <= 1) return maxRingRadius;

        // Calcula progresso baseado no passo atual (0.0 até 1.0)
        float progress = (float)currentStep / (ringPulseCount - 1);
        
        // Interpola entre Min e Max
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

            // Usa o 'radius' passado como argumento
            Vector2 spawnOffset = new Vector2(Mathf.Cos(rad), Mathf.Sin(rad)) * radius;
            Vector2 spawnPos = (Vector2)firePoint.position + spawnOffset;

            Vector2 directionOut = spawnOffset.normalized;
            Vector2 finalDir = Quaternion.Euler(0, 0, ringSpin) * directionOut; // Aplica o giro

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

    // Sobrecarga: Versão padrão (usa drag do Stats)
    void CreateProjectile(Vector2 pos, Vector2 dir)
    {
        CreateProjectile(pos, dir, -1f); // -1 indica "use o padrão"
    }

    // Sobrecarga: Versão com Drag Customizado
    void CreateProjectile(Vector2 pos, Vector2 dir, float customDrag)
    {
        GameObject obj = Instantiate(fireworkPrefab, pos, Quaternion.identity);
        if (obj.TryGetComponent(out Grenade g))
        {
            g.Initialize(dir, stats);

            // APLICANDO O DRAG DINÂMICO DA ESPIRAL
            // Sobrescrevemos o drag logo após inicializar, se customDrag for válido (>= 0)
            if (customDrag >= 0 && obj.TryGetComponent(out Rigidbody2D rb))
            {
                // Verifica a versão do Unity para propriedade correta
                #if UNITY_6000_0_OR_NEWER
                    rb.linearDamping = customDrag;
                #else
                    rb.drag = customDrag;
                #endif
            }
        }
    }

    Vector2 GetMouseDirection()
    {
        if (mainCam == null) mainCam = Camera.main;
        Vector3 mousePos = mainCam.ScreenToWorldPoint(Input.mousePosition);
        mousePos.z = 0;
        return (mousePos - firePoint.position).normalized;
    }
}