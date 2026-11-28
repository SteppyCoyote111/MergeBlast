using System.Collections.Generic;
using UnityEngine;

// Skills bought with stars on the skills screen:
//  0 LASER  - charge by 100 bullet hits, tap the HUD button: a beam cuts through every ball above the cannon
//  1 SHIELD - charge by 60 hits, tap: a blue dome for a few seconds, balls bounce off and no lives are lost
//  2 BLADES - passive: every few seconds three spinning saws fly out and split the balls they touch
public partial class Battle
{
    public const int LaserHits = 100, ShieldHits = 60;
    public const float LaserTime = 2.5f, ShieldTime = 6f, BladeEvery = 7f;
    const float LaserDps = 45f;          // x Meta.Damage per second to every ball in the beam (bullets: ~10/s)
    const float LaserHalfW = 0.28f;
    const float ShieldR = 1.45f;
    const float BladeSpeed = 12f, BladeR = 0.36f;
    const int BladePierce = 3;

    // set by the HUD: a press that starts on a skill button never steers the cannon
    public static System.Func<Vector2, bool> UiHit;

    public static readonly Color LaserColor = Art.Hex("FF4FD8"), LaserGlow = Art.Hex("9B5CFF");
    public static readonly Color ShieldColor = Art.Hex("3FB6FF");
    public static readonly Color BladeColor = Art.Hex("7FF0FF");

    public float LaserCharge => LaserOn ? _laserT / LaserTime : Mathf.Clamp01(_laserHits / (float)LaserHits);
    public float ShieldCharge => ShieldOn ? _shieldT / ShieldTime : Mathf.Clamp01(_shieldHits / (float)ShieldHits);
    public float BladeCharge => 1f - Mathf.Clamp01(_bladeT / BladeEvery);
    public bool LaserReady => _laserHits >= LaserHits && !LaserOn;
    public bool ShieldReady => _shieldHits >= ShieldHits && !ShieldOn;
    public bool LaserOn => _laserT > 0;
    public bool ShieldOn => _shieldT > 0;

    int _laserHits, _shieldHits;
    float _laserT, _shieldT, _bladeT = 3f, _laserFx, _laserHum, _shieldHit;
    Transform _laser, _shield;
    SpriteRenderer _lGlow, _lBeam, _lCore, _lFlare, _sGlow, _sFill, _sRing, _sRing2;

    class BladeObj { public Transform T; public Vector2 Pos, Vel; public int Left; public readonly HashSet<Ball> Hit = new HashSet<Ball>(); }
    readonly List<BladeObj> _blades = new List<BladeObj>();

    void BuildSkillFx()
    {
        _laser = new GameObject("Laser").transform;
        _laser.SetParent(transform, false);
        _lGlow = Art.SR("glow", Art.Glow, new Color(LaserGlow.r, LaserGlow.g, LaserGlow.b, 0.6f), 60, _laser);
        _lBeam = Art.SR("beam", Art.Pixel, LaserColor, 61, _laser);
        _lCore = Art.SR("core", Art.Pixel, Color.white, 62, _laser);
        _lFlare = Art.SR("flare", Art.Glow, new Color(1f, 0.55f, 0.95f, 0.85f), 63, transform);
        _laser.gameObject.SetActive(false);
        _lFlare.gameObject.SetActive(false);

        _shield = new GameObject("Shield").transform;
        _shield.SetParent(transform, false);
        _sGlow = Art.SR("glow", Art.Glow, new Color(ShieldColor.r, ShieldColor.g, ShieldColor.b, 0.45f), 64, _shield);
        _sGlow.transform.localScale = Vector3.one * 1.7f;
        _sFill = Art.SR("fill", Art.Circle, new Color(ShieldColor.r, ShieldColor.g, ShieldColor.b, 0.14f), 65, _shield);
        _sRing = Art.SR("ring", Art.Ring, ShieldColor, 66, _shield);
        _sRing2 = Art.SR("ring2", Art.Ring, new Color(1f, 1f, 1f, 0.5f), 67, _shield);
        _shield.gameObject.SetActive(false);
    }

    void StopSkills()
    {
        _laserT = 0; _shieldT = 0; _laserHits = 0; _shieldHits = 0; _bladeT = 3f;
        if (_laser) { _laser.gameObject.SetActive(false); _lFlare.gameObject.SetActive(false); }
        if (_shield) _shield.gameObject.SetActive(false);
        foreach (var bl in _blades) if (bl.T) Destroy(bl.T.gameObject);
        _blades.Clear();
    }

