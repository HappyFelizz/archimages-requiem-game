using UnityEngine;

public class ElectricZombie : Enemy
{
    [Header("ElectricZombie Stats")]

    [Header("Movement Settings")]
    [SerializeField] private int eZombieHealth = 24;
    [SerializeField] private float eZombieSpeed = 3f;
    [SerializeField] private float eZombieAngularSpeed = 120f;
    [SerializeField] private float eZombieAcceleration = 10f;
    [SerializeField] private float eZombieAwarenessRadius = 15f;

    [Header("Attack Settings")]
    [SerializeField] private float eZombieAttackDistance = 2f;
    [SerializeField] private float eZombieAttackCooldown = 2f;
    [SerializeField] private int eZombieDamage = 20;

    private void Awake()
    {
        Health = eZombieHealth;
        SpeedMovement = eZombieSpeed;
        AngularSpeed = eZombieAngularSpeed;
        Acceleration = eZombieAcceleration;
        AwarenessRadius = eZombieAwarenessRadius;

        AttackDistance = eZombieAttackDistance;
        AttackCooldown = eZombieAttackCooldown;
        AttackDamage = eZombieDamage;
    }
}