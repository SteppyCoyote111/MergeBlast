using System.Collections.Generic;
using TMPro;
using UnityEngine;
using UnityEngine.EventSystems;
using UnityEngine.InputSystem;
using UnityEngine.InputSystem.UI;
using UnityEngine.Rendering.Universal;
using UnityEngine.UI;
using static UIKit;

// Entry point: builds the world + all screens from code and runs the loop
// Start -> Battle(HUD) -> Results -> Meta -> Battle ...   (+ Pause / Settings overlay)
public class Game : MonoBehaviour
{
    public static float TimeScaleTarget = 1f;
    public static bool Paused;
    enum State { Start, Battle, Results, Meta }
    State _state;

    Battle _battle;
    Canvas _canvas;
    RectTransform _root, _flyLayer;
    CanvasGroup _start, _hud, _results, _meta, _pause;

    // shared total-coins pill (start / results / meta)
    RectTransform _totalPill, _totalIcon, _starPill, _starIcon;
    TextMeshProUGUI _totalText, _starText;

    // Skins shop (spend stars)
    CanvasGroup _skins;
    class SkinRow { public RectTransform Root; public Btn Btn; public Image Star, Frame, Bg; }
    readonly SkinRow[] _skinRows = new SkinRow[3];

    // HUD skill buttons (laser / shield are tapped, blades just show their cooldown)
    class SkillBtn { public RectTransform Root; public CanvasGroup Group; public Image Fill, Ring, Glow; public int Kind; public bool WasReady; }
    readonly SkillBtn[] _skillBtns = new SkillBtn[3];
    static Color SkillColor(int k) => k == 0 ? Battle.LaserColor : k == 1 ? Battle.ShieldColor : Battle.BladeColor;
    bool _skinsOpen;
    int _shownTotal;

    // HUD
    readonly List<Image> _hearts = new List<Image>();
    RectTransform _hudIcon, _barFill, _barGhost;
    Image _barFillImg;
    TextMeshProUGUI _hudCoins, _hudBattle, _hint, _bombHint;
    Image _vignette;
    int _shownBattleCoins;
    float _shownProgress, _ghostProgress;

    // Results
    TextMeshProUGUI _resTitle, _resSub, _resReward;
    readonly Image[] _resStars = new Image[3];
    int _stars;
    static readonly Color StarOff = new Color(1, 1, 1, 0.15f);
    TextMeshProUGUI[] _resStats = new TextMeshProUGUI[4];
    RectTransform _resPanel, _resRewardIcon, _resTitleRt;
    Btn _collectBtn, _retryBtn;
    int _reward;
    bool _collecting;

    // Meta
    class Card { public RectTransform Root; public TextMeshProUGUI Lvl, Val; public Btn Buy; }
    readonly Card[] _cards = new Card[3];
    TextMeshProUGUI _metaBattle, _startBattle;
    Btn _fightBtn;

    // Pause / settings
    TextMeshProUGUI _pauseTitle, _pauseWarn;
    RectTransform _pauseBg;
    Btn _resumeBtn, _menuBtn, _musicBtn, _soundBtn, _vibroBtn, _ruBtn, _enBtn;
    bool _pauseOpen, _pauseFromStart;
    static readonly Color Off = new Color32(0x5B, 0x54, 0x80, 0xFF);

    void Awake()
    {
        Application.targetFrameRate = 60;
        Input.multiTouchEnabled = false;
        Paused = false;
        L.Init();
        Art.Init();
        UIKit.Outlined = Resources.Load<Material>("TextOutlined");

        var cam = Camera.main;
        cam.orthographic = true;
        cam.orthographicSize = 10f;
        cam.transform.position = new Vector3(0, 0, -10);
        cam.backgroundColor = Art.Navy;

        if (FindAnyObjectByType<Light2D>() == null)
        {
            var lg = new GameObject("Global Light 2D").AddComponent<Light2D>();
            lg.lightType = Light2D.LightType.Global;
            lg.intensity = 1f;
        }

        new GameObject("Sfx").AddComponent<Sfx>();
        new GameObject("Fx").AddComponent<Fx>();
        _battle = new GameObject("Battle").AddComponent<Battle>();
        _battle.OnCoins += OnBattleCoins;
        _battle.OnHearts += OnHearts;
        _battle.OnMerge += (p, v) => FlashBar();
        _battle.OnFirstSlow += ShowBombHint;
        _battle.OnEnd += OnBattleEnd;

        BuildUI();
        L.Changed += OnSettingsChanged;
        _shownTotal = Meta.Coins;
        GoStart();
    }

    // ============================== UI BUILD ==============================

    void BuildUI()
    {
        if (FindAnyObjectByType<EventSystem>() == null)
        {
            var es = new GameObject("EventSystem");
            es.AddComponent<EventSystem>();
            es.AddComponent<InputSystemUIInputModule>();
        }
        var cgo = new GameObject("Canvas");
        _canvas = cgo.AddComponent<Canvas>();
        _canvas.renderMode = RenderMode.ScreenSpaceCamera;
        _canvas.worldCamera = Camera.main;
        _canvas.planeDistance = 5f;
        _canvas.sortingOrder = 1000;
        var scaler = cgo.AddComponent<CanvasScaler>();
        scaler.uiScaleMode = CanvasScaler.ScaleMode.ScaleWithScreenSize;
        scaler.referenceResolution = new Vector2(1080, 1920);
        scaler.matchWidthOrHeight = 0f;
        cgo.AddComponent<GraphicRaycaster>();

        _root = Stretch(cgo.transform, "SafeArea");
        var sa = Screen.safeArea;
        _root.anchorMin = new Vector2(sa.xMin / Screen.width, sa.yMin / Screen.height);
        _root.anchorMax = new Vector2(sa.xMax / Screen.width, sa.yMax / Screen.height);

        _hud = Screen_("HUD"); BuildHud();
        _start = Screen_("Start"); BuildStart();
        _results = Screen_("Results"); BuildResults();
        _meta = Screen_("Meta"); BuildMeta();

        // total coins pill lives above screens
        _skins = Screen_("Skins"); BuildSkins();
        _totalPill = CoinPill(_root, new Vector2(-180, -90), out _totalText, out _totalIcon);
        _starPill = CoinPill(_root, new Vector2(-500, -90), out _starText, out _starIcon);
        var starImg = _starIcon.GetComponent<Image>(); starImg.sprite = Art.Star; starImg.color = Art.Gold;
        _pause = Screen_("Pause"); BuildPause();
        _flyLayer = Stretch(_root, "Fly");
    }

    CanvasGroup Screen_(string name)
    {
        var rt = Stretch(_root, name);
        var g = rt.gameObject.AddComponent<CanvasGroup>();
        g.alpha = 0; g.blocksRaycasts = false; g.interactable = false;
        rt.gameObject.SetActive(false);
        return g;
    }

    // button whose label follows the language
    static Btn LBtn(Transform p, string key, Color c, Vector2 pos, Vector2 size, System.Action a, float fs)
    {
        var b = Button(p, L.T(key), c, pos, size, a, fs);
        L.Bind(b.Label, key);
        return b;
    }

