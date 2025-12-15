using UnityEngine;
using UnityEngine.UI;
using TMPro;

public class ReticleUI : MonoBehaviour
{
    public static ReticleUI Instance { get; private set; }

    [Header("1. Références UI")]
    public Image actionIcon;
    public TextMeshProUGUI promptText;

    [System.Serializable]
    public struct ActionContext
    {
        public string actionName;
        public string keyName;
        public Sprite iconSprite;
    }


    [Header("2. Configurations d'Actions")]
    public ActionContext waterAction;
    public ActionContext plantAction;
    public ActionContext harvestAction;

    private void Awake()
    {
        if (Instance == null) Instance = this; else Destroy(gameObject);

        gameObject.SetActive(false);

        if (actionIcon == null || promptText == null)
        {
            Debug.LogError("ReticleUI : Les références UI (Icone ou Texte) sont manquantes ! Veuillez glisser les enfants UI dans l'Inspecteur.");
            enabled = false;
        }
    }

    public void UpdateReticle(Farmland targetFarmland)
    {
        if (targetFarmland == null)
        {
            gameObject.SetActive(false);
            return;
        }

        ActionContext? action = GetBestAction(targetFarmland);

        if (action.HasValue)
        {
            gameObject.SetActive(true);

            actionIcon.sprite = action.Value.iconSprite;
            actionIcon.color = Color.white;
            promptText.text = $"Appuyer sur {action.Value.keyName} pour {action.Value.actionName}";
        }
        else
        {
            gameObject.SetActive(false);
        }
    }

    private ActionContext? GetBestAction(Farmland farmland)
    {
        if (farmland.currentPlant != null)
        {
            PlantGrowth pg = farmland.currentPlant.GetComponent<PlantGrowth>();
            if (pg != null && pg.IsRipeAndHarvestable())
            {
                return harvestAction;
            }
            return null;
        }

        if (farmland.currentPlant == null && farmland.state == Farmland.LandState.Tilled)
        {
            return plantAction;
        }

        if (farmland.state == Farmland.LandState.Dry)
        {
            return waterAction;
        }

        return null;
    }
}