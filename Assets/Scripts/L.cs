using System;
using System.Collections.Generic;
using TMPro;
using UnityEngine;

// Localization (Russian first, English second) + player settings saved in PlayerPrefs.
public static class L
{
    public static bool Ru = true;
    public static bool MusicOn = true, SoundOn = true, VibroOn = true;
    public static event Action Changed;

    static readonly Dictionary<string, string[]> D = new Dictionary<string, string[]>
    {
        { "play", new[] { "ИГРАТЬ", "PLAY" } },
        { "upgrades", new[] { "УЛУЧШЕНИЯ", "UPGRADES" } },
        { "tagline", new[] { "Одинаковые числа сливаются в шар побольше.\nРазбей их, пока они не добрались до тебя!", "Equal numbers merge into a bigger ball.\nBreak them before they reach you!" } },
        { "battle", new[] { "БОЙ {0}", "BATTLE {0}" } },
        { "hint", new[] { "ЗАЖМИ И ВЕДИ, ЧТОБЫ СТРЕЛЯТЬ", "HOLD & DRAG TO SHOOT" } },
        { "slow_hint", new[] { "РАЗБЕЙ ЛЕДЯНОЙ ШАР — ВСЁ ЗАМЕДЛИТСЯ!", "BREAK THE ICE BALL TO SLOW EVERYTHING!" } },
        { "victory", new[] { "ПОБЕДА!", "VICTORY!" } },
        { "defeat", new[] { "ПОРАЖЕНИЕ", "DEFEAT" } },
        { "res_win", new[] { "Бой {0} пройден за {1} с", "Battle {0} cleared in {1}s" } },
        { "res_lose", new[] { "Волна пройдена на {0}% — монеты твои!", "Wave {0}% cleared - coins are yours!" } },
        { "stat0", new[] { "Шаров разбито", "Balls popped" } },
        { "stat1", new[] { "Слияний", "Merges" } },
        { "stat2", new[] { "Замедлений", "Slow-mos" } },
        { "stat3", new[] { "Самый большой шар", "Biggest ball" } },
        { "collect", new[] { "ЗАБРАТЬ", "COLLECT" } },
        { "again", new[] { "ЕЩЁ БОЙ", "FIGHT AGAIN" } },
        { "up_name0", new[] { "УРОН", "DAMAGE" } },
        { "up_name1", new[] { "ТЕМП ОГНЯ", "FIRE RATE" } },
        { "up_name2", new[] { "МАГНИТ МОНЕТ", "COIN MAGNET" } },
        { "up_desc0", new[] { "Пули бьют сильнее", "Bullets hit harder" } },
        { "up_desc1", new[] { "Больше пуль в секунду", "More bullets per second" } },
        { "up_desc2", new[] { "Больше монет за шар", "More coins per ball" } },
        { "lv", new[] { "УР. {0}", "LV {0}" } },
        { "fight", new[] { "В БОЙ!", "FIGHT!" } },
        { "next", new[] { "ДАЛЕЕ: БОЙ {0}", "NEXT: BATTLE {0}" } },
        { "next_hp", new[] { "   (шары +{0}% прочности)", "   (balls +{0}% HP)" } },
        { "per_sec", new[] { "/с", "/s" } },
        { "pause", new[] { "ПАУЗА", "PAUSED" } },
        { "settings", new[] { "НАСТРОЙКИ", "SETTINGS" } },
        { "music", new[] { "МУЗЫКА", "MUSIC" } },
        { "sound", new[] { "ЗВУКИ", "SOUND" } },
        { "language", new[] { "ЯЗЫК", "LANGUAGE" } },
        { "on", new[] { "ВКЛ", "ON" } },
        { "off", new[] { "ВЫКЛ", "OFF" } },
        { "resume", new[] { "ПРОДОЛЖИТЬ", "RESUME" } },
        { "close", new[] { "ГОТОВО", "DONE" } },
        { "main_menu", new[] { "В ГЛАВНОЕ МЕНЮ", "MAIN MENU" } },
        { "menu_warn", new[] { "Монеты за этот бой не сохранятся", "Coins from this battle won't be kept" } },
        { "fx_merge", new[] { "СЛИЯНИЕ!", "MERGE!" } },
        { "fx_heart", new[] { "+1 ЖИЗНЬ", "+1 LIFE" } },
        { "fx_slow", new[] { "ЗАМЕДЛЕНИЕ!", "SLOW-MO!" } },
        { "fx_turbo", new[] { "ТУРБО!", "TURBO!" } },
        { "vibro", new[] { "ВИБРАЦИЯ", "VIBRATION" } },
        { "skins", new[] { "НАВЫКИ", "SKILLS" } },
        { "sk0", new[] { "ЛАЗЕР", "LASER" } },
        { "sk1", new[] { "ЩИТ", "SHIELD" } },
        { "sk2", new[] { "ЛЕЗВИЯ", "BLADES" } },
        { "skd0", new[] { "После 100 попаданий включается сам: луч режет всё на своём пути 2,5 с", "Fires by itself after 100 hits: the beam cuts through everything for 2.5 s" } },
        { "skd1", new[] { "60 попаданий заряжают кнопку. 6 с шары отскакивают, жизни целы", "60 hits charge the button. For 6 s balls bounce off and you take no damage" } },
        { "skd2", new[] { "Каждые 7 с сами вылетают 3 лезвия и раскалывают шары", "Every 7 s three blades fly out on their own and split balls" } },
        { "owned", new[] { "ЕСТЬ", "OWNED" } },
        { "free", new[] { "БЕСПЛАТНО", "FREE" } },
        { "fx_laser", new[] { "ЛАЗЕР!", "LASER!" } },
        { "fx_shield", new[] { "ЩИТ!", "SHIELD!" } },
        { "skin0", new[] { "КЛАССИКА", "CLASSIC" } },
        { "skin1", new[] { "ПЛАМЯ", "FLAME" } },
        { "skin2", new[] { "ТОКСИК", "TOXIC" } },
        { "skin3", new[] { "ЗОЛОТО", "GOLD" } },
        { "select", new[] { "ВЫБРАТЬ", "SELECT" } },
        { "selected", new[] { "ВЫБРАН", "EQUIPPED" } },
    };

