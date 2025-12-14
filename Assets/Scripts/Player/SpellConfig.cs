using UnityEngine;

public enum MagicType
{
    Ice,
    Fire,
    Lightning
}

[System.Serializable]
public class SpellConfig
{
    public MagicType type;
    public float range;
    public float verticalRange;
    public float fireRate;
    public int bigDamage;
    public int smallDamage;
    public int manacost;
    
    [Header("Visual Effects")]
    public GameObject muzzleEffectPrefab;  // Efeito na arma ao disparar
    public GameObject hitEffectPrefab;     // Efeito ao acertar inimigo
    public Color trailColor = Color.white; // Cor do rastro
    public float trailWidth = 0.1f;       // Largura do rastro
    
    [Header("Particle Systems")]
    public ParticleSystem chargingEffect;  // Efeito de carregamento da magia
    public ParticleSystem continuousEffect; // Efeito contínuo (ex: Lightning)

    public SpellConfig(MagicType type, float range, float verticalRange, float fireRate, int bigDamage, int smallDamage, int manacost)
    {
        this.type = type;
        this.range = range;
        this.verticalRange = verticalRange;
        this.fireRate = fireRate;
        this.bigDamage = bigDamage;
        this.smallDamage = smallDamage;
        this.manacost = manacost;
    }
}
