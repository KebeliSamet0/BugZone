using UnityEngine;
using System.IO;
using System.Text;
using System;

public static class RunLogger
{
    // Tek dosya: CSV (Excel/Google Sheets açar). İstersen .txt yapabilirsin.
    private static string FilePath => Path.Combine(Application.persistentDataPath, "bugzone_runs.csv");

    // Bir koşuyu dosyaya ekle
    public static void Append(string playerName, int score, float seconds)
    {
        try
        {
            bool writeHeader = !File.Exists(FilePath);

            // Basit CSV güvenliği: virgül ve çift tırnakları kaçır.
            string safeName = playerName?.Replace("\"", "\"\"") ?? "Guest";
            string timeStr = FormatTime(seconds);
            string dateStr = DateTime.Now.ToString("yyyy-MM-dd HH:mm");

            var sb = new StringBuilder();
            if (writeHeader) sb.AppendLine("DateTime,Name,Score,Elapsed");

            sb.AppendLine($"{dateStr},\"{safeName}\",{score},{timeStr}");
            File.AppendAllText(FilePath, sb.ToString(), Encoding.UTF8);
        }
        catch (Exception e)
        {
            Debug.LogWarning($"[RunLogger] Yazma hatası: {e.Message}");
        }
    }

    private static string FormatTime(float secs)
    {
        int m = Mathf.FloorToInt(secs / 60f);
        int s = Mathf.FloorToInt(secs % 60f);
        return $"{m:00}:{s:00}";
    }
}
