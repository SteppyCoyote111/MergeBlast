using System;
using UnityEngine;

// Composes the battle systems, runs them in a fixed order each frame and owns the battle lifecycle.
public class Battle : MonoBehaviour
{
    static readonly int[] AttractValues = { 2, 8, 32, 4, 16 };

    Field _field;
    ArenaView _arena;
    BallRegistry _balls;
    BallPhysics _physics;
    WaveSpawner _spawner;
    BallBreaker _breaker;
    BallMerger _merger;
    Lives _lives;
    CoinPurse _purse;
    TurboBuff _turbo;
    IceSlow _ice;
    Cannon _cannon;
    CannonInput _input;
    Gun _gun;
    CannonContact _contact;
    Shield _shield;
    PickupSystem _pickups;
    BattleFeedback _feedback;
    float _time, _initialWork, _endTimer;
    bool _ending;

    public event Action<int, Vector2> CoinsEarned; // amount, world position
    public event Action<int> HeartsChanged;
    public event Action Merged;
    public event Action FirstIce;
    public event Action<bool> Ended;               // win?

    public BattleStats Stats { get; private set; } = new BattleStats();
    public bool Running { get; private set; }
    public bool Touched => _input.Touched;
    public LaserSkill Laser { get; private set; }
    public BladeSkill Blades { get; private set; }

    public float Progress => _initialWork <= 0f ? 0f : Mathf.Clamp01(1f - (_balls.RemainingWork() + _spawner.RemainingWork()) / _initialWork);

    void Awake()
    {
        var root = transform;
        _field = new Field(Camera.main);
        _arena = new ArenaView(root, _field);
        _balls = new BallRegistry(root);
        _physics = new BallPhysics(_balls, _field);
        _spawner = new WaveSpawner(_balls, _field);
        _breaker = new BallBreaker(_balls);
        _merger = new BallMerger(_balls);
        _lives = new Lives();
        _purse = new CoinPurse();
        _turbo = new TurboBuff();
        _ice = new IceSlow(_balls, _field);
        _cannon = new Cannon(_field, root);
        _input = new CannonInput(_field, _cannon, _balls);
        _gun = new Gun(_balls, _breaker, _cannon, _field, root);
        _contact = new CannonContact(_balls, _cannon, _field, _lives);
        _shield = new Shield(_balls, _cannon, root);
        _pickups = new PickupSystem(_field, _cannon, _lives, _shield, root);
        Laser = new LaserSkill(_balls, _breaker, _cannon, _field, root);
        Blades = new BladeSkill(_balls, _breaker, _cannon, _field, root);
        _feedback = new BattleFeedback(_breaker, _merger, _contact, _cannon);
        Wire();
    }

    void Wire()
    {
        _breaker.Broken += OnBroken;
        _merger.Merged += b => { Stats.Merges++; Stats.Biggest = Mathf.Max(Stats.Biggest, b.Value); Merged?.Invoke(); };
        _lives.Changed += n => { HeartsChanged?.Invoke(n); if (n <= 0 && Running) End(false); };
        _purse.Earned += (n, at) => { Stats.Coins = _purse.Total; CoinsEarned?.Invoke(n, at); };
        _gun.BulletHit += Laser.OnBulletHit;
        _spawner.FirstIce += () => FirstIce?.Invoke();
    }

    void OnBroken(Ball b)
    {
        Stats.Popped++;
        _purse.RewardBreak(b);
        if (Running)
        {
            _pickups.TryDrop(b.Pos, _time);
            if (b.Super) _turbo.Trigger(_cannon.Base);
        }
        if (b.IsIce) { _ice.Apply(b); Stats.Slows++; }
    }

    public void Begin()
    {
        Clear();
        Stats = new BattleStats();
        Running = true;
        _ending = false;
        _time = 0f;
        _input.Reset();
        _spawner.Reset();
        _purse.Reset();
        _lives.Reset();
        _initialWork = _spawner.TotalWork();
        GameTime.SetScale(1f);
    }

    // idle balls bouncing behind the start / upgrades screens
    public void Attract()
    {
        Clear();
        Running = false;
        for (int i = 0; i < AttractValues.Length; i++)
        {
            var pos = new Vector2(-_field.HalfWidth + 1.2f + i * (_field.HalfWidth * 2 - 2.4f) / 4f, _field.Ground + 3f + i * 1.3f);
            _balls.Spawn(AttractValues[i], pos, new Vector2((i % 2 == 0 ? 1 : -1) * 1.6f, 0)).Decor = true;
        }
    }

    public void ResetInput() => _input.BlockUntilRelease();

    // debug: drop a pickup next to the cannon right now
    public void DebugDrop(Pickup.Kind kind) => _pickups.Drop(kind, _cannon.Base + new Vector2(1.5f, 5f));

    void Clear()
    {
        _pickups.Clear();
        StopSkills();
        _turbo.Reset();
        _balls.Clear();
        _gun.Clear();
        _cannon.Reset();
        Fx.Clear();
    }

    void StopSkills()
    {
        Laser.Stop();
        Blades.Stop();
        _shield.Stop();
    }

    void Update()
    {
        if (GameTime.Paused) return;
        _field.Refresh();
        _arena.Sync();
        float dt = Mathf.Min(Time.deltaTime, 1f / 30f);
        if (Running)
        {
            _input.Read();
            _gun.Tick(dt, _input.Firing, Upgrades.FireRateValue * _turbo.FireMultiplier, Laser.On);
            _spawner.Tick(_time);
            _time += dt;
        }
        else _input.Release();

        _turbo.Step(dt);
        _cannon.Step(dt, Running, _turbo.Active);
        _gun.Step(dt);
        _physics.Step(dt);
        _pickups.Step(dt, Running);
        if (Running)
        {
            Laser.Step(dt);
            _shield.Step(dt);
            Blades.Step(dt);
            _merger.Step();
            _contact.Step(BattleDebug.GodMode || _shield.On);
            if (Running && _spawner.Done && !_balls.AnyAlive()) End(true);
        }
        TickEnding();
    }

    void End(bool win)
    {
        Running = false;
        Stats.Win = win;
        Stats.Time = _time;
        _ending = true;
        _endTimer = win ? 0.9f : 1.2f;
        _turbo.Reset();
        StopSkills();
        GameTime.SetScale(0.35f); // short slow-mo on the final moment
        _feedback.OnEnd(win);
    }

    void TickEnding()
    {
        if (!_ending) return;
        _endTimer -= Time.unscaledDeltaTime;
        if (_endTimer > 0f) return;
        _ending = false;
        GameTime.SetScale(1f);
        Ended?.Invoke(Stats.Win);
    }
}