    void ChargeSkills()
    {
        if (Meta.Skill[0] && !LaserOn) _laserHits = Mathf.Min(LaserHits, _laserHits + 1);
        if (Meta.Skill[1] && !ShieldOn) _shieldHits = Mathf.Min(ShieldHits, _shieldHits + 1);
    }

    Vector2 Muzzle => new Vector2(_cannonX, _ground + CannonArt.MuzzleY);

    // ---------------- laser ----------------

    public bool TryLaser()
    {
        if (!Running || !Meta.Skill[0] || !LaserReady) return false;
        _laserHits = 0;
        _laserT = LaserTime;
        _laser.gameObject.SetActive(true);
        _lFlare.gameObject.SetActive(true);
        var m = Muzzle;
        Fx.I.Flash(m, LaserColor, 4f, 0.3f);
        Fx.I.Ring(m, LaserColor, 3f, 0.4f);
        Fx.I.Ring(m, Color.white, 1.6f, 0.3f);
        Fx.I.Burst(m, LaserColor, 18, 9f, 0.22f, 0.5f, Art.Star, 0f);
        Fx.I.Text(m + new Vector2(0, 1.2f), L.T("fx_laser"), LaserColor, 1.2f, 0.9f);
        Fx.I.Shake(0.35f);
        Sfx.I.Play(Sfx.I.Zap, 1f, 0.8f);
        Sfx.I.Play(Sfx.I.Whoosh, 0.7f, 1.3f);
        Haptics.Buzz(50);
        return true;
    }

    void UpdateLaser(float dt)
    {
        if (_laserT <= 0) return;
        _laserT -= dt;
        if (_laserT <= 0)
        {
            _laser.gameObject.SetActive(false);
            _lFlare.gameObject.SetActive(false);
            Fx.I.Burst(Muzzle, LaserColor, 10, 5f, 0.18f, 0.4f, null, 0f);
            return;
        }
        float y0 = _ground + CannonArt.MuzzleY, y1 = _top + 1f, len = y1 - y0, x = _cannonX;
        float k = Mathf.Clamp01(Mathf.Min((LaserTime - _laserT) / 0.08f, _laserT / 0.25f)); // grow in, thin out
        float w = 1f + 0.2f * Mathf.Sin(Time.time * 70f) + 0.08f * Mathf.Sin(Time.time * 23f);
        _laser.position = new Vector3(x, y0 + len * 0.5f, 0);
        _lBeam.transform.localScale = new Vector3(0.5f * w * k, len, 1);
        _lCore.transform.localScale = new Vector3(0.18f * w * k, len, 1);
        _lGlow.transform.localScale = new Vector3(2.6f * k * (0.9f + 0.1f * w), len * 1.25f, 1);
        _lBeam.color = Color.Lerp(LaserColor, LaserGlow, 0.5f + 0.5f * Mathf.Sin(Time.time * 9f));
        _lFlare.transform.position = new Vector3(x, y0, 0);
        _lFlare.transform.localScale = Vector3.one * (1.25f + 0.25f * Mathf.Sin(Time.time * 50f)) * k;
        _recoil = 0.7f;

        _laserFx -= dt;
        bool fx = _laserFx <= 0f;
        if (fx)
        {
            _laserFx = 0.05f;
            // energy sparks running up the beam
            Fx.I.Burst(new Vector2(x + Random.Range(-0.15f, 0.15f), Random.Range(y0, _top)), Color.white, 1, 2.5f, 0.12f, 0.3f, null, 0f);
            Fx.I.Burst(new Vector2(x, y0 + 0.1f), LaserColor, 2, 4f, 0.14f, 0.25f, null, 4f);
            Fx.I.Shake(0.07f);
        }
        _laserHum -= dt;
        if (_laserHum <= 0f) { _laserHum = 0.22f; Sfx.I.Play(Sfx.I.Zap, 0.35f, Random.Range(1.1f, 1.3f)); }

        float dmg = LaserDps * Meta.Damage * dt;
        for (int i = 0; i < _balls.Count; i++)
        {
            var b = _balls[i];
            if (!b.Alive || b.Decor) continue;
            float dx = b.Pos.x - x;
            if (Mathf.Abs(dx) > b.R + LaserHalfW || b.Pos.y + b.R < y0 || b.Pos.y - b.R > _top) continue; // only balls on screen
            b.Hp -= dmg;
            if (fx)
            {
                b.OnHit();
                float cut = b.Pos.y - Mathf.Sqrt(Mathf.Max(0f, b.R * b.R - dx * dx));
                Fx.I.Burst(new Vector2(x, cut), LaserColor, 3, 7f, 0.15f, 0.3f, null, 2f);
                Fx.I.Flash(new Vector2(x, cut), Color.white, 0.9f, 0.08f);
                Sfx.I.PlayHit();
            }
            if (b.Hp <= 0) Break(b);
        }
    }

