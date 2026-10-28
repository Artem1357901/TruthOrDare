namespace TruthOrDare.Models;

public class GameItem
{
    public string Text { get; set; } = "";
    public override string ToString() => Text;
}