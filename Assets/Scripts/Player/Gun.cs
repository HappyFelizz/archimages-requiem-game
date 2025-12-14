using UnityEngine.SceneManagement;
using UnityEngine;
using System.Collections.Generic;
using System.Runtime.CompilerServices;
using UnityEngine.Events;

public class Gun : MonoBehaviour
{
    public float range;
    public float verticalRange;
    public float fireRate;
    public float gunShotRadius = 15f; // Raio em que os inimigos podem ouvir o disparo da arma

    public int bigdamage = 20;
    public int smalldamage = 10;

    public int manacost;

    private float nextTimeToFire;

    public LayerMask raycastLayerMask;
    public LayerMask enemyLayerMask;

    public EnemyManager enemyManager;

    private SpellConfig currentSpell;

    // Evento opcional para integrar animações externas (cajado, câmera, etc.)
    public UnityEvent onFire;

    private BoxCollider gunTrigger;
    private PlayerHealth playerHealth;

    [Header("Visual Effects")]
    public LineRenderer spellTrail;        // Line Renderer para rastro das magias
    public Transform firePoint;            // Ponto de origem dos disparos

    [Header("Animation")]
    [SerializeField] private StaffAnimator staffAnimator; // animação do cajado (pode estar em um irmão)

    [Header("Particle Systems for Each Magic")]
    public ParticleSystem iceParticles;    // Partículas para magia de gelo
    public ParticleSystem fireParticles;   // Partículas para magia de fogo
    public ParticleSystem lightningParticles; // Partículas para magia de raio

    [Header("Impact Particles (Prefabs)")]
    public ParticleSystem iceImpactPrefab;       // Prefab de impacto da magia de gelo
    public ParticleSystem fireImpactPrefab;      // Prefab de impacto da magia de fogo
    public ParticleSystem lightningImpactPrefab; // Prefab de impacto da magia de raio

    [Header("Muzzle Particles (Prefabs)")]
    public ParticleSystem iceMuzzlePrefab;       // Prefab de muzzle para gelo (CFX recomendado)
    public ParticleSystem fireMuzzlePrefab;      // Prefab de muzzle para fogo (CFX recomendado)
    public ParticleSystem lightningMuzzlePrefab; // Prefab de muzzle para raio (CFX recomendado)

    void Start()
    {
        gunTrigger = GetComponent<BoxCollider>();
        playerHealth = GetComponentInParent<PlayerHealth>();
        UpdateTriggerFromStats();
        if (spellTrail != null)
            spellTrail.enabled = false;
        SceneManager.sceneLoaded += OnSceneLoaded;

        // Garante partículas básicas caso não tenham sido atribuídas no Inspector
        EnsureDefaultParticles();

        // Tenta resolver referência do StaffAnimator em diferentes topologias
        if (staffAnimator == null)
        {
            // 1) Procurar em pais diretos
            staffAnimator = GetComponentInParent<StaffAnimator>();
        }
        if (staffAnimator == null && transform.parent != null)
        {
            // 2) Procurar entre os filhos do mesmo pai (irmãos)
            staffAnimator = transform.parent.GetComponentInChildren<StaffAnimator>(true);
        }
    }

    void OnSceneLoaded(Scene scene, LoadSceneMode mode)
    {
        // Reatribua referências essenciais ao trocar de cena
        enemyManager = FindObjectOfType<EnemyManager>();
        // firePoint pode ser reatribuído se necessário, por exemplo:
        if (firePoint == null)
        {
            var found = transform.Find("FirePoint");
            if (found != null) firePoint = found;
        }
        // spellTrail pode ser reatribuído se necessário
        if (spellTrail == null)
        {
            spellTrail = GetComponentInChildren<LineRenderer>();
        }
    }

    void OnDestroy()
    {
        SceneManager.sceneLoaded -= OnSceneLoaded;
    }

