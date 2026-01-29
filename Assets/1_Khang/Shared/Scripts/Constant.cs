using System;
using Falcon;
using System.Collections;
using System.Collections.Generic;
//using I2.Loc;
using UnityEngine;


public class Setting
{
    public enum SettingType
    {
        None,
        Music,
        Sound,
        Shake,
    }

    private static bool playMusic;
    private static bool sound;
    private static bool shake;

    public static event Action<bool> OnSoundChangeEvent;

    public static bool Sound
    {
        get => sound;
        set
        {
            bool dif = sound != value;
            sound = value;
            PlayerPrefs.SetString("Sound", value == true ? "On" : "Off");
            if (dif) OnSoundChangeEvent?.Invoke(value);
        }
    }

    public static bool Shake
    {
        get => shake;
        set
        {
            shake = value;
            PlayerPrefs.SetString("Shake", value == true ? "On" : "Off");
        }
    }

    private static bool hasInit = false;

    //public static string UILanguage
    //{
    //    get => LocalizationManager.CurrentLanguageCode;
    //}


}