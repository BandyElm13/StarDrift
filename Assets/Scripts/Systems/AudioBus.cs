using System;
using System.Collections.Generic;
using UnityEngine;
using UnityEngine.SceneManagement;

/// <summary>
/// Master / Music / SFX buses. Unity cannot author a valid AudioMixer asset without the editor,
/// so every AudioSource is routed here and scaled by the three buses. One-shot effects that
/// the project did not ship are synthesized (original tones, not third-party recordings).
/// </summary>
public class AudioBus : MonoBehaviour
{
    public static float Master = 1f;
    public static float Music = 1f;
    public static float Sfx = 1f;

    public enum Bus
    {
        Music,
        Sfx
    }

    static AudioBus instance;
    static readonly Dictionary<string, AudioClip> clips = new Dictionary<string, AudioClip>();
    static AudioClip footstep;
    AudioSource musicOut;
    AudioClip rememberedClip;
    float rememberedTime;
    bool mixing;

    [RuntimeInitializeOnLoadMethod(RuntimeInitializeLoadType.AfterSceneLoad)]
    static void Boot()
    {
        Ensure();
    }

    public static AudioBus Ensure()
    {
        if (instance != null)
            return instance;
        var go = new GameObject("StarDrift Audio");
        DontDestroyOnLoad(go);
        instance = go.AddComponent<AudioBus>();
        instance.musicOut = go.AddComponent<AudioSource>();
        instance.musicOut.loop = false;
        instance.musicOut.playOnAwake = false;
        instance.musicOut.spatialBlend = 0f;
        SceneManager.sceneLoaded += instance.OnScene;
        instance.LoadFootsteps();
        return instance;
    }

    void LoadFootsteps()
    {
        var refs = Resources.Load<AudioRefs>("StarDrift/AudioRefs");
        if (refs != null)
            footstep = refs.walking;
    }

    void Update()
    {
        if (!mixing)
            ApplyAll();
        RememberMusic();
    }

    void OnScene(Scene scene, LoadSceneMode mode)
    {
        StartCoroutine(CrossfadeRoutine());
    }

    System.Collections.IEnumerator CrossfadeRoutine()
    {
        mixing = true;
        yield return null;
        AudioSource incoming = FindSceneMusic();
        if (rememberedClip != null && musicOut != null)
        {
            musicOut.clip = rememberedClip;
            musicOut.time = Mathf.Clamp(rememberedTime, 0f, Mathf.Max(0f, rememberedClip.length - 0.05f));
            musicOut.volume = Master * Music;
            musicOut.loop = true;
            if (!musicOut.isPlaying)
                musicOut.Play();
        }

        float t = 0f;
        float startIn = incoming != null ? incoming.volume : 0f;
        if (incoming != null)
        {
            var routed = incoming.GetComponent<RoutedAudio>();
            if (routed != null)
                startIn = routed.baseVolume;
            incoming.volume = 0f;
            if (!incoming.isPlaying && incoming.playOnAwake)
                incoming.Play();
        }

        while (t < 1.1f)
        {
            t += Time.unscaledDeltaTime;
            float k = Mathf.Clamp01(t / 1.1f);
            if (musicOut != null)
                musicOut.volume = (1f - k) * Master * Music;
            if (incoming != null)
            {
                var routed = incoming.GetComponent<RoutedAudio>();
                float target = routed != null ? routed.baseVolume : startIn;
                incoming.volume = Mathf.Lerp(0f, target * Master * Music, k);
            }
            yield return null;
        }

        if (musicOut != null)
            musicOut.Stop();
        mixing = false;
        ApplyAll();
    }

    void RememberMusic()
    {
        AudioSource src = FindSceneMusic();
        if (src == null || src.clip == null || src == musicOut)
            return;
        rememberedClip = src.clip;
        rememberedTime = src.time;
    }

    static AudioSource FindSceneMusic()
    {
        var sources = FindObjectsByType<AudioSource>(FindObjectsSortMode.None);
        AudioSource best = null;
        float bestLen = 8f;
        for (int i = 0; i < sources.Length; i++)
        {
            AudioSource src = sources[i];
            if (src == null || src.clip == null)
                continue;
            if (instance != null && src.gameObject == instance.gameObject)
                continue;
            if (!src.loop && src.clip.length < 8f)
                continue;
            if (src.clip.length > bestLen)
            {
                bestLen = src.clip.length;
                best = src;
            }
        }
        return best;
    }

    public static void ApplyAll()
    {
        var sources = FindObjectsByType<AudioSource>(FindObjectsSortMode.None);
        for (int i = 0; i < sources.Length; i++)
        {
            AudioSource src = sources[i];
            if (src == null)
                continue;
            var routed = src.GetComponent<RoutedAudio>();
            if (routed == null)
            {
                routed = src.gameObject.AddComponent<RoutedAudio>();
                bool music = src.loop && src.clip != null && src.clip.length > 8f;
                routed.bus = music ? Bus.Music : Bus.Sfx;
                routed.baseVolume = src.volume <= 0f ? 1f : src.volume;
            }
            float bus = routed.bus == Bus.Music ? Music : Sfx;
            src.volume = routed.baseVolume * Master * bus;
        }
    }

