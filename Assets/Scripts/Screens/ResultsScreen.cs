using System;
using TMPro;
using UnityEngine;
using UnityEngine.UI;

// Battle results: title, staged stat count-ups, coin reward and the COLLECT flight into the wallet.
public class ResultsScreen : UiScreen
{
    const int StatCount = 4;

    readonly CoinPill _wallet;
    readonly CoinFlyer _flyer;
    readonly Action<bool> _collected; // retry?
    readonly Image _titleBg;
    readonly TextMeshProUGUI _title, _subtitle, _reward;
    readonly TextMeshProUGUI[] _stats = new TextMeshProUGUI[StatCount];
    readonly RectTransform _rewardIcon;
    readonly UiButton _collect, _retry;
    int _amount;
    bool _collecting;

    public ResultsScreen(RectTransform parent, CoinPill wallet, CoinFlyer flyer, Action<bool> collected) : base(parent, "Results")
    {
        _wallet = wallet;
        _flyer = flyer;
        _collected = collected;
        Ui.Dim(Root, new Color(0.05f, 0.02f, 0.15f, 0.72f));
        var panel = Ui.Center(Root, "panel", Vector2.zero, new Vector2(920, 1280));
        Ui.Panel(panel, Palette.Panel);

        var title = Ui.Center(panel, "title", new Vector2(0, 535), new Vector2(820, 160));
        _titleBg = Ui.Img(title, Sprites.Rounded, Palette.Green, true);
        _title = Ui.Txt(title, "", 100, Color.white, Vector2.zero, new Vector2(780, 150));
        _subtitle = Ui.Txt(panel, "", 44, new Color(1, 1, 1, 0.75f), new Vector2(0, 405), new Vector2(800, 64), false);

        for (int i = 0; i < StatCount; i++)
        {
            var row = Ui.Center(panel, "row", new Vector2(0, 310 - i * 92), new Vector2(780, 80));
            Ui.Img(row, Sprites.RoundedSmall, new Color(0, 0, 0, 0.2f), true);
            Loc.Bind(Ui.Txt(row, "", 42, new Color(1, 1, 1, 0.85f), new Vector2(-130, 0), new Vector2(480, 70), false, TextAlignmentOptions.Left), "stat" + i);
            _stats[i] = Ui.Txt(row, "0", 48, Color.white, new Vector2(270, 0), new Vector2(200, 70), true, TextAlignmentOptions.Right);
        }

        _rewardIcon = Ui.Img(panel, "rewardIcon", Sprites.Coin, Color.white, new Vector2(-150, -190), new Vector2(170, 170)).rectTransform;
        _reward = Ui.Txt(panel, "0", 130, Palette.Gold, new Vector2(160, -190), new Vector2(400, 170), true, TextAlignmentOptions.Left);
        _collect = UiButton.Localized(panel, "collect", Palette.Green, new Vector2(0, -390), new Vector2(640, 170), () => Collect(false), 80);
        _collect.Press.Pulse = true;
        _retry = UiButton.Localized(panel, "again", Palette.Blue, new Vector2(0, -545), new Vector2(520, 110), () => Collect(true), 50);
    }

    public void Show(BattleStats s, float progress, int battleNumber)
    {
        _amount = s.Coins;
        _collecting = false;
        _collect.Button.interactable = _retry.Button.interactable = true;
        _title.text = Loc.T(s.Win ? "victory" : "defeat");
        _titleBg.color = s.Win ? Palette.Green : Palette.Red;
        _subtitle.text = s.Win ? Loc.F("res_win", battleNumber, Mathf.RoundToInt(s.Time)) : Loc.F("res_lose", Mathf.RoundToInt(progress * 100));
        foreach (var t in _stats) t.text = "0";
        _reward.text = "0";
        Open();

        int[] values = { s.Popped, s.Merges, s.Slows, s.Biggest };
        for (int i = 0; i < StatCount; i++) UiAnim.CountUp(_stats[i], values[i], 0.45f, 0.35f + i * 0.12f, i == 3 ? "-" : null);
        CountReward();
    }

    void CountReward()
    {
        int amount = _amount;
        Tween.Run(0.8f, k =>
        {
            _reward.text = Mathf.RoundToInt(amount * k).ToString();
            if (Time.frameCount % 3 == 0 && k < 1) Sfx.I.Play(Sounds.Coin, 0.25f, 1f + k * 0.5f);
        }, Ease.OutCubic, () =>
        {
            Tween.Punch(_rewardIcon, 0.3f, 0.3f);
            Tween.Punch(_reward.transform, 0.35f, 0.3f);
            Sfx.I.Play(Sounds.Buy, 0.6f);
        }, 0.85f);
    }

    // coins fly from the reward into the wallet pill, then the flow moves on
    void Collect(bool retry)
    {
        if (_collecting) return;
        _collecting = true;
        _collect.Button.interactable = _retry.Button.interactable = false;
        // the reward is already credited (and saved) by GameFlow when the battle ended; this only animates it
        int reward = _amount, start = Progress.Coins - reward;
        int end = Progress.Coins, pieces = Mathf.Clamp(reward / 5, 3, 14), arrived = 0;
        Vector2 from = _flyer.LocalOf(_rewardIcon);
        for (int i = 0; i < pieces; i++)
        {
            Tween.Delay(i * 0.04f, () => _flyer.Fly(from + UnityEngine.Random.insideUnitCircle * 60f, _wallet.Icon, 0.55f, () =>
            {
                arrived++;
                _wallet.Set(Mathf.RoundToInt(Mathf.Lerp(start, end, arrived / (float)pieces)));
                _wallet.Punch(0.12f, 0.15f);
                Sfx.I.Play(Sounds.Coin, 0.4f, 1f + arrived * 0.04f);
            }, 90f));
        }
        Tween.Run(0.5f, k => _reward.text = Mathf.RoundToInt(reward * (1 - k)).ToString(), Ease.OutCubic);
        Tween.Delay(retry ? 0.5f : pieces * 0.04f + 0.75f, () =>
        {
            _wallet.Set(Progress.Coins);
            _collected(retry);
        });
    }
}
