using UnityEngine;
using System;

[RequireComponent(typeof(AudioSource))]
public class PooledAudioSource : MonoBehaviour
{
    private AudioSource source;

    private bool isBusy;
    private int playbackID;

    private float baseVolume;

    private Action<PooledAudioSource, int> onFinished;

    public bool IsBusy => isBusy;

    void Awake()
    {
        source = GetComponent<AudioSource>();
    }

    void Update()
    {
        if (!isBusy || AudioListener.pause)
            return;

        if (!source.isPlaying)
        {
            FinishPlayback();
        }
    }

    public int Play(
        SoundDefinition sound,
        Vector3 position,
        Action<PooledAudioSource, int> callback)
    {
        playbackID++;

        isBusy = true;
        onFinished = callback;

        transform.position = position;

        source.clip = sound.clips[
            UnityEngine.Random.Range(0, sound.clips.Length)];

        source.loop = sound.loop;

        source.spatialBlend = sound.spatial ? 1 : 0;

        source.minDistance = sound.minDistance;
        source.maxDistance = sound.maxDistance;
        source.rolloffMode = sound.rolloff;

        baseVolume = Mathf.Clamp01(
            sound.volume +
            UnityEngine.Random.Range(
                sound.randomVolume.x,
                sound.randomVolume.y));

        source.volume = baseVolume;

        source.pitch = Mathf.Clamp(
            sound.pitch +
            UnityEngine.Random.Range(
                sound.randomPitch.x,
                sound.randomPitch.y),
            0.1f,
            3f);

        source.dopplerLevel = 0f;
        source.spatialize = false;
        source.ignoreListenerPause = false;

        source.outputAudioMixerGroup = sound.mixerGroup;

        source.Play();

        return playbackID;
    }

    public bool IsPlaying(int id)
    {
        return isBusy && playbackID == id;
    }

    public void Stop(int id)
    {
        if (!IsPlaying(id))
            return;

        source.Stop();

        FinishPlayback();
    }

    public void SetPosition(int id, Vector3 position)
    {
        if (!IsPlaying(id))
            return;

        transform.position = position;
    }

    public void SetVolume(int id, float multiplier)
    {
        if (!IsPlaying(id))
            return;

        source.volume =
            baseVolume * Mathf.Clamp01(multiplier);
    }

    public void SetPitch(int id, float pitch)
    {
        if (!IsPlaying(id))
            return;

        source.pitch = Mathf.Clamp(pitch, 0.1f, 3f);
    }

    private void FinishPlayback()
    {
        if (!isBusy)
            return;

        isBusy = false;

        source.Stop();

        var callback = onFinished;

        onFinished = null;

        callback?.Invoke(this, playbackID);
    }

    private void OnDisable()
    {
        if (isBusy)
        {
            FinishPlayback();
        }
    }
}