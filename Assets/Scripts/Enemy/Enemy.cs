using UnityEngine;

public abstract class Enemy : MonoBehaviour, IEnemy
{
    private EnemyManager enemyManager;
    private PlayerHealth playerHealth;

    // Implementação exigida pela interface — subclasses fornecem valores/modo de ataque
    private int health;
    public int Health { get => health; protected set => health = value; }

    private float speedMovement;
    public float SpeedMovement { get => speedMovement; protected set => speedMovement = value; }
    
    private float angularSpeed;
    public float AngularSpeed { get => angularSpeed; protected set => angularSpeed = value; }
    
    private float acceleration;
    public float Acceleration { get => acceleration; protected set => acceleration = value; }

    private float awarenessRadius;
    public float AwarenessRadius { get => awarenessRadius; protected set => awarenessRadius = value; }

    private float attackDistance;
    public float AttackDistance { get => attackDistance; protected set => attackDistance = value; }

    private float attackCooldown;
    public float AttackCooldown { get => attackCooldown; protected set => attackCooldown = value; }

    private int attackDamage;
    public int AttackDamage { get => attackDamage; set => attackDamage = value; }

    void Start()
    {
        // inicializa referências
        playerHealth = FindFirstObjectByType<PlayerHealth>();
        enemyManager = FindFirstObjectByType<EnemyManager>();
    }
    protected void Update()
    {
        if (Health <= 0)
            Die();
    }

    public void TakeDamage(int damage)
    {
        if (damage <= 0) return;
        Health -= damage;
    }

    protected void Die()
    {
        // pontuação: adiciona pontos ao matar um inimigo
        var stats = GameStats.Instance;
        if (stats != null)
        {
            stats.AddScore(stats.pointsPerKill);
        }

        // notifica o EnemyManager e destrói o inimigo
        enemyManager?.RemoveEnemy(this);
        Destroy(gameObject);
    }

    public void PerformAttack()
    {
        ApplyDamageToPlayer(attackDamage);
        Debug.Log($"{gameObject.name} attacks for {attackDamage} damage");
    }

    protected void ApplyDamageToPlayer(int amount)
    {
        if (amount <= 0) return;

        if (playerHealth != null)
        {
            // chama o método existente no seu PlayerHealth
            playerHealth.DamagePlayer(amount);
        }
        else
        {
            Debug.LogWarning($"{gameObject.name}: PlayerHealth não encontrado para aplicar {amount} de dano.", this);
        }
    }
}
