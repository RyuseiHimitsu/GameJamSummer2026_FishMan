using System;
using UnityEngine;

public class AudioManager : MonoBehaviour
{
    [Header("Listeners")]
    public AudioSource BackgroundSource;
    public AudioSource UISource;
    public AudioSource SoundSource;
    
    [Header("Clips")]
    public AudioClip ButtonSound;
    public AudioClip HitSoundPlayer;
    public AudioClip HitSoundEnemy;
    public AudioClip DeathSound;
    public AudioClip StateChangeSound;
    
    public static AudioManager instance;

    void Awake()
    {
        instance = this;
    }

    void Start()
    {
        BackgroundSource.loop = true;
        BackgroundSource.Play();
    }

    public void ButtonSoundPlay()
    {
        UISource.PlayOneShot(ButtonSound);
    }

    public void PlayerHitSoundPlay()
    {
        SoundSource.PlayOneShot(HitSoundPlayer);
    }

    public void EnemyHitSoundPlay()
    {
        SoundSource.PlayOneShot(HitSoundEnemy);
    }

    public void DeathSoundPlay()
    {
        SoundSource.PlayOneShot(DeathSound);
    }

    public void StateChangePlay()
    {
        UISource.PlayOneShot(StateChangeSound);
    }
}
