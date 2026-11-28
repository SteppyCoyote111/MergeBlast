using System;
using TMPro;
using UnityEngine;

// Pause (in battle) / settings (from the start screen): music, sound, vibration, language, resume, main menu.
public class PauseScreen : UiScreen
{
    const float FullHeight = 1160f, SettingsHeight = 930f;

    readonly RectTransform _panel, _background;
    readonly TextMeshProUGUI _title, _warning;
    readonly UiButton _resume, _menu, _music, _sound, _vibro, _ru, _en;
    bool _settingsMode;

    public PauseScreen(RectTransform parent, Action resume, Action mainMenu) : base(parent, "Pause")
    {
        Ui.Dim(Root, new Color(0.05f, 0.02f, 0.15f, 0.78f));
        _panel = Ui.Center(Root, "panel", Vector2.zero, new Vector2(880, FullHeight));
        // top-pivoted background so it can shrink when the menu button is hidden
        _background = Ui.Rect(_panel, "bg", new Vector2(0, 1), new Vector2(1, 1), Vector2.zero, new Vector2(0, FullHeight), new Vector2(0.5f, 1));
        Ui.Panel(_background, Palette.Panel);

        var title = Ui.Center(_panel, "title", new Vector2(0, 470), new Vector2(780, 150));
        Ui.Img(title, Sprites.Rounded, Palette.Blue, true);
        _title = Ui.Txt(title, "", 88, Color.white, Vector2.zero, new Vector2(740, 140));

        _music = Toggle(320, "music", () => Settings.SetMusic(!Settings.MusicOn));
        _sound = Toggle(200, "sound", () => Settings.SetSound(!Settings.SoundOn));
        _vibro = Toggle(80, "vibro", () => { Settings.SetVibro(!Settings.VibroOn); if (Settings.VibroOn) Haptics.Buzz(40); });
        var row = Row(-40, "language");
        _ru = UiButton.Create(row, "РУС", Palette.Green, new Vector2(130, 0), new Vector2(160, 96), () => Settings.SetLanguage(true), 44);
        _en = UiButton.Create(row, "ENG", Palette.Green, new Vector2(298, 0), new Vector2(160, 96), () => Settings.SetLanguage(false), 44);

        _resume = UiButton.Create(_panel, "", Palette.Green, new Vector2(0, -215), new Vector2(620, 150), resume, 70);
        _menu = UiButton.Localized(_panel, "main_menu", Palette.Red, new Vector2(0, -370), new Vector2(560, 110), mainMenu, 50);
        _warning = Loc.Bind(Ui.Txt(_panel, "", 32, new Color(1, 1, 1, 0.6f), new Vector2(0, -465), new Vector2(800, 50), false), "menu_warn");

        Settings.Changed += OnSettingsChanged;
    }

    public void Show(bool settingsMode)
    {
        _settingsMode = settingsMode;
        Refresh();
        OpenOverlay();
    }

    void OnSettingsChanged()
    {
        Refresh();
        Tween.Punch(_panel, 0.04f, 0.2f);
    }

    void Refresh()
    {
        _title.text = Loc.T(_settingsMode ? "settings" : "pause");
        _resume.Label.text = Loc.T(_settingsMode ? "close" : "resume");
        SetToggle(_music, Settings.MusicOn);
        SetToggle(_sound, Settings.SoundOn);
        SetToggle(_vibro, Settings.VibroOn);
        _ru.SetColor(Settings.Russian ? Palette.Green : Palette.Disabled);
        _en.SetColor(Settings.Russian ? Palette.Disabled : Palette.Green);
        _menu.Root.gameObject.SetActive(!_settingsMode);
        _warning.gameObject.SetActive(!_settingsMode);
        _background.sizeDelta = new Vector2(0, _settingsMode ? SettingsHeight : FullHeight);
    }

    static void SetToggle(UiButton b, bool on)
    {
        b.SetColor(on ? Palette.Green : Palette.Disabled);
        b.Label.text = Loc.T(on ? "on" : "off");
    }

    RectTransform Row(float y, string key)
    {
        var row = Ui.Center(_panel, "row_" + key, new Vector2(0, y), new Vector2(780, 108));
        Ui.Img(row, Sprites.RoundedSmall, new Color(0, 0, 0, 0.2f), true);
        Loc.Bind(Ui.Txt(row, "", 46, Color.white, new Vector2(-180, 0), new Vector2(360, 90), true, TextAlignmentOptions.Left), key);
        return row;
    }

    UiButton Toggle(float y, string key, Action toggle) => UiButton.Create(Row(y, key), "", Palette.Green, new Vector2(255, 0), new Vector2(220, 96), toggle, 44);
}
