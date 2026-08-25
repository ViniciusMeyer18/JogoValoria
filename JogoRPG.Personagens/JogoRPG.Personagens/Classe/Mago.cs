using RPG.Elementos;
using RPG.Habilidades;

namespace RPG.Classes
{
    public class Mago : Classe
    {
        public Mago()
            : base(
                "Mago",
                125,
                75,
                Elemento.Fogo)
        {
            Habilidades.Add(
                new Habilidade(
                    "Bola de Fogo",
                    75,
                    Elemento.Fogo));

            Habilidades.Add(
                new Habilidade(
                    "Raio Arcano",
                    80,
                    Elemento.Raio));

            Habilidades.Add(
                new Habilidade(
                    "Tempestade de Gelo",
                    85,
                    Elemento.Gelo));

            Habilidades.Add(
                new Habilidade(
                    "Cura",
                    50,
                    Elemento.Luz));
        }

        public bool PodeRenascer()
        {
            Random random = new Random();

            return random.Next(1, 101) <= 7;
        }

        public double BonusElemental()
        {
            return 0.10;
        }
    }
}