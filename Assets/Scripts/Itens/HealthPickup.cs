using UnityEngine;

public class HealthPickup : ItemPickup //Classe filha de ItemPickup
{
    protected override void ApplyPickup(Collider other) //Usando o override (polimorfismo) para implementar o metodo abstrato da classe pai
    {
        other.GetComponent<PlayerHealth>()?.HealPlayer(quant, this.gameObject);
    }
}
