using UnityEngine;
using UnityEngine.UI;
using System.Collections;

// Coloque este script em um Image de tela cheia (Anchors = stretch em todo o Canvas)
// A cor/alpha será animada quando o Player sofrer dano.
public class DamageOverlay : MonoBehaviour
{
    [Header("Configuração do Flash")]
    [Tooltip("Cor mostrada no pico do dano.")]
    public Color flashColor = new Color(1f, 0f, 0f, 0.5f); // Vermelho semi-transparente
    [Tooltip("Alpha inicial ao disparar o efeito (se quiser diferente da flashColor.a)")] public float startAlphaOverride = -1f;
    [Tooltip("Quanto tempo leva para desaparecer.")] public float fadeDuration = 0.4f;
    [Tooltip("Mistura suave se receber vários hits consecutivos.")] public float blendFactor = 0.6f;

    private Image _img;
    private Coroutine _fadeRoutine;
    private Color _currentColor;

    void Awake()
    {
        _img = GetComponent<Image>();
        if (_img == null)
        {
            Debug.LogWarning("DamageOverlay precisa estar em um GameObject com Image.");
            enabled = false;
            return;
        }
        _currentColor = new Color(flashColor.r, flashColor.g, flashColor.b, 0f);
        _img.color = _currentColor;
    }

    // Chame isto para disparar o flash
    public void PlayFlash()
    {
        if (!gameObject.activeInHierarchy) return;

        float targetAlpha = startAlphaOverride >= 0f ? startAlphaOverride : flashColor.a;

        // Se já existe um fade rolando, combina as alphas (para múltiplos hits rápidos)
        if (_fadeRoutine != null)
        {
            _currentColor.a = Mathf.Clamp01(_currentColor.a * blendFactor + targetAlpha * (1f - blendFactor));
            _currentColor.r = flashColor.r; // Mantém cor vermelha
            _currentColor.g = flashColor.g;
            _currentColor.b = flashColor.b;
        }
        else
        {
            _currentColor = flashColor;
            _currentColor.a = targetAlpha;
        }

        _img.color = _currentColor;

        if (_fadeRoutine != null)
        {
            StopCoroutine(_fadeRoutine);
        }
        _fadeRoutine = StartCoroutine(FadeOut());
    }

    private IEnumerator FadeOut()
    {
        float startAlpha = _img.color.a;
        float t = 0f;
        while (t < fadeDuration)
        {
            t += Time.unscaledDeltaTime; // Usa unscaled para continuar mesmo em slow motion
            float a = Mathf.Lerp(startAlpha, 0f, t / fadeDuration);
            _currentColor.a = a;
            _img.color = _currentColor;
            yield return null;
        }
        _currentColor.a = 0f;
        _img.color = _currentColor;
        _fadeRoutine = null;
    }
}
