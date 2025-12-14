using UnityEngine;
using System.Collections.Generic;

public class MagicArsenal : MonoBehaviour
{
    public List<GameObject> arsenal;
    [Header("Spells")]
    public List<SpellConfig> spells = new List<SpellConfig>();
    public Gun gun;

    private int currentarsenalIndex = 0;
    private int currentSpellIndex = 0;

    void Awake()
    {
        if (FindObjectsOfType<MagicArsenal>().Length > 1)
        {
            Destroy(gameObject);
            return;
        }
        // Player começa apenas com a magia de gelo
        var iceSpell = new SpellConfig(MagicType.Ice, 20f, 25f, 0.5f, 7, 4, 1);
        iceSpell.trailColor = Color.cyan;         // Azul para gelo
        iceSpell.trailWidth = 0.15f;
        
        spells = new List<SpellConfig> { iceSpell };
        
        Debug.Log("Player iniciado com magia: Gelo");
    }

    void Start()
    {
        UpdateArsenal();
        // Gelo como padrão - busca com mais segurança
        SetDefaultSpell();
        ApplyCurrentSpell();
    }
    
    private void SetDefaultSpell()
    {
        if (spells == null || spells.Count == 0) 
        {
            Debug.LogWarning("MagicArsenal: Nenhuma magia encontrada!");
            return;
        }
        
        // Procura pelo gelo, senão usa a primeira magia disponível
        for (int i = 0; i < spells.Count; i++)
        {
            if (spells[i] != null && spells[i].type == MagicType.Ice)
            {
                currentSpellIndex = i;
                Debug.Log("Magia inicial: Gelo");
                return;
            }
        }
        
        // Se não encontrou gelo, usa a primeira magia disponível
        currentSpellIndex = 0;
        Debug.Log("Magia inicial: " + spells[0].type);
    }

    void Update()
    {
        if (Input.GetKeyDown(KeyCode.Q))
        {
            if (arsenal != null && arsenal.Count > 0)
            {
                currentarsenalIndex = (currentarsenalIndex + 1) % arsenal.Count;
                UpdateArsenal();
            }
        }

        // Muda o feitiço usando a tecla "E"
        if (Input.GetKeyDown(KeyCode.E) && spells != null && spells.Count > 0)
        {
            currentSpellIndex = (currentSpellIndex + 1) % spells.Count;
            ApplyCurrentSpell();
        }
    }

    private void UpdateArsenal()
    {
        if (arsenal == null || arsenal.Count == 0) return;

        for (int i = 0; i < arsenal.Count; i++)
        {
            if (arsenal[i] != null)
            {
                arsenal[i].SetActive(i == currentarsenalIndex);
            }
        }
    }

    private void ApplyCurrentSpell()
    {
        if (gun == null)
        {
            Debug.LogWarning("MagicArsenal: Gun não está atribuída!");
            return;
        }
        
        if (spells == null || spells.Count == 0)
        {
            Debug.LogWarning("MagicArsenal: Lista de magias está vazia!");
            return;
        }
        
        var spell = spells[Mathf.Clamp(currentSpellIndex, 0, spells.Count - 1)];
        if (spell != null)
        {
            gun.SetSpell(spell);
            Debug.Log("Magia aplicada: " + spell.type + " | Range: " + spell.range + " | Mana: " + spell.manacost);
        }
        else
        {
            Debug.LogWarning("MagicArsenal: Magia atual é nula!");
        }
    }

    // Método público para permitir que pickups mudem a magia
    public void SetSpell(MagicType magicType)
    {
        if (spells == null || spells.Count == 0) return;
        
        for (int i = 0; i < spells.Count; i++)
        {
            if (spells[i].type == magicType)
            {
                currentSpellIndex = i;
                ApplyCurrentSpell();
                break;
            }
        }
    }
    
    // Método para desbloquear novas magias
    public void UnlockSpell(MagicType magicType)
    {
        // Verifica se já possui a magia
        if (HasSpell(magicType))
        {
            Debug.Log("Magia " + magicType + " já desbloqueada!");
            SetSpell(magicType); // Apenas muda para ela
            return;
        }
        
        // Cria e adiciona a nova magia
        SpellConfig newSpell = CreateSpell(magicType);
        if (newSpell != null)
        {
            spells.Add(newSpell);
            SetSpell(magicType); // Muda para a nova magia
            Debug.Log("Nova magia desbloqueada: " + magicType);
        }
    }
    
    private bool HasSpell(MagicType magicType)
    {
        foreach (var spell in spells)
        {
            if (spell.type == magicType) return true;
        }
        return false;
    }
    
    private SpellConfig CreateSpell(MagicType magicType)
    {
        switch (magicType)
        {
            case MagicType.Fire:
                var fireSpell = new SpellConfig(MagicType.Fire, 30f, 30f, 0.25f, 10, 6, 5);
                fireSpell.trailColor = Color.red;
                fireSpell.trailWidth = 0.12f;
                return fireSpell;
                
            case MagicType.Lightning:
                var lightningSpell = new SpellConfig(MagicType.Lightning, 18f, 20f, 0.1f, 5, 3, 2);
                lightningSpell.trailColor = Color.yellow;
                lightningSpell.trailWidth = 0.08f;
                return lightningSpell;
                
            default:
                return null;
        }
    }
}