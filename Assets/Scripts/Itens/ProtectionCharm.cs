using UnityEngine;

public class ProtectionCharm : ItemPickup //Classe filha de ItemPickup
{
    protected override void ApplyPickup(Collider other)
    {
            other.GetComponent<PlayerHealth>()?.ProtectPlayer(quant, this.gameObject);
    }
}