    private void EnsureDefaultParticles()
    {
        var muzzleParent = firePoint != null ? firePoint : transform;
        // Só cria fallback se NÃO houver prefab designado para aquela magia
        if (iceParticles == null && iceMuzzlePrefab == null)
            iceParticles = DefaultMagicParticles.EnsureMuzzle(muzzleParent, "Muzzle_Ice", MagicType.Ice);
        if (fireParticles == null && fireMuzzlePrefab == null)
            fireParticles = DefaultMagicParticles.EnsureMuzzle(muzzleParent, "Muzzle_Fire", MagicType.Fire);
        if (lightningParticles == null && lightningMuzzlePrefab == null)
            lightningParticles = DefaultMagicParticles.EnsureMuzzle(muzzleParent, "Muzzle_Lightning", MagicType.Lightning);
    }

    void Update()
    {
        bool wantsToShoot; //Boolean que indica se o jogador quer atirar
        if (currentSpell != null && currentSpell.type == MagicType.Lightning) // If/Else para o tipo de magia
        {
            wantsToShoot = Input.GetMouseButton(0); // Atira enquanto o botão do mouse estiver pressionado
        }
        else
        {
            wantsToShoot = Input.GetMouseButtonDown(0); // Atira apenas quando o botão do mouse for pressionado
        }

        // Só dispara se mana suficiente
        if (wantsToShoot && Time.time > nextTimeToFire && currentSpell != null && playerHealth != null && playerHealth.GetMana() >= currentSpell.manacost)
        {
            Fire();
        }
    }

    public void SetSpell(SpellConfig spell)
    {
        currentSpell = spell;
        if (spell == null) return;

        // Aplica as estatísticas da magia
        range = spell.range;
        verticalRange = spell.verticalRange;
        fireRate = spell.fireRate;
        bigdamage = spell.bigDamage;
        smalldamage = spell.smallDamage;
        manacost = spell.manacost;

        UpdateTriggerFromStats();
    }

    // Permite que outros componentes (ex.: StaffAnimator) leiam a magia atual
    public SpellConfig GetCurrentSpell()
    {
        return currentSpell;
    }

    private void UpdateTriggerFromStats()
    {
        if (gunTrigger == null) return;
        gunTrigger.size = new Vector3(1, verticalRange, range);
        gunTrigger.center = new Vector3(0, 0, range * 0.5f);

        // Atualiza configurações visuais do Line Renderer
        UpdateSpellTrailSettings();
    }

    private void UpdateSpellTrailSettings()
    {
        if (spellTrail != null)
        {
            // Garante que não estamos usando o material interno "Default-Line" que some no build
            EnsureTrailMaterial();

            if (currentSpell != null)
            {
                // Prefira as cores próprias do LineRenderer ao invés de mexer em material.color
                spellTrail.startColor = currentSpell.trailColor;
                // Faz um fade no final do rastro
                var end = currentSpell.trailColor; end.a = 0f;
                spellTrail.endColor = end;

                spellTrail.startWidth = currentSpell.trailWidth;
                spellTrail.endWidth = currentSpell.trailWidth * 0.1f;
            }
        }

        // Configura efeitos de partículas baseados na magia atual
        UpdateParticleEffects();
    }

    // Evita materiais magenta no build substituindo o material interno por um seguro
    private void EnsureTrailMaterial()
    {
        if (spellTrail == null) return;
        var mat = spellTrail.sharedMaterial;
        if (mat != null && mat.name != "Default-Line") return;

        Shader shader = Shader.Find("Universal Render Pipeline/Unlit");
        if (shader == null) shader = Shader.Find("Unlit/Color");
        if (shader == null) shader = Shader.Find("Sprites/Default");

        if (shader != null)
        {
            var safeMat = new Material(shader);
            safeMat.name = "__SpellTrailMat";
            // Cor inicial branca; UpdateSpellTrailSettings ajusta as cores do LineRenderer
            if (currentSpell != null) safeMat.color = Color.white;
            spellTrail.material = safeMat;
        }
        else
        {
            Debug.LogWarning("Gun: nenhum shader adequado encontrado para o LineRenderer. O rastro pode ficar magenta no build.");
        }
    }

    private void UpdateParticleEffects()
    {
        // Para todos os particle systems
        StopAllParticles();

        // Ativa o efeito contínuo para Lightning
        if (currentSpell != null && currentSpell.type == MagicType.Lightning && lightningParticles != null)
        {
            lightningParticles.Play();
        }
    }