    // small square icon button anchored to a top corner
    static Btn CornerBtn(Transform p, Vector2 anchor, Vector2 pos, System.Action a)
    {
        var b = Button(p, "", Art.Purple, Vector2.zero, new Vector2(112, 112), a);
        b.Root.anchorMin = b.Root.anchorMax = anchor;
        b.Root.anchoredPosition = pos;
        return b;
    }

    void BuildHud()
    {
        var t = _hud.transform;
        _vignette = Img(Stretch(t, "vignette"), Art.Pixel, new Color(1, 0.2f, 0.3f, 0));
        for (int i = 0; i < 3; i++)
        {
            var h = Img(Rect(t, "heart", new Vector2(0, 1), new Vector2(0, 1), new Vector2(84 + i * 98, -90), new Vector2(92, 92)), Art.Heart, Color.white);
            h.preserveAspect = true;
            _hearts.Add(h);
        }
        CoinPill(t, new Vector2(-300, -90), out _hudCoins, out _hudIcon);

        // pause button (top-right)
        var pb = CornerBtn(t, new Vector2(1, 1), new Vector2(-78, -90), () => SetPaused(true));
        var body = pb.Root.Find("body");
        Img(body, "bar", Art.Pixel, Color.white, new Vector2(-15, 4), new Vector2(20, 52));
        Img(body, "bar", Art.Pixel, Color.white, new Vector2(15, 4), new Vector2(20, 52));

        _hudBattle = Txt(t, "", 40, new Color(1, 1, 1, 0.8f), Vector2.zero, new Vector2(600, 60));
        var br = _hudBattle.rectTransform; br.anchorMin = br.anchorMax = new Vector2(0.5f, 1); br.anchoredPosition = new Vector2(0, -175);

        var bar = Rect(t, "bar", new Vector2(0.5f, 1), new Vector2(0.5f, 1), new Vector2(0, -225), new Vector2(900, 44));
        Img(bar, Art.Rounded, new Color(0, 0, 0, 0.4f), true);
        var inner = Rect(bar, "inner", Vector2.zero, Vector2.one, Vector2.zero, new Vector2(-12, -12));
        _barGhost = Rect(inner, "ghost", Vector2.zero, new Vector2(0, 1), Vector2.zero, Vector2.zero, new Vector2(0, 0.5f));
        Img(_barGhost, Art.RoundedSmall, new Color(1, 1, 1, 0.6f), true);
        _barFill = Rect(inner, "fill", Vector2.zero, new Vector2(0, 1), Vector2.zero, Vector2.zero, new Vector2(0, 0.5f));
        _barFillImg = Img(_barFill, Art.RoundedSmall, Art.Green, true);

        _hint = L.Bind(Txt(t, "", 58, Color.white, new Vector2(0, -300), new Vector2(1000, 100)), "hint");
        _hint.rectTransform.anchorMin = _hint.rectTransform.anchorMax = new Vector2(0.5f, 0.5f);
        _bombHint = L.Bind(Txt(t, "", 52, Art.Hex("FFB15C"), new Vector2(0, 200), new Vector2(1000, 100)), "slow_hint");
        _bombHint.gameObject.SetActive(false);

        // skill buttons sit on the dark ground strip under the cannon
        _skillBtns[0] = MakeSkillBtn(t, 0, new Vector2(0, 0), new Vector2(100, 80), 136);
        _skillBtns[2] = MakeSkillBtn(t, 2, new Vector2(0, 0), new Vector2(236, 76), 100);
        _skillBtns[1] = MakeSkillBtn(t, 1, new Vector2(1, 0), new Vector2(-100, 80), 136);
        Battle.UiHit = pos =>
        {
            if (_state != State.Battle) return false;
            for (int k = 0; k < 2; k++)
            {
                var b = _skillBtns[k];
                if (b != null && b.Root.gameObject.activeInHierarchy &&
                    RectTransformUtility.RectangleContainsScreenPoint(b.Root, pos, _canvas.worldCamera)) return true;
            }
            return false;
        };
    }

    SkillBtn MakeSkillBtn(Transform t, int kind, Vector2 anchor, Vector2 pos, float size)
    {
        var c = SkillColor(kind);
        var r = Rect(t, "skill" + kind, anchor, anchor, pos, new Vector2(size, size));
        var sb = new SkillBtn { Root = r, Kind = kind };
        sb.Group = r.gameObject.AddComponent<CanvasGroup>();
        sb.Glow = Img(r, "glow", Art.Glow, new Color(c.r, c.g, c.b, 0f), Vector2.zero, Vector2.one * size * 2.1f);
        var bg = Img(r, "base", Art.Circle, new Color(0.08f, 0.05f, 0.22f, 0.75f), Vector2.zero, Vector2.one * size);
        sb.Fill = Img(r, "fill", Art.Circle, new Color(c.r, c.g, c.b, 0.5f), Vector2.zero, Vector2.one * size);
        sb.Fill.type = Image.Type.Filled; sb.Fill.fillMethod = Image.FillMethod.Radial360;
        sb.Fill.fillOrigin = (int)Image.Origin360.Top; sb.Fill.fillClockwise = true;
        // charge shows as a ring around the round picture
        var art = SkillArt(kind, true);
        float isz = size * 0.8f;
        if (art)
        {
            var ic = Img(r, "icon", art, Color.white, Vector2.zero, Vector2.one * isz);
            if (kind == 2) ic.gameObject.AddComponent<Spin>().Speed = -90f; // the saw slowly turns while it recharges
        }
        else
        {
            Img(r, "iconBg", Art.Circle, Art.Hex("241670"), Vector2.zero, Vector2.one * isz);
            SkillIcon(Center(r, "icon", Vector2.zero, Vector2.one * isz), kind, isz);
        }
        sb.Ring = Img(r, "ring", Art.Ring, c, Vector2.zero, Vector2.one * size);
        if (kind < 2)
        {
            bg.raycastTarget = true;
            var btn = bg.gameObject.AddComponent<UnityEngine.UI.Button>();
            btn.transition = Selectable.Transition.None;
            int k2 = kind;
            btn.onClick.AddListener(() =>
            {
                bool ok = k2 == 0 ? _battle.TryLaser() : _battle.TryShield();
                if (ok) Tween.Punch(r, 0.25f, 0.3f);
                else { Tween.Punch(r, 0.08f, 0.2f); Sfx.I.Play(Sfx.I.Click, 0.4f, 0.7f); }
            });
        }
        r.gameObject.SetActive(false);
        return sb;
    }

    // painted icons cut from the user's reference images (Resources/Art/skill_*.png)
    static Sprite SkillArt(int k, bool round)
    {
        return Resources.Load<Sprite>("Art/skill_" + (k == 0 ? "laser" : k == 1 ? "shield" : "blades") + (round ? "_c" : ""));
    }

