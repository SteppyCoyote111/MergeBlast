using System.Collections.Generic;
using TMPro;
using UnityEngine;
using UnityEngine.EventSystems;
using UnityEngine.InputSystem.UI;
using UnityEngine.Rendering.Universal;
using UnityEngine.UI;
using static UIKit;

// Entry point: builds the world + all four screens from code and runs the loop
// Start -> Battle(HUD) -> Results -> Meta -> Battle ...
public class Game : MonoBehaviour
{
    public static float TimeScaleTarget = 1f;
    enum State { Start, Battle, Results, Meta }
    State _state;

    Battle _battle;
    Canvas _canvas;
    RectTransform _root, _flyLayer;
    CanvasGroup _start, _hud, _results, _meta;

    // shared total-coins pill (start / results / meta)
    RectTransform _totalPill, _totalIcon;
    TextMeshProUGUI _totalText;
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
    TextMeshProUGUI _resTitle, _resSub, _resReward, _resBonus;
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

    void Awake()
    {
        Application.targetFrameRate = 60;
        Input.multiTouchEnabled = false;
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
        _battle.OnMerge += (p, v, m) => FlashBar();
        _battle.OnFirstBomb += ShowBombHint;
        _battle.OnEnd += OnBattleEnd;

        BuildUI();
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
        _totalPill = CoinPill(_root, new Vector2(-180, -90), out _totalText, out _totalIcon);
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

    void BuildHud()
    {
        var t = _hud.transform;
        _vignette = Img(Stretch(t, "vignette"), Art.Pixel, new Color(1, 0.2f, 0.3f, 0));
        for (int i = 0; i < 3; i++)
        {
            var h = Img(Rect(t, "heart", new Vector2(0, 1), new Vector2(0, 1), new Vector2(80 + i * 92, -90), new Vector2(84, 84)), Art.Heart, Art.Red);
            _hearts.Add(h);
        }
        var pill = CoinPill(t, new Vector2(-180, -90), out _hudCoins, out _hudIcon);

        _hudBattle = Txt(t, "BATTLE 1", 40, new Color(1, 1, 1, 0.8f), Vector2.zero, new Vector2(600, 60));
        var br = _hudBattle.rectTransform; br.anchorMin = br.anchorMax = new Vector2(0.5f, 1); br.anchoredPosition = new Vector2(0, -175);

        var bar = Rect(t, "bar", new Vector2(0.5f, 1), new Vector2(0.5f, 1), new Vector2(0, -225), new Vector2(900, 44));
        Img(bar, Art.Rounded, new Color(0, 0, 0, 0.4f), true);
        var inner = Rect(bar, "inner", Vector2.zero, Vector2.one, Vector2.zero, new Vector2(-12, -12));
        _barGhost = Rect(inner, "ghost", Vector2.zero, new Vector2(0, 1), Vector2.zero, Vector2.zero, new Vector2(0, 0.5f));
        Img(_barGhost, Art.RoundedSmall, new Color(1, 1, 1, 0.6f), true);
        _barFill = Rect(inner, "fill", Vector2.zero, new Vector2(0, 1), Vector2.zero, Vector2.zero, new Vector2(0, 0.5f));
        _barFillImg = Img(_barFill, Art.RoundedSmall, Art.Green, true);

        _hint = Txt(t, "HOLD & DRAG TO SHOOT", 58, Color.white, new Vector2(0, -300), new Vector2(1000, 100));
        _hint.rectTransform.anchorMin = _hint.rectTransform.anchorMax = new Vector2(0.5f, 0.5f);
        _bombHint = Txt(t, "MERGE INTO THE BOMB = BOOM!", 52, Art.Hex("FFB15C"), new Vector2(0, 200), new Vector2(1000, 100));
        _bombHint.gameObject.SetActive(false);
    }

    void BuildStart()
    {
        var t = _start.transform;
        var logo = Center(t, "logo", new Vector2(0, 480), new Vector2(1000, 420));
        var l1 = Txt(logo, Rainbow("MERGE"), 190, Color.white, new Vector2(0, 90), new Vector2(1000, 220));
        var l2 = Txt(logo, "BLAST", 210, Art.Gold, new Vector2(0, -100), new Vector2(1000, 240));
        logo.gameObject.AddComponent<Bob>();
        Txt(t, "Equal numbers merge. Merged balls pay double.\nBreak them before they reach you!", 40, new Color(1, 1, 1, 0.85f), new Vector2(0, 160), new Vector2(1000, 140), false);
        var play = Button(t, "PLAY", Art.Green, new Vector2(0, -380), new Vector2(620, 200), () => StartBattle(), 96);
        play.Root.GetComponent<PressFx>().Pulse = true;
        Button(t, "UPGRADES", Art.Purple, new Vector2(0, -620), new Vector2(480, 130), GoMeta, 56);
        _startBattle = Txt(t, "BATTLE 1", 44, new Color(1, 1, 1, 0.7f), new Vector2(0, -230), new Vector2(600, 70), false);
    }

    void BuildResults()
    {
        var t = _results.transform;
        Img(Stretch(t, "dim"), Art.Pixel, new Color(0.05f, 0.02f, 0.15f, 0.72f)).raycastTarget = true;
        _resPanel = Center(t, "panel", new Vector2(0, 0), new Vector2(920, 1280));
        Img(Rect(_resPanel, "sh", Vector2.zero, Vector2.one, new Vector2(0, -18), Vector2.zero), Art.Rounded, new Color(0, 0, 0, 0.35f), true);
        Img(_resPanel, Art.Rounded, Art.Hex("2E2470"), true);

        _resTitleRt = Center(_resPanel, "title", new Vector2(0, 600), new Vector2(820, 200));
        Img(_resTitleRt, Art.Rounded, Art.Green, true);
        _resTitle = Txt(_resTitleRt, "VICTORY!", 110, Color.white, Vector2.zero, new Vector2(800, 200));
        _resSub = Txt(_resPanel, "Battle 1 cleared", 44, new Color(1, 1, 1, 0.75f), new Vector2(0, 430), new Vector2(800, 70), false);

        string[] names = { "Balls popped", "Merges", "Bomb blasts", "Biggest ball" };
        for (int i = 0; i < 4; i++)
        {
            float y = 310 - i * 92;
            var row = Center(_resPanel, "row", new Vector2(0, y), new Vector2(780, 80));
            Img(row, Art.RoundedSmall, new Color(0, 0, 0, 0.2f), true);
            Txt(row, names[i], 42, new Color(1, 1, 1, 0.85f), new Vector2(-150, 0), new Vector2(440, 70), false, TextAlignmentOptions.Left);
            _resStats[i] = Txt(row, "0", 48, Color.white, new Vector2(250, 0), new Vector2(240, 70), true, TextAlignmentOptions.Right);
        }

        _resRewardIcon = Img(_resPanel, "rewardIcon", Art.Coin, Color.white, new Vector2(-150, -140), new Vector2(170, 170)).rectTransform;
        _resReward = Txt(_resPanel, "0", 130, Art.Gold, new Vector2(160, -140), new Vector2(400, 170), true, TextAlignmentOptions.Left);
        _resBonus = Txt(_resPanel, "WIN BONUS +50%", 44, Art.Green, new Vector2(0, -265), new Vector2(800, 70));

        _collectBtn = Button(_resPanel, "COLLECT", Art.Green, new Vector2(0, -390), new Vector2(640, 170), () => Collect(false), 80);
        _collectBtn.Root.GetComponent<PressFx>().Pulse = true;
        _retryBtn = Button(_resPanel, "FIGHT AGAIN", Art.Blue, new Vector2(0, -545), new Vector2(520, 110), () => Collect(true), 50);
    }

    void BuildMeta()
    {
        var t = _meta.transform;
        Img(Stretch(t, "dim"), Art.Pixel, new Color(0.08f, 0.05f, 0.2f, 0.82f)).raycastTarget = true;
        var title = Txt(t, "UPGRADES", 120, Color.white, Vector2.zero, new Vector2(900, 160));
        title.rectTransform.anchorMin = title.rectTransform.anchorMax = new Vector2(0.5f, 1);
        title.rectTransform.anchoredPosition = new Vector2(0, -260);

        for (int i = 0; i < 3; i++)
        {
            int idx = i;
            var c = new Card();
            c.Root = Center(t, "card" + i, new Vector2(0, 430 - i * 300), new Vector2(940, 260));
            Img(Rect(c.Root, "sh", Vector2.zero, Vector2.one, new Vector2(0, -14), Vector2.zero), Art.Rounded, new Color(0, 0, 0, 0.35f), true);
            Img(c.Root, Art.Rounded, Art.Hex("2E2470"), true);
            var iconBg = Img(c.Root, "iconBg", Art.Circle, Meta.Colors[i], new Vector2(-350, 0), new Vector2(170, 170));
            BuildIcon(iconBg.rectTransform, i);
            Txt(c.Root, Meta.Names[i], 52, Color.white, new Vector2(-60, 62), new Vector2(380, 70), true, TextAlignmentOptions.Left);
            Txt(c.Root, Meta.Descs[i], 32, new Color(1, 1, 1, 0.65f), new Vector2(-60, 10), new Vector2(380, 50), false, TextAlignmentOptions.Left);
            c.Lvl = Txt(c.Root, "LV 1", 36, Meta.Colors[i], new Vector2(-60, -50), new Vector2(380, 50), true, TextAlignmentOptions.Left);
            c.Val = Txt(c.Root, "", 40, Color.white, new Vector2(-60, -95), new Vector2(380, 50), false, TextAlignmentOptions.Left);
            c.Buy = Button(c.Root, "0", Art.Green, new Vector2(300, 0), new Vector2(270, 150), () => Buy(idx), 56);
            var ci = Img(c.Buy.Root.Find("body"), "coin", Art.Coin, Color.white, new Vector2(-80, 0), new Vector2(64, 64));
            c.Buy.Label.rectTransform.offsetMin = new Vector2(60, 0);
            _cards[i] = c;
        }

        _fightBtn = Button(t, "FIGHT!", Art.Red, new Vector2(0, -560), new Vector2(640, 190), () => StartBattle(), 96);
        _fightBtn.Root.GetComponent<PressFx>().Pulse = true;
        _metaBattle = Txt(t, "NEXT: BATTLE 2", 42, new Color(1, 1, 1, 0.75f), new Vector2(0, -720), new Vector2(900, 70), false);
    }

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

    void GoStart()
    {
        _state = State.Start;
        _battle.Attract();
        _startBattle.text = "BATTLE " + Meta.Battle;
        _totalPill.gameObject.SetActive(true);
        Show(_start);
    }

    void StartBattle()
    {
        _state = State.Battle;
        _totalPill.gameObject.SetActive(false);
        _shownBattleCoins = 0; _hudCoins.text = "0";
        _shownProgress = _ghostProgress = 0;
        _hudBattle.text = "BATTLE " + Meta.Battle;
        foreach (var h in _hearts) { h.color = Art.Red; h.rectTransform.localScale = Vector3.one; }
        _hint.gameObject.SetActive(true);
        _bombHint.gameObject.SetActive(false);
        _battle.Begin();
        Show(_hud);
        Sfx.I.Play(Sfx.I.Whoosh, 0.8f);
    }

    void GoMeta()
    {
        _state = State.Meta;
        _battle.Attract();
        _totalPill.gameObject.SetActive(true);
        _metaBattle.text = "NEXT: BATTLE " + Meta.Battle + (Meta.Battle > 1 ? "   (balls +" + Mathf.RoundToInt((Meta.HpScale - 1) * 100) + "% HP)" : "");
        RefreshCards(false);
        Show(_meta);
    }

    void Update()
    {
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
            if (_vignette.color.a > 0) { var c = _vignette.color; c.a = Mathf.MoveTowards(c.a, 0, Time.unscaledDeltaTime * 0.8f); _vignette.color = c; }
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

    void FlyCoin(Vector2 from, RectTransform target, float dur, System.Action arrive, float size = 64f)
    {
        var img = Img(_flyLayer, "flycoin", Art.Coin, Color.white, Vector2.zero, new Vector2(size, size));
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
        _reward = win ? Mathf.RoundToInt(s.Coins * 1.5f) : s.Coins;
        _collecting = false;
        _collectBtn.Button.interactable = _retryBtn.Button.interactable = true;

        _resTitle.text = win ? "VICTORY!" : "DEFEAT";
        _resTitleRt.GetComponent<Image>().color = win ? Art.Green : Art.Red;
        _resSub.text = win ? "Battle " + Meta.Battle + " cleared in " + Mathf.RoundToInt(s.Time) + "s"
                           : "Wave " + Mathf.RoundToInt(_battle.Progress * 100) + "% cleared - coins are yours!";
        int[] vals = { s.Popped, s.Merges, s.Bombs, s.Biggest };
        for (int i = 0; i < 4; i++) _resStats[i].text = "0";
        _resReward.text = "0";
        _resBonus.gameObject.SetActive(false);
        _totalPill.gameObject.SetActive(true);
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
            if (!win) return;
            _resBonus.gameObject.SetActive(true);
            Tween.PopIn(_resBonus.transform, 0.35f);
            Tween.Run(0.5f, k => _resReward.text = Mathf.RoundToInt(Mathf.Lerp(baseCoins, _reward, k)).ToString(), Tween.OutCubic,
                () => { Tween.Punch(_resReward.transform, 0.35f, 0.3f); Sfx.I.Play(Sfx.I.Buy, 0.6f); }, 0.2f);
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
            c.Lvl.text = "LV " + (lvl + 1);
            c.Val.text = Meta.Format(i, Meta.ValueAt(i, lvl)) + "  >  <color=#2ED47A>" + Meta.Format(i, Meta.ValueAt(i, lvl + 1)) + "</color>";
            int cost = Meta.Cost(i);
            c.Buy.Label.text = cost.ToString();
            bool can = Meta.Coins >= cost;
            c.Buy.SetColor(can ? Art.Green : Art.Hex("5B5480"));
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
