using UnityEngine;
using UnityEngine.SceneManagement;
using System.Collections.Generic;
using UnityEngine.UI;

// Trigger/Interact que reseta o jogo e volta para o menu já com os Créditos abertos
public class LevelChangeToCredits : MonoBehaviour, IInteractable
{
    public int menuSceneIndex = 0; // cena do menu
    private bool hasInteracted = false;

    // Câmera temporária para cobrir o frame entre limpar DDOL e carregar menu
    private static GameObject s_tempCamera;

    [Header("Fade Settings")]
    [Tooltip("Tempo para escurecer a tela antes de carregar o menu")]
    public float fadeToBlackDuration = 0.35f;
    [Tooltip("Tempo para clarear a tela após abrir os créditos")]
    public float fadeFromBlackDuration = 0.35f;
    [Tooltip("Cor do fade de tela inteira")]
    public Color fadeColor = Color.black;
    [Tooltip("Usa suavização (ease-in-out) no fade")]
    public bool fadeEaseInOut = true;

    // Overlay de fade (persistente entre cenas)
    private static GameObject s_fadeRoot;
    private static Image s_fadeImage;
    private static float s_fadeFromBlackNext = 0.35f;
    private static bool s_fadeEaseNext = true;

    public void Interact()
    {
        if (hasInteracted) return;
        StartCoroutine(FadeAndLoad(menuSceneIndex));
    }

    private void OnTriggerEnter(Collider other)
    {
        if (other.CompareTag("Player"))
        {
            Interact();
        }
    }

    // Remove objetos DontDestroyOnLoad e carrega a cena do menu; ao carregar, abre Créditos
    private void ResetPersistentAndLoad(int sceneBuildIndex)
    {
        var temp = new GameObject("__DDOL_CLEAR__");
        DontDestroyOnLoad(temp);
        var ddolScene = temp.scene;

        if (s_tempCamera == null)
        {
            s_tempCamera = new GameObject("__TEMP_CAMERA__");
            var cam = s_tempCamera.AddComponent<Camera>();
            cam.cullingMask = 0;
            cam.clearFlags = CameraClearFlags.SolidColor;
            cam.backgroundColor = Color.black;
            DontDestroyOnLoad(s_tempCamera);
        }

        var roots = new List<GameObject>();
        ddolScene.GetRootGameObjects(roots);
        for (int i = 0; i < roots.Count; i++)
        {
            if (roots[i] != temp && roots[i] != s_tempCamera)
            {
                Object.Destroy(roots[i]);
            }
        }

        Object.Destroy(temp);

        SceneManager.sceneLoaded += OnMenuLoadedOpenCredits;
        SceneManager.LoadScene(sceneBuildIndex, LoadSceneMode.Single);
    }

    private static void OnMenuLoadedOpenCredits(Scene scene, LoadSceneMode mode)
    {
        SceneManager.sceneLoaded -= OnMenuLoadedOpenCredits;

        if (s_tempCamera != null)
        {
            Object.Destroy(s_tempCamera);
            s_tempCamera = null;
        }

        // Espera um frame após o carregamento para garantir que o Start() do MainMenu já rodou
        // (evita que o Start do MainMenu reative o painel principal por cima dos créditos)
        EnsureCreditsOpener();
    }

    // Componente temporário para invocar a abertura de créditos no próximo frame
    private static void EnsureCreditsOpener()
    {
        var go = new GameObject("__CREDITS_OPENER__");
        // Não precisa ser DDOL pois já estamos no menu; objeto será destruído após executar
        go.AddComponent<CreditsOpener>();
    }

    private class CreditsOpener : MonoBehaviour
    {
        private System.Collections.IEnumerator Start()
        {
            // aguarda um frame para deixar todos os Start() do menu concluírem
            yield return null;

            var mainMenu = Object.FindObjectOfType<MainMenu>(true);
            if (mainMenu != null)
            {
                mainMenu.ShowCredits();
            }
            else
            {
                Debug.LogWarning("LevelChangeToCredits: MainMenu não encontrado ao carregar a cena do menu.");
            }

            // após mostrar créditos, faz fade de volta (clarear)
            if (s_fadeImage != null)
            {
                yield return CoFadeAlpha(1f, 0f, s_fadeFromBlackNext, s_fadeEaseNext);
                TearDownFadeOverlay();
            }

            // limpa o executor temporário
            Destroy(gameObject);
        }
    }

    // Orquestra a sequência completa: fade para preto -> carregar -> depois clarear
    private System.Collections.IEnumerator FadeAndLoad(int sceneBuildIndex)
    {
        hasInteracted = true;

        EnsureFadeOverlay(fadeColor);
        s_fadeFromBlackNext = Mathf.Max(0f, fadeFromBlackDuration);
        s_fadeEaseNext = fadeEaseInOut;

        // fade para preto
        yield return CoFadeAlpha(0f, 1f, Mathf.Max(0f, fadeToBlackDuration), fadeEaseInOut);

        // então prossegue com limpeza e carregamento
        ResetPersistentAndLoad(sceneBuildIndex);
    }

    private static void EnsureFadeOverlay(Color color)
    {
        if (s_fadeRoot != null && s_fadeImage != null) return;

        s_fadeRoot = new GameObject("__FADE_OVERLAY__");
        DontDestroyOnLoad(s_fadeRoot);

        var canvas = s_fadeRoot.AddComponent<Canvas>();
        canvas.renderMode = RenderMode.ScreenSpaceOverlay;
        canvas.sortingOrder = short.MaxValue; // topo absoluto
        s_fadeRoot.AddComponent<GraphicRaycaster>();

        var child = new GameObject("Image");
        child.transform.SetParent(s_fadeRoot.transform, false);
        s_fadeImage = child.AddComponent<Image>();
        s_fadeImage.color = new Color(color.r, color.g, color.b, 0f);

        var rt = s_fadeImage.rectTransform;
        rt.anchorMin = Vector2.zero;
        rt.anchorMax = Vector2.one;
        rt.offsetMin = Vector2.zero;
        rt.offsetMax = Vector2.zero;
    }

    private static void TearDownFadeOverlay()
    {
        if (s_fadeRoot != null)
        {
            Object.Destroy(s_fadeRoot);
        }
        s_fadeRoot = null;
        s_fadeImage = null;
    }

    private static System.Collections.IEnumerator CoFadeAlpha(float from, float to, float duration, bool ease)
    {
        if (s_fadeImage == null)
            yield break;

        if (duration <= 0f)
        {
            var c = s_fadeImage.color;
            c.a = to;
            s_fadeImage.color = c;
            yield break;
        }

        float t = 0f;
        while (t < duration)
        {
            t += Time.unscaledDeltaTime;
            float u = Mathf.Clamp01(t / duration);
            if (ease)
            {
                // smoothstep (ease-in-out)
                u = u * u * (3f - 2f * u);
            }
            float a = Mathf.Lerp(from, to, u);
            var c = s_fadeImage.color;
            c.a = a;
            s_fadeImage.color = c;
            yield return null;
        }

        // garante valor final
        {
            var c = s_fadeImage.color;
            c.a = to;
            s_fadeImage.color = c;
        }
    }
}