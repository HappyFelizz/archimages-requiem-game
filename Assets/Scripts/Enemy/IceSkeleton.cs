using UnityEngine;

public class IceSkeleton : Enemy
{
    [Header("Ranged Stats")]

    [Header("Movement Settings")]
    [SerializeField] private int iSkeletonHealth = 30;
    [SerializeField] private float iSkeletonSpeed = 5f;
    [SerializeField] private float iSkeletonAngularSpeed = 120f;
    [SerializeField] private float iSkeletonAcceleration = 10f;
    [SerializeField] private float iSkeletonAwarenessRadius = 8f;

    [Header("Attack Settings")]
    [SerializeField] private float iSkeletonAttackDistance = 2f;
    [SerializeField] private float iSkeletonAttackCooldown = 1.5f;
    [SerializeField] private int iSkeletonDamage = 20;

    private void Awake()
    {
        Health = iSkeletonHealth;
        SpeedMovement = iSkeletonSpeed;
        AngularSpeed = iSkeletonAngularSpeed;
        Acceleration = iSkeletonAcceleration;
        AwarenessRadius = iSkeletonAwarenessRadius;

        AttackDistance = iSkeletonAttackDistance;
        AttackCooldown = iSkeletonAttackCooldown;
        AttackDamage = iSkeletonDamage;
    }
}