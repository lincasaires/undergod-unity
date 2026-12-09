using System.Collections.Generic;
using UnityEngine;


public readonly struct SoundHandle
{
    internal readonly AudioSource source;

    internal SoundHandle(AudioSource source)
    {
        this.source = source;
    }

    public bool IsValid =>
        source != null && source.isPlaying;

    public void SetPosition(Vector3 position)
    {
        if (source != null)
            source.transform.position = position;
    }

    public void Stop()
    {
        if (source != null)
            source.Stop();
    }
}
public class SoundManager : MonoBehaviour
{
    public static SoundManager Instance;

    [Header("Database")]
    [SerializeField] private SoundData[] sounds;

    [Header("Performance")]
    [SerializeField] private int maxSoundsPerFrame = 20;

    [SerializeField] private Transform listener;

    private readonly Dictionary<SoundId, SoundData> soundMap = new();

    private int soundsPlayedThisFrame;

    private float globalVolume;

    private void Awake()
    {
        Instance = this;

        if (listener == null && Camera.main != null)
            listener = Camera.main.transform;

        BuildDatabase();

        CreateAllVoices();
    }

    private void LateUpdate()
    {
        soundsPlayedThisFrame = 0;

        globalVolume =
            OldSoundManager.GetVolume(
                OldSoundManager.Volume.EffectVolume);
    }

    private void BuildDatabase()
    {
        soundMap.Clear();

        for (int i = 0; i < sounds.Length; i++)
        {
            SoundData data = sounds[i];

            if (data.pitchStep > 0f)
                data.currentPitch = data.pitchMin;
            else if (data.pitchStep < 0f)
                data.currentPitch = data.pitchMax;
            else
                data.currentPitch = data.pitchMin;

            if (!soundMap.ContainsKey(data.id))
            {
                soundMap.Add(data.id, data);
            }
            else
            {
                Debug.LogWarning(
                    $"Duplicate sound id: {data.id}");
            }
        }
    }

    private void CreateAllVoices()
    {
        foreach (SoundData data in sounds)
        {
            CreateVoices(data);
        }
    }

    private void CreateVoices(SoundData data)
    {
        data.voices = new AudioSource[data.maxVoices];

        for (int i = 0; i < data.maxVoices; i++)
        {
            GameObject go =
                new GameObject(
                    $"SFX_{data.id}_{i}");

            go.transform.SetParent(transform);

            AudioSource src =
                go.AddComponent<AudioSource>();

            src.playOnAwake = false;

            src.loop = false;

            src.clip = data.clip;

            src.rolloffMode =
                AudioRolloffMode.Linear;

            src.dopplerLevel = 0f;

            src.priority = data.priority;

            src.spatialBlend =
                data.is3D ? 1f : 0f;

            src.minDistance = 1f;

            src.maxDistance =
                data.maxDistance;

            data.voices[i] = src;
        }
    }

    public static void Play(
        SoundId id,
        Vector3 position)
    {
        if (Instance == null)
            return;

        Instance.InternalPlay(
            id,
            position);
    }


