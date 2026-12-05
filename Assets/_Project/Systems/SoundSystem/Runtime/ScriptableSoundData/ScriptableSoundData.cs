using UnityEngine;

[CreateAssetMenu(fileName = "ScriptableSoundsManager", menuName = "ScriptableObjects/ScriptableClipData", order = 1)]
public class ScriptableSoundData : ScriptableObject
{
    public bool loop;
    public AudioClip audioClip;
    [Range(0, 1)] public float volume;
    public bool isAmbiental;

    public void PlayAudio(AudioSource audioSource)
    {
        audioSource.loop = loop;
        audioSource.volume = volume;
        audioSource.clip = audioClip;
        audioSource.Play();
    }
    /// <summary>
    /// Los SFX (no loop) van con PlayOneShot: dos seguidos no se cortan entre si. Sin clip no suena y
    /// avisa una sola vez por SO; antes se registraba un log en cada sonido, tambien en Quest.
    /// </summary>
    public void PlayAudio(SoundEnviorementManager soundEnviorementManager)
    {
        if (audioClip == null)
        {
            WarnMissingClip();
            return;
        }
        AudioSource audioSource = soundEnviorementManager.GetAudioSource(isAmbiental);
        if (audioSource == null)
            return;
        if (!loop)
        {
            audioSource.PlayOneShot(audioClip, volume);
            return;
        }
        audioSource.loop = loop;
        audioSource.volume = volume;
        audioSource.clip = audioClip;
        audioSource.Play();
    }

    [System.NonSerialized] private bool _warnedMissingClip;

    private void WarnMissingClip()
    {
        if (_warnedMissingClip)
            return;
        _warnedMissingClip = true;
        Debug.LogWarning($"[SoundSystem] '{name}' sin clip: no suena.", this);
    }
    public void StopAudio(SoundEnviorementManager soundEnviorementManager)
    {
        soundEnviorementManager.StopAudioSource(isAmbiental);
    }
}