    struct Bound { public TMP_Text Text; public string Key; }
    static readonly List<Bound> _bound = new List<Bound>();

    public static string T(string k) { string[] v; return D.TryGetValue(k, out v) ? v[Ru ? 0 : 1] : k; }
    public static string F(string k, params object[] a) => string.Format(T(k), a);

    // Static label: text follows the language automatically.
    public static X Bind<X>(X t, string key) where X : TMP_Text
    {
        t.text = T(key);
        _bound.Add(new Bound { Text = t, Key = key });
        return t;
    }

    public static void Init()
    {
        _bound.Clear();
        Changed = null;
        Ru = PlayerPrefs.GetInt("lang", 0) == 0; // Russian by default
        MusicOn = PlayerPrefs.GetInt("music", 1) == 1;
        SoundOn = PlayerPrefs.GetInt("sound", 1) == 1;
        VibroOn = PlayerPrefs.GetInt("vibro", 1) == 1;
    }

    static void Save()
    {
        PlayerPrefs.SetInt("lang", Ru ? 0 : 1);
        PlayerPrefs.SetInt("music", MusicOn ? 1 : 0);
        PlayerPrefs.SetInt("sound", SoundOn ? 1 : 0);
        PlayerPrefs.SetInt("vibro", VibroOn ? 1 : 0);
        PlayerPrefs.Save();
    }

    public static void SetLang(bool ru)
    {
        Ru = ru; Save();
        foreach (var b in _bound) if (b.Text) b.Text.text = T(b.Key);
        Changed?.Invoke();
    }
    public static void SetMusic(bool on) { MusicOn = on; Save(); Changed?.Invoke(); }
    public static void SetSound(bool on) { SoundOn = on; Save(); Changed?.Invoke(); }
    public static void SetVibro(bool on) { VibroOn = on; Save(); Changed?.Invoke(); if (on) Haptics.Buzz(40); }
}
