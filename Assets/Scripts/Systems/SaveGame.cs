using System;
using System.Collections.Generic;
using System.IO;
using UnityEngine;

[Serializable]
public class StarDriftSave
{
    public int coins;
    public List<string> coinIds = new List<string>();
    public List<string> completed = new List<string>();
    public List<string> bestTimes = new List<string>();
    public int deaths;
    public int coinsSpent;
    public int bonusHealth;
    public int bonusMagazine;
    public int bonusDamage;
    public float healRateMultiplier = 1f;
    public float master = 1f;
    public float music = 1f;
    public float sfx = 1f;
    public float sensitivity = 1f;
    public float fov = 70f;
    public bool invertY;
    public bool screenShake = true;
    public bool postProcessing = true;
    public bool damageNumbers;
    public bool holdToFire;
    public bool fullscreen = true;
    public int quality = 2;
    public int width;
    public int height;
    public string bindingOverrides = "";
    public string assetBindingOverrides = "";
    public bool introShown;
    public bool firstCoin;
    public bool firstGravity;
    public bool firstBoss;
}

public static class SaveGame
{
    public static StarDriftSave Data { get; private set; } = new StarDriftSave();

    static string FilePath => Path.Combine(Application.persistentDataPath, "stardrift-save.json");

    [RuntimeInitializeOnLoadMethod(RuntimeInitializeLoadType.BeforeSceneLoad)]
    static void Boot()
    {
        Load();
    }

    public static int Spendable => Mathf.Max(0, Data.coins - Data.coinsSpent);

    public static void Load()
    {
        try
        {
            if (File.Exists(FilePath))
            {
                string json = File.ReadAllText(FilePath);
                var loaded = JsonUtility.FromJson<StarDriftSave>(json);
                if (loaded != null)
                    Data = loaded;
            }
        }
        catch (Exception e)
        {
            Debug.LogWarning("StarDrift save could not be read: " + e.Message);
            Data = new StarDriftSave();
        }

        if (Data.coinIds == null) Data.coinIds = new List<string>();
        if (Data.completed == null) Data.completed = new List<string>();
        if (Data.bestTimes == null) Data.bestTimes = new List<string>();
        if (Data.healRateMultiplier <= 0f) Data.healRateMultiplier = 1f;
        if (Data.master <= 0f) Data.master = Data.master < 0f ? 0f : 1f;
        if (Data.fov < 40f) Data.fov = 70f;

        PlayerInventory.T_Coins = Data.coins;
        PlayerInventory.collectedCoins = new HashSet<string>(Data.coinIds);
        ApplySettings();
    }

    public static void Write()
    {
        try
        {
            Data.coins = PlayerInventory.T_Coins;
            Data.coinIds = new List<string>(PlayerInventory.collectedCoins);
            File.WriteAllText(FilePath, JsonUtility.ToJson(Data, true));
        }
        catch (Exception e)
        {
            Debug.LogWarning("StarDrift save could not be written: " + e.Message);
        }
    }

    public static void SyncFromInventory()
    {
        Write();
    }

    public static bool TrySpend(int cost)
    {
        if (cost < 0 || Spendable < cost)
            return false;
        Data.coinsSpent += cost;
        Write();
        return true;
    }

    public static void MarkComplete(string scene)
    {
        if (string.IsNullOrEmpty(scene))
            return;
        if (!Data.completed.Contains(scene))
            Data.completed.Add(scene);
        Write();
    }

    public static bool IsComplete(string scene)
    {
        return Data.completed != null && Data.completed.Contains(scene);
    }

    public static void SetBest(string scene, float seconds)
    {
        if (string.IsNullOrEmpty(scene) || seconds < 0f)
            return;
        float current = GetBest(scene);
        string key = scene + "|";
        Data.bestTimes.RemoveAll(entry => entry.StartsWith(key, StringComparison.Ordinal));
        if (current < 0f || seconds < current)
            Data.bestTimes.Add(scene + "|" + seconds.ToString("0.00"));
        else
            Data.bestTimes.Add(scene + "|" + current.ToString("0.00"));
        Write();
    }

    public static float GetBest(string scene)
    {
        if (Data.bestTimes == null)
            return -1f;
        string key = scene + "|";
        for (int i = 0; i < Data.bestTimes.Count; i++)
        {
            string entry = Data.bestTimes[i];
            if (entry != null && entry.StartsWith(key, StringComparison.Ordinal) &&
                float.TryParse(entry.Substring(key.Length), out float seconds))
                return seconds;
        }
        return -1f;
    }

    public static void ResetProgress()
    {
        float master = Data.master;
        float music = Data.music;
        float sfx = Data.sfx;
        float sensitivity = Data.sensitivity;
        float fov = Data.fov;
        bool invert = Data.invertY;
        bool shake = Data.screenShake;
        bool post = Data.postProcessing;
        bool numbers = Data.damageNumbers;
        bool hold = Data.holdToFire;
        Data = new StarDriftSave
        {
            master = master,
            music = music,
            sfx = sfx,
            sensitivity = sensitivity,
            fov = fov,
            invertY = invert,
            screenShake = shake,
            postProcessing = post,
            damageNumbers = numbers,
            holdToFire = hold
        };
        PlayerInventory.T_Coins = 0;
        PlayerInventory.collectedCoins.Clear();
        Write();
        ApplySettings();
    }

    public static void ApplySettings()
    {
        AudioBus.Master = Mathf.Clamp01(Data.master);
        AudioBus.Music = Mathf.Clamp01(Data.music);
        AudioBus.Sfx = Mathf.Clamp01(Data.sfx);
        AudioListener.volume = AudioBus.Master;
        QualitySettings.SetQualityLevel(Mathf.Clamp(Data.quality, 0, QualitySettings.names.Length - 1), true);
        if (Data.width > 0 && Data.height > 0)
            Screen.SetResolution(Data.width, Data.height, Data.fullscreen);
        else
            Screen.fullScreen = Data.fullscreen;
    }
}
