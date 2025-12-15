using UnityEngine;

[CreateAssetMenu(fileName = "New Plant Data", menuName = "Garden Drone/Plant Data")]
public class PlantData : ScriptableObject
{
    [Header("Nom et Valeur")]
    public string plantName = "Plant";
    public int harvestValue = 1;

    [Header("Modèles de Croissance")]
    public GameObject seedModelPrefab;
    public GameObject youngModelPrefab;
    public GameObject ripeModelPrefab;

    [Header("Temps de Croissance (en secondes)")]
    public float timeToYoung = 10f;
    public float timeToRipe = 15f;
    public float timeToExplode = 10f;
}