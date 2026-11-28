using UnityEngine;
using UnityEngine.UI;

public class TurnOrderEntryUI : MonoBehaviour
{
    [Header("References")]
    [SerializeField] private Image portraitImage;
    [SerializeField] private GameObject currentTurnHighlight;

    [Header("Inspection Animation")]
    [SerializeField] private float selectedOffset = -15f;
    [SerializeField] private float animationSpeed = 12f;

    private UnitInspectionController unitInspectionController;
    private Unit unit;

    private RectTransform rectTransform;

    private float targetY;
    private float originalY;

    private void Awake()
    {
        rectTransform = GetComponent<RectTransform>();
        originalY = rectTransform.anchoredPosition.y;
        targetY = originalY;
    }

    private void Update()
    {
        Vector2 position = rectTransform.anchoredPosition;

        position.y = Mathf.Lerp(
            position.y,
            targetY,
            Time.unscaledDeltaTime * animationSpeed
        );

        rectTransform.anchoredPosition = position;
    }

    public void Setup(Unit unit, bool isCurrentTurn)
    {
        this.unit = unit;

        UnitBase unitBase = unit as UnitBase;

        SetCurrent(isCurrentTurn);

        portraitImage.sprite = unitBase.Template.VisualData.shipIcon;

        unitInspectionController =
            FindFirstObjectByType<UnitInspectionController>();
    }

    public void SetCurrent(bool value)
    {
        currentTurnHighlight.SetActive(value);
    }

    public void SetInspected(bool value)
    {
        targetY = originalY + (value ? selectedOffset : 0f);
    }

    public Unit GetUnit()
    {
        return unit;
    }

    public void IconPress()
    {
        if (unitInspectionController.CanInspect)
            unitInspectionController.InspectUnit(unit);
    }
}
