using UnityEngine;
using System.Collections;
using UnityEngine.InputSystem;

public class DroneController : MonoBehaviour
{
    [Header("1. Mouvement")]
    public InputActionReference MoveDirection;
    public float speed = 10.0f;
    public float rotationSpeed = 180.0f;

    [Header("2. Actions Interactives")]
    public InputActionReference plantAction;
    public InputActionReference waterAction;
    public InputActionReference harvestAction;

    [Header("3. Paramètres de Détection")]
    public float detectionRadius = 1.5f;
    public float heightTolerance = 10f;
    public LayerMask farmlandLayer;

    [Header("4. Effets Visuels (VFX)")]
    public GameObject waterSprayPrefab;
    public GameObject seedDropPrefab;

    [Header("Animation")]
    public Transform droneVisuals1;
    public Transform droneVisuals2;
    public float maxTiltAngle = 15f;
    public float tiltSpeed = 8f;

    [Header("Sons")]
    public AudioClip plantSound;
    public AudioClip waterSound;

    private Quaternion initialRotation;
    private Quaternion targetTilt = Quaternion.identity;

    const float PAUSE_DURATION = 0.5f;
    private enum ActionType { Plant, Water, Harvest }
    private bool isActionInProgress = false;

    private void Start()
    {
        if (droneVisuals1 != null)
        {
            initialRotation = droneVisuals1.localRotation;
        }
        if (droneVisuals2 != null)
        {
            initialRotation = droneVisuals2.localRotation;
        }
    }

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

    void Update()
    {
        if (PauseMenu.GameIsPaused) return;
        if (isActionInProgress) return;


        Vector2 stickDirection = MoveDirection.action.ReadValue<Vector2>();

        Vector3 moveDirection = transform.forward * stickDirection.y * speed * Time.deltaTime;
        transform.position += moveDirection;

        transform.Rotate(transform.up, stickDirection.x * rotationSpeed * Time.deltaTime);

        float tiltZ = -stickDirection.x * maxTiltAngle;
        float tiltX = stickDirection.y * maxTiltAngle;

        targetTilt = Quaternion.Euler(tiltX, 0, tiltZ);

        if (droneVisuals1 != null)
        {
            Quaternion combinedRotation = targetTilt * initialRotation;

            droneVisuals1.localRotation = Quaternion.Slerp(
                droneVisuals1.localRotation,
                combinedRotation,
                Time.deltaTime * tiltSpeed
            );
        }

        if (droneVisuals2 != null)
        {
            Quaternion combinedRotation = targetTilt * initialRotation;

            droneVisuals2.localRotation = Quaternion.Slerp(
                droneVisuals2.localRotation,
                combinedRotation,
                Time.deltaTime * tiltSpeed
            );
        }

        Farmland targetFarmland = FindClosestFarmlandUnderDrone();
        if (ReticleUI.Instance != null)
        {
            ReticleUI.Instance.UpdateReticle(targetFarmland);
        }
    }

    private void OnPlantPerformed(InputAction.CallbackContext context)
    {
        if (isActionInProgress) return;
        StartCoroutine(PerformActionAndPause(ActionType.Plant));
    }

    private void OnWaterPerformed(InputAction.CallbackContext context)
    {
        if (isActionInProgress) return;
        StartCoroutine(PerformActionAndPause(ActionType.Water));
    }

    private void OnHarvestPerformed(InputAction.CallbackContext context)
    {
        if (isActionInProgress) return;
        StartCoroutine(PerformActionAndPause(ActionType.Harvest));
    }

    void InstantiateVFX(GameObject prefab, Vector3 targetPosition, float destroyTime)
    {
        if (prefab == null) return;

        Vector3 spawnPos = targetPosition + Vector3.up * 3f;

        GameObject vfx = Instantiate(prefab, spawnPos, Quaternion.identity);

        Destroy(vfx, destroyTime);
    }

    IEnumerator PerformActionAndPause(ActionType type)
    {
        isActionInProgress = true;

        Farmland targetFarmland = FindClosestFarmlandUnderDrone();
        if (targetFarmland != null)
        {
            bool actionSuccess = false;

            switch (type)
            {
                case ActionType.Plant:
                    if (targetFarmland.CanBePlanted())
                    {
                        Debug.Log("Lancement de l'animation de chute de graine.");
                        InstantiateVFX(seedDropPrefab, targetFarmland.transform.position, 2f);
                        if (plantSound != null)
                        {
                            AudioSource.PlayClipAtPoint(plantSound, transform.position);
                        }

                        yield return new WaitForSeconds(PAUSE_DURATION);

                        targetFarmland.FinalizePlanting();
                        actionSuccess = true;
                    }
                    break;

                case ActionType.Water:
                    if (targetFarmland.TryWater())
                    {
                        InstantiateVFX(waterSprayPrefab, targetFarmland.transform.position, 1f);
                        if (waterSound != null)
                        {
                            AudioSource.PlayClipAtPoint(waterSound, transform.position);
                        }
                        actionSuccess = true;
                    }
                    break;
                case ActionType.Harvest:
                    if (targetFarmland.TryHarvest())
                    {
                        actionSuccess = true;
                    }
                    break;
            }

            if (actionSuccess && type != ActionType.Plant)
            {
                yield return new WaitForSeconds(PAUSE_DURATION);
            }
        }
        else
        {
            yield return new WaitForSeconds(0.2f);
        }

        isActionInProgress = false;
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
                if (verticalDistance > heightTolerance) continue;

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