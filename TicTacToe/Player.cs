using System.Collections.Generic;

public class Player
{
    public bool Active { get; set; }
    public string Marker { get; set; }

    public string Name { get; set; }

    public List<string> Tiles { get; set; } = new();

    public Dictionary<string, int> Score { get; set; } = new()
    {
        { "wins", 0 },
        { "losses", 0 },
        { "ties", 0 }
    };

    public Player(string marker)
    {
        Marker = marker;
    }

    public void AddTile(string value)
    {
        Tiles.Add(value);
    }
}