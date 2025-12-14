using UnityEngine;
using UnityEngine.SceneManagement;

// Persiste e conta tempo/pontos a partir da cena de índice >= 2
public class GameStats : MonoBehaviour
{
    public static GameStats Instance { get; private set; }

    [Header("Config")]
    [Tooltip("Inicia a contagem a partir deste índice de cena (inclusive).")]
    public int startFromBuildIndex = 2;

    [Tooltip("Pontos adicionados por inimigo morto.")]
    public int pointsPerKill = 10;

    private float elapsed; // em segundos
    private int score;
    private bool counting;

    void Awake()
    {
        if (Instance != null && Instance != this)
        {
            Destroy(gameObject);
            return;
        }
        Instance = this;
        DontDestroyOnLoad(gameObject);
        SceneManager.sceneLoaded += OnSceneLoaded;
    }

    void OnDestroy()
    {
        if (Instance == this)
        {
            SceneManager.sceneLoaded -= OnSceneLoaded;
        }
    }

    void Update()
    {
        if (counting)
        {
            elapsed += Time.deltaTime;
        }
    }

    private void OnSceneLoaded(Scene scene, LoadSceneMode mode)
    {
        // Começa ou pausa contagem conforme o índice
        if (scene.buildIndex >= startFromBuildIndex)
        {
            // Se estamos entrando pela primeira vez, não reseta; apenas começa a contar
            counting = true;
        }
        else
        {
            // Em menu/telas anteriores, pausa contagem
            counting = false;
        }
    }

    public void ResetAll()
    {
        elapsed = 0f;
        score = 0;
        counting = false;
    }

    public void AddScore(int amount)
    {
        if (amount <= 0) return;
        score += amount;
    }

    public float GetElapsedSeconds() => elapsed;
    public int GetScore() => score;

    public string GetElapsedFormatted()
    {
        int total = Mathf.FloorToInt(elapsed);
        int minutes = total / 60;
        int seconds = total % 60;
        return $"{minutes:00}:{seconds:00}";
    }
}
