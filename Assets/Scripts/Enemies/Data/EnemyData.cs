
using UnityEngine;

[CreateAssetMenu(fileName = "NewEnemyData",
    menuName = "Enemies/Enemy Data")]
public class EnemyData : ScriptableObject
{
    [Header("Stats")]
    public int maxHealth = 3;
    public float speed = 3f;
    public int damage = 1;

    [Header("Movement")]
    public float amplitude = 2f;
    public float frequency = 2f;

    [Header("Combat")]
    public float attackCooldown = 2f;
}
