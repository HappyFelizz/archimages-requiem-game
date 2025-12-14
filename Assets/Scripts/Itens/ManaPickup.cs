using UnityEngine;

public class ManaPickup : ItemPickup // Classe filha de ItemPickup
{
    protected override void ApplyPickup(Collider other)
    {
            other.GetComponent<PlayerHealth>()?.HealMana(quant, this.gameObject);
    }
}
