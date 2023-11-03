using UnityEngine;
using System;
using UnityEngine.Audio;

[Serializable]
public class Sound
{
    [SerializeField] private string name;
    [SerializeField] private AudioClip clip;
    [SerializeField] private AudioMixerGroup mixer;
    [SerializeField] private bool loop;
    
    [SerializeField] [Range(0f, 1f)] private float volume;
    [SerializeField] [Range(0.1f, 3f)] private float pitch;

    private AudioSource source;
    
    // create an audio source in the scene for the specific sound
    public void CreateAudioSource(AudioSource audioSource) 
    {
        source = audioSource;
        source.clip = clip;
        source.volume = volume;
        source.pitch = pitch;
        source.loop = loop;
        source.outputAudioMixerGroup = mixer;
    }

    // play this sound on the audio source in the scene
    public void PlaySound()
    {
        source.Play();
    }

    public string GetName()
    {
        return name;
    }
}