    public static void Play(string id, Vector3 position, float spatial = 1f, float volume = 0.8f)
    {
        Ensure();
        AudioClip clip = Clip(id);
        if (clip == null)
            return;
        var go = new GameObject("sfx-" + id);
        go.transform.position = position;
        var src = go.AddComponent<AudioSource>();
        var routed = go.AddComponent<RoutedAudio>();
        routed.bus = Bus.Sfx;
        routed.baseVolume = volume;
        src.clip = clip;
        src.spatialBlend = spatial;
        src.minDistance = 1.5f;
        src.maxDistance = 28f;
        src.rolloffMode = AudioRolloffMode.Linear;
        src.volume = volume * Master * Sfx;
        src.Play();
        Destroy(go, clip.length + 0.1f);
    }

    public static void Play2D(string id, float volume = 0.7f)
    {
        Play(id, Camera.main != null ? Camera.main.transform.position : Vector3.zero, 0f, volume);
    }

    public static void PlayFootstep(Vector3 position)
    {
        Ensure();
        if (footstep == null)
        {
            Play("step", position, 0.4f, 0.35f);
            return;
        }
        var go = new GameObject("footstep");
        go.transform.position = position;
        var src = go.AddComponent<AudioSource>();
        var routed = go.AddComponent<RoutedAudio>();
        routed.bus = Bus.Sfx;
        routed.baseVolume = 0.45f;
        src.clip = footstep;
        src.spatialBlend = 0.35f;
        src.volume = 0.45f * Master * Sfx;
        src.Play();
        Destroy(go, footstep.length + 0.05f);
    }

    public static AudioClip Clip(string id)
    {
        if (clips.TryGetValue(id, out AudioClip cached))
            return cached;
        AudioClip created = Build(id);
        if (created != null)
            clips[id] = created;
        return created;
    }

    static AudioClip Build(string id)
    {
        switch (id)
        {
            case "jump": return Tone(id, 0.16f, (t, e) => Mathf.Sin(Mathf.PI * 2f * Mathf.Lerp(280f, 620f, t / 0.16f) * t) * e);
            case "land": return Tone(id, 0.12f, (t, e) => ((Hash(t) * 2f - 1f) * 0.6f + Mathf.Sin(t * 180f)) * e * e);
            case "gravity": return Tone(id, 0.45f, (t, e) => Mathf.Sin(Mathf.PI * 2f * Mathf.Lerp(140f, 40f, t / 0.45f) * t) * e);
            case "coin": return Tone(id, 0.22f, (t, e) => Mathf.Sin(Mathf.PI * 2f * (t < 0.1f ? 880f : 1320f) * t) * e);
            case "key": return Tone(id, 0.32f, (t, e) => Mathf.Sin(Mathf.PI * 2f * (520f + Mathf.Floor(t * 12f) * 80f) * t) * e);
            case "door": return Tone(id, 0.35f, (t, e) => (Hash(t * 3f) * 2f - 1f) * e * 0.5f + Mathf.Sin(t * 220f) * e);
            case "hit": return Tone(id, 0.08f, (t, e) => (Hash(t) * 2f - 1f) * e);
            case "enemyDie": return Tone(id, 0.4f, (t, e) => Mathf.Sin(Mathf.PI * 2f * Mathf.Lerp(420f, 80f, t / 0.4f) * t) * e);
            case "hurt": return Tone(id, 0.18f, (t, e) => Mathf.Sin(Mathf.PI * 2f * 180f * t) * e * (Hash(t) > 0.4f ? 1f : 0.3f));
            case "roar": return Tone(id, 0.7f, (t, e) => Mathf.Sign(Mathf.Sin(Mathf.PI * 2f * Mathf.Lerp(90f, 40f, t) * t)) * e * 0.7f);
            case "launch": return Tone(id, 0.55f, (t, e) => (Hash(t) * 2f - 1f) * 0.4f * e + Mathf.Sin(Mathf.PI * 2f * Mathf.Lerp(200f, 900f, t) * t) * e);
            case "portal": return Tone(id, 0.4f, (t, e) => Mathf.Sin(Mathf.PI * 2f * (600f + Mathf.Sin(t * 40f) * 200f) * t) * e);
            case "ui": return Tone(id, 0.05f, (t, e) => Mathf.Sin(Mathf.PI * 2f * 1400f * t) * e);
            case "tick": return Tone(id, 0.06f, (t, e) => Mathf.Sin(Mathf.PI * 2f * 980f * t) * e);
            case "heal": return Tone(id, 0.28f, (t, e) => Mathf.Sin(Mathf.PI * 2f * (660f + t * 800f) * t) * e);
            case "heart": return Tone(id, 0.2f, (t, e) => Mathf.Sin(Mathf.PI * 2f * 55f * t) * e * e);
            case "step": return Tone(id, 0.07f, (t, e) => (Hash(t) * 2f - 1f) * e);
            case "pickup": return Tone(id, 0.2f, (t, e) => Mathf.Sin(Mathf.PI * 2f * Mathf.Lerp(500f, 1100f, t / 0.2f) * t) * e);
            default: return null;
        }
    }

    static float Hash(float t)
    {
        return Mathf.Repeat(Mathf.Sin(t * 127.1f) * 43758.54f, 1f);
    }

    static AudioClip Tone(string name, float duration, Func<float, float, float> sample)
    {
        const int rate = 22050;
        int count = Mathf.Max(1, Mathf.CeilToInt(rate * duration));
        float[] data = new float[count];
        for (int i = 0; i < count; i++)
        {
            float time = i / (float)rate;
            float env = 1f - (i / (float)count);
            data[i] = Mathf.Clamp(sample(time, env), -1f, 1f) * 0.45f;
        }
        AudioClip clip = AudioClip.Create("sd-" + name, count, 1, rate, false);
        clip.SetData(data, 0);
        return clip;
    }
}

