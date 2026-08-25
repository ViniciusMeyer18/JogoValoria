using RPG.Elementos;
using RPG.Habilidades;

namespace RPG.Classes
{
    public class Guerreiro : Classe
    {
        public int Escudo { get; set; }

        public Guerreiro()
            : base(
                "Guerreiro",
                180,
                40,
                Elemento.Terra)
        {
            Escudo = 50;

            Habilidades.Add(
                new Habilidade(
                    "Corte Poderoso",
                    60,
                    Elemento.Terra));

            Habilidades.Add(
                new Habilidade(
                    "Investida",
                    50,
                    Elemento.Terra));

            Habilidades.Add(
                new Habilidade(
                    "Escudo de Ferro",
                    0,
                    Elemento.Terra));
        }

        public double ReducaoEscudo()
        {
            return 0.15;
        }
    }
}