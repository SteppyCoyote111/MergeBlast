using System;
using System.Collections.Generic;
using UnityEngine;
using UnityEngine.InputSystem;

public class Battle : MonoBehaviour
{
    public static Battle I;

    public struct Stats { public int Popped, Merges, Bombs, Biggest, Coins; public float Time; public bool Win; }
    public Stats S;

    public event Action<int, Vector2> OnCoins;     // amount, world pos
    public event Action<int> OnHearts;
    public event Action<Vector2, int, int> OnMerge; // pos, value, mult
    public event Action<Vector2> OnBomb;
    public event Action OnFirstBomb;
    public event Action<bool> OnEnd;

    public bool Running;
    public int Hearts;
    public float Progress => _initialWork <= 0 ? 0 : Mathf.Clamp01(1f - RemainingWork() / _initialWork);
    public bool Touched;

    readonly List<Ball> _balls = new List<Ball>();
    readonly List<Transform> _bullets = new List<Transform>();
    readonly Stack<Transform> _bulletPool = new Stack<Transform>();

    // Spawn schedule: (time, value); value -1 = bomb
    static readonly (float t, int v)[] Wave =
    {
        (0.5f, 8), (3.5f, 16), (8f, 8), (10f, -1), (12f, 32), (17f, 16), (21f, 16),
        (26f, 64), (31f, -1), (33f, 8), (37f, 32), (42f, 16), (46f, 32), (50f, -1), (52f, 64),
    };
    int _spawnIdx;
    float _time, _fireT, _invuln, _endT;
    float _initialWork, _coinFrac;
    bool _ending, _bombSeen;

    float _halfW, _top, _ground;
    const float G = 14f;

    // cannon
    Transform _cannon, _barrel, _wheelL, _wheelR;
    SpriteRenderer _muzzle, _cannonBody;
    float _cannonX, _targetX, _grabPointer, _grabCannon, _recoil;
    bool _pressed;
    Camera _cam;

    void Awake()
    {
        I = this;
        _cam = Camera.main;
        BuildWorld();
    }

    void Bounds()
    {
        _halfW = _cam.orthographicSize * _cam.aspect;
        _top = _cam.orthographicSize;
        _ground = -_cam.orthographicSize + 1.7f;
    }

    void BuildWorld()
    {
        Bounds();
        var bg = Art.SR("Background", Art.Bg, Color.white, -100, transform);
        bg.transform.localScale = new Vector3(400f, _top * 2.2f, 1);
        // decorative dots
        for (int i = 0; i < 26; i++)
        {
            var d = Art.SR("dot", Art.Glow, new Color(1, 1, 1, UnityEngine.Random.Range(0.03f, 0.09f)), -90, transform);
            d.transform.position = new Vector3(UnityEngine.Random.Range(-6f, 6f), UnityEngine.Random.Range(-6f, 10f), 0);
            d.transform.localScale = Vector3.one * UnityEngine.Random.Range(0.6f, 2.4f);
        }
        var ground = Art.SR("Ground", Art.Pixel, Art.Hex("140E33"), -50, transform);
        ground.transform.position = new Vector3(0, _ground - 3f, 0);
        ground.transform.localScale = new Vector3(40f, 6f, 1);
        var line = Art.SR("GroundLine", Art.Pixel, Art.Hex("6C5CE7"), -49, transform);
        line.transform.position = new Vector3(0, _ground - 0.04f, 0);
        line.transform.localScale = new Vector3(40f, 0.08f, 1);

        // cannon
        _cannon = new GameObject("Cannon").transform;
        _cannon.SetParent(transform, false);
        _barrel = Art.SR("barrel", Art.Rounded, Art.Hex("E9E6FF"), 30, _cannon).transform;
        var bsr = _barrel.GetComponent<SpriteRenderer>();
        bsr.drawMode = SpriteDrawMode.Sliced; bsr.size = new Vector2(0.42f, 1.05f);
        var tip = Art.SR("tip", Art.Rounded, Art.Gold, 31, _barrel);
        tip.drawMode = SpriteDrawMode.Sliced; tip.size = new Vector2(0.5f, 0.22f);
        tip.transform.localPosition = new Vector3(0, 0.45f, 0);
        _muzzle = Art.SR("muzzle", Art.Glow, new Color(1f, 0.9f, 0.5f, 0f), 32, _barrel);
        _muzzle.transform.localPosition = new Vector3(0, 0.75f, 0);
        _muzzle.transform.localScale = Vector3.one * 0.9f;
        _cannonBody = Art.SR("body", Art.Rounded, Art.Blue, 33, _cannon);
        _cannonBody.drawMode = SpriteDrawMode.Sliced; _cannonBody.size = new Vector2(1.35f, 0.62f);
        _cannonBody.transform.localPosition = new Vector3(0, 0.55f, 0);
        var stripe = Art.SR("stripe", Art.Rounded, Art.Hex("7FB2FF"), 34, _cannonBody.transform);
        stripe.drawMode = SpriteDrawMode.Sliced; stripe.size = new Vector2(1.1f, 0.14f);
        stripe.transform.localPosition = new Vector3(0, 0.12f, 0);
        _wheelL = MakeWheel(-0.42f);
        _wheelR = MakeWheel(0.42f);
        _barrel.localPosition = new Vector3(0, 0.95f, 0);
        _cannon.position = new Vector3(0, _ground, 0);
    }

