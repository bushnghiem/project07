using UnityEngine;
using UnityEngine.UI;
using TMPro;
using System;

public class ShipSelectionButton : MonoBehaviour
{
    [Header("References")]
    [SerializeField] private Button button;
    [SerializeField] private Image shipImage;
    [SerializeField] private TMP_Text shipNameText;
    [SerializeField] private GameObject lockedOverlay;

    public void Initialize(
    ShipTemplate template,
    bool unlocked,
    Action<ShipTemplate> onSelected)
    {
        shipNameText.text = template.displayName;

        shipImage.sprite = template.VisualData.shipIcon;

        lockedOverlay.SetActive(!unlocked);

        button.interactable = unlocked;

        button.onClick.RemoveAllListeners();

        Debug.Log(
            $"Initialized {template.displayName}. Unlocked: {unlocked}"
        );

        if (unlocked)
        {
            button.onClick.AddListener(() =>
            {
                Debug.Log($"BUTTON CLICKED: {template.displayName}");

                onSelected?.Invoke(template);
            });
        }
    }
}