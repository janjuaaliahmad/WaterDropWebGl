using System.Collections;
using System.Collections.Generic;
using UnityEngine;

public class SoundManager : MonoBehaviour
{
    [SerializeField] private AudioSource SoundSfxSource;
    [SerializeField] private AudioSource MusicSource;
   
    public void SoundSFxCheck(GameObject gb )
    {
        if(StaticValues.isSFxSound)
        {
            StaticValues.isSFxSound = false;
            SoundSfxSource.volume = 0f;
            gb.gameObject.SetActive(true);
        }
        else
        {
            StaticValues.isSFxSound = true;
            SoundSfxSource.volume = 0.65f;
            gb.gameObject.SetActive(false);
        }
    }
    public void MusicCheck(GameObject gb )
    {
        if (StaticValues.isMusic)
        {
            gb.gameObject.SetActive(true);
            StaticValues.isMusic = false;
            MusicSource.volume = 0f;
        }
        else
        {
            StaticValues.isMusic = true;
            gb.gameObject.SetActive(false);
            MusicSource.volume = .4f;
        }
    }
    public void DisableTimeScale()
    {
        Time.timeScale = 0f;
    }
    public void EnableTimeScale()
    {
         Time.timeScale = 1f;
    }
}
