using UnityEngine;

// Juice for core battle events: hit sparks, break bursts, merge fanfare, damage shake.
public class BattleFeedback
{
    readonly Cannon _cannon;

    public BattleFeedback(BallBreaker breaker, BallMerger merger, CannonContact contact, Cannon cannon)
    {
        _cannon = cannon;
        breaker.Damaged += OnHit;
        breaker.Broken += OnBreak;
        merger.Merged += OnMerge;
        contact.Hurt += OnHurt;
    }

    static void OnHit(Vector2 at)
    {
        Fx.Burst(at, Color.white, 2, 4f, 0.12f, 0.25f, null, 0f);
        Sfx.I.PlayHit();
    }

    static void OnBreak(Ball b)
    {
        var c = b.IsIce ? Palette.Ice : Palette.ForValue(b.Value);
        int tier = BallValues.Tier(b.Value);
        Fx.Burst(b.Pos, c, 8 + tier * 2, 7f + b.R * 3f, 0.25f + b.R * 0.15f, 0.6f);
        Fx.Ring(b.Pos, c, b.R * 2.2f);
        Fx.Flash(b.Pos, Color.white, b.R * 3f, 0.15f);
        Sfx.I.Play(Sounds.Pop, 0.8f, 1.6f - tier * 0.1f);
        if (b.Value >= 32) Fx.Shake(0.12f + b.R * 0.05f);
    }

    static void OnMerge(Ball a)
    {
        var pos = a.Pos;
        Fx.Ring(pos, Palette.Gold, a.R * 3.2f, 0.45f);
        Fx.Burst(pos, Palette.Gold, 14, 8f, 0.25f, 0.7f, Sprites.Star, 4f);
        Fx.Flash(pos, Palette.ForValue(a.Value), a.R * 4f, 0.3f);
        Fx.Text(pos + Vector2.up * (a.R + 0.3f), Loc.T("fx_merge"), Palette.Gold, 1.1f);
        Fx.Shake(0.2f);
        Fx.HitStop(0.06f);
        Sfx.I.Play(Sounds.Merge, 0.8f, 0.8f + BallValues.Tier(a.Value) * 0.06f);
    }

    void OnHurt()
    {
        Fx.Shake(0.7f);
        Fx.HitStop(0.15f);
        Fx.Burst(_cannon.Base + new Vector2(0, 0.8f), Palette.Red, 16, 8f, 0.3f);
        Sfx.I.Play(Sounds.Hurt, 1f);
        Haptics.Buzz(90);
    }

    public void OnEnd(bool win)
    {
        Sfx.I.Play(win ? Sounds.Win : Sounds.Lose, 0.9f);
        Haptics.Buzz(win ? 40 : 120);
        if (!win) Fx.Burst(_cannon.Base + new Vector2(0, 0.6f), CannonBlueprint.Body, 24, 10f, 0.35f, 1f);
    }
}
