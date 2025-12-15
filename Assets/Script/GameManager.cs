using UnityEngine;
using TMPro;
using LitMotion;
using LitMotion.Extensions;
using UnityEngine.SceneManagement;
using System.Collections.Generic;

public class ScoreManager : MonoBehaviour
{
    public static ScoreManager Instance { get; private set; }

    [Header("Référence UI")]
    public TextMeshProUGUI scoreText;
    public TextMeshProUGUI timerText;
    public GameObject gameplayUIContainer;


    [Header("Paramètres d'Animation")]
    public float scalePopMultiplier = 1.5f;
    public float baseScale = 1.0f;
    public float duration = 0.25f;

    [Header("Statistiques")]
    [SerializeField] private int currentScore = 0;

    [Header("Objectif et Chronomètre")]
    public int targetScore = 10;
    public Color winTimeColor = Color.green;

    [Header("État du Jeu")]
    [SerializeField] private float elapsedTime = 0f;
    [SerializeField] private bool gameIsRunning = true;

    [Header("Statistiques de Récolte")]
    [SerializeField] private int totalHarvested = 0;
    [SerializeField] private int carrotCount = 0;
    [SerializeField] private int cornCount = 0;
    [SerializeField] private int cauliflowerCount = 0;
    [SerializeField] private int broccoliCount = 0;
    [SerializeField] private int otherVeggieCount = 0;
    [SerializeField] private int explodedCount = 0;

    [Header("Progression et Déverrouillage")]
    public string[] unlockOrder = { "corn", "broccoli", "cauliflower" };
    public int[] unlockScores = { 2, 4, 6 };
    private List<string> unlockedVeggies = new List<string>();
    private int nextUnlockIndex = 0;

    [Header("Écran de Fin")]
    public GameObject endGameScreen;
    public TextMeshProUGUI timeStatText;
    public TextMeshProUGUI totalHarvestedText;
    public TextMeshProUGUI carrotStatText;
    public TextMeshProUGUI cornStatText;
    public TextMeshProUGUI cauliflowerStatText;
    public TextMeshProUGUI broccoliStatText;
    public TextMeshProUGUI otherStatText;
    public TextMeshProUGUI explodedStatText;

    private MotionHandle scaleMotionHandle;

    private void Awake()
    {
        if (Instance == null)
        {
            Instance = this;
        }
        else
        {
            Destroy(gameObject);
            return;
        }

        unlockedVeggies.Clear();
        unlockedVeggies.Add("carrot");

        nextUnlockIndex = 0;
        elapsedTime = 0f;
        UpdateScoreUI();
    }

    private void Update()
    {
        if (!gameIsRunning) return;

        elapsedTime += Time.deltaTime;
        UpdateTimerUI();
    }

    private void UpdateTimerUI()
    {
        if (timerText == null) return;

        string minutes = Mathf.Floor(elapsedTime / 60).ToString("00");
        string seconds = (elapsedTime % 60).ToString("00");
        string milliseconds = Mathf.Floor((elapsedTime * 100) % 100).ToString("00");

        timerText.text = $"Temps: {minutes}:{seconds}.{milliseconds}";
    }

    private void HandleGameWon()
    {
        gameIsRunning = false;
        timerText.color = winTimeColor;

        if (gameplayUIContainer != null)
        {
            gameplayUIContainer.SetActive(false);
        }

        ShowEndGameScreen();
        Time.timeScale = 0f;
    }

    public void AddScore(int amount)
    {
        if (amount <= 0 || !gameIsRunning) return;

        currentScore += amount;
        UpdateScoreUI();

        AnimateScoreTextScale();

        CheckForUnlocks();
        Debug.Log($"Score mis à jour : +{amount}. Total: {currentScore}");

        if (currentScore >= targetScore)
        {
            HandleGameWon();
        }
    }

    public void DeductScore(int amount)
    {
        if (amount <= 0) return;

        currentScore -= amount;
        if (currentScore < 0)
        {
            currentScore = 0;
        }

        UpdateScoreUI();
        AnimateScoreTextScale();

        Debug.Log($"Score mis à jour : -{amount}. Total: {currentScore}");
    }

    public int GetCurrentScore()
    {
        return currentScore;
    }

    private void UpdateScoreUI()
    {
        if (scoreText != null)
        {
            scoreText.text = $"Score: {currentScore}";
        }
    }

