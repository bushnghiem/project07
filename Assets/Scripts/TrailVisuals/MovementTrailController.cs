using UnityEngine;

public class MovementTrailController : MonoBehaviour
{
    [SerializeField] private Transform trailRoot;

    private GameObject currentTrail;
    private TrailVisualData currentData;

    private Rigidbody rb;
    private ParticleSystem[] particleSystems;

    private bool intentionalMovement;
    private bool wasEmitting;

    private float stoppedTimer;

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

        intentionalMovement = false;
        wasEmitting = false;
        stoppedTimer = 0f;
    }

    public void BeginMovement()
    {
        if (currentData == null ||
            currentData.emissionMode !=
            TrailEmissionMode.IntentionalMovement)
            return;

        intentionalMovement = true;
        stoppedTimer = 0f;
    }

    public void EndMovement()
    {
        intentionalMovement = false;
        stoppedTimer = 0f;

        SetEmission(false);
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

        switch (currentData.emissionMode)
        {
            case TrailEmissionMode.VelocityBased:

                SetEmission(moving);

                break;

            case TrailEmissionMode.IntentionalMovement:

                if (!intentionalMovement)
                    return;

                if (moving)
                {
                    stoppedTimer = 0f;
                    SetEmission(true);
                }
                else
                {
                    stoppedTimer += Time.deltaTime;

                    if (stoppedTimer >= currentData.stopDelay)
                        EndMovement();
                }

                break;
        }
    }

    private void SetEmission(bool active)
    {
        if (wasEmitting == active)
            return;

        wasEmitting = active;

        if (particleSystems == null)
            return;

        foreach (var ps in particleSystems)
        {
            if (ps == null)
                continue;

            if (active)
                ps.Play();
            else
                ps.Stop(
                    true,
                    ParticleSystemStopBehavior.StopEmitting
                );
        }
    }

    public void DestroyTrail()
    {
        EndMovement();

        if (currentTrail != null)
        {
            Destroy(currentTrail);
            currentTrail = null;
        }
    }
}