    // ---------------- shield ----------------

    public bool TryShield()
    {
        if (!Running || !Meta.Skill[1] || !ShieldReady) return false;
        _shieldHits = 0;
        _shieldT = ShieldTime;
        _shield.gameObject.SetActive(true);
        var c = new Vector2(_cannonX, _ground + 0.75f);
        Fx.I.Ring(c, ShieldColor, ShieldR * 2.6f, 0.45f);
        Fx.I.Flash(c, ShieldColor, 4f, 0.3f);
        Fx.I.Burst(c, ShieldColor, 16, 7f, 0.2f, 0.5f, Art.Star, 0f);
        Fx.I.Text(c + new Vector2(0, 2.1f), L.T("fx_shield"), ShieldColor, 1.2f, 0.9f);
        Sfx.I.Play(Sfx.I.Whoosh, 0.9f, 0.8f);
        Sfx.I.Play(Sfx.I.Merge, 0.6f, 1.4f);
        Haptics.Buzz(35);
        return true;
    }

    void UpdateShield(float dt)
    {
        if (_shieldT <= 0) return;
        _shieldT -= dt;
        var c = new Vector2(_cannonX, _ground + 0.75f);
        if (_shieldT <= 0)
        {
            _shield.gameObject.SetActive(false);
            Fx.I.Ring(c, ShieldColor, ShieldR * 2.2f, 0.3f);
            Fx.I.Burst(c, ShieldColor, 14, 6f, 0.18f, 0.4f, null, 0f);
            Sfx.I.Play(Sfx.I.Pop, 0.6f, 0.7f);
            return;
        }
        _shieldHit = Mathf.Max(0f, _shieldHit - dt);
        bool vis = _shieldT > 1.2f || Mathf.Repeat(_shieldT, 0.2f) > 0.08f; // blink before it ends
        float pulse = 1f + 0.04f * Mathf.Sin(Time.time * 8f) + _shieldHit * 0.5f;
        _shield.position = c;
        _shield.localScale = Vector3.one * ShieldR * 2f * pulse;
        float ripple = Mathf.Repeat(Time.time * 0.8f, 1f);
        _sRing2.transform.localScale = Vector3.one * Mathf.Lerp(0.55f, 1f, ripple);
        _sRing2.color = new Color(1, 1, 1, vis ? 0.5f * (1f - ripple) : 0f);
        _sRing.color = vis ? Color.Lerp(ShieldColor, Color.white, _shieldHit * 5f) : new Color(1, 1, 1, 0);
        _sFill.color = new Color(ShieldColor.r, ShieldColor.g, ShieldColor.b, vis ? 0.14f + _shieldHit : 0f);
        _sGlow.color = new Color(ShieldColor.r, ShieldColor.g, ShieldColor.b, vis ? 0.4f + 0.1f * Mathf.Sin(Time.time * 6f) : 0f);

        // push balls out and bounce them up, away from the cannon
        float sr = ShieldR * pulse;
        foreach (var b in _balls)
        {
            if (!b.Alive || b.Decor) continue;
            Vector2 d = b.Pos - c;
            float lim = sr + b.R * 0.9f;
            if (d.sqrMagnitude > lim * lim) continue;
            Vector2 dir = d.sqrMagnitude > 1e-4f ? d.normalized : Vector2.up;
            b.Pos = c + dir * (lim + 0.02f);
            float sx = Mathf.Abs(dir.x) < 0.3f ? (dir.x < 0 ? -0.3f : 0.3f) : dir.x;
            b.Vel = new Vector2(sx * 6f, Mathf.Max(BounceV(b.Value) * 0.85f, b.Vel.y));
            b.OnHit();
            Vector2 at = c + dir * sr;
            Fx.I.Ring(at, ShieldColor, 1.4f, 0.3f);
            Fx.I.Flash(at, Color.white, 1.4f, 0.12f);
            Fx.I.Burst(at, ShieldColor, 6, 5f, 0.14f, 0.3f, null, 0f);
            Sfx.I.Play(Sfx.I.Hit, 0.9f, 0.6f);
            Haptics.Buzz(15);
            _shieldHit = 0.15f;
        }
    }