    private void AnimateScoreTextScale()
    {
        if (scoreText == null) return;

        if (scaleMotionHandle.IsActive())
        {
            scaleMotionHandle.Cancel();
        }

        Transform targetTransform = scoreText.transform;
        float halfDuration = duration;

        Vector3 scaleDefault = Vector3.one;
        Vector3 scaleBig = Vector3.one * scalePopMultiplier;

        Vector3 scaleBaseVector = Vector3.one * baseScale;
        Vector3 scalePopVector = scaleBaseVector * scalePopMultiplier;

        scaleMotionHandle = LMotion.Create(scaleBaseVector, scalePopVector, halfDuration)
            .WithEase(Ease.OutBack)
            .Bind(v => targetTransform.localScale = v)
            .AddTo(gameObject);

        LMotion.Create(scalePopVector, scaleBaseVector, halfDuration)
            .WithDelay(halfDuration)
            .WithEase(Ease.OutSine)
            .Bind(v => targetTransform.localScale = v)
            .AddTo(gameObject);
    }

    public void RecordHarvest(string veggieType)
    {
        if (!gameIsRunning) return;

        totalHarvested++;

        string type = veggieType.ToLower();

        if (type.Contains("carrot"))
        {
            carrotCount++;
        }
        else if (type.Contains("corn"))
        {
            cornCount++;
        }
        else if (type.Contains("cauliflower"))
        {
            cauliflowerCount++;
        }
        else if (type.Contains("broccoli"))
        {
            broccoliCount++;
        }
        else
        {
            Debug.LogWarning($"Type de légume inconnu enregistré : {veggieType}");
            otherVeggieCount++;
        }
    }

    public void RecordExplosion()
    {
        if (!gameIsRunning) return;
        explodedCount++;
    }

    private void ShowEndGameScreen()
    {
        if (endGameScreen == null)
        {
            Debug.LogError("End Game Screen n'est pas assigné dans le ScoreManager.");
            return;
        }

        endGameScreen.SetActive(true);

        string minutes = Mathf.Floor(elapsedTime / 60).ToString("00");
        string seconds = (elapsedTime % 60).ToString("00");
        string milliseconds = Mathf.Floor((elapsedTime * 100) % 100).ToString("00");

        timeStatText.text = $"Temps final : {minutes}:{seconds}.{milliseconds}";
        totalHarvestedText.text = $"Total récolté : {totalHarvested}";
        carrotStatText.text = $"- Carottes : {carrotCount}";
        cauliflowerStatText.text = $"- Chou-fleurs : {cauliflowerCount}";
        broccoliStatText.text = $"- Brocolis : {broccoliCount}";
        cornStatText.text = $"- Maïs : {cornCount}";
        otherStatText.text = $"- Autres : {otherVeggieCount}";
        explodedStatText.text = $"Légumes explosés : {explodedCount}";
    }

    public bool IsVeggieUnlocked(string veggieType)
    {
        return unlockedVeggies.Contains(veggieType.Replace("-", "").ToLower());
    }

    private void CheckForUnlocks()
    {
        while (nextUnlockIndex < unlockScores.Length && currentScore >= unlockScores[nextUnlockIndex])
        {
            string newVeggieType = unlockOrder[nextUnlockIndex];

            unlockedVeggies.Add(newVeggieType.ToLower());

            if (FloatingTextManager.Instance != null)
            {
                float longDuration = 3.5f;

                string message = $"NOUVEAU : {newVeggieType.ToUpper()} DÉBLOQUÉ !";
                Color successColor = Color.yellow;

                FloatingTextManager.Instance.ShowStaticMessage(message, successColor, longDuration);
            }

            Debug.Log($"[DÉVERROUILLAGE] Le légume '{newVeggieType}' est maintenant disponible ! (Score atteint : {unlockScores[nextUnlockIndex]})");

            nextUnlockIndex++;
        }
    }
    public int GetRequiredScoreFor(string veggieType)
    {
        string cleanedType = veggieType.Replace("-", "").ToLower();

        for (int i = 0; i < unlockOrder.Length; i++)
        {
            if (unlockOrder[i].Replace("-", "").ToLower() == cleanedType)
            {
                return unlockScores[i];
            }
        }

        if (cleanedType == "carrot") return 0;

        return targetScore;
    }
}