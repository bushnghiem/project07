using UnityEngine;

public enum TrailEmissionMode
{
    VelocityBased,
    IntentionalMovement
}

[CreateAssetMenu(menuName = "Visuals/Trail Data")]
public class TrailVisualData : ScriptableObject
{
    [Header("Trail")]
    public GameObject trailPrefab;

    [Header("Behavior")]
    public TrailEmissionMode emissionMode =
        TrailEmissionMode.VelocityBased;

    [Header("Attachment")]
    public Vector3 localPosition;
    public Vector3 localRotation;

    [Header("Optional")]
    public float scale = 1f;

    [Header("Movement Requirements")]
    public float minimumVelocity = 0.1f;

    [Header("Intentional Movement")]
    public float stopDelay = 0.25f;
}
