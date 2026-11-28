using System;
using TMPro;
using UnityEngine;
using UnityEngine.UI;

// One skill in the shop: painted tile, name, description and the buy / owned button.
public class SkillShopRow
{
    static readonly Color Idle = Palette.Hex("4A31B8"), OwnedBg = Palette.Hex("5A3CD0");
    static readonly Color CanBuy = Palette.Hex("8A4BF0"), CantBuy = Palette.Hex("5B4A9E");

    readonly SkillId _id;
    readonly Image _frame, _background, _coin;
    readonly UiButton _button;

    public SkillShopRow(RectTransform panel, SkillId id, float y, Action<SkillId> buy)
    {
        _id = id;
        Root = Ui.Center(panel, "skill" + id, new Vector2(0, y), new Vector2(800, 220));
        _frame = Ui.Img(Ui.Inset(Root, "frame", -8f), Sprites.Rounded, Palette.Skill(id), true);
        _background = Ui.Img(Ui.Stretch(Root, "bg"), Sprites.Rounded, Idle, true);
        Tile = Ui.Center(Root, "slot", new Vector2(-295, 0), new Vector2(180, 180));
        Ui.Img(Tile, Sprites.SkillTile(id), Color.white);

        int n = (int)id;
        Loc.Bind(Ui.Txt(Root, "", 50, Color.white, new Vector2(-35, 55), new Vector2(330, 70), true, TextAlignmentOptions.Left), "skill" + n);
        var desc = Loc.Bind(Ui.Txt(Root, "", 30, new Color(1, 1, 1, 0.8f), new Vector2(-35, -32), new Vector2(330, 120), false, TextAlignmentOptions.TopLeft), "skill_desc" + n);
        desc.textWrappingMode = TextWrappingModes.Normal;
        desc.fontSizeMin = 22;

        _button = UiButton.Create(Root, "", Palette.Hex("7A4BE8"), new Vector2(262, 0), new Vector2(240, 110), () => buy(_id), 44);
        _coin = Ui.Img(_button.Body, "coin", Sprites.Coin, Color.white, new Vector2(-66, 0), new Vector2(60, 60));
    }

    public RectTransform Root { get; private set; }
    public RectTransform Tile { get; private set; }
    public RectTransform Button => _button.Root;

    public void Refresh()
    {
        bool owned = SkillCatalog.Owns(_id);
        int price = SkillCatalog.Price(_id);
        bool free = price == 0, affordable = Progress.Coins >= price;
        _frame.gameObject.SetActive(owned);
        _background.color = owned ? OwnedBg : Idle;
        _coin.gameObject.SetActive(!owned && !free);
        _button.Label.rectTransform.offsetMin = new Vector2(owned || free ? 0 : 60, 0);
        _button.Press.Pulse = !owned && affordable;
        if (owned)
        {
            _button.SetColor(Palette.Green);
            _button.Label.text = Loc.T("owned");
        }
        else
        {
            _button.SetColor(affordable ? CanBuy : CantBuy);
            _button.Label.text = free ? Loc.T("free") : price.ToString();
        }
    }
}
