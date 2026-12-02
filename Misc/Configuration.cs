using Godot;

namespace MiniGolf.Misc;

public static class Configuration
{
    private static readonly ConfigFile config = new();

    public static void Load()
    {
        var check = config.Load("user://settings.cfg");

        if (check.Equals(Error.FileNotFound))
        {
            // Store some values (Section, Key, Value)
            config.SetValue("Audio", "SFX", true);
            config.SetValue("Audio", "BGM", true);
            config.SetValue("Gameplay", "Wind_Strength", 0);
        } // If the file exists, config already contains the old data and can be modified directly
        else if (!check.Equals(Error.Ok))
        {
            // Other read errors (such as corruption), handle as needed
            GD.PushError("Failed to load settings: " + check);
            return;
        }

        // Save to the user directory (persists outside the project folder)
        var err = config.Save("user://settings.cfg");

        if (!err.Equals(Error.Ok))
        {
            GD.PushError($"Failed to save settings: {err}");
        }
    }

    public static void SetSFX(bool value) => config.SetValue("Audio", "SFX", value);

    public static void SetBGM(bool value) => config.SetValue("Audio", "BGM", value);

    public static void SetWindStrength(int value) =>
        config.SetValue("Gameplay", "Wind_Strength", value);

    public static bool SFXEnabled => (bool)config.GetValue("Audio", "SFX");
    public static bool BGMEnabled => (bool)config.GetValue("Audio", "BGM");

    public static int WindStrength => (int)config.GetValue("Gameplay", "Wind_Strength");

    public static string DebugValueString
    {
        get
        {
            var check = config.Load("user://settings.cfg");
            if (!check.Equals(Error.FileNotFound))
            {
                var bgm = config.GetValue("Audio", "BGM");
                var sfx = config.GetValue("Audio", "SFX");
                var windStrength = config.GetValue("Gameplay", "Wind_Strength");

                return $"BGM {bgm} SFX {sfx} WindStrength {windStrength}";
            }

            return "BLANK";
        }
    }

    public static bool SaveSettings()
    {
        Error err = config.Save("user://settings.cfg");
        if (err != Error.Ok)
        {
            GD.PushError($"Failed to save settings: {err}");
            return false;
        }
        return true;
    }
}
