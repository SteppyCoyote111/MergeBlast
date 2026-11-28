using UnityEngine;

// Short phone vibrations (Android). Handheld.Vibrate is referenced so Unity adds the VIBRATE permission.
public static class Haptics
{
#if UNITY_ANDROID && !UNITY_EDITOR
    static AndroidJavaObject _vib;
    static bool _failed;
#endif

    public static void Buzz(long ms)
    {
        if (!L.VibroOn) return;
#if UNITY_ANDROID && !UNITY_EDITOR
        if (_failed) { Handheld.Vibrate(); return; }
        try
        {
            if (_vib == null)
            {
                using (var up = new AndroidJavaClass("com.unity3d.player.UnityPlayer"))
                {
                    var act = up.GetStatic<AndroidJavaObject>("currentActivity");
                    _vib = act.Call<AndroidJavaObject>("getSystemService", "vibrator");
                }
            }
            _vib.Call("vibrate", ms);
        }
        catch { _failed = true; Handheld.Vibrate(); }
#endif
    }
}
