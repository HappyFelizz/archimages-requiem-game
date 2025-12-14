using UnityEngine;

public class EnemyAwareness : MonoBehaviour
{
    private Enemy enemy;
    private Transform playersTransform;
    private AngleToPlayer angleToPlayer;

    // Propriedade para acessar o raio de awareness do inimigo
    public float AwarenessRadius => enemy.AwarenessRadius;

    public bool hitPlayer = false;
    public bool isInVision = false;
    public bool isAggro = false;

    public float distanceToPlayer;

    private void Start()
    {
        playersTransform = FindFirstObjectByType<PlayerMovement>().transform;
        angleToPlayer = GetComponent<AngleToPlayer>();
        enemy = GetComponent<Enemy>();
    }

    private void Update()
    {
        isInVision = angleToPlayer.OnVision();
        hitPlayer = angleToPlayer.HitPlayer();

        distanceToPlayer = Vector3.Distance(transform.position, playersTransform.position);
        // Se o jogador estiver próximo o suficiente, o inimigo entra no estado de aggro
        if (distanceToPlayer < AwarenessRadius)
        {
            if (isInVision || distanceToPlayer <= AwarenessRadius * 0.5 && hitPlayer)
                isAggro = true;
        }
        else if(distanceToPlayer >= AwarenessRadius * 1.5f)
        {
            isAggro = false;
        }
    }
}
    
