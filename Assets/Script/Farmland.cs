using UnityEngine;

public class Farmland : MonoBehaviour
{
    public enum LandState { Dry, Tilled }

    [Header("Références")]
    public GameObject currentPlant;
    public GameObject dryLandAsset;
    public GameObject tilledLandAsset;

    [Header("Assets et Préfabs")]
    public GameObject seedPrefab;

    [Header("État de la Parcelle")]
    public LandState state = LandState.Dry;


    private readonly Color successColor = Color.green;

    private void Awake()
    {
        if (dryLandAsset == null || tilledLandAsset == null)
        {
            Debug.LogError("Veuillez assigner les assets 3D (Dry et Tilled) au script Farmland !");
            enabled = false;
            return;
        }

        UpdateLandVisual();
    }

    public bool TryWater()
    {
        if (state == LandState.Dry)
        {
            state = LandState.Tilled;
            UpdateLandVisual();
            Debug.Log($"Parcelle {gameObject.name} arrosée !");
            return true;
        }
        else if (currentPlant != null)
        {
            Debug.Log("Sol déjà béché et plante déjà présente.");
            return true;
        }
        else
        {
            Debug.Log("Sol déjà béché (Tilled).");
            return false;
        }
    }

    public bool CanBePlanted()
    {
        if (state == LandState.Dry)
        {
            Debug.Log("Impossible de planter, le sol est SEC ! Arrosez d'abord.");
            return false;
        }
        if (currentPlant != null)
        {
            Debug.Log("Une plante est déjà présente sur cette parcelle !");
            return false;
        }
        return true;
    }

    public bool TryPlant()
    {
        return CanBePlanted();
    }

    public void FinalizePlanting()
    {
        string requiredType = GetAssignedVeggieType();

        if (ScoreManager.Instance != null && !ScoreManager.Instance.IsVeggieUnlocked(requiredType))
        {
            if (FloatingTextManager.Instance != null)
            {
                int requiredScore = ScoreManager.Instance.GetRequiredScoreFor(requiredType);

                string message = $"BLOQUÉ. {requiredType} déverrouillé à {requiredScore} points.";
                Color errorColor = Color.red;
                float longDuration = 3.0f;

                FloatingTextManager.Instance.ShowStaticMessage(message, errorColor, longDuration);
            }

            Debug.Log($"Plantation de {requiredType} impossible. Vous devez atteindre le score requis.");
            return;
        }


        if (!CanBePlanted())
        {
            Debug.LogError("Erreur de synchronisation : tentative de planter alors que ce n'est plus possible.");
            return;
        }

        Vector3 spawnPos = transform.position + Vector3.up * 1f;
        currentPlant = Instantiate(seedPrefab, spawnPos, Quaternion.identity, this.transform);

        Debug.Log($"Graine {requiredType} installée sur la parcelle.");
    }

    public bool TryHarvest()
    {
        if (currentPlant != null)
        {
            PlantGrowth plantGrowth = currentPlant.GetComponent<PlantGrowth>();
            if (plantGrowth != null && plantGrowth.IsRipeAndHarvestable())
            {
                if (ScoreManager.Instance != null)
                {
                    ScoreManager.Instance.RecordHarvest(plantGrowth.GetVegetableType());
                    int pointsGained = plantGrowth.GetHarvestValue();
                    ScoreManager.Instance.AddScore(pointsGained);

                    if (FloatingTextManager.Instance != null)
                    {
                        Vector3 screenPos = Camera.main.WorldToScreenPoint(transform.position + Vector3.up * 2f);
                        FloatingTextManager.Instance.ShowFloatingText(screenPos, pointsGained, successColor);
                    }
                }
                Debug.Log($"Récolte réussie sur {gameObject.name} !");
                Destroy(currentPlant);
                currentPlant = null;

                state = LandState.Dry;
                UpdateLandVisual();

                return true;
            }
            else
            {
                Debug.Log("La plante n'est pas encore mûre ou est en graine.");
                return false;
            }
        }
        else
        {
            Debug.Log("Rien à récolter sur cette parcelle.");
            return false;
        }
    }

    private void UpdateLandVisual()
    {
        switch (state)
        {
            case LandState.Dry:
                dryLandAsset.SetActive(true);
                tilledLandAsset.SetActive(false);
                break;
            case LandState.Tilled:
                tilledLandAsset.SetActive(true);
                dryLandAsset.SetActive(false);
                break;
        }
    }

    public void OnPlantExploded()
    {
        Debug.LogWarning($"Plante explosée sur {gameObject.name} !");
        currentPlant = null;
        state = LandState.Dry;
        UpdateLandVisual();
    }

    private string GetAssignedVeggieType()
    {
        if (seedPrefab == null) return string.Empty;

        PlantGrowth pg = seedPrefab.GetComponent<PlantGrowth>();
        if (pg == null) return string.Empty;

        return pg.vegetableType;
    }
}