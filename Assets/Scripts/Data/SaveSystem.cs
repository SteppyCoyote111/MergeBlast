using System;
using UnityEngine;

// Persists player progress (coins, battle number, upgrade levels, owned skills) in PlayerPrefs as JSON.
// Load() once at startup; Save() is called by the data classes after every change.
public static class SaveSystem
{
    const string Key = "save_v1";

    [Serializable]
    class SaveData
    {
        public int coins;
        public int battle = 1;
        public int[] upgrades = new int[0];
        public bool[] skills = new bool[0];
    }

    static bool _loaded; // don't overwrite the save before it has been read

    public static void Load()
    {
        var data = new SaveData();
        string json = PlayerPrefs.GetString(Key, "");
        if (!string.IsNullOrEmpty(json))
        {
            try { JsonUtility.FromJsonOverwrite(json, data); }
            catch (Exception e) { Debug.LogWarning("Save is corrupted, starting fresh: " + e.Message); data = new SaveData(); }
        }

        Progress.Restore(data.coins, data.battle);
        Upgrades.Restore(data.upgrades);
        SkillCatalog.Restore(data.skills);
        _loaded = true;
    }

    public static void Save()
    {
        if (!_loaded) return;
        var data = new SaveData
        {
            coins = Progress.Coins,
            battle = Progress.Battle,
            upgrades = Upgrades.Snapshot(),
            skills = SkillCatalog.Snapshot(),
        };
        PlayerPrefs.SetString(Key, JsonUtility.ToJson(data));
        PlayerPrefs.Save();
    }

    // Wipes the progress (e.g. for a debug "reset" button).
    public static void Reset()
    {
        PlayerPrefs.DeleteKey(Key);
        PlayerPrefs.Save();
        _loaded = false;
        Load();
    }
}
