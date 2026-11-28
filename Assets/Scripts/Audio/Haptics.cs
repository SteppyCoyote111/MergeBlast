using UnityEngine;

// Short phone vibrations (Android). Handheld.Vibrate is referenced so Unity adds the VIBRATE permission.
public static class Haptics
{
#if UNITY_ANDROID && !UNITY_EDITOR
    static AndroidJavaObject _vibrator;
    static bool _failed;
#endif

    public static void Buzz(long ms)
    {
        if (!Settings.VibroOn) return;
#if UNITY_ANDROID && !UNITY_EDITOR
        if (_failed) { Handheld.Vibrate(); return; }
        try
        {
            if (_vibrator == null)
            {
                using (var player = new AndroidJavaClass("com.unity3d.player.UnityPlayer"))
                {
                    var activity = player.GetStatic<AndroidJavaObject>("currentActivity");
                    _vibrator = activity.Call<AndroidJavaObject>("getSystemService", "vibrator");
                }
            }
            _vibrator.Call("vibrate", ms);
        }
        catch { _failed = true; Handheld.Vibrate(); }
#endif
    }
}
