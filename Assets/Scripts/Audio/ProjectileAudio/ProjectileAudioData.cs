using UnityEngine;

[CreateAssetMenu(menuName = "Projectiles/Audio Data")]
public class ProjectileAudioData : ScriptableObject
{
    [Header("Events")]
    public SoundDefinition Launch;
    public SoundDefinition Collision;
    public SoundDefinition Death;

    [Header("Continuous")]
    public SoundDefinition LifetimeLoop;
}