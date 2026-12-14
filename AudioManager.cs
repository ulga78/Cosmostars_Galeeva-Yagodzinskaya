using UnityEngine;

[RequireComponent(typeof(AudioSource))]
public class AudioManager : MonoBehaviour
{
    public AudioSource audioSource;
    public bool soundEnabled = true;
    [Range(0f, 1f)] public float volume = 0.16f;

    private AudioClip pickupClip;
    private AudioClip hitClip;

    private void Awake()
    {
        if (audioSource == null)
            audioSource = GetComponent<AudioSource>();

        pickupClip = CreateTone("Pickup", 720f, 0.11f, 0.18f);
        hitClip = CreateTone("Deadline", 115f, 0.24f, 0.35f);
    }

    public void PlayPickup()
    {
        Play(pickupClip);
    }

    public void PlayHit()
    {
        Play(hitClip);
    }

    private void Play(AudioClip clip)
    {
        if (soundEnabled && audioSource != null && clip != null)
            audioSource.PlayOneShot(clip, volume);
    }

    private static AudioClip CreateTone(string clipName, float frequency, float duration, float amplitude)
    {
        const int sampleRate = 22050;
        int sampleCount = Mathf.CeilToInt(sampleRate * duration);
        float[] samples = new float[sampleCount];
        for (int i = 0; i < sampleCount; i++)
        {
            float progress = (float)i / sampleCount;
            float envelope = Mathf.Sin(Mathf.PI * progress);
            float sweep = clipName == "Pickup" ? frequency * (1f + progress * 0.45f) : frequency * (1f - progress * 0.35f);
            samples[i] = Mathf.Sin(2f * Mathf.PI * sweep * i / sampleRate) * envelope * amplitude;
        }

        AudioClip clip = AudioClip.Create(clipName, sampleCount, 1, sampleRate, false);
        clip.SetData(samples, 0);
        return clip;
    }
}
