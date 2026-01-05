using System.Collections;
using System.Collections.Generic;
using UnityEngine;

public class AudioManager : MonoBehaviour
{
    AudioSource music;
    public AudioClip titleMusic;
    public AudioClip bgm;
    // Start is called before the first frame update
    void Awake()
    {
        music = GetComponent<AudioSource>();
    }


    public void PlayTitle()
    {
        music.clip = titleMusic;
        music.loop = true;
        music.Play();
    }
    public void Playbgm()
    {
        music.clip = bgm;
        music.loop = true;
        music.Play();
    }
    public void StopAudio()
    {
        music.Stop();
    }
}
