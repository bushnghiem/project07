using UnityEngine;
using UnityEngine.EventSystems;

public class UnitInspectionController : MonoBehaviour
{
    [Header("References")]
    [SerializeField] private BattleManager battleManager;
    [SerializeField] private Camera mainCamera;

    [Header("Selection")]
    [SerializeField] private LayerMask unitLayerMask;
    [SerializeField] private float raycastDistance = 500f;

    public Unit ActiveUnit { get; private set; }
    public Unit InspectedUnit { get; private set; }

    public bool CanInspect =>
        battleManager != null &&
        battleManager.CurrentPhase == BattlePhase.WaitingForInput &&
        ActiveUnit != null &&
        ActiveUnit.IsPlayerControllable;

    private void OnEnable()
    {
        TurnEvent.OnUnitTurnStart += HandleTurnStart;
        DeathEvent.OnEntityDeath += HandleUnitDeath;
    }

    private void OnDisable()
    {
        TurnEvent.OnUnitTurnStart -= HandleTurnStart;
        DeathEvent.OnEntityDeath -= HandleUnitDeath;
    }

    private void HandleTurnStart(Unit unit)
    {
        ActiveUnit = unit;
        InspectUnit(unit);
    }

    private void Update()
    {
        // Inspection is only available while the player has control.
        if (!CanInspect)
            return;

        if (Input.GetMouseButtonDown(0))
        {
            TryInspectClickedUnit();
        }

        if (Input.GetKeyDown(KeyCode.Space))
        {
            ReturnToActiveUnit();
        }
    }

    private void TryInspectClickedUnit()
    {
        if (EventSystem.current != null &&
            EventSystem.current.IsPointerOverGameObject())
        {
            Debug.Log("Click blocked by UI");
            return;
        }

        Ray ray = mainCamera.ScreenPointToRay(Input.mousePosition);

        Debug.DrawRay(ray.origin, ray.direction * raycastDistance, Color.red, 2f);

        if (!Physics.Raycast(
            ray,
            out RaycastHit hit,
            raycastDistance,
            Physics.AllLayers,
            QueryTriggerInteraction.Collide))
        {
            Debug.Log("Raycast hit absolutely nothing.");
            return;
        }

        Debug.Log($"Hit: {hit.collider.name}");
        Debug.Log($"Layer: {LayerMask.LayerToName(hit.collider.gameObject.layer)}");
        Debug.Log($"Is Trigger: {hit.collider.isTrigger}");

        Unit unit = hit.collider.GetComponentInParent<Unit>();

        if (unit == null)
        {
            Debug.Log("Collider hit, but couldn't find Unit in parent hierarchy");
            return;
        }

        Debug.Log($"Inspecting unit: {unit.DisplayName}");

        if (unit.isDead)
            return;

        InspectUnit(unit);
    }

    public void InspectUnit(Unit unit)
    {
        if (unit == null || unit.isDead)
            return;

        InspectedUnit = unit;

        UnitInspectionEvent.OnUnitInspected?.Invoke(unit);
    }

    public void ReturnToActiveUnit()
    {
        if (ActiveUnit == null || ActiveUnit.isDead)
            return;

        InspectUnit(ActiveUnit);
    }

    private void HandleUnitDeath(Entity entity)
    {
        if (entity != InspectedUnit)
            return;

        ReturnToActiveUnit();
    }
}