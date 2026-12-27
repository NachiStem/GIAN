using System;
using System.Collections.Generic;
using System.IO;
using Newtonsoft.Json;
using Unity.VisualScripting;
using UnityEngine;

public class SaveManager : MonoBehaviour
{
    public const string SaveFile = "\\save.json";
    public static readonly string Path = Environment.GetFolderPath(Environment.SpecialFolder.ApplicationData) + "\\GIAN";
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
            LoadedSave = JsonConvert.DeserializeObject<SaveStruct>(content);
            if(LoadedSave.games is null)
            {
                LoadedSave = SaveStruct.Empty;
            }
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
            string content = JsonConvert.SerializeObject(LoadedSave, Formatting.Indented);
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
}


public struct SaveStruct
{
    public List<GameStruct> games;

    public static SaveStruct Empty => new()
    {
        games = new()
    };

    public string ConvertToString()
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
}

public class GameStruct
{
    public string CoverImagePath;
    public string DiskImagePath;
    public string DisplayName;

    public float TotalPlaytime;
    
    public int Note
    {
        get => m_Note;
        set => m_Note = Mathf.Clamp(value, 0, 11);
    }

    public string PersonalNotes;

    private int m_Note;
}