    // icon drawn from simple shapes; used on the HUD buttons and in the skills shop
    static void SkillIcon(RectTransform r, int kind, float size)
    {
        var c = SkillColor(kind);
        if (kind == 0)
        {
            Img(r, "g", Art.Glow, new Color(c.r, c.g, c.b, 0.8f), new Vector2(0, 4), new Vector2(size * 0.5f, size * 0.85f));
            Img(r, "beam", Art.Pixel, c, new Vector2(0, 6), new Vector2(size * 0.17f, size * 0.62f));
            Img(r, "core", Art.Pixel, Color.white, new Vector2(0, 6), new Vector2(size * 0.07f, size * 0.62f));
            Img(r, "src", Art.Circle, Color.white, new Vector2(0, -size * 0.25f), Vector2.one * size * 0.2f);
        }
        else if (kind == 1)
        {
            Img(r, "g", Art.Glow, new Color(c.r, c.g, c.b, 0.6f), Vector2.zero, Vector2.one * size * 0.9f);
            Img(r, "fill", Art.Circle, new Color(c.r, c.g, c.b, 0.45f), Vector2.zero, Vector2.one * size * 0.52f);
            Img(r, "ring", Art.Ring, Color.white, Vector2.zero, Vector2.one * size * 0.56f);
            Img(r, "dot", Art.Circle, Color.white, new Vector2(-size * 0.09f, size * 0.09f), Vector2.one * size * 0.1f);
        }
        else
        {
            Img(r, "g", Art.Glow, new Color(c.r, c.g, c.b, 0.6f), Vector2.zero, Vector2.one * size * 0.9f);
            Img(r, "blade", Art.Blade, Art.Hex("E8FAFF"), Vector2.zero, Vector2.one * size * 0.62f).gameObject.AddComponent<Spin>();
            Img(r, "hub", Art.Circle, c, Vector2.zero, Vector2.one * size * 0.16f);
        }
    }

    void UpdateSkillBtns()
    {
        for (int k = 0; k < 3; k++)
        {
            var b = _skillBtns[k];
            bool own = Meta.Skill[k];
            if (b.Root.gameObject.activeSelf != own) b.Root.gameObject.SetActive(own);
            if (!own) continue;
            float charge = k == 0 ? _battle.LaserCharge : k == 1 ? _battle.ShieldCharge : _battle.BladeCharge;
            bool on = k == 0 ? _battle.LaserOn : k == 1 && _battle.ShieldOn;
            bool ready = k == 0 ? _battle.LaserReady : k == 1 && _battle.ShieldReady;
            var c = SkillColor(k);
            b.Fill.fillAmount = charge;
            b.Fill.color = new Color(c.r, c.g, c.b, ready || on ? 0.9f : 0.45f);
            b.Group.alpha = Mathf.MoveTowards(b.Group.alpha, ready || on ? 1f : 0.5f, Time.unscaledDeltaTime * 4f); // half-transparent until charged
            float t = Time.unscaledTime;
            b.Glow.color = new Color(c.r, c.g, c.b, ready ? 0.45f + 0.25f * Mathf.Sin(t * 8f) : on ? 0.35f : 0f);
            b.Ring.color = ready ? Color.Lerp(c, Color.white, 0.5f + 0.5f * Mathf.Sin(t * 8f)) : c;
            if (ready) b.Root.localScale = Vector3.one * (1f + 0.07f * Mathf.Sin(t * 8f));
            else if (!on) b.Root.localScale = Vector3.Lerp(b.Root.localScale, Vector3.one, Time.unscaledDeltaTime * 10f);
            if (ready && !b.WasReady)
            {
                Tween.Punch(b.Root, 0.3f, 0.35f);
                Sparkles(_flyLayer.InverseTransformPoint(b.Root.position), c);
                Sfx.I.Play(Sfx.I.Buy, 0.6f, 1.7f);
                Haptics.Buzz(20);
            }
            b.WasReady = ready;
        }
    }

    void BuildStart()
    {
        var t = _start.transform;
        // settings gear (top-left)
        var gb = CornerBtn(t, new Vector2(0, 1), new Vector2(78, -90), () => SetPaused(true));
        var body = gb.Root.Find("body");
        for (int k = 0; k < 8; k++)
        {
            float a = k * 45f * Mathf.Deg2Rad;
            var tooth = Img(body, "tooth", Art.Pixel, Color.white, new Vector2(Mathf.Cos(a), Mathf.Sin(a)) * 27f + new Vector2(0, 4), new Vector2(18, 18));
            tooth.rectTransform.localRotation = Quaternion.Euler(0, 0, k * 45f);
        }
        Img(body, "ring", Art.Circle, Color.white, new Vector2(0, 4), new Vector2(60, 60));
        Img(body, "hole", Art.Circle, Art.Purple, new Vector2(0, 4), new Vector2(24, 24));

        var logo = Center(t, "logo", new Vector2(0, 480), new Vector2(1000, 420));
        Txt(logo, Rainbow("MERGE"), 190, Color.white, new Vector2(0, 90), new Vector2(1000, 220));
        Txt(logo, "BLAST", 210, Art.Gold, new Vector2(0, -100), new Vector2(1000, 240));
        logo.gameObject.AddComponent<Bob>();
        L.Bind(Txt(t, "", 40, new Color(1, 1, 1, 0.85f), new Vector2(0, 160), new Vector2(1000, 140), false), "tagline");
        var play = LBtn(t, "play", Art.Green, new Vector2(0, -380), new Vector2(620, 200), () => StartBattle(), 96);
        play.Root.GetComponent<PressFx>().Pulse = true;
        LBtn(t, "upgrades", Art.Purple, new Vector2(-215, -620), new Vector2(400, 130), GoMeta, 52);
        LBtn(t, "skins", Art.Blue, new Vector2(215, -620), new Vector2(400, 130), () => ShowSkins(true), 52);
        _startBattle = Txt(t, "", 44, new Color(1, 1, 1, 0.7f), new Vector2(0, -230), new Vector2(600, 70), false);
    }

    void BuildResults()
    {
        var t = _results.transform;
        Img(Stretch(t, "dim"), Art.Pixel, new Color(0.05f, 0.02f, 0.15f, 0.72f)).raycastTarget = true;
        _resPanel = Center(t, "panel", new Vector2(0, 0), new Vector2(920, 1280));
        Img(Rect(_resPanel, "sh", Vector2.zero, Vector2.one, new Vector2(0, -18), Vector2.zero), Art.Rounded, new Color(0, 0, 0, 0.35f), true);
        Img(_resPanel, Art.Rounded, Art.Hex("2E2470"), true);

        _resTitleRt = Center(_resPanel, "title", new Vector2(0, 535), new Vector2(820, 160));
        Img(_resTitleRt, Art.Rounded, Art.Green, true);
        _resTitle = Txt(_resTitleRt, "", 100, Color.white, Vector2.zero, new Vector2(780, 150));
        _resSub = Txt(_resPanel, "", 44, new Color(1, 1, 1, 0.75f), new Vector2(0, 405), new Vector2(800, 64), false);

        for (int i = 0; i < 4; i++)
        {
            float y = 310 - i * 92;
            var row = Center(_resPanel, "row", new Vector2(0, y), new Vector2(780, 80));
            Img(row, Art.RoundedSmall, new Color(0, 0, 0, 0.2f), true);
            L.Bind(Txt(row, "", 42, new Color(1, 1, 1, 0.85f), new Vector2(-130, 0), new Vector2(480, 70), false, TextAlignmentOptions.Left), "stat" + i);
            _resStats[i] = Txt(row, "0", 48, Color.white, new Vector2(270, 0), new Vector2(200, 70), true, TextAlignmentOptions.Right);
        }

        _resRewardIcon = Img(_resPanel, "rewardIcon", Art.Coin, Color.white, new Vector2(-150, -140), new Vector2(170, 170)).rectTransform;
        _resReward = Txt(_resPanel, "0", 130, Art.Gold, new Vector2(160, -140), new Vector2(400, 170), true, TextAlignmentOptions.Left);
        for (int i = 0; i < 3; i++) _resStars[i] = Img(_resPanel, "star" + i, Art.Star, StarOff, new Vector2((i - 1) * 120, -262), new Vector2(100, 100));

        _collectBtn = LBtn(_resPanel, "collect", Art.Green, new Vector2(0, -390), new Vector2(640, 170), () => Collect(false), 80);
        _collectBtn.Root.GetComponent<PressFx>().Pulse = true;
        _retryBtn = LBtn(_resPanel, "again", Art.Blue, new Vector2(0, -545), new Vector2(520, 110), () => Collect(true), 50);
    }

