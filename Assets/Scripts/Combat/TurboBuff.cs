using UnityEngine;

// Breaking a merged ("super") ball doubles the fire rate for a moment.
public class TurboBuff
{
    public const float Duration = 1f;

    float _left;

    public bool Active => _left > 0f;
    public float FireMultiplier => Active ? 2f : 1f;

    public void Reset() => _left = 0f;
    public void Step(float dt) { if (_left > 0f) _left -= dt; }

    public void Trigger(Vector2 cannonBase)
    {
        bool fresh = !Active;
        _left = Duration;
        if (!fresh) return;
        Fx.Text(cannonBase + new Vector2(0, 2.6f), Loc.T("fx_turbo"), Palette.Gold, 1.1f, 0.8f);
        Fx.Burst(cannonBase + new Vector2(0, 1.6f), Palette.Gold, 10, 6f, 0.2f, 0.4f);
        Sfx.I.Play(Sounds.Buy, 0.7f, 1.6f);
        Haptics.Buzz(25);
    }
}
