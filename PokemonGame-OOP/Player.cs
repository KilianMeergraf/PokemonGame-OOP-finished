namespace PokemonPlayer
{
    public class Player
    {
        public string Spielername;
        public Pokemon[] Pokemons;
        public Pokemon AktPoke;
        public Pokemon LebendPoke;

        public void SetActivePokemon()
        {
            Console.ForegroundColor = ConsoleColor.Red;
            Console.WriteLine($"Player {Spielername}: Ihre verfügbaren Pokemons sind:");
            Console.ResetColor();

            
            foreach (var poke in Pokemons)
            {
                if (poke.alivePoke == 1)
                {
                    poke.PrintPokeInfo();
                }
            }

            Console.WriteLine("Bitte wähle dein Pokémon (1-4):");
            string eingabe = Console.ReadLine();

            int index;
            if (int.TryParse(eingabe, out index))
            {
                index -= 1;

                if (index >= 0 && index < Pokemons.Length)
                {
                    AktPoke = Pokemons[index];
                }
            }
        }

        public void Angriff(Player a)
        {
            Pokemon Feind = a.AktPoke;
            AktPoke.Attackiere(Feind);

            Console.WriteLine();
            
            if (AktPoke.Kraftpunkte >= 0)
            {
                AktPoke.PrintPokeInfo();
            }

            if (Feind.Kraftpunkte >= 0)
            {
                Feind.PrintPokeInfo();
            }
        }
    }
}