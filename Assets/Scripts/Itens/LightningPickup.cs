using UnityEngine;
using UnityEngine.SceneManagement;

public class LightningPickup : ItemPickup
{
    [Header("Scene")]
    public int sceneIndex = -1; // index da cena a carregar quando consumido (-1 para não carregar)

    [Header("Quad Concrete Spawn")]
    public Vector3 quadSpawnPosition = Vector3.zero;
    public Vector3 quadSpawnRotation = Vector3.zero;
    protected override void ApplyPickup(Collider other)
    {
        if (other.CompareTag("Player"))
        {
            MagicArsenal arsenal = other.GetComponent<MagicArsenal>();
            if (arsenal != null)
            {
                arsenal.UnlockSpell(MagicType.Lightning);
                Debug.Log("Magia de Raio desbloqueada!");
                // esconder o pickup visivelmente imediatamente
                HidePickupVisuals();

                if (sceneIndex >= 0)
                {
                    // carregar cena após 1 segundo (usar Realtime para não ser afetado por Time.timeScale)
                    StartCoroutine(LoadSceneAfterDelay(sceneIndex, 1f));
                }
                else
                {
                    Destroy(this.gameObject);
                }
            }
        }
    }

    private void HidePickupVisuals()
    {
        foreach (var rend in GetComponentsInChildren<Renderer>())
            rend.enabled = false;
        foreach (var col in GetComponents<Collider>())
            col.enabled = false;
    }

    private System.Collections.IEnumerator LoadSceneAfterDelay(int index, float delay)
    {
        yield return new WaitForSecondsRealtime(delay);
        if (index == 2)
        {
            SceneManager.sceneLoaded += OnSceneLoadedAddQuad;
        }
        SceneManager.LoadScene(index);
    }

    private void OnSceneLoadedAddQuad(Scene scene, LoadSceneMode mode)
    {
        if (scene.buildIndex == 2)
        {
            var quadPrefab = Resources.Load<GameObject>("quad-concrete");
            if (quadPrefab != null)
            {
                GameObject obj = GameObject.Instantiate(
                    quadPrefab,
                    quadSpawnPosition,
                    Quaternion.Euler(quadSpawnRotation)
                );
                obj.name = $"quad-concrete-LightningPickup-{System.Guid.NewGuid()}";
                DontDestroyOnLoad(obj);
            }
        }
        SceneManager.sceneLoaded -= OnSceneLoadedAddQuad;
    }

}
