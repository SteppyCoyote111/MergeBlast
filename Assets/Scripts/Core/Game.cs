using UnityEngine;
using UnityEngine.Rendering.Universal;

// Composition root: sets up camera, services, the battle and the UI, then hands control to GameFlow.
public class Game : MonoBehaviour
{
    GameFlow _flow;

    void Awake()
    {
        Application.targetFrameRate = 60;
        Input.multiTouchEnabled = false;
        GameTime.Reset();
        Settings.Load();
        SaveSystem.Load();
        Loc.Init();
        Sprites.Init();

        var cam = Camera.main;
        SetupCamera(cam);
        EnsureGlobalLight();

        var audio = new GameObject("Audio");
        audio.AddComponent<Sfx>();
        audio.AddComponent<MusicPlayer>();
        Fx.Init();
        var battle = new GameObject("Battle").AddComponent<Battle>();

        _flow = new GameFlow(battle, UiRoot.Create(cam), cam);
        _flow.GoStart();
    }

    void Update() => _flow.Tick();

    void OnApplicationPause(bool paused)
    {
        if (paused) SaveSystem.Save();
        _flow?.OnApplicationPause(paused);
    }

    void OnApplicationQuit() => SaveSystem.Save();

    static void SetupCamera(Camera cam)
    {
        cam.gameObject.AddComponent<CameraFit>();
        cam.transform.position = new Vector3(0, 0, -10);
        cam.backgroundColor = Palette.Navy;
    }

    static void EnsureGlobalLight()
    {
        if (FindAnyObjectByType<Light2D>() != null) return;
        var light = new GameObject("Global Light 2D").AddComponent<Light2D>();
        light.lightType = Light2D.LightType.Global;
        light.intensity = 1f;
    }
}
