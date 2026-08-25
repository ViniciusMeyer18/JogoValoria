using RPG.Elementos;
using RPG.Habilidades;

namespace RPG.Classes
{
    public class Arqueiro : Classe
    {
        public int DanoMinimo { get; set; }
        public int DanoMaximo { get; set; }

        public Arqueiro()
            : base(
                "Arqueiro",
                150,
                25,
                Elemento.Vento)
        {
            DanoMinimo = 20;
            DanoMaximo = 30;

            Habilidades.Add(
                new Habilidade(
                    "Flecha Dupla",
                    50,
                    Elemento.Vento));

            Habilidades.Add(
                new Habilidade(
                    "Tiro Preciso",
                    70,
                    Elemento.Vento));

            Habilidades.Add(
                new Habilidade(
                    "Chuva de Flechas",
                    80,
                    Elemento.Vento));
        }

        public bool Critico()
        {
            Random random = new Random();

            return random.Next(1, 101) <= 50;
        }

        public double DanoCritico()
        {
            return 3.0;
        }
    }
}