using UnityEngine;
using UnityEngine.UI;
using TMPro;
using System.Collections.Generic;

public class SliderProtection : MonoBehaviour
{
    public TextMeshProUGUI valueText;
    public Slider slider;
    public GameObject player; // arraste o player no Inspector

    public void OnSliderChanged(float value)
    {
        valueText.text = value.ToString("0" + "%");
    }

    void Start()
    {
        float value = 0.0f;
        slider.value = value;
        valueText.text = value.ToString("0" + "%");
    }

    void Update()
    {
        if (player == null)
        {
            player = GameObject.FindWithTag("Player");
            if (player == null) return;
        }
        PlayerHealth playerHealth = player.GetComponent<PlayerHealth>();
        if (playerHealth == null) return;
        int protectAtual = playerHealth.GetProtection();
        slider.value = protectAtual / 100f;
    }
}
