using UnityEngine;
//Classes abstratas nao podem ser instaciadas diretamente, ela obriga as classes filhas a implementarem os metodos abstratos.
//Metodos abstratos nao possuem implementacao na classe abstrata, apenas na classe filha.
//Usar classes abstratas quando quiser criar um padrao para outras classes seguirem.
public abstract class ItemPickup : MonoBehaviour
{
    public int quant;

    protected void OnTriggerEnter(Collider other) // Todas as classes filhas vao herdar esse metodo automaticamente
    {
        if (other.CompareTag("Player"))
        {
            ApplyPickup(other);
        }
    }
    // Utilizando o Encapsulamento e o Polimorfismo
    protected abstract void ApplyPickup(Collider other); //metodo abstrato, obrigando as classes filhas a implementarem esse metodo.
                                                         //dentro de seu propio contexto.

}

// Classe pai abstrata que serve como base para outros tipos de pickups, como HealthPickup e ProtectionCharm.