    private void PlayMagicParticles()
    {
        if (currentSpell == null) return;

        // Posição/rotação do muzzle
        Transform muzzleParent = firePoint != null ? firePoint : transform;
        Vector3 muzzlePos = muzzleParent.position;
        Quaternion muzzleRot = muzzleParent.rotation;

        switch (currentSpell.type)
        {
            case MagicType.Ice:
                if (iceMuzzlePrefab != null)
                {
                    var ps = Instantiate(iceMuzzlePrefab, muzzlePos, muzzleRot, muzzleParent);
                    AutoDestroyParticle(ps);
                }
                else if (iceParticles != null)
                {
                    iceParticles.Emit(8);
                }
                break;
            case MagicType.Fire:
                if (fireMuzzlePrefab != null)
                {
                    var ps = Instantiate(fireMuzzlePrefab, muzzlePos, muzzleRot, muzzleParent);
                    AutoDestroyParticle(ps);
                }
                else if (fireParticles != null)
                {
                    fireParticles.Emit(15);
                }
                break;
            case MagicType.Lightning:
                if (lightningMuzzlePrefab != null)
                {
                    var ps = Instantiate(lightningMuzzlePrefab, muzzlePos, muzzleRot, muzzleParent);
                    AutoDestroyParticle(ps);
                }
                else if (lightningParticles != null)
                {
                    lightningParticles.Emit(3);
                }
                break;
        }
    }

    private void AutoDestroyParticle(ParticleSystem ps)
    {
        if (ps == null) return;
        var main = ps.main;
        float lifetime = main.duration + main.startLifetime.constantMax + 0.25f;
        Destroy(ps.gameObject, lifetime);
    }

    private void StopAllParticles()
    {
        if (iceParticles != null) iceParticles.Stop();
        if (fireParticles != null) fireParticles.Stop();
        if (lightningParticles != null) lightningParticles.Stop();
    }

    private void ShowSpellTrail(Vector3 start, Vector3 end)
    {
        if (spellTrail != null)
        {
            spellTrail.enabled = true;
            spellTrail.SetPosition(0, start);
            spellTrail.SetPosition(1, end);

            // Desabilita o trail após um tempo curto
            Invoke("HideSpellTrail", 0.1f);
        }
    }

    private void SpawnImpactParticles(Vector3 position, Vector3 normal)
    {
        ParticleSystem prefab = null;
        if (currentSpell == null) return;

        switch (currentSpell.type)
        {
            case MagicType.Ice: prefab = iceImpactPrefab; break;
            case MagicType.Fire: prefab = fireImpactPrefab; break;
            case MagicType.Lightning: prefab = lightningImpactPrefab; break;
        }

        if (prefab != null)
        {
            // Orienta o efeito para longe da superfície atingida, se houver normal válida
            var rot = normal != Vector3.zero ? Quaternion.LookRotation(normal) : Quaternion.identity;
            var ps = Instantiate(prefab, position, rot);

            // Destroi automaticamente após término
            var main = ps.main;
            float lifetime = main.duration + main.startLifetime.constantMax + 0.25f;
            Destroy(ps.gameObject, lifetime);
        }
        else
        {
            // Fallback: cria um impacto simples procedural
            DefaultMagicParticles.SpawnImpact(position, normal, currentSpell.type);
        }
    }

    private void HideSpellTrail()
    {
        if (spellTrail != null)
        {
            spellTrail.enabled = false;
        }
    }

    private int GetParticleCount()
    {
        if (currentSpell == null) return 5;

        switch (currentSpell.type)
        {
            case MagicType.Ice: return 8;     // Poucos cristais de gelo
            case MagicType.Fire: return 15;   // Muitas faíscas de fogo
            case MagicType.Lightning: return 3; // Poucos mas intensos
            default: return 5;
        }
    }

