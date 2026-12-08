using UnityEngine;

[CreateAssetMenu(menuName = "Visuals/Trail Data")]
public class TrailVisualData : ScriptableObject
{
    [Header("Trail")]
    public GameObject trailPrefab;

    [Header("Attachment")]
    public Vector3 localPosition;
    public Vector3 localRotation;

    [Header("Optional")]
    public float scale = 1f;

    [Header("Movement Requirements")]
    public float minimumVelocity = 0.1f;
}
