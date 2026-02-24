using UnityEngine;
using System.Collections.Generic;
using System.Linq;
using System.IO;
using System;

public static class LeaderboardService
{
    [Serializable] public class Entry { public string name; public int score; public float seconds; public string date; }
    [Serializable] class Data { public List<Entry> entries = new(); }

    static string FilePath => Path.Combine(Application.persistentDataPath, "leaderboard.json");

    static Data Load()
    {
        if (!File.Exists(FilePath)) return new Data();
        try { return JsonUtility.FromJson<Data>(File.ReadAllText(FilePath)) ?? new Data(); }
        catch { return new Data(); }
    }

    static void Save(Data d)
    {
        try { File.WriteAllText(FilePath, JsonUtility.ToJson(d, true)); }
        catch { /* yazamasak da oyun devam etsin */ }
    }

    public static void Add(string name, int score, float seconds)
    {
        var data = Load();
        data.entries.Add(new Entry
        {
            name = string.IsNullOrWhiteSpace(name) ? "Guest" : name,
            score = score,
            seconds = seconds,
            date = DateTime.Now.ToString("yyyy-MM-dd HH:mm")
        });
        data.entries = data.entries
            .OrderByDescending(e => e.score)
            .ThenBy(e => e.seconds)
            .Take(50) // ilk 50 tut
            .ToList();
        Save(data);
    }

    public static List<Entry> Top(int n = 3)
    {
        return Load().entries
            .OrderByDescending(e => e.score)
            .ThenBy(e => e.seconds)
            .Take(n).ToList();
    }
}
