using System;
using TMPro;
using UnityEngine;

// Meta screen: three upgrade cards and FIGHT. Tapping the backdrop returns to the start screen.
public class UpgradesScreen : UiScreen
{
    readonly UpgradeCard[] _cards = new UpgradeCard[Upgrades.Count];
    readonly CoinPill _wallet;
    readonly CoinFlyer _flyer;
    readonly TextMeshProUGUI _next;

    public UpgradesScreen(RectTransform parent, CoinPill wallet, CoinFlyer flyer, Action fight, Action back) : base(parent, "Meta")
    {
        _wallet = wallet;
        _flyer = flyer;
        Ui.Dim(Root, new Color(0.08f, 0.05f, 0.2f, 0.82f), () => { if (!IsOpen) return; Sfx.I.Play(Sounds.Click, 0.6f); back(); });
        var title = Loc.Bind(Ui.Txt(Root, "", 120, Color.white, Vector2.zero, new Vector2(900, 160)), "upgrades");
        Ui.Anchored(title.rectTransform, new Vector2(0.5f, 1), new Vector2(0, -260));

        for (int i = 0; i < _cards.Length; i++) _cards[i] = new UpgradeCard(Root, i, 430 - i * 300, Buy);

        UiButton.Localized(Root, "fight", Palette.Red, new Vector2(0, -475), new Vector2(640, 190), fight, 96).Press.Pulse = true;
        _next = Ui.Txt(Root, "", 42, new Color(1, 1, 1, 0.75f), new Vector2(0, -610), new Vector2(900, 70), false);
        Settings.Changed += Refresh;
    }

    public void Show()
    {
        Refresh();
        Open();
    }

    void Refresh()
    {
        _next.text = Loc.F("next", Progress.Battle) + (Progress.Battle > 1 ? Loc.F("next_hp", Progress.HpBonusPercent) : "");
        foreach (var c in _cards) c.Refresh();
    }

    void Buy(int i)
    {
        var card = _cards[i];
        int before = Progress.Coins;
        if (!Upgrades.TryBuy(i))
        {
            UiAnim.ShakeNo(card.BuyButton);
            _wallet.Punch();
            return;
        }
        _wallet.CountTo(before, Progress.Coins);
        Sfx.I.Play(Sounds.Buy, 0.8f, 1f + Upgrades.Level(i) * 0.05f);
        card.PlayBought();
        _flyer.SparklesAt(card.BuyButton, Palette.Upgrade[i]);
        Refresh();
    }
}
