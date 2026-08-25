using RPG.Elementos;
using RPG.Habilidades;

namespace RPG.Classes
{
    public class Paladino : Classe
    {
        public int PocoDaVida { get; set; }

        public Paladino()
            : base(
                "Paladino",
                130,
                30,
                Elemento.Luz)
        {
            PocoDaVida = 100;

            Habilidades.Add(
                new Habilidade(
                    "Luz Divina",
                    60,
                    Elemento.Luz));

            Habilidades.Add(
                new Habilidade(
                    "Escudo Sagrado",
                    0,
                    Elemento.Luz));

            Habilidades.Add(
                new Habilidade(
                    "Julgamento",
                    75,
                    Elemento.Luz));
        }

        public int CuraPorTurno()
        {
            return (int)(PocoDaVida * 0.10);
        }
    }
}