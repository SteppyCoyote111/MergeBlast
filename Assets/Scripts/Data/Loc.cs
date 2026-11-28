using System.Collections.Generic;
using TMPro;

// Localization: Russian first, English second. Bound labels follow the language automatically.
public static class Loc
{
    static readonly Dictionary<string, string[]> Strings = new Dictionary<string, string[]>
    {
        { "play", new[] { "ИГРАТЬ", "PLAY" } },
        { "upgrades", new[] { "УЛУЧШЕНИЯ", "UPGRADES" } },
        { "skills", new[] { "НАВЫКИ", "SKILLS" } },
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
        { "vibro", new[] { "ВИБРАЦИЯ", "VIBRATION" } },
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
        { "fx_laser", new[] { "ЛАЗЕР!", "LASER!" } },
        { "fx_shield", new[] { "ЩИТ!", "SHIELD!" } },
        { "skill0", new[] { "ЛАЗЕР", "LASER" } },
        { "skill1", new[] { "ЛЕЗВИЯ", "BLADES" } },
        { "skill_desc0", new[] { "После 100 попаданий включается сам: луч режет всё на своём пути 2,5 с", "Fires by itself after 100 hits: the beam cuts through everything for 2.5 s" } },
        { "skill_desc1", new[] { "Каждые 7 с сами вылетают 3 лезвия и раскалывают шары", "Every 7 s three blades fly out on their own and split balls" } },
        { "owned", new[] { "ЕСТЬ", "OWNED" } },
        { "free", new[] { "БЕСПЛАТНО", "FREE" } },
    };

    struct Bound { public TMP_Text Text; public string Key; }
    static readonly List<Bound> BoundLabels = new List<Bound>();

    // Call after Settings.Load: relabels bound texts before any other Changed listener runs.
    public static void Init()
    {
        BoundLabels.Clear();
        Settings.Changed += Relabel;
    }

    public static string T(string key)
    {
        string[] v;
        return Strings.TryGetValue(key, out v) ? v[Settings.Russian ? 0 : 1] : key;
    }

    public static string F(string key, params object[] args) => string.Format(T(key), args);

    public static TText Bind<TText>(TText text, string key) where TText : TMP_Text
    {
        text.text = T(key);
        BoundLabels.Add(new Bound { Text = text, Key = key });
        return text;
    }

    static void Relabel()
    {
        foreach (var b in BoundLabels) if (b.Text) b.Text.text = T(b.Key);
    }
}
