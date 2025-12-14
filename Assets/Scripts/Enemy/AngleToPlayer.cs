using UnityEngine;

public class AngleToPlayer : MonoBehaviour
{
    private Transform player;
    private Vector3 targetPos;
    private Vector3 targetDir;

    private SpriteRenderer spriteRenderer;
    public Sprite[] sprites;

    public float angle;
    private float visionAngle = 90f;
    public int lastIndex;

    void Start()
    {
        var p = FindFirstObjectByType<PlayerMovement>();
        player = p != null ? p.transform : null;
        spriteRenderer = GetComponentInChildren<SpriteRenderer>();
    }

    // Update is called once per frame
    void Update()
    {
        // Verifica a posição do jogador e calcula a direção
        targetPos = new Vector3(player.position.x, transform.position.y, player.position.z);
        targetDir = targetPos - transform.position;

        // Calcula o ângulo entre a frente do inimigo e a direção para o jogador
        angle = Vector3.SignedAngle(targetDir, transform.forward, Vector3.up);
        lastIndex = GetIndex(angle);

        spriteRenderer.sprite = sprites[lastIndex];
    }

    private int GetIndex(float angle)
    {
        // Front
        if (angle >= -22.5f && angle < 22.5f)
            return 0; // Frente
        if (angle >= 22.5f && angle < 67.5f)
            return 1; // Frente Direita
        if (angle >= 67.5f && angle < 112.5f)
            return 2; // Direita
        if (angle >= 112.5f && angle < 157.5f)
            return 3; // Trás Direita

        // Back
        if (angle >= 157.5f || angle < -157.5f)
            return 4; // Trás
        if (angle >= -157.5f && angle < -112.5f)
            return 5; // Trás Esquerda
        if (angle >= -112.5f && angle < -67.5f)
            return 6; // Esquerda
        if (angle >= -67.5f && angle < -22.5f)
            return 7; // Frente Esquerda
        
        return lastIndex;
    }

    private void OnDrawGizmosSelected()
    {
        Gizmos.color = Color.green;
        Gizmos.DrawRay(transform.position, transform.forward);

        Gizmos.color = Color.blue;
        Gizmos.DrawLine(transform.position, targetPos);
    }

    public bool HitPlayer()
    {
        RaycastHit hit;
        int layerMask = ~LayerMask.GetMask("Gun");
        // Realiza um raycast para verificar se há obstáculos entre o inimigo e o jogador
        if (Physics.Linecast(transform.position, player.position, out hit, layerMask))
        {
            // Verifica se o que foi atingido pelo raycast é o jogador
            if (hit.transform.tag == "Player")
                return true;
            else
                return false;
        }
        else
            return false;
    }

    public bool OnVision()
    {
        // Verifica se o ângulo está dentro do campo de visão
        if (angle <= visionAngle && angle >= -visionAngle)
        {
            // Verifica se há linha de visão desobstruída para o jogador
            return HitPlayer();
        }
        else
            return false;
    }
}