    Transform MakeWheel(float x)
    {
        var w = Art.SR("wheel", Art.Circle, Art.Hex("2A2160"), 35, _cannon);
        w.transform.localPosition = new Vector3(x, 0.26f, 0);
        w.transform.localScale = Vector3.one * 0.52f;
        var hub = Art.SR("hub", Art.Rounded, Art.Hex("9C8CFF"), 36, w.transform);
        hub.drawMode = SpriteDrawMode.Sliced; hub.size = new Vector2(0.75f, 0.18f);
        return w.transform;
    }

    // ---------------- lifecycle ----------------

    public void Begin()
    {
        Clear();
        Bounds();
        S = new Stats();
        Running = true; _ending = false; _bombSeen = false; Touched = false;
        Hearts = 3; OnHearts?.Invoke(Hearts);
        _spawnIdx = 0; _time = 0; _fireT = 0; _invuln = 0; _coinFrac = 0;
        _cannonX = _targetX = 0;
        _cannon.gameObject.SetActive(true);
        _initialWork = 0;
        foreach (var w in Wave) if (w.v > 0) _initialWork += FullWork(w.v);
        Game.TimeScaleTarget = 1f; Time.timeScale = 1f;
    }

    public void Attract()
    {
        Clear();
        Bounds();
        Running = false;
        _cannon.gameObject.SetActive(true);
        _cannon.position = new Vector3(0, _ground, 0);
        int[] vals = { 2, 8, 32, 4, 16 };
        for (int i = 0; i < vals.Length; i++)
        {
            var b = Spawn(vals[i], new Vector2(-_halfW + 1.2f + i * (_halfW * 2 - 2.4f) / 4f, _ground + 3f + i * 1.3f), new Vector2((i % 2 == 0 ? 1 : -1) * 1.6f, 0));
            b.Decor = true;
        }
    }

    public void Clear()
    {
        KillHeart();
        foreach (var b in _balls) b.Destroy();
        _balls.Clear();
        foreach (var t in _bullets) { t.gameObject.SetActive(false); _bulletPool.Push(t); }
        _bullets.Clear();
        Fx.I.Clear();
    }

    // ---------------- helpers ----------------

    float Hp(int v) => Ball.HpFor(v, Meta.HpScale);
    float FullWork(int v) => v < 2 ? 0 : Hp(v) + 2f * FullWork(v / 2);
    float RemainingWork()
    {
        float w = 0;
        foreach (var b in _balls) if (!b.IsBomb && b.Alive) w += b.Hp + 2f * FullWork(b.Value / 2);
        for (int i = _spawnIdx; i < Wave.Length; i++) if (Wave[i].v > 0) w += FullWork(Wave[i].v);
        return w;
    }

    float BounceV(int v, bool bomb) => Mathf.Sqrt(2f * G * (bomb ? 8.5f : 6.2f + 0.7f * Art.Log2(v)));

    Ball Spawn(int v, Vector2 pos, Vector2 vel, bool bomb = false)
    {
        var b = new Ball(v, bomb, transform);
        if (!bomb) b.SetValue(v, Meta.HpScale);
        b.Pos = pos; b.Vel = vel;
        b.MergeCd = 0.6f;
        _balls.Add(b);
        b.Tick(0);
        return b;
    }

