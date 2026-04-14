using System.Text.Json;
using System.IO;

namespace HighSchool.Data;

public static class GameData
{
    private static readonly string SavePath = Path.Combine(
        Environment.GetFolderPath(Environment.SpecialFolder.ApplicationData),
        "TwilightHigh",
        "save.json"
    );

    public static SaveData Load()
    {
        try
        {
            if (File.Exists(SavePath))
            {
                var json = File.ReadAllText(SavePath);
                return JsonSerializer.Deserialize<SaveData>(json) ?? new SaveData();
            }
        }
        catch
        {
            // If loading fails, return new data
        }
        
        return new SaveData();
    }

    public static void Save(SaveData data)
    {
        try
        {
            var dir = Path.GetDirectoryName(SavePath);
            if (!string.IsNullOrEmpty(dir) && !Directory.Exists(dir))
            {
                Directory.CreateDirectory(dir);
            }

            var json = JsonSerializer.Serialize(data, new JsonSerializerOptions { WriteIndented = true });
            File.WriteAllText(SavePath, json);
        }
        catch
        {
            // Silently fail if save fails
        }
    }

    public static bool IsFirstLaunch()
    {
        var data = Load();
        return data.IsFirstTime;
    }

    public static void CompleteFirstLaunch()
    {
        var data = Load();
        data.IsFirstTime = false;
        Save(data);
    }

    public static void UnlockLevel(int level)
    {
        var data = Load();
        if (level > data.UnlockedLevels)
        {
            data.UnlockedLevels = level;
            Save(data);
        }
    }

    public static int GetUnlockedLevels()
    {
        var data = Load();
        return data.UnlockedLevels;
    }
}

public class SaveData
{
    public bool IsFirstTime { get; set; } = true;
    public int UnlockedLevels { get; set; } = 1;
    public int TotalScore { get; set; } = 0;
    public DateTime LastPlayed { get; set; } = DateTime.MinValue;
}