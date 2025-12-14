using UnityEngine;
using System.Collections;
using UnityEngine.UI;
using TMPro;
using System.Collections.Generic;
using UnityEngine.SceneManagement;

public class GameOverScreen : MonoBehaviour
{
    // Câmera temporária para evitar o aviso de "No cameras rendering" ao limpar DDOL antes do load
    private static GameObject s_tempCamera;
    [Header("Stats UI")]
    public TMPro.TMP_Text timeText;
    public TMPro.TMP_Text scoreText;

    public void Setup()
    {
        gameObject.SetActive(true);
        Time.timeScale = 0f;
        Cursor.lockState = CursorLockMode.None;
        Cursor.visible = true;

        // Preenche estatísticas se disponíveis
        var stats = GameStats.Instance;
        if (stats != null)
        {
            if (timeText) timeText.text = $"Tempo: {stats.GetElapsedFormatted()}";
            if (scoreText) scoreText.text = $"Pontos: {stats.GetScore()}";
        }
        else
        {
            if (timeText) timeText.text = "Tempo: 00:00";
            if (scoreText) scoreText.text = "Pontos: 0";
        }
    }

    public void MenuButton()
    {
        // Reinicia completamente: limpa todos os objetos persistentes e volta ao menu principal
        Time.timeScale = 1f; // Retoma o tempo do jogo
        ResetPersistentAndLoad(0);
    }

    // Remove todos os objetos que estão na cena "DontDestroyOnLoad" e então carrega a cena desejada
    private void ResetPersistentAndLoad(int sceneBuildIndex)
    {
        // Cria um objeto temporário para obter a cena especial de persistência
        var temp = new GameObject("__DDOL_CLEAR__");
        DontDestroyOnLoad(temp);
        var ddolScene = temp.scene;

        // Cria uma câmera temporária para cobrir o frame entre limpeza e carregamento
        if (s_tempCamera == null)
        {
            s_tempCamera = new GameObject("__TEMP_CAMERA__");
            var cam = s_tempCamera.AddComponent<Camera>();
            cam.cullingMask = 0; // Não renderiza nada, mas impede o aviso de ausência de câmeras
            cam.clearFlags = CameraClearFlags.SolidColor;
            cam.backgroundColor = Color.black;
            DontDestroyOnLoad(s_tempCamera);
        }

        // Destroi todos os objetos persistentes (exceto o temporário e a câmera temporária)
        var roots = new List<GameObject>();
        ddolScene.GetRootGameObjects(roots);
        for (int i = 0; i < roots.Count; i++)
        {
            if (roots[i] != temp && roots[i] != s_tempCamera)
            {
                Destroy(roots[i]);
            }
        }

        // Destroi o temporário também
        Destroy(temp);

        // Após carregar a cena, removemos a câmera temporária
        SceneManager.sceneLoaded += OnAnySceneLoaded;

        // Carrega a cena alvo em modo Single (substitui a atual)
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
}
