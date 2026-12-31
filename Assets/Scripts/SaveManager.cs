using System;
using System.Collections.Generic;
using System.IO;
using System.Linq;
using Newtonsoft.Json;
using UnityEngine;
using UnityEngine.Events;
using UnityEngine.InputSystem.Interactions;

#region SaveManager Class
public class SaveManager : MonoBehaviour
{
    
    // The names  of the settings as variables for easier access
    // public const string SV_ = "";
    public const string SV_WallpaperColor = "Wallpaper Color";
    public const string SV_Wallpaper = "Wallpaper";
    public const string SV_StarControllerStyle = "Star Controller Style";
    ////////

    public const string SaveFile = "save.json";
    public static readonly string Path = Environment.GetFolderPath(Environment.SpecialFolder.ApplicationData) + "\\GIAN\\";
    public static string FilePath => Path + SaveFile;
    public static SaveStruct LoadedSave { get; private set; }

    private static int DelayRemaining = 0;
    public static void LoadSave()
    {
        bool HadToCreateIt = CreateSaveFileIfDoesntExist();
        if(HadToCreateIt)
            return;
        string content = File.ReadAllText(FilePath);


        try
        {
            LoadedSave = JsonConvert.DeserializeObject<LightSaveStructForSave>(content).ToRegular();
            if(LoadedSave.games is null && LoadedSave.settings is null)
            {
                LoadedSave = SaveStruct.Empty;
            }
            LoadedSave.CreateIfNull();
        }
        catch(Exception e)
        {
            Debug.LogWarning($"Failed to load save file.\n{e}");
            LoadedSave = SaveStruct.Empty;
        }
    }

    public static void Save()
    {
        try
        {
            print(LoadedSave.ConvertToString());
            CreateSaveFileIfDoesntExist();
            string content = JsonConvert.SerializeObject(LoadedSave.ToLight(), Formatting.Indented);
            File.WriteAllText(FilePath, content);
            print("Save success");
        } catch(IOException e)
        {
            print($"Failed to save. Delaying. {e}");
            DelaySave();
        }
        
    }

    public static void DelaySave(int FrameDelay = 1)
    {
        DelayRemaining = FrameDelay;
    }

    private static bool CreateSaveFileIfDoesntExist()
    {
        bool HadToCreateIt = false;
        if(!Directory.Exists(Path))
            Directory.CreateDirectory(Path);
        if(!File.Exists(FilePath))
        {
            File.CreateText(FilePath);
            LoadedSave = SaveStruct.Empty;
            HadToCreateIt = true;
            // File.WriteAllText(Path + SaveFile, JsonSerializer.Serialize(LoadedSave));
        }
        return HadToCreateIt;
    }

    void Start()
    {
        // LoadSave();
        CursorManager.main.SetPointer(PointerStates.Rest);
    }

    void Update()
    {
        if(DelayRemaining > 0)
        {
            DelayRemaining--;
            if(DelayRemaining == 0)
            {
                Save();
            }
        }
    }

    void OnApplicationQuit()
    {
        Save();
        // print("Saved!");
    }

    public static string GetGameInfo(GameStruct game, bool IgnorePersonalNotes = false)
    {
        if(string.IsNullOrEmpty(game.DisplayName)) game.DisplayName = "Unnamed";
        string sep = "-";
        string final_sep = "";
        for(int i = 0; i < game.DisplayName.Length*1.5f; i++)
            final_sep += sep;
        return 
@$"{game.DisplayName}
{final_sep}
{GetPlaytimeString(game.TotalPlaytime)}

{(IgnorePersonalNotes ? "" : (game.Note != 0 ? $"You rated this game {Plural((game.Note-1)/2f, "star", null)}.\n": "You didn't rate this game yet."))}
Personal Notes:
  {(IgnorePersonalNotes ? "" : (string.IsNullOrEmpty(game.PersonalNotes) ? "No personal notes yet." : '"' + game.PersonalNotes + '"'))}";
    }

    public static string GetGameInfoForSCPosition(GameStruct game)
    {
        string sep = "-";
        string final_sep = "";
        for(int i = 0; i < game.DisplayName.Length*1.5f; i++)
            final_sep += sep;
        return 
@$"{game.DisplayName}
{final_sep}
{GetPlaytimeString(game.TotalPlaytime)}

{(game.Note != 0 ? $"You rated this game {Plural((game.Note-1)/2f, "star", null)}.\n": "You didn't rate this game yet.")}";
    }

