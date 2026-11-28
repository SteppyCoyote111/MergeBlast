using System;
using UnityEngine;

// Player settings persisted in PlayerPrefs. Raises Changed after every edit.
public static class Settings
{
    public static bool Russian { get; private set; } = true;
    public static bool MusicOn { get; private set; } = true;
    public static bool SoundOn { get; private set; } = true;
    public static bool VibroOn { get; private set; } = true;

    public static event Action Changed;

    public static void Load()
    {
        Changed = null;
        Russian = PlayerPrefs.GetInt("lang", 0) == 0; // Russian by default
        MusicOn = PlayerPrefs.GetInt("music", 1) == 1;
        SoundOn = PlayerPrefs.GetInt("sound", 1) == 1;
        VibroOn = PlayerPrefs.GetInt("vibro", 1) == 1;
    }

    public static void SetLanguage(bool russian) { Russian = russian; Save(); }
    public static void SetMusic(bool on) { MusicOn = on; Save(); }
    public static void SetSound(bool on) { SoundOn = on; Save(); }
    public static void SetVibro(bool on) { VibroOn = on; Save(); }

    static void Save()
    {
        PlayerPrefs.SetInt("lang", Russian ? 0 : 1);
        PlayerPrefs.SetInt("music", MusicOn ? 1 : 0);
        PlayerPrefs.SetInt("sound", SoundOn ? 1 : 0);
        PlayerPrefs.SetInt("vibro", VibroOn ? 1 : 0);
        PlayerPrefs.Save();
        Changed?.Invoke();
    }
}
