using UnityEngine;
using UnityEngine.SceneManagement;

public class LevelChange : MonoBehaviour, IInteractable
{
    public int NextLevelIndex;
    private bool hasInteracted = false;

    // Removido DontDestroyOnLoad para não persistir entre cenas

    public void Interact()
    {
        if (hasInteracted) return;
        hasInteracted = true;
        SceneManager.sceneLoaded += OnSceneLoaded;
        SceneManager.LoadScene(NextLevelIndex);
    }

    private void OnSceneLoaded(Scene scene, LoadSceneMode mode)
    {
        SceneManager.sceneLoaded -= OnSceneLoaded;
        if (this != null && gameObject != null)
        {
            Destroy(gameObject);
        }
    }

    private void OnTriggerEnter(Collider other)
    {
        if (other.CompareTag("Player"))
        {
            Interact();
        }
    }
}
