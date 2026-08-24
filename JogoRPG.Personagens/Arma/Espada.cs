using RPG.Elementos;

namespace RPG.Armas
{
    public class Espada : Armas
    {
        public Espada() 
            : base(
                nome: "Espada Longa de Aço",
                danoBase: 25,
                elemento: Elemento.Fogo, // Ou Neutro/Físico conforme o seu Enum Elemento
                descricao: "Uma espada bem forjada, perfeita para corte rápido.",
                preco: 100
            )
        {
        }
    }
}