    public static string GetPlaytimeString(float PlaytimeSeconds)
    {
        if(PlaytimeSeconds > 0)
        {
            int  intps = (int)PlaytimeSeconds;
            int Seconds = intps % 60;
            int Minutes = intps/60 % 60;
            int Hours = intps/3600 % 24;
            int Days = intps/86400; // 3600*24 = 86400

            (int, string)[] values = WhichIsGreaterThanZero((Days, "day"), (Hours, "hour"), (Minutes, "minute"), (Seconds, "second"));

            string final = "You played this game for ";
            int i = 0;
            foreach(var v in values)
            {
                if(i == values.Length-1 && values.Length != 1)
                    final += "and ";
                if(i == 0 && v.Item1 == 1)
                    final += $"a{(v.Item2[0] == 'h' ? "n" : "")} {v.Item2} ";
                else
                    final += Plural(v.Item1, v.Item2);
                i++;
            }
            final += "in total.";
            return final;
            // This is WAY more readable than what I did first.
            // (What I did first:)
            // $"You played {(Days > 0 ? Plural(Days, "Day") : "")}{(Days > 0 || Hours > 0 ? Plural(Hours, "Hour") : "")}{(Days > 0 || Hours > 0 || Minutes > 0 ? Plural(Minutes, "Minute") : "")}{Plural(Seconds, "Second")} in total"
        }
        return "You have never played this game.";
    }

    private static (int, string)[] WhichIsGreaterThanZero(params (int, string)[] values)
    {
        List<(int, string)> final = new();
        foreach(var v in values)
        {
            if(v.Item1 > 0)
                final.Add(v);
        }
        return final.ToArray();
    }

    private static string Plural(float v, string unit, char? end = ' ')
    {
        return $"{v} {(v != 1 ? $"{unit}s" : unit)}{(end != null ? end : "")}";
    }

    public static object FromStringTo(Type type, string value)
    {
        if(type.IsEnum)
        {
            if(Enum.TryParse(type, value, out object result))
                return result;
            return GetDefault(type);
        }
        
        switch(type.Name)
        {
            case nameof(Color):
                string[] values = value.Split(',');
                if(values.Length == 3 || values.Length == 4)
                {
                    bool rs = float.TryParse(values[0], out float r);
                    bool gs = float.TryParse(values[1], out float g);
                    bool bs = float.TryParse(values[2], out float b);
                    bool alphaS = float.TryParse(values[3], out float a);

                    if(rs && gs && bs)
                    {
                        if(alphaS)
                            return new Color(r, g, b, a);
                        else
                            return new Color(r, g, b);
                    }
                }
                break;
        }
        return null;
    }

    public static string FromTypeToSaveString(object value)
    {
        if(value.GetType() == typeof(string)) return (string)value;
        if(value.GetType().IsEnum)
            return value.ToString();
        switch(value.GetType().Name)
        {
            case nameof(Color):
                Color color = (Color)value;
                return $"{color.r},{color.g},{color.b},{color.a}";
        }

        return null;
    }

    public static bool IsNumber(object value)
    {
        return value is sbyte
                || value is byte
                || value is short
                || value is ushort
                || value is int
                || value is uint
                || value is long
                || value is ulong
                || value is float
                || value is double
                || value is decimal;
    }

    public static object CantBeNull(Type type, object value)
    {
        if(value is null)
        {
            // print($"{type.Name}'s default is {GetDefault(type)}");
            return GetDefault(type);
        }
        return value;
    }

    public static object GetDefault(Type type)
    {
        // print($"Getting Default. Type: {type.Name} | IsEnum: {type.IsEnum}");
        if(type.IsEnum)
            return Enum.Parse(type, Enum.GetNames(type)[0]);
        if(type.IsValueType)
            return Activator.CreateInstance(type);
        return null;
    }

    public static SettingStruct GetSetting(string name)
    {
        SettingStruct empty = SettingStruct.EmptyWithName(name);
        if(SettingStruct.DefaultSet.TryGetValue(empty, out SettingStruct defstruct))
        {
            if(LoadedSave.settings.TryGetValue(empty, out SettingStruct actual))
                return actual;
            SettingStruct defclone = defstruct.Clone();
            LoadedSave.settings.Add(defclone);
            return defclone;
        }
        return null;
    }
    public static SettingStruct GetDefaultSetting(string name)
    {
        SettingStruct empty = SettingStruct.EmptyWithName(name);
        SettingStruct.DefaultSet.TryGetValue(empty, out SettingStruct actual);
        SettingStruct defclone = null;
        if(actual is not null)
        {
            defclone = actual.Clone();
            if(!LoadedSave.settings.TryGetValue(empty, out _))
                LoadedSave.settings.Add(defclone);
        }
        return defclone;
    }

    public static string[] GetCategories()
    {
        HashSet<string> categories = new();
        foreach(SettingStruct setting in SettingStruct.DefaultSet)
        {
            if(!categories.Contains(setting.Category))
                categories.Add(setting.Category);
        }
        return categories.ToArray();
    }

    public static SettingStruct[] GetCategorySettings(string CategName)
    {
        HashSet<SettingStruct> settings = new();
        foreach(SettingStruct setting in SettingStruct.DefaultSet)
        {
            if(!LoadedSave.settings.Contains(setting)) LoadedSave.settings.Add(setting.Clone());
            LoadedSave.settings.TryGetValue(setting, out SettingStruct actual);
            if(actual.Category == CategName)
                settings.Add(actual);
        }
        return settings.ToArray();
    }
}
#endregion
#region ###
#endregion

#region SaveStructs
public struct SaveStruct
{
    public List<GameStruct> games;
    public HashSet<SettingStruct> settings;

