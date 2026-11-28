using System;
using TMPro;
using UnityEngine;

// Title screen: logo, PLAY, upgrades and skills buttons, settings gear.
public class StartScreen : UiScreen
{
    readonly TextMeshProUGUI _battle;

    public StartScreen(RectTransform parent, Action play, Action upgrades, Action skills, Action settings) : base(parent, "Start")
    {
        BuildGear(settings);

        var logo = Ui.Center(Root, "logo", new Vector2(0, 480), new Vector2(1000, 420));
        Ui.Txt(logo, UiAnim.Rainbow("MERGE"), 190, Color.white, new Vector2(0, 90), new Vector2(1000, 220));
        Ui.Txt(logo, "BLAST", 210, Palette.Gold, new Vector2(0, -100), new Vector2(1000, 240));
        logo.gameObject.AddComponent<Bob>();
        Loc.Bind(Ui.Txt(Root, "", 40, new Color(1, 1, 1, 0.85f), new Vector2(0, 160), new Vector2(1000, 140), false), "tagline");

        UiButton.Localized(Root, "play", Palette.Green, new Vector2(0, -330), new Vector2(620, 200), play, 96).Press.Pulse = true;
        UiButton.Localized(Root, "upgrades", Palette.Purple, new Vector2(-215, -555), new Vector2(400, 130), upgrades, 52);
        UiButton.Localized(Root, "skills", Palette.Blue, new Vector2(215, -555), new Vector2(400, 130), skills, 52);
        _battle = Ui.Txt(Root, "", 44, new Color(1, 1, 1, 0.7f), new Vector2(0, -185), new Vector2(600, 70), false);

        Settings.Changed += Refresh;
    }

    public void Show()
    {
        Refresh();
        Open();
    }

    void Refresh() => _battle.text = Loc.F("battle", Progress.Battle);

    void BuildGear(Action onClick)
    {
        var body = UiButton.Corner(Root, new Vector2(0, 1), new Vector2(78, -90), onClick).Body;
        for (int k = 0; k < 8; k++)
        {
            float a = k * 45f * Mathf.Deg2Rad;
            var tooth = Ui.Img(body, "tooth", Sprites.Pixel, Color.white, new Vector2(Mathf.Cos(a), Mathf.Sin(a)) * 27f + new Vector2(0, 4), new Vector2(18, 18));
            tooth.rectTransform.localRotation = Quaternion.Euler(0, 0, k * 45f);
        }
        Ui.Img(body, "ring", Sprites.Circle, Color.white, new Vector2(0, 4), new Vector2(60, 60));
        Ui.Img(body, "hole", Sprites.Circle, Palette.Purple, new Vector2(0, 4), new Vector2(24, 24));
    }
}
