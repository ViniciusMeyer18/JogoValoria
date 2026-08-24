
using RPG.Elementos;

namespace RPG.Armas
{
    public class Arco : Armas
    {
        public Arco() 
            : base(
                nome: "Arco Recurvo Caçador",
                danoBase: 20,
                elemento: Elemento.Vento,
                descricao: "Ideal para disparos de longa distância com alta precisão.",
                preco: 120
            )
        {
        }
    }
}