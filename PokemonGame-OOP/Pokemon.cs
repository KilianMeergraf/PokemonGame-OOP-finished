namespace PokemonPlayer
{
    public class Pokemon
    {
        public string Name;
        public string Typ;
        public uint Kraftpunkte;
        public Attacke PokeAttack;
        public int nummer { get; set; }
        public int alivePoke { get; set; }

        public void SetKraftPunkte(uint Kraftpunkte)
        {
            this.Kraftpunkte = Kraftpunkte;
        }

        public void Attackiere(Pokemon Feind)
        {
            Kämpfe(Feind);
        }

        private void Kämpfe(Pokemon Feind)
        {
            uint schaden = PokeAttack.Staerke;

            if (schaden <= Feind.Kraftpunkte)
            {
                Feind.Kraftpunkte = Feind.Kraftpunkte - schaden;
            }
            else
            {
                Feind.Kraftpunkte = 0;
            }
        }

        public bool IstErschöpft()
        {
            bool istTot = (Kraftpunkte <= 0);

            if (istTot)
            {
                Console.ForegroundColor = ConsoleColor.Red;
                Console.WriteLine("Pokemon ist gestorben!");
                Console.ResetColor();

                alivePoke = 0;
                return false;
            }

            return true;
        }

        public void PrintPokeInfo()
        {
            Console.WriteLine($"{nummer}. Ich bin {Name} vom Typ {Typ} und habe {Kraftpunkte} KP.");
            PokeAttack?.PrintAttackInfo();
        }
    }
}