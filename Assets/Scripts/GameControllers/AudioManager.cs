using UnityEngine;

[RequireComponent(typeof(AudioSource))]
public class AudioManager : MonoBehaviour
{
    public static AudioManager instance;
    private AudioSource bgmSource;
    private AudioSource[] sfxSources;

    void Awake()
    {
        instance = this;
        bgmSource = GetComponent<AudioSource>();
        sfxSources = GetComponentsInChildren<AudioSource>();
    }

    public void PlaySoundEffect(AudioClip clip)
    {
        for (int i = 0; i < sfxSources.Length; i++)
        {
            if (!sfxSources[i].isPlaying)
            {
                sfxSources[i].clip = clip;
                sfxSources[i].Play();
                return;
            }
        }
        Debug.LogWarning("Not Enough Channels to Play Sound Effect!");
    }
}
