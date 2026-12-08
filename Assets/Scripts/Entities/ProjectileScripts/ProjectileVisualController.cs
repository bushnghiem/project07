using UnityEngine;

public class ProjectileVisualController : MonoBehaviour
{
    [SerializeField] private Transform visualRoot;

    private GameObject currentVisual;

    [SerializeField] private MovementTrailController trailController;

    public void ApplyVisuals(ProjectileVisualData visualData)
    {
        if (visualData == null)
            return;

        if (currentVisual != null)
            Destroy(currentVisual);

        currentVisual = Instantiate(
            visualData.visualPrefab,
            visualRoot
        );

        currentVisual.transform.localPosition = Vector3.zero;
        currentVisual.transform.localRotation = Quaternion.identity;

        currentVisual.transform.localScale =
            Vector3.one * visualData.visualScale;

        if (visualData.overrideMaterial != null)
        {
            foreach (var renderer in currentVisual.GetComponentsInChildren<Renderer>())
            {
                renderer.material =
                    visualData.overrideMaterial;
            }
        }

        Rigidbody rb = GetComponent<Rigidbody>();

        trailController?.Initialize(
            visualData.movementTrail,
            rb
        );
    }

    public void HideVisuals()
    {
        if (currentVisual != null)
            currentVisual.SetActive(false);
    }
}