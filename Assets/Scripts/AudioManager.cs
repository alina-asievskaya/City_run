using System;
using UnityEngine;
using UnityEngine.Rendering;
using UnityEngine.UI;

public class AudioManager : MonoBehaviour
{
    private Sprite audioOn;
    private Sprite audioOff;
    //public GameObject buttonAudio;

    public Slider slider;

    public AudioClip clip;
    public AudioSource audio;



    private void Start()
    {
        PlaySound();
        
        Save();
        Load();

    }

    private void Update()
    {
        audio.volume = slider.value;
    }

    public void OnOffAudio()
    {
        if (AudioListener.volume == 1)
        {
            AudioListener.volume = 0;
            //buttonAudio.GetComponent<Image>().sprite = audioOff;
        }
        else
        {
            AudioListener.volume = 1;
            //buttonAudio.GetComponent<Image>().sprite = audioOn;
        }
    }

    public void PlaySound()
    {
        if (clip != null && audio != null)
        {
            audio.clip = clip; // Убедитесь, что клип установлен
            audio.Play(); // Воспроизводим звук
        }
        else
        {
            Debug.LogError("AudioClip or AudioSource is not assigned.");
        }
    }

    public void Load()
    {
        audio.volume = PlayerPrefs.GetFloat("volume", audio.volume);
    }

    public void Save()
    {
        audio.volume = PlayerPrefs.GetFloat("volume", audio.volume);
    }
}