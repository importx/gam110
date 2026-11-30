using System;

public class Player
{
    private string Marker { get; private set; }
    private Player(string marker)
    {
        Marker = marker;
    }
    private static string[] tiles = []
    {
        get => tiles;
        set => tiles.Append(value);
    }
    private string name { get; set; } }
    private static Dictionary<string, int> score = new Dictionary<string, int>();
    score.Add("wins", 0);
    score.Add("losses", 0);
    score.Add("ties", 0);
}