    void BuildMeta()
    {
        var t = _meta.transform;
        var dim = Img(Stretch(t, "dim"), Art.Pixel, new Color(0.08f, 0.05f, 0.2f, 0.82f));
        dim.raycastTarget = true;
        var back = dim.gameObject.AddComponent<UnityEngine.UI.Button>();
        back.transition = Selectable.Transition.None;
        back.onClick.AddListener(() => { if (_state != State.Meta) return; Sfx.I.Play(Sfx.I.Click, 0.6f); GoStart(); });
        var title = L.Bind(Txt(t, "", 120, Color.white, Vector2.zero, new Vector2(900, 160)), "upgrades");
        title.rectTransform.anchorMin = title.rectTransform.anchorMax = new Vector2(0.5f, 1);
        title.rectTransform.anchoredPosition = new Vector2(0, -260);

        for (int i = 0; i < 3; i++)
        {
            int idx = i;
            var c = new Card();
            c.Root = Center(t, "card" + i, new Vector2(0, 430 - i * 300), new Vector2(940, 260));
            Img(Rect(c.Root, "sh", Vector2.zero, Vector2.one, new Vector2(0, -14), Vector2.zero), Art.Rounded, new Color(0, 0, 0, 0.35f), true);
            Img(c.Root, Art.Rounded, Art.Hex("2E2470"), true).raycastTarget = true;
            var iconBg = Img(c.Root, "iconBg", Art.Circle, Meta.Colors[i], new Vector2(-350, 0), new Vector2(170, 170));
            BuildIcon(iconBg.rectTransform, i);
            L.Bind(Txt(c.Root, "", 52, Color.white, new Vector2(-60, 62), new Vector2(380, 70), true, TextAlignmentOptions.Left), "up_name" + i);
            L.Bind(Txt(c.Root, "", 32, new Color(1, 1, 1, 0.65f), new Vector2(-60, 10), new Vector2(380, 50), false, TextAlignmentOptions.Left), "up_desc" + i);
            c.Lvl = Txt(c.Root, "", 36, Meta.Colors[i], new Vector2(-60, -50), new Vector2(380, 50), true, TextAlignmentOptions.Left);
            c.Val = Txt(c.Root, "", 40, Color.white, new Vector2(-60, -95), new Vector2(380, 50), false, TextAlignmentOptions.Left);
            c.Buy = Button(c.Root, "0", Art.Green, new Vector2(300, 0), new Vector2(270, 150), () => Buy(idx), 56);
            Img(c.Buy.Root.Find("body"), "coin", Art.Coin, Color.white, new Vector2(-80, 0), new Vector2(64, 64));
            c.Buy.Label.rectTransform.offsetMin = new Vector2(60, 0);
            _cards[i] = c;
        }

        _fightBtn = LBtn(t, "fight", Art.Red, new Vector2(0, -560), new Vector2(640, 190), () => StartBattle(), 96);
        _fightBtn.Root.GetComponent<PressFx>().Pulse = true;
        _metaBattle = Txt(t, "", 42, new Color(1, 1, 1, 0.75f), new Vector2(0, -720), new Vector2(900, 70), false);
    }

    void BuildPause()
    {
        var t = _pause.transform;
        Img(Stretch(t, "dim"), Art.Pixel, new Color(0.05f, 0.02f, 0.15f, 0.78f)).raycastTarget = true;
        var panel = Center(t, "panel", Vector2.zero, new Vector2(880, 1160));
        // background is a top-pivoted child so it can shrink when the menu button is hidden
        _pauseBg = Rect(panel, "bg", new Vector2(0, 1), new Vector2(1, 1), Vector2.zero, new Vector2(0, 1160), new Vector2(0.5f, 1));
        Img(Rect(_pauseBg, "sh", Vector2.zero, Vector2.one, new Vector2(0, -18), Vector2.zero), Art.Rounded, new Color(0, 0, 0, 0.35f), true);
        Img(Stretch(_pauseBg, "face"), Art.Rounded, Art.Hex("2E2470"), true);

        var title = Center(panel, "title", new Vector2(0, 470), new Vector2(780, 150));
        Img(title, Art.Rounded, Art.Blue, true);
        _pauseTitle = Txt(title, "", 88, Color.white, Vector2.zero, new Vector2(740, 140));

        _musicBtn = ToggleRow(panel, 320, "music", () => L.SetMusic(!L.MusicOn));
        _soundBtn = ToggleRow(panel, 200, "sound", () => L.SetSound(!L.SoundOn));
        _vibroBtn = ToggleRow(panel, 80, "vibro", () => L.SetVibro(!L.VibroOn));
        var row = SettingRow(panel, -40, "language");
        _ruBtn = Button(row, "РУС", Art.Green, new Vector2(130, 0), new Vector2(160, 96), () => L.SetLang(true), 44);
        _enBtn = Button(row, "ENG", Art.Green, new Vector2(298, 0), new Vector2(160, 96), () => L.SetLang(false), 44);

        _resumeBtn = Button(panel, "", Art.Green, new Vector2(0, -215), new Vector2(620, 150), () => SetPaused(false), 70);
        _menuBtn = LBtn(panel, "main_menu", Art.Red, new Vector2(0, -370), new Vector2(560, 110), ExitToMenu, 50);
        _pauseWarn = L.Bind(Txt(panel, "", 32, new Color(1, 1, 1, 0.6f), new Vector2(0, -465), new Vector2(800, 50), false), "menu_warn");
    }

    RectTransform SettingRow(RectTransform panel, float y, string key)
    {
        var row = Center(panel, "row_" + key, new Vector2(0, y), new Vector2(780, 108));
        Img(row, Art.RoundedSmall, new Color(0, 0, 0, 0.2f), true);
        L.Bind(Txt(row, "", 46, Color.white, new Vector2(-180, 0), new Vector2(360, 90), true, TextAlignmentOptions.Left), key);
        return row;
    }

    Btn ToggleRow(RectTransform panel, float y, string key, System.Action toggle)
        => Button(SettingRow(panel, y, key), "", Art.Green, new Vector2(255, 0), new Vector2(220, 96), toggle, 44);

