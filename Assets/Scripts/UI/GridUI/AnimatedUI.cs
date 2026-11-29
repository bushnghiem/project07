using UnityEngine;

public abstract class AnimatedUI : MonoBehaviour
{
    [SerializeField] protected Animator animator;

    public bool IsOpen { get; private set; }

    public virtual void Open()
    {
        gameObject.SetActive(true);
        IsOpen = true;

        PlayOpenAnimation();
    }

    public virtual void Close()
    {
        if (!IsOpen)
            return;

        IsOpen = false;
        PlayCloseAnimation();
    }

    public void DisableAfterClose()
    {
        gameObject.SetActive(false);
    }

    protected abstract void PlayOpenAnimation();
    protected abstract void PlayCloseAnimation();
}