    void Fire()
    {
    // Simula o raio de disparo da arma
        Collider[] enemyColliders;
        enemyColliders = Physics.OverlapSphere(transform.position, gunShotRadius, enemyLayerMask);

        // Alerta os inimigos que ouvirem o disparo
        foreach (var enemyCollider in enemyColliders)
        {
            enemyCollider.GetComponent<EnemyAwareness>().isAggro = true;
        }

        // Raycast visual colorido para cada magia
        Color rayColor = Color.white;
        switch (currentSpell.type)
        {
            case MagicType.Ice:
                rayColor = Color.cyan;
                break;
            case MagicType.Fire:
                rayColor = Color.red;
                break;
            case MagicType.Lightning:
                rayColor = Color.yellow;
                break;
        }

        // 1) Calcula o tiro a partir do centro da câmera (alinha com a mira/crosshair)
        Vector3 shootOrigin = firePoint != null ? firePoint.position : transform.position;
        Camera cam = Camera.main;
        Ray camRay = cam != null ? cam.ViewportPointToRay(new Vector3(0.5f, 0.5f, 0f)) : new Ray(transform.position, transform.forward);

        // Ray para onde a câmera está mirando
        int combinedMask = raycastLayerMask | enemyLayerMask;
        Vector3 targetPoint;
        RaycastHit aimHit;
        if (Physics.Raycast(camRay, out aimHit, range, combinedMask, QueryTriggerInteraction.Collide))
        {
            targetPoint = aimHit.point;
        }
        else
        {
            targetPoint = camRay.origin + camRay.direction * range;
        }

        // 2) Converge do FirePoint até o ponto mirado (evita tiro "torto" quando a arma está na lateral)
        Vector3 shootDirection = (targetPoint - shootOrigin).normalized;
        // Evita começar o ray dentro do collider do player
        shootOrigin += shootDirection * 0.05f;

        Vector3 trailEndPoint = shootOrigin + shootDirection * range;

        // 3) Raycast real a partir do FirePoint em direção ao ponto mirado (respeita obstáculos próximos ao cano)
        RaycastHit hitInfo;
        Enemy hitEnemy = null;
        if (Physics.Raycast(shootOrigin, shootDirection, out hitInfo, range, combinedMask, QueryTriggerInteraction.Collide))
        {
            trailEndPoint = hitInfo.point;

            // Verifica se o acerto foi em um inimigo
            hitEnemy = hitInfo.collider.GetComponentInParent<Enemy>();
            if (hitEnemy != null)
            {
                // Impacto no inimigo
                SpawnImpactParticles(hitInfo.point, hitInfo.normal);

                // Aplica dano de acerto direto (hitscan)
                hitEnemy.TakeDamage(bigdamage);
            }
            else
            {
                // Impacto no mundo
                SpawnImpactParticles(hitInfo.point, hitInfo.normal);
            }
        }
        else
        {
            // Sem colisão: opcionalmente spawn no fim do range sem normal
            SpawnImpactParticles(trailEndPoint, Vector3.zero);
        }
        // Desenha o raycast colorido
        Debug.DrawLine(shootOrigin, trailEndPoint, rayColor, 0.2f);
        ShowSpellTrail(shootOrigin, trailEndPoint);

        // Se NÃO acertamos um inimigo diretamente, aplica dano em área nos inimigos no "cone" (comportamento antigo)
        if (hitEnemy == null && enemyManager != null)
        {
            foreach (var enemy in enemyManager.enemiesInTrigger)
            {
                if (enemy == null) continue;
                float dist = Vector3.Distance(enemy.transform.position, transform.position);
                if (dist <= range)
                {
                    if (dist > range * 0.5f)
                    {
                        enemy.TakeDamage(smalldamage);
                    }
                    else
                    {
                        enemy.TakeDamage(bigdamage);
                    }
                }
            }
        }

        nextTimeToFire = Time.time + fireRate;

        if (playerHealth != null)
        {
            playerHealth.UseMana(currentSpell.manacost);
            Debug.Log("Mana: " + playerHealth.GetMana() + (currentSpell != null ? " | Spell: " + currentSpell.type : ""));
        }

        // Notifica possíveis animações (muzzle kick, recoil do cajado, shake de câmera)
        if (onFire != null) onFire.Invoke();
        if (staffAnimator) staffAnimator.PlayShoot();
    }

    private void OnTriggerEnter(Collider other)
    {   // adicionar um inimigo em potencial para atirar
        Enemy enemy = other.transform.GetComponent<Enemy>();

        if (enemy)
        {
            enemyManager.AddEnemy(enemy);
        }
    }

    private void OnTriggerExit(Collider other)
    {   // remove um inimigo em potencial para atirar
        Enemy enemy = other.transform.GetComponent<Enemy>();

        if (enemy)
        {
            enemyManager.RemoveEnemy(enemy);
        }
    }
}