    void BuildIcon(RectTransform parent, int i)
    {
        if (i == 0) { var b = Img(parent, "b", Art.Capsule, Color.white, Vector2.zero, new Vector2(46, 120)); b.rectTransform.localRotation = Quaternion.Euler(0, 0, -30); }
        else if (i == 1) { for (int k = -1; k <= 1; k++) Img(parent, "b", Art.Capsule, Color.white, new Vector2(k * 38, k == 0 ? 10 : -6), new Vector2(26, 82)); }
        else Img(parent, "c", Art.Coin, Color.white, Vector2.zero, new Vector2(110, 110));
    }

    static string Rainbow(string s)
    {
        int[] v = { 2, 8, 16, 32, 64 };
        var sb = new System.Text.StringBuilder();
        for (int i = 0; i < s.Length; i++) sb.Append("<color=#" + ColorUtility.ToHtmlStringRGB(Art.ForValue(v[i % v.Length])) + ">" + s[i] + "</color>");
        return sb.ToString();
    }

    // ============================== FLOW ==============================

    void Show(CanvasGroup g)
    {
        foreach (var s in new[] { _start, _hud, _results, _meta })
        {
            if (s == g) continue;
            if (s.gameObject.activeSelf)
            {
                var sc = s;
                sc.blocksRaycasts = false; sc.interactable = false;
                Tween.Fade(sc, 0, 0.15f, () => sc.gameObject.SetActive(false));
            }
        }
        g.gameObject.SetActive(true);
        g.alpha = 0;
        g.blocksRaycasts = true; g.interactable = true;
        Tween.Fade(g, 1, 0.2f);
        // pop children in sequence
        int n = 0;
        foreach (Transform c in g.transform)
        {
            if (c.name == "dim" || c.name == "vignette" || !c.gameObject.activeSelf) continue;
            Tween.PopIn(c, 0.35f, 0.03f * n++);
        }
    }

    void SetPills(bool on)
    {
        _totalPill.gameObject.SetActive(on);
        _starPill.gameObject.SetActive(on);
        _starText.text = Meta.Stars.ToString();
    }

    void GoStart()
    {
        _state = State.Start;
        _battle.Attract();
        _startBattle.text = L.F("battle", Meta.Battle);
        SetPills(true);
        Show(_start);
    }

    void StartBattle()
    {
        _state = State.Battle;
        SetPills(false);
        _shownBattleCoins = 0; _hudCoins.text = "0";
        _shownProgress = _ghostProgress = 0;
        _hudBattle.text = L.F("battle", Meta.Battle);
        foreach (var h in _hearts) { h.color = Color.white; h.rectTransform.localScale = Vector3.one; }
        _hint.gameObject.SetActive(true);
        _bombHint.gameObject.SetActive(false);
        foreach (var sb in _skillBtns) { sb.WasReady = false; sb.Group.alpha = 0.5f; sb.Root.localScale = Vector3.one; }
        _battle.Begin();
        Show(_hud);
        Sfx.I.Play(Sfx.I.Whoosh, 0.8f);
    }

    string MetaNext() => L.F("next", Meta.Battle) + (Meta.Battle > 1 ? L.F("next_hp", Mathf.RoundToInt((Meta.HpScale - 1) * 100)) : "");

    void GoMeta()
    {
        _state = State.Meta;
        _battle.Attract();
        SetPills(true);
        _metaBattle.text = MetaNext();
        RefreshCards(false);
        Show(_meta);
    }

    void Update()
    {
        // Android back / Esc toggles pause
        var kb = Keyboard.current;
        if (kb != null && kb.escapeKey.wasPressedThisFrame)
        {
            if (_pauseOpen) SetPaused(false);
            else if (_skinsOpen) ShowSkins(false);
            else if (_state == State.Battle) SetPaused(true);
        }

        if (_state == State.Battle)
        {
            float p = _battle.Progress;
            _shownProgress = Mathf.Lerp(_shownProgress, p, 1f - Mathf.Exp(-10f * Time.unscaledDeltaTime));
            if (_ghostProgress < _shownProgress) _ghostProgress = _shownProgress;
            else _ghostProgress = Mathf.MoveTowards(_ghostProgress, _shownProgress, Time.unscaledDeltaTime * 0.15f);
            _barFill.anchorMax = new Vector2(Mathf.Max(0.04f, _shownProgress), 1);
            _barGhost.anchorMax = new Vector2(Mathf.Max(0.04f, _ghostProgress), 1);
            _barFillImg.color = Color.Lerp(_barFillImg.color, Art.Green, Time.unscaledDeltaTime * 4f);

            if (_hint.gameObject.activeSelf)
            {
                _hint.alpha = 0.6f + 0.4f * Mathf.Sin(Time.unscaledTime * 5f);
                if (_battle.Touched) _hint.gameObject.SetActive(false);
            }
            UpdateSkillBtns();
            if (_vignette.color.a > 0) { var c = _vignette.color; c.a = Mathf.MoveTowards(c.a, 0, Time.unscaledDeltaTime * 0.8f); _vignette.color = c; }
        }
    }

    // phone went to background mid-battle -> come back paused
    void OnApplicationPause(bool paused)
    {
        if (paused && !Application.isEditor && _state == State.Battle) SetPaused(true);
    }

    // ============================== PAUSE / SETTINGS ==============================

    void SetPaused(bool open)
    {
        if (open)
        {
            if (_pauseOpen) return;
            if (_state == State.Battle && !_battle.Running) return; // battle is already ending
            _pauseOpen = true;
            _pauseFromStart = _state != State.Battle;
            if (!_pauseFromStart) { Paused = true; Time.timeScale = 0f; }
            Sfx.I.Duck = true;
            RefreshPause();
            var g = _pause;
            g.gameObject.SetActive(true);
            g.alpha = 0; g.blocksRaycasts = g.interactable = true;
            Tween.Fade(g, 1, 0.15f);
            foreach (Transform c in g.transform) if (c.name != "dim") Tween.PopIn(c, 0.3f);
        }
        else
        {
            if (!_pauseOpen) return;
            _pauseOpen = false;
            var g = _pause;
            g.blocksRaycasts = g.interactable = false;
            Tween.Fade(g, 0, 0.12f, () => { if (!_pauseOpen) g.gameObject.SetActive(false); });
            Sfx.I.Duck = false;
            if (Paused) { Paused = false; Time.timeScale = TimeScaleTarget; _battle.ResetInput(); }
        }
    }

    void ExitToMenu()
    {
        SetPaused(false);
        TimeScaleTarget = 1f; Time.timeScale = 1f;
        Fx.I.Clear();
        GoStart();
    }

    void RefreshPause()
    {
        _pauseTitle.text = L.T(_pauseFromStart ? "settings" : "pause");
        _resumeBtn.Label.text = L.T(_pauseFromStart ? "close" : "resume");
        SetToggle(_musicBtn, L.MusicOn);
        SetToggle(_soundBtn, L.SoundOn);
        SetToggle(_vibroBtn, L.VibroOn);
        _ruBtn.SetColor(L.Ru ? Art.Green : Off);
        _enBtn.SetColor(L.Ru ? Off : Art.Green);
        _menuBtn.Root.gameObject.SetActive(!_pauseFromStart);
        _pauseWarn.gameObject.SetActive(!_pauseFromStart);
        _pauseBg.sizeDelta = new Vector2(0, _pauseFromStart ? 930 : 1160);
    }