    private void InternalPlay(
        SoundId id,
        Vector3 position)
    {
        // hard limit global
        if (soundsPlayedThisFrame >= maxSoundsPerFrame)
            return;

        // database lookup
        if (!soundMap.TryGetValue(
            id,
            out SoundData data))
        {
            return;
        }

        // null safety
        if (data.clip == null)
            return;

        // cooldown individual
        if (Time.time <
            data.lastPlayTime + data.cooldown)
        {
            return;
        }

        // distance culling
        if (listener != null)
        {
            float sqrDistance =
                (listener.position - position)
                .sqrMagnitude;

            float maxDist =
                data.maxDistance;

            if (sqrDistance >
                maxDist * maxDist)
            {
                return;
            }
        }

        data.lastPlayTime = Time.time;

        soundsPlayedThisFrame++;

        // round robin
        AudioSource src =
            data.voices[data.nextVoice];

        data.nextVoice++;

        if (data.nextVoice >= data.voices.Length)
            data.nextVoice = 0;

        src.transform.position = position;

        if (data.pitchStep == 0f)
        {
            // Modo aleatório
            src.pitch = Random.Range(
                data.pitchMin,
                data.pitchMax);
        }
        else
        {
            // Modo progressivo
            src.pitch = data.currentPitch;

            data.currentPitch += data.pitchStep;

            if (data.pitchStep > 0f)
            {
                if (data.currentPitch > data.pitchMax)
                    data.currentPitch = data.pitchMin;
            }
            else
            {
                if (data.currentPitch < data.pitchMin)
                    data.currentPitch = data.pitchMax;
            }
        }

        src.volume =
            data.volume *
            globalVolume;

        // restart instantâneo
        src.Stop();

        src.Play();
    }
    public static SoundHandle SoundHandlerPlay(
    SoundId id,
    Vector3 position)
    {
        if (Instance == null)
            return default;

        return Instance.SoundHandlerInternalPlay(
            id,
            position);
    }
    private SoundHandle SoundHandlerInternalPlay(
    SoundId id,
    Vector3 position)
    {
        // hard limit global
        if (soundsPlayedThisFrame >= maxSoundsPerFrame)
            return default;

        // database lookup
        if (!soundMap.TryGetValue(
            id,
            out SoundData data))
        {
            return default;
        }

        // null safety
        if (data.clip == null)
            return default;

        // cooldown individual
        if (Time.time <
            data.lastPlayTime + data.cooldown)
        {
            return default;
        }

        // distance culling
        if (listener != null)
        {
            float sqrDistance =
                (listener.position - position)
                .sqrMagnitude;

            float maxDist =
                data.maxDistance;

            if (sqrDistance >
                maxDist * maxDist)
            {
                return default;
            }
        }

        data.lastPlayTime = Time.time;

        soundsPlayedThisFrame++;

        // round robin
        AudioSource src =
            data.voices[data.nextVoice];

        data.nextVoice++;

        if (data.nextVoice >= data.voices.Length)
            data.nextVoice = 0;

        src.transform.position = position;

        if (data.pitchStep == 0f)
        {
            // Modo aleatório
            src.pitch = Random.Range(
                data.pitchMin,
                data.pitchMax);
        }
        else
        {
            // Modo progressivo
            src.pitch = data.currentPitch;

            data.currentPitch += data.pitchStep;

            if (data.pitchStep > 0f)
            {
                if (data.currentPitch > data.pitchMax)
                    data.currentPitch = data.pitchMin;
            }
            else
            {
                if (data.currentPitch < data.pitchMin)
                    data.currentPitch = data.pitchMax;
            }
        }

        src.volume =
            data.volume *
            globalVolume;

        // restart instantâneo
        src.Stop();

        src.Play();
        return new SoundHandle(src);
    }


}

[System.Serializable]
public class SoundData
{

    [Header("Pitch Progressivo")]
    public float pitchStep = 0f;

    [HideInInspector]
    public float currentPitch;
    [Header("Identity")]
    public SoundId id;

    [Header("Audio")]
    public AudioClip clip;

    [Range(0f, 1f)]
    public float volume = 1f;

    [Range(0.1f, 3f)]
    public float pitchMin = 1f;

    [Range(0.1f, 3f)]
    public float pitchMax = 1f;

    [Header("Spatial")]
    public bool is3D = false;

    public float maxDistance = 30f;

    [Header("Performance")]
    [Range(1, 32)]
    public int maxVoices = 4;

    [Range(0, 256)]
    public int priority = 128;

    public float cooldown = 0.03f;

    [HideInInspector]
    public AudioSource[] voices;

    [HideInInspector]
    public int nextVoice;

    [HideInInspector]
    public float lastPlayTime;
}

public enum SoundId
{
    EnemyHit,
    EnemyCrit,
    EnemyDie,
    Explosion,
    PlayerShoot,
    LevelUp,
    MissileShoot,
    BulletHit,
    LightningBolt,
    LightningBolt2,
    LaserBeam,
    CrossHit,
    BossCastLightning,
    BossCastShockWave,
    BossCastMissile,
    BossCastCobweb,
    BossLaserBeam,
}