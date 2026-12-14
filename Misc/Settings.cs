namespace MiniGolf.Misc;

public static class Settings
{
    public enum WindStrength
    {
        None,
        Weak,
        Strong,
        Random,
    }

    public enum WindDirection
    {
        Left,
        Right,
    }

    public enum WindAttenuationKey
    {
        Normal,
        Silent,
        MinWind,
        MaxWind,
    }

    public static readonly System.Collections.Generic.Dictionary<
        WindAttenuationKey,
        float
    > WindAttenuationDict = new()
    {
        { WindAttenuationKey.Normal, 1.00f },
        { WindAttenuationKey.Silent, 20.00f },
        { WindAttenuationKey.MinWind, 6.72f },
        { WindAttenuationKey.MaxWind, 0.196f },
    };

    // only for rich Text Label
    public const string RightArrow = "[b]\U0001F87A[/b]",
        LeftArrow = "[b]\U0001F878[/b]",
        Cross = "[b]\U0001F7AE[/b]";

    public static float GetWindStrength(WindStrength strength)
    {
        return strength switch
        {
            WindStrength.Random => -1.00f,
            WindStrength.None => 0.00f,
            WindStrength.Weak => (float)Godot.GD.RandRange(0.05f, 0.30f),
            WindStrength.Strong => (float)Godot.GD.RandRange(0.25f, 1.00f),
            _ => 0.00f,
        };
    }

    public static int GetWindDirection(WindDirection direction)
    {
        return direction switch
        {
            WindDirection.Left => -1,
            WindDirection.Right => 1,
            _ => 0,
        };
    }

    public static string GetWindStrengthText(WindStrength strength)
    {
        return strength switch
        {
            WindStrength.None => "None",
            WindStrength.Weak => "Weak",
            WindStrength.Strong => "Strong",
            WindStrength.Random => "Random",
            _ => "N/A",
        };
    }

    public static (float Value, WindStrength Level) RollWind(WindStrength setting)
    {
        var level =
            setting == WindStrength.Random
                ? new[] { WindStrength.None, WindStrength.Weak, WindStrength.Strong }[
                    Godot.GD.RandRange(0, 2)
                ]
                : setting;

        return (GetWindStrength(level), level);
    }

    public static void SetSFXMute(bool value)
    {
        int busIdx = Godot.AudioServer.GetBusIndex("SFX");
        if (busIdx == -1)
        {
            Godot.GD.PushError("SFX bus not found in default_bus_layout.tres");
            return;
        }

        Godot.AudioServer.SetBusMute(busIdx, !value);
    }

    public static void SetBGMMute(bool value)
    {
        int busIdx = Godot.AudioServer.GetBusIndex("BGM");
        if (busIdx == -1)
        {
            Godot.GD.PushError("SFX bus not found in default_bus_layout.tres");
            return;
        }

        Godot.AudioServer.SetBusMute(busIdx, !value);
    }

    public static float CurrentWindDirection { set; get; }

    public static float CurrentWindStrength { set; get; }
}
