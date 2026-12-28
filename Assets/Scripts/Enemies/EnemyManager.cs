using UnityEngine;

public class EnemyManager : MonoBehaviour
{
    [Header("Enemy Configuration")]
    [SerializeField] private EnemyData enemyData;
    private EnemyHealth enemyHealth;
    private EnemyMovement enemyMovement;

    private void Awake()
    {
        enemyHealth = GetComponent<EnemyHealth>();
        enemyMovement = GetComponent<EnemyMovement>();
        InitializeEnemy();
    }

    private void InitializeEnemy()//Inicializamos las stats
    {
        enemyHealth.SetHealth(enemyData.maxHealth);
        enemyMovement.SetSpeed(enemyData.speed);
    }

    private void OnCollisionEnter2D(Collision2D collision)
    {
        enemyHealth.TakeDamage(1);// Aqui dependiendo de la layer o tag del proyectil quitamos mas o menos y haremos algo parecido para romper la barrrera de los tankes 
    }
}
