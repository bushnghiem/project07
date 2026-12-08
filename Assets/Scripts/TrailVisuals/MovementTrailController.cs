
using UnityEngine;

public class MovementTrailController : MonoBehaviour
{
    [SerializeField] private Transform trailRoot;

    private GameObject currentTrail;
    private TrailVisualData currentData;

    private Rigidbody rb;

    private ParticleSystem[] particleSystems;

    private bool wasMoving;

    public void Initialize(
        TrailVisualData data,
        Rigidbody rigidbody)
    {
        currentData = data;
        rb = rigidbody;

        if (data == null || data.trailPrefab == null)
            return;

        if (currentTrail != null)
            Destroy(currentTrail);

        currentTrail = Instantiate(
            data.trailPrefab,
            trailRoot != null ? trailRoot : transform
        );

        currentTrail.transform.localPosition =
            data.localPosition;

        currentTrail.transform.localRotation =
            Quaternion.Euler(data.localRotation);

        currentTrail.transform.localScale =
            Vector3.one * data.scale;

        particleSystems =
            currentTrail.GetComponentsInChildren<ParticleSystem>(true);

        wasMoving = false;
    }

    private void Update()
    {
        if (currentTrail == null ||
            rb == null ||
            currentData == null)
            return;

        bool moving =
            rb.linearVelocity.magnitude >=
            currentData.minimumVelocity;

        if (moving == wasMoving)
            return;

        wasMoving = moving;

        if (moving)
            StartEmission();
        else
            StopEmission();
    }

    private void StartEmission()
    {
        if (particleSystems == null)
            return;

        foreach (var ps in particleSystems)
        {
            if (ps == null)
                continue;

            ps.Play();
        }
    }

    private void StopEmission()
    {
        if (particleSystems == null)
            return;

        foreach (var ps in particleSystems)
        {
            if (ps == null)
                continue;

            ps.Stop(
                true,
                ParticleSystemStopBehavior.StopEmitting
            );
        }
    }

    public void DestroyTrail()
    {
        if (currentTrail != null)
        {
            Destroy(currentTrail);
            currentTrail = null;
        }
    }
}
