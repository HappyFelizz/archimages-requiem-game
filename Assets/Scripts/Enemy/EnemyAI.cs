using UnityEngine;
using UnityEngine.AI;
using System.Linq;

[RequireComponent(typeof(NavMeshAgent))]
public class EnemyAI : MonoBehaviour
{
    // Referência à movimentação do jogador
    private Transform playerTransform;

    // Referências aos scripts e componentes do inimigo
    private NavMeshAgent e_Agent;
    private Enemy enemy;
    private EnemyAwareness e_Awareness;
    private Vector3 e_StartingPoint;

    // Referências das animações do inimigo
    private Animator spriteAnim;
    private AngleToPlayer angleToPlayer;

    // Propriedades para acessar características do inimigo
    private float SpeedMovement => enemy.SpeedMovement;
    private float AngularSpeed => enemy.AngularSpeed;
    private float Acceleration => enemy.Acceleration;
    private float AttackDistance => enemy.AttackDistance;
    private float AttackCooldown => enemy.AttackCooldown;
    private void PerformAttack() => enemy.PerformAttack();

    private float nextAttackTime = 0f;

    void Start()
    {
        // Encontra o transform/posição do jogador
        var player = FindFirstObjectByType<PlayerMovement>();
        playerTransform = player != null ? player.transform : null;

        // Inicializa componentes e referências do inimigo
        e_Awareness = GetComponent<EnemyAwareness>();
        e_Agent = GetComponent<NavMeshAgent>();
        enemy = GetComponent<Enemy>();
        spriteAnim = GetComponentInChildren<Animator>();
        angleToPlayer = GetComponent<AngleToPlayer>();

        // Armazena a posição inicial do inimigo
        e_StartingPoint = transform.position;

        // Configura o NavMeshAgent com as características do inimigo
        if (e_Agent != null && enemy != null)
        {
            e_Agent.speed = SpeedMovement;
            e_Agent.angularSpeed = AngularSpeed;
            e_Agent.acceleration = Acceleration;
        }
    }

    void Update()
    {
        // Atualiza o parâmetro de ângulo na animação
        spriteAnim.SetFloat("SpriteRot", angleToPlayer.lastIndex);

        if (playerTransform == null || e_Agent == null || e_Awareness == null) return;

        if (e_Awareness.isAggro)
        {
            float distanceToPlayer = Vector3.Distance(transform.position, playerTransform.position);

            if (distanceToPlayer <= AttackDistance && new int[] { 0, 1, 7 }.Contains(angleToPlayer.lastIndex))
            {
                // parar quando próximo o suficiente para atacar e está de frente para o jogador
                e_Agent.isStopped = true;
                // ataca  com base no cooldown
                if (Time.time >= nextAttackTime)
                {
                    spriteAnim.SetBool("Attack", true);
                    PerformAttack();
                    nextAttackTime = Time.time + Mathf.Max(0f, AttackCooldown);
                }
            }
            else
            {
                // move em direção ao jogador
                e_Agent.isStopped = false;
                spriteAnim.SetBool("Attack", false);
                spriteAnim.SetBool("Walk", true);
                // atualiza o parâmetro de ângulo na animação
                e_Agent.destination = playerTransform.position;
            }
        }
        else
        {
            float beginDistance = Vector3.Distance(transform.position, e_StartingPoint);

            if (beginDistance <= 0.1f)
            {
                // Parar quando chegar ao ponto inicial
                e_Agent.isStopped = true;
                if(spriteAnim.GetBool("Walk"))
                    spriteAnim.SetBool("Walk", false);
            }
            else
            {
                // Volta à posição inicial
                e_Agent.isStopped = false;
                spriteAnim.SetBool("Walk", true);
                e_Agent.destination = e_StartingPoint;
            }
        }
    }
}