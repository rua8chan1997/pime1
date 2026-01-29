using System.Collections.Generic;
using UnityEngine;


public class SoundPool : MonoBehaviour
{
    [SerializeField] private List<AudioSource> sources = new List<AudioSource>();

    private void OnEnable()
    {
    }

    private void OnDisable()
    {
    }

    private void OnDestroy()
    {
        for (int i = 0; i < sources.Count; i++)
        {
            sources[i].Stop();
        }
    }

    public void PlaySound(AudioClip audioClip, float volume = 1f, float pitch = 1f)
    {
    }

    public void PlayCurrentSource()
    {
    }

    AudioSource GetAvailableSource()
    {
        for (int i = 0; i < sources.Count; i++)
        {
            if (sources[i].isPlaying) continue;
            return sources[i];
        }

        var newSource = gameObject.AddComponent<AudioSource>();
        newSource.loop = false;
        newSource.playOnAwake = false;
        sources.Add(newSource);

        return newSource;
    }

    void OnSoundChanged(bool soundOn)
    {
        if (gameObject)
        {
            for (int i = 0; i < sources.Count; i++)
            {
                sources[i].volume = soundOn ? 1f : 0f;
            }
        }
    }

#if UNITY_EDITOR

    [SerializeField] private bool init = false;
    [SerializeField] private int initAmount = 0;
    [SerializeField] private bool initPlayOnAwake = false;
    [SerializeField] private bool initLoop = false;

    private void OnValidate()
    {
        if (init)
        {
            init = false;
            sources = new List<AudioSource>();
            sources.AddRange(gameObject.GetComponents<AudioSource>());
            for (int i = sources.Count; i < initAmount; i++)
            {
                sources.Add(gameObject.AddComponent<AudioSource>());
            }

            for (int i = 0; i < sources.Count; i++)
            {
                sources[i].playOnAwake = initPlayOnAwake;
                sources[i].loop = initLoop;
            }
        }
    }

#endif
}
