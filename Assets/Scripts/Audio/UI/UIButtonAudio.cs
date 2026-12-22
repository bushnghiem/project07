using UnityEngine;
using UnityEngine.UI;
using UnityEngine.EventSystems;

[RequireComponent(typeof(Button))]
public class UIButtonAudio : MonoBehaviour,
    IPointerEnterHandler, IPointerClickHandler
{
    [Header("Sound Effects")]
    [SerializeField] private SoundDefinition hoverSound;
    [SerializeField] private SoundDefinition clickSound;

    private Button button;

    private void Awake()
    {
        button = GetComponent<Button>();
    }

    public void OnPointerEnter(PointerEventData eventData)
    {
        if (!button.interactable)
            return;

        AudioManager.Play(hoverSound);
    }

    public void OnPointerClick(PointerEventData eventData)
    {
        if (!button.interactable)
            return;

        if (eventData.button != PointerEventData.InputButton.Left)
            return;

        AudioManager.Play(clickSound);
    }
}
