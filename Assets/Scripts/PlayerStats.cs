using UnityEngine;

[CreateAssetMenu(menuName = "PlayerStats")]
public class PlayerStats : ScriptableObject
{
    [Header("Base Stats")]
    [Range(0, 100)]
    public float BaseHealth;
    [Range(0, 20)]
    public float BaseSpeed;


    [HideInInspector]
    public float health;
    [HideInInspector]
    public float speed;

    public void ResetStats()
    {
        health = BaseHealth;
        speed = BaseSpeed;  
    }
}