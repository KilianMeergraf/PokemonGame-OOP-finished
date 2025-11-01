using System.Net.Mime;

namespace PokemonPlayer
{
    public class Controller
    {
        public Player Player1 { get; set; }
        public Player Player2 { get; set; }

        public Player aktPl1 { get; set; }
        public Player aktPl2 { get; set; }
        private bool istSpieler1Dran = true;

        public Controller()
        {
            Pokemon Glumanda = new Pokemon();
            Glumanda.Name = "Glumanda";
            Glumanda.Typ = "Feuer";
            Glumanda.SetKraftPunkte(70);
            Attacke Feuerfuß = new Attacke();
            Feuerfuß.Name = "Feuerfuß";
            Feuerfuß.Staerke = 30;
            Glumanda.PokeAttack = Feuerfuß;
            Glumanda.nummer = 1;
            Glumanda.alivePoke = 1;

            Pokemon Zebriz = new Pokemon();
            Zebriz.Name = "Zebriz";
            Zebriz.Typ = "Energie";
            Zebriz.SetKraftPunkte(110);
            Attacke Blitz = new Attacke();
            Blitz.Name = "Blitz";
            Blitz.Staerke = 30;
            Zebriz.PokeAttack = Blitz;
            Zebriz.nummer = 2;
            Zebriz.alivePoke = 1;

            Pokemon Pikachu = new Pokemon();
            Pikachu.Name = "Pikachu";
            Pikachu.Typ = "Blitz";
            Pikachu.SetKraftPunkte(120);
            Attacke Donner = new Attacke();
            Donner.Name = "Donner";
            Donner.Staerke = 30;
            Pikachu.PokeAttack = Donner;
            Pikachu.nummer = 3;
            Pikachu.alivePoke = 1;

            Pokemon Glurak = new Pokemon();
            Glurak.Name = "Glurak";
            Glurak.Typ = "Flamme";
            Glurak.SetKraftPunkte(140);
            Attacke Feuer = new Attacke();
            Feuer.Name = "Feuer";
            Feuer.Staerke = 40;
            Glurak.PokeAttack = Feuer;
            Glurak.nummer = 4;
            Glurak.alivePoke = 1;

            Pokemon Bisaflor = new Pokemon();
            Bisaflor.Name = "Bisaflor";
            Bisaflor.Typ = "Samen";
            Bisaflor.SetKraftPunkte(150);
            Attacke Notdünger = new Attacke();
            Notdünger.Name = "Notdünger";
            Notdünger.Staerke = 40;
            Bisaflor.PokeAttack = Notdünger;
            Bisaflor.nummer = 1;
            Bisaflor.alivePoke = 1;

            Pokemon Turtok = new Pokemon();
            Turtok.Name = "Turtok";
            Turtok.Typ = "Panzertier";
            Turtok.SetKraftPunkte(180);
            Attacke Sturzbach = new Attacke();
            Sturzbach.Name = "Sturzbach";
            Sturzbach.Staerke = 50;
            Turtok.PokeAttack = Sturzbach;
            Turtok.nummer = 2;
            Turtok.alivePoke = 1;

            Pokemon Arceus = new Pokemon();
            Arceus.Name = "Arceus";
            Arceus.Typ = "Alpha";
            Arceus.SetKraftPunkte(120);
            Attacke Variabilitaet = new Attacke();
            Variabilitaet.Name = "Variabilität";
            Variabilitaet.Staerke = 45;
            Arceus.PokeAttack = Variabilitaet;
            Arceus.nummer = 3;
            Arceus.alivePoke = 1;

            Pokemon Azugladis = new Pokemon();
            Azugladis.Name = "Azugladis";
            Azugladis.Typ = "Feuerklinge";
            Azugladis.SetKraftPunkte(130);
            Attacke Feuerfaenger = new Attacke();
            Feuerfaenger.Name = "Feuerfänger";
            Feuerfaenger.Staerke = 30;
            Azugladis.PokeAttack = Feuerfaenger;
            Azugladis.nummer = 4;
            Azugladis.alivePoke = 1;

            Player1 = new Player();
            Player1.Spielername = "Eins";
            Player1.Pokemons = new Pokemon[] { Glumanda, Zebriz, Pikachu, Glurak };

            Player2 = new Player();
            Player2.Spielername = "Zwei";
            Player2.Pokemons = new Pokemon[] { Bisaflor, Turtok, Arceus, Azugladis };

            aktPl1 = new Player();
            aktPl2 = new Player();
        }

        public Controller(Player Player1, Player Player2)
        {
            this.Player1 = Player1;
            this.Player2 = Player2;
        }

        public void AktivPlayer()
        {
            if (istSpieler1Dran)
            {
                aktPl1 = Player1;
                aktPl2 = Player2;
            }
            else
            {
                aktPl1 = Player2;
                aktPl2 = Player1;
            }

            istSpieler1Dran = !istSpieler1Dran;
        }

        public void Init()
        {
            if (aktPl1.AktPoke == null || aktPl1.AktPoke.alivePoke == 0)
                aktPl1.SetActivePokemon();

            if (aktPl2.AktPoke == null || aktPl2.AktPoke.alivePoke == 0)
                aktPl2.SetActivePokemon();

            Console.WriteLine($"Player {aktPl1.Spielername}, wählen:");
            Console.WriteLine("a ... Angriff");
            Console.WriteLine("b ... Wechsel");
            Console.WriteLine("c ... überspringen");
            Console.WriteLine("d ... Ende");

            string eingabe = Console.ReadLine();

            if (eingabe == "a") aktPl1.Angriff(aktPl2);
            else if (eingabe == "b") aktPl1.SetActivePokemon();
            else if (eingabe == "d") Environment.Exit(0);
        }

        public void Run()
        {
            while (Player1.Pokemons.Any(p => p.alivePoke == 1) &&
                   Player2.Pokemons.Any(p => p.alivePoke == 1))
            {
                AktivPlayer();
                Init();

                if (!aktPl1.AktPoke.IstErschöpft() &&
                    aktPl1.Pokemons.Any(p => p.alivePoke == 1))
                    aktPl1.SetActivePokemon();

                if (!aktPl2.AktPoke.IstErschöpft() &&
                    aktPl2.Pokemons.Any(p => p.alivePoke == 1))
                    aktPl2.SetActivePokemon();
            }

            if (Player1.Pokemons.Any(p => p.alivePoke == 1))
                Console.WriteLine($"Spieler {Player1.Spielername} hat gewonnen!");
            else
                Console.WriteLine($"Spieler {Player2.Spielername} hat gewonnen!");
        }
    }
}