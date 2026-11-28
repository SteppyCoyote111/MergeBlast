using UnityEngine;

// Static scenery: gradient sky, faint dots and the ground strip. Follows the field if the screen shape changes.
public class ArenaView
{
    readonly Field _field;
    readonly Transform _sky, _ground, _line;
    float _builtFor = float.NaN;

    public ArenaView(Transform parent, Field field)
    {
        _field = field;
        _sky = WorldSprite.Create("Background", Sprites.Background, Color.white, -100, parent).transform;
        for (int i = 0; i < 26; i++)
        {
            var d = WorldSprite.Create("dot", Sprites.Glow, new Color(1, 1, 1, Random.Range(0.03f, 0.09f)), -90, parent);
            d.transform.position = new Vector3(Random.Range(-7f, 7f), Random.Range(-7f, 11f), 0);
            d.transform.localScale = Vector3.one * Random.Range(0.6f, 2.4f);
        }
        _ground = WorldSprite.Create("Ground", Sprites.Pixel, Palette.Hex("140E33"), -50, parent).transform;
        _line = WorldSprite.Create("GroundLine", Sprites.Pixel, Palette.Hex("6C5CE7"), -49, parent).transform;
        Sync();
    }

    public void Sync()
    {
        if (_builtFor == _field.Top) return;
        _builtFor = _field.Top;
        _sky.localScale = new Vector3(1000f, _field.Top * 2.2f, 1); // ~31 units wide: covers screens up to 3:2
        _ground.position = new Vector3(0, _field.Ground - 3f, 0);
        _ground.localScale = new Vector3(40f, 6f, 1);
        _line.position = new Vector3(0, _field.Ground - 0.04f, 0);
        _line.localScale = new Vector3(40f, 0.08f, 1);
    }
}
