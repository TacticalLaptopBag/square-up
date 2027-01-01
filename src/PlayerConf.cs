using Godot;

namespace SquareUp;

public static class PlayerConf
{
    public const string Path = "user://player_conf.cfg";

    private static ConfigFile _config;

    private static ConfigFile GetConf()
    {
        if (_config != null)
            return _config;
        
        _config = new ConfigFile();
        var err = _config.Load(Path);
        if (err != Error.Ok)
        {
            GD.PushError($"Failed to load config file: {err}");
        }
        return _config;
    }

    public static int ColorIndex
    {
        get => GetConf().GetValue("Player", "color_index", 0).AsInt32();
        set
        {
            var conf = GetConf();
            conf.SetValue("Player", "color_index", value);
            conf.Save(Path);
        }
    }
}