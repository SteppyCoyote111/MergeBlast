using UnityEngine;
using UnityEngine.InputSystem;

// The game loop: Start -> Battle (HUD) -> Results -> Upgrades -> Battle ... plus the pause / settings overlay.
public class GameFlow
{
    enum State { Start, Battle, Results, Upgrades }

    readonly Battle _battle;
    readonly CoinPill _wallet;
    readonly StartScreen _start;
    readonly HudScreen _hud;
    readonly ResultsScreen _results;
    readonly UpgradesScreen _upgrades;
    readonly SkillsShopScreen _skills;
    readonly PauseScreen _pause;
    readonly UiScreen[] _mainScreens;
    State _state;
    bool _battlePaused;

    public GameFlow(Battle battle, RectTransform ui, Camera cam)
    {
        _battle = battle;
        var flyer = new CoinFlyer(ui, cam);
        _hud = new HudScreen(ui, flyer, () => OpenPause(false));
        _start = new StartScreen(ui, StartBattle, GoUpgrades, () => _skills.Show(), () => OpenPause(true));
        _wallet = new CoinPill(ui, new Vector2(-180, -90), new Vector2(1, 1));
        _results = new ResultsScreen(ui, _wallet, flyer, retry => { if (retry) StartBattle(); else GoUpgrades(); });
        _upgrades = new UpgradesScreen(ui, _wallet, flyer, StartBattle, GoStart);
        _skills = new SkillsShopScreen(ui, _wallet, flyer);
        _pause = new PauseScreen(ui, ClosePause, ExitToMenu);
        // draw order: screens < wallet pill < pause < flying coins
        _wallet.Root.SetAsLastSibling();
        _pause.BringToFront();
        flyer.BringToFront();
        _mainScreens = new UiScreen[] { _start, _hud, _results, _upgrades };

        battle.CoinsEarned += _hud.OnCoins;
        battle.HeartsChanged += _hud.OnHearts;
        battle.Merged += _hud.OnMerge;
        battle.FirstIce += _hud.ShowIceHint;
        battle.Ended += OnBattleEnded;
    }

    public void Tick()
    {
        var kb = Keyboard.current; // Esc / Android back
        if (kb != null && kb.escapeKey.wasPressedThisFrame)
        {
            if (_pause.IsOpen) ClosePause();
            else if (_skills.IsOpen) _skills.Hide();
            else if (_state == State.Battle) OpenPause(false);
        }
        if (_state == State.Battle) _hud.Tick(_battle);
    }

    // phone went to background mid-battle -> come back paused
    public void OnApplicationPause(bool paused)
    {
        if (paused && !Application.isEditor && _state == State.Battle) OpenPause(false);
    }

    public void GoStart()
    {
        _state = State.Start;
        _battle.Attract();
        ShowWallet();
        HideMainScreensExcept(_start);
        _start.Show();
    }

    void StartBattle()
    {
        _state = State.Battle;
        _wallet.SetVisible(false);
        HideMainScreensExcept(_hud);
        _battle.Begin();
        _hud.Show();
        Sfx.I.Play(Sounds.Whoosh, 0.8f);
    }

    void GoUpgrades()
    {
        _state = State.Upgrades;
        _battle.Attract();
        ShowWallet();
        HideMainScreensExcept(_upgrades);
        _upgrades.Show();
    }

    void OnBattleEnded(bool win)
    {
        _state = State.Results;
        ShowWallet(); // shows the balance before the reward; COLLECT animates it up
        HideMainScreensExcept(_results);
        _results.Show(_battle.Stats, _battle.Progress, Progress.Battle);
        // credit the reward right away so it is saved even if the app is closed on the results screen
        Progress.AddCoins(_battle.Stats.Coins);
        if (win) Progress.CompleteBattle();
    }

    void ShowWallet()
    {
        _wallet.SetVisible(true);
        _wallet.Set(Progress.Coins);
    }

    void HideMainScreensExcept(UiScreen keep)
    {
        foreach (var s in _mainScreens) if (s != keep) s.Close();
    }

    void OpenPause(bool settingsMode)
    {
        if (_pause.IsOpen) return;
        if (!settingsMode && !_battle.Running) return; // battle is already ending
        _battlePaused = !settingsMode;
        if (_battlePaused) GameTime.SetPaused(true);
        MusicPlayer.I.Ducked = true;
        _pause.Show(settingsMode);
    }

    void ClosePause()
    {
        if (!_pause.IsOpen) return;
        _pause.CloseOverlay();
        MusicPlayer.I.Ducked = false;
        if (!_battlePaused) return;
        _battlePaused = false;
        GameTime.SetPaused(false);
        _battle.ResetInput();
    }

    void ExitToMenu()
    {
        ClosePause();
        GameTime.Reset();
        Fx.Clear();
        GoStart();
    }
}
