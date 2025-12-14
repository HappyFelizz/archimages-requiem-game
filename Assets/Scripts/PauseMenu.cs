using UnityEngine;
using UnityEngine.SceneManagement;
using System.Collections.Generic;

public class PauseMenu : MonoBehaviour
{
    [Header("UI")]
    [Tooltip("Painel da tela de opções/pausa que será mostrado ao apertar ESC.")]
    public GameObject optionsPanel;

    [Header("Behavior")]
    [Tooltip("Tecla para abrir/fechar o menu de opções.")]
    public KeyCode toggleKey = KeyCode.Escape;
    [Tooltip("Somente habilitar a partir deste índice de cena (inclusive).")]
    public int minSceneIndex = 1;
    [Tooltip("Pausar o tempo (Time.timeScale = 0) ao abrir o menu.")]
    public bool pauseTime = true;
    [Tooltip("Parar jogador (movimento, mira, tiro) ao abrir o menu.")]
    public bool stopPlayer = true;
    [Tooltip("Parar inimigos (NavMeshAgents) ao abrir o menu.")]
    public bool stopEnemies = true;

    private bool isOpen;

    // Câmera temporária para cobrir o frame entre limpar DDOL e carregar menu
    private static GameObject s_tempCamera;

    void Start()
    {
        // Se ainda estamos no menu principal (índice < minSceneIndex), desabilita
        // Observação: em cenas NÃO adicionadas em Build Settings, o índice é -1.
        // Nesses casos, não desabilitamos para permitir testar no Editor.
        int buildIndex = SceneManager.GetActiveScene().buildIndex;
        if (buildIndex >= 0 && buildIndex < minSceneIndex)
        {
            if (optionsPanel) optionsPanel.SetActive(false);
            enabled = false;
            return;
        }

        // Estado inicial: fechado
        SetOpen(false);
    }

    void Update()
    {
        if (Input.GetKeyDown(toggleKey))
        {
            SetOpen(!isOpen);
        }
    }

    private void SetOpen(bool open)
    {
        isOpen = open;

        if (optionsPanel)
        {
            optionsPanel.SetActive(isOpen);
        }
        else
        {
            Debug.LogWarning("PauseMenu: optionsPanel não atribuído.");
        }

        if (isOpen)
        {
            if (pauseTime) Time.timeScale = 0f;
            Cursor.lockState = CursorLockMode.None;
            Cursor.visible = true;

            if (stopPlayer) TogglePlayer(false);
            if (stopEnemies) ToggleEnemies(true);

            Debug.Log("PauseMenu: ABERTO | timeScale=" + Time.timeScale);
        }
        else
        {
            if (pauseTime) Time.timeScale = 1f;
            Cursor.lockState = CursorLockMode.Locked;
            Cursor.visible = false;

            if (stopPlayer) TogglePlayer(true);
            if (stopEnemies) ToggleEnemies(false);

            Debug.Log("PauseMenu: FECHADO | timeScale=" + Time.timeScale);
        }
    }

    // Botão: Continuar jogo
    public void Resume()
    {
        SetOpen(false);
    }

    // Botão: Voltar ao Menu (segue mesma lógica da tela de morte)
    public void QuitToMenu()
    {
        Time.timeScale = 1f; // retoma tempo
        ResetPersistentAndLoad(0);
    }

    // Botão: Fechar Jogo
    public void QuitGame()
    {
        Time.timeScale = 1f;
#if UNITY_EDITOR
        UnityEditor.EditorApplication.isPlaying = false;
#else
        Application.Quit();
#endif
    }

    // Limpa objetos DontDestroyOnLoad e carrega a cena alvo
    private void ResetPersistentAndLoad(int sceneBuildIndex)
    {
        // Objeto temporário para acessar a cena de persistência
        var temp = new GameObject("__DDOL_CLEAR__");
        DontDestroyOnLoad(temp);
        var ddolScene = temp.scene;

        // Câmera temporária evita aviso de ausência de câmeras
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
                Destroy(roots[i]);
            }
        }

        Destroy(temp);

        SceneManager.sceneLoaded += OnAnySceneLoaded;
        SceneManager.LoadScene(sceneBuildIndex, LoadSceneMode.Single);
    }

    private static void OnAnySceneLoaded(Scene scene, LoadSceneMode mode)
    {
        SceneManager.sceneLoaded -= OnAnySceneLoaded;
        if (s_tempCamera != null)
        {
            Destroy(s_tempCamera);
            s_tempCamera = null;
        }
    }

    private void TogglePlayer(bool enable)
    {
        var player = FindFirstObjectByType<PlayerHealth>();
        if (player == null) return;

        var move = player.GetComponent<PlayerMovement>();
        if (move) move.enabled = enable;

        var look = player.GetComponentInChildren<MouseLook>(true);
        if (look) look.enabled = enable;

        var gun = player.GetComponentInChildren<Gun>(true);
        if (gun) gun.enabled = enable;

        var arsenal = player.GetComponentInChildren<MagicArsenal>(true);
        if (arsenal) arsenal.enabled = enable;
    }

    private void ToggleEnemies(bool stop)
    {
        var agents = FindObjectsOfType<UnityEngine.AI.NavMeshAgent>();
        foreach (var ag in agents)
        {
            ag.isStopped = stop;
        }
    }
}