    public static SaveStruct Empty => new()
    {
        games = new(),
        settings = SettingStruct.DefaultSet,
    };

    public readonly string ConvertToString()
    {
        string final = "";
        bool isfirst = true;
        foreach(GameStruct game in games)
        {
            if(isfirst)
                isfirst = false;
            else
                final += "\n";
            final += $"{game.DisplayName}'s personal notes: {game.PersonalNotes}";
        }

        return final;
    }

    public LightSaveStructForSave ToLight()
    {
        List<LightSettingStruct> set = new();
        foreach(SettingStruct setting in settings)
        {
            set.Add(setting.ToLight());
        }
        return new()
        {
            games = games,
            settings = set
        };
    }

    public void CreateIfNull()
    {
        games ??= new();
        settings ??= SettingStruct.DefaultSet;
    }
}

public class GameStruct
{
    public string CoverImagePath;
    public string DiskImagePath;
    public string DisplayName;

    public bool OnDifferentDevice = false;
    public string ProcessName;

    public float TotalPlaytime;
    
    public int Note
    {
        get => m_Note;
        set => m_Note = Mathf.Clamp(value, 0, 11);
    }

    public string PersonalNotes = "";

    private int m_Note;
}

public class SettingStruct
{
    public static SettingStruct EmptyWithName(string name)
    {
        return new()
        {
            Name = name
        };
    }
    #region Default Settings
    public static HashSet<SettingStruct> DefaultSet => new()
    {
        new()
        {
            Name = "Wallpaper Color",
            Type = typeof(Color),
            Value = new Color(50/255f, 0, 25/255f),
            Category = "Theme"
        },
        new()
        {
            Name = "Star Controller Style",
            Tooltip = "Whether the star counter in the games changes sprites or has a smooth animation",
            Type = typeof(StarControllerStyle),
            Value = StarControllerStyle.SmoothAnimation,
            Category = "Theme"
        },
        new()
        {
            Name = "Wallpaper",
            Tooltip = "The background image of the whole application",
            Type = typeof(string),
            Value = "blank",
            Category = "Theme"
        },
    };
    #endregion
    #region ###
    #endregion


    public string Name { get; private protected set; }
    public string Tooltip { get; private protected set; } = null;
    public string Category { get; private protected set; } = null;
    public Type Type { get; private protected set; }
    public object Value
    {
        get => SaveManager.CantBeNull(Type, m_Value);
        set
        {
            if(value == m_Value) return;
            if(value is null)
            {
                m_Value = SaveManager.CantBeNull(Type, value);
                return;
            }
            if(value.GetType() != Type) throw new InvalidCastException($"Expected type {Type}, got {value.GetType()}");
            m_Value = value;
            Changed?.Invoke(value);
        }
    }

    private object m_Value;

    public UnityEvent<object> Changed = new();

    public override int GetHashCode()
    {
        return Name.GetHashCode();
    }

    public override bool Equals(object obj)
    {
        return obj.GetType() == typeof(SettingStruct) && obj.GetHashCode() == GetHashCode();
    }

    public static bool operator ==(SettingStruct a, object b)
    {
        return a.Equals(b);
    }

    public static bool operator !=(SettingStruct a, object b)
    {
        return !a.Equals(b);
    }

    public SettingStruct Clone()
    {
        return new()
        {
            Name = Name,
            Type = Type,
            Value = Value,
            Category = Category
        };
    }

    public LightSettingStruct ToLight()
    {
        if(SaveManager.IsNumber(Value) || Value is null)
            return new()
            {
                name = Name,
                value = Value
            };
        return new()
        {
            name = Name,
            value = SaveManager.FromTypeToSaveString(Value)
        };
    }

    public override string ToString()
    {
        return $"Setting(Name = \"{Name}\", Type = \"{Type.Name}\", Category = \"{Category}\", Value = \"{Value}\")";
    }
}

public struct LightSettingStruct
{
    public string name;
    public object value;

    public readonly SettingStruct ToRegular()
    {
        HashSet<SettingStruct> def = SettingStruct.DefaultSet;
        bool Success = def.TryGetValue(SettingStruct.EmptyWithName(name), out SettingStruct actualValue);
        if(!Success) return null;
        SettingStruct final = actualValue.Clone();
        if(value?.GetType() == typeof(string) && final.Type != typeof(string))
        {
            final.Value = SaveManager.FromStringTo(final.Type, (string)value);
            if(final.Value is null) return null;
        }
        else
            final.Value = SaveManager.CantBeNull(final.Type, value);
        return final;
    }
}

public struct LightSaveStructForSave
{
    public List<GameStruct> games;
    public List<LightSettingStruct> settings;

    public SaveStruct ToRegular()
    {
        HashSet<SettingStruct> set = new();
        if(settings is not null)
        {
            foreach(LightSettingStruct setting in settings)
            {
                SettingStruct regular = setting.ToRegular();
                if(regular is null) continue;
                set.Add(regular);
            }
        }
        else
        {
            set = SettingStruct.DefaultSet;
        }

        return new()
        {
            games = games,
            settings = set
        };
    }
}

#endregion
#region ###
#endregion