using UnityEngine;

public class ProjectileAudioComponent : MonoBehaviour
{
    private DamageOnCollision collision;

    private ProjectileAudioData audioData;

    private AudioHandle lifetimeHandle;

    public void Initialize(ProjectileAudioData data)
    {
        if (collision != null)
            collision.OnCollisionOccurred -= PlayCollision;

        collision = GetComponent<DamageOnCollision>();

        if (collision != null)
            collision.OnCollisionOccurred += PlayCollision;

        audioData = data;
    }

    public void PlayLaunch()
    {
        AudioManager.Play(
            audioData?.Launch,
            transform.position
        );

        StartLifetimeSound();
    }

    // ---------------------------------
    // Continuous lifetime sound
    // ---------------------------------

    private void StartLifetimeSound()
    {
        if (audioData?.LifetimeLoop == null)
            return;

        StopLifetimeSound();

        lifetimeHandle = AudioManager.Play(
            audioData.LifetimeLoop,
            transform.position
        );
    }

    public void StopLifetimeSound()
    {
        lifetimeHandle?.Stop();
        lifetimeHandle = null;
    }

    // ---------------------------------
    // Events
    // ---------------------------------

    public void PlayCollision()
    {
        AudioManager.Play(
            audioData?.Collision,
            transform.position
        );
    }

    public void PlayDeath()
    {
        StopLifetimeSound();

        AudioManager.Play(
            audioData?.Death,
            transform.position
        );
    }

    private void LateUpdate()
    {
        lifetimeHandle?.SetPosition(transform.position);
    }

    private void OnDestroy()
    {
        StopLifetimeSound();

        if (collision != null)
            collision.OnCollisionOccurred -= PlayCollision;
    }
}