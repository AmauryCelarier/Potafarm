using UnityEngine;
using System.Collections;

public class PlantGrowth : MonoBehaviour
{
    public enum GrowthStage { Seed, Young, Ripe, Overripe }

    [Header("Références")]
    public GameObject seedModel;
    public GameObject youngModel;
    public GameObject ripeModel;
    public GameObject explosionVFXPrefab;

    [Header("Paramètres de Croissance")]
    public float timeToYoung = 10f;
    public float timeToRipe = 15f;
    public float timeToExplode = 10f;
    public string vegetableType = "Carrot";
    public int penaltyValue = 2;
    public int harvestValue = 1;


    [Header("État Actuel")]
    public GrowthStage currentStage = GrowthStage.Seed;

    [Header("Sons")]
    public AudioClip explodeSound;

    private Coroutine growthCoroutine;
    private Farmland parentFarmland;


    private void Start()
    {
        parentFarmland = GetComponentInParent<Farmland>();
        if (parentFarmland == null)
        {
            Debug.LogError("PlantGrowth doit être enfant d'un objet Farmland !");
            Destroy(gameObject);
            return;
        }

        StartGrowthCycle();
    }

    private void StartGrowthCycle()
    {
        SetStage(GrowthStage.Seed);

        if (growthCoroutine != null) StopCoroutine(growthCoroutine);
        growthCoroutine = StartCoroutine(GrowthCycleCoroutine());
    }

    IEnumerator GrowthCycleCoroutine()
    {
        yield return new WaitForSeconds(timeToYoung);
        SetStage(GrowthStage.Young);

        yield return new WaitForSeconds(timeToRipe);
        SetStage(GrowthStage.Ripe);

        yield return new WaitForSeconds(timeToExplode);
        SetStage(GrowthStage.Overripe);

        ExplodePlant();
    }

    private void SetStage(GrowthStage newStage)
    {
        currentStage = newStage;

        seedModel.SetActive(false);
        youngModel.SetActive(false);
        ripeModel.SetActive(false);

        switch (currentStage)
        {
            case GrowthStage.Seed:
                seedModel.SetActive(true);
                break;
            case GrowthStage.Young:
                youngModel.SetActive(true);
                break;
            case GrowthStage.Ripe:
                ripeModel.SetActive(true);
                break;
            case GrowthStage.Overripe:
                break;
        }
    }

    private void ExplodePlant()
    {
        if (ScoreManager.Instance != null)
        {
            ScoreManager.Instance.DeductScore(penaltyValue);
            ScoreManager.Instance.RecordExplosion();

            if (FloatingTextManager.Instance != null)
            {
                Color penaltyColor = Color.red;
                Vector3 screenPos = Camera.main.WorldToScreenPoint(transform.position + Vector3.up * 2f);

                FloatingTextManager.Instance.ShowFloatingText(screenPos, penaltyValue, penaltyColor);
            }
        }

        if (explosionVFXPrefab != null)
        {
            Instantiate(explosionVFXPrefab, transform.position, Quaternion.identity);
        }

        if (parentFarmland != null)
        {
            parentFarmland.OnPlantExploded();
        }

        if (explodeSound != null)
        {
            AudioSource.PlayClipAtPoint(explodeSound, transform.position, 5.0f);
        }

        Destroy(gameObject);
    }

    public bool IsRipeAndHarvestable()
    {
        return currentStage == GrowthStage.Ripe;
    }

    public int GetHarvestValue()
    {
        return harvestValue;
    }

    public string GetVegetableType()
    {
        return vegetableType;
    }
}