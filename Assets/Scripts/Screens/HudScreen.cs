using System;
using TMPro;
using UnityEngine;

// In-battle HUD: hearts, battle coins, pause, wave progress, hints and skill badges.
public class HudScreen : UiScreen
{
    readonly HeartsView _hearts;
    readonly ProgressBarView _bar;
    readonly SkillIndicator _laser, _blades;
    readonly CoinPill _coins;
    readonly CoinFlyer _flyer;
    readonly TextMeshProUGUI _battle, _hint, _iceHint;
    int _shownCoins;

    public HudScreen(RectTransform parent, CoinFlyer flyer, Action pause) : base(parent, "HUD")
    {
        _flyer = flyer;
        var vignette = Ui.Img(Ui.Stretch(Root, "vignette"), Sprites.Pixel, new Color(1, 0.2f, 0.3f, 0));
        _hearts = new HeartsView(Root, vignette);
        _coins = new CoinPill(Root, new Vector2(-300, -90), new Vector2(1, 1));
        BuildPauseButton(pause);

        _battle = Ui.Txt(Root, "", 40, new Color(1, 1, 1, 0.8f), Vector2.zero, new Vector2(600, 60));
        Ui.Anchored(_battle.rectTransform, new Vector2(0.5f, 1), new Vector2(0, -175));
        _bar = new ProgressBarView(Root);

        _hint = Loc.Bind(Ui.Txt(Root, "", 58, Color.white, new Vector2(0, -300), new Vector2(1000, 100)), "hint");
        _iceHint = Loc.Bind(Ui.Txt(Root, "", 52, Palette.Hex("FFB15C"), new Vector2(0, 200), new Vector2(1000, 100)), "slow_hint");
        _iceHint.gameObject.SetActive(false);

        // both skills fire by themselves: the badges on the ground strip only show charge / cooldown
        _laser = new SkillIndicator(Root, SkillId.Laser, new Vector2(0, 0), new Vector2(100, 80), 136, flyer);
        _blades = new SkillIndicator(Root, SkillId.Blades, new Vector2(1, 0), new Vector2(-100, 80), 136, flyer);

        Settings.Changed += RefreshBattleLabel;
    }

    public void Show()
    {
        _shownCoins = 0;
        _coins.Set(0);
        _bar.Reset();
        _hearts.Reset();
        _laser.Reset();
        _blades.Reset();
        _hint.gameObject.SetActive(true);
        _iceHint.gameObject.SetActive(false);
        RefreshBattleLabel();
        Open();
    }

    public void Tick(Battle battle)
    {
        float dt = Time.unscaledDeltaTime;
        _bar.Tick(battle.Progress, dt);
        if (_hint.gameObject.activeSelf)
        {
            _hint.alpha = 0.6f + 0.4f * Mathf.Sin(Time.unscaledTime * 5f);
            if (battle.Touched) _hint.gameObject.SetActive(false);
        }
        var laser = battle.Laser;
        _laser.Tick(laser.Owned, laser.Charge, laser.Ready, laser.On);
        _blades.Tick(battle.Blades.Owned, battle.Blades.Charge, false, false);
        _hearts.FadeVignette(dt);
    }

    public void OnHearts(int alive) => _hearts.Show(alive);
    public void OnMerge() => _bar.FlashSetback();

    public void ShowIceHint()
    {
        _iceHint.gameObject.SetActive(true);
        Tween.PopIn(_iceHint.transform, 0.4f);
        Tween.Delay(3f, () => { if (_iceHint) _iceHint.gameObject.SetActive(false); });
    }

    // split the reward into a few coins flying from the broken ball to the counter
    public void OnCoins(int amount, Vector2 world)
    {
        var from = _flyer.FromWorld(world);
        int count = Mathf.Clamp(amount / 3 + 1, 1, 6), per = amount / count, rest = amount - per * count;
        for (int i = 0; i < count; i++)
        {
            int give = per + (i == 0 ? rest : 0);
            _flyer.Fly(from + UnityEngine.Random.insideUnitCircle * 40f, _coins.Icon, 0.5f + i * 0.05f, () =>
            {
                _shownCoins += give;
                _coins.Set(_shownCoins);
                _coins.PunchIcon();
                Sfx.I.Play(Sounds.Coin, 0.35f, UnityEngine.Random.Range(0.95f, 1.15f));
            });
        }
    }

    void RefreshBattleLabel() => _battle.text = Loc.F("battle", Progress.Battle);

    void BuildPauseButton(Action pause)
    {
        var body = UiButton.Corner(Root, new Vector2(1, 1), new Vector2(-78, -90), pause).Body;
        Ui.Img(body, "bar", Sprites.Pixel, Color.white, new Vector2(-15, 4), new Vector2(20, 52));
        Ui.Img(body, "bar", Sprites.Pixel, Color.white, new Vector2(15, 4), new Vector2(20, 52));
    }
}