    void AddCoins(float amount, Vector2 pos)
    {
        _coinFrac += amount;
        int n = Mathf.FloorToInt(_coinFrac);
        if (n <= 0) return;
        _coinFrac -= n;
        S.Coins += n;
        OnCoins?.Invoke(n, pos);
    }

    // ---------------- update ----------------

    void Update()
    {
        if (Game.Paused) return;
        Bounds();
        float dt = Mathf.Min(Time.deltaTime, 1f / 30f);
        if (Running) { HandleInput(dt); SpawnTick(); _time += dt; }
        else if (!_ending) { _pressed = false; }

        UpdateCannon(dt);
        UpdateBullets(dt);
        UpdateBalls(dt);
        UpdateHeart(dt);
        if (Running) { Merges(); Bombs(); CannonHits(); CheckWin(); }

        if (_ending)
        {
            _endT -= Time.unscaledDeltaTime;
            if (_endT <= 0f) { _ending = false; Game.TimeScaleTarget = 1f; Time.timeScale = 1f; OnEnd?.Invoke(S.Win); }
        }
    }

    void HandleInput(float dt)
    {
        var p = Pointer.current;
        bool raw = AutoPlay || (p != null && p.press.isPressed);
        // a press that starts on the top HUD strip (pause button) never steers the cannon
        if (raw && !_pressed && !_block && !AutoPlay && p.position.ReadValue().y > Screen.height * 0.86f) _block = true;
        if (!raw) _block = false;
        bool down = raw && !_block;
        if (down)
        {
            float wx = AutoPlay ? AutoTarget() : _cam.ScreenToWorldPoint(p.position.ReadValue()).x;
            if (!_pressed) { _grabPointer = wx; _grabCannon = _cannonX; Touched = true; }
            _targetX = _grabCannon + (wx - _grabPointer) * 1.25f;
            _targetX = Mathf.Clamp(_targetX, -_halfW + 0.7f, _halfW - 0.7f);
            // re-anchor at edges so reversing direction responds instantly
            if (Mathf.Abs(_targetX) >= _halfW - 0.71f) { _grabPointer = wx; _grabCannon = _targetX; }

            _fireT += dt;
            float interval = 1f / Meta.FireRate;
            int guard = 0;
            while (_fireT >= interval && guard++ < 4) { _fireT -= interval; Fire(); }
        }
        else _fireT = Mathf.Min(_fireT, 1f / Meta.FireRate);
        _pressed = down;
    }

    bool _block;
    public void ResetInput() { _pressed = false; _block = true; }

    public static bool AutoPlay; // debug: lets the editor test battles hands-free
    float AutoTarget()
    {
        Ball best = null;
        foreach (var b in _balls) if (b.Alive && !b.IsBomb && b.Pos.y < _top - 1f && (best == null || b.Pos.y < best.Pos.y)) best = b;
        float x = best != null ? best.Pos.x + best.Vel.x * 0.3f : 0f;
        if (!_pressed) return x;
        return _grabPointer + (x - _grabCannon) / 1.25f;
    }

    void Fire()
    {
        Transform t;
        if (_bulletPool.Count > 0) { t = _bulletPool.Pop(); t.gameObject.SetActive(true); }
        else
        {
            var sr = Art.SR("bullet", Art.Capsule, Art.Hex("FFF1B8"), 40, transform);
            var g = Art.SR("g", Art.Glow, new Color(1f, 0.8f, 0.3f, 0.5f), 39, sr.transform);
            g.transform.localScale = new Vector3(2.2f, 1.2f, 1);
            t = sr.transform;
        }
        float spread = (S.Popped + _bullets.Count) % 2 == 0 ? -0.1f : 0.1f;
        t.position = new Vector3(_cannonX + spread, _ground + 1.6f, 0);
        float dmgScale = Mathf.Lerp(0.55f, 0.8f, Mathf.Clamp01((Meta.Damage - 1f) / 3f));
        t.localScale = new Vector3(dmgScale, dmgScale, 1);
        _bullets.Add(t);
        _recoil = 1f;
        Sfx.I.PlayShot();
    }

