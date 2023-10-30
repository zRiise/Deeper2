using UnityEngine;
using System;

public class AudioManager : MonoBehaviour
{
    [SerializeField] private Sound[] sounds;

    // create an audio source for each existing sound
    void Awake()
    {
        foreach(Sound s in sounds)
        {
            s.CreateAudioSource(gameObject.AddComponent<AudioSource>());
        }
    }


    void Start()
    {
        Play("Music");
    }

    // play the sound
    public void Play (string name)
    {
        Sound s = Array.Find(sounds, sound => sound.GetName() == name);
        if (s != null)
            s.PlaySound();
    }

}
