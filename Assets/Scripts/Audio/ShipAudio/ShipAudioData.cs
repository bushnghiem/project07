using UnityEngine;

[CreateAssetMenu(menuName = "Ships/Audio Data")]
public class ShipAudioData : ScriptableObject
{
    [Header("Actions")]
    public SoundDefinition Move;
    public SoundDefinition Shoot;

    [Header("Combat")]
    public SoundDefinition Collision;
    public SoundDefinition Death;

    [Header("Charging")]
    public SoundDefinition MovementCharge;
    public SoundDefinition ShootingCharge;

    [Header("Continuous")]
    public SoundDefinition EngineLoop;
}