    static void SetToggle(Btn b, bool on)
    {
        b.SetColor(on ? Art.Green : Off);
        b.Label.text = L.T(on ? "on" : "off");
    }

    void OnSettingsChanged()
    {
        RefreshPause();
        _hudBattle.text = L.F("battle", Meta.Battle);
        _startBattle.text = L.F("battle", Meta.Battle);
        _metaBattle.text = MetaNext();
        RefreshCards(false);
        RefreshSkins();
        Tween.Punch(_pause.transform.Find("panel"), 0.04f, 0.2f);
    }

    // ============================== SKINS ==============================

    void BuildSkins()
    {
        var t = _skins.transform;
        var dim = Img(Stretch(t, "dim"), Art.Pixel, new Color(0.05f, 0.02f, 0.15f, 0.78f));
        dim.raycastTarget = true;
        var dimBtn = dim.gameObject.AddComponent<UnityEngine.UI.Button>();
        dimBtn.transition = Selectable.Transition.None;
        dimBtn.onClick.AddListener(() => ShowSkins(false));

        var panel = Center(t, "panel", Vector2.zero, new Vector2(900, 1200));
        Img(Rect(panel, "sh", Vector2.zero, Vector2.one, new Vector2(-8, -26), new Vector2(8, -10)), Art.Rounded, new Color(0, 0, 0, 0.35f), true);
        Img(Rect(panel, "rim", Vector2.zero, Vector2.one, new Vector2(-8, -8), new Vector2(8, 8)), Art.Rounded, Art.Hex("160F38"), true).raycastTarget = true;
        Img(Rect(panel, "bg", Vector2.zero, Vector2.one, Vector2.zero, Vector2.zero), Art.Rounded, Art.Hex("3A2A9A"), true);
        Img(Rect(panel, "inner", Vector2.zero, Vector2.one, new Vector2(22, 22), new Vector2(-22, -22)), Art.Rounded, Art.Hex("2A1E78"), true);

        // title pill with stars on both sides
        var title = Center(panel, "title", new Vector2(0, 505), new Vector2(620, 130));
        Img(Rect(title, "rim", Vector2.zero, Vector2.one, new Vector2(-7, -7), new Vector2(7, 7)), Art.Rounded, Art.Hex("160F38"), true);
        Img(Rect(title, "bg", Vector2.zero, Vector2.one, Vector2.zero, Vector2.zero), Art.Rounded, Art.Hex("2F7BFF"), true);
        Img(Rect(title, "hi", new Vector2(0, 0.5f), Vector2.one, new Vector2(24, 0), new Vector2(-24, -10)), Art.Rounded, new Color(1, 1, 1, 0.2f), true);
        L.Bind(Txt(title, "", 78, Color.white, Vector2.zero, new Vector2(440, 120)), "skins");
        for (int k = -1; k <= 1; k += 2)
        {
            var so = Img(title, "starO", Art.Star5, Art.Hex("160F38"), new Vector2(k * 250, 4), new Vector2(104, 104));
            so.rectTransform.localRotation = Quaternion.Euler(0, 0, -k * 12);
            var st = Img(title, "star", Art.Star5, Art.Hex("FFD84A"), new Vector2(k * 250, 4), new Vector2(82, 82));
            st.rectTransform.localRotation = Quaternion.Euler(0, 0, -k * 12);
        }
        // a few sparkles around the panel
        Vector2[] sp = { new Vector2(-400, 430), new Vector2(395, 380), new Vector2(-405, -350), new Vector2(400, -470), new Vector2(-330, 560) };
        foreach (var v in sp) Img(panel, "sparkle", Art.Star, new Color(0.85f, 0.8f, 1f, 0.55f), v, new Vector2(46, 46));

        for (int i = 0; i < 3; i++)
        {
            int idx = i;
            var r = new SkinRow();
            r.Root = Center(panel, "skill" + i, new Vector2(0, 290 - i * 245), new Vector2(800, 220));
            r.Frame = Img(Rect(r.Root, "frame", Vector2.zero, Vector2.one, new Vector2(-8, -8), new Vector2(8, 8)), Art.Rounded, SkillColor(i), true);
            r.Bg = Img(Rect(r.Root, "bg", Vector2.zero, Vector2.one, Vector2.zero, Vector2.zero), Art.Rounded, Art.Hex("4A31B8"), true);
            var slot = Center(r.Root, "slot", new Vector2(-295, 0), new Vector2(180, 180));
            var tile = SkillArt(i, false);
            if (tile) Img(slot, tile, Color.white);
            else
            {
                Img(slot, Art.Rounded, Art.Hex("2A1C7A"), true);
                SkillIcon(Center(slot, "icon", Vector2.zero, new Vector2(180, 180)), i, 180);
            }
            L.Bind(Txt(r.Root, "", 50, Color.white, new Vector2(-35, 55), new Vector2(330, 70), true, TextAlignmentOptions.Left), "sk" + i);
            var desc = L.Bind(Txt(r.Root, "", 30, new Color(1, 1, 1, 0.8f), new Vector2(-35, -32), new Vector2(330, 120), false, TextAlignmentOptions.TopLeft), "skd" + i);
            desc.textWrappingMode = TextWrappingModes.Normal;
            desc.fontSizeMin = 22;
            r.Btn = Button(r.Root, "", Art.Hex("7A4BE8"), new Vector2(262, 0), new Vector2(240, 110), () => SkinAction(idx), 44);
            r.Star = Img(r.Btn.Root.Find("body"), "star", Art.Star, Art.Hex("FFD84A"), new Vector2(-58, 0), new Vector2(62, 62));
            _skinRows[i] = r;
        }
        LBtn(panel, "close", Art.Green, new Vector2(0, -455), new Vector2(560, 130), () => ShowSkins(false), 64);
    }

    void ShowSkins(bool open)
    {
        if (open == _skinsOpen) return;
        _skinsOpen = open;
        var g = _skins;
        if (open)
        {
            RefreshSkins();
            g.gameObject.SetActive(true);
            g.alpha = 0; g.blocksRaycasts = g.interactable = true;
            Tween.Fade(g, 1, 0.15f);
            foreach (Transform c in g.transform) if (c.name != "dim") Tween.PopIn(c, 0.3f);
        }
        else
        {
            g.blocksRaycasts = g.interactable = false;
            Tween.Fade(g, 0, 0.12f, () => { if (!_skinsOpen) g.gameObject.SetActive(false); });
        }
    }

