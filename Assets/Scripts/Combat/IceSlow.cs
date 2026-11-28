using UnityEngine;

// Twist: breaking an ice ball slows every ball on screen (fall + drift) for a few seconds.
public class IceSlow
{
    public const float Duration = 4f, Factor = 0.4f;

    readonly BallRegistry _balls;
    readonly Field _field;

    public IceSlow(BallRegistry balls, Field field)
    {
        _balls = balls;
        _field = field;
    }

    public void Apply(Ball ice)
    {
        for (int i = 0; i < _balls.Count; i++) if (_balls[i].InPlay) _balls[i].SlowLeft = Duration;
        Feedback(ice);
    }

    void Feedback(Ball ice)
    {
        Vector2 at = ice.Pos;
        var c = Palette.Ice;
        Fx.Flash(at, c, 5f, 0.35f);
        Fx.Ring(at, c, 7f, 0.6f);
        Fx.Ring(at, Color.white, 3.5f, 0.4f);
        Fx.Burst(at, c, 24, 9f, 0.3f, 0.8f, Sprites.Star, 3f);
        float edge = _field.HalfWidth - 2.6f; // keep the label on screen
        Fx.Text(new Vector2(Mathf.Clamp(at.x, -edge, edge), at.y + ice.R + 0.5f), Loc.T("fx_slow"), c, 1.3f, 1.2f);
        Sfx.I.Play(Sounds.Whoosh, 1f, 0.55f);
        Sfx.I.Play(Sounds.Merge, 0.6f, 0.6f);
        Fx.Shake(0.25f);
        Haptics.Buzz(40);
    }
}
