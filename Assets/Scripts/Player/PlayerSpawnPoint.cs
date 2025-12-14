using UnityEngine;

// Coloque este componente em um GameObject na cena para definir onde o jogador deve nascer após o carregamento.
// Se nenhuma instância existir na cena, o sistema cai no fallback (0,0.5,0).
public class PlayerSpawnPoint : MonoBehaviour
{
    [Tooltip("Opcional: desenha um gizmo no editor para visualizar o ponto de spawn.")]
    public Color gizmoColor = new Color(0f, 0.75f, 1f, 0.6f);

    [Tooltip("Raio do gizmo desenhado no editor.")]
    public float gizmoRadius = 0.4f;

    private void OnValidate()
    {
        if (gizmoRadius < 0.05f) gizmoRadius = 0.05f;
    }

#if UNITY_EDITOR
    private void OnDrawGizmos()
    {
        Gizmos.color = gizmoColor;
        Gizmos.DrawSphere(transform.position, gizmoRadius);
        Gizmos.color = new Color(gizmoColor.r, gizmoColor.g, gizmoColor.b, 0.35f);
        Gizmos.DrawWireSphere(transform.position, gizmoRadius * 1.5f);
    }
#endif
}
