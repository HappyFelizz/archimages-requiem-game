public interface IEnemy
{
    int Health { get; }        // vida atual (ou max se preferir)
    float SpeedMovement { get; }      // velocidade de movimento
    float AngularSpeed { get; }      // velocidade angular do agente
    float Acceleration { get; }       // aceleração do agente
    float AwarenessRadius { get; }   // raio de percepção do inimigo
    
    float AttackDistance { get; }     // distância para atacar
    float AttackCooldown { get; }     // cooldown entre ataques
    int AttackDamage { get; }        // dano causado por ataque
}