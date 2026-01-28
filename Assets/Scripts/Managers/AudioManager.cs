using UnityEngine;
using System.Collections.Generic;

public class AudioManager : MonoBehaviour
{
    public static AudioManager Instance;

    [Header("Music Files")]
    public AudioClip menuMusicFile;
    public AudioClip gameplayMusicFile;

    [System.Serializable]
    public struct SoundEffect
    {
        public string name;
        public AudioClip file;
    }

    [Header("List of your SFX files")]
    public List<SoundEffect> sfxList;

    public AudioSource musicSpeaker { get; private set; }
    private AudioSource sfxSpeaker;
    private Dictionary<string, AudioClip> sfxDict = new Dictionary<string, AudioClip>();

    void Awake()
    {
        // Singleton pattern
        if (Instance == null)
        {
            Instance = this;
            DontDestroyOnLoad(gameObject);
        }
        else
        {
            Destroy(gameObject);
            return;
        }

        // We create the audio sources automatically so you don't have to
        musicSpeaker = gameObject.AddComponent<AudioSource>();
        sfxSpeaker = gameObject.AddComponent<AudioSource>();

        // Fill the dictionary for fast lookup
        foreach (var sfx in sfxList)
        {
            if (sfx.file != null && !string.IsNullOrEmpty(sfx.name))
                sfxDict[sfx.name] = sfx.file;
        }

        // Start with Menu music
        PlayMenuMusic();
    }

    public void PlayMenuMusic()
    {
        if (menuMusicFile == null) return;
        musicSpeaker.clip = menuMusicFile;
        musicSpeaker.loop = true;
        musicSpeaker.Play();
    }

    public void PlayGameplayMusic()
    {
        if (gameplayMusicFile == null) return;
        musicSpeaker.clip = gameplayMusicFile;
        musicSpeaker.loop = true;
        musicSpeaker.Play();
    }

    public void PlaySFX(string sfxName)
    {
        if (sfxDict.ContainsKey(sfxName))
        {
            sfxSpeaker.PlayOneShot(sfxDict[sfxName]);
        }
    }

    public void SetMusicVolume(float vol) => musicSpeaker.volume = vol;
    public void SetSFXVolume(float vol) => sfxSpeaker.volume = vol;
    public void ToggleMusic(bool on) => musicSpeaker.mute = !on;
    
    public void ToggleSFX(bool on) => sfxSpeaker.mute = !on;
}
