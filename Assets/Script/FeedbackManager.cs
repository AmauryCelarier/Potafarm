using UnityEngine;
using TMPro;
using LitMotion;

public class FloatingTextManager : MonoBehaviour
{
    public static FloatingTextManager Instance { get; private set; }

    [Header("Références")]
    public GameObject floatingTextPrefab;
    public GameObject canvasParent;

    [Header("Paramètres d'Animation")]
    public float riseHeight = 150f;
    public float duration = 1.0f;
    public Ease easeType = Ease.OutSine;

    private void Awake()
    {
        if (Instance == null) Instance = this; else Destroy(gameObject);

        if (canvasParent == null)
        {
            Debug.LogError("Veuillez assigner le Canvas parent dans l'Inspecteur du FloatingTextManager.");
        }
    }

    public void ShowFloatingText(Vector3 position, int amount, Color color)
    {
        if (floatingTextPrefab == null || canvasParent == null) return;

        GameObject textObject = Instantiate(floatingTextPrefab, canvasParent.transform);
        TextMeshProUGUI tmpText = textObject.GetComponent<TextMeshProUGUI>();

        if (tmpText == null)
        {
            Debug.LogError("Le Prefab de texte flottant n'a pas de composant TextMeshProUGUI.");
            Destroy(textObject);
            return;
        }

        string sign = (amount >= 0) ? "+" : "";
        tmpText.text = $"{sign}{amount}";
        tmpText.color = color;

        textObject.transform.position = position;

        RectTransform rt = textObject.GetComponent<RectTransform>();
        Vector3 startPosition = rt.anchoredPosition;
        Vector3 endPosition = startPosition + Vector3.up * riseHeight;

        LMotion.Create(startPosition, endPosition, duration)
            .WithEase(easeType)
            .Bind(v => rt.anchoredPosition = v)
            .AddTo(textObject);

        LMotion.Create(1f, 0f, 0.5f)
            .WithDelay(duration * 0.5f)
            .Bind(v => tmpText.alpha = v)
            .AddTo(textObject);

        Destroy(textObject, duration);
    }

    public void ShowFloatingText(Vector3 position, string message, Color color)
    {
        if (floatingTextPrefab == null || canvasParent == null) return;

        GameObject textObject = Instantiate(floatingTextPrefab, canvasParent.transform);
        TextMeshProUGUI tmpText = textObject.GetComponent<TextMeshProUGUI>();

        if (tmpText == null)
        {
            Debug.LogError("Le Prefab de texte flottant n'a pas de composant TextMeshProUGUI.");
            Destroy(textObject);
            return;
        }

        tmpText.text = message;
        tmpText.color = color;

        textObject.transform.position = position;

        RectTransform rt = textObject.GetComponent<RectTransform>();
        Vector3 startPosition = rt.anchoredPosition;
        Vector3 endPosition = startPosition + Vector3.up * riseHeight;

        LMotion.Create(startPosition, endPosition, duration)
            .WithEase(easeType)
            .Bind(v => rt.anchoredPosition = v)
            .AddTo(textObject);

        LMotion.Create(1f, 0f, 0.5f)
            .WithDelay(duration * 0.5f)
            .Bind(v => tmpText.alpha = v)
            .AddTo(textObject);

        Destroy(textObject, duration);
    }

    public void ShowStaticMessage(string message, Color color, float durationOverride)
    {
        if (floatingTextPrefab == null || canvasParent == null) return;

        GameObject textObject = Instantiate(floatingTextPrefab, canvasParent.transform);
        TextMeshProUGUI tmpText = textObject.GetComponent<TextMeshProUGUI>();

        if (tmpText == null)
        {
            Destroy(textObject);
            return;
        }

        tmpText.text = message;
        tmpText.color = color;
        tmpText.fontSize = 50f;

        RectTransform rt = textObject.GetComponent<RectTransform>();
        rt.anchorMin = new Vector2(0.5f, 1f);
        rt.anchorMax = new Vector2(0.5f, 1f);
        rt.pivot = new Vector2(0.5f, 1f);
        rt.anchoredPosition = new Vector2(0f, -50f);

        tmpText.alpha = 0f;

        LMotion.Create(0f, 1f, 0.2f)
            .Bind(v => tmpText.alpha = v)
            .AddTo(textObject);

        float fadeOutDuration = 0.5f;
        LMotion.Create(1f, 0f, fadeOutDuration)
            .WithDelay(durationOverride - fadeOutDuration)
            .Bind(v => tmpText.alpha = v)
            .AddTo(textObject);

        Destroy(textObject, durationOverride);
    }
}