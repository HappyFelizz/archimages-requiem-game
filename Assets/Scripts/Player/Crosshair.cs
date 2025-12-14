using UnityEngine;
using UnityEngine.UI;

public class Crosshair : MonoBehaviour
{
    void Start()
    {
        // Cria o Canvas para o crosshair
        GameObject canvasObj = new GameObject("CrosshairCanvas");
        Canvas canvas = canvasObj.AddComponent<Canvas>();
        canvas.renderMode = RenderMode.ScreenSpaceOverlay;
        canvasObj.AddComponent<CanvasScaler>();
        canvasObj.AddComponent<GraphicRaycaster>();

        // Cria o ponto (dot) no centro
        GameObject dot = new GameObject("Dot");
        dot.transform.SetParent(canvasObj.transform);
        Image image = dot.AddComponent<Image>();
        image.color = Color.red;

        RectTransform rect = dot.GetComponent<RectTransform>();
        rect.anchoredPosition = Vector2.zero;
        rect.sizeDelta = new Vector2(4, 4); // Tamanho do ponto
        rect.anchorMin = rect.anchorMax = new Vector2(0.5f, 0.5f);
    }
}
