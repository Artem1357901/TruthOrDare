using System.Collections.ObjectModel;
using CommunityToolkit.Mvvm.ComponentModel;

namespace TruthOrDare.Models;

public partial class Player : ObservableObject
{
    [ObservableProperty] private string _name = "";
    [ObservableProperty] private int _score;

    public ObservableCollection<string> Truths { get; set; } = new();
    public ObservableCollection<string> Dares { get; set; } = new();
}