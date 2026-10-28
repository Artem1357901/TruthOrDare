using System;
using System.Collections.Generic;
using System.Collections.ObjectModel;
using System.Linq;
using CommunityToolkit.Mvvm.ComponentModel;
using CommunityToolkit.Mvvm.Input;
using TruthOrDare.Models;
using TruthOrDare.Services;

namespace TruthOrDare.ViewModels;

public partial class MainViewModel : ViewModelBase
{
    private readonly Random _rnd = new();


    public ObservableCollection<Player> Players { get; } = new();

    [ObservableProperty] private string _newPlayerName = "";
    [ObservableProperty] private Player? _selectedPlayer;

    [ObservableProperty] private string _currentPlayer = "—";
    [ObservableProperty] private string _currentTask = "Добавьте игроков и нажмите «Начать игру»";
    [ObservableProperty] private string _taskType = "";
    [ObservableProperty] private bool _isGameRunning;


    [ObservableProperty] private bool _isChoosing = true;


    public bool IsTaskShown => !IsChoosing && IsGameRunning;


    [ObservableProperty] private string _winnerText = "";
    [ObservableProperty] private bool _isGameFinished;

    private int _currentIndex = -1;


    [ObservableProperty] private string _newTruth = "";
    [ObservableProperty] private string _newDare = "";

    public MainViewModel()
    {
        var saved = GameStorage.LoadPlayers();
        foreach (var p in saved)
        {
            p.Truths ??= new ObservableCollection<string>();
            p.Dares ??= new ObservableCollection<string>();

            if (p.Truths.Count == 0) foreach (var t in GameData.Truths) p.Truths.Add(t);
            if (p.Dares.Count == 0) foreach (var d in GameData.Dares) p.Dares.Add(d);

            Players.Add(p);
        }

        SelectedPlayer = Players.FirstOrDefault();


        PropertyChanged += (_, e) =>
        {
            if (e.PropertyName == nameof(IsChoosing) || e.PropertyName == nameof(IsGameRunning))
                OnPropertyChanged(nameof(IsTaskShown));
        };
    }

    private void Save() => GameStorage.SavePlayers(Players.ToList());



    [RelayCommand]
    private void AddPlayer()
    {
        var name = NewPlayerName.Trim();
        if (string.IsNullOrWhiteSpace(name)) return;
        if (Players.Any(p => p.Name.Equals(name, StringComparison.OrdinalIgnoreCase))) return;

        var player = new Player { Name = name };
        foreach (var t in GameData.Truths) player.Truths.Add(t);
        foreach (var d in GameData.Dares) player.Dares.Add(d);

        Players.Add(player);
        SelectedPlayer ??= player;
        NewPlayerName = "";
        Save();
    }

    [RelayCommand]
    private void RemovePlayer(Player? player)
    {
        if (player == null) return;
        Players.Remove(player);

        if (ReferenceEquals(SelectedPlayer, player))
            SelectedPlayer = Players.FirstOrDefault();

        Save();
    }


    [RelayCommand]
    private void StartGame()
    {
        if (Players.Count < 2) return;


        foreach (var p in Players) p.Score = 0;
        WinnerText = "";
        IsGameFinished = false;

        _currentIndex = -1;
        IsGameRunning = true;
        NextTurn();
    }

    [RelayCommand]
    private void StopGame()
    {
        IsGameRunning = false;
        _currentIndex = -1;
        CurrentPlayer = "—";
        CurrentTask = "Игра остановлена";
        TaskType = "";
        IsChoosing = true;
        WinnerText = "";
        IsGameFinished = false;
    }

 
    [RelayCommand] private void Truth() => ShowTask(isTruth: true);
    [RelayCommand] private void Dare() => ShowTask(isTruth: false);

    private void ShowTask(bool isTruth)
    {
        if (!IsGameRunning || !IsChoosing) return;
        if (_currentIndex < 0 || _currentIndex >= Players.Count) return;

        var player = Players[_currentIndex];

        if (isTruth)
        {
            TaskType = "ПРАВДА";
            CurrentTask = player.Truths.Count == 0
                ? "У этого игрока нет вопросов."
                : player.Truths[_rnd.Next(player.Truths.Count)];
        }
        else
        {
            TaskType = "ДЕЙСТВИЕ";
            CurrentTask = player.Dares.Count == 0
                ? "У этого игрока нет заданий."
                : player.Dares[_rnd.Next(player.Dares.Count)];
        }

        IsChoosing = false;
    }


    [RelayCommand]
    private void CompleteTask()
    {
        if (IsChoosing) return;
        if (_currentIndex >= 0 && _currentIndex < Players.Count)
            Players[_currentIndex].Score += 5;

        Save();
        NextTurn();
    }


    [RelayCommand]
    private void SkipTask()
    {
        if (IsChoosing) return;
        if (_currentIndex >= 0 && _currentIndex < Players.Count)
            Players[_currentIndex].Score -= 5;

        Save();
        NextTurn();
    }

    private void NextTurn()
    {
        if (Players.Count == 0) return;

        _currentIndex = (_currentIndex + 1) % Players.Count;
        CurrentPlayer = Players[_currentIndex].Name;
        CurrentTask = "Выберите: Правда или Действие";
        TaskType = "";
        SelectedPlayer = Players[_currentIndex];
        IsChoosing = true;
    }

  

    [RelayCommand]
    private void FinishGame()
    {
        if (Players.Count == 0) return;

        IsGameRunning = false;
        IsChoosing = true;
        TaskType = "";
        CurrentTask = "Игра завершена";


        var max = Players.Max(p => p.Score);
        var winners = Players.Where(p => p.Score == max).ToList();

        WinnerText = winners.Count == 1
            ? $"🏆 Победитель: {winners[0].Name} ({winners[0].Score} очков)"
            : "🏆 Ничья между: " + string.Join(", ", winners.Select(w => $"{w.Name} ({w.Score})"));

        var table = string.Join("\n",
            Players.OrderByDescending(p => p.Score)
                   .Select(p => $"{p.Name}: {p.Score}"));

        WinnerText += "\n\n" + table;
        IsGameFinished = true;
    }

  

    [RelayCommand]
    private void AddTruth()
    {
        var t = NewTruth.Trim();
        if (string.IsNullOrEmpty(t) || SelectedPlayer == null) return;
        SelectedPlayer.Truths.Add(t);
        NewTruth = "";
        Save();
    }

    [RelayCommand]
    private void AddDare()
    {
        var d = NewDare.Trim();
        if (string.IsNullOrEmpty(d) || SelectedPlayer == null) return;
        SelectedPlayer.Dares.Add(d);
        NewDare = "";
        Save();
    }

    [RelayCommand]
    private void RemoveTruth(string? item)
    {
        if (item == null || SelectedPlayer == null) return;
        SelectedPlayer.Truths.Remove(item);
        Save();
    }

    [RelayCommand]
    private void RemoveDare(string? item)
    {
        if (item == null || SelectedPlayer == null) return;
        SelectedPlayer.Dares.Remove(item);
        Save();
    }

    [RelayCommand]
    private void ResetSelectedPlayerLists()
    {
        if (SelectedPlayer == null) return;

        SelectedPlayer.Truths.Clear();
        SelectedPlayer.Dares.Clear();

        foreach (var t in GameData.Truths) SelectedPlayer.Truths.Add(t);
        foreach (var d in GameData.Dares) SelectedPlayer.Dares.Add(d);

        Save();
    }
}