using UnityEngine;
using UnityEngine.UI;

public class CanvasManager : MonoBehaviour
{
    public GameObject player;      
    public Image faceImage;        
    public Sprite[] faces;

    void Update()
    {
        if (player == null)
        {
            // Tenta encontrar o player na cena, caso tenha sido destruído e recriado
            player = GameObject.FindWithTag("Player");
            if (player == null) return;
        }

        PlayerHealth playerHealth = player.GetComponent<PlayerHealth>();
        if (playerHealth == null) return;

        int vida = playerHealth.GetHealth();
        if (vida >= 76)
            faceImage.sprite = faces[0]; // saudável
        else if (vida >= 51)
            faceImage.sprite = faces[1]; // machucado
        else if (vida >= 26)
            faceImage.sprite = faces[2]; // muito machucado
        else if (vida >= 0)
            faceImage.sprite = faces[3]; // quase morto
    }
}