    // ---------------- blades ----------------

    void LaunchBlades()
    {
        var m = Muzzle;
        for (int k = -1; k <= 1; k++)
        {
            float a = k * 22f * Mathf.Deg2Rad;
            var sr = Art.SR("blade", Art.Blade, Art.Hex("E8FAFF"), 58, transform);
            var g = Art.SR("glow", Art.Glow, new Color(BladeColor.r, BladeColor.g, BladeColor.b, 0.55f), 57, sr.transform);
            g.transform.localScale = Vector3.one * 2.2f;
            var core = Art.SR("hub", Art.Circle, BladeColor, 59, sr.transform);
            core.transform.localScale = Vector3.one * 0.3f;
            sr.transform.localScale = Vector3.one * 0.85f;
            var bl = new BladeObj { T = sr.transform, Pos = m, Vel = new Vector2(Mathf.Sin(a), Mathf.Cos(a)) * BladeSpeed, Left = BladePierce };
            sr.transform.position = m;
            _blades.Add(bl);
        }
        Fx.I.Flash(m, BladeColor, 2.5f, 0.2f);
        Fx.I.Burst(m, BladeColor, 10, 6f, 0.16f, 0.35f, null, 0f);
        Sfx.I.Play(Sfx.I.Whoosh, 0.9f, 1.5f);
        _recoil = 1f;
    }

    void UpdateBlades(float dt)
    {
        if (Meta.Skill[2])
        {
            _bladeT -= dt;
            if (_bladeT <= 0f) { _bladeT = BladeEvery; LaunchBlades(); }
        }
        for (int i = _blades.Count - 1; i >= 0; i--)
        {
            var bl = _blades[i];
            bl.Pos += bl.Vel * dt;
            if (Mathf.Abs(bl.Pos.x) > _halfW - BladeR) { bl.Pos.x = Mathf.Sign(bl.Pos.x) * (_halfW - BladeR); bl.Vel.x = -bl.Vel.x; }
            bl.T.position = bl.Pos;
            bl.T.Rotate(0, 0, -1300f * dt);
            Fx.I.Burst(bl.Pos, BladeColor, 1, 0.6f, 0.16f, 0.22f, null, 0f); // trail

            bool dead = bl.Pos.y > _top + 1.5f;
            for (int j = 0; j < _balls.Count && !dead; j++)
            {
                var b = _balls[j];
                if (!b.Alive || b.Decor || bl.Hit.Contains(b) || b.Pos.y - b.R > _top) continue;
                float rr = b.R + BladeR;
                if ((b.Pos - bl.Pos).sqrMagnitude > rr * rr) continue;
                bl.Hit.Add(b);
                Vector2 at = b.Pos;
                Fx.I.Flash(at, Color.white, b.R * 3f, 0.12f);
                Fx.I.Burst(at, BladeColor, 10, 9f, 0.16f, 0.35f, Art.Star, 0f);
                Fx.I.Shake(0.15f);
                Sfx.I.Play(Sfx.I.Whoosh, 0.6f, 1.9f);
                Haptics.Buzz(12);
                Break(b); // the saw shreds the ball's armour: it splits at once
                // the fresh halves are not cut again by the same saw
                for (int q = j + 1; q < _balls.Count; q++) bl.Hit.Add(_balls[q]);
                if (--bl.Left <= 0) dead = true;
            }
            if (dead)
            {
                if (bl.Pos.y <= _top) Fx.I.Burst(bl.Pos, BladeColor, 8, 5f, 0.14f, 0.3f, null, 6f);
                Destroy(bl.T.gameObject);
                _blades.RemoveAt(i);
            }
        }
    }

    void UpdateSkills(float dt)
    {
        if (!Running) return;
        if (AutoPlay) { TryLaser(); TryShield(); }
        UpdateLaser(dt);
        UpdateShield(dt);
        UpdateBlades(dt);
    }
}
