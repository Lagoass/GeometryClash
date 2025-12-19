using UnityEngine;

[CreateAssetMenu(fileName = "GrenadeStats", menuName = "Scriptable Objects/GrenadeStats")]
public class GrenadeStats : ScriptableObject
{
    [Header("Física e Tempo")]
    [Range(1, 50)]
    public float BaseThrowForce;  // Força do arremesso (Impulso)
    [Range(0, 10)]
    public float BaseLinearDrag;  // "Peso" (quanto ela freia no chão)
    [Range(0.5f, 5f)]
    public float BaseFuseTime;    // Tempo até explodir
    [Range(0.1f, 10f)]
    public float BaseCooldown;    // Tempo entre arremessos

    [Header("Combate")]
    [Range(1, 100)]
    public float BaseDamage;
    [Range(1, 10)]
    public float BaseExplosionRadius;
    [Range(1, 100)]
    public int BaseAmount;

    // Variáveis de Runtime (Escondidas)
    [HideInInspector] public float throwForce;
    [HideInInspector] public float linearDrag;
    [HideInInspector] public float fuseTime;
    [HideInInspector] public float cooldown;
    [HideInInspector] public float damage;
    [HideInInspector] public float explosionRadius;
    [HideInInspector] public int amount;

    private void OnEnable()
    {
        throwForce = BaseThrowForce;
        linearDrag = BaseLinearDrag;
        fuseTime = BaseFuseTime;
        cooldown = BaseCooldown;
        damage = BaseDamage;
        explosionRadius = BaseExplosionRadius;
        amount = BaseAmount;
    }
}