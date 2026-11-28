using System;
using UnityEngine;

// Skills shop overlay: buy the laser and the blades with coins.
public class SkillsShopScreen : UiScreen
{
    static readonly Color Rim = Palette.Ink;

    readonly SkillShopRow[] _rows = new SkillShopRow[SkillCatalog.Count];
    readonly CoinPill _wallet;
    readonly CoinFlyer _flyer;

    public SkillsShopScreen(RectTransform parent, CoinPill wallet, CoinFlyer flyer) : base(parent, "Skills")
    {
        _wallet = wallet;
        _flyer = flyer;
        Ui.Dim(Root, new Color(0.05f, 0.02f, 0.15f, 0.78f), Hide);

        var panel = Ui.Center(Root, "panel", Vector2.zero, new Vector2(900, 960));
        Ui.Img(Ui.Rect(panel, "sh", Vector2.zero, Vector2.one, new Vector2(-8, -26), new Vector2(8, -10)), Sprites.Rounded, new Color(0, 0, 0, 0.35f), true);
        Ui.Img(Ui.Inset(panel, "rim", -8f), Sprites.Rounded, Rim, true).raycastTarget = true;
        Ui.Img(Ui.Stretch(panel, "bg"), Sprites.Rounded, Palette.Hex("3A2A9A"), true);
        Ui.Img(Ui.Inset(panel, "inner", 22f), Sprites.Rounded, Palette.Hex("2A1E78"), true);
        BuildTitle(panel);

        Vector2[] sparkles = { new Vector2(-400, 330), new Vector2(395, 290), new Vector2(-405, -260), new Vector2(400, -360), new Vector2(-330, 440) };
        foreach (var v in sparkles) Ui.Img(panel, "sparkle", Sprites.Star, new Color(0.85f, 0.8f, 1f, 0.55f), v, new Vector2(46, 46));

        for (int i = 0; i < _rows.Length; i++) _rows[i] = new SkillShopRow(panel, (SkillId)i, 170 - i * 245, Buy);
        UiButton.Localized(panel, "close", Palette.Green, new Vector2(0, -345), new Vector2(560, 130), Hide, 64);
        Settings.Changed += Refresh;
    }

    public void Show()
    {
        if (IsOpen) return;
        Refresh();
        OpenOverlay();
    }

    public void Hide() => CloseOverlay();

    void Refresh()
    {
        foreach (var r in _rows) r.Refresh();
        _wallet.Set(Progress.Coins);
    }

    void Buy(SkillId id)
    {
        var row = _rows[(int)id];
        if (SkillCatalog.Owns(id)) { Tween.Punch(row.Root, 0.05f, 0.2f); return; }
        int before = Progress.Coins;
        if (!SkillCatalog.TryBuy(id))
        {
            UiAnim.ShakeNo(row.Button);
            _wallet.Punch();
            return;
        }
        Sfx.I.Play(Sounds.Buy, 0.8f, 1.1f);
        Haptics.Buzz(30);
        Tween.Punch(row.Root, 0.1f, 0.3f);
        _wallet.Punch(0.2f, 0.25f);
        _flyer.SparklesAt(row.Button, Palette.Skill(id));
        _flyer.SparklesAt(row.Tile, Palette.Gold);
        Refresh();
        _wallet.CountTo(before, Progress.Coins);
    }

    // blue title pill with a star on each side
    static void BuildTitle(RectTransform panel)
    {
        var title = Ui.Center(panel, "title", new Vector2(0, 385), new Vector2(620, 130));
        Ui.Img(Ui.Inset(title, "rim", -7f), Sprites.Rounded, Rim, true);
        Ui.Img(Ui.Stretch(title, "bg"), Sprites.Rounded, Palette.Hex("2F7BFF"), true);
        Ui.Img(Ui.Rect(title, "hi", new Vector2(0, 0.5f), Vector2.one, new Vector2(0, -5), new Vector2(-48, -10)), Sprites.Rounded, new Color(1, 1, 1, 0.2f), true);
        Loc.Bind(Ui.Txt(title, "", 78, Color.white, Vector2.zero, new Vector2(440, 120)), "skills");
        for (int k = -1; k <= 1; k += 2)
        {
            var outline = Ui.Img(title, "starO", Sprites.Star5, Rim, new Vector2(k * 250, 4), new Vector2(104, 104));
            outline.rectTransform.localRotation = Quaternion.Euler(0, 0, -k * 12);
            var star = Ui.Img(title, "star", Sprites.Star5, Palette.Hex("FFD84A"), new Vector2(k * 250, 4), new Vector2(82, 82));
            star.rectTransform.localRotation = Quaternion.Euler(0, 0, -k * 12);
        }
    }
}
