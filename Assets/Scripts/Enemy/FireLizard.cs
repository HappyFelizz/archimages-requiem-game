using UnityEngine;

public class FireLizard : Enemy
{
    [Header("Grunt Stats")]

    [Header("Movement Settings")]
    [SerializeField] private int f_LizardHealth = 30;
    [SerializeField] private float f_LizardSpeed = 7f;
    [SerializeField] private float f_LizardAngularSpeed = 150f;
    [SerializeField] private float f_LizardAcceleration = 20f;
    [SerializeField] private float f_LizardAwarenessRadius = 9f;

    [Header("Attack Settings")]
    [SerializeField] private float f_LizardAttackDistance = 1.5f;
    [SerializeField] private float f_LizardAttackCooldown = 0.6f;
    [SerializeField] private int f_LizardDamage = 10;

    private void Awake()
    {
        Health = f_LizardHealth; // inicializa health usando o setter protegido da base
        SpeedMovement = f_LizardSpeed;
        AngularSpeed = f_LizardAngularSpeed;
        Acceleration = f_LizardAcceleration;
        AwarenessRadius = f_LizardAwarenessRadius;

        AttackDistance = f_LizardAttackDistance;
        AttackCooldown = f_LizardAttackCooldown;
        AttackDamage = f_LizardDamage;
    }
}