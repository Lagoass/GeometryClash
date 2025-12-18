using UnityEngine;

[CreateAssetMenu(fileName = "ProjectileStats", menuName = "Scriptable Objects/ProjectileStats")]
public class ProjectileStats : ScriptableObject
{
    [Range(1, 100)]
    public float BaseSpeed;
    [Range(1, 10)]
    public float BaseDamage;
    [Range(0, 1)]
    public float BaseRateOfFire;
    [Range(0, 100)]
    public int BaseDeviation;
    [Range(1, 100)]
    public int BaseAmount;

    [HideInInspector]
    public float speed;
    [HideInInspector]
    public float damage;
    [HideInInspector]
    public float rateOfFire;
    [HideInInspector]
    public int deviation;
    [HideInInspector]
    public int amount;

    private void OnEnable()
    {
        speed = BaseSpeed;
        damage = BaseDamage;
        rateOfFire = BaseRateOfFire;
        deviation = BaseDeviation;
        amount = BaseAmount;
    }
}
