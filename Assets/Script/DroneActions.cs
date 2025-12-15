using UnityEngine;
using UnityEngine.InputSystem;

public class DroneActions : MonoBehaviour
{
    [Header("Références Inputs")]
    public InputActionReference plantAction;
    public InputActionReference waterAction;
    public InputActionReference harvestAction;

    [Header("Paramètres de Détection")]
    public float detectionRadius = 1.5f;
    public float heightTolerance = 5f;
    public LayerMask farmlandLayer;

    private void OnEnable()
    {
        if (plantAction != null) plantAction.action.performed += OnPlantPerformed;
        if (waterAction != null) waterAction.action.performed += OnWaterPerformed;
        if (harvestAction != null) harvestAction.action.performed += OnHarvestPerformed;
    }

    private void OnDisable()
    {
        if (plantAction != null) plantAction.action.performed -= OnPlantPerformed;
        if (waterAction != null) waterAction.action.performed -= OnWaterPerformed;
        if (harvestAction != null) harvestAction.action.performed -= OnHarvestPerformed;
    }

    private void OnPlantPerformed(InputAction.CallbackContext context)
    {
        Farmland targetFarmland = FindClosestFarmlandUnderDrone();
        if (targetFarmland != null)
        {
            targetFarmland.TryPlant();
        }
        else
        {
            Debug.Log("? Aucune parcelle de terrain détectée pour planter.");
        }
    }

    private void OnWaterPerformed(InputAction.CallbackContext context)
    {
        Farmland targetFarmland = FindClosestFarmlandUnderDrone();
        if (targetFarmland != null)
        {
            targetFarmland.TryWater();
        }
        else
        {
            Debug.Log("? Aucune parcelle de terrain détectée pour arroser.");
        }
    }

    private void OnHarvestPerformed(InputAction.CallbackContext context)
    {
        Farmland targetFarmland = FindClosestFarmlandUnderDrone();
        if (targetFarmland != null)
        {
            targetFarmland.TryHarvest();
        }
        else
        {
            Debug.Log("? Aucune parcelle de terrain détectée pour récolter.");
        }
    }

    private Farmland FindClosestFarmlandUnderDrone()
    {
        Collider[] colliders = Physics.OverlapSphere(transform.position, detectionRadius, farmlandLayer);

        Farmland closestFarmland = null;
        float minDistanceSq = float.MaxValue;

        foreach (Collider col in colliders)
        {
            Farmland farmland = col.GetComponent<Farmland>();

            if (farmland != null)
            {
                float verticalDistance = Mathf.Abs(transform.position.y - col.transform.position.y);
                if (verticalDistance > heightTolerance)
                {
                    continue;
                }

                Vector3 dronePos = transform.position;
                Vector3 farmlandPos = col.transform.position;
                Vector2 droneXZ = new Vector2(dronePos.x, dronePos.z);
                Vector2 farmlandXZ = new Vector2(farmlandPos.x, farmlandPos.z);

                float currentDistanceSq = Vector2.SqrMagnitude(droneXZ - farmlandXZ);

                if (currentDistanceSq < minDistanceSq)
                {
                    minDistanceSq = currentDistanceSq;
                    closestFarmland = farmland;
                }
            }
        }

        return closestFarmland;
    }

    private void OnDrawGizmosSelected()
    {
        Gizmos.color = Color.yellow;
        Gizmos.DrawWireSphere(transform.position, detectionRadius);
    }
}