using RPG.Armas;using RPG.Elementos;

namespace RPG.Armas
{
    public class Machado : Armas
    {
        public Machado() 
            : base(
                nome: "Machado de Guerra",
                danoBase: 35,
                elemento: Elemento.Terra,
                descricao: "Lento, porém inflige um dano devastador.",
                preco: 150
            )
        {
        }
    }
}