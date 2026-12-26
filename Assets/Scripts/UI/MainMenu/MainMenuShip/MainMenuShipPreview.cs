using UnityEngine;

public class MainMenuShipPreview : MonoBehaviour
{
    [Header("Preview")]
    [SerializeField] private Transform shipModelContainer;

    [Header("Initial Ship")]
    [SerializeField] private GameObject initialShipModel;

    private GameObject currentShip;

    public void ShowShip(ShipTemplate ship)
    {
        Debug.Log("Show Ship");
        if (ship == null || ship.VisualData == null)
            return;

        GameObject prefab = ship.VisualData.visualPrefab;

        if (prefab == null)
        {
            Debug.LogWarning(
                $"No visual prefab assigned to {ship.displayName}"
            );
            return;
        }

        // Remove the original manually placed ship.
        if (initialShipModel != null)
        {
            Destroy(initialShipModel);
            initialShipModel = null;
        }

        // Remove the previously selected ship.
        if (currentShip != null)
        {
            Destroy(currentShip);
        }

        // Instantiate the selected ship.
        currentShip = Instantiate(
            prefab,
            shipModelContainer
        );

        currentShip.transform.localPosition = Vector3.zero;
        currentShip.transform.localRotation = Quaternion.identity;

        currentShip.transform.localScale =
            Vector3.one * ship.VisualData.visualScale;

        // Disable colliders for the menu preview.
        foreach (Collider col in
            currentShip.GetComponentsInChildren<Collider>(true))
        {
            col.enabled = false;
        }

        foreach (Collider2D col in
            currentShip.GetComponentsInChildren<Collider2D>(true))
        {
            col.enabled = false;
        }
    }
}
