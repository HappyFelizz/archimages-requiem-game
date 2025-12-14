using UnityEngine.SceneManagement;
using UnityEngine;
using UnityEngine.SceneManagement;
using System.Collections.Generic;

public class PlayerHealth : MonoBehaviour
{

    public GameOverScreen GameOverScreen;
    public int maxHealth = 100;
    private int health;
    public int maxProtection = 100;
    private int protection;
    // Mana system
    public int maxMana = 100;
    private int mana;
    private bool isDead = false;
        void Awake()
        {
            if (FindObjectsOfType<PlayerHealth>().Length > 1)
            {
                Destroy(gameObject);
                return;
            }
            DontDestroyOnLoad(gameObject);
            SceneManager.sceneLoaded += OnSceneLoaded;
        }
    void OnSceneLoaded(Scene scene, LoadSceneMode mode)
    {
    // Procura um ponto de spawn dedicado na cena. Se não houver, usa fallback (0,1,0)
        PlayerSpawnPoint spawnPoint = FindObjectOfType<PlayerSpawnPoint>();
        Vector3 targetPos;
        Quaternion targetRot;

        if (spawnPoint != null)
        {
            targetPos = spawnPoint.transform.position;
            targetRot = spawnPoint.transform.rotation;
        }
        else
        {
            targetPos = new Vector3(0f, 1f, 0f);
            targetRot = Quaternion.identity;
        }

        // Se houver CharacterController, desabilita antes de mover para evitar colisões estranhas
        var cc = GetComponent<CharacterController>();
        bool ccWasEnabled = false;
        if (cc)
        {
            ccWasEnabled = cc.enabled;
            cc.enabled = false;
        }

        transform.SetPositionAndRotation(targetPos, targetRot);

        if (cc && ccWasEnabled)
        {
            cc.enabled = true;
        }

        // Se houver Rigidbody, garante que não haja rotação residual
        var rb = GetComponent<Rigidbody>();
        if (rb)
        {
            rb.angularVelocity = Vector3.zero;
            rb.rotation = Quaternion.identity;
        }

        // Reseta qualquer lógica de rotação do script de look (se existir)
        var look = GetComponentInChildren<MouseLook>();
        if (look)
        {
            look.ResetRotation();
        }

        // Reobtem a referência do GameOverScreen na cena atual
        GameOverScreen = FindObjectOfType<GameOverScreen>();

        // Reabilita controles caso tenham sido desativados por morte
    var movement = GetComponent<PlayerMovement>();
        if (movement) movement.enabled = true;

    look = GetComponentInChildren<MouseLook>();
    if (look) look.enabled = true;

        var gun = GetComponentInChildren<Gun>();
        if (gun) gun.enabled = true;

        var arsenal = GetComponentInChildren<MagicArsenal>();
        if (arsenal) arsenal.enabled = true;

        // Reseta flag de morte para permitir novo ciclo
        isDead = false;

        // Garante cursor travado para gameplay
        Cursor.lockState = CursorLockMode.Locked;
        Cursor.visible = false;
    }

    void OnDestroy()
    {
        SceneManager.sceneLoaded -= OnSceneLoaded;
    }
    void Start()
    {
        health = maxHealth;
        protection = maxProtection;
        mana = maxMana;
    }

    void Update()
    {
        if (Input.GetKeyDown(KeyCode.H))
        {
            DamagePlayer(20);
        }
    }


    public void DamagePlayer(int damage)
    {
        // Tenta disparar overlay visual de dano (se existir na cena)
        var overlay = FindObjectOfType<DamageOverlay>(true);
        if (overlay != null)
        {
            overlay.gameObject.SetActive(true);
            overlay.PlayFlash();
        }

        if (protection > 0)
        {
            if (protection >= damage)
            {
                protection -= damage;
            }
            else if (protection < damage)
            {
                int remainingDamage = damage - protection;
                protection = 0;
                health -= remainingDamage;
            }
        }
        else
        {
            health -= damage;
        }

        if (health <= 0 && !isDead)
        {
            isDead = true;
            // Desabilita imediatamente entradas do jogador para evitar um último input (tiro/movimento)
            var movement = GetComponent<PlayerMovement>();
            if (movement) movement.enabled = false;

            var look = GetComponentInChildren<MouseLook>();
            if (look) look.enabled = false;

            var gun = GetComponentInChildren<Gun>();
            if (gun) gun.enabled = false;

            var arsenal = GetComponentInChildren<MagicArsenal>();
            if (arsenal) arsenal.enabled = false;

            // Garante que a referência seja válida na cena atual antes de usar
            if (!GameOverScreen)
            {
                // Procura inclusive em objetos inativos, caso a tela esteja desativada por padrão
                GameOverScreen = FindObjectOfType<GameOverScreen>(true);
            }
            if (GameOverScreen)
            {
                GameOverScreen.Setup();
            }
            else
            {
                Debug.LogWarning("GameOverScreen não encontrado na cena.");
            }
        }
    }

    public void HealPlayer(int quant, GameObject item)
    {
        if (health < maxHealth)
        {
            health += quant;
            if (health > maxHealth)
                health = maxHealth;
            Destroy(item);
        }
    }

    public void ProtectPlayer(int quant, GameObject item)
    {
        if (protection < maxProtection)
        {
            protection += quant;
            if (protection > maxProtection)
                protection = maxProtection;
            Destroy(item);
        }
    }

    public void HealMana(int quant, GameObject item)
    {
        if (mana < maxMana)
        {
            mana += quant;
            if (mana > maxMana)
                mana = maxMana;
            Destroy(item);
        }
    }

    public int GetMana()
    {
        return mana;
    }

    public int GetHealth()
    {
        return health;
    }

    public int GetProtection()
    {
        return protection;
    }

    public void UseMana(int amount)
    {
        mana -= amount;
        if (mana < 0) mana = 0;
    }

}