    void UpdateCannon(float dt)
    {
        float prev = _cannonX;
        if (Running) _cannonX = Mathf.Lerp(_cannonX, _targetX, 1f - Mathf.Exp(-22f * dt));
        float vx = (_cannonX - prev) / Mathf.Max(dt, 1e-4f);
        _cannon.position = new Vector3(_cannonX, _ground, 0);
        _cannon.localRotation = Quaternion.Euler(0, 0, Mathf.Clamp(-vx * 0.6f, -8f, 8f));
        _wheelL.Rotate(0, 0, -vx * dt * 220f);
        _wheelR.Rotate(0, 0, -vx * dt * 220f);
        _recoil = Mathf.MoveTowards(_recoil, 0, dt * 14f);
        _barrel.localPosition = new Vector3(0, 0.95f - _recoil * 0.12f, 0);
        _muzzle.color = new Color(1f, 0.9f, 0.5f, _recoil * 0.8f);
        if (_invuln > 0)
        {
            _invuln -= dt;
            bool vis = Mathf.Repeat(_invuln, 0.16f) > 0.08f;
            _cannonBody.color = vis ? Art.Red : Art.Blue;
        }
        else _cannonBody.color = Art.Blue;
    }

    void UpdateBullets(float dt)
    {
        float dmg = Meta.Damage;
        for (int i = _bullets.Count - 1; i >= 0; i--)
        {
            var t = _bullets[i];
            Vector3 p = t.position + Vector3.up * 26f * dt;
            t.position = p;
            bool dead = p.y > _top + 1f;
            if (!dead)
            {
                for (int j = 0; j < _balls.Count; j++)
                {
                    var b = _balls[j];
                    if (!b.Alive || b.Decor) continue;
                    float rr = b.R + 0.12f;
                    if (((Vector2)p - b.Pos).sqrMagnitude < rr * rr)
                    {
                        dead = true;
                        HitBall(b, dmg, p);
                        break;
                    }
                }
            }
            if (dead) { t.gameObject.SetActive(false); _bullets.RemoveAt(i); _bulletPool.Push(t); }
        }
    }

    void HitBall(Ball b, float dmg, Vector2 at)
    {
        b.OnHit();
        Fx.I.Burst(at, Color.white, 2, 4f, 0.12f, 0.25f, null, 0f);
        if (b.IsBomb)
        {
            b.Vel.y = Mathf.Min(b.Vel.y + 0.6f, 9f); // shooting a bomb juggles it
            Sfx.I.Play(Sfx.I.Hit, 0.4f, 0.6f);
            return;
        }
        b.Vel.y = Mathf.Min(b.Vel.y + 0.12f, BounceV(b.Value, false));
        b.Hp -= dmg;
        Sfx.I.PlayHit();
        if (b.Hp <= 0) Break(b);
    }

    void Break(Ball b)
    {
        b.Alive = false;
        var c = Art.ForValue(b.Value);
        S.Popped++;
        AddCoins(b.Value * b.Mult * Meta.CoinMult / CoinDiv, b.Pos);
        if (Running && Hearts < 3 && _heart == null && UnityEngine.Random.value < HeartChance) DropHeart(b.Pos);
        Fx.I.Burst(b.Pos, c, 8 + Art.Log2(b.Value) * 2, 7f + b.R * 3f, 0.25f + b.R * 0.15f, 0.6f);
        Fx.I.Ring(b.Pos, c, b.R * 2.2f);
        Fx.I.Flash(b.Pos, Color.white, b.R * 3f, 0.15f);
        Sfx.I.Play(Sfx.I.Pop, 0.8f, 1.6f - Art.Log2(b.Value) * 0.1f);
        if (b.Value >= 32) Fx.I.Shake(0.12f + b.R * 0.05f);
        if (b.Value > 2)
        {
            int half = b.Value / 2;
            for (int s = -1; s <= 1; s += 2)
            {
                var k = Spawn(half, b.Pos + new Vector2(s * b.R * 0.5f, 0), new Vector2(s * UnityEngine.Random.Range(2.0f, 2.6f), 7f));
                k.Mult = b.Mult; k.RefreshMult();
                k.MergeCd = 0.9f;
            }
        }
        b.Destroy();
    }

