using RPG.Elementos;

namespace RPG.Armas
{
    public class Cajado : Armas
    {
        public Cajado() 
            : base(
                nome: "Cajado Arcano",
                danoBase: 30,
                elemento: Elemento.Agua, // ou Arcano/Fogo
                descricao: "Canaliza a energia mágica para potencializar feitiços.",
                preco: 140
            )
        {
        }
    }
}