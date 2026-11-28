using System;
using TMPro;
using UnityEngine;

// One upgrade row: icon, name, description, level, current > next value and the price button.
public class UpgradeCard
{
    readonly int _index;
    readonly RectTransform _root;
    readonly TextMeshProUGUI _level, _value;
    readonly UiButton _buy;

    public UpgradeCard(RectTransform parent, int index, float y, Action<int> buy)
    {
        _index = index;
        _root = Ui.Center(parent, "card" + index, new Vector2(0, y), new Vector2(940, 260));
        Ui.Panel(_root, Palette.Panel, 14f).raycastTarget = true;
        var color = Palette.Upgrade[index];
        var icon = Ui.Img(_root, "iconBg", Sprites.Circle, color, new Vector2(-350, 0), new Vector2(170, 170));
        BuildIcon(icon.rectTransform, index);
        Loc.Bind(Ui.Txt(_root, "", 52, Color.white, new Vector2(-60, 62), new Vector2(380, 70), true, TextAlignmentOptions.Left), "up_name" + index);
        Loc.Bind(Ui.Txt(_root, "", 32, new Color(1, 1, 1, 0.65f), new Vector2(-60, 10), new Vector2(380, 50), false, TextAlignmentOptions.Left), "up_desc" + index);
        _level = Ui.Txt(_root, "", 36, color, new Vector2(-60, -50), new Vector2(380, 50), true, TextAlignmentOptions.Left);
        _value = Ui.Txt(_root, "", 40, Color.white, new Vector2(-60, -95), new Vector2(380, 50), false, TextAlignmentOptions.Left);
        _buy = UiButton.Create(_root, "0", Palette.Green, new Vector2(300, 0), new Vector2(270, 150), () => buy(_index), 56);
        _buy.AddCoinIcon(-80, 64);
    }

    public RectTransform BuyButton => _buy.Root;

    public void Refresh()
    {
        int lvl = Upgrades.Level(_index), cost = Upgrades.Cost(_index);
        _level.text = Loc.F("lv", lvl + 1);
        _value.text = Upgrades.Format(_index, Upgrades.ValueAt(_index, lvl)) + "  >  <color=#2ED47A>" + Upgrades.Format(_index, Upgrades.ValueAt(_index, lvl + 1)) + "</color>";
        _buy.Label.text = cost.ToString();
        bool affordable = Progress.Coins >= cost;
        _buy.SetColor(affordable ? Palette.Green : Palette.Disabled);
        _buy.Press.Pulse = affordable;
    }

    public void PlayBought()
    {
        Tween.Punch(_root, 0.08f, 0.3f);
        Tween.Punch(_level.transform, 0.6f, 0.35f);
        Tween.Punch(_value.transform, 0.3f, 0.35f);
    }

    static void BuildIcon(RectTransform parent, int i)
    {
        if (i == Upgrades.Damage)
            Ui.Img(parent, "b", Sprites.Capsule, Color.white, Vector2.zero, new Vector2(46, 120)).rectTransform.localRotation = Quaternion.Euler(0, 0, -30);
        else if (i == Upgrades.FireRate)
            for (int k = -1; k <= 1; k++) Ui.Img(parent, "b", Sprites.Capsule, Color.white, new Vector2(k * 38, k == 0 ? 10 : -6), new Vector2(26, 82));
        else
            Ui.Img(parent, "c", Sprites.Coin, Color.white, Vector2.zero, new Vector2(110, 110));
    }
}
