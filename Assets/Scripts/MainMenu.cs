using UnityEngine;
using System.Collections;
using System.Collections.Generic;
using UnityEngine.SceneManagement;

public class MainMenu : MonoBehaviour
{
    [Header("Panels")]
    [Tooltip("Painel principal do menu (conteúdo inicial).")]
    public GameObject mainMenuPanel;
    [Tooltip("Painel que contém os créditos.")]
    public GameObject creditsPanel;
    [Tooltip("Painel de opções do jogo.")]
    public GameObject optionsPanel;

    void Start()
    {
        Cursor.lockState = CursorLockMode.None; 
        Cursor.visible = true;

        // Estado inicial: mostra menu, esconde créditos
        if (mainMenuPanel) mainMenuPanel.SetActive(true);
        if (creditsPanel) creditsPanel.SetActive(false);
        if (optionsPanel) optionsPanel.SetActive(false);
    }
    
    public void PlayGame()
    {
        SceneManager.LoadScene(SceneManager.GetActiveScene().buildIndex + 1);
    }

    // Botão: Mostrar Créditos
    public void ShowCredits()
    {
        if (mainMenuPanel) mainMenuPanel.SetActive(false);
        if (optionsPanel) optionsPanel.SetActive(false);
        if (creditsPanel) creditsPanel.SetActive(true);
    }

    // Botão: Fechar Créditos e voltar ao menu
    public void HideCredits()
    {
        if (creditsPanel) creditsPanel.SetActive(false);
        if (mainMenuPanel) mainMenuPanel.SetActive(true);
    }

    // Botão: Mostrar Opções
    public void ShowOptions()
    {
        if (mainMenuPanel) mainMenuPanel.SetActive(false);
        if (creditsPanel) creditsPanel.SetActive(false);
        if (optionsPanel) optionsPanel.SetActive(true);
    }

    // Botão: Fechar Opções e voltar ao menu
    public void HideOptions()
    {
        if (optionsPanel) optionsPanel.SetActive(false);
        if (mainMenuPanel) mainMenuPanel.SetActive(true);
    }


}
