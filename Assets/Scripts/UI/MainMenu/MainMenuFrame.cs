using UnityEngine;

public class MainMenuFrame : AnimatedUI
{
    protected override void PlayOpenAnimation()
    {
        animator.SetTrigger("Open");
    }

    protected override void PlayCloseAnimation()
    {
        animator.SetTrigger("Close");
    }

    public void OnCloseAnimationFinished()
    {
        //DisableAfterClose();
        EndScreenManager.Instance.OnScreenClosed();
    }
}