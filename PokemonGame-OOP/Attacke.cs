namespace PokemonPlayer;

public class Attacke
{
    public string Name;
    public  uint Staerke;

    public void PrintAttackInfo()
    {
        Console.WriteLine($"Die Attacke {Name} hat {Staerke} Kraft.");
    }
}
