using System.Collections;
using System.Collections.Generic;
using UnityEngine;

public class SoundManager : MonoBehaviour
{
    [SerializeField] private AudioSource SoundSfxSource;
    [SerializeField] private AudioSource MusicSource;
   
    public void SoundSFxCheck(GameObject gb )
    {
        if(gb.activeSelf && gb.activeInHierarchy &&  SoundSfxSource.volume==0)
        {
            SoundSfxSource.volume = 0.65f;
            gb.gameObject.SetActive(false);
        }
        else
        {
            SoundSfxSource.volume = 0f;
            gb.gameObject.SetActive(true);
        }
    }
    public void MusicCheck(GameObject gb )
    {
        if (gb.activeSelf && gb.activeInHierarchy && MusicSource.volume == 0)
        {
            gb.gameObject.SetActive(false);
            MusicSource.volume = .4f;

        }
        else
        {
            gb.gameObject.SetActive(true);
            MusicSource.volume = 0f;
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
