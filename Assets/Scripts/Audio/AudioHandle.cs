using UnityEngine;

public class AudioHandle
{
    private PooledAudioSource source;
    private int playbackID;

    public bool IsPlaying =>
        source != null && source.IsPlaying(playbackID);

    public AudioHandle(
        PooledAudioSource source,
        int playbackID)
    {
        this.source = source;
        this.playbackID = playbackID;
    }

    public void Stop()
    {
        if (source == null)
            return;

        source.Stop(playbackID);
        source = null;
    }

    public void SetPosition(Vector3 position)
    {
        if (source == null)
            return;

        source.SetPosition(playbackID, position);
    }

    // Volume is a multiplier of the original sound volume.
    public void SetVolume(float multiplier)
    {
        if (source == null)
            return;

        source.SetVolume(playbackID, multiplier);
    }

    // Pitch is an absolute pitch value.
    public void SetPitch(float pitch)
    {
        if (source == null)
            return;

        source.SetPitch(playbackID, pitch);
    }
}