    void RefreshSkins()
    {
        for (int i = 0; i < _skinRows.Length; i++)
        {
            var r = _skinRows[i];
            if (r == null) continue;
            bool own = Meta.Skill[i];
            r.Frame.gameObject.SetActive(own);
            r.Bg.color = own ? Art.Hex("5A3CD0") : Art.Hex("4A31B8");
            r.Star.gameObject.SetActive(!own);
            r.Btn.Label.rectTransform.offsetMin = new Vector2(own ? 0 : 60, 0);
            var fx = r.Btn.Root.GetComponent<PressFx>();
            fx.Pulse = false;
            if (own) { r.Btn.SetColor(Art.Green); r.Btn.Label.text = L.T("owned"); }
            else
            {
                bool can = Meta.Stars >= Meta.SkillCost[i];
                r.Btn.SetColor(can ? Art.Hex("8A4BF0") : Art.Hex("5B4A9E"));
                r.Btn.Label.text = Meta.SkillCost[i].ToString();
                fx.Pulse = can;
            }
        }
        if (_starText) _starText.text = Meta.Stars.ToString();
    }

    void SkinAction(int i)
    {
        var r = _skinRows[i];
        if (Meta.Skill[i]) { Tween.Punch(r.Root, 0.05f, 0.2f); return; }
        int cost = Meta.SkillCost[i];
        if (Meta.Stars < cost)
        {
            var rt = r.Btn.Root; var p0 = rt.anchoredPosition;
            Tween.Run(0.3f, k => rt.anchoredPosition = p0 + Vector2.right * Mathf.Sin(k * 40f) * 14f * (1 - k), null, () => rt.anchoredPosition = p0);
            Tween.Punch(_starPill, 0.15f, 0.2f);
            return;
        }
        Meta.Stars -= cost;
        Meta.Skill[i] = true;
        Sfx.I.Play(Sfx.I.Buy, 0.8f, 1.1f);
        Haptics.Buzz(30);
        Tween.Punch(r.Root, 0.1f, 0.3f);
        Tween.Punch(_starPill, 0.2f, 0.25f);
        Sparkles(_flyLayer.InverseTransformPoint(r.Btn.Root.position), SkillColor(i));
        Sparkles(_flyLayer.InverseTransformPoint(r.Root.Find("slot").position), Art.Gold);
        RefreshSkins();
    }

    void Sparkles(Vector2 at, Color c)
    {
        for (int k = 0; k < 10; k++)
        {
            var s = Img(_flyLayer, "spark", Art.Star, c, at, new Vector2(60, 60));
            var rt = s.rectTransform;
            Vector2 dir = Random.insideUnitCircle.normalized * Random.Range(120f, 260f);
            Tween.Run(0.55f, q => { if (!rt) return; rt.anchoredPosition = at + dir * Tween.OutCubic(q); rt.localScale = Vector3.one * (1 - q); rt.localRotation = Quaternion.Euler(0, 0, q * 360f); },
                null, () => { if (rt) Destroy(rt.gameObject); });
        }
    }

    // ============================== HUD EVENTS ==============================

    void FlashBar()
    {
        // merging pushes the wave back: show it on the bar
        _barFillImg.color = Art.Red;
        Tween.Punch(_barFill.parent.parent, 0.06f, 0.25f);
    }

    void ShowBombHint()
    {
        _bombHint.gameObject.SetActive(true);
        Tween.PopIn(_bombHint.transform, 0.4f);
        Tween.Delay(3f, () => { if (_bombHint) _bombHint.gameObject.SetActive(false); });
    }

    void OnHearts(int n)
    {
        for (int i = 0; i < _hearts.Count; i++)
        {
            bool alive = i < n;
            var h = _hearts[i];
            if (alive && h.color != Color.white)
            {
                h.color = Color.white;
                Tween.Punch(h.rectTransform, 0.8f, 0.45f);
            }
            if (!alive && h.color != Art.Hex("4A4270"))
            {
                h.color = Art.Hex("4A4270");
                Tween.Punch(h.rectTransform, 0.6f, 0.4f);
                _vignette.color = new Color(1, 0.15f, 0.25f, 0.35f);
            }
        }
    }

    void OnBattleCoins(int amount, Vector2 world)
    {
        Vector2 screen = Camera.main.WorldToScreenPoint(world);
        RectTransformUtility.ScreenPointToLocalPointInRectangle(_flyLayer, screen, Camera.main, out var from);
        int coins = Mathf.Clamp(amount / 3 + 1, 1, 6);
        int per = amount / coins, rest = amount - per * coins;
        for (int i = 0; i < coins; i++)
        {
            int give = per + (i == 0 ? rest : 0);
            FlyCoin(from + Random.insideUnitCircle * 40f, _hudIcon, 0.5f + i * 0.05f, () =>
            {
                _shownBattleCoins += give;
                _hudCoins.text = _shownBattleCoins.ToString();
                Tween.Punch(_hudIcon, 0.35f, 0.2f);
                Sfx.I.Play(Sfx.I.Coin, 0.35f, Random.Range(0.95f, 1.15f));
            });
        }
    }

    void FlyCoin(Vector2 from, RectTransform target, float dur, System.Action arrive, float size = 64f, Sprite sprite = null, Color? tint = null)
    {
        var img = Img(_flyLayer, "flycoin", sprite ? sprite : Art.Coin, tint ?? Color.white, Vector2.zero, new Vector2(size, size));
        var rt = img.rectTransform;
        rt.anchorMin = rt.anchorMax = new Vector2(0.5f, 0.5f);
        rt.anchoredPosition = from;
        Vector2 ctrl = from + new Vector2(Random.Range(-250f, 250f), Random.Range(-120f, 220f));
        Tween.Run(dur, k =>
        {
            if (!rt) return;
            Vector2 to = _flyLayer.InverseTransformPoint(target.position);
            Vector2 a = Vector2.Lerp(from, ctrl, k), b = Vector2.Lerp(ctrl, to, k);
            rt.anchoredPosition = Vector2.Lerp(a, b, k);
            float s = k < 0.15f ? Tween.OutBack(k / 0.15f) : Mathf.Lerp(1f, 0.7f, k);
            rt.localScale = Vector3.one * s;
        }, Tween.InCubic, () => { if (rt) Destroy(rt.gameObject); arrive?.Invoke(); });
    }

    // ============================== RESULTS ==============================

