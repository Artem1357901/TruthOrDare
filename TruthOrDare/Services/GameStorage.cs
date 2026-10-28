using System;
using System.Collections.Generic;
using System.IO;
using System.Text.Json;
using TruthOrDare.Models;

namespace TruthOrDare.Services;

public static class GameStorage
{
    private static readonly string Folder =
        Path.Combine(Environment.GetFolderPath(Environment.SpecialFolder.ApplicationData), "TruthOrDare");

    private static readonly string PlayersFile = Path.Combine(Folder, "players.json");

    static GameStorage()
    {
        Directory.CreateDirectory(Folder);
    }



    public static void SavePlayers(List<Player> players)
    {
        var json = JsonSerializer.Serialize(players, new JsonSerializerOptions { WriteIndented = true });
        File.WriteAllText(PlayersFile, json);
    }

    public static List<Player> LoadPlayers()
    {
        if (!File.Exists(PlayersFile)) return new List<Player>();
        try
        {
            var json = File.ReadAllText(PlayersFile);
            return JsonSerializer.Deserialize<List<Player>>(json) ?? new List<Player>();
        }
        catch { return new List<Player>(); }
    }
}