    void SpawnTick()
    {
        while (_spawnIdx < Wave.Length && _time >= Wave[_spawnIdx].t)
        {
            var w = Wave[_spawnIdx++];
            bool bomb = w.v < 0;
            float r = bomb ? 0.75f : Ball.RadiusFor(w.v);
            // drop in from the hidden zone above the screen:
            // every 3rd ball falls from the middle, the rest arc in from the left/right corners
            float x, vx;
            float edge = _halfW - r - 0.2f;
            if (_spawnIdx % 3 == 0)
            {
                x = UnityEngine.Random.Range(-1.8f, 1.8f);
                vx = (x < 0 ? 1f : -1f) * UnityEngine.Random.Range(0.8f, 1.4f);
            }
            else
            {
                float side = (_spawnIdx % 2 == 0) ? -1f : 1f;
                x = side * UnityEngine.Random.Range(edge - 1.2f, edge);
                vx = -side * UnityEngine.Random.Range(1.8f, 2.6f);
            }
            var b = Spawn(bomb ? 0 : w.v, new Vector2(x, _top + r + 0.3f), new Vector2(vx, -1f), bomb);
            if (bomb && !_bombSeen) { _bombSeen = true; OnFirstBomb?.Invoke(); }
        }
    }

    void UpdateBalls(float dt)
    {
        for (int i = _balls.Count - 1; i >= 0; i--)
        {
            var b = _balls[i];
            if (!b.Alive) { _balls.RemoveAt(i); continue; }
            b.MergeCd -= dt;
            b.Hot -= dt;
            b.Vel.y -= G * dt;
            b.Pos += b.Vel * dt;
            if (b.Pos.y - b.R < _ground)
            {
                b.Pos.y = _ground + b.R;
                b.Vel.y = BounceV(b.Value, b.IsBomb);
                b.OnBounce();
            }
            if (b.Entering) { if (Mathf.Abs(b.Pos.x) < _halfW - b.R) b.Entering = false; }
            else if (b.Pos.x - b.R < -_halfW) { b.Pos.x = -_halfW + b.R; b.Vel.x = Mathf.Abs(b.Vel.x); }
            if (b.Pos.x + b.R > _halfW) { b.Pos.x = _halfW - b.R; b.Vel.x = -Mathf.Abs(b.Vel.x); }
            // keep a minimum horizontal drift
            if (Mathf.Abs(b.Vel.x) < 1.2f) b.Vel.x = Mathf.Sign(b.Vel.x == 0 ? 1 : b.Vel.x) * Mathf.MoveTowards(Mathf.Abs(b.Vel.x), 1.2f, dt * 2f);
            if (Mathf.Abs(b.Vel.x) > 3f) b.Vel.x = Mathf.MoveTowards(b.Vel.x, Mathf.Sign(b.Vel.x) * 3f, dt * 3f);
            b.Tick(dt);
        }
    }

    // Equal numbers touching -> merge into double. Bad for progress, good for coins.
    void Merges()
    {
        for (int i = 0; i < _balls.Count; i++)
        {
            var a = _balls[i];
            if (!a.Alive || a.IsBomb || a.MergeCd > 0 || a.Value >= 1024) continue;
            for (int j = i + 1; j < _balls.Count; j++)
            {
                var b = _balls[j];
                if (!b.Alive || b.IsBomb || b.MergeCd > 0 || b.Value != a.Value) continue;
                float rr = (a.R + b.R) * 0.85f;
                if ((a.Pos - b.Pos).sqrMagnitude > rr * rr) continue;

                Vector2 pos = (a.Pos + b.Pos) * 0.5f;
                Vector2 vel = (a.Vel + b.Vel) * 0.5f;
                int mult = 1; // merging no longer multiplies coins
                b.Alive = false; b.Destroy();
                a.SetValue(a.Value * 2, Meta.HpScale);
                a.Mult = mult; a.RefreshMult();
                a.Pos = pos; a.Vel = new Vector2(vel.x, Mathf.Max(vel.y, 5f));
                a.MergeCd = 0.5f; a.Hot = 1.8f;
                a.OnHit();
                S.Merges++;
                S.Biggest = Mathf.Max(S.Biggest, a.Value);
                var c = Art.ForValue(a.Value);
                Fx.I.Ring(pos, Art.Gold, a.R * 3.2f, 0.45f);
                Fx.I.Burst(pos, Art.Gold, 14, 8f, 0.25f, 0.7f, Art.Star, 4f);
                Fx.I.Flash(pos, c, a.R * 4f, 0.3f);
                Fx.I.Text(pos + Vector2.up * (a.R + 0.3f), L.T("fx_merge"), Art.Gold, 1.1f);
                Fx.I.Shake(0.2f);
                Fx.I.HitStop(0.06f);
                Sfx.I.Play(Sfx.I.Merge, 0.8f, 0.8f + Art.Log2(a.Value) * 0.06f);
                OnMerge?.Invoke(pos, a.Value, mult);
                break;
            }
        }
    }