    void OnBattleEnd(bool win)
    {
        _state = State.Results;
        var s = _battle.S;
        _reward = s.Coins; // no win bonus: reward = coins earned in battle
        _stars = win ? Mathf.Clamp(_battle.Hearts, 1, 3) : 0; // one star per heart left
        _collecting = false;
        _collectBtn.Button.interactable = _retryBtn.Button.interactable = true;

        _resTitle.text = L.T(win ? "victory" : "defeat");
        _resTitleRt.GetComponent<Image>().color = win ? Art.Green : Art.Red;
        _resSub.text = win ? L.F("res_win", Meta.Battle, Mathf.RoundToInt(s.Time))
                           : L.F("res_lose", Mathf.RoundToInt(_battle.Progress * 100));
        int[] vals = { s.Popped, s.Merges, s.Slows, s.Biggest };
        for (int i = 0; i < 4; i++) _resStats[i].text = "0";
        _resReward.text = "0";
        foreach (var st in _resStars) { st.color = StarOff; st.rectTransform.localScale = Vector3.one; }
        SetPills(true);
        _totalText.text = Meta.Coins.ToString();
        if (win) Meta.Battle++;
        Show(_results);

        // count-ups, staged
        for (int i = 0; i < 4; i++)
        {
            int idx = i, target = vals[i];
            Tween.Run(0.45f, k => { if (_resStats[idx]) _resStats[idx].text = (idx == 3 && target == 0 ? "-" : Mathf.RoundToInt(target * k).ToString()); }, Tween.OutCubic,
                () => Tween.Punch(_resStats[idx].transform, 0.3f, 0.2f), 0.35f + i * 0.12f);
        }
        int baseCoins = s.Coins;
        Tween.Run(0.8f, k =>
        {
            _resReward.text = Mathf.RoundToInt(baseCoins * k).ToString();
            if (Time.frameCount % 3 == 0 && k < 1) Sfx.I.Play(Sfx.I.Coin, 0.25f, 1f + k * 0.5f);
        }, Tween.OutCubic, () =>
        {
            Tween.Punch(_resRewardIcon, 0.3f, 0.3f);
            Tween.Punch(_resReward.transform, 0.35f, 0.3f);
            Sfx.I.Play(Sfx.I.Buy, 0.6f);
            for (int i = 0; i < _stars; i++)
            {
                int si = i;
                Tween.Delay(0.2f + si * 0.28f, () =>
                {
                    if (_state != State.Results || _collecting) return;
                    var st = _resStars[si];
                    st.color = Art.Gold;
                    Tween.PopIn(st.transform, 0.35f);
                    Sfx.I.Play(Sfx.I.Merge, 0.7f, 1.2f + si * 0.15f);
                    Haptics.Buzz(20);
                });
            }
        }, 0.85f);
    }

    void Collect(bool retry)
    {
        if (_collecting) return;
        _collecting = true;
        _collectBtn.Button.interactable = _retryBtn.Button.interactable = false;
        int reward = _reward;
        _resReward.text = reward.ToString();
        int start = Meta.Coins;
        Meta.Coins += reward;
        int stars = _stars; _stars = 0;
        int starStart = Meta.Stars;
        Meta.Stars += stars;
        for (int i = 0; i < stars; i++)
        {
            int si = i;
            var st = _resStars[si];
            st.color = Art.Gold;
            Vector2 sf = _flyLayer.InverseTransformPoint(st.rectTransform.position);
            st.color = StarOff;
            FlyCoin(sf, _starIcon, 0.6f + si * 0.08f, () =>
            {
                _starText.text = (starStart + si + 1).ToString();
                Tween.Punch(_starPill, 0.2f, 0.2f);
                Sfx.I.Play(Sfx.I.Merge, 0.6f, 1.3f + si * 0.15f);
            }, 100f, Art.Star, Art.Gold);
        }
        int pieces = Mathf.Clamp(reward / 5, 3, 14);
        Vector2 from = _flyLayer.InverseTransformPoint(_resRewardIcon.position);
        int arrived = 0;
        for (int i = 0; i < pieces; i++)
        {
            Tween.Delay(i * 0.04f, () =>
            {
                FlyCoin(from + Random.insideUnitCircle * 60f, _totalIcon, 0.55f, () =>
                {
                    arrived++;
                    _totalText.text = Mathf.RoundToInt(Mathf.Lerp(start, Meta.Coins, arrived / (float)pieces)).ToString();
                    Tween.Punch(_totalPill, 0.12f, 0.15f);
                    Sfx.I.Play(Sfx.I.Coin, 0.4f, 1f + arrived * 0.04f);
                }, 90f);
            });
        }
        Tween.Run(0.5f, k => _resReward.text = Mathf.RoundToInt(reward * (1 - k)).ToString(), Tween.OutCubic);
        float wait = retry ? 0.5f : pieces * 0.04f + 0.75f;
        Tween.Delay(wait, () =>
        {
            _shownTotal = Meta.Coins;
            _totalText.text = Meta.Coins.ToString();
            _starText.text = Meta.Stars.ToString();
            if (retry) StartBattle(); else GoMeta();
        });
    }

    // ============================== META ==============================

    void RefreshCards(bool animate)
    {
        _totalText.text = Meta.Coins.ToString();
        for (int i = 0; i < 3; i++)
        {
            var c = _cards[i];
            int lvl = Meta.Level[i];
            c.Lvl.text = L.F("lv", lvl + 1);
            c.Val.text = Meta.Format(i, Meta.ValueAt(i, lvl)) + "  >  <color=#2ED47A>" + Meta.Format(i, Meta.ValueAt(i, lvl + 1)) + "</color>";
            int cost = Meta.Cost(i);
            c.Buy.Label.text = cost.ToString();
            bool can = Meta.Coins >= cost;
            c.Buy.SetColor(can ? Art.Green : Off);
            c.Buy.Root.GetComponent<PressFx>().Pulse = can;
        }
    }

    void Buy(int i)
    {
        int cost = Meta.Cost(i);
        var c = _cards[i];
        if (Meta.Coins < cost)
        {
            // shake "no"
            var rt = c.Buy.Root; var p0 = rt.anchoredPosition;
            Tween.Run(0.3f, k => rt.anchoredPosition = p0 + Vector2.right * Mathf.Sin(k * 40f) * 14f * (1 - k), null, () => rt.anchoredPosition = p0);
            Tween.Punch(_totalPill, 0.15f, 0.2f);
            return;
        }
        int before = Meta.Coins;
        Meta.Coins -= cost;
        Meta.Level[i]++;
        Tween.Run(0.35f, k => _totalText.text = Mathf.RoundToInt(Mathf.Lerp(before, Meta.Coins, k)).ToString(), Tween.OutCubic);
        Sfx.I.Play(Sfx.I.Buy, 0.8f, 1f + Meta.Level[i] * 0.05f);
        Tween.Punch(c.Root, 0.08f, 0.3f);
        Tween.Punch(c.Lvl.transform, 0.6f, 0.35f);
        Tween.Punch(c.Val.transform, 0.3f, 0.35f);
        // sparkles from the button
        Vector2 at = _flyLayer.InverseTransformPoint(c.Buy.Root.position);
        for (int k = 0; k < 10; k++)
        {
            var s = Img(_flyLayer, "spark", Art.Star, Meta.Colors[i], at, new Vector2(60, 60));
            var rt = s.rectTransform;
            Vector2 dir = Random.insideUnitCircle.normalized * Random.Range(120f, 260f);
            Tween.Run(0.55f, q => { if (!rt) return; rt.anchoredPosition = at + dir * Tween.OutCubic(q); rt.localScale = Vector3.one * (1 - q); rt.localRotation = Quaternion.Euler(0, 0, q * 360f); },
                null, () => { if (rt) Destroy(rt.gameObject); });
        }
        RefreshCards(true);
    }
}

public class Bob : MonoBehaviour
{
    float _t;
    void Update()
    {
        _t += Time.unscaledDeltaTime;
        transform.localRotation = Quaternion.Euler(0, 0, Mathf.Sin(_t * 1.6f) * 2.5f);
        var rt = (RectTransform)transform;
        rt.localScale = Vector3.one * (rt.localScale.x > 0.99f ? 1f + 0.025f * Mathf.Sin(_t * 3f) : rt.localScale.x);
    }
}

// spins a UI element (blade icon)
public class Spin : MonoBehaviour
{
    public float Speed = -240f;
    void Update() { transform.Rotate(0, 0, Speed * Time.unscaledDeltaTime); }
}
