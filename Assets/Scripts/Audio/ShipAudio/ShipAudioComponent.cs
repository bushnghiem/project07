using UnityEngine;

public class ShipAudioComponent : MonoBehaviour
{
    private UnitBase unit;
    private DamageOnCollision collision;

    private ShipAudioData audioData;

    private AudioHandle chargeHandle;
    private AudioHandle engineHandle;

    private void Awake()
    {
        collision = GetComponent<DamageOnCollision>();

        unit = GetComponent<UnitBase>();

        if (collision != null)
            collision.OnCollisionOccurred += PlayCollision;
    }

    public void SetUp()
    {
        if (unit == null)
            unit = GetComponent<UnitBase>();

        if (unit != null)
            audioData = unit.Template.AudioData;
    }

    // ---------------------------------
    // One-shot sounds
    // ---------------------------------

    public void PlayMove()
    {
        AudioManager.Play(audioData?.Move, transform.position);
    }

    public void PlayShoot()
    {
        AudioManager.Play(audioData?.Shoot, transform.position);
    }

    public void PlayCollision()
    {
        AudioManager.Play(audioData?.Collision, transform.position);
    }

    public void PlayDeath()
    {
        EndCharge();
        StopEngine();

        AudioManager.Play(audioData?.Death, transform.position);
    }

    // ---------------------------------
    // Charging
    // ---------------------------------

    public void BeginCharge(ActionType actionType)
    {
        Debug.Log("Begin Charge");
        EndCharge();

        if (audioData == null)
            return;

        SoundDefinition sound = actionType switch
        {
            ActionType.Move => audioData.MovementCharge,
            ActionType.Shoot => audioData.ShootingCharge,
            _ => null
        };

        if (sound == null)
            return;

        chargeHandle = AudioManager.Play(
            sound,
            transform.position
        );

        chargeHandle?.SetVolume(0.1f);
        chargeHandle?.SetPitch(0.8f);
    }

    public void UpdateCharge(float power)
    {
        Debug.Log("Update Charge");
        if (chargeHandle == null)
            return;

        power = Mathf.Clamp01(power);

        float volume = Mathf.Lerp(0.1f, 1f, power);

        float pitch = Mathf.Lerp(0.8f, 1.5f, power);

        chargeHandle.SetVolume(volume);
        chargeHandle.SetPitch(pitch);
    }

    public void EndCharge()
    {
        Debug.Log("End Charge");
        chargeHandle?.Stop();
        chargeHandle = null;
    }

    // ---------------------------------
    // Continuous engine sound
    // ---------------------------------

    public void StartEngine()
    {
        if (audioData?.EngineLoop == null)
            return;

        if (engineHandle != null && engineHandle.IsPlaying)
            return;

        engineHandle = AudioManager.Play(
            audioData.EngineLoop,
            transform.position
        );
    }

    public void StopEngine()
    {
        engineHandle?.Stop();
        engineHandle = null;
    }

    private void LateUpdate()
    {
        chargeHandle?.SetPosition(transform.position);
        engineHandle?.SetPosition(transform.position);
    }

    private void OnDestroy()
    {
        EndCharge();
        StopEngine();

        if (collision != null)
            collision.OnCollisionOccurred -= PlayCollision;
    }
}