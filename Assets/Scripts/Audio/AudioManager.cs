using UnityEngine;
using System.Collections.Generic;

public class AudioManager : MonoBehaviour
{
    public static AudioManager Instance;
    private AudioListener listener;

    [SerializeField]
    private AudioPool pool;

    Dictionary<SoundDefinition, float> cooldowns =
        new();

    Dictionary<SoundDefinition, int> instances =
        new();

    void Awake()
    {
        if (Instance != null)
        {
            Destroy(gameObject);
            return;
        }

        Instance = this;

        DontDestroyOnLoad(gameObject);

        listener = FindFirstObjectByType<AudioListener>();
    }

    public Vector3 ListenerPosition
    {
        get
        {
            if (listener == null)
                listener = FindFirstObjectByType<AudioListener>();

            return listener != null
                ? listener.transform.position
                : Vector3.zero;
        }
    }

    public static void Play(SoundDefinition sound)
    {
        if (Instance == null || sound == null)
            return;

        Instance.InternalPlay(sound, Vector3.zero);
    }

    public static AudioHandle Play(
        SoundDefinition sound,
        Vector3 position)
    {
        if (Instance == null || sound == null)
            return null;

        return Instance.InternalPlay(sound, position);
    }

    AudioHandle InternalPlay(
        SoundDefinition sound,
        Vector3 position)
    {
        if (sound == null)
            return null;

        if (sound.spatial)
            position.y = ListenerPosition.y;

        if (sound.clips == null || sound.clips.Length == 0)
            return null;

        // Cooldown
        if (cooldowns.TryGetValue(sound, out float next))
        {
            if (Time.time < next)
                return null;
        }

        // Max instances
        if (!instances.ContainsKey(sound))
            instances[sound] = 0;

        if (instances[sound] >= sound.maxInstances)
            return null;

        if (pool == null)
        {
            Debug.LogError("AudioPool missing from AudioManager");
            return null;
        }

        PooledAudioSource source = pool.GetFreeSource();

        if (source == null)
            return null;

        // Reserve instance.
        instances[sound]++;

        // Only start cooldown after successful allocation.
        cooldowns[sound] = Time.time + sound.cooldown;

        int playbackID = source.Play(
            sound,
            position,
            (finishedSource, finishedID) =>
            {
                ReleaseInstance(sound);
            });

        return new AudioHandle(source, playbackID);
    }

    public void ReleaseInstance(SoundDefinition sound)
    {
        if (!instances.ContainsKey(sound))
            return;

        instances[sound] = Mathf.Max(
            0,
            instances[sound] - 1);
    }
}