    // Twist: a freshly merged ("hot") ball touching a bomb detonates it.
    void Bombs()
    {
        for (int i = 0; i < _balls.Count; i++)
        {
            var bomb = _balls[i];
            if (!bomb.Alive || !bomb.IsBomb) continue;
            for (int j = 0; j < _balls.Count; j++)
            {
                var b = _balls[j];
                if (!b.Alive || b.IsBomb || b.Hot <= 0) continue;
                float rr = bomb.R + b.R;
                if ((bomb.Pos - b.Pos).sqrMagnitude < rr * rr) { Explode(bomb); break; }
            }
        }
    }

    const float CoinDiv = 10f;
    float SubtreeCoins(int v) => v < 2 ? 0 : v / CoinDiv + 2f * SubtreeCoins(v / 2);

    void Explode(Ball bomb)
    {
        if (!bomb.Alive) return;
        bomb.Alive = false;
        Vector2 c = bomb.Pos;
        const float R = 3.6f;
        S.Bombs++;
        int killed = 0;
        foreach (var b in _balls.ToArray())
        {
            if (!b.Alive || b == bomb) continue;
            if ((b.Pos - c).magnitude > R + b.R) continue;
            if (b.IsBomb) { Tween.Delay(0.15f, () => Explode(b), true); continue; }
            b.Alive = false;
            killed++;
            S.Popped++;
            AddCoins(SubtreeCoins(b.Value) * b.Mult * Meta.CoinMult * 2f, b.Pos);
            Fx.I.Burst(b.Pos, Art.ForValue(b.Value), 14, 10f, 0.35f, 0.8f);
            b.Destroy();
        }
        Fx.I.Ring(c, Art.Hex("FF8A3D"), R * 2f, 0.5f);
        Fx.I.Ring(c, Color.white, R * 1.3f, 0.3f);
        Fx.I.Flash(c, Art.Hex("FFD27A"), R * 3f, 0.4f);
        Fx.I.Burst(c, Art.Hex("FF8A3D"), 30, 14f, 0.45f, 0.9f);
        Fx.I.Burst(c, Art.Hex("34324A"), 12, 9f, 0.35f, 0.9f);
        Fx.I.Text(c + Vector2.up * 1.2f, L.T(killed > 0 ? "fx_boom2" : "fx_boom"), Art.Hex("FF8A3D"), 1.4f, 1.2f);
        Fx.I.Shake(0.6f);
        Fx.I.HitStop(0.12f);
        Sfx.I.Play(Sfx.I.Boom, 1f, 1f);
        bomb.Destroy();
        OnBomb?.Invoke(c);
    }

    public static bool GodMode; // debug
    // ---------------- heart drop (rare extra life) ----------------

    public static float HeartChance = 0.03f; // per broken ball, only while the player is hurt
    Transform _heart;
    Vector2 _heartPos, _heartVel;
    float _heartLife;

    void DropHeart(Vector2 pos)
    {
        var sr = Art.SR("heartDrop", Art.Heart, Art.Red, 46, transform);
        var g = Art.SR("glow", Art.Glow, new Color(1f, 0.3f, 0.45f, 0.55f), 45, sr.transform);
        g.transform.localScale = Vector3.one * 2.4f;
        _heart = sr.transform;
        _heartPos = pos;
        _heartVel = new Vector2(UnityEngine.Random.Range(-1.5f, 1.5f), 6f);
        _heartLife = 6f;
        _heart.position = pos;
        Fx.I.Flash(pos, new Color(1f, 0.4f, 0.5f), 2.2f, 0.2f);
        Sfx.I.Play(Sfx.I.Merge, 0.6f, 1.5f);
    }

    void KillHeart()
    {
        if (_heart != null) Destroy(_heart.gameObject);
        _heart = null;
    }

    void UpdateHeart(float dt)
    {
        if (_heart == null) return;
        _heartVel.y -= G * 0.5f * dt;
        _heartPos += _heartVel * dt;
        float floor = _ground + 0.45f;
        if (_heartPos.y < floor)
        {
            _heartPos.y = floor;
            _heartVel.y = _heartVel.y < -1.5f ? -_heartVel.y * 0.45f : 0f;
            _heartVel.x *= 0.6f;
        }
        float wall = _halfW - 0.5f;
        if (Mathf.Abs(_heartPos.x) > wall) { _heartPos.x = Mathf.Sign(_heartPos.x) * wall; _heartVel.x = -_heartVel.x; }
        _heartLife -= dt;

        bool visible = _heartLife > 1.5f || Mathf.Repeat(_heartLife, 0.2f) > 0.1f; // blink before vanishing
        float pulse = 1f + 0.12f * Mathf.Sin(Time.time * 10f);
        _heart.position = _heartPos;
        _heart.localScale = Vector3.one * (visible ? 0.9f * pulse : 0f);

        if (Running && Mathf.Abs(_heartPos.x - _cannonX) < 1f && _heartPos.y < _ground + 1.7f)
        {
            Hearts = Mathf.Min(3, Hearts + 1);
            OnHearts?.Invoke(Hearts);
            Fx.I.Burst(_heartPos, Art.Red, 16, 7f, 0.25f);
            Fx.I.Ring(_heartPos, Art.Red, 1.8f);
            Fx.I.Text(_heartPos + Vector2.up * 1.1f, L.T("fx_heart"), Art.Red, 1.2f);
            Sfx.I.Play(Sfx.I.Buy, 0.9f, 1.25f);
            KillHeart();
        }
        else if (_heartLife <= 0f)
        {
            Fx.I.Burst(_heartPos, Art.Red, 6, 3f, 0.15f);
            KillHeart();
        }
    }

    void CannonHits()
    {
        if (_invuln > 0 || GodMode) return;
        Vector2 cMin = new Vector2(_cannonX - 0.65f, _ground), cMax = new Vector2(_cannonX + 0.65f, _ground + 1.3f);
        foreach (var b in _balls)
        {
            if (!b.Alive || b.IsBomb) continue;
            Vector2 q = new Vector2(Mathf.Clamp(b.Pos.x, cMin.x, cMax.x), Mathf.Clamp(b.Pos.y, cMin.y, cMax.y));
            if ((q - b.Pos).sqrMagnitude < b.R * b.R * 0.8f)
            {
                Hearts--;
                _invuln = 1.6f;
                b.Vel = new Vector2(Mathf.Sign(b.Pos.x - _cannonX) * 3f, BounceV(b.Value, false));
                Fx.I.Shake(0.7f);
                Fx.I.HitStop(0.15f);
                Fx.I.Burst(new Vector2(_cannonX, _ground + 0.8f), Art.Red, 16, 8f, 0.3f);
                Sfx.I.Play(Sfx.I.Hurt, 1f);
                OnHearts?.Invoke(Hearts);
                if (Hearts <= 0) End(false);
                break;
            }
        }
    }

    void CheckWin()
    {
        if (_spawnIdx < Wave.Length) return;
        foreach (var b in _balls) if (b.Alive && !b.IsBomb) return;
        foreach (var b in _balls.ToArray()) if (b.Alive && b.IsBomb) { Fx.I.Burst(b.Pos, Color.white, 10, 5f, 0.2f); b.Destroy(); }
        End(true);
    }

    void End(bool win)
    {
        Running = false;
        S.Win = win;
        S.Time = _time;
        _ending = true;
        _endT = win ? 0.9f : 1.2f;
        Game.TimeScaleTarget = 0.35f;
        Time.timeScale = 0.35f;
        Sfx.I.Play(win ? Sfx.I.Win : Sfx.I.Lose, 0.9f);
        if (!win) { _cannon.gameObject.SetActive(true); Fx.I.Burst(_cannon.position + Vector3.up * 0.6f, Art.Blue, 24, 10f, 0.35f, 1f); }
    }
}
